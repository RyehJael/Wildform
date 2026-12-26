using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static Wildform.Trait;

namespace Wildform.EditorTools
{
    public static class BackAspectValidation
    {
        // The rorqual's small fitted sickle is a different construction
        // from the deep triangular dorsal, even though both edit the fin.
        internal static IEnumerable<(Trait part, Branch? variant)> Styles()
        {
            foreach(var group in Catalogue.Groups)
            foreach(var t in group)
            {
                if(Catalogue.Get(t).Slot!=Slot.Back || t==Shell)continue;
                yield return (t,null);
                foreach(var choice in Branches.For(t))yield return (t,choice.Id);
                if(t==DorsalFin)yield return (t,Branch.Rorqual);
            }
        }

        internal static Genome Basis(Trait part,Branch? variant)
        {
            var g=new Genome().With(Length,3).With(part,5);
            if(variant.HasValue)g=g.With(variant.Value,5);
            if(variant==Branch.Rorqual)g=g.With(Streamlined,5).With(Branch.Rorqual,5);
            if(part==Quills)g=g.With(PuffBody,5).With(FlushNeck,5);
            if(part==VeilFins)g=g.With(DiscBody,5);
            if(part==FlowMane)g=g.With(ArchNeck,5);
            if(part is Mane or FlowMane)g=g.With(Striders,4);
            return g;
        }

        internal static Quaternion View(Trait part,Branch? variant)=>part switch {
            Spines when variant.HasValue=>Quaternion.Euler(29,-49,0),
            Quills=>Quaternion.Euler(22,-54,0),
            Plates when variant==Branch.RidgeArmor=>Quaternion.Euler(38,-48,0),
            Plates when variant==Branch.FungalPlates=>Quaternion.Euler(19,-46,0),
            Plates=>Quaternion.Euler(24,-58,0),
            Sail or VeilFins or DorsalFin=>Quaternion.Euler(11,-67,0),
            Mane=>Quaternion.Euler(12,-31,0),
            _=>Quaternion.Euler(17,-57,0)
        };

        [MenuItem("Wildform/Check back aspects")]
        public static void Run()=>Check(false);

        internal static void Check(bool matureOnly)
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var parent=new GameObject("Back profiles");
                SceneManager.MoveGameObjectToScene(parent,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var points=new List<Vector3>();
                var owners=new List<Vector4>();
                var detail=new List<Vector4>();
                var similar=new List<string>();
                int designs=0;
                foreach(var (part,variant) in Styles())
                {
                    var basis=Basis(part,variant);
                    var name=variant?.ToString()??part.ToString();
                    var poses=new List<(string name,bool[] front,bool[] side)>();
                    var unique=new HashSet<ulong>();
                    float closest=0;
                    string pair="";
                    bool hair=part is Mane or FlowMane;
                    void Inspect(Creature c,Genome g,string label,int rank)
                    {
                        void Require(bool ok,string why)
                        {
                            if(!ok)throw new InvalidOperationException($"{name} {label} {rank} {why}");
                        }
                        var m=c.Model;
                        Require(!m.HasVertexAttribute(VertexAttribute.TexCoord7),"unattached orbit");
                        Require(matureOnly || m.GetBlendShapeIndex("Growth")>=0,"missing growth");
                        Require(CreatureCode.TryDecode(CreatureCode.Encode(g),out var saved) && saved.Matches(g),"share code");
                        m.GetUVs(4,owners);
                        m.GetUVs(5,detail);
                        m.GetVertices(points);
                        Require(points.Count==detail.Count && owners.Count==points.Count,"missing surface");
                        ulong hash=14695981039346656037UL;
                        int active=0;
                        foreach(var (owner,first,end) in c.AttachmentRanges())
                        {
                            if(owner!=part)continue;
                            for(int i=first;i<end;i++)
                            {
                                var o=owners[i];
                                Require(o.w>.99f && Mathf.RoundToInt(o.z)==1+(int)part,"lost ownership");
                                Require(float.IsFinite(points[i].sqrMagnitude+detail[i].sqrMagnitude),"nonfinite mesh");
                                var kind=detail[i].x;
                                if(hair?kind>=40 && kind<=46:kind>=69 && kind<=71)active++;
                                unchecked{hash=(hash^(uint)points[i].GetHashCode())*1099511628211UL;}
                            }
                        }
                        Require(active>0,"missing fitted aspect");
                        Require(unique.Add(hash),"duplicate geometry");
                        var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                        bool[] front=null;
                        for(int frame=0;frame<=24;frame++)
                        {
                            c.Animate(.05f,frame<6?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,frame*.25f));
                            if(frame!=24 && frame!=(rank==5?5:2))continue;
                            skin.BakeMesh(baked);
                            baked.GetVertices(points);
                            foreach(var p in points)Require(float.IsFinite(p.sqrMagnitude),"nonfinite motion");
                            if(rank!=5)continue;
                            var view=frame==5?Quaternion.Euler(24,-21,0):Quaternion.Euler(10,-82,0);
                            var mask=TailOutline.Project(points,owners,m.triangles,part,view);
                            Require(Array.IndexOf(mask,true)>=0,"empty outline");
                            if(frame==5){front=mask;continue;}
                            foreach(var earlier in poses)
                            {
                                float overlap=.5f*(TailOutline.Overlap(front,earlier.front)+TailOutline.Overlap(mask,earlier.side));
                                if(overlap>closest){closest=overlap;pair=earlier.name+" / "+label;}
                                if(overlap>=.90f)similar.Add($"{name} {earlier.name} and {label} {overlap:P1}");
                            }
                            poses.Add((label,front,mask));
                        }
                        designs++;
                    }

                    void Grow(Genome start,Aspect family,AspectBranch path)
                    {
                        var prev=matureOnly?null:new Creature(parent.transform,start,shader);
                        try
                        {
                            for(int rank=matureOnly?5:1;rank<=5;rank++)
                            {
                                var g=path==AspectBranch.None?start.WithAspect(part,family,rank):
                                    start.WithAspectBranch(part,path,rank);
                                var next=new Creature(parent.transform,g,shader,prev);
                                prev?.Dispose();
                                prev=next;
                                Inspect(next,g,path==AspectBranch.None?family.ToString():path.ToString(),rank);
                            }
                        }
                        finally{prev?.Dispose();}
                    }
                    foreach(var family in Aspects.All)
                    {
                        Grow(basis,family,AspectBranch.None);
                        foreach(var path in AspectBranches.For(family))
                            Grow(basis.WithAspect(part,family,5),family,path.Id);
                    }
                    Debug.Log($"Back {name} {poses.Count} outlines. Closest {pair} {closest:P1}");
                }
                if(similar.Count>0)throw new InvalidOperationException("Indistinct back profiles "+string.Join(", ",similar));
                Debug.Log($"Wildform back aspects passed. {designs} stages.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
