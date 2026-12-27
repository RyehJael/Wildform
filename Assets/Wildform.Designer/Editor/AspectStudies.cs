using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Wildform.EditorTools
{
    // All six columns share a camera direction. Use the actual animated mesh
    // and include a margin of neighboring anatomy to see the transition.
    public static class AspectStudies
    {
        [MenuItem("Wildform/Render aspect comparisons",true)]
        static bool Available()=>!EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Wildform/Render aspect comparisons")]
        public static void Render()=>RenderRank(Catalogue.MaxRank);

        [MenuItem("Wildform/Check surface stages")]
        public static void SurfaceStages()=>RenderRank(Catalogue.MaxRank,selection:"surfaces");

        [MenuItem("Wildform/Render whale aspects")]
        public static void Whale()=>RenderRank(Catalogue.MaxRank,selection:"whale");

        [MenuItem("Wildform/Render shell stages")]
        public static void Shells()=>RenderRank(Catalogue.MaxRank,selection:"shells");

        [MenuItem("Wildform/Render shell aspects")]
        public static void ShellAspects()=>RenderRank(Catalogue.MaxRank,selection:"shellaspects");

        [MenuItem("Wildform/Render fan ear aspects")]
        public static void FanEarAspects()=>RenderRank(Catalogue.MaxRank,selection:"fanears");

        [MenuItem("Wildform/Render all fitted aspects")]
        public static void Fitted()=>RenderRank(Catalogue.MaxRank,selection:"fitted");

        public static void RenderRank(int rank,string folder=null,string selection=null)
        {
            if(rank<1 || rank>Catalogue.MaxRank)throw new ArgumentOutOfRangeException(nameof(rank));
            string Option(string key,string fallback)
            {
                string[] args=Environment.GetCommandLineArgs();
                int at=Array.IndexOf(args,key);
                return at<0?fallback:args[at+1];
            }
            var root=folder??Option("-studyFolder","Builds/Aspects");
            bool fitted=selection=="fitted";
            Directory.CreateDirectory(root);
            var pages=(selection??Option("-studyPages","forms,reef,profiles,ranks,paddle,whale,4,5,6,8,9,10,11")).Split(',');
            var scene=EditorSceneManager.NewPreviewScene();
            var previous=RenderTexture.active;
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            var baked=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var ownership=new List<Vector4>();
            var points=new List<Vector3>();
            try
            {
                var rig=new GameObject("Portrait camera");
                SceneManager.MoveGameObjectToScene(rig,scene);
                var cam=rig.AddComponent<Camera>();
                cam.scene=scene;
                cam.enabled=false;
                cam.clearFlags=CameraClearFlags.SolidColor;
                cam.backgroundColor=Tints.Hex(0x204041);
                cam.allowHDR=false;
                cam.orthographic=true;
                var group=new GameObject("Living models");
                SceneManager.MoveGameObjectToScene(group,scene);

                void Draw(Genome g,Trait? target,float yaw,float angle,Texture2D sheet,int col,int row,int w,int h,
                    MotionSpeed motion=MotionSpeed.Idle,bool nearSide=false)
                {
                    using var animal=new Creature(group.transform,g,shader);
                    for(int i=0;i<(fitted?4:24);i++)animal.Animate(1/30f,motion,null,1,1);
                    var rot=Quaternion.Euler(angle,-yaw,0);
                    var inverse=Quaternion.Inverse(rot);
                    var renderer=animal.Root.GetComponent<SkinnedMeshRenderer>();
                    renderer.BakeMesh(baked);
                    animal.Model.GetUVs(4,ownership);
                    baked.GetVertices(points);
                    // Plain ears have no Aspect ownership stream. Frame them
                    // using the same socket ranges used for growth.
                    if(target.HasValue && g.AspectRank(target.Value)==0)
                    {
                        ownership.Clear();
                        for(int i=0;i<points.Count;i++)ownership.Add(Vector4.zero);
                        foreach(var (part,first,end) in animal.AttachmentRanges())
                            if(part==target)for(int i=first;i<end;i++)ownership[i]=new Vector4(0,0,1+(int)part,1);
                    }
                    var min=Vector3.positiveInfinity;
                    var max=Vector3.negativeInfinity;
                    int firstPoint=0,lastPoint=points.Count;
                    if(fitted && target.HasValue && Catalogue.Get(target.Value).Slot==Slot.Feet)
                    {
                        // Keep the rear pair from shifting the front toes out
                        // of a perspective close-up as the stride changes.
                        var front=animal.AttachmentRanges().First(b=>b.part==Trait.Striders);
                        firstPoint=front.first;
                        lastPoint=front.end;
                        nearSide=false;
                        if(points[firstPoint].x<0)inverse=Quaternion.Inverse(rot=Quaternion.Euler(angle,yaw,0));
                    }
                    for(int i=firstPoint;i<lastPoint;i++)
                    {
                        if(target.HasValue && (ownership[i].w<.09f ||
                            RoundToInt(ownership[i].z/ownership[i].w)!=1+(int)target.Value))continue;
                        if(nearSide && points[i].x<0)continue;
                        var p=inverse*animal.Root.TransformPoint(points[i]);
                        min=Vector3.Min(p,min); max=Vector3.Max(p,max);
                    }
                    if(!float.IsFinite(min.x))throw new Exception("Missing geometry for "+target);
                    var texture=RenderTexture.GetTemporary(w*2,h*2,24,RenderTextureFormat.ARGB32);
                    var resolved=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);
                    try
                    {
                        cam.targetTexture=texture;
                        cam.aspect=w/(float)h;
                        cam.orthographicSize=Max(.29f,Max((max.x-min.x)/cam.aspect,max.y-min.y)*(fitted?.709f:target.HasValue?.643f:.545f));
                        // The live perspective camera exposes shading artifacts
                        // which a flat catalogue projection can conceal.
                        cam.orthographic=!fitted && selection!="fanears";
                        cam.fieldOfView=20;
                        float distance=cam.orthographic?22:cam.orthographicSize/Tan(.5f*cam.fieldOfView*Deg2Rad);
                        cam.transform.SetPositionAndRotation(rot*((min+max)*.5f-Vector3.forward*distance),rot);
                        cam.Render();
                        Graphics.Blit(texture,resolved);
                        RenderTexture.active=resolved;
                        sheet.ReadPixels(new Rect(0,0,w,h),col*w,sheet.height-(row+1)*h,false);
                    }
                    finally
                    {
                        cam.targetTexture=null;
                        RenderTexture.active=previous;
                        RenderTexture.ReleaseTemporary(texture);
                        RenderTexture.ReleaseTemporary(resolved);
                    }
                }
                void Save(Texture2D sheet,string name)
                {
                    sheet.Apply();
                    File.WriteAllBytes(Path.Combine(root,name+".png"),sheet.EncodeToPNG());
                    Object.DestroyImmediate(sheet);
                    Debug.Log($"Aspect sheet {name}, rank {rank}");
                }
                foreach(string entry in pages)
                {
                    if(entry=="fitted")
                    {
                        const int width=208,height=172;
                        var only=Option("-studyParts","").Split(',');
                        foreach(var part in Catalogue.Groups.SelectMany(group=>group).Where(Aspects.Supports))
                        {
                            var slot=Catalogue.Get(part).Slot;
                            if(only[0]!="" && !only.Contains(part.ToString()) && !only.Contains(slot.ToString()))continue;
                            var basis=new Genome().With(Trait.Length,3).With(part,5);
                            if(slot==Slot.Feet)basis=basis.With(Trait.Striders,4);
                            if(part==Trait.Trunk)basis=basis.With(Trait.Pillars,4);
                            var (yaw,pitch)=slot switch {
                                Slot.Tail=>(118,25), Slot.Back=>(55,29), Slot.Crown=>(27,12),
                                Slot.Sides=>(54,29),Slot.Feet=>(19,20),Slot.Ears=>(22,7),
                                _ when part==Trait.Maw=>(28,-10),_=>(32,12)
                            };
                            bool near=slot is Slot.Ears or Slot.Sides or Slot.Feet;
                            var matrix=new Texture2D(width*Aspects.All.Length,height*3,TextureFormat.RGB24,false);
                            for(int col=0;col<Aspects.All.Length;col++)
                            {
                                var family=Aspects.All[col];
                                var g=basis.WithAspect(part,family,rank);
                                Draw(g,part,yaw,pitch,matrix,col,0,width,height,nearSide:near);
                                int row=1;
                                foreach(var path in AspectBranches.For(family))
                                    Draw(g.WithAspectBranch(part,path.Id,rank),part,yaw,pitch,
                                        matrix,col,row++,width,height,nearSide:near);
                            }
                            Save(matrix,part.ToString());
                        }
                        continue;
                    }
                    if(entry=="shells")
                    {
                        const int width=560,height=420;
                        var names=new[]{"Ancient Tortoise","Sea Turtle"};
                        // Keep the head pointing the same way in the side, top and belly views.
                        var views=new (float yaw,float pitch)[]{(0,0),(90,0),(180,0),(90,90),(90,-90)};
                        var stages=new Texture2D(width*Catalogue.MaxRank,height*names.Length,TextureFormat.RGB24,false);
                        var angles=new Texture2D(width*views.Length,height*names.Length,TextureFormat.RGB24,false);
                        for(int row=0;row<names.Length;row++)
                        {
                            var form=Variations.All.Single(f=>f.Name==names[row]);
                            for(int stage=1;stage<=Catalogue.MaxRank;stage++)
                                Draw(form.Genome.With(Trait.Shell,stage),null,form.Angle,form.Elevation,
                                    stages,stage-1,row,width,height);
                            var adult=form.Genome.With(Trait.Shell,Catalogue.MaxRank);
                            for(int col=0;col<views.Length;col++)
                                Draw(adult,null,views[col].yaw,views[col].pitch,angles,col,row,width,height);
                        }
                        Save(stages,"ShellStages");
                        Save(angles,"ShellViews");
                        continue;
                    }
                    if(entry=="shellaspects")
                    {
                        const int width=352,height=276;
                        int columns=Aspects.All.Length;
                        // Keep the full body in frame so the join at the rim is visible.
                        // Each column shows one Aspect above its two paths.
                        foreach(var (name,file) in new[]{("Ancient Tortoise","TortoiseAspects"),("Sea Turtle","SeaTurtleAspects")})
                        {
                            var form=Variations.All.Single(f=>f.Name==name);
                            var chart=new Texture2D(columns*width,3*height,TextureFormat.RGB24,false);
                            for(int col=0;col<columns;col++)
                            {
                                var family=Aspects.All[col];
                                var mature=form.Genome.WithAspect(Trait.Shell,family,AspectBranches.UnlockRank);
                                Draw(mature,null,form.Angle,form.Elevation,chart,col,0,width,height);
                                int row=1;
                                foreach(var path in AspectBranches.For(family))
                                    Draw(mature.WithAspectBranch(Trait.Shell,path.Id,rank),null,
                                        form.Angle,form.Elevation,chart,col,row++,width,height);
                            }
                            Save(chart,file);
                        }
                        var mossbell=Form.All.Single(f=>f.Name=="Mossbell").Genome;
                        var stages=new Texture2D(columns*width,Catalogue.MaxRank*height,TextureFormat.RGB24,false);
                        for(int col=0;col<columns;col++)
                        for(int stage=1;stage<=Catalogue.MaxRank;stage++)
                            Draw(mossbell.WithAspect(Trait.Shell,Aspects.All[col],stage),null,
                                62,25,stages,col,stage-1,width,height);
                        Save(stages,"ShellAspectRanks");
                        continue;
                    }
                    if(entry=="fanears")
                    {
                        const int width=384,height=352;
                        const Trait part=Trait.FanEars;
                        var basis=EarAspectValidation.Basis(EarProfile.Fan).With(Trait.BeadEyes,3);
                        int columns=Aspects.All.Length;
                        // Fit the near ear alone to keep the hinge and adjacent cheek
                        // in view. Check the outer face from behind the shoulder too.
                        foreach(var (yaw,pitch,file) in new[]{(19,7,"FanEarAspects"),(141,16,"FanEarBacks")})
                        {
                            var chart=new Texture2D(columns*width,3*height,TextureFormat.RGB24,false);
                            for(int col=0;col<columns;col++)
                            {
                                var family=Aspects.All[col];
                                var mature=basis.WithAspect(part,family,AspectBranches.UnlockRank);
                                Draw(mature,part,yaw,pitch,chart,col,0,width,height,nearSide:true);
                                int row=1;
                                foreach(var path in AspectBranches.For(family))
                                    Draw(mature.WithAspectBranch(part,path.Id,rank),part,yaw,pitch,
                                        chart,col,row++,width,height,nearSide:true);
                            }
                            Save(chart,file);
                        }
                        // Each column starts with the same natural fan for comparison.
                        var stages=new Texture2D(columns*width,(Catalogue.MaxRank+1)*height,TextureFormat.RGB24,false);
                        for(int col=0;col<columns;col++)
                        for(int stage=0;stage<=Catalogue.MaxRank;stage++)
                            Draw(basis.WithAspect(part,Aspects.All[col],stage),part,19,7,
                                stages,col,stage,width,height,nearSide:true);
                        Save(stages,"FanEarRanks");
                        continue;
                    }
                    if(entry=="surfaces")
                    {
                        // The shape check covers anatomy. Compare the actual
                        // rendered coat for parts that work through materials.
                        const int width=304,height=192;
                        int stages=Catalogue.MaxRank,transitions=0;
                        var basis=new Genome().With(Trait.Lithe,3).With(Trait.BroadHead,3)
                            .With(Trait.ArchNeck,3).With(Trait.Ears,3).With(Trait.KeenEyes,3)
                            .With(Trait.TaperTail,3).With(Trait.Striders,3).With(Trait.Paws,3);
                        for(int index=0;index<Catalogue.Groups.Length;index++)
                        {
                            var rows=Catalogue.Groups[index].Where(t=>!ShapeValidation.HasStageGeometry(t)).ToArray();
                            if(rows.Length==0)continue;
                            int stride=width*stages;
                            var table=new Texture2D(stride,height*rows.Length,TextureFormat.RGB24,false);
                            for(int row=0;row<rows.Length;row++)
                            for(int stage=1;stage<=stages;stage++)
                                Draw(basis.With(rows[row],stage),null,55,13,table,stage-1,row,width,height);
                            var pixels=table.GetPixels32();
                            Save(table,"Stages-"+Catalogue.Pages[index]);
                            for(int row=0;row<rows.Length;row++)
                            for(int stage=2;stage<=stages;stage++)
                            {
                                int changes=0;
                                int start=(rows.Length-row-1)*height*stride+(stage-1)*width;
                                for(int y=0;y<height;y++)
                                for(int x=0;x<width;x++)
                                {
                                    int i=start+y*stride+x;
                                    var a=pixels[i-width];
                                    var b=pixels[i];
                                    if(Abs(a.r-b.r)>5 || Abs(a.g-b.g)>5 || Abs(a.b-b.b)>5)changes++;
                                }
                                if(changes<64)throw new InvalidOperationException(
                                    $"{rows[row]} stage {stage} changed only {changes} pixels");
                                transitions++;
                            }
                        }
                        Debug.Log($"Wildform surface stages passed. {transitions} rendered transitions.");
                        continue;
                    }
                    if(entry=="whale")
                    {
                        var whale=Form.All.Single(f=>f.Genome[Branch.Rorqual]>0).Genome;
                        var views=new (Trait part,float yaw,float pitch)[]{
                            (Trait.CrescentTail,122,59),(Trait.BladeFins,93,32),(Trait.DorsalFin,78,10)
                        };
                        var chart=new Texture2D(6*375,views.Length*250,TextureFormat.RGB24,false);
                        var lineup=new Texture2D(2*960,3*408,TextureFormat.RGB24,false);
                        for(int j=0;j<Aspects.All.Length;j++)
                        {
                            var a=Aspects.All[j];
                            var full=whale;
                            for(int i=0;i<views.Length;i++)
                            {
                                var (part,yaw,pitch)=views[i];
                                full=full.WithAspect(part,a,rank);
                                Draw(whale.WithAspect(part,a,rank),part,yaw,pitch,chart,j,i,375,250,
                                    nearSide:part==Trait.BladeFins);
                            }
                            Draw(full,null,64,18,lineup,j%2,j/2,960,408);
                        }
                        Save(chart,"WhaleParts");
                        Save(lineup,"Whales");
                        continue;
                    }
                    if(entry=="reef")
                    {
                        var reef=new Texture2D(2*780,2*600,TextureFormat.RGB24,false);
                        var fish=new[]{Form.All.First(f=>f.Genome.Has(Trait.DiscBody)),
                            Form.All.First(f=>f.Genome.Has(Trait.PuffBody))};
                        for(int i=0;i<2;i++)
                        {
                            var g=fish[i].Genome;
                            Draw(g,null,fish[i].Angle,6,reef,i,0,780,600);
                            g=g.WithAspect(i==0?Trait.VeilFins:Trait.Quills,i==0?Aspect.Moon:Aspect.Frost,rank)
                                .WithAspect(Trait.FanTail,i==0?Aspect.Moon:Aspect.Frost,rank);
                            Draw(g,null,74,8,reef,i,1,780,600,MotionSpeed.Slow);
                        }
                        Save(reef,"Reef");
                        continue;
                    }
                    if(entry=="profiles")
                    {
                        var paths=new[]{Branch.RunnerFrame,Branch.HumpedBack,Branch.RayBody,
                            Branch.RamDome,Branch.ViperHead,Branch.JackalHead,
                            Branch.CobraHood,Branch.SwanNeck,Branch.BullNeck};
                        var chart=new Texture2D(5*310,paths.Length*196,TextureFormat.RGB24,false);
                        for(int i=0;i<paths.Length;i++)
                        {
                            var path=paths[i];
                            var part=Branches.Get(path).Parent;
                            var g=new Genome();
                            if(Catalogue.Get(part).Slot==Slot.Neck)g=g.With(Trait.WedgeHead,4);
                            if(i<2)g=g.With(Trait.Striders,3);
                            float yaw=path==Branch.CobraHood?24:path==Branch.RayBody?42:65;
                            float tilt=path==Branch.ViperHead?42:path==Branch.RayBody?54:10;
                            for(int col=0;col<5;col++)
                            {
                                var stage=g.With(part,Min(5,1+2*col));
                                if(col>=3)stage=stage.With(path,col==3?2:5);
                                Draw(stage,null,yaw,tilt,chart,col,i,310,196);
                            }
                        }
                        Save(chart,"Profiles");
                        continue;
                    }
                    if(entry=="paddle")
                    {
                        var paths=new Branch?[]{Branch.PaddleTail,null,Branch.SpikedTail,
                            Branch.SpearTail,Branch.ClubTail,Branch.ElongatedTail};
                        const int tw=434,th=254;
                        var sheetTails=new Texture2D(6*tw,paths.Length*th,TextureFormat.RGB24,false);
                        for(int i=0;i<paths.Length;i++)
                        {
                            var plain=new Genome().With(Trait.Tail,5).With(Trait.Striders,3);
                            if(paths[i] is Branch path)plain=plain.With(path,5);
                            for(int n=0;n<=5;n++)
                            {
                                var g=plain.WithAspect(Trait.Tail,Aspect.Frost,n);
                                Draw(g,null,76,17,sheetTails,n,i,tw,th);
                            }
                        }
                        Save(sheetTails,"Paddle");
                        continue;
                    }
                    if(entry=="ranks")
                    {
                        var examples=new (Trait part,Aspect effect,float yaw,float angle)[]{
                            (Trait.Tail,Aspect.Frost,76,17),(Trait.Antlers,Aspect.Bloom,27,15),
                            (Trait.Trunk,Aspect.Fire,53,12),(Trait.Talons,Aspect.Frost,23,33),
                            (Trait.FanEars,Aspect.Bloom,9,8),(Trait.LongEars,Aspect.Bloom,9,9),
                            (Trait.SpadeTail,Aspect.Fire,84,8),(Trait.SpiritTails,Aspect.Fire,27,12),
                            (Trait.FlowMane,Aspect.Storm,67,12),(Trait.FlowMane,Aspect.Bloom,58,13),
                            (Trait.MothWings,Aspect.Moon,13,41),(Trait.Shell,Aspect.Bloom,34,22)
                        };
                        var ranks=new Texture2D(6*320,examples.Length*245,TextureFormat.RGB24,false);
                        for(int i=0;i<examples.Length;i++)
                        {
                            var (trait,element,yaw,elevation)=examples[i];
                            var plain=new Genome().With(trait,5);
                            if(trait==Trait.Tail)plain=plain.With(Branch.PaddleTail,5).With(Trait.Striders,3);
                            if(trait==Trait.Talons)plain=plain.With(Trait.Striders,3);
                            if(trait==Trait.FlowMane)plain=plain.With(Trait.ArchNeck,5).With(Trait.Length,3);
                            if(trait==Trait.SpadeTail)plain=plain.With(Trait.Striders,4);
                            for(int stage=0;stage<=Catalogue.MaxRank;stage++)
                                Draw(plain.WithAspect(trait,element,stage),null,yaw,elevation,ranks,stage,i,320,245);
                        }
                        Save(ranks,"Ranks");
                        continue;
                    }
                    if(entry=="forms")
                    {
                        var forms=new Texture2D(3*600,3*480,TextureFormat.RGB24,false);
                        void Portrait(int i,int form,Trait part,Aspect aspect,float angle,float elevation)
                        {
                            var g=Form.All[form].Genome;
                            if(aspect!=Aspect.None)g=g.WithAspect(part,aspect,5);
                            Draw(g,null,angle,elevation,forms,i%3,i/3,600,480);
                        }
                        Portrait(0,1,Trait.SpadeTail,Aspect.Fire,81,16);
                        Portrait(1,0,Trait.SpiritTails,Aspect.Fire,35,12);
                        Portrait(2,15,Trait.Shell,Aspect.None,40,19);
                        Portrait(3,7,Trait.FlowMane,Aspect.Storm,57,15);
                        Portrait(4,7,Trait.FlowMane,Aspect.Bloom,57,15);
                        Portrait(5,14,Trait.MothWings,Aspect.Moon,18,48);
                        Portrait(6,2,Trait.FanEars,Aspect.Bloom,29,12);
                        Portrait(7,8,Trait.Wings,Aspect.Frost,29,23);
                        Portrait(8,10,Trait.Antlers,Aspect.Sun,39,13);
                        Save(forms,"Forms");
                        continue;
                    }
                    int page=int.Parse(entry);
                    var parts=Catalogue.Groups[page].Where(Aspects.Supports).ToArray();
                    if(parts.Length==0)continue;
                    const int w=304,h=233;
                    var sheet=new Texture2D(6*w,h*parts.Length,TextureFormat.RGB24,false);
                    for(int i=0;i<parts.Length;i++)
                    {
                        Trait part=parts[i];
                        var slot=Catalogue.Get(part).Slot;
                        var g=new Genome().With(part,5);
                        if(part==Trait.FlowMane)g=g.With(Trait.ArchNeck,5).With(Trait.Length,3);
                        if(slot==Slot.Tail && part!=Trait.SpiritTails)g=g.With(Trait.Striders,3);
                        if(slot==Slot.Feet)g=g.With(Trait.Striders,3);
                        (float yaw,float tilt)=slot switch {
                            Slot.Ears=>(8,9),Slot.Crown=>(27,15),
                            Slot.Mouth=>(part==Trait.Trunk || part==Trait.Coil?53:24,12),
                            Slot.Feet=>(23,33),
                            Slot.Tail=>(part==Trait.SpiritTails?165:part==Trait.PlumeTail?41:77,part==Trait.PlumeTail?40:11),
                            Slot.Sides when part==Trait.Fins=>(164,23),
                            Slot.Sides=>(23,part is Trait.MothWings or Trait.BladeFins or Trait.MantleFins?48:26),
                            Slot.Back=>(49,23),
                            _=>(59,17)
                        };
                        for(int j=0;j<6;j++)
                            Draw(g.WithAspect(part,Aspects.All[j],rank),part,yaw,tilt,sheet,j,i,w,h);
                    }
                    Save(sheet,Catalogue.Pages[page]);
                }
                if(ShaderUtil.ShaderHasError(shader))throw new Exception("Porcelain failed to compile.");
            }
            finally
            {
                RenderTexture.active=previous;
                Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
