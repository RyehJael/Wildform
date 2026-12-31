using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The two faces of the wing share a continuous gradient. Move the
        // bright band from the outer primaries to the shoulder as it matures.
        // Negative rows are the small scapulars and leading-edge coverts.
        void Pinion(WingArt art,FoldedWing folded,int j,int row,float u,float width,float scale,
            Vector3 across,Func<float,Vector3> shaft,Func<float,Skin> skin,Func<float,Color> natural)
        {
            bool cap=row<0,primary=row==0;
            var path=art.Path;
            var family=art.Family;
            float branch=path==AspectBranch.None?0:art.Power;
            float power=branch>0?1:art.Power;
            float reach=primary?Ease(.037f,.68f,u):cap?.08f:.29f/(row+.3f);
            float phase=j*2.39996f+.67f*row;
            float ripple=Sin(phase);
            float hand=Ease(.34f,.91f,u);
            float crown=Sin(PI*u);
            float alternate=(j&1)==0?1:.16f;
            float snow=path==AspectBranch.Snowfall?branch:0;
            // Frost parts the primary tips. As the ice advances towards the
            // wrist the vane narrows around each quill, exposing its barbs.
            float lace=Ease(.12f,1,snow);
            float iceLength=cap?.94f-.78f*u:primary?.42f+.58f*alternate:.55f-.23f*u;
            float gain=power*(.23f+.77f*reach);
            // An animal without legs must still be able to draw the fan
            // over its belly in the final downstroke before landing.
            float drop=HasLegs?1:.37f;
            float rank=power*1.62f-.17f*(cap?3:row)+.35f*u;
            float raked=family switch {
                Aspect.Fire=>.41f+.24f*ripple,
                Aspect.Frost=>.51f+.35f*alternate,
                Aspect.Bloom=>.38f*crown,
                Aspect.Storm=>.48f+.13f*ripple,
                Aspect.Moon=>.72f*crown+.11f,
                _=>.28f+.74f*alternate
            };
            float cut=path switch {
                AspectBranch.Phoenix=>.84f+alternate*.72f+.28f*ripple,
                AspectBranch.Caldera=>.19f+.22f*ripple,
                AspectBranch.Glacier=>.32f+alternate*.79f+.35f*crown,
                AspectBranch.Snowfall=>.38f+.53f*crown+.24f*alternate,
                AspectBranch.Orchard=>.55f*crown+.12f*alternate,
                AspectBranch.Briar=>.37f+.38f*alternate,
                AspectBranch.Tempest=>.54f+.61f*hand,
                AspectBranch.Lightning=>.34f+.61f*alternate,
                AspectBranch.Aurora=>1.14f*crown+.81f,
                AspectBranch.Eclipse=>.58f+.32f*ripple+.36f*hand,
                AspectBranch.Daybreak=>.74f+.39f*alternate+.21f*crown,
                AspectBranch.Starfall=>.53f+.66f*alternate+.22f*ripple,
                _=>raked
            };
            float parentSpan=power*reach*raked;
            float span=reach*cut;
            // Inherit the mature parent's narrow, parted edge as a pair
            // of raised creases in the vane. The long leading barb carries
            // its original reach until the new shape sweeps through it.
            float remnant=branch>0?1-Ease(.11f,.72f,branch):0;
            float extension=primary?remnant*hand*(.83f+.21f*ripple)*drop*
                (family==Aspect.Fire?.22f:.12f)*(parentSpan+.82f):0;
            float slope=path switch {
                AspectBranch.Orchard=>.94f-.083f*Cos(12*u),
                AspectBranch.Briar=>.71f+.29f*alternate,
                AspectBranch.Glacier=>.74f+.26f*alternate,
                AspectBranch.Snowfall=>.99f-.032f*crown,
                AspectBranch.Eclipse=>.86f+.137f*ripple,
                AspectBranch.Phoenix=>.91f+.104f*Sin(14*u),
                AspectBranch.Tempest=>.88f+.112f*Cos(16*u),
                AspectBranch.Aurora=>.93f+.077f*Sin(8*u),
                AspectBranch.Lightning=>.74f+.214f*alternate,
                AspectBranch.Daybreak=>.961f-.067f*Sin(15*u),
                AspectBranch.Starfall=>.82f+.18f*alternate,
                _=>.76f+.225f*Clamp01(span)
            };
            float parentFold=.76f+.225f*Clamp01(parentSpan);
            float foldEnd=Lerp(1,Lerp(parentFold,Clamp01(slope),branch),power*(primary?1:cap?.44f:.71f));
            float shaftWidth=scale*(cap?.067f:.047f);
            // The normal of the transported frame reverses across the
            // mirror plane. Keep relief on the same face on both sides.
            int face=folded.Side;
            var direction=(shaft(1)-shaft(.85f)).normalized;
            var wide=across.normalized;
            Vector3 center=default,normal=default;
            Skin weight=default;
            float turn=0,loft=0,station=0,change=0;

            // Use a transported frame along the actual curved bone. Compress
            // the additional length down the flank in the resting pose. Every
            // secondary barb records the same local frame as its parent.
            void Frame(float t)
            {
                float f=Min(1,t);
                change=art.At(f);
                // Let the upper half of the vane change first. At rank
                // three the narrow creases have almost completely filled.
                float edge=Ease(.49f,.96f,f);
                float outline=change*(1-.64f*remnant*edge);
                float tip=t*f;
                float bow=Sin(PI*t);
                var axis=(shaft(Min(1,f+.005f))-shaft(Max(0,f-.005f))).normalized;
                if(axis.sqrMagnitude<.01f)axis=direction;
                wide=Vector3.ProjectOnPlane(wide,axis);
                if(wide.sqrMagnitude<.0001f)
                    wide=Vector3.Cross(axis,Abs(axis.y)>.8f?Vector3.forward:Vector3.up);
                wide.Normalize();
                normal=Vector3.Cross(axis,wide);
                weight=skin(f);
                float wave=Sin(8*t+phase);
                float bend=family switch {
                    Aspect.Fire=>.46f*wave,
                    Aspect.Frost=>-.31f,
                    Aspect.Bloom=>.71f*bow,
                    Aspect.Storm=>-.88f+.22f*Sin(11*t),
                    Aspect.Moon=>.92f*bow,
                    _=>.31f*alternate
                };
                float hook=path switch {
                    AspectBranch.Phoenix=>1.17f*Sin(8*t+u*PI)+.42f*ripple,
                    AspectBranch.Caldera=>.31f*ripple,
                    AspectBranch.Glacier=>.68f*alternate-.37f,
                    AspectBranch.Snowfall=>.28f*wave*bow,
                    AspectBranch.Orchard=>1.19f*bow,
                    AspectBranch.Briar=>1.17f*Sin(5.72f*t+.33f*ripple),
                    AspectBranch.Tempest=>-1.55f*Cos(t*PI*.91f),
                    AspectBranch.Lightning=>.27f*ripple+.52f*Asin(Sin(18.2f*t+phase*.087f)),
                    AspectBranch.Aurora=>.91f*Sin(6*t+3*u),
                    AspectBranch.Eclipse=>1.44f*Sin(8*t+phase),
                    AspectBranch.Daybreak=>.69f*Sin(5*t+2*u),
                    AspectBranch.Starfall=>-.83f*bow,
                    _=>bend
                };
                float arc=tip+.49f*bow*Clamp01(t);
                turn=Lerp(gain*tip*bend,gain*arc*hook,outline);
                float curl=family switch {
                    Aspect.Fire=>.31f*wave+.33f,Aspect.Moon=>.49f*bow,
                    Aspect.Storm=>.39f*Sin(7*t+4*u),Aspect.Bloom=>.28f*bow,
                    _=>.16f*alternate
                };
                float lifted=path switch {
                    AspectBranch.Phoenix=>.27f+.39f*Sin(t*7+u*PI),
                    AspectBranch.Aurora=>.42f*Sin(6*t+6*u),
                    AspectBranch.Eclipse=>.21f*Sin(7*t+phase)-drop*.49f*t,
                    AspectBranch.Starfall=>.12f*alternate-drop*.61f*t,
                    AspectBranch.Glacier=>.24f*alternate,
                    AspectBranch.Caldera=>.16f*ripple,
                    AspectBranch.Orchard=>.38f*bow-.13f,
                    AspectBranch.Briar=>.13f+.31f*Sin(4*t+phase),
                    AspectBranch.Snowfall=>.26f*bow,
                    AspectBranch.Daybreak=>.17f+.27f*bow,
                    AspectBranch.Tempest=>.41f*Cos(7*t+5*u),
                    AspectBranch.Lightning=>.133f*Asin(Sin(12*t+phase)),
                    _=>curl
                };
                loft=face*Lerp(gain*tip*curl,gain*arc*lifted,outline);
                center=shaft(f)+direction*scale*(Lerp(parentSpan,span,outline)*tip+(t-f)*.82f+extension*edge*tip)+
                    wide*(turn*width)+normal*(loft*scale);
                station=Lerp(0,foldEnd,f)+Max(0,t-1)*(1-foldEnd);
            }
            bool secondary=false;
            void Point(float x,float y,float uv,float depth,float t,Color color)
            {
                mesh.Point(center+wide*(x*width)+normal*(y*shaftWidth),color,weight,
                    Finish.Feather,uv,depth,t);
                float tuck=secondary?.52f:1;
                float fan=primary?power*station*station:0;
                float splay=path switch {
                    AspectBranch.Glacier=>.69f*alternate,AspectBranch.Orchard=>-.6f*crown,
                    AspectBranch.Briar=>.68f*ripple,AspectBranch.Eclipse=>.98f*Sin(11*u),
                    AspectBranch.Aurora=>.71f*Sin(7*u),AspectBranch.Tempest=>-.74f*hand,
                    AspectBranch.Starfall=>.73f*alternate,AspectBranch.Phoenix=>.76f*Sin(15*u),
                    AspectBranch.Lightning=>.78f*alternate,AspectBranch.Daybreak=>.56f*crown,_=>0
                };
                folded.Record(tuck*x+.64f*turn+change*splay*fan,tuck*(y+1.24f*loft),station);
            }

            // Sculpt one connected vane. A change in width, cross-section or
            // pitch must affect the same vertex in the open and folded wing.
            // Short rows carry a compressed version of the primary pattern.
            void Sculpt(float t,float x,float y,float sectionWidth,float amount,ref float offset,ref float depth,ref Color color)
            {
                float e=Abs(x);
                float spine=1-Ease(.02f,.38f,e);
                float rim=Ease(.66f,.995f,e);
                float ridge=Sign(y)*(1-e);
                float section=y;
                float spread=1;
                float roll=0;
                float cup=0;
                float value;
                float bar=t-.056f*Sin(u*PI*2+row*.51f);
                float Line(float v,float w)=>1-Ease(.06f*w,w,Abs(v));
                switch(path)
                {
                    case AspectBranch.Phoenix:
                    {
                        // Updrafts push the two sides of the quill out of
                        // phase. The gold flame is the keel of the vane.
                        float flick=Sin(12*t-7*u+.66f*ripple);
                        roll=.91f*flick;
                        cup=.56f*Sin(8*t+4*u);
                        spread=1+.34f*flick*x;
                        float tongue=Line(x+.32f*flick,.23f+.38f*(1-t));
                        value=.1f+.67f*t+.29f*tongue+.16f*Sin(10*bar-3*e)+.093f*ripple;
                        value+=.24f*Line(bar-.79f+.153f*e,.075f);
                        break;
                    }
                    case AspectBranch.Caldera:
                    {
                        // A pair of inclined black facets with orange showing
                        // through the fault along and across the shaft.
                        section=1.72f*ridge+.32f*y;
                        float fault=.057f*Asin(Sin(15*t+phase));
                        roll=alternate-.4f;
                        cup=-.55f;
                        spread=1+.17f*x*Sign(ripple);
                        float split=Line(bar-.67f+fault+.14f*x,.082f);
                        float seam=Line(x-.13f*Sin(t*8),.29f)*Ease(.12f,.39f,t);
                        value=.101f+.112f*t+.09f*x+.07f*ripple+.17f*rim;
                        value+=Max(.67f*split,.54f*seam)+.33f*Ease(.91f,.99f,t);
                        break;
                    }
                    case AspectBranch.Glacier:
                    {
                        // A chisel cut through each overlapping prism. The
                        // darker facet continues from the root to the bevel.
                        section=2.41f*ridge+.19f*y;
                        roll=.92f;
                        cup=-.37f;
                        spread=1-.51f*Ease(.62f,.97f,t)*x;
                        float bevel=Ease(.69f,.86f,t+.127f*x);
                        value=.16f+.32f*t+.34f*bevel+.25f*x+.21f*spine;
                        value+=.27f*rim-.16f*Line(x+.47f,.27f)+.07f*ripple;
                        break;
                    }
                    case AspectBranch.Snowfall:
                    {
                        float drift=Sin(23*t+phase+1.8f*x);
                        cup=.87f;
                        section=y*(1.86f-.65f*t);
                        roll=.32f*drift;
                        spread=1+.102f*drift*e;
                        float powder=Ease(.5f,.79f,bar+.08f*e);
                        value=.145f+.34f*t+.301f*powder+.075f*drift+.16f*rim;
                        value+=.213f*Line(bar+.143f*e-.57f,.097f);
                        break;
                    }
                    case AspectBranch.Orchard:
                    {
                        // Each cupped petal has a deep throat, translucent
                        // margins and a soft fold where its two halves meet.
                        cup=-1.59f;
                        roll=.74f*Sin(13*u+row);
                        section=y*(1-.48f*t);
                        spread=1+.093f*Sin(11*t+3*x);
                        value=.066f+.53f*t+.081f*ripple+.16f*e+.092f*rim;
                        value+=.28f*Line(t-.33f+.21f*e,.134f)-.116f*spine;
                        break;
                    }
                    case AspectBranch.Briar:
                    {
                        // A saw-toothed edge grows out of ridged bark. The
                        // thorns point back toward the shoulder on one side.
                        float thorn=Pow(Max(0,Sin(23*t+phase+2.6f*x)),5)*e;
                        spread=1+.92f*thorn;
                        roll=.52f*Sin(11*t+phase);
                        cup=-.43f+1.08f*thorn;
                        section=1.16f*y+.82f*ridge;
                        float bark=Sin(16*x+3*Sin(6*t+phase));
                        value=.115f+.281f*t+.094f*bark+.24f*spine+.114f*rim+.442f*thorn;
                        break;
                    }
                    case AspectBranch.Tempest:
                    {
                        // The pale edge of one curl leads into the next.
                        float swirl=Sin(6.7f*t+3.71f*u);
                        spread=1-.25f*x*swirl;
                        roll=1.34f*swirl;
                        cup=.88f;
                        float gust=Line(bar-.52f+.18f*x-.18f*Sin(6*u),.14f);
                        value=.104f+.37f*t+.091f*ripple+.166f*x+.31f*gust+.31f*rim;
                        break;
                    }
                    case AspectBranch.Lightning:
                    {
                        section=1.64f*ridge+.17f*y;
                        float jag=.637f*Asin(Sin(18.2f*t+phase*.087f));
                        spread=1-.31f*jag*x;
                        roll=.89f*jag;
                        float arc=Line(x-.47f*jag,.33f);
                        float fork=Line(bar-.69f+.26f*e-.08f*jag,.079f);
                        value=.184f+.24f*t+.16f*rim+.57f*Max(arc,fork)+.176f*e*jag;
                        break;
                    }
                    case AspectBranch.Aurora:
                    {
                        float fold=Sin(8*t-12*u);
                        roll=1.57f*fold;
                        spread=1+.19f*x*fold;
                        cup=-.94f;
                        section=.72f*y;
                        float curtain=Sin(8*bar-5*u+1.19f*x);
                        value=.421f+.201f*t+.232f*curtain+.184f*rim+.092f*spine;
                        break;
                    }
                    case AspectBranch.Eclipse:
                    {
                        // Rounded, concave pools of near-black open out into
                        // thin, tapering fingers edged in amethyst.
                        float twist=Sin(7.6f*t+phase);
                        section=(1.6f+.74f*t)*y;
                        roll=1.27f*twist;
                        cup=-.7f;
                        value=.092f+.109f*t+.092f*twist+.061f*spine;
                        value+=.54f*rim+.207f*e+.38f*Line(t-.79f+.257f*e,.081f);
                        break;
                    }
                    case AspectBranch.Daybreak:
                    {
                        roll=.83f*Sin(PI*u);
                        cup=.69f;
                        section=.62f*y+.56f*ridge;
                        // Rose at the root and a thin, continuous horizon
                        // of pale gold across the spread vanes.
                        float dawn=Line(bar-.54f-.107f*crown+.043f*x,.098f);
                        value=.128f+.64f*t+.061f*ripple+.253f*spine+.14f*x+.37f*dawn;
                        break;
                    }
                    default: // Starfall
                    {
                        // A narrow line of light pools into the rounded end.
                        float pool=Ease(.61f,.94f,t);
                        section=(.92f+.67f*pool)*y;
                        roll=.53f*Sin(5*t+u);
                        cup=.33f;
                        spread=1+.11f*x;
                        value=.13f+.178f*t+.438f*pool+.16f*rim+.36f*spine;
                        value+=.31f*Line(bar-.74f+.12f*e,.061f);
                        break;
                    }
                }
                float surface=section+face*(cup*x*x+roll*x);
                depth=Lerp(depth,sectionWidth*surface,amount);
                offset*=Lerp(1,spread,amount);
                var tint=art.Paint(value);
                if(path==AspectBranch.Orchard)
                {
                    // Blush travels down the petal behind a band of cream.
                    // Mixing complementary pigments across the entire vane
                    // would turn its center brown before pink could emerge.
                    float blush=t+.047f*x+.036f*ripple+.052f*e;
                    float front=.993f-.734f*branch;
                    var leaf=Mix(Hex(0x183d2b),Hex(0xa9c348),value);
                    var rose=Mix(Hex(0x812645),Hex(0xf56882),value*1.73f);
                    rose=Mix(rose,Hex(0xffdbb2),Ease(.51f,1.06f,value));
                    var calyx=Mix(leaf,Hex(0xffe89a),Ease(front-.25f,front,blush));
                    color=Mix(calyx,rose,Ease(front-.067f,front+.167f,blush));
                    return;
                }
                color=Mix(color,tint,amount);
            }

            int first=mesh.Count;
            int sides=primary?16:cap?8:12;
            int rings=primary?28:cap?10:17;
            if(branch>0)
            {
                // The cuts run right through the feather. Sample enough of
                // the contour to turn cleanly around a hooked or lobed edge.
                rings=primary?36:cap?12:20;
                if(path is AspectBranch.Briar or AspectBranch.Lightning)rings+=primary?7:3;
            }
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                Frame(t*Lerp(1,iceLength,lace));
                float bell=Max(.00001f,Sin(PI*t));
                float round=Pow(bell,cap?.45f:.41f)*(1-(primary?.39f*hand:.14f)*t*t);
                float longEdge=Pow(bell,.64f)*(1.28f-.73f*t);
                float bevel=Min(.31f+t,3.06f*(1-t))*Ease(0,.14f,t);
                float form=family switch {
                    Aspect.Fire=>longEdge*(1.15f+.13f*Sin(14*t+phase)),
                    Aspect.Frost=>bevel,
                    Aspect.Bloom=>Pow(bell,.57f)*(1.19f+.13f*t),
                    Aspect.Storm=>longEdge,
                    Aspect.Moon=>round*(1.11f-.24f*t),
                    _=>.65f*bevel+.53f*longEdge
                };
                float profile=path switch {
                    AspectBranch.Phoenix=>Pow(bell,.72f)*(1.49f-.69f*t+.20f*Sin(14*t+phase)),
                    AspectBranch.Caldera=>Min(.77f+.74f*t,6.72f*(1-t))*Ease(0,.16f,t),
                    AspectBranch.Glacier=>Min(.9f+.72f*t,(1-t)*4.72f)*Ease(0,.16f,t),
                    AspectBranch.Snowfall=>Pow(bell,.34f)*(1.18f+.096f*Cos(20*t)),
                    AspectBranch.Orchard=>Pow(bell,.39f)*(.85f+1.12f*t),
                    AspectBranch.Briar=>longEdge*(.94f+.14f*Sin(17*t+phase)),
                    AspectBranch.Tempest=>round*(1.32f-.61f*t),
                    AspectBranch.Lightning=>Min(.47f+.84f*t,3.4f*(1-t))*Ease(0,.16f,t),
                    AspectBranch.Aurora=>Pow(bell,.48f)*(1.17f-.21f*Sin(7*t+4*u)),
                    AspectBranch.Eclipse=>Pow(bell,.78f)*(1.52f-1.19f*t+.13f*Sin(14*t+phase)),
                    AspectBranch.Daybreak=>longEdge*(1.02f+.29f*t),
                    AspectBranch.Starfall=>longEdge*(1.15f-.58f*t)+.54f*Exp(-Pow((t-.843f)*9,2))*Ease(1,.88f,t),
                    _=>form
                };
                float blade=Lerp(Lerp(round,form,power*(cap?.84f:1)),profile,
                    change*(1-.74f*remnant*Ease(.48f,.89f,t)));
                if(primary)blade*=1+.19f*hand*power;
                float fill=Ease(.84f,1.48f,rank+.62f*t);
                float band=cap?.73f+.09f*Sin(5*u):.69f+.16f*crown-.042f*row;
                float keel=1-Ease(.012f,.113f,Abs(t-band));
                float shade=.129f+.57f*t+.065f*ripple+.077f*Sin(t*8+3*u);
                float luster=cap?.23f:.28f;
                Color baseTint=natural(t);
                int ring=mesh.Count;
                for(int k=0;k<sides;k++)
                {
                    float angle=2*PI*k/sides;
                    float x=Cos(angle),y=Sin(angle),edge=Abs(x);
                    float cutback=Ease(.73f,1,edge)*Ease(.34f,.79f,t);
                    float split=.156f*Max(0,Sin(t*29+phase+2*x));
                    float widthAt=blade*(1-power*cutback*split*(1-change));
                    float fold=family==Aspect.Bloom?-.62f:.28f;
                    float depth=widthAt*(y+face*fold*edge*edge*power);
                    float ridge=1-Ease(.04f,.32f,edge);
                    float stop=shade+luster*keel*edge+.16f*ridge-.14f*x*x;
                    stop+=Ease(.89f,1,edge)*.16f;
                    // An arched secondary bar reads as a single inlaid band
                    // across adjacent overlapping vanes, even at the wrist.
                    float arc=t+.116f*edge*edge-.078f*Sin(6*u+row*.72f);
                    float inset=1-Ease(.004f,.078f,Abs(arc-.645f));
                    float border=1-Ease(.017f,.128f,Abs(arc-.51f));
                    stop+=power*(inset*.24f-border*.23f);
                    float offset=x*widthAt;
                    var color=art.Paint(stop);
                    if(branch>0)Sculpt(t,x,y,widthAt,change,ref offset,ref depth,ref color);
                    if(remnant>0 && (primary || row==1))
                    {
                        float lap=Ease(.43f,.9f,t)*Ease(1,.913f,t);
                        float crease=remnant*lap*Ease(.67f,.965f,edge);
                        offset+=.29f*x*crease;
                        depth+=face*crease*.68f;
                        color=Mix(color,art.Light,crease*.61f);
                    }
                    if(snow>0)
                    {
                        float freeze=Ease(.06f,.95f,snow+.26f*(t-.5f)*(1-snow));
                        float down=cap?1-Ease(.04f,.61f,u):0;
                        float needle=(primary?.11f:.078f)*(1-.93f*t);
                        float taper=needle+(.59f*down+.24f*(1-Ease(.01f,.35f,t)))*round;
                        offset=Lerp(offset,taper*x,freeze);
                        depth=Lerp(depth,taper*y*2.36f,freeze);
                        color=Mix(color,art.Paint(.59f+.34f*t+.09f*y),freeze);
                    }
                    Point(offset,depth,.5f+.5f*x,y,t,Mix(baseTint,color,Lerp(fill,1,change)));
                }
                if(i>0)mesh.Band(ring-sides,sides);
            }
            // Motion belongs to the vane itself, with a fixed quill root.
            float flex=path switch {
                AspectBranch.Phoenix=>.192f,AspectBranch.Eclipse=>.228f*drop,
                AspectBranch.Aurora=>.217f,AspectBranch.Tempest=>.133f,
                AspectBranch.Starfall=>.074f*drop,AspectBranch.Snowfall=>.047f,
                _=>0
            };
            DetailRange(first,Detail.Quill,u,scale*branch*reach*flex);

            // Build the two orders of ice branches on the pinion itself.
            // Evaluate the shaft, weights and folding coordinates at every
            // station so a fork follows its parent through the entire beat.
            if(snow>0 && primary && (j&1)==0)
            {
                int frostStart=mesh.Count;
                int pairs=art.Step+2;
                for(int twig=0;twig<2*pairs;twig++)
                {
                    float sign=(twig&1)==0?1:-1;
                    float seed=phase+twig*2.4f;
                    float start=Lerp(.81f,.15f,(twig+.5f)/(pairs*2));
                    float size=snow*(.86f+.14f*Sin(seed))*(1-.31f*start);
                    float stem=.27f*size;
                    float widthAtTip=sign*(1.55f+.32f*Cos(seed))*size;
                    Vector2 Sprig(float t)=>new(start+stem*t,widthAtTip*t*(1.72f-.72f*t));
                    void Needle(Vector2 a,Vector2 b,int steps,float radius,bool small)
                    {
                        wide=across.normalized;
                        for(int n=0;n<=steps;n++)
                        {
                            float q=n/(float)steps;
                            var p=small?Vector2.Lerp(a,b,q):Sprig(q);
                            Frame(p.x);
                            float r=radius*(1-.98f*q);
                            int ring=mesh.Count;
                            const int sidesPerTwig=5;
                            for(int k=0;k<sidesPerTwig;k++)
                            {
                                float theta=2*PI*k/sidesPerTwig;
                                float x=Cos(theta),y=Sin(theta);
                                Point(p.y+r*x,r*y*4.1f,.5f+.5f*x,y,q,
                                    art.Paint(.62f+.24f*q+.125f*y+(small?.08f:0)));
                            }
                            if(n>0)mesh.Band(ring-sidesPerTwig,sidesPerTwig);
                        }
                    }
                    Needle(default,default,6,.063f*size,false);
                    for(int bud=0;bud<art.Step-1;bud++)
                    {
                        float t=(bud+2)/6f;
                        var joint=Sprig(t);
                        var tip=Sprig(t+.21f);
                        tip.y+=sign*((bud&1)==0?.49f:-.46f)*size;
                        Needle(joint,tip,3,.034f*size,true);
                    }
                }
                DetailRange(frostStart,Detail.FlightLine,u,scale*branch*reach*flex);
            }

            // Only the unspecialized elements have loose barbs. The paths
            // translate them into a cut, fold or ridge of the vane above.
            if(branch>0 || cap || row>1 || art.Step<2 || u<.094f)return;
            secondary=true;
            bool flame=family==Aspect.Fire;
            bool translucent=flame || family==Aspect.Moon;
            int count=art.Step switch {
                2=>primary && j%3==0?1:0,
                3=>primary && (j%2==0 || u>.64f)?1:0,
                4=>primary?1:j%2,
                _=>primary?2:1
            };
            for(int barb=0;barb<count;barb++)
            {
                bool second=barb%2!=0;
                float sign=second?-1:1;
                float begin=second?.38f:.58f;
                float end=second?.92f:1;
                float fan=art.Power*(primary?.92f:.59f);
                float train=flame?.24f:.13f;
                end+=fan*hand*train*(second?.39f:1)*(.83f+.21f*ripple)*drop;
                float radius=.19f*fan*(second?.69f:1);
                float sway=translucent?.109f:0;
                int strand=mesh.Count;
                wide=across.normalized;
                const int segments=11;
                for(int n=0;n<=segments;n++)
                {
                    float q=n/(float)segments;
                    float t=Lerp(begin,end,q);
                    Frame(t);
                    float f=Max(0,Sin(PI*q));
                    float x=.66f*q+.43f*f;
                    float y=1.42f*f;
                    float size=radius*Pow(f,.71f);
                    var highlight=art.Paint(.76f+.23f*q);
                    int ring=mesh.Count;
                    const int rim=6;
                    for(int k=0;k<rim;k++)
                    {
                        float angle=k*(2*PI/rim);
                        float edge=Cos(angle),d=Sin(angle);
                        var color=Mix(highlight,art.Light,.36f*Abs(edge)*q);
                        Point(x*sign+size*edge,face*y+d*size*.92f,
                            .5f+.5f*edge,d,q,color);
                    }
                    if(n>0)mesh.Band(ring-rim,rim);
                }
                DetailRange(strand,translucent?Detail.FlightSilk:Detail.FlightLine,u,
                    sway*fan*scale);
            }
        }
    }
}
