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
    // Use the same growth, ownership and save invariants across
    // fitted surfaces. Compare one socket at a time, so spacing and
    // additional pairs cannot conceal matching silhouettes.
    static class SurfaceValidation
    {
        static IEnumerable<(Trait part,Genome basis,string name,Quaternion primary,Quaternion cross)> Cases(Slot slot)
        {
            if(slot==Slot.Barbels)
                yield return (Barbels,new Genome().With(Barbels,5),"Barbels",Quaternion.Euler(21,31,0),Quaternion.Euler(9,78,0));
            else if(slot==Slot.Ears)
                foreach(var ear in EarAspectValidation.Styles())
                    yield return (EarAspectValidation.Part(ear),EarAspectValidation.Basis(ear),ear.ToString(),
                        EarAspectValidation.View(ear),Quaternion.Euler(16,52,0));
            else if(slot==Slot.Sides)
                foreach(var fin in SideAspectValidation.Styles())
                    yield return (SideAspectValidation.Part(fin),SideAspectValidation.Basis(fin),fin.ToString(),
                        SideAspectValidation.View(fin),SideAspectValidation.CrossView(fin));
            else foreach(var (part,variant) in BackAspectValidation.Styles())
                yield return (part,BackAspectValidation.Basis(part,variant),variant?.ToString()??part.ToString(),
                    Quaternion.Euler(24,-21,0),Quaternion.Euler(10,-82,0));
        }

        internal static void Check(Slot slot,bool matureOnly,Trait? only=null)
        {
            bool paired=slot!=Slot.Back;
            string group=slot==Slot.Barbels?"Barbel":slot==Slot.Ears?"Ear":slot==Slot.Sides?"Side":"Back";
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var parent=new GameObject(group+" profiles");
                SceneManager.MoveGameObjectToScene(parent,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var points=new List<Vector3>();
                var owners=new List<Vector4>();
                var detail=new List<Vector4>();
                var parameters=new List<Vector4>();
                var similar=new List<string>();
                int designs=0;
                foreach(var (part,basis,name,frontView,crossView) in Cases(slot))
                {
                    if(only.HasValue && part!=only.Value)continue;
                    var poses=new List<(string name,bool[] front,bool[] side)>();
                    var unique=new HashSet<ulong>();
                    var strokes=new HashSet<ulong>();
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
                        if(part==FanEars)m.GetUVs(0,parameters);
                        m.GetVertices(points);
                        Require(points.Count==detail.Count && owners.Count==points.Count,"missing surface");
                        ulong hash=14695981039346656037UL;
                        int active=0;
                        int main=0,limit=0,count=0;
                        foreach(var (owner,first,end) in c.AttachmentRanges())
                        {
                            if(owner!=part)continue;
                            count++;
                            if(end-first>limit-main){main=first;limit=end;}
                            int hinges=0;
                            for(int i=first;i<end;i++)
                            {
                                var o=owners[i];
                                Require(o.w>.99f && Mathf.RoundToInt(o.z)==1+(int)part,"lost ownership");
                                Require(float.IsFinite(points[i].sqrMagnitude+detail[i].sqrMagnitude),"nonfinite mesh");
                                var kind=detail[i].x;
                                if(part==FanEars)
                                {
                                    Require(parameters[i].z!=(int)Finish.InnerEar && kind is 75 or 76 or 77,"natural fan underneath folds");
                                    // Each complete fold goes from the fixed hinge
                                    // to a free tip. A single stretched cup fails.
                                    if(kind!=76 && detail[i].y==0 && (i==first || detail[i-1].y==1))
                                    {
                                        Require((points[i]-points[first]).sqrMagnitude<.001f,"detached fan fold");
                                        hinges++;
                                    }
                                }
                                if(part==Barbels?kind>0:slot==Slot.Ears?kind>=75 && kind<=77:slot==Slot.Sides?(kind>=72 && kind<=74 || kind==78):hair?kind>=40 && kind<=46:kind>=69 && kind<=71)active++;
                                unchecked{hash=(hash^(uint)points[i].GetHashCode())*1099511628211UL;}
                            }
                            if(part==FanEars)Require(hinges>=2,"missing folds at ear socket");
                        }
                        Require(active>0,"missing fitted aspect");
                        if(paired)
                        {
                            int pairs=part==Barbels?basis[Modifier.BarbelPairs]:part==BladeFins?basis[Modifier.FinPairs]:1;
                            var profile=part==Barbels?part.ToString():slot==Slot.Ears?g.FittedEar(part).ToString():g.FittedFin(part).ToString();
                            Require(profile==name && count==2*pairs,"missing fitted pair");
                            if(rank==5 && part!=Barbels)for(int i=0;i<owners.Count;i++)if(i<main || i>=limit)owners[i]=Vector4.zero;
                        }
                        Require(unique.Add(hash),"duplicate geometry");
                        var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                        // Measure the stroke separately from the surface. A
                        // differently shaped mesh can still repeat a gesture.
                        var joints=paired && rank==5?skin.bones:null;
                        ulong stroke=0;
                        bool[] front=null;
                        for(int frame=0;frame<=24;frame++)
                        {
                            c.Animate(.05f,frame<6?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,frame*.25f));
                            if(frame!=24 && frame!=(rank==5?5:2))continue;
                            skin.BakeMesh(baked);
                            baked.GetVertices(points);
                            foreach(var p in points)Require(float.IsFinite(p.sqrMagnitude),"nonfinite motion");
                            if(rank!=5)continue;
                            if(paired)
                            {
                                foreach(var joint in joints)
                                {
                                    var turn=joint.localRotation;
                                    for(int i=0;i<4;i++)
                                        unchecked{stroke=stroke*31+(uint)Mathf.RoundToInt(turn[i]*10000);}
                                }
                                if(frame==24)Require(strokes.Add(stroke),"repeated stroke");
                            }
                            var view=frame==5?frontView:crossView;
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
                    Debug.Log($"{group} {name} {poses.Count} outlines. Closest {pair} {closest:P1}");
                }
                if(designs==0)throw new InvalidOperationException("No profiles for "+group);
                if(similar.Count>0)throw new InvalidOperationException($"Indistinct {group} profiles "+string.Join(", ",similar));
                Debug.Log($"Wildform {group} aspects passed. {designs} stages.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
