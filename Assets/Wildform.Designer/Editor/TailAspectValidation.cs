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
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static void Study(Genome basis,Trait part,Transform parent,Shader shader,Mesh baked)
        {
            const int dock=53,scale=61; // TailDock through TailScale in AspectDetails
            var points=new List<Vector3>();
            var marks=new List<Vector4>();
            var owners=new List<Vector4>();
            var shapes=new HashSet<(int pose,int section,ulong shape)>();
            string label=basis[Branch.FlukeTail]>0?"Flukes":part.ToString();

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
                for(int tick=0;tick<=28;tick++)
                {
                    c.Animate(.05f,tick<7?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,tick/4f));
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
            Debug.Log($"Wildform {label} tail check passed. {shapes.Count/4} distinct docks and spans at rest and in motion.");
        }
    }
}
