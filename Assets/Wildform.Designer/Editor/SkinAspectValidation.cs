using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class SkinAspectValidation
    {
        // Build real historical fields. A save can have independent coat
        // styling, a packed local effect and three old pattern edits.
        internal static void CheckSaves()
        {
            void Require(bool ok,string reason)
            {
                if(!ok)throw new InvalidOperationException("Skin import failed. "+reason);
            }
            var parts=new Genome().Encode().Split('~');
            foreach(var family in Aspects.All)
            {
                int slot=(int)Trait.Fire+(int)family-1;
                var traits=parts[0].ToCharArray();
                traits[slot]='3';
                string journal="WF1:"+new string(traits)+"~"+parts[1]+"~";
                Require(CreatureCode.TryDecode(journal,out var plain) && plain.Has(Trait.Sleek) &&
                    plain.AspectOf(Trait.Sleek)==family && plain.AspectRank(Trait.Sleek)==3 &&
                    !plain.Equipped(Slot.Affinity).HasValue,"bare "+family);
                traits[(int)Trait.Fur]='4';
                traits[slot]='5';
                traits[(int)Trait.Tail]='3';
                string old="WF1:"+new string(traits)+"~";
                var codes=new Genome().With(Trait.Tail,3).WithAspect(Trait.Tail,Aspect.Moon,5)
                    .WithAspectBranch(Trait.Tail,AspectBranch.Aurora,4).Encode().Split('~')[2];
                Require(CreatureCode.TryDecode(old+parts[1]+"~"+codes,out var duo) &&
                    duo.AspectOf(Trait.Fur)==family && duo.AspectBranchRank(Trait.Tail)==4 &&
                    duo.Equipped(Slot.Skin)==Trait.Fur && duo.AspectCount==2,"layered "+family);
                var edited=duo.With(Modifier.AffinityHue,3).With(Modifier.FurLength,4);
                var now=CreatureCode.Encode(edited);
                Require(CreatureCode.TryDecode(now,out var loaded) && loaded.Matches(edited) &&
                    !loaded.WithAspect(Trait.Fur,Aspect.None,0).HasChanges(Modifier.AffinityHue),"edit "+family);
                string legacy=old+parts[1]+"~"+codes+"~"+now.Split('~')[3];
                Require(CreatureCode.TryDecode(legacy,out var back) && back.Matches(edited),"pattern "+family);
                Require(!CreatureCode.TryDecode(now.Replace("~W","~V"),out _),"field mismatch");
                if(family is not (Aspect.Fire or Aspect.Frost))continue;
                for(int n=0;n<2;n++)
                {
                    var paths=parts[1].ToCharArray();
                    int offset=(family==Aspect.Fire?0:2)+n;
                    paths[42+offset]='4';
                    var path=new[]{AspectBranch.Caldera,AspectBranch.Phoenix,AspectBranch.Aurora,AspectBranch.Glacier}[offset];
                    Require(CreatureCode.TryDecode(old+new string(paths)+"~",out var styled) &&
                        styled.AspectBranchOf(Trait.Fur)==path && styled.AspectBranchRank(Trait.Fur)==4 &&
                        styled.AspectRank(Trait.Fur)==5,"style "+path);
                }
            }
            Debug.Log("Wildform legacy skin imports passed. Six families, four styles, bare and layered codes.");
        }

        // Positions only. A different palette, material or motion channel
        // cannot make two otherwise identical stages pass this test.
        static ulong Shape(Mesh mesh,List<Vector3> points,string label,List<Vector4> skin=null)
        {
            mesh.GetVertices(points);
            if(points.Count==0 || skin!=null && skin.Count!=points.Count)
                throw new InvalidOperationException(label+" missing fitted vertices");
            ulong hash=14695981039346656037UL;
            for(int i=0;i<points.Count;i++)
            {
                var p=points[i];
                if(!float.IsFinite(p.sqrMagnitude))
                    throw new InvalidOperationException(label+" nonfinite vertex "+i);
                if(skin!=null && skin[i].w<=0)continue;
                unchecked { hash=(hash^(uint)p.GetHashCode())*1099511628211UL; }
            }
            return hash;
        }

        [MenuItem("Wildform/Check skin aspects")]
        // Sample the visible edges on an identical bare body. Unlike a
        // vertex hash, this ignores interior relief and hidden attachments.
        static Vector2[] Outline(List<Vector3> points,Bounds basis)
        {
            const int bins=36;
            var result=new Vector2[bins];
            float start=basis.min.z;
            float depth=basis.size.z;
            float radius=basis.extents.y;
            foreach(var p in points)
            {
                int slot=Mathf.Clamp((int)((p.z-start)*bins/depth),0,bins-1);
                var edge=new Vector2(p.y-basis.min.y,Mathf.Abs(p.x))/radius;
                result[slot]=Vector2.Max(result[slot],edge);
            }
            return result;
        }

        static float Separation(Vector2[] a,Vector2[] b)
        {
            float area=0;
            for(int i=0;i<a.Length;i++)area+=(a[i]-b[i]).sqrMagnitude;
            return Mathf.Sqrt(area/a.Length);
        }

        public static void Check()
        {
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            if(!shader)throw new InvalidOperationException("Missing Wildform/Porcelain");
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var root=new GameObject("Skin aspect tests");
                SceneManager.MoveGameObjectToScene(root,scene);
                var points=new List<Vector3>();
                var owners=new List<Vector4>();
                var material=new List<Vector4>();
                var rest=new List<Vector3>();
                var ring=new List<Vector4>();
                CheckRoots(root.transform,shader,owners);
                CheckGrowth(root.transform,shader);
                int skins=0,stages=0,poses=0,profiles=0;
                foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                {
                    if(Catalogue.Get(part).Slot!=Slot.Skin)continue;
                    if(!Aspects.Supports(part))throw new InvalidOperationException(part+" excludes skin Aspects");
                    // The same bare starter body for each test. Other
                    // attachments must not supply any of the skin's shape.
                    var basis=new Genome().With(Trait.Length,2).With(part,Catalogue.MaxRank);
                    var finals=new Dictionary<ulong,string>();
                    var outlines=new Dictionary<string,Vector2[]>();
                    float nearest=float.PositiveInfinity;
                    string closest=null;
                    Bounds reference;
                    ulong plain;
                    using(var body=new Creature(root.transform,basis,shader))
                    {
                        plain=Shape(body.Model,points,part.ToString());
                        body.Model.GetVertices(rest);
                        reference=body.Model.bounds;
                        outlines.Add("plain",Outline(rest,reference));
                        body.Model.GetUVs(0,ring);
                    }
                    for(int family=0;family<Aspects.All.Length;family++)
                    {
                        var aspect=Aspects.All[family];
                        var full=basis.WithAspect(part,aspect,AspectBranches.UnlockRank);
                        ulong original=Sweep(AspectBranch.None,plain);
                        foreach(var branch in AspectBranches.For(aspect))Sweep(branch.Id,original);

                        ulong Sweep(AspectBranch path,ulong parent)
                        {
                            ulong previous=parent;
                            bool natural=path==AspectBranch.None;
                            string name=part+" "+(natural?aspect.ToString():path.ToString());
                            int max=natural?Catalogue.MaxRank:AspectBranches.MaxRank;
                            for(int rank=1;rank<=max;rank++)
                            {
                                string label=name+" "+rank;
                                var design=natural?basis.WithAspect(part,aspect,rank):full.WithAspectBranch(part,path,rank);
                                if(design.AspectOf(part)!=aspect || design.AspectBranchOf(part)!=path ||
                                    design.AspectRank(part)!=(natural?rank:AspectBranches.UnlockRank) ||
                                    design.AspectBranchRank(part)!=(natural?0:rank) ||
                                    !CreatureCode.TryDecode(CreatureCode.Encode(design),out var copy) || !copy.Matches(design))
                                    throw new InvalidOperationException(label+" failed to round-trip");
                                ulong shape;
                                using(var model=new Creature(root.transform,copy,shader))
                                {
                                    shape=Shape(model.Model,points,label);
                                    if(rank==max)
                                    {
                                        var silhouette=Outline(points,reference);
                                        foreach(var earlier in outlines)
                                        {
                                            float distance=Separation(earlier.Value,silhouette);
                                            if(distance<.075f)
                                                throw new InvalidOperationException(label+" nearly matches "+earlier.Key+" in silhouette");
                                            if(distance>=nearest)continue;
                                            nearest=distance;
                                            closest=earlier.Key+" and "+name;
                                        }
                                        outlines.Add(name,silhouette);
                                    }
                                    if(rank==max && !(part==Trait.Hide && aspect==Aspect.Bloom))
                                    {
                                        // An accessory or shader alone cannot make this pass.
                                        // Compare the actual skin at equivalent body vertices.
                                        if(rest.Count!=points.Count)
                                            throw new InvalidOperationException(label+" added disconnected coat geometry");
                                        model.Model.GetUVs(5,material);
                                        int left=0,right=0,belly=0;
                                        for(int k=0;k<points.Count;k++)
                                        {
                                            var uv=ring[k];
                                            if(uv.z!=(int)Finish.Coat || material[k].x!=0 || material[k].w<.25f ||
                                               (points[k]-rest[k]).sqrMagnitude<1e-7f)continue;
                                            if(uv.y<-.51f)belly++;
                                            if(uv.x<-.67f)left++;
                                            if(uv.x>.67f)right++;
                                        }
                                        if(left<60 || right<60 || belly<35)
                                            throw new InvalidOperationException(label+$" incomplete flanks and underside ({left}/{right}/{belly})");
                                    }
                                }
                                if(shape==previous || shape==plain || shape==parent)
                                    throw new InvalidOperationException(label+" repeats the previous stage or its parent");
                                previous=shape;
                                stages++;
                                if(rank<max)continue;
                                if(finals.TryGetValue(shape,out string duplicate))
                                    throw new InvalidOperationException(label+" repeats "+duplicate);
                                finals.Add(shape,name);
                                profiles++;
                                // Rotate families between skins so the smaller
                                // moving sample still covers all twelve paths.
                                if(family==skins%Aspects.All.Length)Motion(copy,label);
                            }
                            return previous;
                        }
                    }
                    Debug.Log($"Wildform closest outlines for {part} are {closest} ({nearest:F3} radii RMS).");
                    skins++;

                    void Motion(Genome design,string label)
                    {
                        var walking=design.With(Trait.Striders,3).With(Trait.ArchNeck,3);
                        using var creature=new Creature(root.transform,walking,shader);
                        var renderer=creature.Root.GetComponent<SkinnedMeshRenderer>();
                        creature.Model.GetUVs(4,owners);
                        bool covered=false;
                        foreach(var mask in owners)
                        {
                            if(mask.w<=0)continue;
                            if(!float.IsFinite(mask.sqrMagnitude) || Mathf.RoundToInt(mask.z/mask.w)!=1+(int)part)
                                throw new InvalidOperationException(label+" incorrect skin owner");
                            covered=true;
                        }
                        if(!covered)throw new InvalidOperationException(label+" has no attached skin");
                        if(part!=Trait.Hide || design.SkinAspect!=Aspect.Bloom)
                        {
                            creature.Model.GetUVs(5,material);
                            creature.Model.GetUVs(0,ring);
                            int belowKnee=0;
                            for(int i=0;i<ring.Count;i++)
                                if(ring[i].z==(int)Finish.Leg && ring[i].w>.55f && material[i].x==0 && material[i].w>.35f)
                                    belowKnee++;
                            if(belowKnee<60)throw new InvalidOperationException(label+" missing lower leg coverage");
                        }
                        ulong Bake(MotionSpeed speed)
                        {
                            for(int i=0;i<15;i++)creature.Animate(1/30f,speed,null,1,1);
                            renderer.BakeMesh(baked);
                            poses++;
                            return Shape(baked,points,label+" "+speed,owners);
                        }
                        if(Bake(MotionSpeed.Idle)==Bake(MotionSpeed.Fast))
                            throw new InvalidOperationException(label+" skin did not move");
                    }
                }
                if(skins!=8 || stages!=720 || profiles!=144 || poses!=48)
                    throw new InvalidOperationException($"Incomplete skin test. {skins} skins, {stages} stages, {profiles} profiles, {poses} poses.");
                Debug.Log($"Wildform skin Aspects passed. {skins} skins, {stages} stages and saves, "+
                    $"{profiles} mature profiles, {poses} baked poses.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        // Each growth frame should reconstruct the previous surface,
        // including locks whose roots moved with the shoulder.
        static void CheckGrowth(Transform root,Shader shader)
        {
            var basis=new Genome().With(Trait.Length,2).With(Trait.Fur,5);
            var prior=basis.WithAspect(Trait.Fur,Aspect.Moon,4);
            var full=prior.WithAspect(Trait.Fur,Aspect.Moon,5);
            var flame=basis.WithAspect(Trait.Fur,Aspect.Fire,5);
            foreach(var next in new[]{full,full.WithAspectBranch(Trait.Fur,AspectBranch.Aurora,1),flame})
            {
                using var from=new Creature(root,prior,shader);
                using var to=new Creature(root,next,shader,from);
                int frame=to.Model.GetBlendShapeIndex("Growth");
                if(frame<0)throw new InvalidOperationException("Missing coat transition");
                var a=from.Model.vertices;
                var b=to.Model.vertices;
                var delta=new Vector3[b.Length];
                to.Model.GetBlendShapeFrameVertices(frame,0,delta,null,null);
                for(int i=0;i<b.Length;i++)
                    if((b[i]+delta[i]-a[i]).sqrMagnitude>1e-8f)
                        throw new InvalidOperationException("Coat snapped at vertex "+i);
                prior=next;
            }
            Debug.Log("Wildform coat growth passed across tiers, paths and families.");
        }

        static void CheckRoots(Transform root,Shader shader,List<Vector4> owners)
        {
            var form=Array.Find(Variations.All,f=>f.Name=="Vespertine").Genome;
            if(form.SkinAspect!=Aspect.Bloom || form.AspectRank(Trait.Hide)!=5)
                throw new InvalidOperationException("Missing Thick hide with Bloom on Vespertine");
            var details=new List<Vector4>();
            var bare=form.With(Trait.Plates,0).With(Trait.Claws,0);
            foreach(var g in new[]{form,bare,bare.With(Trait.Hooves,4),form.WithAspect(Trait.Hide,Aspect.None,0)})
            {
                using var animal=new Creature(root,g,shader);
                animal.Model.GetUVs(4,owners);
                animal.Model.GetUVs(5,details);
                int limbs=0,body=0;
                var legs=new bool[animal.Model.vertexCount];
                foreach(var b in animal.AttachmentRanges())
                    if(b.part==Trait.Haunches)
                        for(int i=b.first;i<b.end;i++)legs[i]=true;
                for(int i=0;i<details.Count;i++)
                {
                    // Detail.Bark is assigned only to root strands and sap.
                    if(details[i].x!=80)continue;
                    if(owners[i].z!=(int)Trait.Hide+1 || owners[i].x!=(int)Aspect.Bloom)
                        throw new InvalidOperationException("Wrong owner for root geometry");
                    if(legs[i])limbs++;else body++;
                }
                bool rooted=g.SkinAspect==Aspect.Bloom;
                if((limbs>0)!=rooted || (body>0)!=rooted)
                    throw new InvalidOperationException("Body or leg roots depend on another socket");
            }
            Debug.Log("Wildform root ownership passed with armor, without armor or claws, with hooves and with Bloom removed.");
        }
    }
}
