using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Bind every effect to a real point on the finished part. Its skin,
        // fold delta, swimming wave and morph all follow that same vertex.
        // These ranges are deliberately outside physical collision geometry.
        readonly List<(Trait part,int source,int first,int end)> effectRanges=new();

        readonly struct AspectMount
        {
            public readonly Trait Part;
            public readonly Skin Joint;
            public readonly Vector3 Root,Across,Up,Face,Wake;
            public readonly float Size,Seed;
            public AspectMount(Trait part,Skin joint,Vector3 root,float size,int side,float seed,bool trim=false)
            {
                Part=part;
                Size=size;
                Seed=seed;
                Joint=joint;
                var slot=Catalogue.Get(part).Slot;
                float outward=slot switch {
                    Slot.Eyes or Slot.Ears=>.58f, Slot.Sides=>.48f, Slot.Mouth=>.23f,
                    Slot.Head or Slot.Build or Slot.Neck or Slot.Legs or Slot.Feet=>.81f,
                    Slot.Back when trim=>.88f,_=>.14f
                };
                float sweep=slot switch {
                    Slot.Tail=>.73f, Slot.Sides=>.41f, Slot.Back when !trim=>.41f, Slot.Mouth=>-.46f,
                    Slot.Back when trim=>.82f, Slot.Ears=>.14f,_=>.06f
                };
                Up=new Vector3(side*outward,1,sweep).normalized;
                float turn=slot switch {
                    Slot.Crown or Slot.Head or Slot.Eyes or Slot.Ears or Slot.Mouth=>.68f,
                    _=>1.19f
                };
                var normal=new Vector3(side*Sin(turn),.05f,-Cos(turn));
                // Tuck the base into moving surfaces, particularly tips
                // whose shader gives them their own sway in the wind.
                Root=root-size*(slot is Slot.Crown or Slot.Tail?.101f:.052f)*Up;
                Across=side*Vector3.Cross(normal,Up).normalized;
                Face=side*Vector3.Cross(Up,Across);
                Wake=new Vector3(side*(outward+.11f),.16f,1).normalized;
            }

            public Vector3 At(float x,float y,float z=0)=>Root+Size*(Across*x+Up*y+Face*z);
        }

        void GrowAspects()
        {
            // Do not place a new shoot on a loose spark or in a billow of
            // transparent mist. Prefer the solid stem under either layer.
            var suspended=new bool[mesh.Count];
            foreach(var range in details)
                if(range.type is Detail.Glint or Detail.Halo or Detail.Mist or Detail.Cinder or Detail.Dew or Detail.Aurora)
                    Array.Fill(suspended,true,range.start,range.end-range.start);
            var vertices=new List<int>[Catalogue.Items.Length];
            for(int i=0;i<aspectOwners.Length;i++)
            {
                if(suspended[i] || aspectCoverage[i]<.2f || aspectOwners[i] is not Trait owner ||
                    // Antlers, hair and wings grow their own branches from the original surface.
                    owner is Trait.Antlers or Trait.Mane or Trait.FlowMane or Trait.Wings or Trait.BatWings or Trait.MothWings ||
                    genes.AspectRank(owner)<2)continue;
                (vertices[(int)owner]??=new List<int>()).Add(i);
            }
            for(int t=0;t<vertices.Length;t++)
            {
                var indices=vertices[t];
                if(indices==null)continue;
                var part=(Trait)t;
                var slot=Catalogue.Get(part).Slot;
                var path=genes.AspectBranchOf(part);
                if(slot==Slot.Eyes)continue;
                bool brushes=part==Trait.SpiritTails && genes[Modifier.TailPairs]>0;
                if(slot is Slot.Legs or Slot.Feet)
                {
                    // An odd number of pairs still has left and right sockets.
                    // On a centipede use the foremost, middle and rear pairs.
                    int at=0;
                    for(int j=0;j<2*pairCount;j++)
                    {
                        var limb=limbs[j];
                        int start=at;
                        while(at<indices.Count && indices[at]<limb.last)at++;
                        if(pairCount>3 && j/2!=0 && j/2!=pairCount-1 && j/2!=pairCount/2)continue;
                        if(at>start)Place(start,at,mesh.Position(indices[start]).x<0?-1:1);
                    }
                    continue;
                }
                bool paired=brushes || slot is Slot.Ears or Slot.Sides or Slot.Head or Slot.Build or Slot.Neck ||
                    part is Trait.SweptHorns or Trait.Feelers or Trait.Tusks or Trait.Fangs or
                        Trait.ArmCrown or Trait.CrescentTail or Trait.VeilFins;
                Place(0,indices.Count,paired?1:0);
                if(paired)Place(0,indices.Count,-1);

                void Place(int from,int to,int side)
                {
                    var lo=Vector3.positiveInfinity;
                    var hi=Vector3.negativeInfinity;
                    bool limb=slot is Slot.Legs or Slot.Feet;
                    bool Eligible(Vector3 p)=>side==0 || limb || side*p.x>0;
                    for(int k=from;k<to;k++)
                    {
                        var p=mesh.Position(indices[k]);
                        if(!Eligible(p))continue;
                        lo=Vector3.Min(lo,p);
                        hi=Vector3.Max(hi,p);
                    }
                    if(lo.y>hi.y)return;
                    var size=hi-lo;
                    float span=Max(size.x,Max(size.y,size.z));
                    float scale=slot switch {
                        Slot.Eyes=>Clamp(.16f+.42f*span,.21f,.39f),
                        Slot.Mouth=>Clamp(.31f+.35f*span,.29f,.82f),
                        Slot.Legs=>Clamp(.29f+.2f*span,.32f,.78f),
                        Slot.Feet=>Clamp(.16f+.38f*span,.25f,.62f),
                        Slot.Head or Slot.Neck=>Clamp(.46f+.24f*span,.58f,1.14f),
                        Slot.Ears=>Clamp(.26f+.58f*span,.32f,.93f),
                        Slot.Build=>Clamp(.62f+.23f*span,.8f,1.45f),
                        Slot.Sides=>Clamp(.49f+.38f*span,.52f,1.82f),
                        Slot.Tail=>Clamp(.45f+.28f*span,.58f,1.47f),
                        Slot.Crown=>Clamp(.35f+.57f*span,.42f,1.58f),
                        _=>Clamp(.63f+.34f*span,.68f,1.68f)
                    };
                    // Leave the fin visible under a pair of full flowers,
                    // clouds or streamers even at rest.
                    if(slot==Slot.Sides)scale*=genes.CanFly?.61f:part==Trait.BladeFins?.568f:.647f;
                    if(brushes && path!=AspectBranch.None)scale*=.807f;
                    if(path!=AspectBranch.None && slot is Slot.Sides or Slot.Build or Slot.Back or Slot.Crown &&
                        part is not (Trait.Horn or Trait.CranialBlade))scale*=.83f;
                    // Coordinates below express the desired station within the
                    // local bounds, independent of skull shape and limb count.
                    var station=slot switch {
                        Slot.Build=>new Vector3(.92f,.88f,.51f),
                        Slot.Head=>new Vector3(.91f,.91f,.64f),
                        Slot.Neck=>new Vector3(1,.65f,.57f),
                        Slot.Eyes=>new Vector3(.86f,1,.62f),
                        Slot.Mouth=>new Vector3(.74f,.64f,0),
                        Slot.Legs=>new Vector3(1,.52f,.62f),
                        Slot.Feet=>new Vector3(.98f,.59f,.7f),
                        Slot.Tail when brushes && path!=AspectBranch.None=>new Vector3(.73f,.964f,.918f),
                        Slot.Tail=>new Vector3(.78f,.74f,1.17f),
                        Slot.Sides=>new Vector3(.81f,.87f,.56f),
                        Slot.Crown when path is AspectBranch.Phoenix or AspectBranch.Caldera or AspectBranch.Glacier
                            =>new Vector3(.81f,.76f,.57f),
                        _=>new Vector3(.83f,1.21f,.63f)
                    };
                    station.x=side==0?.5f:side>0?station.x:1-station.x;
                    var inv=new Vector3(1/Max(.071f,size.x),1/Max(.071f,size.y),1/Max(.071f,size.z));
                    // Keep smaller, independent accents spaced along the edge.
                    // They follow their own bones as a fan folds or a tail turns.
                    int Find(Vector3 target,List<int> used=null)
                    {
                        int sourceIndex=-1;
                        float best=float.PositiveInfinity;
                        int step=used==null?1:Max(1,(to-from)/4200);
                        for(int k=from;k<to;k+=step)
                        {
                            int i=indices[k];
                            var p=mesh.Position(i);
                            if(!Eligible(p))continue;
                            var d=Vector3.Scale(p-lo,inv)-target;
                            if(used==null && slot==Slot.Crown)d.y*=1.63f;
                            if(slot==Slot.Tail)d.z*=1.8f;
                            if(slot==Slot.Sides)d.x*=1.56f;
                            float score=d.sqrMagnitude+.42f*(1-aspectCoverage[i]);
                            if(score>=best)continue;
                            if(used!=null)
                            {
                                float nearest=float.PositiveInfinity;
                                foreach(int j in used)
                                    nearest=Min(nearest,(p-mesh.Position(j)).sqrMagnitude);
                                if(nearest<scale*scale*.097f)continue;
                            }
                            best=score;
                            sourceIndex=i;
                        }
                        return sourceIndex;
                    }
                    int source=Find(station);
                    if(source<0)return;
                    var weight=mesh.WeightAt(source);
                    var skin=new Skin(weight.boneIndex0,weight.boneIndex1,weight.weight1);
                    var m=new AspectMount(part,skin,mesh.Position(source),scale,side==0?1:side,
                        .713f*t+.147f*from+(side<0?1.57f:0));
                    int first=mesh.Count;
                    int rank=genes.AspectBranchRank(part);
                    if(path==AspectBranch.None)RootAspect(m,genes.AspectOf(part),genes.AspectRank(part));
                    else switch(path)
                    {
                        case AspectBranch.Phoenix: Phoenix(m,rank);break;
                        case AspectBranch.Caldera: Caldera(m,rank);break;
                        case AspectBranch.Glacier: Glacier(m,rank);break;
                        case AspectBranch.Snowfall: Snowfall(m,rank);break;
                        case AspectBranch.Orchard: Orchard(m,rank);break;
                        case AspectBranch.Briar: Briar(m,rank);break;
                        case AspectBranch.Tempest: Tempest(m,rank);break;
                        case AspectBranch.Lightning: Lightning(m,rank);break;
                        case AspectBranch.Aurora: Aurora(m,rank);break;
                        case AspectBranch.Eclipse: Eclipse(m,rank);break;
                        case AspectBranch.Daybreak: Daybreak(m,rank);break;
                        case AspectBranch.Starfall: Starfall(m,rank);break;
                    }
                    if(mesh.Count>first)effectRanges.Add((part,source,first,mesh.Count));
                    if(rank<3)return;
                    int width=slot switch {
                        Slot.Sides or Slot.Back or Slot.Build or Slot.Tail=>3,
                        Slot.Crown when part is Trait.SweptHorns or Trait.PlumeCrest=>2,
                        Slot.Neck or Slot.Head=>1,
                        _=>0
                    };
                    if(width==0)return;
                    var used=new List<int>(7){source};
                    int layers=Min(width,rank-2);
                    for(int layer=0;layer<layers;layer++)
                    {
                        // Grow out from fixed stations so an existing accent
                        // never jumps to a new feather on the following step.
                        float t=layer switch {0=>.48f,1=>.19f,_=>.79f};
                        var target=TrimStation(slot,t);
                        for(int sign=side==0?-1:side;sign<=1;sign+=2)
                        {
                            var spot=target;
                            spot.x=side==0?.5f+.5f*target.x*sign:sign>0?target.x:1-target.x;
                            int index=Find(spot,used);
                            if(index>=0)
                            {
                                used.Add(index);
                                float seed=m.Seed+2.4f*(layer+1)+.53f*sign;
                                float proportion=slot is Slot.Neck or Slot.Head?.385f:.61f-.095f*layer;
                                if(brushes)proportion*=1.22f;
                                var w=mesh.WeightAt(index);
                                var trim=new AspectMount(part,new Skin(w.boneIndex0,w.boneIndex1,w.weight1),
                                    mesh.Position(index),scale*proportion,sign,seed,true);
                                int begin=mesh.Count;
                                TrimAspect(trim,path,rank);
                                if(mesh.Count>begin)effectRanges.Add((part,index,begin,mesh.Count));
                            }
                            if(side!=0)break;
                        }
                    }
                }
            }
        }
    }
}
