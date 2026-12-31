using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class TailAspectValidation
    {
        [MenuItem("Wildform/Check tail aspects")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var group=new GameObject("Tail comparison");
                SceneManager.MoveGameObjectToScene(group,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                foreach(var groupParts in Catalogue.Groups)
                foreach(var part in groupParts)
                {
                    if(Catalogue.Get(part).Slot!=Slot.Tail)continue;
                    Study(new Genome().With(part,5),part,group.transform,shader,baked);
                }
                var whale=Form.All.Single(f=>f.Genome[Branch.FlukeTail]>0);
                Study(whale.Genome,Trait.CrescentTail,group.transform,shader,baked);
                CheckSpiritClearance(group.transform,shader,baked);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [MenuItem("Wildform/Check tail variants")]
        public static void Variants()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var group=new GameObject("Tail variant comparison");
                SceneManager.MoveGameObjectToScene(group,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                int count=0;
                var failures=new List<Exception>();
                foreach(var variant in Branches.All)
                {
                    var part=variant.Parent;
                    if(Catalogue.Get(part).Slot!=Slot.Tail)continue;
                    // Test under real pelvis motion, wing tuck and swimming.
                    Genome FormOf(string name)=>Form.All.First(f=>f.Name==name).Genome;
                    var body=part switch {
                        Trait.PlumeTail=>FormOf("Phoenix"),
                        Trait.CrescentTail=>FormOf("Blue Whale"),
                        _=>FormOf("Kitsune").With(Trait.SpiritTails,0).With(Trait.Fur,0)
                    };
                    var basis=body.With(part,Catalogue.MaxRank).With(variant.Id,Catalogue.MaxRank)
                        .WithAspect(part,Aspect.None,0);
                    if(basis[variant.Id]!=Catalogue.MaxRank)throw new InvalidOperationException("Missing "+variant.Id);
                    try { Study(basis,part,group.transform,shader,baked,variant.Id); }
                    catch(InvalidOperationException e)
                    {
                        failures.Add(e);
                        Debug.LogError(e.Message);
                    }
                    count++;
                }
                if(failures.Count>0)throw new AggregateException(failures);
                Debug.Log($"Wildform {count} tail variants passed.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        // A high resting brush may roll under the feet many beats into a
        // gallop. Use the full Kitsune fan and follow the return to rest.
        static void CheckSpiritClearance(Transform parent,Shader shader,Mesh baked)
        {
            const Trait part=Trait.SpiritTails;
            var fox=Form.All.Single(f=>f.Name=="Kitsune").Genome.With(part,5);
            var points=new List<Vector3>();
            var owners=new List<Vector4>();
            float minimum=float.PositiveInfinity;
            int frames=0;
            void RunCycle(Genome g)
            {
                using var c=new Creature(parent,g,shader);
                var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                c.Model.GetUVs(4,owners);
                var visible=TailOutline.Selection(owners,part,c);
                var indices=new List<int>();
                for(int j=0;j<visible.Length;j++)
                    if(visible[j])indices.Add(j);
                if(indices.Count==0)throw new InvalidOperationException("Missing Spirit tail surfaces");
                for(int tick=0;tick<240;tick++)
                {
                    c.Animate(1/24f,tick<28 || tick>196?MotionSpeed.Idle:MotionSpeed.Fast,null,1,1);
                    renderer.BakeMesh(baked);
                    baked.GetVertices(points);
                    var world=c.Root.localToWorldMatrix;
                    foreach(int j in indices)
                    {
                        float y=world.MultiplyPoint3x4(points[j]).y;
                        if(!float.IsFinite(y) || y<-.002f)
                            throw new InvalidOperationException($"Spirit tail clearance {g.AspectOf(part)} {g.AspectBranchOf(part)} frame {tick} at {y}");
                        minimum=Mathf.Min(minimum,y);
                    }
                    frames++;
                }
            }
            foreach(var family in Aspects.All)
            {
                var mature=fox.WithAspect(part,family,Catalogue.MaxRank);
                RunCycle(mature);
                foreach(var path in AspectBranches.For(family))
                    RunCycle(mature.WithAspectBranch(part,path.Id,AspectBranches.MaxRank));
            }
            Debug.Log($"Wildform Spirit tail clearance passed. {frames} frames, minimum height {minimum:F4}.");
        }

        internal static Vector3 VariantView(Branch variant)=>variant switch {
            Branch.SpikedTail=>new Vector3(35,-126),
            Branch.ElongatedTail=>new Vector3(19,-110),
            Branch.ClubTail=>new Vector3(29,-112),
            Branch.SpearTail=>new Vector3(37,-124),
            Branch.PaddleTail=>new Vector3(17,-108),
            Branch.Stinger=>new Vector3(16,-106),
            Branch.Rattle=>new Vector3(23,-108),
            Branch.EyeFan=>new Vector3(10,-179),
            Branch.FlukeTail=>new Vector3(65,-110),
            _=>new Vector3(16,-103)
        };

        [MenuItem("Wildform/Check aquatic attachments")]
        public static void CheckAquaticAttachments()
        {
            SurfaceValidation.Check(Slot.Barbels,false);
            SurfaceValidation.Check(Slot.Sides,false,Trait.VeiledFins);
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var root=new GameObject("Forked tail study");
                SceneManager.MoveGameObjectToScene(root,scene);
                Study(new Genome().With(Trait.ForkedTail,5),Trait.ForkedTail,root.transform,
                    Resources.Load<Shader>("Wildform/Porcelain"),baked);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        internal static void Study(Genome basis,Trait part,Transform parent,Shader shader,Mesh baked,Branch? variant=null)
        {
            const int dock=53,fiber=56,blade=60,scale=61,tideFilm=78; // Detail IDs in AspectDetails
            bool Trim(float material)=>material>dock && material<=scale || material==tideFilm;
            var points=new List<Vector3>();
            var parameters=new List<Vector4>();
            var marks=new List<Vector4>();
            var owners=new List<Vector4>();
            var shapes=new HashSet<(int pose,int section,ulong shape)>();
            string label=variant?.ToString()??(basis[Branch.FlukeTail]>0?"Flukes":part.ToString());

            bool tuft=part==Trait.TuftTail;
            var locks=new HashSet<(int pose,ulong shape)>();
            var outlines=new List<(string name,bool[] rest,bool[] travel,Quaternion[] motion)>();
            float closest=0;
            // View the spread of a fan, the face of the blade, or the
            // planform of a whale fluke. The second view follows a turn.
            var view=basis[Branch.FlukeTail]>0?new Vector3(60,-115):part switch {
                Trait.SpiritTails=>new Vector3(24,-178),
                Trait.PlumeTail=>new Vector3(48,-133),
                Trait.CrescentTail or Trait.FanTail=>new Vector3(9,-109),
                Trait.ForkedTail=>new Vector3(22,-56),
                _=>new Vector3(18,-109)
            };

            if(variant!=null)view=VariantView(variant.Value);

            void Inspect(Creature c)
            {
                var g=c.Genes;
                int tipMaterial=g.AspectBranchOf(part)==AspectBranch.Orchard?blade:fiber;
                string stage=$"{label} {g.AspectOf(part)} {g.AspectRank(part)} {g.AspectBranchOf(part)} {g.AspectBranchRank(part)}";
                void Require(bool ok,string reason)
                {
                    if(!ok)throw new InvalidOperationException(stage+" "+reason);
                }
                var model=c.Model;
                model.GetUVs(0,parameters);
                model.GetUVs(4,owners);
                model.GetUVs(5,marks);
                Require(marks.Count==model.vertexCount && owners.Count==marks.Count && parameters.Count==marks.Count,"missing tail data");
                Require(!model.HasVertexAttribute(VertexAttribute.TexCoord7),"detached effect");
                Require(model.GetBlendShapeIndex("Growth")>=0,"missing growth");
                // The last attachment is the continuous loft. Its signed
                // section coordinate survives changes of skin and material.
                // Whale flukes share the loft but restart the coordinate.
                var shaft=c.AttachmentRanges().Last(r=>r.part==part);
                float Station(int j)=>Mathf.Abs(parameters[j].w);
                int stockEnd=shaft.end;
                if(g[Branch.FlukeTail]>0)
                {
                    stockEnd=shaft.first+1;
                    while(stockEnd<shaft.end && Station(stockEnd)>=Station(stockEnd-1))stockEnd++;
                    Require(stockEnd<shaft.end && Station(stockEnd-1)>.99f,"missing fluke transition");
                }
                bool Stock(int j)=>j>=shaft.first && j<stockEnd;
                bool Root(int j)=>Stock(j) && Station(j)<=.12f;
                int count=0;
                for(int j=0;j<marks.Count;j++)
                {
                    if(marks[j].x!=dock && !Trim(marks[j].x))continue;
                    var owner=owners[j];
                    Require(owner.w>(marks[j].x==dock?0:.9f) && Mathf.RoundToInt(owner.z/owner.w)==1+(int)part,"unbound surface");
                    if(Trim(marks[j].x))count++;
                }
                Require(count>0,"no fitted surfaces");

                var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                // The Aurora tail must really transmit the background.
                // Changing RGB on a depth-writing mesh cannot do that.
                if(g.AspectBranchOf(part)==AspectBranch.Aurora)
                {
                    Require(model.subMeshCount==2,"missing translucent tail");
                    var film=renderer.sharedMaterials[1];
                    Require(film.GetFloat("_WriteDepth")==0 &&
                        film.GetFloat("_Source")==(int)BlendMode.One &&
                        film.GetFloat("_Destination")==(int)BlendMode.OneMinusSrcAlpha &&
                        !film.GetShaderPassEnabled("ShadowCaster"),"opaque veil material");
                    var layer=model.GetTriangles(1);
                    Require(Array.Exists(layer,j=>Trim(marks[j].x)),"missing tail on film");
                    Require(Array.Exists(model.GetTriangles(0),Root) && !Array.Exists(layer,Root),"missing solid dock");
                    if(g.AspectBranchRank(part)==AspectBranches.MaxRank)
                    {
                        const int veil=16,dust=62;
                        Require(Array.Exists(layer,j=>marks[j].x==veil),"missing woven light");
                        Require(Array.Exists(layer,j=>marks[j].x==dust),"missing drifting dust");
                    }
                }
                bool mature=g.AspectBranchOf(part)==AspectBranch.None?
                    g.AspectRank(part)==Catalogue.MaxRank:g.AspectBranchRank(part)==AspectBranches.MaxRank;
                int[] triangles=mature?model.triangles:null;
                bool[] rest=null;
                // Compare changes in joint angle, independent of the skin
                // and of any fixed difference in the bind pose.
                var joints=mature?renderer.bones.Where(b=>b.name.StartsWith("Tail ") ||
                    b.name.StartsWith("Fin ray ") || b.name.Contains(" fluke ") || b.name=="Fluke hinge" || b.name.StartsWith("Brush ") ||
                    b.name.StartsWith("Streamer ") || b.name.StartsWith("Display ") ||
                    b.name.StartsWith("Flame ") || b.name.StartsWith("Rime ") || b.name.StartsWith("Barb ")).ToArray():null;
                var motion=mature?new Quaternion[3*joints.Length]:null;
                for(int tick=0;tick<=28;tick++)
                {
                    c.Animate(.05f,tick<7?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,tick/4f));
                    if(mature && tick is 6 or 15 or 28)
                    {
                        for(int i=0;i<joints.Length;i++)
                        {
                            var q=joints[i].localRotation;
                            if(tick==6)motion[i]=Quaternion.Inverse(q);
                            else motion[(tick==15?1:2)*joints.Length+i]=motion[i]*q;
                        }
                    }
                    if(tick!=2 && tick!=6 && tick!=28)continue;
                    renderer.BakeMesh(baked);
                    baked.GetVertices(points);
                    // Examine each section separately. Pigment changes and
                    // trailing extras must never substitute for a new shape.
                    ulong root=14695981039346656037UL,span=root,tuftShape=root;
                    int near=0,far=0,fibers=0;
                    for(int j=0;j<points.Count;j++)
                    {
                        var d=marks[j];
                        bool stock=Stock(j);
                        if(!stock && !Trim(d.x))continue;
                        var p=points[j];
                        if(!float.IsFinite(p.sqrMagnitude+d.sqrMagnitude))
                            throw new InvalidOperationException(stage+" non-finite pose");
                        if(tick==2)continue;
                        var q=Vector3Int.RoundToInt(p*10000);
                        unchecked
                        {
                            float station=Station(j);
                            if(stock && station>=.16f && station<=.46f)
                            {
                                root=(root^(uint)q.GetHashCode())*1099511628211UL;
                                near++;
                            }
                            // Orchard replaces the locks with petals. Sample
                            // that terminal structure separately from the shaft.
                            if(tuft && d.x==tipMaterial && d.y>=.93f && d.y<=.986f)
                            {
                                tuftShape=(tuftShape^(uint)q.GetHashCode())*1099511628211UL;
                                fibers++;
                            }
                            if(tuft?stock && station>=.52f && station<=.83f:
                                Trim(d.x) && d.y>=.23f && d.y<=.83f)
                            {
                                span=(span^(uint)q.GetHashCode())*1099511628211UL;
                                far++;
                            }
                        }
                    }
                    if(tick==2)continue;
                    Require(near>0 && shapes.Add((tick,0,root)),"unchanged dock at tick "+tick);
                    Require(far>0 && shapes.Add((tick,1,span)),"unchanged span at tick "+tick);
                    if(tuft)Require(fibers>0 && locks.Add((tick,tuftShape)),"unchanged tuft at tick "+tick);
                    if(!mature)continue;
                    var mask=TailOutline.Project(points,owners,triangles,part,
                        Quaternion.Euler(view+Vector3.up*(tick==6?0:12)),fitted:c);
                    Require(Array.IndexOf(mask,true)>=0,"empty silhouette");
                    if(tick==6){rest=mask;continue;}
                    foreach(var other in outlines)
                    {
                        float overlap=.5f*(TailOutline.Overlap(rest,other.rest)+TailOutline.Overlap(mask,other.travel));
                        closest=Mathf.Max(closest,overlap);
                        Require(other.motion.Length==motion.Length,"inconsistent rig across Aspects");
                        float difference=0;
                        for(int j=joints.Length;j<motion.Length;j++)
                            difference=Mathf.Max(difference,Quaternion.Angle(motion[j],other.motion[j]));
                        Require(difference>.1f,$"same movement as {other.name}");
                        Require(overlap<.90f,$"almost identical silhouette to {other.name} ({overlap:P1} overlap)");
                    }
                    outlines.Add((stage,rest,mask,motion));
                }
            }

            foreach(var family in Aspects.All)
            {
                using var plain=new Creature(parent,basis,shader);
                Creature mature=null;
                try
                {
                    for(int i=1;i<=Catalogue.MaxRank;i++)
                    {
                        var next=new Creature(parent,basis.WithAspect(part,family,i),shader,mature??plain);
                        mature?.Dispose();
                        mature=next;
                        Inspect(mature);
                    }
                    foreach(var path in AspectBranches.For(family))
                    {
                        Creature previous=null;
                        try
                        {
                            for(int i=1;i<=AspectBranches.MaxRank;i++)
                            {
                                var g=mature.Genes.WithAspectBranch(part,path.Id,i);
                                var next=new Creature(parent,g,shader,previous??mature);
                                previous?.Dispose();
                                previous=next;
                                Inspect(previous);
                            }
                        }
                        finally{previous?.Dispose();}
                    }
                }
                finally{mature?.Dispose();}
            }
            Debug.Log($"Wildform {label} tail check passed. {shapes.Count/4} distinct docks and spans at rest and in motion. Closest of {outlines.Count} silhouettes at {closest:P1} overlap.");
        }
    }
}
