using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Work in lock space. On a collar the transverse axis follows the
        // cheek and the lift follows its radius. On a cascade they follow
        // the shoulder and the vertical. Both keep the same planted root.
        readonly struct ManeStyle
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly int Stage,Step;
            public readonly float Power,Branch;

            public ManeStyle(Genome g,Trait part)
            {
                Family=g.AspectOf(part);
                Path=g.AspectBranchOf(part);
                Stage=g.AspectRank(part);
                Step=g.AspectBranchRank(part);
                Power=Stage/(float)Catalogue.MaxRank;
                Branch=Step/(float)AspectBranches.MaxRank;
            }

            // Sculpt the whole ruff as well as each curl. The same lobes
            // line up through the undercoat and the longer guard hairs.
            // Measure around the cheeks so the chin can still clear the feet.
            public float RuffLine(float angle)
            {
                float a=Abs(angle), top=Max(0,Cos(angle)), side=Sin(a);
                float point=Pow(.5f+.5f*Cos(12*a),3);
                float wave=Cos(6*a);
                float parent=Family switch {
                    Aspect.Fire=>.21f*top+.15f*point-.075f*side,
                    Aspect.Frost=>.11f*wave-.09f*top+.12f*side,
                    Aspect.Bloom=>.13f*side+.093f*Cos(4*a),
                    Aspect.Storm=>.18f*top-.17f*side+.08f*Sin(7*angle),
                    Aspect.Moon=>.21f*side-.18f*top+.11f*Cos(3*a),
                    _=>.19f*point+.14f*top-.04f*side
                };
                float next=Path switch {
                    AspectBranch.Phoenix=>.29f*top+.19f*Cos(5*a),
                    AspectBranch.Caldera=>-.21f*top+.16f*side-.15f*point,
                    AspectBranch.Glacier=>.21f*wave+.19f*top,
                    AspectBranch.Snowfall=>.24f*side-.16f*top+.09f*Cos(2*a),
                    AspectBranch.Orchard=>.23f*Cos(5*a)+.14f*side,
                    AspectBranch.Briar=>.32f*point-.18f+.04f*wave,
                    AspectBranch.Tempest=>.23f*Sin(4*angle)+.17f*side-.16f*top,
                    AspectBranch.Lightning=>.39f*point-.22f*side,
                    AspectBranch.Aurora=>.24f*top+.17f*Cos(4*a)-.13f*side,
                    AspectBranch.Eclipse=>.14f*side-.27f*top,
                    AspectBranch.Daybreak=>.29f*top+.13f*Cos(9*a),
                    AspectBranch.Starfall=>.08f*point-.14f*side-.18f*top,
                    _=>0
                };
                float radius=1+Power*Power*Lerp(parent,next,Branch)*(1-Ease(1.66f,2.89f,a));
                if(Path==AspectBranch.Eclipse)radius*=1-.42f*Branch*(1-.46f*side);
                return radius;
            }

            // The long parting has a lifted upper row and two curtains.
            // Shape the entire hem from poll to shoulder, keeping the
            // strand's own oscillation much finer than the silhouette.
            public Vector3 Cascade(float u,bool crest,float t)
            {
                float crestLift=crest?1:.36f;
                float fan=Sin(PI*u);
                float lobes=Cos(11*u);
                float drop=crest?.22f:1;
                float lift=Sin(PI*t);
                var main=Family switch {
                    Aspect.Fire=>new Vector3(.084f*lobes,crestLift*(.31f+.19f*lobes),-.19f*fan),
                    Aspect.Frost=>new Vector3(.16f*fan,-drop*(.24f+.12f*lobes),-.14f*u),
                    Aspect.Bloom=>new Vector3(.21f*fan,.18f*lobes-.1f*drop,.19f*fan),
                    Aspect.Storm=>new Vector3(-.12f*fan,.23f*lift,.32f+.21f*lobes),
                    Aspect.Moon=>new Vector3(.19f*lift,.28f*Sin(7*u+3*t),.18f*fan),
                    _=>new Vector3(.13f*fan,.26f*crestLift,.26f*(1-u))
                };
                var next=Path switch {
                    AspectBranch.Phoenix=>new Vector3(.18f*lift,.43f*crestLift+.19f*lobes,.41f*fan),
                    AspectBranch.Caldera=>new Vector3(.22f*fan,-.2f*drop,-.35f*fan),
                    AspectBranch.Glacier=>new Vector3(.1f*u,.31f*(1-u)-.23f*drop,.28f*u),
                    AspectBranch.Snowfall=>new Vector3(.22f*lift,.27f*lift-.35f*drop,.28f*fan),
                    AspectBranch.Orchard=>new Vector3(.24f*fan,.23f*lobes+.31f*lift,-.26f*fan),
                    AspectBranch.Briar=>new Vector3(.16f*lobes,.25f*Sin(17*u+4*t),.29f*lobes),
                    AspectBranch.Tempest=>new Vector3(.19f*Cos(6*t),.34f*Sin(7*t-5*u),.32f*fan),
                    AspectBranch.Lightning=>new Vector3(-.1f*fan,.27f*lobes,.41f+.29f*lobes),
                    AspectBranch.Aurora=>new Vector3(.22f*Sin(9*u+3*t)*lift,.31f*Cos(8*u+4*t)+.17f*lift,.42f*fan),
                    AspectBranch.Eclipse=>new Vector3(.13f*lift,-.23f*drop,-.28f*fan),
                    AspectBranch.Daybreak=>new Vector3(.16f*fan,.37f*crestLift+.17f*lobes,.31f*(1-u)),
                    AspectBranch.Starfall=>new Vector3(.14f*lift,.21f*lift-.33f*drop,.49f*fan),
                    _=>Vector3.zero
                };
                return Vector3.Lerp(main,next,Branch)*Power*Power*Ease(.03f,1,t);
            }

            public Vector3 Bend(float t,float phase)
            {
                if(Stage==0)return Vector3.zero;
                float bow=Sin(PI*t);
                float wave=Sin(phase+8*t);
                float ripple=Cos(phase*.7f+13*t);
                float tip=t*t*(.79f+.21f*Sin(phase));
                var bend=Family switch {
                    Aspect.Fire=>new Vector3(.13f*ripple,.53f*tip+.17f*wave,-.14f*tip),
                    Aspect.Frost=>new Vector3(.057f*wave,-.18f*tip,.27f*tip),
                    Aspect.Bloom=>new Vector3(.27f*wave,.276f*Cos(phase+8*t)-.162f*tip,.17f*bow),
                    Aspect.Storm=>new Vector3(.164f*wave,.24f*Sin(10*t+phase*.24f)+.285f*tip,.71f*tip),
                    Aspect.Moon=>new Vector3(.154f*wave,.29f*Sin(5.7f*t+phase*.17f)+.46f*tip,.37f*tip),
                    _=>new Vector3(.118f*Sin(phase),.31f*tip+.21f*bow,.16f*tip)
                };
                if(Step>0)
                {
                    float twist=phase+16*t;
                    var next=Path switch {
                        AspectBranch.Phoenix=>new Vector3(.24f*bow,.53f*bow+.72f*tip+.133f*wave,.89f*tip),
                        AspectBranch.Caldera=>new Vector3(.12f*ripple,.14f*bow-.16f*tip,-.179f*tip),
                        AspectBranch.Glacier=>new Vector3(.18f*Sin(phase),.27f*Sin(2*phase)*t-.14f*tip,.63f*tip),
                        AspectBranch.Snowfall=>new Vector3(.22f*wave,.25f*bow+.123f*ripple-.29f*tip,.11f*tip),
                        AspectBranch.Orchard=>new Vector3(.26f*wave+.13f*bow,.28f*Cos(phase+9*t)+.17f*bow,-.08f*tip),
                        AspectBranch.Briar=>new Vector3(.25f*Sin(twist)+.084f*Abs(ripple),.21f*Cos(twist)-.18f*tip,.31f*tip),
                        AspectBranch.Tempest=>new Vector3(.24f*wave,.51f*Sin(9*t+phase*.17f)+.68f*tip,1.03f*tip),
                        AspectBranch.Lightning=>new Vector3(.17f*ripple,.34f*Abs(wave)+.28f*tip,.97f*tip),
                        AspectBranch.Aurora=>new Vector3(.165f*wave,.27f*wave+.35f*tip,.537f*tip),
                        AspectBranch.Eclipse=>new Vector3(.21f*Cos(phase+7*t),.18f*wave-.69f*tip,-.16f*tip),
                        AspectBranch.Daybreak=>new Vector3(.19f*Sin(phase+5*t),.58f*tip+.38f*bow+.16f*wave,.61f*tip),
                        _=>new Vector3(.165f*wave,.42f*bow-.32f*tip,.78f*tip)
                    };
                    bend=Vector3.Lerp(bend,next,Branch);
                }
                return bend*(Power*Ease(.015f,.67f,t)*(.64f+.36f*Power));
            }

            // Distribute volume differently along each strand. The last
            // joint still tapers even on broad petals and bevelled plates.
            public Vector2 Section(float t,float phase)
            {
                if(Stage==0)return Vector2.one;
                float bow=Sin(PI*t);
                float tooth=Abs(Sin(t*19+phase));
                float ridge=Ease(.11f,.64f,t)-Ease(.69f,.97f,t);
                var shape=Family switch {
                    Aspect.Fire=>new Vector2(.94f+.27f*Sin(phase+12*t),.82f),
                    Aspect.Frost=>new Vector2(.88f+.44f*ridge,.69f),
                    Aspect.Bloom=>new Vector2(.82f+.23f*bow,1.13f),
                    Aspect.Storm=>new Vector2(1-.36f*t,.77f),
                    Aspect.Moon=>new Vector2(1+.28f*bow,.58f),
                    _=>new Vector2(1+.14f*ridge,.87f)
                };
                var next=Path switch {
                    AspectBranch.Phoenix=>new Vector2(.71f+ridge*(1-.33f*tooth),.49f),
                    AspectBranch.Caldera=>new Vector2(1.29f-.23f*tooth,1.16f),
                    AspectBranch.Glacier=>new Vector2(.81f+.81f*ridge,.88f),
                    AspectBranch.Snowfall=>new Vector2(1.18f+.39f*t,1.04f),
                    AspectBranch.Orchard=>new Vector2(.73f+ridge*.44f,1.01f),
                    AspectBranch.Briar=>new Vector2(.76f,1.09f+.28f*tooth),
                    AspectBranch.Tempest=>new Vector2(.86f+.21f*bow,.54f),
                    AspectBranch.Lightning=>new Vector2(.63f+.34f*tooth,.7f),
                    AspectBranch.Aurora=>new Vector2(1+.24f*bow,.84f),
                    AspectBranch.Eclipse=>new Vector2(.84f-.25f*t,1.09f),
                    AspectBranch.Daybreak=>new Vector2(.93f-.25f*t,.77f),
                    AspectBranch.Starfall=>new Vector2(.96f-.41f*ridge+.91f*Ease(.79f,.96f,t),.78f),
                    _=>shape
                };
                return Vector2.Lerp(Vector2.one,Vector2.Lerp(shape,next,Branch),Power);
            }
        }

        // A fine second layer follows a ridge of the actual skinned lock.
        // Sample the rings after shaping so even extreme curl, coverage and
        // volume settings can't leave the strand floating off its parent.
        void Comb(ManeStyle style,int first,int rings,int facets,int edge,int index,
            Vector3 outward,float size,float phase,float sway)
        {
            if(style.Stage==0)return;
            DetailRange(first,Detail.Mane,phase,sway);
            if(style.Family==Aspect.Bloom)
            {
                VineGrowth(style,first,rings,facets,edge,index,outward,size,phase,sway);
                return;
            }
            if(style.Path==AspectBranch.Eclipse)return;
            if(style.Stage<2 || (index*3)%7>=style.Stage-1)return;
            float depth=style.Power;
            int facet=(edge+facets)%facets;
            float start=.79f-.124f*style.Stage+.044f*Sin(phase);
            int Ring(int i)=>first+i*facets+facet;
            float Station(float t)=>rings*Lerp(start,1,t);
            Vector3 SurfaceLine(float t)
            {
                float u=Station(t);
                int i=Min(rings-1,(int)u);
                return Vector3.Lerp(mesh.Position(Ring(i)),mesh.Position(Ring(i+1)),u-i);
            }
            Skin Follow(float t)
            {
                var w=mesh.WeightAt(Ring(RoundToInt(Station(t))));
                return new Skin(w.boneIndex0,w.boneIndex1,w.weight1);
            }
            if(style.Family==Aspect.Frost && style.Path==AspectBranch.None)
            {
                float at=.54f+.31f*Cos(phase*3.74f);
                FrostFall(style,SurfaceLine(at),Follow(at),outward,phase,Clamp(size/.244f,.37f,1.28f));
                return;
            }
            var tip=SurfaceLine(1);
            var tangent=(tip-SurfaceLine(.82f)).normalized;
            var across=Vector3.Cross(tangent,outward).normalized;
            float branch=style.Branch;
            float scale=size*depth*(.81f+.19f*Sin(phase));
            if(style.Path==AspectBranch.Daybreak)
            {
                // Split warm threads away from the high points of each
                // individual curl. Spread along its tangent and taper out.
                int count=1+style.Step/2;
                for(int i=0;i<count;i++)
                {
                    float drift=Sin(phase+2.4f*i);
                    float width=scale*(i==0?.083f:.048f);
                    Vector3 Silk(float t)
                    {
                        float free=Ease(.46f,1,t);
                        float lift=branch*free*(1.15f+.56f*Cos(3*phase));
                        return SurfaceLine(t)+scale*(outward*(.17f*Sin(t*PI)+lift)+
                            across*(.24f*Sin(phase+8*t+i)*t)+Vector3.up*lift+
                            tangent*(free*(.91f+branch*(1.23f+.85f*drift))));
                    }
                    int begin=mesh.Count;
                    mesh.Tube(Silk,t=>Vector2.one*(width*Sin(PI*t)),t=>Color.white,Follow,Finish.Petal,19,5,across);
                    DetailRange(begin,i==0?Detail.ManeLight:Detail.ManeVeil,phase,sway,start);
                }
                return;
            }
            var peak=style.Family switch {
                Aspect.Fire=>Vector3.up*.91f+tangent*.42f,
                Aspect.Frost=>tangent*1.06f,
                Aspect.Storm=>Vector3.forward*1.32f+outward*.42f,
                Aspect.Moon=>Vector3.up*.42f+tangent*.66f,
                _=>outward*.61f+tangent*.81f
            };
            Vector3 ThreadLine(float t)
            {
                float free=Ease(.51f,1,t);
                float toss=Sin(phase+7*t);
                Vector3 crest=peak;
                if(style.Family==Aspect.Moon)
                    crest+=across*(.69f*toss);
                if(style.Path==AspectBranch.Starfall)crest+=Vector3.down*(branch*1.47f*free);
                if(style.Path==AspectBranch.Lightning)crest+=across*(branch*(Abs(toss)-.5f));
                return SurfaceLine(t)+scale*(outward*(.096f*Sin(PI*t))+crest*(.83f*free*depth));
            }
            float weight=style.Path switch {
                AspectBranch.Snowfall=>.41f,AspectBranch.Caldera=>.16f,_=>.26f
            };
            if(style.Stage>=3)
            {
                int begin=mesh.Count;
                mesh.Tube(ThreadLine,t=>new Vector2(1,.47f)*(scale*weight*Pow(Clamp01(Sin(PI*t)),.78f)),
                    t=>Color.white,Follow,Finish.Petal,16,6,across);
                DetailRange(begin,Detail.ManeVeil,phase,sway,start);
            }
            if(style.Stage==2 || style.Stage>=4)
            {
                int begin=mesh.Count;
                mesh.Tube(ThreadLine,t=>Vector2.one*(scale*.055f*Sin(PI*t)),
                    t=>Color.white,Follow,Finish.Petal,16,4,across);
                DetailRange(begin,Detail.ManeLight,phase,sway,start);
            }
        }
    }
}
