using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace Wildform.EditorTools
{
    public static class AspectBranchValidation
    {
        static void Check(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException("Aspect branch "+message);
        }

        internal static void Rules()
        {
            int cases=0;
            var empty=new Genome();
            Check(AspectBranches.All.Length==2*Aspects.All.Length &&
                AspectBranches.All.Select(p=>p.Id).Distinct().Count()==AspectBranches.All.Length,"path identities");
            foreach(var a in Aspects.All)
            {
                var paths=AspectBranches.For(a);
                Check(paths.Length==2 && paths.All(p=>p.Parent==a && AspectBranches.Get(p.Id)==p),a+" choices");
                foreach(var part in Catalogue.Groups.SelectMany(g=>g))
                {
                    var baseForm=empty.With(part,2);
                    var root=baseForm.WithAspect(part,a,5);
                    foreach(var path in paths)
                    {
                        var add=new DesignStep(part,path.Id,1);
                        Check(!add.CanApply(baseForm) && !add.CanApply(root.WithAspect(part,a,4)) &&
                            !add.CanApply(root.WithAspect(part,a==Aspect.Fire?Aspect.Moon:Aspect.Fire,5)),part+" lock");
                        if(!Aspects.Supports(part))
                        {
                            Check(!add.IsValid && root.WithAspectBranch(part,path.Id,3)==root,part+" incompatible");
                            continue;
                        }
                        var g=root;
                        for(int n=1;n<=AspectBranches.MaxRank;n++)
                        {
                            var next=add.Apply(g);
                            Check(next[part]==2 && next.AspectRank(part)==5 && next.AspectOf(part)==a &&
                                next.AspectBranchOf(part)==path.Id && next.AspectBranchRank(part)==n &&
                                next.Count==2 && next.AspectCount==1 && next.Growth==7+n &&
                                next.WithAspect(part,a,5)==next && next.WithAspectBranch(part,path.Id,n-1).Matches(g) &&
                                next.With(part,0).Empty && next.WithAspect(part,a,4).AspectBranchOf(part)==AspectBranch.None,
                                part+" "+path.Id+" step "+n);
                            Check(CreatureCode.TryDecode(CreatureCode.Encode(next),out var copy) && next.Matches(copy) &&
                                copy.WithAspectBranch(part,path.Id,0).Matches(root),part+" "+path.Id+" import");
                            g=next;
                            cases++;
                        }
                        var sibling=paths[0]==path?paths[1].Id:paths[0].Id;
                        var swap=g.WithAspectBranch(part,sibling,2);
                        Check(swap.AspectBranchOf(part)==sibling && !add.CanApply(g) &&
                            swap.WithAspectBranch(part,path.Id,0)==swap && swap.AspectBranchRank(part)==2 &&
                            !new DesignStep(part,path.Id,-1).CanApply(swap),part+" sibling replacement");
                        var replay=g;
                        foreach(var step in g.StepsTo(swap))replay=step.Apply(replay);
                        Check(replay.Matches(swap),part+" sibling replay");
                    }
                }
            }
            var mixed=empty.Equip(Trait.Wings).Equip(Trait.Tail).WithAspect(Trait.Wings,Aspect.Moon,5)
                .WithAspect(Trait.Tail,Aspect.Moon,5).WithAspectBranch(Trait.Wings,AspectBranch.Aurora,3)
                .WithAspectBranch(Trait.Tail,AspectBranch.Eclipse,5);
            var code=CreatureCode.Encode(mixed);
            Check(CreatureCode.TryDecode(code,out var parsed) && mixed.Matches(parsed) &&
                parsed.With(Trait.Wings,0).AspectBranchOf(Trait.Tail)==AspectBranch.Eclipse &&
                parsed.Equip(Trait.MothWings).AspectBranchRank(Trait.Wings)==0,"two independent sockets");
            var prefix=code.Substring(0,code.LastIndexOf('~')+1);
            foreach(string suffix in new[]{"V","V0000","V00","VZZZZ","V1U2","V1U2U","V1U2S0","V000!"})
                Check(!CreatureCode.TryDecode(prefix+suffix,out _),"damaged data "+suffix);
            // An exported pre-branch Aurelith is an important migration case.
            const string legacy="WF1:05300005150040000000000000000000000400000000050000000050000000000000000000500000400000000400300000050000000000000000000000000~00050000000000000000500000000000000000000000000000000000000000000000000000000055000000000~0U000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000~MSv8BAwYUAAL_AQEAAPwADf8CAQUAAgcC__4A-_0BC_wAAAsCAAH9Bw0IDgMAAgMABgYAAAAAAAAAAAAA3vv0JAAOFBQTFRIUBhD-";
            Check(CreatureCode.TryDecode(legacy,out var old) && old.AspectBranchOf(Trait.Mane)==AspectBranch.Aurora &&
                old.AspectOf(Trait.Antlers)==Aspect.Sun && old[Modifier.HairSilver]==19 && old[Modifier.LeadStep]==16 &&
                !old.HasChanges(Modifier.HairTrail) && CreatureCode.TryDecode(CreatureCode.Encode(old),out var migrated) &&
                old.Matches(migrated),"previous mane save");
            Debug.Log($"Wildform aspect paths passed. {cases} independently editable branch ranks.");
        }

        [MenuItem("Wildform/Check all aspect paths")]
        public static void Models()
        {
            Rules();
            CheckModels(false);
        }

        // The two fitted antlers carry the entire design. A detached effect
        // inherits its source's UV4 ownership but lies outside both sockets.
        static void CheckAntlers(Transform parent,Shader shader,bool sample)
        {
            const Trait part=Trait.Antlers;
            const int antler=14,glint=17,dew=15; // UV5 material IDs in AspectDetails.cs
            var points=new List<Vector3>();
            var regions=new List<Vector4>();
            var details=new List<Vector4>();
            var choices=new List<Vector2>();
            var shapes=new HashSet<ulong>();
            int count=0;

            int Inspect(Genome g,string style)
            {
                var aspect=g.AspectOf(part);
                var path=g.AspectBranchOf(part);
                bool sunPool=aspect==Aspect.Sun && g.AspectRank(part)>=3;
                string label=$"{style} {aspect} {g.AspectRank(part)} {path} {g.AspectBranchRank(part)} reach {g[Modifier.BeamReach]}";
                using var animal=new Creature(parent,g,shader);
                var model=animal.Model;
                var rack=animal.AttachmentRanges().Where(b=>b.part==part).ToArray();
                Check(rack.Length==2,"antler sockets "+label);
                Check(!model.HasVertexAttribute(VertexAttribute.TexCoord7),"antler orbit "+label);
                model.GetVertices(points);
                model.GetUVs(4,regions);
                model.GetUVs(5,details);
                if(path!=AspectBranch.None)model.GetUVs(6,choices);
                Check(points.Count==regions.Count && points.Count==details.Count &&
                    (path==AspectBranch.None || points.Count==choices.Count),"antler channels "+label);
                var bones=animal.Root.GetComponent<SkinnedMeshRenderer>().bones;
                var head=model.bindposes[Array.FindIndex(bones,b=>b.name=="Head")];
                var owner=new Vector4((int)aspect,g.AspectRank(part)/(float)Catalogue.MaxRank,1+(int)part,1);
                var branch=new Vector2((int)path,g.AspectBranchRank(part)/(float)AspectBranches.MaxRank);
                int owned=regions.Count(v=>v.w>0 && Mathf.Abs(v.z/v.w-owner.z)<.001f);
                Check(owned==rack.Sum(b=>b.end-b.first),"detached antler effect "+label);

                // Ignore moving light when comparing the bone itself. Two
                // ranks must differ even after removing every drop and spark.
                ulong hash=14695981039346656037UL;
                int solid=0;
                Vector3 center=Vector3.zero;
                for(int side=0;side<2;side++)
                {
                    var range=rack[side];
                    var sum=Vector3.zero;
                    int n=0;
                    bool lit=false,dripping=false;
                    for(int i=range.first;i<range.end;i++)
                    {
                        var p=head.MultiplyPoint3x4(points[i]);
                        if(!float.IsFinite(p.sqrMagnitude+details[i].sqrMagnitude) || regions[i]!=owner ||
                            path!=AspectBranch.None && choices[i]!=branch)
                            throw new InvalidOperationException("Antler geometry or ownership "+label);
                        float material=details[i].x;
                        if(material!=antler)
                        {
                            if(sunPool && material==glint)lit=true;
                            else if(path==AspectBranch.Starfall && material==dew)dripping=true;
                            else throw new InvalidOperationException("Unexpected antler material "+material+" "+label);
                            continue;
                        }
                        unchecked{hash=(hash^(uint)p.GetHashCode())*1099511628211UL;}
                        sum+=p;
                        n++;
                    }
                    Check(n>0 && (side==0 || n==solid),"unbalanced antler detail "+label);
                    if(path==AspectBranch.Starfall)
                        Check(lit && dripping,"missing Starfall pool or rivulets "+label);
                    if(side==0)
                    {
                        solid=n;
                        center=sum/n;
                        center.x=-center.x;
                    }
                    else Check(center.x>0 && Vector3.Distance(center,sum/n)<.005f,"off-center antlers "+label);
                }
                Check(shapes.Add(hash),"unchanged solid antlers "+label);
                count++;
                return solid;
            }

            void Pair(Genome g,string style)
            {
                int shortBeam=Inspect(g.With(Modifier.BeamReach,0),style);
                Check(shortBeam==Inspect(g.With(Modifier.BeamReach,20),style),
                    $"lost detail at zero reach {style} {g.AspectOf(part)} {g.AspectBranchOf(part)}");
            }
            var stag=new Genome().With(part,5);
            foreach(var (style,design) in new[]{("Stag",stag),("Spiked",stag.With(Branch.SpikedAntlers,5)),
                ("Palmate",stag.With(Branch.PalmateAntlers,5))})
            {
                shapes.Clear();
                foreach(var aspect in Aspects.All)
                {
                    // Release builds sample the mature designs. The full
                    // editor study checks every intermediate growth step.
                    var root=design.WithAspect(part,aspect,AspectBranches.UnlockRank);
                    for(int r=sample?Catalogue.MaxRank:1;r<=Catalogue.MaxRank;r++)
                        Pair(root.WithAspect(part,aspect,r),style);
                    foreach(var path in AspectBranches.For(aspect))
                    for(int r=sample?AspectBranches.MaxRank:1;r<=AspectBranches.MaxRank;r++)
                        Pair(root.WithAspectBranch(part,path.Id,r),style);
                }
            }
            shapes.Clear();
            var aurelith=Variations.All.First(f=>f.Name=="Aurelith").Genome;
            int original=Inspect(aurelith,"Aurelith");
            foreach(int reach in new[]{0,1})
                Check(original==Inspect(aurelith.With(Modifier.BeamReach,reach),"Aurelith"),"Aurelith detail at reach "+reach);
            Debug.Log($"Wildform antler aspects passed. {count} fitted designs.");
        }

        [MenuItem("Wildform/Check mane aspects")]
        public static void Manes()=>CheckModels(false,manesOnly:true);

        static void CheckManes(Transform parent,Shader shader,Mesh baked,bool sample)
        {
            // Shared Detail indices from AspectDetails.cs.
            const int aurora=16,lockMaterial=40,veil=41,light=42,vine=43,glacier=44,rime=45,shadow=46;
            var points=new List<Vector3>();
            var regions=new List<Vector4>();
            var details=new List<Vector4>();
            var choices=new List<Vector2>();
            var shapes=new Dictionary<ulong,string>();
            var delta=Array.Empty<Vector3>();
            int count=0;

            void Inspect(Creature animal,Trait part)
            {
                var g=animal.Genes;
                var path=g.AspectBranchOf(part);
                string label=$"{part} {g.AspectOf(part)} {g.AspectRank(part)} {path} {g.AspectBranchRank(part)}";
                var model=animal.Model;
                var hair=animal.AttachmentRanges().Where(b=>b.part==part).ToArray();
                Check(hair.Length>0 && !model.HasVertexAttribute(VertexAttribute.TexCoord7),"mane sockets or orbit "+label);
                model.GetVertices(points);
                model.GetUVs(4,regions);
                model.GetUVs(5,details);
                if(path!=AspectBranch.None)model.GetUVs(6,choices);
                Check(regions.Count==points.Count && details.Count==points.Count &&
                    (path==AspectBranch.None || choices.Count==points.Count),"mane channels "+label);
                var owner=new Vector4((int)g.AspectOf(part),g.AspectRank(part)/(float)Catalogue.MaxRank,1+(int)part,1);
                var branch=new Vector2((int)path,g.AspectBranchRank(part)/(float)AspectBranches.MaxRank);
                Check(regions.Count(v=>v.w>0)==hair.Sum(b=>b.end-b.first),"detached mane effect "+label);

                // A new veil or set of sparks cannot stand in for a change to
                // the locks. Verify both the final shape and its growth frame.
                int growth=model.GetBlendShapeIndex("Growth");
                Check(growth>=0,"missing growth "+label);
                if(delta.Length!=points.Count)delta=new Vector3[points.Count];
                model.GetBlendShapeFrameVertices(growth,0,delta,null,null);
                ulong hash=14695981039346656037UL;
                bool changed=false,trail=false,film=false;
                bool ice=false,plant=false,mist=false,tendrils=false;
                foreach(var b in hair)
                for(int i=b.first;i<b.end;i++)
                {
                    var p=points[i];
                    if(!float.IsFinite(p.sqrMagnitude+details[i].sqrMagnitude+delta[i].sqrMagnitude) ||
                        regions[i]!=owner || path!=AspectBranch.None && choices[i]!=branch)
                        throw new InvalidOperationException("Mane geometry or ownership "+label);
                    float material=details[i].x;
                    trail|=material==aurora;
                    film|=material==veil || material==light;
                    plant|=material==vine;
                    ice|=material==glacier;
                    mist|=material==rime;
                    tendrils|=material==shadow;
                    if(material is not (lockMaterial or glacier or shadow))continue;
                    changed|=delta[i].sqrMagnitude>1e-10f;
                    unchecked{hash=(hash^(uint)p.GetHashCode())*1099511628211UL;}
                }
                Check(changed,"no solid lock growth "+label);
                Check(trail==(path==AspectBranch.Aurora),"Aurora trail "+label);
                Check((film || trail || mist)==(model.subMeshCount==2),"mane film "+label);
                Check(ice==(path==AspectBranch.Glacier),"glacial surface "+label);
                Check(tendrils==(path==AspectBranch.Eclipse),"shadow tendrils "+label);
                if(g.AspectOf(part)==Aspect.Bloom)
                    Check(!film && !mist && (g.AspectRank(part)<3 || plant),"rooted vines "+label);
                if(g.AspectOf(part)==Aspect.Frost && path==AspectBranch.None)
                    Check(!film && (g.AspectRank(part)<3 || mist),"cold air "+label);
                if(tendrils)Check(!film && !mist,"Eclipse plume "+label);
                if(shapes.TryGetValue(hash,out var other))
                    throw new InvalidOperationException($"Identical solid locks in {label} and {other}");
                shapes.Add(hash,label);

                var skin=animal.Root.GetComponent<SkinnedMeshRenderer>();
                for(int i=0;i<=6;i++)
                {
                    animal.Animate(.05f,i==0?MotionSpeed.Idle:MotionSpeed.Fast,part,i/6f,i/6f);
                    if(i%3!=0)continue;
                    float weight=skin.GetBlendShapeWeight(growth);
                    Check(i==0?weight==100:i==6?weight==0:weight>0 && weight<100,"growth weight "+label);
                    skin.BakeMesh(baked);
                    baked.GetVertices(points);
                    foreach(var p in points)
                        if(!float.IsFinite(p.sqrMagnitude))throw new InvalidOperationException("Mane pose "+label);
                }
                if(!sample && tendrils && g.AspectBranchRank(part)==AspectBranches.MaxRank)
                    CheckGrasp(animal,skin,label);
                count++;
            }

            // Measure the turn along each tendril in the root's frame. A
            // nod or a swaying neck must not count as curling at the tip.
            void CheckGrasp(Creature animal,SkinnedMeshRenderer skin,string label)
            {
                var roots=skin.bones.Where(t=>t.name.StartsWith("Eclipse ",StringComparison.Ordinal) &&
                    t.name.EndsWith(".0",StringComparison.Ordinal)).ToArray();
                Check(roots.Length>1,"missing tendrils "+label);
                var ends=new Transform[roots.Length];
                var open=new bool[roots.Length];
                var curled=new bool[roots.Length];
                for(int i=0;i<roots.Length;i++)
                {
                    var tip=roots[i];
                    while(tip.childCount==1)tip=tip.GetChild(0);
                    ends[i]=tip.parent;
                }
                bool staggered=false;
                for(int frame=0;frame<300;frame++)
                {
                    animal.Animate(.04f,MotionSpeed.Idle,null,1,1);
                    bool reaching=false,grasping=false;
                    for(int i=0;i<roots.Length;i++)
                    {
                        float turn=Quaternion.Angle(roots[i].rotation,ends[i].rotation);
                        reaching|=turn<60;
                        grasping|=turn>130;
                        open[i]|=turn<60;
                        curled[i]|=turn>130;
                    }
                    staggered|=reaching && grasping;
                }
                Check(staggered && open.All(x=>x) && curled.All(x=>x),"tendril curl and release "+label);
            }

            // Each sibling grows from the same mature parent. Keep only the
            // last edit alive so the rig carries its motion through each step.
            void Series(Trait part,Creature start,Aspect aspect,AspectBranch path=AspectBranch.None)
            {
                bool core=path==AspectBranch.None;
                int last=core?Catalogue.MaxRank:AspectBranches.MaxRank;
                Creature current=null;
                try
                {
                    for(int rank=sample?last:1;rank<=last;rank++)
                    {
                        var g=core?start.Genes.WithAspect(part,aspect,rank):start.Genes.WithAspectBranch(part,path,rank);
                        var next=new Creature(parent,g,shader,current??start);
                        current?.Dispose();
                        current=next;
                        Inspect(next,part);
                    }
                    if(core)foreach(var option in AspectBranches.For(aspect))Series(part,current,aspect,option.Id);
                }
                finally{current?.Dispose();}
            }

            foreach(var part in new[]{Trait.Mane,Trait.FlowMane})
            {
                shapes.Clear();
                var g=new Genome().With(part,Catalogue.MaxRank).Equip(Trait.Striders);
                if(part==Trait.FlowMane)g=g.Equip(Trait.ArchNeck);
                using var plain=new Creature(parent,g,shader);
                if(plain.Model.HasVertexAttribute(VertexAttribute.TexCoord5))
                {
                    plain.Model.GetUVs(5,details);
                    Check(!details.Any(d=>d.x is aurora or lockMaterial or veil or light or vine or glacier or rime or shadow),"enchanted plain "+part);
                }
                foreach(var aspect in Aspects.All)Series(part,plain,aspect);
            }
            Debug.Log($"Wildform mane aspects passed. {count} distinct lock designs in {3*count} growth poses.");
        }

        // The release build samples every path on small, flowing, folded
        // and mirrored mounts. The menu command also checks all other parts.
        internal static void CheckModels(bool sample,bool manesOnly=false)
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var points=new List<Vector3>();
            var regions=new List<Vector4>();
            var choices=new List<Vector4>();
            var tangent=new List<Vector4>();
            var motion=new List<Vector4>();
            int count=0;
            try
            {
                var holder=new GameObject("Aspect paths");
                SceneManager.MoveGameObjectToScene(holder,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                CheckManes(holder.transform,shader,baked,sample);
                if(manesOnly)return;
                CheckAntlers(holder.transform,shader,sample);
                foreach(var part in Catalogue.Groups.SelectMany(g=>g))
                {
                    if(!Aspects.Supports(part))continue;
                    if(sample && part is not (Trait.KeenEyes or Trait.Wings or Trait.Antlers))continue;
                    var start=new Genome().With(part,sample?5:4);
                    var shapes=new HashSet<ulong>();
                    foreach(var path in AspectBranches.All)
                    {
                        var baseDesign=start.WithAspect(part,path.Parent,AspectBranches.UnlockRank);
                        for(int r=1;r<=AspectBranches.MaxRank;r++)
                        {
                            string label=part+" "+path.Id+" "+r;
                            var g=baseDesign.WithAspectBranch(part,path.Id,r);
                            using var animal=new Creature(holder.transform,g,shader);
                            var model=animal.Model;
                            model.GetUVs(4,regions);
                            model.GetUVs(6,choices);
                            model.GetVertices(points);
                            Check(choices.Count==points.Count && regions.Count==points.Count,"missing channels "+label);
                            bool bound=false;
                            bool moving=part is not (Trait.Antlers or Trait.Mane or Trait.FlowMane or Trait.Wings or Trait.BatWings or Trait.MothWings) &&
                                Catalogue.Get(part).Slot!=Slot.Eyes && (path.Id switch {
                                AspectBranch.Snowfall=>r>=3, AspectBranch.Eclipse=>r>=4,
                                AspectBranch.Daybreak=>r>=5, AspectBranch.Tempest=>true, _=>false
                            });
                            Check(model.HasVertexAttribute(VertexAttribute.TexCoord7)==moving,"orbit channel "+label);
                            if(moving)
                            {
                                model.GetUVs(7,motion);
                                model.GetTangents(tangent);
                                Check(motion.Count==points.Count && tangent.Count==points.Count &&
                                    motion.Exists(v=>v.w!=0),"empty orbit "+label);
                            }
                            ulong h=14695981039346656037UL;
                            for(int i=0;i<points.Count;i++)
                            {
                                if(!float.IsFinite(points[i].sqrMagnitude))throw new InvalidOperationException("shape "+label);
                                unchecked{h=(h^(uint)points[i].GetHashCode())*1099511628211UL;}
                                var owner=regions[i];
                                if(moving && motion[i].w!=0 && (owner.w<=.01f || choices[i].x!=0 ||
                                    !float.IsFinite(motion[i].sqrMagnitude+choices[i].sqrMagnitude+tangent[i].sqrMagnitude) ||
                                    Mathf.Abs(((Vector3)tangent[i]).sqrMagnitude-1)>.001f))
                                    throw new InvalidOperationException("orbit frame "+label);
                                if(choices[i].x==0)continue;
                                if(owner.w<=0 || Mathf.Abs(owner.z/owner.w-1-(int)part)>.001f ||
                                    Mathf.Abs(choices[i].x/owner.w-(int)path.Id)>.001f ||
                                    Mathf.Abs(choices[i].y/owner.w*AspectBranches.MaxRank-r)>.001f)
                                    throw new InvalidOperationException("foreign branch "+label);
                                bound=true;
                            }
                            Check(bound,"owner "+label);
                            Check(shapes.Add(h),"identical geometry "+label);
                            animal.Animate(.033f,MotionSpeed.Idle,null,1,1);
                            var skin=animal.Root.GetComponent<SkinnedMeshRenderer>();
                            void Pose()
                            {
                                skin.BakeMesh(baked);
                                baked.GetVertices(points);
                                foreach(var p in points)
                                    if(!float.IsFinite(p.sqrMagnitude))throw new InvalidOperationException("pose "+label);
                            }
                            Pose();
                            for(int i=1;i<=6;i++)animal.Animate(.05f,MotionSpeed.Fast,part,i/6f,1);
                            Pose();
                            count++;
                        }
                    }
                }
                Debug.Log($"Wildform aspect path designs passed. {count} unique shapes in {2*count} poses.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
