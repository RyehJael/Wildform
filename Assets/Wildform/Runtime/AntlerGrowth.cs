using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The palm and the round beams use different lofts, but a given
        // tine should grow in the same direction on either kind of rack.
        readonly struct AntlerGrowth
        {
            public readonly Aspect Element;
            public readonly AspectBranch Path;
            public readonly int Level;
            public readonly float Power, Strength;
            public readonly Vector3 Out;
            public AntlerGrowth(Genome g,int side)
            {
                Element=g.AspectOf(Trait.Antlers);
                Path=g.AspectBranchOf(Trait.Antlers);
                Level=g.AspectBranchRank(Trait.Antlers);
                Power=g.AspectRank(Trait.Antlers)/(float)Catalogue.MaxRank;
                Strength=Level/(float)AspectBranches.MaxRank;
                Out=Vector3.right*side;
            }

            // Change the section along the axis, leaving a small tenon at
            // the root. A spur can flatten to a blade or swell below a point.
            public Vector2 Section(float t)
            {
                float belly=Sin(PI*t);
                float shoulder=Ease(.12f,.71f,t);
                float land=shoulder*(1-Ease(.73f,.96f,t));
                var basic=Element switch {
                    Aspect.Frost=>new Vector2(.16f*belly,-.19f*shoulder),
                    Aspect.Fire=>new Vector2(.22f*belly,-.14f*belly),
                    Aspect.Bloom=>new Vector2(.31f*land,.06f*belly),
                    Aspect.Storm=>new Vector2(-.12f*shoulder,.17f*belly),
                    Aspect.Moon=>new Vector2(.11f*shoulder,-.17f*belly),
                    _=>new Vector2(.08f*belly,.05f*belly)
                };
                var cut=Path switch {
                    AspectBranch.Phoenix=>new Vector2(.53f*belly,-.42f*belly),
                    AspectBranch.Caldera=>new Vector2(.29f+.66f*land,.22f+.69f*land),
                    AspectBranch.Glacier=>new Vector2(.63f*shoulder,-.24f*land),
                    AspectBranch.Snowfall=>new Vector2(-.34f*shoulder,-.22f*shoulder),
                    AspectBranch.Orchard=>new Vector2(1.18f*land,-.59f*land),
                    AspectBranch.Briar=>new Vector2(-.27f*shoulder,.18f*belly),
                    AspectBranch.Tempest=>new Vector2(.48f*belly,-.46f*belly),
                    AspectBranch.Lightning=>new Vector2(-.27f*shoulder,-.29f*shoulder),
                    AspectBranch.Aurora=>new Vector2(.59f*land,-.41f*shoulder),
                    AspectBranch.Eclipse=>new Vector2(.44f*belly,-.43f*belly),
                    AspectBranch.Daybreak=>new Vector2(.39f*belly,-.31f*belly),
                    AspectBranch.Starfall=>new Vector2(.13f*belly,.22f*belly),
                    _=>Vector2.zero
                };
                return Vector2.one+Power*basic+Strength*cut;
            }

            // Scallop the common edge of the two faces. Exponents below
            // two widen the blade, higher ones draw out a needle from it.
            public float Scallop(float crest)
            {
                float cut=Path switch {
                    AspectBranch.Caldera=>.94f, AspectBranch.Glacier=>1.24f,
                    AspectBranch.Orchard=>1.39f, AspectBranch.Briar=>3.84f,
                    AspectBranch.Lightning=>3.55f, AspectBranch.Snowfall=>3.24f,
                    AspectBranch.Tempest=>1.87f, AspectBranch.Eclipse=>1.95f,
                    _=>2.542f
                };
                return Pow(crest,Lerp(2.542f,cut,Strength));
            }

            // Measured in tine lengths. All displacements vanish at the
            // crotch, including those of an already deformed parent tine.
            public Vector3 Bend(float t,int index)
            {
                if(Power==0)return Vector3.zero;
                float wave=Sin(PI*t);
                float end=t*t;
                float curl=end*t;
                float alternate=index%2==0?1:-1;
                float phase=index*2.39996f;
                float bias=Cos(phase);
                float mature=Ease(.36f,.94f,Power);
                var baseBend=Element switch {
                    Aspect.Fire=>new Vector3(.103f*t*Sin(6.71f*t+bias),(.09f+.23f*mature)*end,.12f*t*wave),
                    Aspect.Frost=>new Vector3(.11f*alternate*t,(.11f+.17f*mature)*t,.089f*bias*t),
                    Aspect.Bloom=>new Vector3(.114f*wave*bias,.119f*wave+.074f*end,.13f*end*bias),
                    Aspect.Storm=>new Vector3(.15f*wave,.15f*end,.14f*t+.34f*end*mature),
                    Aspect.Moon=>new Vector3(.17f*wave-.25f*curl,.118f*end+.084f*wave,-.11f*wave),
                    _=>new Vector3(.106f*wave,.19f*end+.11f*alternate*mature*t,.035f*bias*t)
                };
                float split=Ease(.31f,.86f,Strength);
                var pathBend=Path switch {
                    AspectBranch.Phoenix=>new Vector3(.214f*wave-.13f*curl,.37f*end,.25f*t+.071f*wave),
                    AspectBranch.Caldera=>new Vector3(.19f*t,-.47f*end+.09f*alternate*t,-.09f*wave),
                    AspectBranch.Glacier=>new Vector3(.21f*t*alternate,.27f*t*bias,.14f*alternate*t),
                    AspectBranch.Snowfall=>new Vector3(.31f*end,.12f*wave-.48f*curl,.13f*t*wave),
                    AspectBranch.Orchard=>new Vector3(.24f*end+.08f*wave,.04f*wave+.18f*alternate*t,.099f*wave*bias),
                    AspectBranch.Briar=>new Vector3(.15f*wave-.35f*curl*alternate,.19f*wave-.08f*curl,-.14f*end),
                    AspectBranch.Tempest=>new Vector3(.106f*wave-.42f*curl,.17f*wave-.14f*end,.48f*t-.28f*curl*split),
                    AspectBranch.Lightning=>new Vector3(alternate*Strike(t,split),.26f*t,-.17f*end),
                    AspectBranch.Aurora=>new Vector3(.17f*t*Sin(7.5f*t+phase),.14f*wave,.51f*end),
                    AspectBranch.Eclipse=>new Vector3(.104f*wave-.32f*end,.147f*wave-.34f*curl,.126f*alternate*t),
                    AspectBranch.Daybreak=>new Vector3(-.07f*wave,(.38f+.31f*alternate*split)*t,-.14f*end),
                    AspectBranch.Starfall=>new Vector3(.071f*wave,-.09f*curl,.079f*t*bias),
                    _=>Vector3.zero
                };
                var growth=Power*baseBend+Strength*pathBend;
                growth.x*=Out.x;
                return growth;
            }

            // A long secondary fork can aim straight at its twin. Lift
            // the last part of the curve into the gap above the skull.
            public Vector3 ForkTip(Vector3 joint,Vector3 point)
            {
                if(Power==0)return point;
                float room=Max(.001f,Out.x*joint.x);
                float reserve=Min(.45f*room,.42f);
                float excess=Max(0,reserve-Out.x*point.x);
                float turn=excess*excess/(.66f*reserve+excess);
                return point+(Out+.74f*Vector3.up)*turn;
            }

            static float Strike(float t,float split)
            {
                float kink=.18f*InverseLerp(0,.42f,t)-.32f*InverseLerp(.42f,.55f,t);
                return kink+.28f*InverseLerp(.55f,.83f,t)-.22f*split*InverseLerp(.83f,1,t);
            }
        }

        // Pick up the actual rib on the finished loft. Offshoots start
        // inside that rib, so changing branch count, spread or curl moves
        // their roots too. All of this stays in the original skull socket.
        void AntlerForks(AntlerGrowth art,Func<float,Vector3> rib,int index,float radius,bool palm=false)
        {
            if(art.Level<2 || art.Path==AspectBranch.Starfall)return;
            bool lead=index%2==0;
            if(!lead && (palm || art.Path!=AspectBranch.Briar))return;
            var axis=(rib(.92f)-rib(.24f)).normalized;
            var outwards=art.Out;
            var back=Vector3.forward;
            var up=Vector3.up;
            var forward=Vector3.Slerp(axis,up,.32f);
            var across=Vector3.ProjectOnPlane(outwards,axis).normalized;
            if(across.sqrMagnitude<.1f)across=outwards;
            float length=Vector3.Distance(rib(1),rib(0));
            float size=length*(.51f+.53f*art.Strength)*(.93f+.16f*Sin(2.4f*index));
            // Palmate branches share one rim and have narrower windows.
            if(palm)size*=art.Path==AspectBranch.Aurora?.85f:.67f;
            float width=Min(size*.113f,radius);
            int stage=art.Level;
            // Each control vector is relative to its own junction. The
            // shoulders of the wider blades swell and flatten before taper.
            void Fork(float at,Vector3 a,Vector3 b,Vector3 end,float w,float depth,float flare=0)
            {
                int start=mesh.Count;
                var seat=rib(at+.048f*Sin(5.17f*index));
                Vector3 Line(float t)
                {
                    var branch=Curve(Vector3.zero,a,b,end,t);
                    return art.ForkTip(seat,seat+size*(branch+.062f*Sin(PI*t)*axis));
                }
                Vector2 Cut(float t)
                {
                    float taper=Pow(1-t,.64f)*(.27f+.73f*Ease(0,.19f,t));
                    return new Vector2(w*(1+flare*Sin(PI*t)),depth)*width*taper;
                }
                mesh.Tube(Line,Cut,t=>Mix(AntlerAmber,AntlerIvory,t),_=>head,Finish.Enamel,
                    art.Path==AspectBranch.Aurora?28:15,10,outwards);
                DetailRange(start,Detail.Antler,4);
            }
            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                    // Feather the trailing edge with long swept barbs.
                    if(stage<3)break;
                    for(int i=0;i<(stage>=4?2:1);i++)
                    {
                        var fan=across*(.33f-.11f*i)+back*.23f;
                        Fork(.32f+.26f*i,fan*.53f,fan+up*.34f,fan*.57f+up*(.68f-.24f*i),.62f,.36f,.85f);
                    }
                    break;
                case AspectBranch.Caldera:
                    if(stage<4)break;
                    Fork(.36f,across*.12f,across*.24f,across*.29f+forward*.26f,1.04f,.93f,.42f);
                    break;
                case AspectBranch.Glacier:
                    if(stage<4)break;
                    var shard=(axis+.43f*across-.32f*back)*.51f;
                    Fork(.33f,.32f*shard,.81f*shard,shard,.83f,.42f,.32f);
                    break;
                case AspectBranch.Snowfall:
                    if(stage<3)break;
                    // A frost comb develops along the underside of the tine.
                    for(int i=0;i<(stage>=4?4:2);i++)
                    {
                        float scale=.96f-.156f*i;
                        var rake=(across*.265f-back*.18f)*scale;
                        Fork(.26f+.155f*i,.53f*rake,rake,rake-.23f*up*scale,.37f,.38f);
                        if(stage==5 && i%2==0)
                            Fork(.28f+.155f*i,.41f*rake,.65f*rake,.91f*rake+.12f*axis,.24f,.24f);
                    }
                    break;
                case AspectBranch.Orchard:
                    Fork(.27f,.19f*across,.47f*across+.14f*up,.33f*across+.41f*up,.74f,.37f,1.43f);
                    if(stage>=4)
                        Fork(.44f,-.11f*back,.38f*axis-.36f*back,.47f*axis-.24f*back,.67f,.29f,1.35f);
                    break;
                case AspectBranch.Briar:
                    if(stage<3)break;
                    var hook=across*(lead?1:-1);
                    Fork(.38f,.19f*hook,.34f*hook+.12f*axis,.37f*hook-.19f*axis,.85f,.71f);
                    if(stage>=4)
                        Fork(.63f,-.13f*hook,-.29f*hook,-.31f*hook+.23f*axis,.66f,.55f);
                    break;
                case AspectBranch.Tempest:
                    if(stage<3)break;
                    var wind=back*.38f+outwards*.27f;
                    Fork(.23f,.62f*wind,wind+up*.47f,up*.55f+back*.22f,.84f,.44f,.6f);
                    if(stage>=4)
                        Fork(.39f,.54f*wind,wind+up*.34f,wind*.68f+up*.64f,.48f,.31f);
                    break;
                case AspectBranch.Lightning:
                    if(stage<4)break;
                    var spear=forward*.41f+across*.28f;
                    Fork(.44f,across*.18f,spear*.61f,spear,.57f,.47f);
                    break;
                case AspectBranch.Aurora:
                    // Let a narrow extension of the nacre curl back along
                    // the rack. Stagger the trailing edges between ribs.
                    if(stage<3)break;
                    for(int i=0;i<(stage>=4?2:1);i++)
                    {
                        var flow=back*(.89f-.21f*i)+across*(.25f+.14f*i);
                        Fork(.46f+.21f*i,flow*.41f+up*.38f,flow*.71f-up*.54f,
                            flow+up*(.09f+.24f*Sin(index)),.45f+.29f*i,.21f,1.86f);
                    }
                    break;
                case AspectBranch.Eclipse:
                    if(stage<4)break;
                    // Leave a slip of open sky between the opposing hooks.
                    Fork(.27f,-.39f*across,-.45f*across+.47f*up,-.08f*across+.53f*up,.83f,.42f);
                    break;
                case AspectBranch.Daybreak:
                    if(stage<4)break;
                    var ray=up*.69f+across*.29f;
                    Fork(.24f,across*.14f,ray*.58f,ray,.62f,.32f);
                    break;
            }
        }

        void AmberGlow(Vector3 at,Vector3 radii,float phase,float fall=0)
        {
            int start=mesh.Count;
            mesh.Oval(at,radii,Hex(0xffaa55),head,Finish.Petal,default,15,10);
            DetailRange(start,Detail.Glint,phase,fall);
        }

        // Resin gathers where the beam cups upwards. Sample the same
        // curve and section used by the loft, even on a short pedicle.
        void Starfall(AntlerGrowth art,Func<float,Vector3> line,Func<float,float> girth,float size)
        {
            int cascade=art.Level;
            int drops=1+2*Min(3,cascade-1);
            int side=(int)art.Out.x;
            for(int i=0;i<drops;i++)
            {
                float u=i*2.399963f+side*.38f;
                float t=(i+.5f)/drops+.041f*Sin(u);
                float start=girth(t);
                var p=line(t)+new Vector3(0,-.48f*start,-.61f*start);
                float radius=Min(.041f,.29f*start)*(.88f+.26f*Sin(2*u));
                float fall=(.235f+.532f*Pow(.5f+.5f*Sin(3.61f*u),1.68f))*Sqrt(size)*(.63f+.37f*art.Strength);
                AmberGlow(p+Vector3.back*.025f,new Vector3(4,5,4)*radius,u);
                int mark=mesh.Count;
                mesh.Tube(s=>p+new Vector3(.029f*s*Cos(u)+.006f*Sin(PI*s*2),-s*fall,.12f*start*s-.024f*Sin(s*PI)),
                    s=>Vector2.one*(radius*(.178f+1.24f*Pow(1-s,6)+.314f*Ease(.83f,1,s)+.081f*Sin(s*14+u))),
                    _=>Hex(0xffbb5d),_=>head,Finish.Petal,16,7,Vector3.right);
                DetailRange(mark,Detail.Dew,u);
                var tip=p+new Vector3(.029f*Cos(u),-fall,.12f*start);
                if(cascade<3)continue;
                for(int j=0;j<(cascade==3?1:cascade==4?2:3);j++)
                {
                    int bead=mesh.Count;
                    float r=j==0?radius*.71f:j==1?radius*.38f:radius*.56f;
                    float travel=j==0?0:(.23f+.54f*art.Strength)*Min(1,size);
                    mesh.Oval(tip,new Vector3(1,1.57f,1)*r,Hex(0xffc07e),head,Finish.Petal,default,9,6);
                    DetailRange(bead,Detail.Dew,u+.461f*j,travel);
                    AmberGlow(tip,Vector3.one*(4.7f*r),u+.461f*j,travel);
                }
            }
        }
    }
}
