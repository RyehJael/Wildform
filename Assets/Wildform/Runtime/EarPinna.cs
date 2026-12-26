using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // In an upright ear, the two margins face the crown and the
        // cheek. On a browsing animal they frame the top and bottom of
        // a lateral scoop. Cut both into the same continuous cartilage.
        readonly struct EarCut
        {
            public readonly float lean,span,lower,upper,turn;
            public EarCut(float lean,float span,float lower,float upper,float turn)
            {
                this.lean=lean; this.span=span; this.lower=lower; this.upper=upper; this.turn=turn;
            }
            public EarCut(EarCut a,EarCut b,float k):this(Lerp(a.lean,b.lean,k),Lerp(a.span,b.span,k),
                Lerp(a.lower,b.lower,k),Lerp(a.upper,b.upper,k),Lerp(a.turn,b.turn,k)){}
        }

        readonly struct EarStation
        {
            readonly float t,sine,swell,spike,scallop,saw,arc;
            public EarStation(float t)
            {
                this.t=t;
                sine=Sin(t*PI);
                swell=Sin(Tau*t);
                arc=Sin(PI*1.5f*t);
                saw=1-Abs(Repeat(9*t,2)-1);
                spike=Pow(saw,3);
                scallop=Pow(.5f+.5f*Cos(7*PI*t),.54f);
            }
            float Peak(float center,float radius)=>Max(0,1-Abs(center-t)/radius);
            float Petal(float center,float radius)=>Sqrt(1-Pow(1-Peak(center,radius),2));
            public EarCut Point(SurfaceArt art)
            {
                // The helix can flare without pulling the inner rim
                // into the eyes. The spine is never a stack of cones.
                float tip=Ease(.66f,1,t);
                var baseShape=art.Family switch {
                    Aspect.Fire=>new EarCut(.34f*t+.124f*swell,1.31f,.76f+.28f*sine,.68f+.81f*Peak(.56f,.22f),-.15f*swell),
                    Aspect.Frost=>new EarCut(.16f*t,1.16f,.79f+.31f*Peak(.42f,.33f),.54f+.86f*Peak(.41f,.22f)+.81f*Peak(.72f,.15f),.14f*tip),
                    Aspect.Bloom=>new EarCut(.57f*t-.08f*sine,.98f,.89f+.32f*scallop,.83f+.75f*scallop,.22f*arc),
                    Aspect.Storm=>new EarCut(.62f*t-.18f*swell,1.04f,.73f+.29f*sine,.94f+.46f*Petal(.57f,.29f),.22f*swell),
                    Aspect.Moon=>new EarCut(.24f*t+.42f*sine,1.38f,.52f+.21f*sine,.47f+.39f*sine,-.18f*sine),
                    _=>new EarCut(.32f*t,.93f,.93f+.28f*sine,1.17f+.47f*sine,.12f*sine)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>new EarCut(.73f*t-.17f*sine,1.53f,.63f+.36f*sine,.64f+1.23f*saw,.34f*t*t),
                    AspectBranch.Caldera=>new EarCut(.39f*t,.91f,1.19f-.28f*saw,.78f+.48f*Ease(.25f,.53f,t)+.32f*saw,.16f*arc),
                    AspectBranch.Glacier=>new EarCut(.42f*t+.29f*tip,1.42f,.55f+.61f*Peak(.4f,.48f),.41f+.75f*Peak(.23f,.21f)+1.61f*Peak(.69f,.27f),.25f*tip),
                    AspectBranch.Snowfall=>new EarCut(.51f*t+.18f*sine,1,.55f+.32f*scallop,.67f+.84f*Petal(.73f,.24f),.37f*tip),
                    AspectBranch.Orchard=>new EarCut(.32f*t-.08f*swell,1.09f,.61f+.64f*Petal(.65f,.36f),.48f+1.19f*Petal(.59f,.27f),-.21f*tip),
                    AspectBranch.Briar=>new EarCut(.81f*t-.094f*swell,1.01f,.54f+.28f*spike,.53f+1.63f*spike,.14f*sine),
                    AspectBranch.Tempest=>new EarCut(.46f*t+.27f*arc,1.26f,.68f+.18f*scallop,1.18f+.6f*scallop,.19f*swell),
                    AspectBranch.Lightning=>new EarCut(.74f*t+.23f*Peak(.39f,.25f)-.21f*Peak(.6f,.19f),1.23f,.45f+.5f*Peak(.55f,.13f),.41f+1.12f*Peak(.43f,.13f),.11f*tip),
                    AspectBranch.Aurora=>new EarCut(.53f*t+.21f*Sin(t*PI*2.54f),1.66f,.59f+.28f*scallop,.76f+.27f*swell,.38f*arc),
                    AspectBranch.Eclipse=>new EarCut(.93f*t-.42f*tip+.11f*sine,1.16f,.56f+.31f*arc,.48f+.55f*sine,-.18f*swell),
                    AspectBranch.Daybreak=>new EarCut(.19f*t-.06f*swell,1.39f,.72f+.51f*spike,.56f+1.43f*spike,.19f*sine),
                    AspectBranch.Starfall=>new EarCut(.98f*t+.04f*swell,1.46f,1.06f-.64f*t,.44f+.97f*Peak(.4f,.27f),.33f*t*t),
                    _=>baseShape
                };
                return new EarCut(baseShape,path,art.At(t));
            }

            public EarCut Scoop(SurfaceArt art)
            {
                // The broad lower lip carries the weight. Let that lip
                // hang, while the listening edge can reach past the brow.
                var baseShape=art.Family switch {
                    Aspect.Fire=>new EarCut(.47f*t-.12f*swell,1.23f,.92f+.26f*sine,.49f+.92f*Peak(.42f,.3f),.21f*arc),
                    Aspect.Frost=>new EarCut(.23f*t,1.26f,.84f+.58f*saw,.72f+.28f*Peak(.5f,.41f),-.1f*sine),
                    Aspect.Bloom=>new EarCut(.21f*t+.16f*sine,1,.84f+.64f*scallop,.73f+.31f*scallop,.1f*swell),
                    Aspect.Storm=>new EarCut(.16f*t+.22f*swell,1.35f,.53f+.46f*sine,.66f+.47f*scallop,.26f*arc),
                    Aspect.Moon=>new EarCut(.32f*t-.22f*sine,1.32f,.46f+.45f*sine,.61f,.21f*sine),
                    _=>new EarCut(.68f*t-.06f*sine,.91f,1.27f,.93f+.32f*sine,.22f*sine)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>new EarCut(.64f*t+.14f*sine,1.41f,.44f+1.07f*saw,.74f,.17f*t*t),
                    AspectBranch.Caldera=>new EarCut(.12f*t,.95f,.95f+.41f*saw,.83f+.39f*Ease(.4f,.49f,t),.08f*arc),
                    AspectBranch.Glacier=>new EarCut(.43f*t+.06f*sine,1.26f,.64f+1.02f*Peak(.36f,.23f),.59f+1.35f*Peak(.65f,.23f),.29f*arc),
                    AspectBranch.Snowfall=>new EarCut(-.28f*t+.12f*swell,1.01f,.88f+.56f*scallop,.82f+.42f*sine,.36f*t),
                    AspectBranch.Orchard=>new EarCut(.49f*t,.99f,.62f+1.03f*Petal(.62f,.32f),.57f+.79f*Petal(.45f,.3f),-.18f*swell),
                    AspectBranch.Briar=>new EarCut(.59f*t-.04f*swell,1.12f,.56f+.59f*spike,.4f+1.21f*spike,.13f*sine),
                    AspectBranch.Tempest=>new EarCut(.29f*t+.2f*arc,1.17f,.73f+.51f*scallop,.95f+.44f*scallop,.32f*swell),
                    AspectBranch.Lightning=>new EarCut(.42f*t+.23f*Peak(.52f,.19f)-.17f*Peak(.67f,.12f),1.37f,.52f+.61f*Peak(.58f,.16f),.52f+.38f*Peak(.42f,.16f),.06f),
                    AspectBranch.Aurora=>new EarCut(.07f*t+.17f*Sin(7*t),1.58f,.7f+.33f*swell,.55f+.35f*scallop,.39f*swell),
                    AspectBranch.Eclipse=>new EarCut(.18f*t+.42f*sine,1.4f,.56f-.24f*t,.92f-.31f*t,-.16f*arc),
                    AspectBranch.Daybreak=>new EarCut(.86f*t-.18f*sine,1.11f,.63f+.31f*saw,.66f+1.16f*spike,.19f*arc),
                    AspectBranch.Starfall=>new EarCut(-.35f*t+.24f*sine,1.52f,.51f+.78f*Peak(.31f,.19f),.96f-.62f*t,.16f*arc),
                    _=>baseShape
                };
                return new EarCut(baseShape,path,art.At(t));
            }
        }

        // The bright ridge follows the roll into the bowl instead of
        // sitting on its outline. The reverse side has a darker spine.
        Color PinnaLining(SurfaceArt art,float t,float v,float f,float wave,Color natural)
        {
            float side=Abs(v);
            float curl=Pow(.5f+.5f*Cos(18*t+3*v+1.3f*Sin(12*t+5*v)),4);
            float rib=Ease(.23f,.07f,Abs(v+.41f*Sin(PI*t)));
            float lip=Ease(.72f,.94f,side);
            float border=Ease(.093f,.013f,Abs(.81f-side));
            float thin=Ease(.31f,.78f,f);
            float line=Pow(.5f+.5f*Cos(34*t-5*side+Sin(18*t+7*v)),9);
            float tube=.15f+.29f*t+.15f*side+.072f*wave+.18f*rib+.16f*lip;
            float dye=art.Family switch {
                Aspect.Fire=>.13f+.38f*curl+.43f*t+.09f*rib,
                Aspect.Bloom=>.14f+.33f*t+.29f*line+.2f*rib+.16f*lip,
                Aspect.Frost=>.14f+.41f*t+.21f*wave+.17f*rib+.21f*lip,
                Aspect.Storm=>.13f+.22f*curl+.17f*t+.24f*side+.14f*wave,
                Aspect.Moon=>tube+.19f*border,
                _=>.24f+.24f*t+.28f*side+.21f*rib+.15f*line
            };
            float mature=art.Path switch {
                AspectBranch.Phoenix=>.13f+.42f*t+.2f*lip+.23f*wave+.21f*rib,
                AspectBranch.Caldera=>.085f+.12f*v*v+.13f*wave+.64f*line+.26f*curl,
                AspectBranch.Glacier=>.29f+.18f*side+.21f*wave+.19f*Abs(2*PingPong(t*6+v,1)-1)+.14f*t,
                AspectBranch.Snowfall=>.29f+.16f*side+.27f*t+.13f*wave,
                AspectBranch.Orchard=>.16f+.55f*t+.13f*line+.14f*border+.14f*rib,
                AspectBranch.Briar=>.12f+.17f*line+.14f*side+.096f*wave+.32f*lip,
                AspectBranch.Tempest=>.22f+.27f*curl+.23f*t+.18f*wave,
                AspectBranch.Lightning=>.084f+.17f*side+.72f*line+.39f*border,
                AspectBranch.Aurora=>.39f+.18f*curl+.14f*wave+.19f*Sin(7*t+2*v),
                AspectBranch.Eclipse=>.07f+.15f*wave+.12f*line+.46f*lip+.29f*border,
                AspectBranch.Daybreak=>.08f+.53f*t+.21f*side+.24f*line,
                AspectBranch.Starfall=>.12f+.16f*curl+.44f*rib+.34f*lip+.37f*t*t*t,
                _=>dye
            };
            float q=art.At(t);
            float intensity=Lerp(dye,mature,q)-.21f*thin*Ease(0,.42f,t)*(1-Ease(.42f,.91f,t));
            intensity*=.68f+.32f*thin;
            intensity+=.1f*thin*wave+.24f*border*Ease(-.07f,.36f,f);
            return Mix(natural,art.Paint(intensity),art.Grow(t)*Ease(.015f,.24f,t));
        }

        void CarvePinna(int s,Vector3 seat,int joint,float rank,bool lateral,bool crown,SurfaceArt art)
        {
            const int rings=72,sides=36;
            bool sheer=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            float height0=lateral?.547f+.483f*rank:height*(.565f+.672f*rank)*(1-.18f*L(Trait.EquineHead));
            float w=lateral?.178f+.146f*rank:PinnaWidth(rank,false);
            float age=Ease(.23f,1,rank);
            float reach=height0*(.76f+.24f*age);
            float sweep=Has(Trait.EquineHead)?.276f:.352f;
            var lining=Mix(Colors.Belly,Hex(0xf7928a),lateral?.33f:.79f);
            Skin Bind(float t)=>new Skin(head,joint,Ease(.026f,.305f,t));
            float wind=art.Path is AspectBranch.Phoenix or AspectBranch.Starfall?5.2f:3.1f;
            float sway=reach*(crown?.053f:.085f);
            float Phase(float t,float v)=>wind*v*(.7f*Sin(PI*t));
            int first=mesh.Count;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                int start=mesh.Count;
                var station=new EarStation(t);
                var shape=lateral?station.Scoop(art):station.Point(art);
                float sine=Max(0,Sin(t*PI));
                float k=art.Grow(t)*Ease(0,.27f,t);
                float q=art.At(t);
                float nativeHeight=lateral?.257f*t+.128f*t*t:height0*((sweep+.087f*t)*t+
                    .143f*age*(.711f*t*t-.319f*sine));
                float nativeWidth=lateral?Pow(sine,.687f):
                    Pow(1-t,.724f)*(1.073f+.355f*sine)*(1+age*(.192f*sine-.231f*t*t));
                float radius=lateral?Pow(sine,.63f):Pow(sine,.58f)*(.96f-.19f*t)+.58f*Pow(1-t,4);
                float bend=Lerp(nativeHeight,shape.lean*reach,k);
                if(!lateral && crown)bend+=.19f*Sin(1.44f*t)+.19f*k*t;
                float length=height0*t*Lerp(1,shape.span,art.Grow(t));
                float z=Lerp(lateral?.116f*t:.14f*height0*t*t*t+.043f*t-.073f*sine,
                    (.076f*t+shape.turn)*reach,k);
                float dome=Lerp(.56f,.34f+.19f*age,k);
                float flare=art.Path switch {
                    AspectBranch.Orchard=>.29f, AspectBranch.Briar=>.14f,
                    AspectBranch.Tempest=>.24f, AspectBranch.Glacier=>.04f,_=>.11f
                };
                for(int j=0;j<sides;j++)
                {
                    float a=j*Tau/sides,v=Sin(a),f=Cos(a);
                    float wave=.5f+.5f*Cos(23*t-4*Abs(v)+1.4f*Sin(9*t));
                    float edge=Lerp(shape.lower,shape.upper,Ease(-.29f,.29f,v));
                    // Let the lower fold flow into a broad cuff at the root.
                    // Isolate the lobes above it, even at full strength.
                    if(!lateral)edge=Lerp(.95f,edge,Ease(.11f,.46f,t));
                    float r=w*Lerp(nativeWidth,radius*edge,k);
                    if(!lateral)r*=Lerp(.76f,1,Ease(.1f,.38f,t))*Sqrt(Ease(0,.135f,t));
                    float u=bend+r*v;
                    float outer=Ease(.62f,.978f,Abs(v));
                    float bowl=Pow(Max(0,f),4);
                    float fold=k*(.25f+.56f*wave)*Sin(6*t+4*v)*Lerp(.12f,flare,q);
                    float depth=z+r*(-dome*f+.72f*bowl-.14f*outer)+w*fold*sine;
                    if(lateral && Has(Branch.HornBuds))
                    {
                        float cheek=k*Ease(.45f,-.12f,u)*(1-Ease(.4f,.73f,t));
                        depth+=.123f*cheek;
                        u+=.063f*cheek;
                    }
                    // Aim the listening plane below the first beam.
                    // Keep the inner bowl clear of the brow on the
                    // opposite side of the turn.
                    if(lateral && crown)
                    {
                        float sweepOut=Ease(.025f,.63f,t)*k;
                        u-=sweepOut*(.19f*t+.71f*Max(0,u));
                        depth+=.079f*sweepOut*(1-t);
                    }
                    var point=lateral?new Vector3(length-.114f,u,depth):
                        new Vector3(u-.089f,length-.142f,depth+.036f);
                    point.x*=s;
                    var baseColour=Mix(Mix(Colors.Base,Colors.Ink,.39f*outer),lining,bowl*Ease(.129f,.34f,t));
                    mesh.Point(seat+point,PinnaLining(art,t,v,f,wave,baseColour),Bind(t),Finish.Petal,v,f,t);
                }
                if(i>0)mesh.Band(start-sides,sides,lateral?s<0:s>0);
            }
            SurfaceRange(first,sheer?Detail.EarFilm:Detail.Pinna,i=>{
                float t=((i-first)/sides)/(float)rings;
                return new Vector4(0,t,Phase(t,mesh.Parameters(i).x),sway);
            });

            // Follow both helical rolls on the actual loft. The tube
            // narrows inside the lobe and vanishes into the apex.
            foreach(int j in new[]{6,sides-6})
            {
                Vector3 Trace(float t)
                {
                    float at=t*rings;
                    int n=Min(rings-1,(int)at);
                    int i=first+n*sides+j;
                    return Vector3.Lerp(mesh.Position(i),mesh.Position(i+sides),at-n);
                }
                int start=mesh.Count;
                float bold=w*(sheer?.061f:.074f)*art.Strength;
                var light=art.Paint(art.Path==AspectBranch.Eclipse?.62f:art.Path==AspectBranch.Caldera?.32f:.92f);
                mesh.Tube(Trace,t=>Vector2.one*bold*Max(0,Sin(PI*t)),t=>Mix(art.Ink,light,Ease(.067f,.73f,t)),
                    Bind,Finish.Enamel,rings,6,Vector3.forward);
                SurfaceRange(start,Detail.Helix,i=>{
                    float t=mesh.Parameters(i).w;
                    return new Vector4(0,t,Phase(t,Sin(j*Tau/sides)),sway);
                });
            }
        }
    }
}
