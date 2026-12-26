using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Project the spine in the sagittal plane, using the bend of the
        // venom-bearing wrist or the sweep of a whole row of rattles.
        // Coordinates below are aft and up, measured from the dock.
        Vector3 SentinelArc(TailArt art,Vector3 p,Vector3 seat,float length,float t)
        {
            bool sting=Has(Branch.Stinger);
            Vector2 Arc(float a,float b,float c,float d,float e,float f)
            {
                float s=1-t;
                return 3*s*s*t*new Vector2(a,b)+3*s*t*t*new Vector2(c,d)+t*t*t*new Vector2(e,f);
            }
            Vector2 target;
            float branch=art.At(t);
            float lift;
            if(sting)
            {
                // The first tangent always leaves the body aft, while
                // the last tangent presents the lancet at its attack angle.
                var parent=art.Family switch {
                    Aspect.Fire=>Arc(2.9f,-.1f,1.61f,1.42f,2.62f,2.83f),
                    Aspect.Frost=>Arc(1.39f,-.07f,3.31f,.28f,3.68f,1.57f),
                    Aspect.Bloom=>Arc(3.39f,-.48f,3.5f,2.62f,1.85f,2.23f),
                    Aspect.Storm=>Arc(2.5f,.65f,1.37f,1.52f,3.33f,1.71f),
                    Aspect.Moon=>Arc(3.6f,-.26f,3.21f,3.51f,1.46f,3.04f),
                    _=>Arc(1.62f,.07f,3.46f,1.56f,2.83f,2.66f)
                };
                var shape=art.Path switch {
                    AspectBranch.Phoenix=>Arc(2.67f,.46f,1.97f,1.57f,1.86f,3.27f),
                    AspectBranch.Caldera=>Arc(1.96f,-.29f,3.23f,.69f,2.39f,2.02f),
                    AspectBranch.Glacier=>Arc(2.84f,.03f,2.18f,1.8f,3.27f,2.45f),
                    AspectBranch.Snowfall=>Arc(2.32f,.39f,2.61f,.69f,3.98f,.84f),
                    AspectBranch.Orchard=>Arc(2.24f,-.36f,2.37f,1.88f,1.99f,3.17f),
                    AspectBranch.Briar=>Arc(3.93f,.08f,3.25f,3.31f,1.89f,2.31f),
                    AspectBranch.Tempest=>Arc(2.9f,.66f,1.61f,2.42f,3.11f,2.52f),
                    AspectBranch.Lightning=>Arc(2.23f,-.12f,2.79f,1.88f,3.88f,1.66f),
                    AspectBranch.Aurora=>Arc(2.56f,-.1f,3.79f,2.22f,2.19f,3.18f),
                    AspectBranch.Eclipse=>Arc(2.43f,.11f,2.89f,3.94f,1.11f,3.32f),
                    AspectBranch.Daybreak=>Arc(1.81f,-.24f,2.98f,.74f,2.73f,1.91f),
                    AspectBranch.Starfall=>Arc(2.69f,.4f,2.86f,2.03f,3.55f,2.92f),
                    _=>parent
                };
                target=Vector2.Lerp(parent,shape,branch);
                lift=.62f+.38f*L(Branch.Stinger);
            }
            else
            {
                // Bells need space in the last two fifths. A high warning
                // stack, a horizontal shaker and a pendulum carry the same
                // interlocking shells at very different angles.
                var parent=art.Family switch {
                    Aspect.Fire=>Arc(2.29f,0,2.31f,.94f,2.75f,3.26f),
                    Aspect.Frost=>Arc(1.14f,.09f,2.45f,.08f,4.54f,.44f),
                    Aspect.Bloom=>Arc(2.03f,-.32f,4.56f,.81f,2.93f,2.79f),
                    Aspect.Storm=>Arc(1.68f,1.52f,2.64f,-.84f,4.22f,1.79f),
                    Aspect.Moon=>Arc(1.77f,.64f,2.3f,3.56f,4.08f,1.1f),
                    _=>Arc(1.83f,-.11f,2.35f,1.39f,4.33f,2.31f)
                };
                var shape=art.Path switch {
                    AspectBranch.Phoenix=>Arc(2.14f,.61f,1.47f,1.37f,3.78f,3.04f),
                    AspectBranch.Caldera=>Arc(1.24f,-.21f,2.79f,.17f,3.4f,1.43f),
                    AspectBranch.Glacier=>Arc(2.23f,.26f,2.05f,1.4f,4.23f,1.2f),
                    AspectBranch.Snowfall=>Arc(1.23f,.84f,2.53f,.19f,4.31f,.52f),
                    AspectBranch.Orchard=>Arc(2.53f,-.18f,1.85f,1.74f,2.12f,3.62f),
                    AspectBranch.Briar=>Arc(2.9f,.21f,4.68f,1.56f,2.43f,2.5f),
                    AspectBranch.Tempest=>Arc(2.74f,.22f,1.53f,1.91f,4.25f,1.57f),
                    AspectBranch.Lightning=>Arc(1.51f,.02f,2.3f,1.4f,4.5f,.33f),
                    AspectBranch.Aurora=>Arc(2.29f,1.74f,2.42f,.1f,4.43f,.92f),
                    AspectBranch.Eclipse=>Arc(1.83f,.22f,2.29f,4.36f,4.25f,.87f),
                    AspectBranch.Daybreak=>Arc(2.51f,-.22f,2.97f,.17f,2.83f,2.82f),
                    AspectBranch.Starfall=>Arc(1.94f,.84f,2.1f,2.23f,4.63f,2.47f),
                    _=>parent
                };
                target=Vector2.Lerp(parent,shape,branch);
                target.x*=length/3.52f;
                lift=.61f+.39f*L(Branch.Rattle);
            }
            float rise=target.y*lift;
            // Preserve the parked roots and ground clearance of low bodies.
            rise=Max(rise,.17f*t-seat.y);
            float wag=(p.x-seat.x)*.49f+.103f*t*art.Wave(t);
            return Vector3.Lerp(p,seat+new Vector3(wag,rise,target.x),art.Strength*Ease(.04f,.35f,t));
        }

        Vector2 SentinelSize(TailArt art,Vector2 size,float t)
        {
            bool sting=Has(Branch.Stinger);
            float k=art.Strength*Ease(.09f,.52f,t);
            float bell=Ease(.69f,.9f,t);
            float waist=art.Family switch {
                Aspect.Fire=>.83f+.14f*Sin(17*t),
                Aspect.Frost=>1.17f-.22f*t,
                Aspect.Bloom=>.74f+.19f*Cos(9*t),
                Aspect.Storm=>.75f+.13f*Sin(19*t),
                Aspect.Moon=>.67f+.083f*Sin(7*t),
                _=>.94f+.14f*Sin(12*t)
            };
            float bulb=art.Family switch {
                Aspect.Fire=>.94f,Aspect.Frost=>1.23f,Aspect.Bloom=>1.36f,
                Aspect.Storm=>.91f,Aspect.Moon=>.78f,_=>1.42f
            };
            float accent=art.Path switch {
                AspectBranch.Caldera=>1.13f,
                AspectBranch.Snowfall=>.88f,
                AspectBranch.Orchard=>1.04f,
                AspectBranch.Tempest=>1.22f,
                AspectBranch.Eclipse or AspectBranch.Briar=>.93f,
                _=>.96f
            };
            float radius=Lerp(waist,sting?bulb:.69f,bell);
            radius*=Lerp(1,accent,art.At(t));
            return size*Lerp(1,radius,k);
        }

        // The edge, keel and the pair of recurved barbs are continuous
        // with the reservoir. Set their curvature independently: on the
        // longer harpoons, the backswept cuts actually face the prey.
        void SentinelBarb(TailArt art,Vector3 start,Vector3 axis,float length,Func<float,Vector3> natural)
        {
            float change=art.At(.95f);
            Vector3 bend=Vector3.Cross(axis,Vector3.right).normalized;
            // Arc length, total turn, blade depth, flare, split, return.
            // Positive turns take an upright lance over and down.
            var parent=art.Family switch {
                Aspect.Fire=>(2.34f,2.28f,.23f,.34f,.44f,1.38f),
                Aspect.Frost=>(2.04f,.7f,.25f,.48f,.36f,1.85f),
                Aspect.Bloom=>(1.61f,1.82f,.32f,.31f,.43f,-.73f),
                Aspect.Storm=>(2.53f,1.31f,.16f,.19f,.56f,-.34f),
                Aspect.Moon=>(2.06f,2.63f,.16f,.23f,.19f,-.73f),
                _=>(2.32f,1.84f,.29f,.49f,.32f,.92f)
            };
            var branch=art.Path switch {
                AspectBranch.Phoenix=>(2.31f,1.53f,.23f,.27f,.52f,-.96f),
                AspectBranch.Caldera=>(1.98f,1.55f,.38f,.44f,.45f,.68f),
                AspectBranch.Glacier=>(2.37f,.23f,.37f,.32f,.41f,1.63f),
                AspectBranch.Snowfall=>(1.96f,2.42f,.21f,.27f,.29f,.98f),
                AspectBranch.Orchard=>(1.82f,1.94f,.37f,.49f,.55f,-.77f),
                AspectBranch.Briar=>(1.46f,1.98f,.21f,.24f,.39f,1.73f),
                AspectBranch.Tempest=>(2.84f,2.83f,.24f,.35f,.63f,.87f),
                AspectBranch.Lightning=>(2.52f,.41f,.18f,.21f,.39f,2.07f),
                AspectBranch.Aurora=>(2.36f,1.9f,.15f,.36f,.44f,-.94f),
                AspectBranch.Eclipse=>(2.48f,3.46f,.21f,.37f,.23f,.92f),
                AspectBranch.Daybreak=>(2.17f,1.24f,.31f,.42f,.64f,-.97f),
                AspectBranch.Starfall=>(2.61f,.52f,.2f,.29f,.38f,1.01f),
                _=>parent
            };
            var (reach,turn,depth,flare,split,hook)=parent;
            reach=Lerp(reach,branch.Item1,change);
            turn=Lerp(turn,branch.Item2,change);
            depth=Lerp(depth,branch.Item3,change);
            flare=Lerp(flare,branch.Item4,change);
            split=Lerp(split,branch.Item5,change);
            hook=Lerp(hook,branch.Item6,change);
            float k=art.Strength;
            Vector3 Blade(float t)
            {
                float cut=art.Family switch {
                    Aspect.Fire=>.12f*Sin(8*t),Aspect.Storm=>.09f*Sin(7*t),
                    Aspect.Bloom=>-.1f*Sin(5*t),_=>0
                };
                cut=Lerp(cut,art.Path switch {
                    AspectBranch.Phoenix=>.115f*Sin(8*t)*Sin(t*PI),
                    AspectBranch.Aurora=>-.18f*Sin(7*t),
                    AspectBranch.Lightning=>.34f*(Ease(.13f,.39f,t)-Ease(.39f,.55f,t)),
                    AspectBranch.Briar=>.14f*Sin(6*t),_=>0
                },change);
                var offset=(axis*Sin(turn*t)+bend*(1-Cos(turn*t)))*(reach/turn);
                return Vector3.Lerp(natural(t),start+length*(offset+bend*cut),k);
            }
            float Edge(float t)
            {
                float bell=Max(0,1-Abs(t-flare)/flare);
                float ridge=art.Family switch {
                    Aspect.Fire=>.79f+.22f*Sin(13*t),
                    Aspect.Frost=>.64f+.66f*bell,
                    Aspect.Bloom=>.61f+.73f*Sin(t*PI),
                    Aspect.Storm=>.82f+.27f*Cos(t*PI*5),
                    Aspect.Moon=>.62f+.47f*Sin(5*t),
                    _=>.51f+.94f*Pow(bell,.63f)
                };
                float edge=art.Path switch {
                    AspectBranch.Caldera=>1.17f-.5f*Ease(.47f,.52f,t),
                    AspectBranch.Glacier=>.55f+.9f*bell,
                    AspectBranch.Briar or AspectBranch.Lightning=>.48f+.93f*Repeat(4*t,1),
                    AspectBranch.Eclipse=>.27f+1.19f*Pow(bell,.64f),
                    AspectBranch.Orchard or AspectBranch.Daybreak=>.42f+Sin(PI*t),
                    AspectBranch.Starfall=>.55f+.47f*SmoothStep(0,1,t),
                    _=>ridge
                };
                return Lerp(.177f*(1-t),depth*Pow(1-t,.76f)*Lerp(ridge,edge,change),k);
            }
            for(int hand=-1;hand<=1;hand++)
            {
                bool main=hand==0;
                int first=mesh.Count;
                // Some blades carry stiff shouldered spurs. Others split
                // into a long fork or tuck the guards along the inner edge.
                var stop=art.Path switch {
                    AspectBranch.Lightning=>.41f,
                    AspectBranch.Glacier=>.54f,
                    AspectBranch.Briar=>.58f,
                    AspectBranch.Snowfall=>.46f,
                    AspectBranch.Phoenix=>.69f,
                    AspectBranch.Aurora=>.97f,
                    AspectBranch.Eclipse=>.91f,
                    _=>.76f
                };
                stop=Lerp(.76f,stop,change);
                Vector3 Spine(float t)
                {
                    if(main)return Blade(t);
                    float u=Lerp(.045f,stop,t);
                    var v=Blade(u);
                    var tang=(Blade(u+.001f)-Blade(u-.001f)).normalized;
                    var wing=Vector3.Cross(tang,Vector3.right).normalized;
                    float lift=.79f*split*Sin(t*PI*.67f);
                    var drift=wing*(hook*t*t*.45f-lift)+Vector3.right*(hand*split*t);
                    if(art.Path==AspectBranch.Lightning)
                    {
                        // Clear the kink in a straight bolt. Carrying its
                        // changing normal through the fork would fold it over.
                        var fork=axis*reach*t*.32f+Vector3.right*(hand*split*t)
                            -bend*(.56f*t-.31f*Ease(.31f,.56f,t));
                        drift=Vector3.Lerp(drift,fork,change);
                    }
                    return v+length*drift*k;
                }
                Vector2 Size(float t)
                {
                    float r=main?Edge(t):depth*k*Pow(1-t,.86f)*(.39f+.21f*Sin(PI*t));
                    if(!main && art.Path==AspectBranch.Lightning)r*=Lerp(1,1.5f,change);
                    return new Vector2(main?.56f:.72f,1)*r;
                }
                Color Glaze(float t,float a)
                {
                    float edge=Pow(Abs(Sin(a)),6);
                    float rib=Pow(Abs(Cos(a)),15);
                    float channel=Pow(Abs(Sin(2*a)),5);
                    return art.Paint(.21f+.45f*t+.44f*edge+.27f*rib-.19f*channel);
                }
                mesh.Tube(Spine,Size,t=>art.Paint(t),_=>tail[^1],Finish.Enamel,36,12,Vector3.right,0,Glaze);
                DetailRange(first,Detail.TailBlade,.5f+hand*.3f,0,.87f,1);
                PolarLine(first+3,36,12,hand*2.25f,.071f);
            }
        }

        // Work on the bell itself. The throat and socket are fixed to
        // keep the joints interleaved, even when the rim flares out.
        void FluteRattle(TailArt art,Func<float,Vector3> center,int first,int index,
            float f,float energy,float width)
        {
            float alternate=(index&1)==0?1:-1;
            float change=art.At(.6f+.4f*f);
            for(int i=1;i<BellRows;i++)
            {
                float t=i/(float)BellRows;
                Vector3 p=center(t);
                Vector3 axis=(center(t+.003f)-center(t-.003f)).normalized;
                float lip=Sin(PI*t);
                float rim=Pow(lip,3);
                float bevel=Max(0,1-Abs(t-.64f)*2.76f);
                for(int j=0;j<BellSides;j++)
                {
                    int point=first+i*BellSides+j;
                    float a=2*PI*j/BellSides;
                    float x=Cos(a),y=Sin(a);
                    // Scale radii and pull the raised lip along the hinge.
                    // Cut the ice at planes and soften the edges of the pods.
                    float flame=Pow(.5f+.5f*Cos(4*a+2*t+3*f),2);
                    float facet=1/(Abs(x)+Abs(y));
                    float bud=.5f+.5f*Cos(5*a+4*f);
                    float corkscrew=.5f+.5f*Sin(3*a-11*f+2*t);
                    float edge=1-Abs(x);
                    float underside=Max(0,-y);
                    float taper=1-.46f*f;
                    var field=art.Family switch {
                        Aspect.Fire=>new Vector2((.31f+.93f*flame)*bevel,.84f*flame*rim),
                        Aspect.Frost=>new Vector2((1.9f*facet-.75f)*bevel,-.21f*bevel),
                        Aspect.Bloom=>new Vector2((.23f+.69f*bud)*lip,.46f*bud*rim),
                        Aspect.Storm=>new Vector2((.1f+1.04f*corkscrew)*rim,.48f*lip*(corkscrew-.46f)),
                        Aspect.Moon=>new Vector2((.11f+.43f*f+.19f*alternate)*lip,-.1f*lip*y),
                        _=>new Vector2((.26f+.74f*edge+.36f*f)*bevel,.33f*rim)
                    };
                    float saw=Max(0,y*alternate);
                    float petal=Pow(bud,.52f);
                    float fang=Pow(.5f+.5f*Cos(4*a+PI*index),6);
                    var specialized=art.Path switch {
                        AspectBranch.Phoenix=>new Vector2((.18f+1.36f*flame+.39f*y)*lip,1.11f*flame*rim),
                        AspectBranch.Caldera=>new Vector2((1.11f-.57f*f-.26f*Abs(Sin(3*a)))*Pow(lip,.61f),-.36f*rim),
                        AspectBranch.Glacier=>new Vector2((2.67f*facet-1.4f+.71f*y)*bevel,1.09f*bevel*edge),
                        AspectBranch.Snowfall=>new Vector2((.16f+.16f*alternate+.46f*underside)*lip,.21f*lip*y),
                        AspectBranch.Orchard=>new Vector2((.13f+1.13f*petal)*lip,1.15f*petal*rim),
                        AspectBranch.Briar=>new Vector2((.21f+1.92f*fang)*bevel,-.89f*fang*bevel),
                        AspectBranch.Tempest=>new Vector2((.12f+1.55f*corkscrew)*lip,.92f*rim*(corkscrew-.34f)),
                        AspectBranch.Lightning=>new Vector2((.26f+2.12f*saw*saw)*bevel,.79f*saw*bevel),
                        AspectBranch.Aurora=>new Vector2((.09f+1.18f*edge*(1+.75f*Sin(8*f)*y))*rim,.63f*lip*Sin(2*a+6*f)),
                        AspectBranch.Eclipse=>new Vector2((.15f+1.66f*edge*(1-.76f*underside))*bevel,-.95f*edge*bevel),
                        AspectBranch.Daybreak=>new Vector2((.17f+1.94f*Max(0,y)*taper)*lip,.78f*y*rim),
                        AspectBranch.Starfall=>new Vector2((.14f+1.77f*fang*(1-f*.83f))*lip,-1.47f*fang*rim),
                        _=>field
                    };
                    var shape=Vector2.Lerp(field,specialized,change)*energy;
                    // The first shell grows from the shaft. Its socket is
                    // shallower where it hugs the wider neck of the tail.
                    if(index==0)shape*=.46f+.54f*Ease(.05f,.84f,t);
                    var offset=mesh.Position(point)-p;
                    mesh.SetPosition(point,p+offset*(1+shape.x)+axis*(shape.y*width));
                }
            }
            if((index&1)==0)PolarLine(first+BellSides/4,BellRows,BellSides,f*11,.047f);
        }
        const int BellRows=18,BellSides=24;

        void PoseSentinel(float time,float travel,float u,float sweep,ref float pitch,ref float wag,ref float roll)
        {
            var art=tailArt;
            float k=art.Strength;
            float reach=(.24f+.76f*u)*(1+.21f*travel);
            float change=art.At(u);
            float s=time;
            float phase=3.18f*u;
            float S(float speed)=>Sin(speed*s-phase);
            float C(float speed)=>Cos(speed*s-phase);
            float Pulse(float speed,float power)=>Pow(.5f+.5f*S(speed),power);
            Vector3 move;
            if(Has(Branch.Stinger))
            {
                // The coiled wrist aims the fang separately from the arm.
                // Draw it back before a strike and then release in a snap.
                float snap=Pulse(3.33f,11);
                float charge=Pulse(2.49f,5);
                float mist=S(1.34f);
                float wrist=Ease(.52f,.97f,u);
                var parent=art.Family switch {
                    Aspect.Fire=>new Vector3(-5.4f*charge+1.65f*S(5),1.44f*S(3),C(4)),
                    Aspect.Frost=>new Vector3(.69f*S(1.3f),2.77f*C(.95f),.7f*mist),
                    Aspect.Bloom=>new Vector3(2.74f*mist,2.35f*C(1.34f),1.33f*S(2)),
                    Aspect.Storm=>new Vector3(3*S(4)-3.85f*snap,2.93f*C(4),2.43f*S(6)),
                    Aspect.Moon=>new Vector3(1.93f*S(.87f),3.21f*S(1.64f),2.13f*C(.9f)),
                    _=>new Vector3(-3.56f*Pulse(1.92f,2),1.59f*C(2.1f),1.66f*S(2.1f))
                };
                var specialized=art.Path switch {
                    AspectBranch.Phoenix=>new Vector3(4.24f*S(2.6f),1.16f*S(5),3.87f*C(2.6f)),
                    AspectBranch.Caldera=>new Vector3(-4.6f*Pulse(1.37f,8),C(.93f),charge*S(14)*3),
                    AspectBranch.Glacier=>new Vector3(-1.83f*Pulse(.81f,3),1.17f*S(.8f),.55f*S(2)),
                    AspectBranch.Snowfall=>new Vector3(-1.8f+2.2f*C(2),3.22f*S(1.1f),2.41f*C(2.2f)),
                    AspectBranch.Orchard=>new Vector3(3.66f*S(1.83f),1.74f*S(3.66f),-2.31f*C(1.83f)),
                    AspectBranch.Briar=>new Vector3((1.5f-6.6f*wrist)*charge,3.82f*mist,2.54f*charge),
                    AspectBranch.Tempest=>new Vector3(3.38f*C(3),3.77f*S(3),-3.8f*C(6)),
                    AspectBranch.Lightning=>new Vector3((1.9f-8.2f*snap)*wrist,4.2f*snap*S(19),1.24f*S(8)),
                    AspectBranch.Aurora=>new Vector3(2.91f*mist,3.22f*S(.78f),2.76f*S(1.9f)),
                    AspectBranch.Eclipse=>new Vector3(3.62f*Sin(s+phase),3.6f*S(.82f),3.6f*C(1.35f)),
                    AspectBranch.Daybreak=>new Vector3(-4.25f*Pulse(1.39f,2),1.86f*S(1.39f),2.78f*C(1.39f)),
                    AspectBranch.Starfall=>new Vector3(5.44f*Pulse(2.18f,8)-2.53f*mist,1.76f*S(3),-2.5f*S(1.2f)),
                    _=>parent
                };
                move=Vector3.Lerp(parent,specialized,change)*k*reach;
                move.x-=(1.83f*(1-k)*S(3.59f)+6.8f*Abs(sweep))*Ease(.32f,.64f,u);
            }
            else
            {
                // A broad wind-up launches a short burst at the last
                // joint. The third component controls the clatter envelope.
                var parent=art.Family switch {
                    Aspect.Fire=>new Vector3(-3.71f*Pulse(3,4),2.23f*S(3),Pulse(3,3)),
                    Aspect.Frost=>new Vector3(-1.34f*Pulse(2,3),2.55f*S(1.1f),.43f*Pulse(4,9)),
                    Aspect.Bloom=>new Vector3(2.34f*C(2.1f),2.73f*S(2.1f),.68f*Pulse(2.1f,3)),
                    Aspect.Storm=>new Vector3(2.31f*S(4),3.6f*S(2),.51f+.65f*Pulse(6,4)),
                    Aspect.Moon=>new Vector3(1.49f*C(1.4f),3.63f*S(.85f),.55f*Pulse(1.4f,2)),
                    _=>new Vector3(-2.43f*Pulse(2.5f,2),2.81f*C(2.5f),Pulse(5,3))
                };
                var specialized=art.Path switch {
                    AspectBranch.Phoenix=>new Vector3(-4.77f*Pulse(2.6f,2),1.73f*C(5),Pulse(5.2f,2)),
                    AspectBranch.Caldera=>new Vector3(2.21f*S(1.6f),.8f*S(3),Pulse(1.6f,7)),
                    AspectBranch.Glacier=>new Vector3(.62f*S(1),1.3f*C(.81f),.62f*Pulse(1.86f,16)),
                    AspectBranch.Snowfall=>new Vector3(-1.32f+1.3f*S(2),3.53f*C(1.2f),.46f*Pulse(3.6f,3)),
                    AspectBranch.Orchard=>new Vector3(2.91f*S(2),1.57f*C(4),.73f*Pulse(2,5)),
                    AspectBranch.Briar=>new Vector3(-2.47f*Pulse(2.7f,4),3.37f*C(1.35f),Pulse(2.7f,7)),
                    AspectBranch.Tempest=>new Vector3(3.6f*C(3.61f),3.6f*S(3.61f),.88f+.21f*S(6)),
                    AspectBranch.Lightning=>new Vector3(-4.73f*Pulse(4,10),2.5f*C(4),1.49f*Pulse(4,6)),
                    AspectBranch.Aurora=>new Vector3(1.96f*S(1.65f),4.31f*S(.89f),.23f+.11f*C(2.4f)),
                    AspectBranch.Eclipse=>new Vector3(2.5f*Sin(.91f*s+phase),2.34f*S(1.82f),.86f*Pulse(1.82f,6)),
                    AspectBranch.Daybreak=>new Vector3(-3.53f*Pulse(1.76f,3),2.53f*S(1.76f),Pulse(3.52f,2)),
                    AspectBranch.Starfall=>new Vector3(4.25f*Pulse(2.25f,6)-1,3.55f*C(2.25f),.81f*Pulse(2.25f,2)),
                    _=>parent
                };
                var wind=Vector3.Lerp(parent,specialized,change);
                move=new Vector3(wind.x,wind.y,.65f*(wind.x-wind.y))*k*reach;
                if(u>=.999f)
                {
                    float pulse=Lerp(Pulse(3.47f,3),wind.z,k);
                    float shake=(.52f+.48f*L(Branch.Rattle))*(.12f+.88f*pulse+travel*.42f+Abs(sweep));
                    move+=new Vector3(3.44f*Sin(51*time),6.31f*Sin(67*time),2*Sin(37*time))*shake;
                }
            }
            pitch=pitch*(1-.78f*k)+move.x;
            wag=wag*(1-.54f*k)+move.y;
            roll+=move.z;
        }
    }
}
