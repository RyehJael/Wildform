using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class ShellValidation
    {
        [MenuItem("Wildform/Check shell growth")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            try
            {
                var group=new GameObject("Shell comparison");
                SceneManager.MoveGameObjectToScene(group,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var basis=new Genome().With(Trait.Length,3);
                using var bare=new Creature(group.transform,basis,shader);
                var body=bare.Bounds;
                Bounds Grow(int profile)
                {
                    Creature previous=null;
                    Bounds first=default,adult=default;
                    try
                    {
                        for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                        {
                            var genes=previous==null?basis.With(Trait.Shell,rank).With(Modifier.ShellProfile,profile):
                                previous.Genes.With(Trait.Shell,rank);
                            string label=Modifiers.Get(Modifier.ShellProfile).Format(profile)+" "+rank;
                            Require(genes[Modifier.ShellProfile]==profile,label+" unavailable");
                            var before=previous?.Model.vertices;
                            var next=new Creature(group.transform,genes,shader,previous);
                            previous?.Dispose();
                            previous=next;
                            adult=Measure(next,label,before);
                            if(rank==1)first=adult;
                        }
                        Require(first.min.y>body.center.y && adult.size.x>first.size.x*1.3f &&
                            adult.size.z>first.size.z*1.3f && adult.size.y>first.size.y*2,
                            $"profile {profile} coverage barely grew from {first.size} to {adult.size}");
                        return adult;
                    }
                    finally { previous?.Dispose(); }
                }
                var tortoise=Grow(0);
                var turtle=Grow(1);
                Require(tortoise.max.y>turtle.max.y+.05f*body.size.y,"missing difference in dome height");

                // Fins used to narrow the entire shell. Check that the lower
                // shield survives both flipper sockets and a second armor layer.
                var swimmer=basis.With(Trait.BladeFins,4).With(Modifier.FinPairs,2)
                    .With(Trait.Shell,5).With(Modifier.ShellProfile,1).With(Branch.ScuteShell,4);
                using var plated=new Creature(group.transform,swimmer,shader);
                var span=Measure(plated,"Plated swimmer");
                Require(span.size.x>.8f*turtle.size.x,"fins collapsed the carapace");
                var walker=basis.With(Trait.Pillars,3).With(Trait.Shell,5).With(Branch.ThornShell,4)
                    .With(Modifier.BackWidth,3).With(Modifier.BackHeight,2).WithAspect(Trait.Shell,Aspect.Fire,3);
                using var thorns=new Creature(group.transform,walker,shader);
                Measure(thorns,"Thorn shell");
                Debug.Log("Wildform shell growth passed for both profiles, plated fins and thorn armor.");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        static Bounds Measure(Creature c,string label,Vector3[] before=null)
        {
            Require(CreatureCode.TryDecode(CreatureCode.Encode(c.Genes),out var loaded) &&
                loaded.Matches(c.Genes),label+" transfer");
            var mesh=c.Model;
            var points=mesh.vertices;
            var uv=new List<Vector4>();
            mesh.GetUVs(0,uv);
            Vector3[] delta=null;
            if(before!=null)
            {
                int growth=mesh.GetBlendShapeIndex("Growth");
                Require(growth>=0 && before.Length==points.Length,label+" missing matching growth mesh");
                delta=new Vector3[points.Length];
                mesh.GetBlendShapeFrameVertices(growth,0,delta,null,null);
            }
            // Measure the torso itself so feet, fins and crown ornaments do
            // not move the plane used to test for a belly shield.
            Vector3 lo=Vector3.positiveInfinity,hi=Vector3.negativeInfinity;
            for(int i=0;i<points.Length;i++)
            {
                if(!float.IsFinite(points[i].sqrMagnitude))
                    throw new InvalidOperationException($"{label} non-finite vertex {i}");
                if(uv[i].z!=(int)Finish.Coat)continue;
                lo=Vector3.Min(lo,points[i]);
                hi=Vector3.Max(hi,points[i]);
            }
            Require(hi.y>lo.y,label+" missing torso");
            float centerStrip=.1f*(hi.x-lo.x),underside=Mathf.Lerp(lo.y,hi.y,.2f);
            lo=Vector3.positiveInfinity;
            hi=Vector3.negativeInfinity;
            float front=float.PositiveInfinity,back=float.NegativeInfinity,movementSquared=0;
            for(int i=0;i<points.Length;i++)
            {
                var p=points[i];
                if(uv[i].z!=(int)Finish.Shell)continue;
                lo=Vector3.Min(lo,p);
                hi=Vector3.Max(hi,p);
                if(delta!=null)
                {
                    if(!float.IsFinite(delta[i].sqrMagnitude) || (p+delta[i]-before[i]).sqrMagnitude>1e-6f)
                        throw new InvalidOperationException($"{label} discontinuous growth at vertex {i}");
                    movementSquared=Mathf.Max(movementSquared,delta[i].sqrMagnitude);
                }
                // A low rim alone cannot protect the belly. Sample only a
                // narrow strip beneath the spine, away from the side walls.
                if(Mathf.Abs(p.x)>centerStrip || p.y>underside)continue;
                front=Mathf.Min(front,p.z);
                back=Mathf.Max(back,p.z);
            }
            Require(hi.z>lo.z,label+" missing shell surface");
            if(delta!=null)Require(movementSquared>.05f*.05f,label+" unchanged silhouette");
            if(c.Genes[Trait.Shell]==Catalogue.MaxRank)
                Require(back-front>.2f*(hi.z-lo.z),label+" missing belly shield");
            var bounds=new Bounds();
            bounds.SetMinMax(lo,hi);
            return bounds;
        }

        static void Require(bool condition,string reason)
        {
            if(!condition)throw new InvalidOperationException("Wildform shell validation failed. "+reason);
        }
    }
}
