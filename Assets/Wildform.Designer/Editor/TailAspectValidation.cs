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
                var indices=new List<int>();
                for(int j=0;j<owners.Count;j++)
                    if(owners[j].w>=.02f && Mathf.RoundToInt(owners[j].z/owners[j].w)==1+(int)part)indices.Add(j);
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

        static void Study(Genome basis,Trait part,Transform parent,Shader shader,Mesh baked)
        {
            const int dock=53,scale=61; // TailDock through TailScale in AspectDetails
            var points=new List<Vector3>();
            var marks=new List<Vector4>();
            var owners=new List<Vector4>();
            var shapes=new HashSet<(int pose,int section,ulong shape)>();
            string label=basis[Branch.FlukeTail]>0?"Flukes":part.ToString();

            var outlines=new List<(string name,bool[] rest,bool[] travel,Quaternion[] motion)>();
            float closest=0;
            // View the spread of a fan, the face of the blade, or the
            // planform of a whale fluke. The second view follows a turn.
            var view=basis[Branch.FlukeTail]>0?new Vector3(60,-115):part switch {
                Trait.SpiritTails=>new Vector3(24,-178),
                Trait.PlumeTail=>new Vector3(48,-133),
                Trait.CrescentTail or Trait.FanTail=>new Vector3(9,-109),
                _=>new Vector3(18,-109)
            };

            void Inspect(Creature c)
            {
                var g=c.Genes;
                string stage=$"{label} {g.AspectOf(part)} {g.AspectRank(part)} {g.AspectBranchOf(part)} {g.AspectBranchRank(part)}";
                void Require(bool ok,string reason)
                {
                    if(!ok)throw new InvalidOperationException(stage+" "+reason);
                }
                var model=c.Model;
                model.GetUVs(4,owners);
                model.GetUVs(5,marks);
                Require(marks.Count==model.vertexCount && owners.Count==marks.Count,"missing tail data");
                Require(!model.HasVertexAttribute(VertexAttribute.TexCoord7),"detached effect");
                Require(model.GetBlendShapeIndex("Growth")>=0,"missing growth");
                int count=0;
                for(int j=0;j<marks.Count;j++)
                {
                    if(marks[j].x<dock || marks[j].x>scale)continue;
                    var owner=owners[j];
                    Require(owner.w>(marks[j].x==dock?0:.9f) && Mathf.RoundToInt(owner.z/owner.w)==1+(int)part,"unbound surface");
                    count++;
                }
                Require(count>0,"no fitted surfaces");

                var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                bool mature=g.AspectBranchOf(part)==AspectBranch.None?
                    g.AspectRank(part)==Catalogue.MaxRank:g.AspectBranchRank(part)==AspectBranches.MaxRank;
                int[] triangles=mature?model.triangles:null;
                bool[] rest=null;
                // Compare changes in joint angle, independent of the skin
                // and of any fixed difference in the bind pose.
                var joints=mature?renderer.bones.Where(b=>b.name.StartsWith("Tail ") ||
                    b.name.StartsWith("Fin ray ") || b.name.StartsWith("Brush ") ||
                    b.name.StartsWith("Streamer ")).ToArray():null;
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
                    ulong root=14695981039346656037UL,span=root;
                    int near=0,far=0;
                    for(int j=0;j<points.Count;j++)
                    {
                        var d=marks[j];
                        if(d.x<dock || d.x>scale)continue;
                        var p=points[j];
                        if(!float.IsFinite(p.sqrMagnitude+d.sqrMagnitude))
                            throw new InvalidOperationException(stage+" non-finite pose");
                        if(tick==2)continue;
                        var q=Vector3Int.RoundToInt(p*10000);
                        unchecked
                        {
                            if(d.x==dock && d.y>=.16f && d.y<=.46f)
                            {
                                root=(root^(uint)q.GetHashCode())*1099511628211UL;
                                near++;
                            }
                            if(d.x!=dock && d.y>=.23f && d.y<=.83f)
                            {
                                span=(span^(uint)q.GetHashCode())*1099511628211UL;
                                far++;
                            }
                        }
                    }
                    if(tick==2)continue;
                    Require(near>0 && shapes.Add((tick,0,root)),"unchanged dock at tick "+tick);
                    Require(far>0 && shapes.Add((tick,1,span)),"unchanged span at tick "+tick);
                    if(!mature)continue;
                    var mask=TailOutline.Project(points,owners,triangles,part,
                        Quaternion.Euler(view+Vector3.up*(tick==6?0:12)));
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
