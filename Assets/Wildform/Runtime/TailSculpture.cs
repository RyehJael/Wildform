using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Profiles are in the local plane of the six-link tail. Preserve
        // anatomical constraints on the dock, armored clubs and low crawlers.
        Vector3 SpineGesture(Trait kind,TailArt art,Vector3 p,Vector3 seat,float length,float t,bool hanging)
        {
            bool taper=kind==Trait.TaperTail;
            bool spade=kind==Trait.SpadeTail;
            float extent=Min(length,spade || taper?3.85f:2.49f);
            float q=t*t, r=q*t, curve=Sin(t*PI);
            float flow=Ease(.1f,.91f,t);
            var d=p-seat;
            var a=art.Family;
            var path=art.Path;
            float k=art.At(t);
            float x=0;
            Vector2 arc;
            if(taper)
            {
                // Soft whips can coil all the way back on themselves. The
                // initial length is straight so the heavy root stays broad.
                float turn=Max(0,t-.39f);
                float angle=Lerp(4.52f,path==AspectBranch.Orchard?3.18f:5.38f,k);
                float radius=.665f/angle;
                float phi=angle*turn/.61f;
                arc=a switch {
                    Aspect.Fire=>new(1.02f*t-.14f*r,.72f*r+.096f*Sin(8*t)*flow),
                    Aspect.Frost=>new(1.08f*t,-.115f*flow+.104f*r),
                    Aspect.Bloom=>new(Min(t,.39f)+radius*Sin(phi),radius*(1-Cos(phi))+.069f*flow),
                    Aspect.Storm=>new(1.08f*t,.16f*Sin(10*t-1.3f)*flow+.23f*q),
                    Aspect.Moon=>new(1.15f*t-.11f*q,.27f*Sin(6.69f*t-2)*flow+.25f*q),
                    _=>new(.91f*t+.087f*curve,.52f*Sin(PI*t)*t+.069f*q)
                };
                x=.099f*flow*Sin(5*t+.4f);
            }
            else if(spade)
            {
                // One blade on a long flexible handle. Its attitude follows
                // the wrist, so the cutting faces remain clear in profile.
                arc=a switch {
                    Aspect.Fire=>new(t-.064f*r,.47f*r-.091f*curve),
                    Aspect.Frost=>new(t*1.06f,-.061f*curve),
                    Aspect.Bloom=>new(t,.28f*flow+.106f*Sin(6*t)*t),
                    Aspect.Storm=>new(t*1.12f,-.164f*curve+.19f*q),
                    Aspect.Moon=>new(t-.089f*r,.45f*q-.11f*Sin(PI*t)),
                    _=>new(.92f*t,.21f*Sin(PI*t)*t+.145f*q)
                };
                x=.055f*q*Sin(PI*t*1.6f);
            }
            else
            {
                arc=a switch {
                    Aspect.Fire=>new(.92f*t-.19f*r,.89f*q+.046f*Sin(7*t)*flow),
                    Aspect.Frost=>new(1.19f*t,.121f*flow+.032f*q),
                    Aspect.Bloom=>new(1.05f*t-.083f*r,.26f*Sin(PI*t)*t+.39f*q),
                    Aspect.Storm=>new(1.274f*t,.21f*Sin(7*t-1.83f)*t+.33f*q),
                    Aspect.Moon=>new(1.16f*t-.42f*r,.76f*flow+.08f*curve),
                    _=>new(t-.1f*q,.51f*flow-.101f*r)
                };
                x=.146f*flow*Sin(5*t+1);
            }
            // Each path has an inherited bend up to its split. The new
            // reach or recoil grows from the distal half back to the root.
            var bend=path switch {
                AspectBranch.Phoenix=>new Vector2(.13f*q,.16f*q-.081f*curve),
                AspectBranch.Caldera=>new Vector2(.12f*r,-(taper?.55f:spade?.39f:.65f)*q),
                AspectBranch.Glacier=>new Vector2(.096f*t,.19f*q),
                AspectBranch.Snowfall=>new Vector2(-.105f*r,.134f*curve*flow-.05f*q),
                AspectBranch.Orchard=>new Vector2(.052f*q,.195f*flow),
                AspectBranch.Briar=>new Vector2(.091f*q,.092f*Sin(7*t)*flow),
                AspectBranch.Tempest=>new Vector2(-.11f*q,.193f*q),
                AspectBranch.Lightning=>new Vector2(.085f*t,.118f*flow*Sin(11*t)),
                AspectBranch.Aurora=>new Vector2(.277f*q,-.189f*q+.124f*Sin(8*t)*t),
                AspectBranch.Eclipse=>new Vector2(-.12f*q,.216f*q),
                AspectBranch.Daybreak=>new Vector2(-.125f*q,.374f*q),
                AspectBranch.Starfall=>new Vector2(.31f*q,.23f*curve*t-.22f*q),
                _=>Vector2.zero
            };
            arc+=k*bend;
            var goal=new Vector3(x*extent,arc.y*extent,arc.x*extent+t*(length-extent));
            float amount=Ease(0,1,art.Strength);
            amount*=taper?Ease(.045f,.295f,t):Ease(.02f,.47f,t);
            if(hanging || Has(Branch.Stinger) || Has(Branch.Rattle) || Has(Branch.PaddleTail) ||
                Has(Branch.SpearTail) || Has(Branch.ClubTail) || Has(Branch.SpikedTail))
            {
                // A barb has its own striking pose. Change the pull of the
                // spine below it without dislodging the terminal segments.
                float lever=Has(Branch.Stinger)?1-Ease(.39f,.88f,t):1;
                goal=d+new Vector3(.083f*art.Wave(t),.146f*arc.y,.09f*(arc.x-t))*extent*flow*lever;
            }
            else if(Has(Trait.Sinuous) && !HasLegs)
            {
                goal.y=Max(d.y,goal.y*.64f+d.y*Ease(.33f,.7f,t));
            }
            else if(Has(Branch.ElongatedTail))goal.y+=d.y*.47f;
            return seat+Vector3.LerpUnclamped(d,goal,amount);
        }

        Vector2 SpineGirth(Trait kind,TailArt art,float t)
        {
            bool taper=kind==Trait.TaperTail;
            float wide=art.Family switch {
                Aspect.Fire=>taper?.79f:.69f+.23f*Sin(4*t),
                Aspect.Frost=>taper?.94f:1.05f-.56f*Ease(.41f,1,t),
                Aspect.Bloom=>taper?.84f-.36f*Ease(.3f,.61f,t):.63f+.31f*Sin(PI*t),
                Aspect.Storm=>taper?.73f:.75f-.18f*t,
                Aspect.Moon=>taper?.66f:.82f-.45f*Ease(.33f,1,t),
                _=>taper?.92f:.94f+.16f*Sin(5*t)
            };
            if(Has(Branch.SpikedTail) || Has(Branch.ClubTail) || Has(Branch.SpearTail) ||
                Has(Branch.PaddleTail) || Has(Branch.Rattle) || Has(Branch.Stinger))
                wide=Lerp(wide,1,.8f);
            float fill=art.Strength*Ease(0,.4f,t);
            return new Vector2(Lerp(1,wide,fill),Lerp(1,wide*(art.Family==Aspect.Frost?1.09f:1),fill));
        }

        // Sample two independent cutting edges from heel to point, in the
        // rotating blade plane. A notch can run almost to the midrib without
        // pinching the other side. Both faces meet on these exact contours.
        static float BladeRelief(TailArt art,float t,int side)
        {
            bool top=side>0;
            float x=Clamp01((t-.59f)/.41f);
            float edge=Max(0,Sin(PI*x));
            float Peak(float center,float left,float right)
            {
                float d=x-center;
                return Clamp01(1-Abs(d)/(d<0?left:right));
            }
            float Petal(float mid,float radius)=>Sqrt(Clamp01(1-Pow((x-mid)/radius,2)));
            float roll=Abs(Sin(PI*4*x));
            float baseShape=Ease(.756f,.835f,t)*Pow(Clamp01((1-t)/.166f),1.31f);
            float edgeCut=art.Family switch {
                Aspect.Fire=>top?1.74f*Peak(.28f,.28f,.21f)+1.39f*Peak(.66f,.26f,.34f):.84f*edge*edge,
                Aspect.Frost=>top?1.4f*Peak(.34f,.33f,.66f):1.7f*Peak(.42f,.41f,.58f),
                Aspect.Bloom=>top?1.52f*Petal(.49f,.465f):1.15f*Petal(.63f,.37f),
                Aspect.Storm=>top?.48f*edge+.99f*Peak(.32f,.31f,.06f)+.65f*Peak(.72f,.32f,.084f):
                    .36f*edge+1.74f*Peak(.53f,.43f,.082f),
                Aspect.Moon=>top?2.2f*Pow(edge,.82f)*(1.44f-1.25f*x):.084f*edge,
                _=>top?1.69f*Pow(edge,.67f)*(.64f+.36f*roll):1.48f*Pow(edge,.66f)*(.69f+.31f*roll)
            };
            float special=art.Path switch {
                AspectBranch.Phoenix=>top?1.08f*edge+1.43f*Peak(.24f,.21f,.14f)+1.07f*Peak(.59f,.18f,.31f):
                    .44f*edge+1.31f*Peak(.69f,.34f,.16f),
                AspectBranch.Caldera=>Min(1,x*5)*Min(1,(1-x)*4)*(top?1.34f:1.09f)*(.82f+.31f*Abs(Cos(10*x))),
                AspectBranch.Glacier=>top?1.21f*Peak(.56f,.51f,.44f):2.29f*Peak(.37f,.28f,.63f),
                AspectBranch.Snowfall=>top?1.08f*Petal(.38f,.37f)+.67f*Petal(.77f,.22f):1.38f*Petal(.51f,.49f),
                AspectBranch.Orchard=>Max(Petal(.33f,.31f)*(top?1.73f:1.21f),Petal(.77f,.23f)*(top?.82f:1.39f)),
                AspectBranch.Briar=>.57f*edge+(top?1.43f:1.19f)*Peak(.18f,.068f,.38f)+.82f*Peak(.6f,.054f,.32f),
                AspectBranch.Tempest=>top?.49f*edge+1.96f*Petal(.75f,.23f):.42f*edge+1.64f*Petal(.32f,.24f),
                AspectBranch.Lightning=>.38f*edge+1.53f*Peak(top?.61f:.34f,.28f,.074f)+.94f*Peak(top?.89f:.72f,.16f,.093f),
                AspectBranch.Aurora=>top?1.85f*edge*(1+.36f*Sin(13*x)):.49f*edge*(1-.74f*Sin(13*x)),
                AspectBranch.Eclipse=>top?2.77f*Petal(.28f,.28f)*(1.24f-x)+.37f*edge:1.67f*Peak(.24f,.14f,.38f),
                AspectBranch.Daybreak=>1.91f*Pow(edge,.48f)*(.78f+.22f*Abs(Sin(16*x))),
                AspectBranch.Starfall=>top?.78f*edge:1.68f*edge*(.84f+.48f*Sin(8*x)),
                _=>edgeCut
            };
            return Lerp(baseShape,Lerp(edgeCut,special,art.At(t)),art.Strength);
        }

        // These are the outer guard hairs of a brush, and the lateral
        // scales of a whip. A spade is cut directly in its own loft above.
        void SculptMantle(Trait kind,TailArt art,System.Func<float,Vector3> path,float stop,bool armored)
        {
            if(kind==Trait.SpadeTail)return;
            if(kind==Trait.TaperTail && art.Family is Aspect.Sun or Aspect.Storm)return;
            bool brush=kind==Trait.Tail;
            bool spur=Has(Branch.Stinger) || Has(Branch.Rattle);
            var family=art.Family;
            int count=family switch {
                Aspect.Fire=>brush?7:9,Aspect.Frost=>brush?5:8,
                Aspect.Bloom=>brush?8:9,Aspect.Storm=>4,
                Aspect.Moon=>brush?3:2,_=>9
            };
            float strength=art.Strength;
            float scale=(.51f+.49f*L(kind))*Sqrt(genes.Scale(Modifier.TailThickness));
            if(armored)scale*=.62f;
            if(spur)scale*=.71f;
            float end=Min(stop-.057f,brush?.883f:family==Aspect.Bloom?.839f:.913f);
            if(Has(Branch.Stinger))end=.73f;
            float start=brush?.23f:family==Aspect.Moon?.42f:.198f;
            for(int j=0;j<count;j++)
            {
                float v=j/(count-1f);
                // Open a pair of leaves from the convex side of each bend.
                bool leaf=family==Aspect.Bloom;
                float t=Lerp(start,end,v);
                float branch=art.At(t);
                float angle=family switch {
                    Aspect.Fire=>.15f*Sin(4*j),Aspect.Frost=>0,
                    Aspect.Bloom=>.49f+.47f*Sin(PI*v),
                    Aspect.Storm=>.24f+.61f*v,Aspect.Moon=>.74f-.58f*v,
                    _=>.33f+.43f*v
                };
                float height=brush?.53f:.31f, sweep=brush?.54f:.27f;
                float width=brush?.156f:.11f;
                float bell=Sin(PI*v), alternate=j%2==0?1:.64f;
                float thin=.42f;
                int sides=2;
                switch(family)
                {
                    case Aspect.Fire:
                        // A broken line of long and short tongues. The
                        // second row leans against the first across the spine.
                        height*=(.61f+.82f*bell)*alternate;
                        sweep*=brush?.76f+.63f*v:1.68f+.45f*v;
                        if(!brush){width*=1.52f;height*=.72f;}
                        if(!brush){sides=1;angle=.29f*Cos(j*PI);}
                        else angle+=.53f;
                        break;
                    case Aspect.Frost:
                        // A low shoulder steps up into a long backswept
                        // crystal edge, with smaller lancets along its flanks.
                        height*=.25f+.76f*v;
                        sweep*=1.31f+.91f*v;
                        width*=brush?1.56f:1.32f;
                        angle=(j%2==0?.37f:1.03f)+.19f*v;
                        thin=.54f;
                        break;
                    case Aspect.Bloom:
                        height*=(brush?.37f:.47f)+.38f*bell;
                        angle=brush?.36f+1.41f*(1-alternate)*2.5f+.49f*v:2.02f+.52f*bell;
                        width*=brush?1.71f:1.24f;
                        sweep*=brush?1.46f-.39f*v:1.49f-.87f*v;
                        if(!brush)height*=1-.62f*Ease(.56f,1,v);
                        thin=.32f;
                        break;
                    case Aspect.Storm:
                        height*=.89f+.67f*bell;
                        width*=.94f+.47f*v;
                        sweep*=1.22f+1.45f*v;
                        thin=.24f;
                        break;
                    case Aspect.Moon:
                        // Paired slips that separate and bow away from the
                        // center, leaving a window through the curved train.
                        height*=brush?.96f:1.33f;
                        sweep*=brush?1.69f+1.19f*v:3.24f+1.56f*v;
                        width*=brush?1.09f:1.23f;
                        thin=.27f;
                        break;
                    default:
                        // Along a raised fox brush the vanes radiate around
                        // the arch, separating into layers along the sides.
                        height*=(.23f+.97f*bell)*alternate;
                        sweep*=1.91f*v+.14f;
                        width*=1.46f;
                        thin=.43f;
                        angle=.34f+1.22f*(1-alternate);
                        break;
                }
                var special=art.Path switch {
                    // Outward rise, trailing reach, breadth, twist
                    AspectBranch.Phoenix=>new Vector4(1.39f,1.59f,.77f,.35f),
                    AspectBranch.Caldera=>new Vector4(.54f,.44f,1.26f,-.19f),
                    AspectBranch.Glacier=>new Vector4(1.61f,.61f,1.04f,-.24f),
                    AspectBranch.Snowfall=>new Vector4(.65f,.74f,1.29f,.42f),
                    AspectBranch.Orchard=>new Vector4(1.71f,.67f,1.11f,.29f),
                    AspectBranch.Briar=>new Vector4(1.44f,-.72f,.54f,-.45f),
                    AspectBranch.Tempest=>new Vector4(1.43f,.91f,1.38f,.67f),
                    AspectBranch.Lightning=>new Vector4(.88f,1.38f,.68f,-.32f),
                    AspectBranch.Aurora=>new Vector4(1.48f,1.39f,1.57f,.51f),
                    AspectBranch.Eclipse=>new Vector4(1.16f,.87f,.61f,-.61f),
                    AspectBranch.Daybreak=>new Vector4(1.39f,.46f,1.52f,-.18f),
                    _=>new Vector4(.59f,1.68f,.97f,.54f)
                };
                var shape=Vector4.Lerp(new Vector4(1,1,1,0),special,branch);
                float growth=scale*strength*(.11f+.89f*Ease(.94f-1.15f*strength,1.33f-.98f*strength,t));
                float h=growth*height*shape.x;
                float reach=growth*sweep*shape.y;
                float breadth=width*growth*shape.z;
                for(int hand=0;hand<sides;hand++)
                {
                    float sign=hand==0?1:-1;
                    float meridian=sign*(angle+(armored?.53f:0)+.13f*shape.w);
                    if(leaf && art.Path==AspectBranch.Orchard)
                        meridian=Lerp(meridian,sign*(brush?.36f+v*2.69f:1.56f+1.35f*bell),branch);
                    float root=Clamp(t-.026f*hand,.07f,.965f);
                    if(leaf && brush && art.Path==AspectBranch.Orchard)
                        root=Lerp(root,.64f+.23f*v,branch);
                    var anchor=TailSurface(root,meridian);
                    var axis=(path(root+.007f)-path(root-.007f)).normalized;
                    var top=Vector3.Cross(axis,Vector3.right).normalized;
                    var normal=top*Cos(meridian)+Vector3.Cross(top,axis)*Sin(meridian);
                    var across=Vector3.Cross(axis,normal).normalized;
                    float radius=Vector3.Distance(anchor,path(root));
                    float buried=Min(.092f,radius*.46f);
                    float bank=(leaf?.094f:brush?.21f:.47f)*sign;
                    float bias=hand==0?1:.78f+.21f*bell;
                    float open=family==Aspect.Moon?1.34f:family==Aspect.Fire?1.05f:.54f;
                    int first=mesh.Count;
                    Vector3 Stem(float u)
                    {
                        float bow=Sin(PI*u), tip=u*u;
                        float outwards=u,behind=u,turn=0;
                        switch(family)
                        {
                            case Aspect.Fire:
                                outwards+=.176f*Sin(6.28f*u)*u;
                                behind=tip+.153f*Sin(PI*2*u)*u;
                                turn=.23f*Sin(PI*2*u);
                                break;
                            case Aspect.Frost:
                                behind=.66f*u+.34f*tip;
                                break;
                            case Aspect.Bloom:
                                outwards+=.24f*bow;
                                behind=u;
                                turn=.21f*bow;
                                break;
                            case Aspect.Storm:
                                outwards+=.43f*Sin(PI*2*u)*u;
                                turn=.54f*Sin(4*u);
                                break;
                            case Aspect.Moon:
                                outwards=.87f*Sin(PI*u)+.46f*u;
                                turn=Sin(u*4.8f)*.42f;
                                break;
                        }
                        switch(art.Path)
                        {
                            case AspectBranch.Phoenix:outwards+=.36f*tip*branch;break;
                            case AspectBranch.Caldera:behind=Lerp(behind,u,branch);break;
                            case AspectBranch.Snowfall:outwards+=branch*(.28f*bow-.34f*tip);break;
                            case AspectBranch.Orchard:
                                turn+=branch*.31f*tip;
                                outwards+=branch*(.37f*tip-.42f*bow);
                                behind+=branch*.44f*bow;
                                break;
                            case AspectBranch.Briar:behind=Lerp(behind,u*1.33f,branch);break;
                            case AspectBranch.Tempest:turn+=branch*.69f*Sin(7*u);break;
                            case AspectBranch.Lightning:outwards=Lerp(outwards,u+.59f*(PingPong(2.93f*u,1)-.5f)*u,branch);break;
                            case AspectBranch.Aurora:outwards+=branch*.47f*Sin(7.3f*u)*u;break;
                            case AspectBranch.Eclipse:behind-=branch*.63f*tip*tip;outwards+=branch*.48f*tip*tip;break;
                            case AspectBranch.Starfall:outwards-=branch*.71f*tip;break;
                        }
                        // Tips may overhang; the buried portion of each root
                        // remains on the same two skin weights as its socket.
                        return anchor+normal*(bias*h*outwards-buried*(1-u))+
                            axis*(reach*behind)+across*(h*(turn*sign+bank+shape.w)*u);
                    }
                    Vector2 Section(float u)
                    {
                        float soft=Max(0,Sin(PI*u));
                        float outline=family switch {
                            Aspect.Fire=>Pow(1-u,.77f)*(.83f+.72f*soft),
                            Aspect.Frost=>Min(.82f+.53f*u,(1-u)*1.68f),
                            Aspect.Bloom=>Pow(soft,.65f)*(1.19f-.34f*u),
                            Aspect.Storm=>Pow(1-u,.78f)*(.64f+1.09f*soft),
                            Aspect.Moon=>Pow(soft,.72f),
                            _=>Min(.58f+.76f*u,(1-u)*2.8f)
                        };
                        float final=art.Path switch {
                            AspectBranch.Glacier or AspectBranch.Caldera=>Min(.97f+.26f*u,(1-u)*3.61f),
                            AspectBranch.Orchard or AspectBranch.Snowfall or AspectBranch.Daybreak=>Pow(soft,.49f)*(.86f+.5f*u),
                            AspectBranch.Briar or AspectBranch.Eclipse or AspectBranch.Lightning=>1-u,
                            _=>outline
                        };
                        float w=breadth*Lerp(outline,final,branch);
                        // Widen the mantle at its socket so it lies flush.
                        if(family is Aspect.Frost or Aspect.Bloom)w+=breadth*.43f*(1-u)*(1-u);
                        return new Vector2(w,w*thin);
                    }
                    Color Pigment(float u,float a)
                    {
                        float ridge=Pow(Abs(Sin(a)),9);
                        float stopColor=.189f+.47f*u+.149f*ridge+.13f*bell;
                        var natural=Mix(Colors.Base,Colors.Accent,u*.68f);
                        return Mix(natural,art.Paint(stopColor),.09f+.91f*strength);
                    }
                    float joint=Ease(0,.29f,root)*root;
                    float flex=family==Aspect.Frost?0:family==Aspect.Fire?.32f:.16f;
                    float to=Min(1,root+Min(.22f,Max(0,reach)*flex));
                    mesh.Tube(Stem,Section,_=>art.Body,u=>Chain(tail,Lerp(joint,to,u*u)),
                        Finish.Enamel,24,family==Aspect.Frost?6:12,
                        Vector3.Slerp(across,axis,open*.41f),0,Pigment);
                    if(art.Path==AspectBranch.Aurora)
                        PolarLine(first+3,24,12,2.4f*j+hand*PI,brush?.106f:.064f);
                    // Fitted armor already owns its scale rows. Keep the
                    // projecting blades separate from those scute sockets.
                    DetailRange(first,family==Aspect.Frost && !armored?Detail.TailScale:Detail.TailBlade,
                        v+.05f*hand,flex*growth*.119f,0,1);
                    Bud(kind,first,anchor);
                }
            }
        }

        // Degrees per link, with delayed force along the flexible lengths.
        // Balance and an active lash are inherited from AnimateTail.
        void PoseSpine(float time,float travel,float u,ref float pitch,ref float wag,ref float roll)
        {
            var art=tailArt;
            bool spade=Has(Trait.SpadeTail), whip=Has(Trait.TaperTail);
            float sweep=spade?.92f:whip?1.24f:.84f;
            float flex=(.18f+.82f*u)*sweep*(1-.22f*travel);
            if(Has(Branch.PaddleTail) || Has(Branch.ClubTail) || Has(Branch.SpearTail) ||
                Has(Branch.Stinger) || Has(Branch.Rattle))flex*=.39f;
            float pace=time*(spade?1.06f:whip?1.23f:.93f);
            float phase=u*(spade?3.1f:whip?6.47f:3.46f);
            float branch=art.At(u);
            float strength=art.Strength;
            float drift=pace*1.19f-phase;
            float stroke=pace*3.71f-phase;
            float burst=Pow(Max(0,Sin(pace*2.11f-u)),6);
            float hook=Ease(.52f,1,u);
            float crest=Sin(drift);
            // Rise, yaw, bank. The spade presents its broad cutting plane
            // to the viewer as it banks. A whip rolls through the tip.
            Vector3 movement=art.Family switch {
                Aspect.Fire=>new Vector3(4.9f*Sin(stroke)+1.8f*Sin(2*stroke),2.9f*Cos(stroke),3.7f*Sin(stroke*.71f)),
                Aspect.Frost=>new Vector3(.59f*Cos(drift*.53f),1.68f*Sin(time*1.16f),-1.21f*crest),
                Aspect.Bloom=>new Vector3(-3.7f*crest,2.37f*Cos(drift),2.73f*Sin(drift+.57f)),
                Aspect.Storm=>new Vector3(4.26f*Sin(stroke),6.4f*Cos(stroke*1.13f),8.13f*Sin(stroke)),
                Aspect.Moon=>new Vector3(4.8f*crest,5.63f*Cos(drift),-4.59f*Sin(drift-.87f)),
                _=>new Vector3(3.1f*Sin(pace*1.64f-u),1.48f*Cos(drift),4.82f*Sin(1.69f*pace-u))
            };
            float snap=Sin(8.6f*pace-1.34f*phase);
            float coil=Pow(Max(0,Cos(pace*1.26f-u*1.59f)),4);
            var specialized=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(-8.21f*burst+2.75f*Cos(stroke),3.15f*Sin(stroke),5*Cos(stroke)),
                AspectBranch.Caldera=>new Vector3(2.6f*Sin(drift*.57f),1.24f*Sin(drift),.73f*Cos(stroke*.37f)),
                AspectBranch.Glacier=>new Vector3(.49f*Sin(pace),.72f*Cos(pace),.6f*Sin(pace)),
                AspectBranch.Snowfall=>new Vector3(3.41f*Sin(drift*.76f),3.56f*Sin(drift-.7f),1.67f*Cos(drift)),
                AspectBranch.Orchard=>new Vector3(4.37f*Cos(drift*.76f),2.3f*crest,5.2f*Sin(drift*.95f)),
                AspectBranch.Briar=>new Vector3(-6*coil*hook,3.38f*Sin(drift)+2.4f*burst,2.1f*Cos(drift)),
                AspectBranch.Tempest=>new Vector3(6*Cos(stroke),6.67f*Sin(stroke),9.2f*Sin(stroke+.72f)),
                AspectBranch.Lightning=>new Vector3(2.1f*Cos(stroke)+7.14f*burst*snap,7.8f*burst-2.2f*crest,5.14f*burst),
                AspectBranch.Aurora=>new Vector3(5.88f*Sin(drift*1.71f),5.37f*Cos(drift*1.61f),6*crest),
                AspectBranch.Eclipse=>new Vector3(-9.71f*coil*hook+4*crest,7.2f*Cos(drift*.79f),3.7f*Sin(drift)),
                AspectBranch.Daybreak=>new Vector3(-5.3f*coil+2.36f*crest,2.67f*Sin(drift),5.23f*Cos(pace*1.1f)),
                _=>new Vector3(4*Cos(drift),3.42f*Sin(drift*.87f),-2.75f*crest)
            };
            movement=Vector3.Lerp(movement,specialized,branch);
            // The strike originates at the wrist of a spade. On the whip
            // the same impulse runs down to the point and springs back.
            if(spade)
            {
                float wrist=Sin(PI*Ease(.19f,1,u))*(1-.36f*branch);
                movement+=wrist*(art.Family switch {
                    Aspect.Fire=>new Vector3(-7*burst,3*Sin(stroke),7*burst),
                    Aspect.Frost=>new Vector3(0,0,4*Cos(pace*.57f)),
                    Aspect.Bloom=>new Vector3(-3*coil,0,9*crest),
                    Aspect.Storm=>new Vector3(3*snap,11*burst,-9*snap),
                    Aspect.Moon=>new Vector3(-6*coil,4*crest,-6*Cos(drift)),
                    _=>new Vector3(-4*burst,0,12*Sin(1.46f*pace))
                });
            }
            else if(whip)
            {
                if(art.Family==Aspect.Bloom)movement.x+=6*Cos(pace*1.47f-1.84f*u)*Ease(.24f,.6f,u);
                if(art.Family==Aspect.Storm)movement.y+=9*burst*snap*hook;
                if(art.Family==Aspect.Fire)movement.x-=6*burst*Sin(stroke)*hook;
            }
            float fixedness=art.Family==Aspect.Frost?Lerp(.68f,art.Path==AspectBranch.Glacier?.93f:.34f,branch):
                art.Path==AspectBranch.Caldera?.52f*branch:.14f;
            wag=wag*(1-fixedness*strength)+flex*strength*movement.y;
            pitch=pitch*(1-.8f*fixedness*strength)+flex*strength*movement.x*(Has(Trait.Sinuous)?.21f:1);
            roll+=strength*flex*movement.z*(spade?1.44f:whip?.54f:.92f);
        }
    }
}
