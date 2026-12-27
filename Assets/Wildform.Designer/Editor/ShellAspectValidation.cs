using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class ShellAspectValidation
    {
        // Outline comparisons normalize scale. Check the cloud banks in
        // bind space as well, against the actual arch of this style.
        static float TempestOverhang(Creature natural,Creature tempest,List<Vector4> material)
        {
            var basePoints=natural.Model.vertices;
            var cloudPoints=tempest.Model.vertices;
            float worst=0;
            // Check the apex, both ends, flanks and the sloping shoulders.
            // A low but overhanging column can pass a height check alone.
            for(int y=0;y<=1;y++)
            for(int x=-1;x<=1;x++)
            for(int z=-1;z<=1;z++)
            {
                if(x==0 && y==0 && z==0)continue;
                var axis=new Vector3(x,y,z);
                float lo=float.PositiveInfinity,hi=float.NegativeInfinity;
                foreach(var (part,first,last) in natural.AttachmentRanges())
                {
                    if(part!=Trait.Shell)continue;
                    for(int i=first;i<last;i++)
                    {
                        float d=Vector3.Dot(basePoints[i],axis);
                        lo=Mathf.Min(lo,d);
                        hi=Mathf.Max(hi,d);
                    }
                }
                if(hi<=lo)throw new InvalidOperationException("Missing natural shell span");
                float outer=hi;
                foreach(var (part,first,last) in tempest.AttachmentRanges())
                {
                    if(part!=Trait.Shell)continue;
                    for(int i=first;i<last;i++)
                        if(material[i].x!=65)outer=Mathf.Max(outer,Vector3.Dot(cloudPoints[i],axis));
                }
                worst=Mathf.Max(worst,(outer-hi)/(hi-lo));
            }
            return worst;
        }

        [MenuItem("Wildform/Check shell aspects")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var group=new GameObject("Shell study");
                SceneManager.MoveGameObjectToScene(group,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var unique=new HashSet<ulong>();
                var points=new List<Vector3>();
                var parameters=new List<Vector4>();
                var regions=new List<Vector4>();
                var material=new List<Vector4>();
                var similar=new List<string>();
                const Trait part=Trait.Shell;
                foreach(int profile in new[]{0,1})
                foreach(var style in new Branch?[]{null,Branch.ThornShell,Branch.ScuteShell})
                {
                    var basis=new Genome().With(Trait.Length,2).With(part,5)
                        .With(Modifier.BodyLength,14).With(Modifier.ShellProfile,profile);
                    if(style.HasValue)basis=basis.With(style.Value,5);
                    string name=(profile==0?"Tortoise ":"Sea turtle ")+(style?.ToString()??"Shell");
                    var poses=new List<(string label,bool[] front,bool[] side)>();
                    float closest=0;
                    string pair="";
                    void Check(Genome g,string label,int rank,Creature c)
                    {
                        void Require(bool condition,string reason)
                        {
                            if(!condition)throw new InvalidOperationException($"{name} {label} {rank} {reason}");
                        }
                        var m=c.Model;
                        Require(!m.HasVertexAttribute(VertexAttribute.TexCoord7),"unexpected orbit");
                        Require(m.GetBlendShapeIndex("Growth")>=0,"missing growth");
                        Require(CreatureCode.TryDecode(CreatureCode.Encode(g),out var saved) && saved.Matches(g),"share code");
                        m.GetUVs(0,parameters);
                        m.GetUVs(4,regions);
                        m.GetUVs(5,material);
                        m.GetVertices(points);
                        Require(parameters.Count==points.Count && points.Count==material.Count && regions.Count==points.Count,"missing surface");
                        ulong hash=14695981039346656037UL;
                        var bellyLo=Vector3.positiveInfinity;
                        var bellyHi=Vector3.negativeInfinity;
                        var flankLo=Vector3.positiveInfinity;
                        var flankHi=Vector3.negativeInfinity;
                        foreach(var (owner,first,last) in c.AttachmentRanges())
                        {
                            if(owner!=part)continue;
                            for(int i=first;i<last;i++)
                            {
                                var o=regions[i];
                                Require(o.w>.99f && Mathf.RoundToInt(o.z)==1+(int)part,"lost ownership");
                                Require(float.IsFinite(points[i].sqrMagnitude+material[i].sqrMagnitude),"invalid bind pose");
                                // Only the underside may use the plate shader. Even the first
                                // Aspect tier replaces the entire upper shell, including its rim.
                                var d=material[i];
                                if(d.x==65)continue;
                                if(d.x==66)
                                {
                                    Require(d.z==-1 && parameters[i].z==(int)Finish.Shell,"unexpected shell plate");
                                    bellyLo=Vector3.Min(bellyLo,points[i]);
                                    bellyHi=Vector3.Max(bellyHi,points[i]);
                                }
                                else
                                {
                                    Require(d.x is 64 or 67 or 68,"unexpected material on the upper shell");
                                    if(parameters[i].z==(int)Finish.Shell)
                                    {
                                        flankLo=Vector3.Min(flankLo,points[i]);
                                        flankHi=Vector3.Max(flankHi,points[i]);
                                    }
                                }
                                unchecked{hash=(hash^(uint)points[i].GetHashCode())*1099511628211UL;}
                            }
                        }
                        // Keeping only the old ornaments would also remove the
                        // plates. Require solid flanks along the whole torso.
                        var bellySpan=bellyHi-bellyLo;
                        var flankSpan=flankHi-flankLo;
                        Require(bellySpan.z>0,"missing belly shield");
                        Require(flankLo.x<0 && flankHi.x>0 && flankSpan.z>.78f*bellySpan.z,
                            "missing or incomplete Aspect shell");
                        Require(unique.Add(hash),"repeated geometry");
                        if(rank==AspectBranches.MaxRank && g.AspectBranchOf(part)==AspectBranch.Tempest)
                        {
                            using var natural=new Creature(group.transform,basis,shader);
                            float overhang=TempestOverhang(natural,c,material);
                            Require(overhang<.22f,$"clouds exceed the natural shell by {overhang:P1}");
                        }
                        var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                        bool[] front=null;
                        for(int t=0;t<=32;t++)
                        {
                            c.Animate(.05f,t<6?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,t*.25f));
                            if(t!=2 && t!=5 && t!=32)continue;
                            skin.BakeMesh(baked);
                            baked.GetVertices(points);
                            foreach(var p in points)Require(float.IsFinite(p.sqrMagnitude),"invalid animation");
                            if(rank!=5 || t==2)continue;
                            var mask=TailOutline.Project(points,regions,m.triangles,part,
                                t==5?Quaternion.Euler(13,-14,0):Quaternion.Euler(12,-78,0));
                            Require(Array.IndexOf(mask,true)>=0,"empty outline");
                            if(t==5){front=mask;continue;}
                            foreach(var prev in poses)
                            {
                                float overlap=.5f*(TailOutline.Overlap(front,prev.front)+TailOutline.Overlap(mask,prev.side));
                                if(overlap>closest){closest=overlap;pair=prev.label+" / "+label;}
                                if(overlap>=.90f)similar.Add($"{name} {prev.label} and {label} {overlap:P1}");
                            }
                            poses.Add((label,front,mask));
                        }
                    }
                    void Grow(Genome start,Aspect family,AspectBranch path)
                    {
                        var prev=new Creature(group.transform,start,shader);
                        try
                        {
                            for(int rank=1;rank<=5;rank++)
                            {
                                var g=path==AspectBranch.None?start.WithAspect(part,family,rank):
                                    start.WithAspectBranch(part,path,rank);
                                var next=new Creature(group.transform,g,shader,prev);
                                prev.Dispose();
                                prev=next;
                                Check(g,path==AspectBranch.None?family.ToString():path.ToString(),rank,next);
                            }
                        }
                        finally{prev.Dispose();}
                    }
                    foreach(var family in Aspects.All)
                    {
                        Grow(basis,family,AspectBranch.None);
                        foreach(var path in AspectBranches.For(family))
                            Grow(basis.WithAspect(part,family,5),family,path.Id);
                    }
                    Debug.Log($"Shell {name} {poses.Count} outlines. Closest {pair} {closest:P1}");
                }
                if(similar.Count>0)throw new InvalidOperationException("Indistinct shells "+string.Join(", ",similar));
                Debug.Log($"Wildform shell aspects passed. {unique.Count} stages.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
