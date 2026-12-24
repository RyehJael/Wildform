using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class GrowthValidation
    {
        [MenuItem("Wildform/Check part growth",true)]
        static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Wildform/Check part growth")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            try
            {
                var parent=new GameObject("Part growth test");
                SceneManager.MoveGameObjectToScene(parent,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var indices=new List<int>();
                var paired=new[]{Trait.ManyEyes,Trait.Crawler,Trait.Tentacles,Trait.Filaments};
                foreach(var part in paired)
                for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                {
                    using var c=new Creature(parent.transform,new Genome().With(part,rank),shader);
                    CheckPairs(c,part,rank,indices);
                }

                foreach(var form in Form.All) CheckRecipe(form,parent.transform,shader);
                CheckStanceAndArms(parent.transform,shader,indices);
                var tails=Catalogue.Groups[Catalogue.PageOf(Trait.Tail)];
                foreach(var part in tails.Append(Trait.ArmCrown).Append(Trait.Shell).Append(Trait.Wings)
                    .Append(Trait.Quills).Append(Trait.VeilFins))
                    CheckTransitions(part,parent.transform,shader);
                for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                {
                    var genes=new Genome().With(Trait.Mantled,rank).With(Trait.ArmCrown,rank);
                    using var c=new Creature(parent.transform,genes,shader);
                    var bones=c.Root.GetComponent<SkinnedMeshRenderer>().bones;
                    int count=bones.Count(b=>b.name.StartsWith("Arm ") && b.name.EndsWith(".0"));
                    int clubs=bones.Count(b=>b.name.StartsWith("Club ") && b.name.EndsWith(".0"));
                    if(count!=2*Mathf.Min(4,rank) || clubs!=(rank==5?2:0))
                        throw new InvalidOperationException($"Grasping arms {rank} has {count} arms and {clubs} clubs.");
                }
                Debug.Log($"Wildform recipe checks passed. {Form.All.Length} manual rebuilds, {tails.Length+5} attachment growth sequences and all five grasping arm ranks.");

                var shapes=new Dictionary<string,Vector3[]>();
                void AddShape(Genome genes,string name)
                {
                    using var c=new Creature(parent.transform,genes,shader);
                    var points=c.Model.vertices;
                    if(points.Length==0) throw new InvalidOperationException(name+" produced an empty mesh.");
                    for(int i=0;i<points.Length;i++)
                    {
                        var p=points[i];
                        float length=p.sqrMagnitude;
                        if(float.IsNaN(length) || float.IsInfinity(length))
                            throw new InvalidOperationException($"{name} has a non-finite vertex at {i}.");
                    }
                    foreach(var previous in shapes)
                    {
                        if(previous.Value.Length!=points.Length) continue;
                        int i=0;
                        while(i<points.Length && previous.Value[i]==points[i]) i++;
                        if(i==points.Length)
                            throw new InvalidOperationException($"{name} has the same shape as {previous.Key}.");
                    }
                    shapes.Add(name,points);
                }

                AddShape(new Genome(),"Starter");
                var heads=Catalogue.Groups[Catalogue.PageOf(Trait.WedgeHead)];
                var necks=Catalogue.Groups[Catalogue.PageOf(Trait.TaperNeck)];
                foreach(var group in new[]{Catalogue.Groups[Catalogue.PageOf(Trait.Length)],heads,necks})
                foreach(var part in group)
                {
                    CheckTransitions(part,parent.transform,shader);
                    for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                        AddShape(new Genome().With(part,rank),$"{part} rank {rank}");
                }

                // Replace either slot on an already paired design. The other
                // selection and its existing rank must survive untouched.
                foreach(var head in heads)
                foreach(var neck in necks)
                {
                    var original=new Genome().With(head,3).With(neck,4);
                    CheckSwap(original,Slot.Head,head,heads,neck);
                    CheckSwap(original,Slot.Neck,neck,necks,head);
                }

                var grounded=new Genome().With(Trait.HighNeck,3).With(Trait.Striders,3);
                float shortSpan=ManeSpan(parent.transform,grounded,shader,1);
                float adultSpan=ManeSpan(parent.transform,grounded,shader,4);
                float fullSpan=ManeSpan(parent.transform,grounded,shader,Catalogue.MaxRank);
                if(adultSpan<=shortSpan || fullSpan<=adultSpan)
                    throw new InvalidOperationException($"Mane spans did not grow at ranks 1, 4 and 5 ({shortSpan:F3}, {adultSpan:F3}, {fullSpan:F3}).");
                CheckFlow(parent.transform,shader);
                Debug.Log($"Wildform part growth passed. {paired.Length*Catalogue.MaxRank} pair counts, {shapes.Count-1} body, head and neck shapes, "+
                    $"{heads.Length*necks.Length} head/neck combinations, mane span {shortSpan:F3} to {fullSpan:F3}.");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        static void CheckTransitions(Trait part,Transform parent,Shader shader)
        {
            var baseGenes=part==Trait.ArmCrown?new Genome().With(Trait.Mantled,5):
                Catalogue.PageOf(part)<=Catalogue.PageOf(Trait.TaperNeck)?new Genome():
                new Genome().With(Trait.Lithe,3).With(Trait.Length,2);
            using var starter=new Creature(parent,baseGenes,shader);
            Creature last=starter;
            var baked=part==Trait.Wings?new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32}:null;
            float lastSpan=0;
            try
            {
                // Check both directions, including the topology changes when
                // pairs sprout. A blend must exist, have finite offsets, and end.
                for(int step=1;step<2*Catalogue.MaxRank;step++)
                {
                    int rank=Catalogue.MaxRank-Mathf.Abs(step-Catalogue.MaxRank);
                    var next=new Creature(parent,baseGenes.With(part,rank),shader,last);
                    if(last!=starter)last.Dispose();
                    last=next;
                    var model=next.Model;
                    if(model.GetBlendShapeIndex("Growth")!=0 || model.GetBlendShapeFrameCount(0)!=1 ||
                        (part!=Trait.Wings && model.blendShapeCount!=1))
                        throw new InvalidOperationException($"Missing growth for {part} at rank {rank}.");
                    var delta=new Vector3[model.vertexCount];
                    model.GetBlendShapeFrameVertices(0,0,delta,null,null);
                    float biggest=0;
                    foreach(var v in delta)
                    {
                        if(!float.IsFinite(v.sqrMagnitude))
                            throw new InvalidOperationException($"Invalid growth for {part} at rank {rank}.");
                        biggest=Mathf.Max(biggest,v.sqrMagnitude);
                    }
                    if(part==Trait.Wings)
                    {
                        // A sprouting or resizing wing must stay tucked through
                        // the edit, including the first frame of the blend.
                        var renderer=next.Root.GetComponent<SkinnedMeshRenderer>();
                        float peak=0,span=0;
                        for(int frame=0;frame<=4;frame++)
                        {
                            next.Animate(.025f,false,null,1,frame*.25f);
                            renderer.BakeMesh(baked);
                            baked.RecalculateBounds();
                            span=baked.bounds.size.x;
                            peak=Mathf.Max(peak,span);
                        }
                        if(!(peak<=1.1f*Mathf.Max(lastSpan,span)))
                            throw new InvalidOperationException($"Feather wings flared during growth to rank {rank}.");
                        lastSpan=span;
                    }
                    else next.Animate(.1f,false,null,1,1);
                    if(biggest<.00001f || next.Root.GetComponent<SkinnedMeshRenderer>().GetBlendShapeWeight(0)!=0)
                        throw new InvalidOperationException($"Incomplete growth for {part} at rank {rank}.");
                }
            }
            finally
            {
                if(last!=starter)last.Dispose();
                if(baked!=null)UnityEngine.Object.DestroyImmediate(baked);
            }
        }

        static void CheckRecipe(Form form,Transform parent,Shader shader)
        {
            // Rebuild one rank at a time, from the last visible row back to
            // the first. No template reference survives a save round trip.
            var rebuilt=new Genome();
            foreach(var part in Catalogue.Groups.SelectMany(page=>page).Reverse())
                for(int r=1;r<=form.Genome[part];r++)
                    rebuilt=rebuilt.With(part,r);
            foreach(var path in Branches.All)
                for(int r=1;r<=form.Genome[path.Id];r++)
                    rebuilt=rebuilt.With(path.Id,r);
            foreach(var part in Catalogue.Groups.SelectMany(page=>page))
                for(int r=1;r<=form.Genome.AspectRank(part);r++)
                    rebuilt=rebuilt.WithAspect(part,form.Genome.AspectOf(part),r);
            foreach(Proportion p in Enum.GetValues(typeof(Proportion)))rebuilt=rebuilt.With(p,form.Genome[p]);
            if(rebuilt.Encode()!=form.Genome.Encode() || !Genome.TryDecode(rebuilt.Encode(),out var restored))
                throw new InvalidOperationException(form.Name+" cannot be recreated from the catalogue.");
            using var a=new Creature(parent,form.Genome,shader);
            using var b=new Creature(parent,restored,shader);
            var ra=a.Root.GetComponent<SkinnedMeshRenderer>();
            var rb=b.Root.GetComponent<SkinnedMeshRenderer>();
            if(!ra.bones.Select(x=>x.name).SequenceEqual(rb.bones.Select(x=>x.name)) ||
                !a.Model.vertices.SequenceEqual(b.Model.vertices) ||
                !a.Model.colors32.SequenceEqual(b.Model.colors32) ||
                !a.Model.triangles.SequenceEqual(b.Model.triangles) ||
                !a.Model.boneWeights.SequenceEqual(b.Model.boneWeights))
                throw new InvalidOperationException(form.Name+" geometry differs after manual reconstruction.");
            var vertices=a.Model.vertices;
            var weights=a.Model.boneWeights;
            int count=ra.bones.Length;
            for(int i=0;i<vertices.Length;i++)
            {
                float length=vertices[i].sqrMagnitude;
                var w=weights[i];
                if(!float.IsFinite(length) || w.boneIndex0>=count || w.boneIndex1>=count ||
                    !(w.weight0>=0 && w.weight1>=0 && Mathf.Abs(w.weight0+w.weight1-1)<.00001f))
                    throw new InvalidOperationException($"{form.Name} has invalid skin at vertex {i}.");
            }
            if(form.Genome.Has(Trait.SpiritTails) && 1+ra.bones.Count(x=>
                x.name.StartsWith("Brush ") && x.name.EndsWith(".1"))!=2*form.Genome[Trait.SpiritTails]-1)
                throw new InvalidOperationException(form.Name+" has an incomplete tail fan.");
            if(form.Genome.Has(Trait.Wings) || form.Genome.Has(Trait.BatWings))
                for(int i=0;i<2;i++)
                    if(!ra.bones.Any(x=>x.name=="Wing wrist "+i && x.parent.name=="Wing elbow "+i &&
                        x.parent.parent.name=="Wing root "+i))
                        throw new InvalidOperationException(form.Name+" has a broken flight chain.");
        }

        static void CheckPairs(Creature c,Trait part,int rank,List<int> indices)
        {
            // An unused transform should never count as a visible eye or limb.
            // Each eye has one lens joint and each articulated limb one sole.
            var bones=c.Root.GetComponent<SkinnedMeshRenderer>().bones;
            var used=new bool[bones.Length];
            var weights=c.Model.boneWeights;
            c.Model.GetTriangles(indices,0);
            foreach(int index in indices)
            {
                var w=weights[index];
                if(w.weight0>0) used[w.boneIndex0]=true;
                if(w.weight1>0) used[w.boneIndex1]=true;
            }
            bool eyes=part==Trait.ManyEyes;
            int left=0,right=0;
            for(int i=0;i<bones.Length;i++)
            {
                if(!used[i]) continue;
                string name=bones[i].name;
                if(eyes ? name!="Lens" : !name.StartsWith("Sole ",StringComparison.Ordinal)) continue;
                if(bones[i].position.x<0) left++;
                else right++;
            }
            int pairs=eyes ? rank+1 : part==Trait.Filaments ? 1+rank/2 :
                part==Trait.Tentacles ? c.Genes.TentaclePairs : rank;
            if(left!=pairs || right!=pairs)
                throw new InvalidOperationException($"{part} rank {rank} expected {pairs} pairs, found {left} left and {right} right.");
        }

        static void CheckStanceAndArms(Transform parent,Shader shader,List<int> indices)
        {
            var baseForm=new Genome().With(Trait.Upright,5).With(Trait.Haunches,5).With(Trait.HeavyNeck,3);
            float Rise(int rank)
            {
                using var c=new Creature(parent,baseForm.With(Branch.TallStance,rank),shader);
                var bones=c.Root.GetComponent<SkinnedMeshRenderer>().bones;
                return bones.Single(b=>b.name=="Head").position.y-bones.Single(b=>b.name=="Pelvis").position.y;
            }
            if(Rise(5)<Rise(0)+.25f)
                throw new InvalidOperationException("Tall stance failed to lift the head relative to the hips.");

            var octopus=Form.All.Single(f=>f.Name=="Octopus").Genome;
            if(octopus.TentaclePairs!=4 || octopus.With(Branch.WebbedArms,0).TentaclePairs!=5)
                throw new InvalidOperationException("Removing the arm web must restore all five pairs.");
            using var animal=new Creature(parent,octopus,shader);
            CheckPairs(animal,Trait.Tentacles,octopus[Trait.Tentacles],indices);
            var tips=animal.Root.GetComponent<SkinnedMeshRenderer>().bones
                .Where(b=>b.name.StartsWith("Arm tip ",StringComparison.Ordinal) && b.childCount==0).ToArray();
            animal.Animate(1/60f,MotionSpeed.Idle,null,1,1);
            var start=tips.Select(t=>t.localRotation).ToArray();
            for(int frame=0;frame<30;frame++)animal.Animate(1/60f,MotionSpeed.Slow,null,1,1);
            if(tips.Length!=8 || tips.Where((t,i)=>Quaternion.Angle(t.localRotation,start[i])<.5f).Any())
                throw new InvalidOperationException("The eight free ends should curl independently of their supporting arms.");
        }

        static void CheckSwap(Genome original,Slot slot,Trait current,Trait[] choices,Trait retained)
        {
            foreach(var next in choices)
            {
                if(next==current) continue;
                var changed=original.With(next,2);
                if(original.Conflict(next)!=current || changed.Equipped(slot)!=next || changed.Has(current) ||
                   changed[next]!=2 || changed[retained]!=original[retained] || changed.Count!=2)
                    throw new InvalidOperationException($"Replacing {current} with {next} failed alongside {retained}.");
            }
        }

        static float ManeSpan(Transform parent,Genome grounded,Shader shader,int rank)
        {
            using var c=new Creature(parent,grounded.With(Trait.Mane,rank),shader);
            var bones=c.Root.GetComponent<SkinnedMeshRenderer>().bones;
            float jaw=Array.Find(bones,b=>b.name=="Jaw").position.y;
            var points=c.Model.vertices;
            float low=float.PositiveInfinity, high=float.NegativeInfinity;
            bool underChin=false;
            // The collar and the trailing locks have separate growth sockets.
            foreach(var hair in c.AttachmentRanges().Where(b=>b.part==Trait.Mane))
            for(int i=hair.first;i<hair.end;i++)
            {
                var p=points[i];
                low=Mathf.Min(low,p.y);
                high=Mathf.Max(high,p.y);
                if(Mathf.Abs(p.x)<.2f*c.Diameter && p.y<jaw) underChin=true;
            }
            if(!(low<high)) throw new InvalidOperationException($"Mane rank {rank} has no vertical span.");
            if(rank==Catalogue.MaxRank && !underChin)
                throw new InvalidOperationException("Full mane does not reach under the chin.");
            return high-low;
        }

        static void CheckFlow(Transform parent,Shader shader)
        {
            var unicorn=Form.All.Single(f=>f.Name=="Unicorn").Genome;
            float Length(Creature animal)
            {
                var points=animal.Model.vertices;
                float front=float.PositiveInfinity,back=float.NegativeInfinity;
                foreach(var hair in animal.AttachmentRanges().Where(b=>b.part==Trait.FlowMane))
                for(int i=hair.first;i<hair.end;i++)
                {
                    front=Mathf.Min(front,points[i].z);
                    back=Mathf.Max(back,points[i].z);
                }
                if(!(front<back))throw new InvalidOperationException("Flowing mane has no length.");
                return back-front;
            }
            using var mid=new Creature(parent,unicorn.With(Trait.FlowMane,3),shader);
            using var full=new Creature(parent,unicorn,shader);
            if(unicorn[Trait.FlowMane]!=Catalogue.MaxRank || Length(full)<=Length(mid))
                throw new InvalidOperationException("The Unicorn needs a longer full-rank mane.");

            // Measure the tips relative to their own curls so head motion
            // alone cannot pass for movement of the hair.
            var tips=full.Root.GetComponent<SkinnedMeshRenderer>().bones.Where(b=>b.name.StartsWith("Mane tip ")).ToArray();
            full.Animate(1/30f,MotionSpeed.Idle,null,1,1);
            var rest=tips.Select(b=>b.localRotation).ToArray();
            for(int i=0;i<30;i++)full.Animate(1/30f,MotionSpeed.Fast,null,1,1);
            if(!tips.Where((b,i)=>Quaternion.Angle(rest[i],b.localRotation)>3).Any())
                throw new InvalidOperationException("The Unicorn's mane tips do not move independently.");
        }
    }
}
