using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Grow the outermost locks in fitted space. The circular parting
        // fans around the temples, the long parting runs along the neck.
        // Both hand their weight to the torso as they leave the shoulders.
        void ManePlumes(ManeStyle style,Trait part,Vector3 poll,float crest,float wide,
            float rank,float length,float volume,float flow,float curl)
        {
            bool collar=part==Trait.Mane;
            bool crowded=HasSlot(Slot.Sides);
            float loft=(.46f+.54f*rank)*(.27f+.73f*style.Power)*Sqrt(volume);
            float sweep=(.57f+.43f*rank)*length*(1+.24f*flow)*(crowded?.78f:1);
            float fall=Clamp(poll.y+crest-Reshape(Surface(.14f,PI*.5f)).y,.35f,2.37f);
            float power=style.Branch;
            int level=style.Step;
            var branch=style.Path;
            // A mirrored pair is planted at each station. Subsequent passes
            // occupy the gaps between established follicles.
            int pairs=(style.Stage==3?3:style.Stage==4?5:8)+level/2;
            for(int i=0;i<pairs;i++)
            for(int side=-1;side<=1;side+=2)
            {
                float u=Repeat(i*.618034f+.049f,1);
                float theta=u*(collar?1.88f:.89f);
                float seed=i*2.39996f+.31f*side;
                float temple=Sin(theta);
                float high=Cos(theta);
                float mid=1-.61f*u;
                float splay=(collar?1.04f:.84f)*temple;
                var start=poll+new Vector3(side*wide*.73f*temple,crest*.83f*high,
                    collar?.066f:u*.84f*sweep);
                if(!collar)start.y-=.36f*u*fall;
                float size=loft*(1+.143f*Sin(seed*5));
                float run=sweep*(1-.37f*u)*(.86f+.166f*Cos(seed*3.3f));
                float breadth=(i>7?.072f:i%3==1?.151f:.244f)*size;
                float phase=.43f*Sin(seed*3)+1.4f*u+.24f*side;
                var across=new Vector3(side*high,-temple,0);
                var outwards=new Vector3(side*temple,high,0);
                float sway=(.081f+.067f*u)*style.Power;
                int rings=42;
                int facets=9;
                float flat=.48f;
                float spiral=.043f;
                // Local X spreads along the temple, Y lifts or drops
                // against gravity and positive Z leads away from the face.
                Vector3 Spine(float t)
                {
                    Vector3 Point(float x,float y,float z)
                    {
                        // Follow the slope of the existing hair. The outer
                        // layers travel further down the neck, leaving only
                        // the innermost plumes free to lift above the crown.
                        float drape=Ease(.012f,.96f,t);
                        float fan=collar?.79f:1;
                        float drop=collar?.52f*u*drape:
                            fall*(.14f+.96f*u)*drape+.39f*u*t;
                        float lean=collar?1:1.19f+.356f*u;
                        var p=start+new Vector3(side*x*size*fan,y*size*fan-drop,
                            z*run*lean+(collar?.16f:.69f)*t*sweep);
                        p.y=Max(.31f+Min(.37f,breadth),p.y);
                        return p;
                    }
                    float bow=Sin(PI*t);
                    float spread=splay*Ease(0,.64f,t);
                    float rise=mid*t;
                    float wave=Sin(8.2f*t+phase);
                    float wisp=Sin(15.4f*t+seed);
                    float free=Ease(.05f,.85f,t);
                    float heave=(.11f+.09f*curl)*wave*free;
                    var p=style.Family switch {
                        Aspect.Fire=>Point(spread+.19f*wisp*t,2.15f*rise+.46f*bow+.28f*wave*t,
                            2.16f*t-.32f*wave*t+.11f*wisp*t),
                        Aspect.Frost=>Point(spread+.29f*t,.99f*rise+.37f*bow-.79f*u*t,2.21f*t),
                        Aspect.Storm=>Point(spread+.34f*wave*free,.92f*rise+.52f*bow+3*heave,3.65f*t),
                        Aspect.Moon=>Point(spread+.31f*wave*t,1.36f*rise+.65f*Sin(6.4f*t+phase)*t+.66f*bow,
                            3.17f*t-.38f*wave*t),
                        _=>Point(splay*1.7f*t+.08f*wave*t,1.76f*high*t+.391f*bow,1.87f*t)
                    };
                    if(level==0)return p;
                    Vector3 next;
                    switch(branch)
                    {
                        case AspectBranch.Phoenix:
                            // An upswept feather bows into the next, then
                            // breaks away in a long, separately moving barb.
                            next=Point(spread+.49f*bow+.19f*wave*t,
                                2.53f*rise+.41f*bow+.59f*Sin(7.21f*t+phase)*t+heave,4.6f*t);
                            break;
                        case AspectBranch.Caldera:
                            float crack=Abs(Sin(10*t+seed))-.5f;
                            next=Point(spread+.16f*crack*t,1.01f*high*t+.47f*bow+.13f*crack*t,
                                2.48f*t+.12f*crack*t);
                            break;
                        case AspectBranch.Snowfall:
                            next=Point(spread+.44f*bow+.24f*wave*t,1.55f*mid*bow+.29f*rise+
                                .36f*Sin(6.6f*t+phase)*free-.91f*u*t,3.46f*t+.29f*wisp*t);
                            break;
                        case AspectBranch.Tempest:
                            // Freely rolling tips leave open pockets of air.
                            float turn=8.54f*t+phase;
                            next=Point(spread+.57f*wave*free,1.24f*rise+.63f*bow+
                                (1.08f+.19f*curl)*Sin(turn)*t,4.69f*t-1.03f*Cos(turn)*t);
                            break;
                        case AspectBranch.Lightning:
                            float bolt=Abs(Repeat(6*t+phase,2)-1)-.5f;
                            float zig=Abs(Repeat(14*t+seed,2)-1)-.5f;
                            next=Point(spread+.39f*zig*free,1.19f*rise+.68f*bow+
                                (.62f*bolt+.25f*zig)*free,4.36f*t+.29f*bolt*free);
                            break;
                        default: // Starfall
                            next=Point(spread+.19f*wave*free,1.79f*bow*mid+.54f*rise+
                                .278f*wave*free-(.83f+.91f*u)*t*t*t*t,4.33f*t*(1.79f-.79f*t));
                            break;
                    }
                    return Vector3.Lerp(p,next,.19f+.81f*power);
                }
                float Width(float t)
                {
                    float bow=Clamp01(Sin(PI*t));
                    float profile=style.Family switch {
                        Aspect.Fire=>Pow(bow,.79f)*(1.14f+.29f*Sin(t*12+seed)-.34f*t),
                        Aspect.Frost=>Min(2.71f*t,1.69f*(1-t)),
                        Aspect.Storm=>bow*(1.19f-.74f*t),
                        Aspect.Moon=>Pow(bow,.63f),
                        _=>bow*(1.43f-.88f*t)
                    };
                    float shape=branch switch {
                        AspectBranch.Phoenix=>Pow(bow,.67f)*(1.16f-.34f*Abs(Sin(28*t+phase))),
                        AspectBranch.Caldera=>Pow(bow,.41f)*(1.21f+.27f*Abs(Sin(19*t+seed))),
                        AspectBranch.Snowfall=>Pow(bow,.72f)*1.33f,
                        AspectBranch.Tempest=>Pow(bow,.68f)*.96f,
                        AspectBranch.Lightning=>Pow(bow,.89f)*(.97f-.71f*t),
                        _=>bow*(1.21f-.98f*t)+.62f*Pow(Clamp01(1-Abs(t-.938f)*17),.65f)
                    };
                    return breadth*Lerp(profile,shape,power);
                }
                if(branch==AspectBranch.Caldera)
                {
                    facets=6;
                    rings=12;
                    flat=.69f;
                    spiral=0;
                    sway*=.225f;
                }
                else if(branch==AspectBranch.Lightning)rings=24;
                else if(branch==AspectBranch.Tempest)rings=60;

                Skin Follow(float t)=>new Skin(head,body,Ease(.012f,.48f,t));
                int first=mesh.Count;
                mesh.Tube(Spine,t=>new Vector2(1,flat)*Width(t),t=>Color.white,
                    Follow,Finish.Petal,rings,facets,across,spiral);
                DetailRange(first,Detail.ManeVeil,seed,sway);

                // Trace just one rim of the film, using its transported frame
                // through turns. Opposite sides pick up the light in sequence.
                Vector3 Ridge(float t)
                {
                    float n=rings*t;
                    int j=Min(rings-1,(int)n);
                    int index=first+j*facets+(i%2==0?0:facets/2);
                    return Vector3.Lerp(mesh.Position(index),mesh.Position(index+facets),n-j);
                }
                void Filament(Func<float,Vector3> path,float radius,float taper=1)
                {
                    int from=mesh.Count;
                    mesh.Tube(path,t=>Vector2.one*(radius*Pow(Clamp01(Sin(PI*t)),taper)),
                        t=>Color.white,Follow,Finish.Petal,rings,5,across);
                    DetailRange(from,Detail.ManeLight,seed,sway);
                }
                if(style.Stage>=4 && (i%3==0 || level>=3 && i%2==0))
                    Filament(Ridge,Min(.021f,.099f*breadth));
                if(style.Stage==5 && i%2==0)
                {
                    float sign=i%4==0?1:-1;
                    Vector3 Flyaway(float t)
                    {
                        float free=Ease(.23f,1,t);
                        float arc=Sin(PI*t);
                        float wave=Sin(12.7f*t+phase);
                        var loose=style.Family switch {
                            Aspect.Fire=>new Vector3(.21f*wave,.48f,.31f*wave),
                            Aspect.Frost=>outwards*.29f+Vector3.forward*.16f,
                            Aspect.Storm=>outwards*wave*.43f+Vector3.forward*.72f,
                            Aspect.Moon=>across*.31f+outwards*.42f*Sin(5*t+phase),
                            _=>outwards*.39f+across*.17f
                        };
                        return Spine(t)+size*(sign*across*.32f*arc+loose*free);
                    }
                    int strand=mesh.Count;
                    mesh.Tube(Flyaway,t=>new Vector2(1,.43f)*(breadth*.38f*Sin(PI*t)),
                        t=>Color.white,Follow,Finish.Petal,rings,6,outwards);
                    DetailRange(strand,Detail.ManeVeil,seed,sway);
                    if(i%4==0)Filament(Flyaway,.011f*size);
                }
                if(level<2 || i%3==1 || i>6)continue;
                // Fine secondary growth begins at a measured node on the
                // outer lock. A new rank opens another section of the edge.
                for(int j=0;j<level-1;j++)
                {
                    float a=.413f+.132f*j;
                    float sign=j%2==0?1:-1;
                    float extent=Min(.29f,1-a);
                    float width=breadth*(1-.073f*j);
                    Vector3 Origin(float t)=>Spine(a+extent*t);
                    Vector3 Slip(float t)
                    {
                        float bow=Sin(PI*t);
                        var axis=sign*across;
                        var p=Origin(t);
                        var d=branch switch {
                            AspectBranch.Phoenix=>axis*(.35f*bow+.38f*t)+Vector3.up*(.24f*t*t),
                            AspectBranch.Caldera=>axis*(.23f*Abs(Sin(6*t))+.14f*t)-outwards*.11f*t,
                            AspectBranch.Snowfall=>axis*.29f*bow+Vector3.down*(.81f*t*t),
                            AspectBranch.Tempest=>axis*(.34f*Sin(t*5))+outwards*(.38f*bow),
                            AspectBranch.Lightning=>axis*(.64f*t+.113f*Sin(t*16))+Vector3.forward*(.46f*t),
                            _=>Vector3.down*(1.094f*t*t)+axis*.25f*bow
                        };
                        return p+size*d;
                    }
                    bool line=branch is AspectBranch.Caldera or AspectBranch.Lightning;
                    float Profile(float t)
                    {
                        float bow=Clamp01(Sin(PI*t));
                        if(line)return .089f*bow;
                        return branch switch {
                            AspectBranch.Starfall=>.094f*bow+.374f*Pow(Clamp01(1-Abs(t-.864f)*8),.5f),
                            _=>.451f*bow
                        };
                    }
                    int node=mesh.Count;
                    mesh.Tube(Slip,t=>new Vector2(1,.58f)*(width*Profile(t)),t=>Color.white,
                        t=>Follow(a+extent*t),Finish.Membrane,15,6,across);
                    DetailRange(node,line?Detail.ManeLight:Detail.ManeVeil,seed,sway,a,a+extent);
                }
            }
        }
    }
}
