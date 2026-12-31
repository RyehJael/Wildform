using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    // Look for crossed surfaces between independently equipped parts. Roots
    // are supposed to overlap their supporting tissue, and repeated leaves,
    // feathers and locks of the same part intentionally overlap one another.
    public static class AttachmentValidation
    {
        // Ears and crowns grow through the hair. A long ruff can also
        // brush the shoulders and mantle. Keep testing the face and feet.
        static bool PartsHair(Trait hair,Trait part) =>
            (hair is Trait.Mane or Trait.FlowMane) && (part==Trait.MantleFins ||
                Catalogue.Get(part).Slot is Slot.Ears or Slot.Crown or Slot.Legs);

        sealed class Region
        {
            public Trait part;
            public int first,end;
            public Bounds bounds;
            public readonly List<int> faces=new();

            public void Measure(List<Vector3> vertices)
            {
                bounds=new Bounds(vertices[first],Vector3.zero);
                for(int j=first+1;j<end;j++)bounds.Encapsulate(vertices[j]);
            }
        }

        readonly struct Triangle
        {
            readonly Vector3 a,b,c;
            public readonly Bounds bounds;
            public Triangle(Vector3 p,Vector3 q,Vector3 r)
            {
                a=p; b=q; c=r;
                var box=new Bounds(a,Vector3.zero);
                box.Encapsulate(b);
                box.Encapsulate(c);
                bounds=box;
            }

            // Open segment against a triangle. Tangency and shared end points
            // do not imply a penetrating surface.
            bool Cut(Vector3 p,Vector3 q)
            {
                var d=q-p;
                var e=b-a;
                var f=c-a;
                var h=Vector3.Cross(d,f);
                float det=Vector3.Dot(e,h);
                if(Mathf.Abs(det)<1e-10f)return false;
                float inv=1/det;
                var s=p-a;
                float u=Vector3.Dot(s,h)*inv;
                if(u<0 || u>1)return false;
                var k=Vector3.Cross(s,e);
                float v=Vector3.Dot(d,k)*inv;
                if(v<0 || u+v>1)return false;
                float t=Vector3.Dot(f,k)*inv;
                return t>0 && t<1;
            }
            public bool Crosses(Triangle t) => bounds.Intersects(t.bounds) &&
                (Cut(t.a,t.b)||Cut(t.b,t.c)||Cut(t.c,t.a)||
                 t.Cut(a,b)||t.Cut(b,c)||t.Cut(c,a));
        }

        [MenuItem("Wildform/Check attachment clearance",true)]
        static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode;

        // The release build checks the named recipes. The menu command adds
        // dense deterministic mixtures with maximum and varied ranks.
        public static void CheckForms() => Run(0);
        public static void CheckPufferSpines() => Run(72,true);

        [MenuItem("Wildform/Check attachment clearance")]
        public static void CheckMixtures() => Run(72);

        static void Run(int extras,bool pufferOnly=false)
        {
            const int poses=11;
            var scene=EditorSceneManager.NewPreviewScene();
            var parent=new GameObject("Attachment test");
            SceneManager.MoveGameObjectToScene(parent,scene);
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            var baked=new Mesh { indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
            var points=new List<Vector3>();
            var indices=new List<int>();
            var candidates=new List<Triangle>();
            int designs=0,pairs=0,detailed=0;
            int conflicts=0;

            Triangle Face(int i) => new(points[indices[i]],points[indices[i+1]],points[indices[i+2]]);
            bool Crosses(Region a,Region b)
            {
                candidates.Clear();
                foreach(int index in a.faces)
                {
                    var tri=Face(index);
                    if(tri.bounds.Intersects(b.bounds))candidates.Add(tri);
                }
                if(candidates.Count==0)return false;
                foreach(int index in b.faces)
                {
                    var tri=Face(index);
                    if(!tri.bounds.Intersects(a.bounds))continue;
                    foreach(var other in candidates)
                        if(other.Crosses(tri))return true;
                }
                return false;
            }

            void Check(Genome genome,string label)
            {
                if(pufferOnly && !genome.Has(Trait.Quills))return;
                designs++;
                using var creature=new Creature(parent.transform,genome,shader);
                var renderer=creature.Root.GetComponent<SkinnedMeshRenderer>();
                creature.Model.GetTriangles(indices,0);
                var regions=new List<Region>();
                // The loft generator emits each part in a contiguous block.
                // Connectors with a root on the torso belong to the torso.
                var owners=new Region[creature.Model.vertexCount];
                foreach(var (part,first,end) in creature.AttachmentRanges())
                {
                    if(first>=end)throw new InvalidOperationException($"{label} has an empty {part}.");
                    var region=new Region {part=part,first=first,end=end};
                    regions.Add(region);
                    for(int i=first;i<end;i++)owners[i]=region;
                }
                for(int i=0;i<indices.Count;i+=3)owners[indices[i]]?.faces.Add(i);
                for(int frame=0;frame<poses;frame++)
                {
                    if(frame<7)
                    {
                        Trait? cue=frame<4?null:frame<6?Trait.Wings:Trait.Trunk;
                        creature.Animate(.15f,frame>=2,cue,.46f,1);
                    }
                    else
                    {
                        // Allow a complete launch before testing flight. Vary
                        // the intervals so the checks cover different phases.
                        int ticks=frame switch {7=>71,8=>9,9=>14,_=>11};
                        for(int j=0;j<ticks;j++)creature.Animate(1/60f,MotionSpeed.Fast,null,1,1);
                    }
                    renderer.BakeMesh(baked);
                    baked.GetVertices(points);
                    foreach(var region in regions)region.Measure(points);
                    for(int i=0;i<regions.Count;i++)
                    for(int j=i+1;j<regions.Count;j++)
                    {
                        var a=regions[i];
                        var b=regions[j];
                        if(a.part==b.part)continue;
                        if(pufferOnly && a.part!=Trait.Quills && b.part!=Trait.Quills)continue;
                        if(PartsHair(a.part,b.part) || PartsHair(b.part,a.part))continue;
                        pairs++;
                        if(!a.bounds.Intersects(b.bounds))continue;
                        detailed++;
                        if(!Crosses(a,b))continue;
                        if(!pufferOnly)throw new InvalidOperationException($"{label}, pose {frame}, {a.part} intersects {b.part}. Ranks {genome.Encode()}");
                        Debug.Log($"Wildform spine collision {label}, pose {frame}, {a.part} at {a.bounds.center} intersects {b.part} at {b.bounds.center}.");
                        conflicts++;
                        return;
                    }
                }
            }

            try
            {
                for(int index=0;index<Form.RecipeCount;index++)
                {
                    var recipe=Form.RecipeAt(index);
                    Check(recipe.Genome,recipe.Name);
                    if(recipe.Genome.AspectBranchOf(Trait.Wings)==AspectBranch.Snowfall)
                    {
                        var bare=recipe.Genome;
                        var frost=recipe.Genome;
                        foreach(var part in new[]{Trait.PlumeCrest,Trait.Wings,Trait.Talons,Trait.PlumeTail,Trait.Feathers})
                        {
                            bare=bare.WithAspect(part,Aspect.None,0);
                            frost=frost.WithAspectBranch(part,AspectBranch.Snowfall,0);
                        }
                        Check(bare,recipe.Name+" plain");
                        Check(frost,recipe.Name+" Frost");
                        // As the train descends, the trailing toes pass on
                        // either side. Check the arc between both extremes.
                        for(int rank=0;rank<Catalogue.MaxRank;rank++)
                            Check(recipe.Genome.WithAspectBranch(Trait.PlumeTail,AspectBranch.Snowfall,rank),
                                recipe.Name+" Snowfall train "+rank);
                    }
                    if(recipe.Genome[Branch.CrescentWings]>0)
                    {
                        // These three sockets share the wing's swept volume.
                        // Exercise the crown and tail when their charge clears.
                        var plain=recipe.Genome;
                        var storm=recipe.Genome;
                        var tempest=recipe.Genome;
                        foreach(var part in new[]{Trait.BatWings,Trait.SweptHorns,Trait.SpiritTails})
                        {
                            plain=plain.WithAspect(part,Aspect.None,0);
                            storm=storm.WithAspectBranch(part,AspectBranch.Lightning,0);
                            tempest=tempest.WithAspectBranch(part,AspectBranch.Tempest,5);
                        }
                        Check(plain,recipe.Name+" plain");
                        Check(storm,recipe.Name+" Storm");
                        Check(tempest,recipe.Name+" Tempest");
                        Check(recipe.Genome.WithAspectBranch(Trait.SweptHorns,AspectBranch.Lightning,1),recipe.Name+" first charge");
                    }
                    if(recipe.Genome.Has(Trait.Quills))
                        for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                            if(rank!=recipe.Genome[Trait.Quills])
                                Check(recipe.Genome.With(Trait.Quills,rank),recipe.Name+" spines "+rank);
                    // The cheek fringe and the final layer of trailing locks
                    // use different roots. Both must clear the raised lids.
                    if(recipe.Genome[Branch.OctopusMantle]>0)
                        for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                            Check(recipe.Genome.With(Trait.Mane,rank),recipe.Name+" mane "+rank);
                    // The emerging bridges can sweep past a different part of
                    // the shoulder than the completed belly shield.
                    if(recipe.Genome.Has(Trait.Shell))
                        for(int rank=1;rank<recipe.Genome[Trait.Shell];rank++)
                            Check(recipe.Genome.With(Trait.Shell,rank),recipe.Name+" shell "+rank);
                }
                if(pufferOnly)
                {
                    for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                    {
                        var starter=new Genome().With(Trait.Quills,rank);
                        var walker=starter.With(Trait.Striders,4).With(Trait.ArchNeck,3).With(Trait.KeenEyes,3).With(Trait.Length,3);
                        Check(walker,"Walker spines "+rank);
                        foreach(var side in Catalogue.Groups[Catalogue.PageOf(Trait.Wings)])
                            Check(starter.With(side,Catalogue.MaxRank),$"Puffer spines {rank} with {side}");
                    }
                }
                if(extras>0 && !pufferOnly)
                {
                    // On narrow heads the brow, ear and horn must share a
                    // small patch of skull even during a listening gesture.
                    var unicorn=Array.Find(Form.All,v=>v.Name=="Unicorn").Genome;
                    var mare=unicorn.With(Trait.Horn,0).With(Modifier.EyeSize,2).With(Modifier.NeckArch,2)
                        .With(Modifier.NeckRise,2).With(Modifier.HairCoverage,3)
                        .WithAspect(Trait.FlowMane,Aspect.Sun,5).WithAspectBranch(Trait.FlowMane,AspectBranch.Daybreak,5);
                    foreach(var id in new[]{Modifier.EyeSpacing,Modifier.EyeHeight,Modifier.EyeSize,
                        Modifier.EarWidth,Modifier.EarTilt})
                        Check(mare.With(id,Modifiers.Get(id).Max),"Mare "+id);
                    Check(unicorn.With(Modifier.EarWidth,Modifiers.Get(Modifier.EarWidth).Max),"Unicorn wide ears");

                    // Short shafts have to lift the entire fan or lure clear of
                    // oversized compound eyes, even at the bottom of a sweep.
                    var insect=Array.Find(Variations.All,v=>v.Name=="Dragonfly").Genome.With(Trait.Feelers,5);
                    Check(insect.WithAspect(Trait.Feelers,Aspect.Bloom,5),"Dragonfly leaves");
                    Check(insect.With(Branch.FanFeelers,5).WithAspect(Trait.Feelers,Aspect.Sun,5)
                        .WithAspectBranch(Trait.Feelers,AspectBranch.Starfall,5),"Dragonfly combs");
                    Check(insect.With(Branch.BeaconFeelers,5).WithAspect(Trait.Feelers,Aspect.Storm,5)
                        .WithAspectBranch(Trait.Feelers,AspectBranch.Tempest,5),"Dragonfly lures");
                    Check(insect.With(Branch.ClubFeelers,5).WithAspect(Trait.Feelers,Aspect.Frost,5),"Dragonfly clubs");
                }
                // Exercise the full sweep of the arm web and the shoulders
                // with separate equipment at rest, during launch and in flight.
                if(extras>0 && !pufferOnly)
                foreach(var form in Form.All)
                {
                    var g=form.Genome;
                    if(g[Branch.WebbedArms]==0 && g[Branch.KnuckleWalk]==0)continue;
                    Check(g.With(Trait.Wings,5).With(Trait.Horn,4),form.Name+" feather wings");
                    var coat=g.Equipped(Slot.Skin)??Trait.Sleek;
                    Check(g.Equip(coat).With(Trait.Fins,4).With(Trait.TuftTail,4).WithAspect(coat,Aspect.Frost,5),form.Name+" fins");
                    Check(g.With(Trait.Antlers,4).With(Trait.Spines,4).With(Trait.Verdant,4),form.Name+" antlers");
                    Check(g.With(Trait.BatWings,5).With(Trait.SweptHorns,4),form.Name+" bat wings");
                    Check(g.With(Trait.MothWings,5).With(Trait.Feelers,4),form.Name+" moth wings");
                    Check(g.With(Trait.DorsalFin,5).With(Trait.CrescentTail,4),form.Name+" dorsal fin");
                    Check(g.With(Trait.Mane,5).With(Trait.PlumeTail,4),form.Name+" mane");
                }
                for(int i=0;i<extras;i++)
                {
                    var random=new System.Random((i+Form.All.Length)*971);
                    var g=new Genome();
                    for(int page=0;page<=Catalogue.PageOf(Trait.Fur);page++)
                    {
                        var group=Catalogue.Groups[page];
                        g=g.With(group[random.Next(group.Length)],i<33?Catalogue.MaxRank:random.Next(1,Catalogue.MaxRank+1));
                    }
                    Check(g,"Mixed design "+(i+1));
                }
                if(conflicts>0)throw new InvalidOperationException($"{conflicts} spine conflicts in {designs} designs.");
                Debug.Log($"Wildform attachment check passed. {designs} designs, {poses} poses each, {pairs} pairs, {detailed} triangle tests.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
