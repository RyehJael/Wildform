using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Wildform.EditorTools
{
    // Thumbnails are orthographic projections of the same editable models.
    // Use a preview scene to leave the scene and current selection untouched.
    public static class CatalogueArt
    {
        [MenuItem("Wildform/Render catalogue portraits",true)]
        static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode && DesignerBuild.EditableResources != null;

        enum Selection { All, Forms, ManePaths, TailPaths, CrownPaths, BladeCrests, ShellPaths, BackPaths, SidePaths, EarPaths, MouthAndFootPaths, PufferSpines, SkinPaths, CrescentWings }

        [MenuItem("Wildform/Render catalogue portraits")]
        public static void Render()=>RenderCatalogue(Selection.All);
        public static void RenderForms()=>RenderCatalogue(Selection.Forms);
        public static void RenderManePaths()=>RenderCatalogue(Selection.ManePaths);

        [MenuItem("Wildform/Render Crescent wing aspects")]
        public static void RenderCrescents()=>RenderCatalogue(Selection.CrescentWings);

        [MenuItem("Wildform/Render crown portraits")]
        public static void RenderCrownPaths()=>RenderCatalogue(Selection.CrownPaths);

        [MenuItem("Wildform/Render blade crest portraits")]
        public static void RenderBladeCrests()=>RenderCatalogue(Selection.BladeCrests);
        public static void RenderPufferSpines()=>RenderCatalogue(Selection.PufferSpines);

        [MenuItem("Wildform/Render shell portraits")]
        public static void RenderShellPaths()=>RenderCatalogue(Selection.ShellPaths);

        [MenuItem("Wildform/Render back portraits")]
        public static void RenderBackPaths()=>RenderCatalogue(Selection.BackPaths);

        [MenuItem("Wildform/Render side portraits")]
        public static void RenderSidePaths()=>RenderCatalogue(Selection.SidePaths);

        [MenuItem("Wildform/Render ear portraits")]
        public static void RenderEarPaths()=>RenderCatalogue(Selection.EarPaths);

        [MenuItem("Wildform/Render skin and form portraits")]
        public static void RenderSkinPaths()=>RenderCatalogue(Selection.SkinPaths);

        [MenuItem("Wildform/Render mouth and foot portraits")]
        public static void RenderMouthAndFootPaths()=>RenderCatalogue(Selection.MouthAndFootPaths);

        [MenuItem("Wildform/Render tail portraits")]
        public static void RenderTailPaths()=>RenderCatalogue(Selection.TailPaths);

        static void RenderCatalogue(Selection selection)
        {
            var output = DesignerBuild.EditableResources;
            if (output == null)
                throw new System.InvalidOperationException("Render portraits in standalone Wildform or an editable local or embedded designer package.");
            var scene=EditorSceneManager.NewPreviewScene();
            var previous=RenderTexture.active;
            try
            {
                var root=new GameObject("Catalogue");
                SceneManager.MoveGameObjectToScene(root,scene);
                var camera=root.AddComponent<Camera>();
                camera.scene=scene;
                camera.enabled=false;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=Color.clear;
                camera.allowHDR=false;
                camera.orthographic=true;
                var parent=new GameObject("Poses");
                SceneManager.MoveGameObjectToScene(parent,scene);
                if(selection is Selection.All or Selection.Forms or Selection.SkinPaths)
                {
                    RenderSheet(camera,parent.transform,output,true);
                    RenderSheet(camera,parent.transform,output,true,variations:true);
                }
                if(selection is Selection.All or Selection.SkinPaths)
                    foreach(var part in Catalogue.Groups[Catalogue.PageOf(Trait.Fur)])
                        RenderSheet(camera,parent.transform,output,false,aspectPart:part);
                if(selection==Selection.All)
                {
                    RenderSheet(camera,parent.transform,output,false);
                    RenderSheet(camera,parent.transform,output,false,true);
                }
                if(selection is Selection.BladeCrests or Selection.PufferSpines)
                {
                    var part=selection==Selection.BladeCrests?Trait.CranialBlade:Trait.Quills;
                    RenderSheet(camera,parent.transform,output,false,only:part);
                    if(part==Trait.Quills)RenderSheet(camera,parent.transform,output,false,aspectPart:part);
                    else RenderSheet(camera,parent.transform,output,false,paths:true,only:part);
                    RenderSheet(camera,parent.transform,output,true,only:part);
                    RenderSheet(camera,parent.transform,output,true,variations:true,only:part);
                }
                if(selection is Selection.All or Selection.CrownPaths or Selection.BladeCrests or Selection.MouthAndFootPaths)
                {
                    foreach(var page in Catalogue.Groups)
                    foreach(var part in page)
                    {
                        bool selected=Catalogue.Get(part).Slot switch {
                            Slot.Crown=>selection is Selection.All or Selection.CrownPaths ||
                                selection==Selection.BladeCrests && part==Trait.CranialBlade,
                            Slot.Mouth or Slot.Feet=>selection is Selection.All or Selection.MouthAndFootPaths,
                            _=>false
                        };
                        if(!selected)continue;
                        RenderSheet(camera,parent.transform,output,false,aspectPart:part);
                        foreach(var option in Branches.For(part))
                            RenderSheet(camera,parent.transform,output,false,aspectPart:part,variant:option.Id);
                    }
                }
                if(selection is Selection.All or Selection.ShellPaths)
                {
                    for(int profile=0;profile<2;profile++)
                    {
                        RenderSheet(camera,parent.transform,output,false,aspectPart:Trait.Shell,profile:profile);
                        foreach(var option in Branches.For(Trait.Shell))
                            RenderSheet(camera,parent.transform,output,false,aspectPart:Trait.Shell,variant:option.Id,profile:profile);
                    }
                }
                if(selection is Selection.All or Selection.TailPaths)
                {
                    foreach(var page in Catalogue.Groups)
                    foreach(var part in page)
                        if(Catalogue.Get(part).Slot==Slot.Tail)
                            RenderSheet(camera,parent.transform,output,false,aspectPart:part);
                    foreach(var variant in Branches.All)
                        if(Catalogue.Get(variant.Parent).Slot==Slot.Tail)
                            RenderSheet(camera,parent.transform,output,false,aspectPart:variant.Parent,variant:variant.Id);
                }
                if(selection is Selection.All or Selection.BackPaths)
                    foreach(var (part,variant) in BackAspectValidation.Styles())
                        RenderSheet(camera,parent.transform,output,false,aspectPart:part,variant:variant);
                if(selection is Selection.All or Selection.SidePaths)
                    foreach(var profile in SideAspectValidation.Styles())
                        RenderSheet(camera,parent.transform,output,false,
                            aspectPart:SideAspectValidation.Part(profile),profile:(int)profile);
                if(selection is Selection.All or Selection.EarPaths)
                    foreach(var profile in EarAspectValidation.Styles())
                        RenderSheet(camera,parent.transform,output,false,
                            aspectPart:EarAspectValidation.Part(profile),profile:(int)profile);
                if(selection is Selection.All or Selection.ManePaths)
                {
                    if(selection==Selection.ManePaths)
                    {
                        RenderSheet(camera,parent.transform,output,false,aspectPart:Trait.Mane);
                        RenderSheet(camera,parent.transform,output,false,aspectPart:Trait.FlowMane);
                    }
                    foreach(var part in new[]{Trait.Wings,Trait.BatWings,Trait.MothWings})
                        RenderSheet(camera,parent.transform,output,false,aspectPart:part);
                }
                if(selection is Selection.All or Selection.ManePaths or Selection.CrescentWings)
                    RenderSheet(camera,parent.transform,output,false,aspectPart:Trait.BatWings,variant:Branch.CrescentWings);
                if(selection==Selection.CrescentWings)CrescentStudy(camera,parent.transform);
            }
            finally
            {
                RenderTexture.active=previous;
                EditorSceneManager.ClosePreviewScene(scene);
            }
            AssetDatabase.Refresh();
        }

        // Show the family beside its two paths at the same point in flight.
        static void CrescentStudy(Camera camera,Transform parent)
        {
            const int w=460,h=334;
            const Trait part=Trait.BatWings;
            var basis=new Genome().With(part,5).With(Branch.CrescentWings,5);
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            var posed=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var sheet=new Texture2D(w*3,h*Aspects.All.Length,TextureFormat.RGB24,false);
            var target=RenderTexture.GetTemporary(w*2,h*2,24,RenderTextureFormat.ARGB32);
            var tile=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);
            var title=new GameObject("Wing name");
            SceneManager.MoveGameObjectToScene(title,parent.gameObject.scene);
            var label=title.AddComponent<TextMesh>();
            label.font=Resources.Load<Font>("Wildform/Inter-SemiBold");
            label.GetComponent<MeshRenderer>().sharedMaterial=label.font.material;
            label.anchor=TextAnchor.MiddleCenter;
            label.fontSize=42;
            var rot=Quaternion.Euler(94,-9,18);
            camera.targetTexture=target;
            camera.aspect=w/(float)h;
            try
            {
                for(int row=0;row<Aspects.All.Length;row++)
                {
                    var family=Aspects.All[row];
                    var g=basis.WithAspect(part,family,5);
                    Draw(g,family.ToString(),0,row);
                    int col=1;
                    foreach(var path in AspectBranches.For(family))
                        Draw(g.WithAspectBranch(part,path.Id,5),path.Name,col++,row);
                }
                sheet.Apply();
                Directory.CreateDirectory("Builds/Aspects");
                File.WriteAllBytes("Builds/Aspects/Crescent-Wings.jpg",sheet.EncodeToJPG(97));
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=null;
                RenderTexture.ReleaseTemporary(target);
                RenderTexture.ReleaseTemporary(tile);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(posed);
            }
            void Draw(Genome design,string name,int col,int row)
            {
                using var animal=new Creature(parent,design,shader);
                for(int i=0;i<WingPreviewFrame(part);i++)animal.Animate(1/30f,MotionSpeed.Fast,null,1,1);
                animal.Root.GetComponent<SkinnedMeshRenderer>().BakeMesh(posed);
                var span=System.Linq.Enumerable.First(animal.AttachmentRanges(),b=>b.part==part);
                var (center,size)=IsolateAspect(animal.Model,rot,false,posed,span.first,span.end);
                camera.backgroundColor=Tints.Hex(col==0?0x173D3D:0x112E30);
                float height=0;
                var vertices=posed.vertices;
                for(int j=span.first;j<span.end;j++)
                    height=Max(height,Abs(Vector3.Dot(vertices[j]-center,rot*Vector3.up)));
                camera.orthographicSize=Max(size*.76f,height*1.24f);
                float pixel=camera.orthographicSize*2/h;
                camera.transform.SetPositionAndRotation(center-rot*(Vector3.forward*22+Vector3.up*(19*pixel)),rot);
                label.text=name;
                label.color=Tints.Hex(col==0?0xFFE39D:0xDCF2E9);
                label.characterSize=5*pixel;
                title.transform.SetPositionAndRotation(center-rot*(Vector3.forward*8+Vector3.up*(154*pixel)),rot);
                camera.Render();
                Graphics.Blit(target,tile);
                RenderTexture.active=tile;
                sheet.ReadPixels(new Rect(0,0,w,h),w*col,sheet.height-h*(row+1),false);
            }
        }

        // Keep both opaque and veil materials on the chosen part while
        // removing the head from this temporary preview mesh.
        static (Vector3 center,float size) IsolateAspect(Mesh mesh,Quaternion rotation,bool fitCircle,Mesh posed,int start=0,int end=int.MaxValue,Creature tail=null)
        {
            var coverage=new List<Vector4>();
            mesh.GetUVs(4,coverage);
            // The skin owns the shaft, but the preview needs the complete
            // silhouette, including the roots of independently moving brushes.
            if(tail!=null)
                foreach(var range in tail.AttachmentRanges())
                    if(Catalogue.Get(range.part).Slot==Slot.Tail)
                        for(int i=range.first;i<range.end;i++)coverage[i]=Vector4.one;
            var visible=new List<int>();
            for(int layer=0;layer<mesh.subMeshCount;layer++)
            {
                var triangles=mesh.GetTriangles(layer);
                visible.Clear();
                for(int j=0;j<triangles.Length;j+=3)
                {
                    if(triangles[j]<start || triangles[j]>=end || coverage[triangles[j]].w<.09f)continue;
                    visible.Add(triangles[j]);
                    visible.Add(triangles[j+1]);
                    visible.Add(triangles[j+2]);
                }
                mesh.SetTriangles(visible,layer,false);
            }
            var bounds=new Bounds();
            var inverse=Quaternion.Inverse(rotation);
            var points=(posed??mesh).vertices;
            bool any=false;
            for(int i=0;i<points.Length;i++)
            {
                if(i<start || i>=end || coverage[i].w<.09f)continue;
                var p=inverse*points[i];
                if(!any)bounds.center=p;
                bounds.Encapsulate(p);
                any=true;
            }
            if(!any)throw new System.InvalidOperationException("Missing Aspect preview");
            float size=Max(bounds.extents.x,bounds.extents.y)*1.141f;
            // Outlying tines and wisps can reach diagonally into the circular mask.
            if(fitCircle)
                for(int i=0;i<points.Length;i++)
                {
                    if(i<start || i>=end || coverage[i].w<.09f)continue;
                    Vector2 offset=inverse*points[i]-bounds.center;
                    size=Max(size,offset.magnitude/.89f);
                }
            return (rotation*bounds.center,size);
        }

        static int WingPreviewFrame(Trait part)=>part switch {
            Trait.Wings=>62,Trait.BatWings=>72,_=>62
        };

        // The swimming wave runs in the vertex shader after BakeMesh.
        // Measure its silhouette without advancing or posing the animation.
        static void FrameSwimmer(Camera camera)
        {
            var target=camera.targetTexture;
            int w=target.width,h=target.height;
            var image=new Texture2D(w,h,TextureFormat.RGBA32,false);
            var previous=RenderTexture.active;
            try
            {
                camera.orthographicSize*=1.5f;
                camera.Render();
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,w,h),0,0,false);
                var pixels=image.GetPixels32();
                int left=w,right=0,bottom=h,top=0;
                for(int i=0;i<pixels.Length;i++)
                {
                    if(pixels[i].a<8)continue;
                    left=Min(left,i%w);
                    right=Max(right,i%w+1);
                    bottom=Min(bottom,i/w);
                    top=Max(top,i/w+1);
                }
                if(right<=left || top<=bottom)return;
                float scale=camera.orthographicSize/h;
                camera.transform.Translate(new Vector3(left+right-w,bottom+top-h,0)*scale,Space.Self);
                camera.orthographicSize=1.09f*scale*Max(top-bottom,(right-left)/camera.aspect);
            }
            finally
            {
                RenderTexture.active=previous;
                Object.DestroyImmediate(image);
            }
        }

        static void RenderSheet(Camera camera,Transform parent,string output,bool forms,bool paths=false,bool variations=false,
            Trait? aspectPart=null,Branch? variant=null,int profile=0,Trait? only=null)
        {
            bool aspects=aspectPart.HasValue;
            bool shell=aspectPart==Trait.Shell;
            bool crown=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Crown;
            bool mouth=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Mouth;
            bool foot=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Feet;
            bool skin=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Skin;
            bool tail=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Tail;
            bool mane=aspectPart is Trait.Mane or Trait.FlowMane;
            bool back=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Back && !mane && !shell;
            bool ear=aspects && Catalogue.Get(aspectPart.Value).Slot==Slot.Ears;
            bool wing=aspectPart is Trait.Wings or Trait.BatWings or Trait.MothWings;
            bool fin=aspectPart is Trait.Fins or Trait.BladeFins or Trait.GillFrills or Trait.MantleFins or Trait.VeiledFins;
            var examples=variations?Variations.All:Form.All;
            if(forms && only.HasValue && !System.Array.Exists(examples,f=>f.Genome.Has(only.Value)))return;
            int count=aspects?AspectBranches.All.Length:paths?Branches.All.Length:forms?examples.Length:Catalogue.PartCount;
            int columns=aspects?WildformGame.AspectColumns:variations?WildformGame.VariationColumns:paths?Branches.Columns:forms?Form.Columns:Catalogue.PartColumns;
            int rows=paths?Branches.Rows:(count+columns-1)/columns;
            int w=forms?400:paths?200:164, h=forms?320:paths?200:164;
            var sheet=new Texture2D(columns*w,rows*h,TextureFormat.RGBA32,false);
            sheet.SetPixels32(new Color32[sheet.width*sheet.height]);
            var painted=new List<int>();
            // The premultiplied effects include pure light with zero coverage.
            // Bake them over the same dark plate as the selector before masking.
            camera.backgroundColor=aspects?Tints.Hex(0x123531):Color.clear;
            var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,aspects?4:1);
            var posed=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            camera.targetTexture=target;
            camera.aspect=w/(float)h;
            try
            {
                if(only.HasValue)
                {
                    // Read the original, uncompressed artwork. Keep the other
                    // tiles pixel-identical, including their feathered alpha.
                    var original=variations?"Variations":forms?"Portraits":paths?"Paths":"Parts";
                    if(!sheet.LoadImage(File.ReadAllBytes(Path.Combine(output,original+".png"))) ||
                        sheet.width!=columns*w || sheet.height!=rows*h)
                        throw new System.InvalidOperationException("Render the full catalogue after a grid resize.");
                    if(paths)
                    {
                        var empty=new Color[w*h];
                        for(int n=0;n<columns*rows;n++)
                            if(Branches.Get((Branch)n)==null)
                                sheet.SetPixels(n%columns*w,(rows-1-n/columns)*h,w,h,empty);
                    }
                }
                for(int i=0;i<count;i++)
                {
                    var part=aspectPart??(paths?Branches.All[i].Parent:Catalogue.PartAt(i));
                    if(only.HasValue && (forms?!examples[i].Genome.Has(only.Value):part!=only.Value))continue;
                    var g=forms?examples[i].Genome:new Genome().With(part,Catalogue.MaxRank);
                    if(paths)g=g.With(Branches.All[i].Id,Catalogue.MaxRank);
                    if(aspects)
                    {
                        // Give the bib room to fall and the long parting
                        // a neck to lie on before isolating the hair.
                        if(shell)g=g.With(Modifier.ShellProfile,profile).With(Modifier.BodyLength,14);
                        if(mouth || foot)g=g.With(Trait.Length,3);
                        if(part==Trait.Trunk)g=g.With(Trait.Pillars,4);
                        if(variant.HasValue)g=g.With(variant.Value,Catalogue.MaxRank);
                        if(back)g=BackAspectValidation.Basis(part,variant);
                        if(fin)g=SideAspectValidation.Basis((FinProfile)profile);
                        if(ear)g=EarAspectValidation.Basis((EarProfile)profile);
                        if(tail && part is not (Trait.CrescentTail or Trait.FanTail or Trait.ForkedTail))g=g.With(Trait.Striders,4);
                        if(mane || crown || foot)g=g.With(Trait.Striders,4);
                        if(part==Trait.FlowMane)g=g.With(Trait.ArchNeck,4);
                        var path=AspectBranches.All[i];
                        g=g.WithAspect(part,path.Parent,AspectBranches.UnlockRank)
                            .WithAspectBranch(part,path.Id,AspectBranches.MaxRank);
                    }
                    using var c=new Creature(parent,g,shader);
                    float angle=forms?examples[i].Angle:42;
                    float elevation=forms?examples[i].Elevation:13;
                    if(wing || paths && g[Branch.CrescentWings]>0)
                    {
                        for(int f=0;f<WingPreviewFrame(part);f++)c.Animate(1/30f,MotionSpeed.Fast,null,1,1);
                    }
                    else if(aspects)c.Animate(1/30f,MotionSpeed.Idle,null,1,1);
                    if(variations)
                    {
                        var motion=g.HasChanges(Modifier.HeadTurn) || g.HasChanges(Modifier.LeadStep)
                            ?MotionSpeed.Idle:g.CanFly?MotionSpeed.Fast:MotionSpeed.Slow;
                        for(int tick=0;tick<24;tick++)c.Animate(1/30f,motion,null,1,1);
                    }
                    Vector3 center=Vector3.zero;
                    float size=0;
                    if(!forms)
                    {
                        switch(Catalogue.Get(part).Slot)
                        {
                            case Slot.Eyes: center=new Vector3(0,.92f,-.79f);size=.75f;angle=0;break;
                            case Slot.Ears: center=new Vector3(0,1.42f,-.28f);size=Max(c.Bounds.size.x*.54f,c.Bounds.max.y-1.25f);angle=3;break;
                            case Slot.Mouth:
                                angle=part==Trait.ArmCrown?54:24;
                                if(part!=Trait.ArmCrown){center=new Vector3(0,.68f,-1.15f);size=part==Trait.Trunk?1.02f:.77f;}
                                break;
                            case Slot.Crown:
                                if(part==Trait.Tusks){center=new Vector3(0,.61f,-1.22f);size=.89f;angle=15;break;}
                                if(part==Trait.Antlers){angle=18;break;}
                                center=new Vector3(0,1.74f,-.31f);size=1.12f;angle=19;break;
                            case Slot.Feet:
                                center=new Vector3(.55f,.25f,-.72f);size=.52f;angle=27;
                                if(part==Trait.RaptorFeet){center=new Vector3(.43f,.391f,0);size=1.137f;angle=68;}
                                break;
                            case Slot.Legs: center=new Vector3(0,.67f,-.22f);size=Max(.88f,c.Bounds.size.x*.57f);break;
                            case Slot.Tail: angle=part==Trait.SpiritTails?148:80;break;
                            case Slot.Sides: angle=part==Trait.MantleFins?46:16;elevation=part==Trait.MantleFins?48:13;break;
                            case Slot.Back: angle=74;break;
                            case Slot.Marking: case Slot.Skin: angle=58;break;
                            case Slot.Head: angle=51;break;
                            case Slot.Neck: angle=73;break;
                            case Slot.Build: angle=61;elevation=part==Trait.Sinuous?48:14;break;
                        }
                    }
                    if(paths)
                    {
                        if(part==Trait.Beak || part==Trait.Fangs || part==Trait.Tusks)
                        {
                            angle=56;size=part==Trait.Tusks?1.50f:1.32f;center=new Vector3(0,.74f,-1.37f);
                        }
                        if(part==Trait.Feelers||part==Trait.Horn)
                        {size=0;angle=18;}
                        if(Catalogue.Get(part).Slot==Slot.Legs || Catalogue.Get(part).Slot==Slot.Ears)
                        {size=0;angle=24;elevation=25;}
                        if(Catalogue.Get(part).Slot==Slot.Back) elevation=23;
                        if(part==Trait.Maw || part==Trait.Snout || part==Trait.Plates || part==Trait.HighNeck)
                        {size=0;angle=part==Trait.Plates?63:56;elevation=part==Trait.Plates?28:12;}
                        if(part==Trait.Talons){size=0;angle=38;elevation=12;}
                        if(part==Trait.PlumeTail){angle=Branches.All[i].Id==Branch.EyeFan?17:75;elevation=19;}
                        if(g[Branch.RayBody]>0){angle=37;elevation=55;}
                        if(g[Branch.Rorqual]>0){angle=52;elevation=22;}
                        if(g[Branch.BaleenHead]>0){angle=38;elevation=28;}
                        if(g[Branch.FlukeTail]>0){angle=138;elevation=49;}
                        if(g[Branch.CobraHood]>0){angle=25;elevation=14;}
                        if(g[Branch.ViperHead]>0){angle=51;elevation=39;}
                    }
                    if(!forms && (part==Trait.Coil || part==Trait.ButtonSnout ||
                        part==Trait.Filaments ||
                        part==Trait.TuftTail))
                    {
                        size=0;
                        angle=part==Trait.TuftTail?64:part==Trait.Coil?48:27;
                    }
                    if(paths && Branches.All[i].Id==Branch.SpearBeak){size=0;angle=64;}
                    if(!forms && g.CanFly){angle=42;elevation=14;}
                    if(paths && g[Branch.CrescentWings]>0){angle=19;elevation=42;}
                    if(!forms && part==Trait.Barbels){angle=18;elevation=22;size=0;}
                    if(!forms && part==Trait.VeiledFins){angle=37;elevation=48;size=0;}
                    if(!forms && part==Trait.ForkedTail){angle=55;elevation=24;size=0;}
                    var rot=Quaternion.Euler(elevation,-angle,0);
                    bool blade=!forms && !aspects && part==Trait.CranialBlade;
                    if(blade)
                    {
                        rot=Quaternion.Euler(CrownAspectValidation.View(part,g.Path(part)?.Id));
                        size=0;
                    }
                    if(skin)
                    {
                        // Keep the whole underlying coat behind the relief.
                        // Cropping to local attachments would leave holes
                        // between the overlapping vanes, folds or scales.
                        rot=Quaternion.Euler(24,-54,0);
                    }
                    else if(aspects)
                    {
                        // A three-quarter view keeps the ruff open. Turn further
                        // for the curtains of the flowing mane, foreshortening
                        // Aurora's long wake so its roots remain legible.
                        bool aurora=AspectBranches.All[i].Id==AspectBranch.Aurora;
                        rot=part switch {
                            Trait.Wings or Trait.BatWings=>Quaternion.Euler(94,-9,18),
                            Trait.MothWings=>Quaternion.Euler(19,6,12),
                            Trait.Shell=>Quaternion.Euler(28,-48,0),
                            _ when back=>BackAspectValidation.View(part,variant),
                            _ when fin=>SideAspectValidation.View((FinProfile)profile),
                            _ when ear=>EarAspectValidation.View((EarProfile)profile),
                            _ when crown=>Quaternion.Euler(CrownAspectValidation.View(part,variant)),
                            _ when foot=>Quaternion.Euler(20,19,0),
                            Trait.Maw=>Quaternion.Euler(-10,-28,0),
                            Trait.Barbels=>Quaternion.Euler(31,-22,0),
                            Trait.ArmCrown=>Quaternion.Euler(19,-46,0),
                            Trait.Coil or Trait.Beak=>Quaternion.Euler(12,-56,0),
                            _ when mouth=>Quaternion.Euler(12,-32,0),
                            _ when variant.HasValue=>Quaternion.Euler(TailAspectValidation.VariantView(variant.Value)),
                            Trait.SpiritTails=>Quaternion.Euler(16,-174,0),
                            Trait.PlumeTail=>Quaternion.Euler(52,-124,0),
                            Trait.ForkedTail=>Quaternion.Euler(24,-58,0),
                            _ when tail=>Quaternion.Euler(12,-111,0),
                            Trait.Mane=>Quaternion.Euler(12,aurora?-22:-34,0),
                            Trait.FlowMane=>Quaternion.Euler(16,aurora?-30:-58,0),
                            _=>Quaternion.Euler(12,-51,0)
                        };
                        bool fitted=mane || tail || crown || shell || back || mouth;
                        bool paired=wing || fin || ear || foot;
                        if(fitted || paired)c.Root.GetComponent<SkinnedMeshRenderer>().BakeMesh(posed);
                        if(paired)
                        {
                            // The first Strider range contains the front limb.
                            // Aspect coverage isolates its foot from the leg.
                            var attachment=foot?Trait.Striders:part;
                            var span=System.Linq.Enumerable.First(c.AttachmentRanges(),b=>b.part==attachment);
                            (center,size)=IsolateAspect(c.Model,rot,true,posed,span.first,span.end);
                        }
                        else (center,size)=IsolateAspect(c.Model,rot,fitted,fitted?posed:null,tail:tail?c:null);
                    }
                    if(size==0)
                    {
                        var inverse=Quaternion.Inverse(rot);
                        Vector3 low=Vector3.one*999,high=-low;
                        // Wing joints may already be folded into their carried
                        // pose. Measure the rendered silhouette of that pose.
                        var surface=c.Model;
                        if(variations || g.CanFly || skin)
                        {
                            c.Root.GetComponent<SkinnedMeshRenderer>().BakeMesh(posed);
                            surface=posed;
                        }
                        var vertices=surface.vertices;
                        if(blade)
                        {
                            // Frame both plates of a twin crest. Keep the
                            // skull visible at the root for scale and direction.
                            var crest=new List<Vector3>();
                            foreach(var span in c.AttachmentRanges())
                                if(span.part==part)
                                    for(int j=span.first;j<span.end;j++)crest.Add(vertices[j]);
                            vertices=crest.ToArray();
                        }
                        foreach(var point in vertices)
                        {
                            var p=inverse*point;
                            low=Vector3.Min(low,p);
                            high=Vector3.Max(high,p);
                        }
                        center=rot*((low+high)*.5f);
                        size=Max((high.x-low.x)/camera.aspect,high.y-low.y)*(forms?.524f:.549f);
                        if(blade)center-=rot*Vector3.up*(.16f*size);
                        if(!forms && (blade || part==Trait.Antlers || g.CanFly || skin))
                        {
                            // Keep the outlying points inside the round tile's feathered edge.
                            foreach(var point in vertices)
                            {
                                Vector2 offset=inverse*(point-center);
                                size=Max(size,offset.magnitude/.89f);
                            }
                        }
                    }
                    camera.transform.SetPositionAndRotation(center-rot*Vector3.forward*Max(22,c.Bounds.size.magnitude),rot);
                    camera.orthographicSize=size;
                    if(variations && g.Has(Trait.Sinuous) && g.Swims)FrameSwimmer(camera);
                    camera.Render();
                    RenderTexture.active=target;
                    int tile=paths?(int)Branches.All[i].Id:i;
                    sheet.ReadPixels(new Rect(0,0,w,h),(tile%columns)*w,(rows-1-tile/columns)*h,false);
                    painted.Add(tile);
                }
                if(!forms)
                {
                    var data=sheet.GetPixels32();
                    foreach(int tile in painted)
                    for(int y=0;y<h;y++)
                    for(int x=0;x<w;x++)
                    {
                        int j=((rows-1-tile/columns)*h+y)*sheet.width+tile%columns*w+x;
                        float u=(x+.5f)/w-.5f;
                        float v=(y+.5f)/h-.5f;
                        data[j].a=(byte)(data[j].a*(1-Tints.Ease(.451f,.488f,Sqrt(u*u+v*v))));
                    }
                    sheet.SetPixels32(data);
                }
                sheet.Apply();
                string filename=(aspectPart switch {
                    Trait.Shell=>(profile==1?"Sea":"")+(variant?.ToString()??"Shell")+"Paths",
                    _ when fin=>(FinProfile)profile+"FinPaths",
                    _ when ear=>(EarProfile)profile+"EarPaths",
                    _ when back && variant==Branch.Rorqual=>"WhaleDorsalPaths",
                    _ when variant.HasValue=>variant.Value+"Paths",
                    _ when tail || back || mouth || foot || skin=>aspectPart.Value+"Paths",
                    Trait.Antlers=>"AntlerPaths",
                    _ when crown && aspectPart!=Trait.Horn=>aspectPart.Value+"Paths",
                    Trait.Mane=>"ManePaths",
                    Trait.FlowMane=>"FlowManePaths",
                    Trait.Wings=>"FeatherPaths",
                    Trait.BatWings=>"MembranePaths",
                    Trait.MothWings=>"LobePaths",
                    _=>aspects?"AspectPaths":variations?"Variations":forms?"Portraits":paths?"Paths":"Parts"
                })+".png";
                File.WriteAllBytes(Path.Combine(output,filename),sheet.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=null;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(posed);
            }
        }
    }
}
