using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // One strip of cartilage, traced from the bottom of the bowl
        // over the rolled lip and back. The lower left sector (toward
        // the skull) remains rooted in the unmodified conch.
        readonly struct ConchRib
        {
            readonly Vector4 form;
            readonly float angle;

            // Edges can be cut straight, tapered to a long point, or
            // rounded over. q is measured from the outside of the ear.
            static float Cut(float q,float center,float arc)=>Max(0,1-Abs((q-center)/arc));
            static float Curl(float q,float center,float arc)=>Pow(Cut(q,center,arc),1.7f);
            static float Petal(float q,float center,float arc)=>Sqrt(Max(0,1-Pow((q-center)/arc,2)));
            static float Wave(float a)=>.5f+.5f*Cos(a);
            static float Saw(float a)=>1-Abs(Repeat(a/PI+1,2)-1);

            // The four coordinates are the reach of the lip, the
            // amount it winds around the bowl, its relief and the
            // strength of the underlying rib. The round and elephant
            // profiles use the same construction but distinct cuts.
            public ConchRib(SurfaceArt art,bool fan,float q)
            {
                angle=q>PI?q-Tau:q;
                form=fan?Fan(art,angle):Cup(art,angle);
            }

            static Vector4 Cup(SurfaceArt art,float q)
            {
                float v=Sin(q);
                float tongues=Curl(q,.24f,.69f)+1.22f*Curl(q,.91f,.58f)+.61f*Curl(q,1.49f,.47f);
                float shards=Saw(10*q-1);
                float leaf=Petal(q,.88f,.72f)+.82f*Petal(q,-.2f,.53f)+.42f*Petal(q,-.97f,.41f);
                float current=Wave(3*q-.91f);
                float tips=Cut(q,.93f,.57f)+.9f*Cut(q,-.99f,.59f);
                float pleat=Wave(14*q+.4f);
                Vector4 basis=art.Family switch {
                    Aspect.Fire=>new(.9f+.83f*tongues+.24f*v,.29f,.21f*Sin(9*q),tongues),
                    Aspect.Frost=>new(1.02f+shards*(.52f-.22f*v),-.09f,.38f*(shards-.5f),shards),
                    Aspect.Bloom=>new(.86f+.81f*leaf,-.11f,-.18f*leaf,leaf),
                    Aspect.Storm=>new(.71f+.98f*current,.67f,.39f*Sin(3*q-.91f),current),
                    Aspect.Moon=>new(.78f+1.09f*tips,.04f,.24f-.51f*tips,tips),
                    _=>new(1.36f+.28f*pleat+.19f*v,.04f,.13f*pleat,pleat)
                };
                if(art.Power==0)return basis;
                float pinion=Wave(7*q-.61f);
                float basalt=Ease(.11f,.36f,Wave(6*q-.65f));
                float prism=Cut(q,.1f,.79f)+.59f*Cut(q,1.18f,.51f);
                float snow=Pow(Wave(6*q-.1f),.51f);
                float blossom=Pow(Wave(7*q+.62f),.39f);
                float thorn=Pow(Saw(11*q),2.37f);
                float cloud=Pow(Wave(9*q+.58f),.34f);
                float bolt=Cut(q,-.53f,.51f)+.78f*Cut(q,.38f,.33f)+.36f*Cut(q,1.13f,.29f);
                float silk=Wave(4*q+1.21f);
                float shade=Pow(Wave(6*q-.11f),1.37f);
                float ray=Pow(Saw(13*q-.66f),1.46f);
                float drop=Pow(Wave(9*q),2);
                Vector4 path=art.Path switch {
                    AspectBranch.Phoenix=>new(.84f+pinion*(.91f+.51f*v),-.35f,-.26f*pinion,pinion),
                    AspectBranch.Caldera=>new(.85f+.37f*basalt-.23f*v,.03f,.34f-.52f*basalt,1-basalt),
                    AspectBranch.Glacier=>new(.84f+1.44f*prism,.07f,.32f*prism,prism),
                    AspectBranch.Snowfall=>new(1.14f+.51f*snow-.34f*v,-.17f,-.19f*snow,snow),
                    AspectBranch.Orchard=>new(.75f+1.02f*blossom,.21f,.29f*blossom,blossom),
                    AspectBranch.Briar=>new(.77f+1.32f*thorn,-.24f,.12f*thorn,thorn),
                    AspectBranch.Tempest=>new(1.05f+.39f*cloud+.48f*Wave(2*q+1.3f),.33f,.34f*Sin(5*q),cloud),
                    AspectBranch.Lightning=>new(.68f+1.67f*bolt,.13f,.16f-.43f*bolt,bolt),
                    AspectBranch.Aurora=>new(.94f+1.21f*silk,-.48f,.58f*Sin(4*q+1.21f),silk),
                    AspectBranch.Eclipse=>new(.62f+1.56f*shade,-.58f,-.28f*shade,shade),
                    AspectBranch.Daybreak=>new(.92f+.26f*v+ray*(.94f+.48f*v),.14f,.18f*ray,ray),
                    _=>new(.85f-.26f*v+drop*(.79f-.42f*v),-.21f,.21f*drop,drop)
                };
                return Vector4.Lerp(basis,path,art.Power);
            }

            static Vector4 Fan(SurfaceArt art,float q)
            {
                float v=Sin(q);
                float heat=Wave(9*q+Sin(3*q));
                float shard=Saw(12*q+.58f);
                float leaf=Cut(q,.55f,1.02f);
                float veins=Wave(15*q);
                float gust=Wave(3*q+.56f);
                float horn=Curl(q,.92f,.76f)+.91f*Curl(q,-.87f,.79f);
                float pleat=Wave(17*q);
                Vector4 basis=art.Family switch {
                    Aspect.Fire=>new(.81f+heat*(.39f+.26f*v)+.21f*v,.33f,.16f*Sin(9*q),heat),
                    Aspect.Frost=>new(.83f+.5f*shard-.19f*v,-.1f,.23f*shard,shard),
                    Aspect.Bloom=>new(.53f+1.19f*leaf+.049f*veins,.11f,.066f*veins-.21f*leaf,veins),
                    Aspect.Storm=>new(.57f+.97f*gust,-.42f,.27f*Sin(3*q+.56f),gust),
                    Aspect.Moon=>new(.44f+1.2f*horn,.04f,.11f-.37f*horn,horn),
                    _=>new(1.1f+.15f*pleat+.09f*v,.03f,.14f*pleat,pleat)
                };
                if(art.Power==0)return basis;
                float plume=Pow(Wave(12*q-.47f),.86f);
                float lava=Ease(.18f,.42f,Wave(9*q+Sin(2*q)));
                float keel=Cut(q,.54f,.68f)+.64f*Cut(q,-.35f,.49f)+.73f*Cut(q,1.29f,.54f);
                float drifts=Pow(Wave(6*q+.53f),.49f);
                float petal=Pow(Wave(8*q-.62f),.43f);
                float hook=Pow(Saw(9*q+.31f),1.97f);
                float swell=Pow(Wave(11*q+.49f),.36f);
                float fork=Cut(q,.16f,.32f)+.87f*Cut(q,-.53f,.49f)+.76f*Cut(q,1.03f,.26f);
                float wake=Wave(5*q-.27f);
                float claws=Pow(Wave(8*q+.81f),1.67f);
                float sun=Pow(Saw(14*q+1.79f),1.56f);
                float gold=Pow(Wave(10*q),1.42f);
                Vector4 path=art.Path switch {
                    AspectBranch.Phoenix=>new(.62f+plume*(.78f+.18f*v),-.29f,-.19f*plume,plume),
                    AspectBranch.Caldera=>new(.71f+.29f*lava+.26f*v,.13f,.21f-.33f*lava,1-lava),
                    AspectBranch.Glacier=>new(.59f+.98f*keel,-.08f,.29f*keel,keel),
                    AspectBranch.Snowfall=>new(.96f+.36f*drifts-.31f*v,-.21f,-.13f*drifts,drifts),
                    AspectBranch.Orchard=>new(.63f+.71f*petal,.12f,.18f*petal,petal),
                    AspectBranch.Briar=>new(.58f+.91f*hook+.15f*v,-.24f,.13f*hook,hook),
                    AspectBranch.Tempest=>new(.77f+.24f*swell+.48f*Wave(2*q-.24f),.38f,.19f*Sin(8*q),swell),
                    AspectBranch.Lightning=>new(.56f+.96f*fork,.09f,.19f-.38f*fork,fork),
                    AspectBranch.Aurora=>new(.75f+.79f*wake,-.31f,.37f*Sin(5*q-.27f),wake),
                    AspectBranch.Eclipse=>new(.52f+.87f*claws,-.53f,-.24f*claws,claws),
                    AspectBranch.Daybreak=>new(.71f+.25f*v+sun*(.55f+.16f*v),.19f,-.17f*sun,sun),
                    _=>new(.72f+gold*(.56f-.39f*v),-.32f,.26f*gold,gold)
                };
                return Vector4.Lerp(basis,path,art.Power);
            }

            // Curl by distance from the bowl. A long flame turns farther
            // than either side of its cleft, without crossing its neighbour.
            public void Shape(SurfaceArt art,bool fan,float ape,float lion,bool crown,
                float w,float h,float u,float v,float r,float front,
                ref float x,ref float y,ref float z,ref Color colour)
            {
                float a=art.Grow(r),b=art.At(r);
                float free=Ease(-.57f,.07f,u);
                float k=a*free;
                // The base of the broad fan has a soft lobe. Gather the
                // lowest rays into it, keeping them clear of the shoulder.
                if(fan)k*=1-.84f*Ease(.46f,-.19f,u)*Ease(-.44f,-.94f,v);
                float reach=Lerp(1,form.x,k);
                float distance=r*reach;
                float twist=k*form.y*(distance-.43f);
                float dx=distance*Cos(angle+twist);
                float dy=distance*Sin(angle+twist);
                float safe=1-.35f*ape;
                float edge=Ease(.7f,1,r);
                float arc=Ease(.13f,1,r);
                // Keep the angle of a lion's upper cup, the lower gorilla
                // socket and the shoulder fold on a walking large animal.
                float targetX,targetY;
                if(fan)
                {
                    float low=Ease(.13f,-.57f,dy);
                    float inside=low*Ease(.25f,-.63f,dx);
                    targetX=dx*(dx<0?.69f:1.02f)+low*.13f+inside*.22f+.04f*arc;
                    targetY=dy*(dy<0?.79f:1)+inside*.22f+.13f*dx+.12f*arc;
                }
                else
                {
                    targetX=dx*(1-.16f*lion)+.18f*distance+(.13f+.24f*lion)*dy;
                    targetY=dy*1.03f+.21f*distance;
                }
                float unfold=.9f*Ease(-.68f,-.18f,u)*safe*a;
                x=Lerp(x,w*targetX,unfold);
                y=Lerp(y,h*targetY,unfold);
                if(crown && v>0)
                {
                    x+=w*k*v*(fan?.26f:.37f);
                    y-=h*k*.21f*v;
                }
                float size=Min(w,h);
                float ridge=Clamp01(form.w);
                float inner=CurlBand(r,.51f+.083f*Sin(angle*2-2*r),.17f);
                // Draw the folds up from the helix. The front and back
                // follow the same relief to retain the hollow opening.
                z+=size*k*(r*r*form.z-.11f*ridge*arc-.11f*inner-.065f*edge);
                z*=1-.21f*k;
                float light=Ease(-.12f,.46f,front);
                float shade=.16f*inner*light+.11f*edge-.075f*(1-light);
                float glaze=Wave(3*angle+9*r+1.67f*Sin(4*angle-3*r));
                float helix=CurlBand(r,.963f,.074f);
                float rib=Pow(ridge,6);
                float thorn=Saw(14*angle+6*r+Sin(11*r));
                float grain=Wave(17*angle+2*Sin(13*r+angle));
                float tone=art.Family switch {
                    Aspect.Fire=>.19f+.28f*glaze+.29f*ridge+.18f*r,
                    Aspect.Frost=>.14f+.26f*thorn+.34f*ridge+.14f*r,
                    Aspect.Bloom=>.14f+.24f*ridge+.23f*grain+.29f*edge,
                    Aspect.Storm=>.18f+.23f*ridge+.24f*glaze+.17f*r,
                    Aspect.Moon=>.28f+.23f*glaze+.22f*ridge+.18f*edge,
                    _=>.34f+.19f*glaze+.21f*ridge+.17f*r
                };
                float path=art.Path switch {
                    AspectBranch.Phoenix=>.17f+.36f*ridge+.25f*glaze+.17f*grain,
                    AspectBranch.Caldera=>.08f+.11f*glaze+.65f*Pow(thorn,6)+.33f*ridge,
                    AspectBranch.Glacier=>.2f+.36f*thorn+.24f*ridge+.12f*grain,
                    AspectBranch.Snowfall=>.27f+.19f*glaze+.14f*ridge+.16f*edge,
                    AspectBranch.Orchard=>.15f+.31f*ridge+.23f*glaze+.17f*edge,
                    AspectBranch.Briar=>.16f+.14f*grain+.21f*ridge+.12f*thorn,
                    AspectBranch.Tempest=>.14f+.33f*glaze+.18f*grain+.18f*edge,
                    AspectBranch.Lightning=>.09f+.18f*glaze+.22f*ridge+.62f*Pow(thorn,6),
                    AspectBranch.Aurora=>.27f+.37f*glaze+.18f*ridge+.12f*edge,
                    AspectBranch.Eclipse=>.06f+.13f*grain+.16f*ridge+.18f*edge,
                    AspectBranch.Daybreak=>.17f+.19f*grain+.33f*ridge+.27f*r,
                    _=>.09f+.11f*glaze+.33f*ridge+.17f*grain
                };
                float outline=Lerp(.21f,art.Path switch {
                    AspectBranch.Eclipse=>.51f,AspectBranch.Caldera=>.04f,
                    AspectBranch.Briar=>.11f,AspectBranch.Starfall=>.32f,_=>.21f
                },b);
                var pigment=art.Paint(Lerp(tone,path,b)+outline*helix+
                    (shade+.22f*rib*arc)*(art.Path==AspectBranch.Eclipse?1-.83f*b:1));
                if(art.Path==AspectBranch.Orchard)
                    pigment=Mix(pigment,Hex(0x377043),b*(1-Ease(.13f,.53f,r)));
                if(fan && art.Family==Aspect.Bloom)
                {
                    // The broad green blade keeps a central midrib. Smaller
                    // veins branch off it, following the curl of the lamina.
                    float delta=angle-.55f;
                    float across=Abs(Sin(delta))*r;
                    float branch=Pow(Wave(32*r*Cos(delta)-17*across-11*across*across),8);
                    float thread=1-Ease(.009f,.045f,across);
                    float leaf=Max(thread,.72f*branch)*Ease(1.62f,.54f,Abs(delta))*(1-b);
                    pigment=Mix(pigment,art.Light,.86f*leaf);
                    z-=size*k*arc*.047f*leaf;
                }
                // Keep a deep, smooth well at the hinge. Pleat colours
                // merge before meeting at the common pole of the cup.
                var well=art.Paint(art.Path==AspectBranch.Aurora?.16f+.45f*b:.16f);
                pigment=Mix(well,pigment,Ease(0,fan?.43f:.61f,r));
                colour=Mix(colour,pigment,a*(.37f+.63f*free));
            }

            static float CurlBand(float v,float centre,float width)
                =>1-Ease(0,width,Abs(v-centre));
        }
    }
}
