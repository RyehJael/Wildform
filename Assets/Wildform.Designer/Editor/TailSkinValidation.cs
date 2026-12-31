using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class TailSkinValidation
    {
        static void Require(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException("Tail skin failed. "+label);
        }

        [MenuItem("Wildform/Check tail skin")]
        public static void Check()
        {
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            Require(shader,"Missing Wildform/Porcelain");
            var scene=EditorSceneManager.NewPreviewScene();
            try
            {
                var root=new GameObject("Tail skin comparison");
                SceneManager.MoveGameObjectToScene(root,scene);
                var finish=new List<Vector4>();
                var owners=new List<Vector4>();
                var detail=new List<Vector4>();
                var paths=new List<Vector4>();
                var coordinates=new List<Vector4>();
                var points=new List<Vector3>();
                var colors=new List<Color32>();

                // A material ID alone cannot prove that the grain continues.
                // Inspect the actual vertex field sent to the skin shader.
                (float width,Vector3 dye,int leaves,int buds) Inspect(Genome g,string label)
                {
                    using var c=new Creature(root.transform,g,shader);
                    var skin=g.Equipped(Slot.Skin).Value;
                    var tail=g.Equipped(Slot.Tail).Value;
                    var model=c.Model;
                    model.GetUVs(0,finish);
                    model.GetUVs(4,owners);
                    model.GetUVs(5,detail);
                    model.GetUVs(6,paths);
                    bool Matches(int i,Trait part)
                    {
                        var owner=owners.Count==0?default:owners[i];
                        var path=paths.Count==0?default:paths[i];
                        if(g.AspectRank(part)==0)return owner.w==0 && path.y==0;
                        return owner.w>.99f && Mathf.RoundToInt(owner.z/owner.w)==1+(int)part &&
                            Mathf.RoundToInt(owner.x/owner.w)==(int)g.AspectOf(part) &&
                            Mathf.RoundToInt(path.x/owner.w)==(int)g.AspectBranchOf(part) &&
                            Mathf.Abs(path.y/owner.w-g.AspectBranchRank(part)/(float)AspectBranches.MaxRank)<.001f;
                    }

                    // AttachmentRanges ends with the continuous loft. A whale's
                    // foil, spade blade or rattle can occupy its far half. On a
                    // forked tail the vanes are separate from the entire stem.
                    var shaft=c.AttachmentRanges().Last(r=>r.part==tail);
                    int start=shaft.first, length=shaft.end-start;
                    int end=start+(tail==Trait.ForkedTail?length*9/10:length/3);
                    Require(Matches(start-1,skin),label+" rump");
                    int grain=0;
                    float low=float.PositiveInfinity,high=float.NegativeInfinity;
                    for(int i=start;i<end;i++)
                    {
                        if(finish[i].z!=(int)Finish.Coat || !Matches(i,skin))
                            throw new InvalidOperationException($"{label} lost the skin at shaft vertex {i-start}");
                        var field=detail.Count==0?default:detail[i];
                        if(field.x!=0)throw new InvalidOperationException($"{label} accessory material on shaft {i-start}");
                        if(field.w<=.05f)continue;
                        grain++;
                        low=Mathf.Min(low,field.z);
                        high=Mathf.Max(high,field.z);
                    }
                    if(g.AspectRank(skin)>0)
                        Require(grain>(end-start)/2 && high-low>.1f,label+" missing skin texture");
                    else Require(grain==0,label+" retained skin Aspect");
                    if(tail==Trait.SpiritTails)
                    {
                        // Each additional brush grows from its own core. Do
                        // not count the guard hairs or the central loft.
                        int brushes=0;
                        foreach(var range in c.AttachmentRanges())
                        {
                            if(range.part!=tail || range.first==start)continue;
                            bool covered=false;
                            for(int i=range.first;i<range.end;i++)
                            {
                                var uv=finish[i];
                                if(uv.z!=(int)Finish.Coat || uv.w<.1f || uv.w>.3f)continue;
                                if(!Matches(i,skin) || detail[i].x!=0 || detail[i].w<=.05f)
                                    throw new InvalidOperationException(label+" uncoated side brush");
                                covered=true;
                            }
                            if(covered)brushes++;
                        }
                        Require(brushes>=2*g[Modifier.TailPairs],label+" missing side brushes");
                    }
                    if(tail!=Trait.ForkedTail)return default;

                    // Take a section at two thirds of the stock. Compare
                    // physical thickness separately from pigment and fringes.
                    model.GetVertices(points);
                    model.GetColors(colors);
                    int sides=1;
                    while(sides<length && finish[start+sides].w==finish[start].w)sides++;
                    Require(sides<length && length%sides==0,label+" malformed stock");
                    if(g.Has(Trait.Sinuous))
                    {
                        // Check both sides of the shared rump ring. The skin's
                        // travelling light should not reset at the joint.
                        if(g.AspectRank(skin)>0)
                            for(int i=start-sides;i<start+sides;i++)
                            {
                                var field=detail[i];
                                var previous=detail[i-sides];
                                float turn=Mathf.DeltaAngle(previous.z*Mathf.Rad2Deg,field.z*Mathf.Rad2Deg);
                                if(field.w<.25f || !float.IsFinite(turn) || Mathf.Abs(turn)>70)
                                    throw new InvalidOperationException(label+" discontinuous skin at the rump");
                            }

                        // The swim wave uses the fitted physical Z, while the
                        // grain advances along the curve even as it turns up.
                        model.GetUVs(1,coordinates);
                        float prior=float.NegativeInfinity;
                        for(int row=start;row<shaft.end;row+=sides)
                        {
                            float marker=0;
                            for(int i=row;i<row+sides;i++)
                            {
                                var uv=coordinates[i];
                                if(!float.IsFinite(uv.w) || Mathf.Abs(uv.w-points[i].z)>.002f)
                                    throw new InvalidOperationException(label+" displaced swim wave");
                                marker+=uv.z;
                            }
                            marker/=sides;
                            if(!(marker>prior))throw new InvalidOperationException(label+" grain doubled back");
                            prior=marker;
                        }
                        Require(prior>coordinates[shaft.end-1].w+.05f,label+" compressed grain at the bend");
                    }
                    int ring=start+(length/sides*2/3)*sides;
                    float width=Vector3.Distance(points[ring],points[ring+sides/2]);
                    var dye=Vector3.zero;
                    for(int i=ring;i<ring+sides;i++)
                    {
                        var color=colors[i];
                        dye+=new Vector3(color.r,color.g,color.b);
                    }
                    int leaves=0,buds=0;
                    foreach(var range in c.AttachmentRanges())
                    {
                        if(range.part!=tail || range.first==start)continue;
                        bool leaf=false,stem=false,sac=false;
                        for(int i=range.first;i<range.end;i++)
                        {
                            if(!Matches(i,tail))throw new InvalidOperationException(label+" skin on fluke or bud");
                            leaf|=finish[i].z==(int)Finish.Petal;
                            stem|=finish[i].z==(int)Finish.Enamel;
                            sac|=finish[i].z==(int)Finish.Luminous;
                        }
                        if(leaf)leaves++;
                        if(stem && sac)buds++;
                    }
                    return (width,dye/(sides*255f),leaves,buds);
                }

                var parts=Catalogue.Groups.SelectMany(group=>group).Distinct().ToArray();
                var scales=new Genome().With(Trait.Scales,5).WithAspect(Trait.Scales,Aspect.Bloom,5)
                    .WithAspectBranch(Trait.Scales,AspectBranch.Orchard,5);
                int tails=0,styles=0,skins=0;
                foreach(var tail in parts.Where(t=>Catalogue.Get(t).Slot==Slot.Tail))
                {
                    var body=scales.With(tail,5).WithAspect(tail,Aspect.Fire,5);
                    Inspect(body,tail.ToString());
                    tails++;
                    foreach(var style in Branches.For(tail))
                    {
                        var shape=body.With(style.Id,5);
                        Require(shape[style.Id]==5 && shape.AspectOf(tail)==Aspect.Fire,style.Id+" setup");
                        Inspect(shape,style.Id.ToString());
                        styles++;
                    }
                }
                const Trait fork=Trait.ForkedTail;
                foreach(var skin in parts.Where(t=>Catalogue.Get(t).Slot==Slot.Skin))
                {
                    var body=new Genome().With(fork,5).WithAspect(fork,Aspect.Bloom,5)
                        .WithAspectBranch(fork,AspectBranch.Orchard,5).With(skin,5)
                        .WithAspect(skin,Aspect.Frost,5).WithAspectBranch(skin,AspectBranch.Glacier,5);
                    Inspect(body,skin+" under Orchard");
                    skins++;
                }

                var nereth=Variations.All.Single(f=>f.Name=="Nereth").Genome;
                var ordinary=nereth.WithAspect(Trait.Scales,Aspect.None,0);
                var both=Inspect(nereth,"Nereth");
                var tailOnly=Inspect(ordinary,"Nereth with ordinary scales");
                var skinOnly=Inspect(nereth.WithAspect(fork,Aspect.None,0),"Nereth with plain fork");
                var plain=Inspect(ordinary.WithAspect(fork,Aspect.None,0),"Nereth with both removed");
                Require(both.leaves>2 && both.buds>0 && both.leaves==tailOnly.leaves && both.buds==tailOnly.buds,
                    "Orchard fronds or buds depend on skin");
                Require(skinOnly.leaves+skinOnly.buds+plain.leaves+plain.buds==0,"Orchard scales grew tail ornaments");
                Require(tailOnly.width<plain.width && both.width<skinOnly.width,"Orchard lost the narrow vine profile");
                Require((both.dye-tailOnly.dye).magnitude>.04f && (skinOnly.dye-plain.dye).magnitude>.04f,
                    "Orchard scales did not recolor the stock");
                Require((plain.dye-tailOnly.dye).magnitude<.1f,"Orchard tail painted the plain scales");
                Debug.Log($"Wildform tail skin passed. {tails} tails, {styles} styles, {skins} skins and four Nereth combinations.");
            }
            finally{EditorSceneManager.ClosePreviewScene(scene);}
        }
    }
}
