using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Both adjacent sheets use this same finger. Its angle, bow and
        // thickness evolve with the skin, including along the folded wrist.
        static Vector3 WebFinger(Vector3 p,WingArt art,int side,float t,float radial,float scale,bool sail=false)
        {
            if(art.Path==AspectBranch.None)return p;
            float phase=radial*5;
            float bend=Sin(PI*t);
            float curl=Sin(PI*2*t);
            float sweep=radial*(.26f+.74f*radial);
            var span=new Vector3(side*.743f,.669f,0);
            var normal=new Vector3(-side*.669f,.743f,0);
            // The long fourth digit folds down beside the ankle. Shape
            // its bow and trailing sweep without lengthening its reach.
            var (reach,camber,back)=art.Path switch {
                AspectBranch.Phoenix=>(.234f,.11f*Sin(9*t+phase),.35f-.39f*bend),
                AspectBranch.Caldera=>(.072f,.14f*Abs(curl),-.178f*bend),
                AspectBranch.Glacier=>(.12f,.139f*Abs(curl),.148f-.32f*bend),
                AspectBranch.Snowfall=>(-.025f,.142f*bend,.29f*bend),
                AspectBranch.Orchard=>(.082f,.127f*Sin(5*t),-.035f+.238f*bend),
                AspectBranch.Briar=>(.147f,.101f*Sin(10*t+phase),.297f-.25f*t+.18f*curl),
                AspectBranch.Tempest=>(.15f,.198f*curl,.413f-.49f*bend),
                AspectBranch.Lightning=>(.153f,.127f*(2*Abs(curl)-1),.102f-.268f*Abs(curl)),
                AspectBranch.Aurora=>(.158f,.206f*Sin(8*t+phase),.364f-.224f*bend),
                AspectBranch.Eclipse=>(.174f,.154f*Sin(7*t+phase),.55f*bend+.241f*Cos(7*t)),
                AspectBranch.Daybreak=>(.24f,.086f*bend,.226f-.418f*bend),
                _=>(.13f,.088f*curl,.16f+.384f*t*t)
            };
            var motion=span*(sail?0:reach*t)+normal*camber+Vector3.forward*back;
            return p+scale*sweep*t*art.At(.52f*t+.48f*radial)*motion;
        }

        static float WebBoneWidth(WingArt art,float t)
        {
            float flute=art.Path switch {
                AspectBranch.Caldera=>1.24f+.26f*Abs(Cos(8*t)),
                AspectBranch.Glacier=>1.76f-.51f*Abs(Sin(7*t)),
                AspectBranch.Briar=>1.29f+.65f*Pow(Abs(Cos(11*t)),8),
                AspectBranch.Eclipse=>1.52f+.29f*Sin(8*t),
                AspectBranch.Orchard=>.94f+.3f*Sin(PI*t),
                AspectBranch.Snowfall or AspectBranch.Aurora=>.58f,
                _=>.79f
            };
            return Lerp(1,flute,art.At(t));
        }

        // A bat has separate gussets between its fingers. On a sail the
        // fourth digit carries one sheet, with folds running to the hem.
        // u crosses the bones, t travels from the leading arm to the hem.
        void Patagium(WingArt art,Func<float,float,Vector3> surface,Func<float,float,Skin> skin,
            Func<float,float,Color> leather,int panel,int side,float scale)
        {
            bool sail=panel==0;
            int bays=sail?7:1;
            var path=art.Path;
            var family=art.Family;
            float depth=Power(Trait.BatWings);
            var normal=new Vector3(-side*.669f,.743f,0);
            var span=new Vector3(side*.743f,.669f,0);
            float Station(float u)=>sail?u:1.2f-(panel+u)*.2f;
            float Allowance(float u)=>Ease(.035f,.35f,Station(u))*(sail?Ease(1,.84f,u):1);
            float Arch(float u)=>Abs(Sin(u*bays*PI));
            float Peak(float x)=>1-Abs(Repeat(x,1)*2-1);
            // The completed parent is the first surface of every path.
            float Spine(float t)
            {
                float bow=Sin(PI*t);
                float f=family switch {
                    Aspect.Fire=>.124f*Sin(9*t),
                    Aspect.Frost=>0,
                    Aspect.Bloom=>.087f*Sin(6*t),
                    Aspect.Storm=>.167f*Sin(7*t),
                    Aspect.Moon=>.14f*Cos(4*t),
                    _=>-.085f
                };
                return .5f+f*bow*depth;
            }

            // Keep every finger, the inner membrane along the torso and
            // the carpal edge pinned. All cuts take place *between* them.
            Vector3 Web(float u,float t)
            {
                var p=surface(u,t);
                if(u<=0 || u>=1 || t<=0)return p;
                float x=u*bays;
                float arch=Arch(u);
                float point=Peak(x);
                float saw=Peak(x*3);
                float arch3=Abs(Sin(x*3*PI));
                float radial=Station(u);
                float strut=Repeat(x,1)-Spine(t);
                float keel=1-Ease(.015f,.32f,Abs(strut));
                float inset=family switch {
                    Aspect.Fire=>.159f*arch-.177f*arch3+.086f*Sin(PI*x*4),
                    Aspect.Frost=>.139f*point-.189f*saw,
                    Aspect.Bloom=>.09f*arch-.179f*point+.033f*Peak(6*x),
                    Aspect.Storm=>.155f*arch-.157f*saw+.114f*Sin(2*PI*x),
                    Aspect.Moon=>arch*(.047f-.168f*Cos(14*radial)),
                    _=>.268f*arch-.407f*Pow(point,2)
                };
                float turn=family switch {
                    Aspect.Fire=>.078f*Sin(8*t+6*x),
                    Aspect.Storm=>.12f*Sin(5*t+6*x),
                    Aspect.Moon=>.092f*Cos(8*t+14*radial),
                    _=>.045f*Cos(6*x)
                };
                float flute=turn+.088f*keel;
                float shape=depth*Allowance(u);
                float lift=scale*shape*arch*t*(flute+.062f*Sin(PI*t));
                var chord=p-surface(u,0);
                return p+normal*lift-chord*(shape*t*t*inset);
            }

            Color Field(float u,float t)
            {
                float x=u*bays;
                float d=Abs(Repeat(x,1)-Spine(t));
                float rib=1-Ease(.023f,.135f,d);
                float arch=Arch(u);
                float vein=1-Ease(.012f,.122f,arch);
                float arc=t-.204f*arch-.074f*Sin(PI*Station(u)*3);
                float bar=Exp(-Pow((arc-.601f)*12,2));
                float lace=Ease(.827f,.988f,t);
                float fold=Peak(3*x+.19f*t);
                float stop=family switch {
                    Aspect.Fire=>.18f+.175f*arch+.364f*fold*t+.14f*bar+.231f*rib,
                    Aspect.Frost=>.165f+.134f*fold+.27f*arch+.234f*bar+.21f*t,
                    Aspect.Bloom=>.192f+.239f*arch+.156f*bar+.19f*rib+.091f*t,
                    Aspect.Storm=>.039f+.155f*arch+.26f*bar+.226f*rib+.153f*fold,
                    Aspect.Moon=>.17f+.32f*arch+.15f*rib+.136f*bar+.101f*t,
                    _=>.202f+.33f*t+.22f*arch+.197f*rib+.138f*bar
                };
                float luster=.205f*lace+.115f*Ease(.63f,.69f,arc)*(1-Ease(.69f,.73f,arc));
                var pigment=art.Paint(stop+luster*depth-.135f*(1-Ease(.01f,.341f,t)));
                if(path!=AspectBranch.None && art.Step<4)
                {
                    // Keep an imprint of the parent's raised veinwork in
                    // the first folds. It fades into the new circulation
                    // as the transformation reaches the shoulder.
                    float trace=1-Ease(.006f,.044f,d);
                    float h=Repeat(x,1);
                    float sideSign=h<Spine(t)?-1:1;
                    int links=family==Aspect.Bloom?4:3;
                    float phase=(sail?Floor(x):5-panel)*2.39996f;
                    for(int q=0;q<links;q++)
                    {
                        float from=.297f+.5f*(q+.41f)/links+.024f*sideSign;
                        float to=Min(1,from+.227f+.046f*Sin(q+phase));
                        float end=.5f+sideSign*(.411f-.049f*q);
                        float f=InverseLerp(Spine(from),end,h);
                        float y=Lerp(from,to,f)+(family==Aspect.Sun?-.054f:.083f)*Sin(PI*f);
                        trace=Max(trace,.66f*(1-f*f)*(1-Ease(.002f,.034f,Abs(y-t))));
                    }
                    pigment=Mix(pigment,art.Light,trace*.63f*Ease(.74f,0,art.Power)*Ease(.03f,.31f,t));
                }
                float expose=Ease(.91f-1.31f*depth,1.1f-.85f*depth,t);
                return Mix(leather(u,t),pigment,Max(depth*depth,expose));
            }
            // A path is a new tension field across the existing sheet.
            // Sample its relief, pigment and outer contour at the same
            // lattice points. Even the finest ribs are part of the web.
            if(path!=AspectBranch.None)
            {
                int across=sail?252:48;
                const int rows=36;
                float drift=path switch {
                    AspectBranch.Phoenix=>.096f,
                    AspectBranch.Aurora=>.142f,
                    AspectBranch.Tempest=>.092f,
                    AspectBranch.Eclipse=>.136f,
                    _=>0
                };
                int begin=mesh.Count;
                for(int face=0;face<2;face++)
                for(int i=0;i<=across;i++)
                {
                    float u=i/(float)across;
                    float station=Station(u);
                    float x=Repeat(u*bays,1);
                    if(!sail)x=1-x;
                    float room=Allowance(u);
                    // A bay stretches along straight tension lines.
                    // Sample the cut once at the hem so internal folds
                    // cannot turn the skin back over the adjacent row.
                    float reach=WebFold(art,x,1,station).pull;
                    float arch=Sin(PI*x);
                    float seam=Ease(0,.42f,arch);
                    int column=mesh.Count;
                    for(int j=0;j<=rows;j++)
                    {
                        float t=j/(float)rows;
                        float front=art.At(.71f*t+.29f*station);
                        var parent=Web(u,t);
                        var field=Field(u,t);
                        var p=surface(u,t);
                        var chord=p-surface(u,0);
                        var (_,relief,color)=WebFold(art,x,t,station);
                        // Adjacent panels meet on the exact same finger.
                        // The neckline also stays pinned while the new
                        // pigment fans inward from the outermost bay.
                        if(i>0 && i<across && j>0)
                        {
                            p+=room*seam*(scale*normal*(relief*t)+chord*reach*t);
                        }
                        float vein=1-Ease(0,.11f,arch);
                        var dye=Mix(color,art.Ink,.54f*vein);
                        mesh.Point(Vector3.Lerp(parent,p,front),Mix(field,dye,front),
                            skin(u,t),Finish.Membrane,u,t,t);
                    }
                    if(i>0)mesh.Band(column-rows-1,rows+1,face==1,false);
                }
                DetailRange(begin,Detail.Patagium,sail?-1:panel*.2f,drift*scale*art.Power*(sail?.56f:panel==5?0:1));
                return;
            }
            int first=mesh.Count;
            int columns=sail?126:36;
            Sheet(Web,Field,skin,columns,26,Finish.Membrane,true);
            DetailRange(first,Detail.Patagium,sail?-1:panel*.2f);

            // Follow the same nonlinear skin weights through the armpit.
            // Do not interpolate from one end of a vein to the other.
            float wire=(.008f+.009f*depth)*scale;
            var rim=art.Paint(.807f);
            Thread(u=>Web(u,1),u=>skin(u,1),wire,art.Tip,rim,Detail.FlightLine,columns,0,Station(.5f));
            if(art.Step==1)return;
            int pairs=art.Step switch {1=>0,2=>1,3=>2,_=>3};
            if(family==Aspect.Bloom)pairs++;
            for(int j=0;j<bays;j++)
            {
                float center=(j+.5f)/bays;
                float at=Station(center);
                if(sail && j==0)continue;
                float station=(sail?j:5-panel)*2.39996f;
                float U(float t)=>(j+Spine(t))/bays;
                float start=.036f+.33f*(1-depth);
                float V(float t)=>Lerp(start,1,t);
                var root=art.Body;
                Thread(t=>Web(U(V(t)),V(t)),t=>skin(U(V(t)),V(t)),wire*1.31f,
                    root,art.Light,Detail.FlightLine,34,.558f,at);
                if(sail && j>1)
                {
                    float lane=j/(float)bays;
                    Thread(t=>Web(lane,t),t=>skin(lane,t),wire*1.727f,
                        art.Ink,rim,Detail.FlightLine,24,.612f,lane);
                }
                for(int q=0;q<pairs;q++)
                for(int sign=-1;sign<=1;sign+=2)
                {
                    float from=.297f+.5f*(q+.41f)/pairs+.024f*sign;
                    float to=Min(1,from+.227f+.046f*Sin(q+station));
                    float Y(float f)
                    {
                        float rise=family==Aspect.Sun?-.054f*Sin(f*PI):.083f*Sin(f*PI);
                        return Clamp01(Lerp(from,to,f)+rise);
                    }
                    float X(float f)
                    {
                        float distance=.411f-.049f*q;
                        return Lerp(U(from),(j+.5f+sign*distance)/bays,f);
                    }
                    Thread(f=>Web(X(f),Y(f)),f=>skin(X(f),Y(f)),wire*.542f,
                        art.Tip,root,Detail.FlightLine,11,.931f,at);
                }
                if(panel==5 || art.Step<3)continue;
                // When the wrist folds the underside rolls outwards.
                // Sweep the tips just under the membrane, leaving the
                // chord clear for the long hand to fold towards the ground.
                void Edge(float u,float size,float phase)
                {
                    var axis=(Web(u,1)-Web(u,.79f)).normalized;
                    var along=(Web(u+.031f/bays,1)-Web(u-.031f/bays,1)).normalized;
                    if(!sail)along=-along;
                    var sweep=(span*.833f+axis*.291f-normal*.338f).normalized;
                    // The sail's long fourth finger points down at rest.
                    // Fan the long trails from the inner bays, shortening
                    // those on the last joint as it closes by the ankle.
                    if(sail && family==Aspect.Sun)
                        size*=1-.68f*Ease(.49f,.83f,u);
                    WebFringe(art,Web(u,1),skin(u,1),axis,sweep,along,normal,scale*size,Station(u),phase);
                }
                if(!sail || j!=6)
                    Edge(center,(.809f+.22f*Sin(station))*(.6f+.4f*Allowance(center)),station);
                if((panel==1 || sail && j==6) && art.Step>=3 && family==Aspect.Sun)
                    Edge(sail?(j+.5f)/bays:1f/18,1.214f,station+1.81f);
            }
        }

        // x runs from the inner finger to the outer one within a bay.
        // The shoulder-to-hand station is continuous across all the bays.
        // Each fold has a pressure along the chord, a height above the
        // taut film, and a pigment that follows the same curves.
        static (float pull,float height,Color dye) WebFold(WingArt art,float x,float t,float station)
        {
            float bow=Sin(PI*t);
            float arch=Sin(PI*x);
            float centre=1-Abs(2*x-1);
            float phase=station*6.23f;
            float border=Ease(.88f,.989f,t);
            float wrist=Ease(.05f,.446f,t);
            float cuts=Ease(.24f,.94f,art.Power);
            float Peak(float v)=>1-Abs(2*Repeat(v,1)-1);
            float Line(float v,float width)=>1-Ease(.14f*width,width,Abs(v));
            float Ring(float v,float width)=>Line(Repeat(v+.5f,1)-.5f,width);
            Color Ink(float baseTone,float accent)=>Mix(art.Paint(baseTone),art.Light,accent);

            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // A core of yellow heat runs through the centre of
                    // each crimson plume and forks at the shoulders.
                    float plume=x+.134f*Sin(9*t+phase)*bow-.135f*t;
                    float hot=Line(plume-.49f,.203f-.068f*t);
                    float lip=Line(plume-.22f,.112f)*Ease(.31f,.88f,t);
                    float curl=Sin(12*plume-4*t);
                    float ember=Line(t-.184f*arch-.347f-.13f*Sin(phase),.105f);
                    float pull=.07f*arch+(.342f+.11f*cuts)*hot+.19f*lip-.116f*Sin(7*x);
                    float lift=.127f*curl+.164f*hot-.102f*lip;
                    float warmth=.117f+.167f*arch+.324f*t+.31f*hot+.16f*lip+.17f*ember;
                    return (pull,lift,Ink(warmth,.47f*hot*border+.25f*lip));
                }
                case AspectBranch.Caldera:
                {
                    // Raised basalt rafts compress the lava into broken
                    // seams that branch and reconnect across the arm.
                    float r=x+.119f*Peak(2.16f*t+phase)-.062f;
                    float breakLine=t-.134f*Peak(2*r)-.073f*Sin(phase);
                    float split=Line(r-.46f,.078f);
                    float joint=Ring(2.46f*breakLine+.19f,.116f);
                    float weld=Ring(2.52f*r+.094f*Peak(4*breakLine),.125f)*joint;
                    float fault=Max(split,joint*(.369f+.49f*cuts)+weld*.36f);
                    float slab=Min(Peak(r*2),Peak(2.46f*breakLine+.19f));
                    float pull=.129f*centre-.162f*split+.11f*Peak(2*x+.24f);
                    float lift=.167f*slab-.084f*fault;
                    float tone=.051f+.233f*slab+.714f*fault+.297f*border;
                    return (pull,lift,Ink(tone,.46f*split*joint));
                }
                case AspectBranch.Glacier:
                {
                    // The ridges continue all the way through to the
                    // trailing edge, where bevels break into blue planes.
                    float r=x+.112f*(1-t)+.044f*Peak(t*2);
                    float ridge=Peak(3*r);
                    float plane=Peak(2.73f*t-.69f*r+.17f*phase);
                    float bevel=Max(0,ridge-.55f*plane);
                    float glint=Ease(.81f,.968f,ridge);
                    float pull=.114f*centre+.181f*Peak(3*x)+.136f*Pow(centre,3)-.083f*Peak(6*x)*cuts;
                    float lift=.182f*ridge+.129f*bevel-.095f*plane;
                    float tone=.084f+.267f*t+.242f*ridge+.298f*bevel+.164f*border;
                    return (pull,lift,Ink(tone,.64f*glint+.226f*Ease(.9f,1,plane)));
                }
                case AspectBranch.Snowfall:
                {
                    // Rounded, lightly fluted layers gather at the outer
                    // arc. Each band rolls over the one underneath.
                    float fold=t-.139f*arch+.068f*Sin(phase*2)+.029f*Cos(19*x);
                    float soft=.5f+.5f*Cos(fold*18);
                    float down=Pow(Abs(Sin(4*x*PI)),.74f);
                    float pull=.226f*arch+.084f*down-.046f*Abs(Sin(8*PI*x))*cuts;
                    float lift=.159f*soft+.037f*down+.048f*arch;
                    float tone=.274f+.205f*arch+.23f*t+.189f*soft+.042f*down;
                    return (pull,lift,Ink(tone,.44f*border+.24f*Pow(soft,5)));
                }
                case AspectBranch.Orchard:
                {
                    // Rounded, cupped petals sprout from a green calyx.
                    // Their branching veins run through the whole sail.
                    float fold=Sin(PI*(2*x+.104f*bow*Sin(phase)));
                    float petal=Pow(Abs(fold),.68f);
                    float whorl=t-.22f*arch-.087f*petal+.089f*Cos(phase);
                    float veins=Pow(Abs(Cos(PI*(8*x-.34f*Sin(6*t)))),9);
                    float pull=.162f*arch+.228f*petal-.036f*Line(x-.5f,.14f);
                    float lift=.172f*petal-.163f*arch*bow+.113f*Cos(10*whorl);
                    float lip=.31f*Line(whorl-.352f,.073f)+.55f*border;
                    var pink=Ink(.124f+.308f*petal+.255f*t+.131f*veins,lip);
                    var bud=Mix(Hex(0x244138),Hex(0xa6b35d),.42f*petal+.43f*veins);
                    return (pull,lift,Mix(bud,pink,Ease(-.281f,.19f,whorl)));
                }
                case AspectBranch.Briar:
                {
                    // A pair of twisting stems pull the skin into barbs.
                    // Each barb has its base in the same cord as the next.
                    float r=x+.117f*Sin(8*t+phase)*bow;
                    float fork=Abs(r-.495f)-(.064f+.164f*t);
                    float stem=Line(fork,.148f);
                    float grain=Ring(r*9+.161f*Sin(t*8),.197f);
                    float thorn=Pow(Peak(3*r-.26f*t),4);
                    float hooks=thorn*Ease(.31f,.8f,t);
                    float pull=-.051f*arch+.309f*hooks+.136f*stem-.077f*Peak(6*x);
                    float lift=.18f*stem+.118f*hooks+.055f*grain;
                    float tone=.108f+.227f*stem+.117f*grain+.243f*hooks+.156f*border;
                    return (pull,lift,Ink(tone,.43f*hooks*border));
                }
                case AspectBranch.Tempest:
                {
                    // Bias the whole web into the slipstream. The large
                    // sweeping turn starts where the finger bows out.
                    float wind=x-.337f*t+.185f*Sin(6*t+phase)*bow;
                    float front=Sin(PI*wind*3+2*t);
                    float roll=Line(wind-.294f,.27f);
                    float foam=Ring(2*wind+.195f*t+.094f*Sin(phase),.116f);
                    float pull=.049f*arch+.396f*roll+.108f*front;
                    float lift=.179f*front+.141f*roll;
                    float tone=.085f+.23f*arch+.27f*roll+.113f*front+.139f*border;
                    return (pull,lift,Ink(tone,.41f*foam*wrist+.273f*border*roll));
                }
                case AspectBranch.Lightning:
                {
                    float r=x-.252f*Peak(3.14f*t+.083f*phase)+.126f;
                    float gap=Abs(r-.493f);
                    float spark=Line(gap,.098f);
                    float split=Line(gap-.46f*Repeat(2.14f*t+.08f*phase,1),.076f)*cuts;
                    float pulse=Line(t-.206f*Peak(x*2)-.364f-.071f*Cos(phase),.062f);
                    float pull=.114f*arch+.29f*Pow(Peak(2*x+.31f),2)-.136f*Peak(5*x);
                    float lift=.125f*Peak(4*r)+.112f*split-.127f*spark;
                    float tone=.029f+.133f*t+.175f*arch+.284f*split+.466f*spark+.136f*border;
                    return (pull,lift,Ink(tone,.714f*spark+.28f*split+.21f*pulse));
                }
                case AspectBranch.Aurora:
                {
                    // Tidal folds in the same cloth, spreading from
                    // the wrist into a continuous curtain of light.
                    float ripple=Sin(phase*2.17f+6*t+.363f*Sin(7*x));
                    float wave=Cos(3*PI*x-4*t+1.12f*ripple);
                    float ribbon=Line(wave,.426f);
                    float pull=.253f*arch+.147f*wave+.143f*ripple;
                    float lift=.211f*wave+.123f*ripple;
                    float tone=.44f+.218f*wave+.129f*ripple+.117f*t;
                    var dye=Mix(art.Paint(tone),Hex(0x6afce0),ribbon*(.184f+.53f*t));
                    return (pull,lift,Mix(dye,art.Light,.426f*border));
                }
                case AspectBranch.Eclipse:
                {
                    float sway=.144f*Sin(8*t+phase);
                    float r=x+sway;
                    float split=.139f+.105f*t;
                    float d=Abs(Abs(r-.5f)-split);
                    float coil=Line(d,.192f-.088f*t);
                    float rim=Line(d-.125f+.056f*t,.052f);
                    float pull=-.106f*arch+.552f*coil+.083f*Sin(6*x+phase);
                    float lift=.213f*coil-.146f*arch+.069f*Cos(9*t+phase);
                    float tone=.049f+.152f*arch+.108f*coil+.455f*rim+.34f*border;
                    return (pull,lift,Ink(tone,.123f*rim*border));
                }
                case AspectBranch.Daybreak:
                {
                    float horizon=t-.133f*arch+.121f*Cos(phase);
                    float firstLight=Line(horizon-.419f,.103f);
                    float ray=Pow(Abs(Sin((3*x+.128f*bow)*PI)),3);
                    float pull=.164f*arch+.182f*ray+.103f*centre;
                    float lift=.109f*ray+.087f*firstLight+.07f*arch;
                    float tone=.212f+.42f*t+.172f*ray+.172f*firstLight+.088f*border;
                    return (pull,lift,Ink(tone,.36f*firstLight+.372f*ray*border));
                }
                default: // Starfall
                {
                    float r=x-.245f*bow+.067f*Sin(phase);
                    float stream=Line(r-.496f,.193f-.132f*t);
                    float rain=Ring(4*r+.21f*bow,.134f);
                    float trail=Line(r-.494f,.29f-.132f*t);
                    float pull=.077f*arch+.391f*trail+.096f*rain;
                    float lift=.178f*trail+.042f*rain-.092f*t;
                    float tone=.094f+.14f*wrist+.351f*trail+.276f*stream+.157f*rain+.168f*border;
                    return (pull,lift,Ink(tone,.499f*stream*border+.168f*rain*wrist));
                }
            }
        }

        // Short structures grow from a reinforced vein ending. A single
        // weight binds each to the folded finger, even at full extension.
        void WebFringe(WingArt art,Vector3 foot,Skin skin,Vector3 axis,Vector3 sweep,Vector3 along,
            Vector3 normal,float size,float at,float phase)
        {
            int step=art.Step;
            float power=art.Power;
            float span=size*(.384f+.616f*power);
            void Flute(Func<float,Vector3> line,Func<float,float> width,Vector3 broad,float thickness,
                Color root,Color tip,bool silk=false,float sway=0,int facets=7)
            {
                int start=mesh.Count;
                mesh.Tube(t=>foot+span*line(t),t=>span*width(t)*new Vector2(1,thickness),
                    t=>Mix(root,tip,t),_=>skin,Finish.Petal,18,facets,broad);
                DetailRange(start,silk?Detail.FlightSilk:Detail.FlightLine,at,size*sway);
            }
            float Round(float t)=>Pow(Clamp01(Sin(PI*t)),.636f);
            if(art.Family is Aspect.Fire or Aspect.Sun)
            {
                bool fire=art.Family==Aspect.Fire;
                int count=1+(step-1)/3;
                for(int k=0;k<count;k++)
                {
                    float fan=k==0?0:k==1?1:-1;
                    float reach=(fire?.869f:1.021f)*(k==0?1:.716f);
                    Vector3 Tongue(float t)
                    {
                        float flame=fire?.186f*Sin(7*t+phase):-.118f*Sin(PI*t);
                        return t*(sweep*reach+normal*(flame+.126f*fan)+along*(.297f*fan*t));
                    }
                    float motion=fire?.129f:.047f;
                    float width=fire?.152f:.168f;
                    Flute(Tongue,t=>width*Round(t)*(1.47f-t),along,.234f,
                        art.Body,art.Light,true,motion);
                    Flute(Tongue,t=>(fire?.073f:.061f)*(1-t),along,.62f,
                        art.Tip,art.Light,false,motion);
                }
            }
            else if(art.Family==Aspect.Bloom)
            {
                Flute(t=>t*(axis*.336f-normal*(.274f*t)),t=>.153f*Round(t)*(1.149f-.51f*t),
                    along,.22f,art.Body,art.Tip);
            }
            else if(art.Family==Aspect.Moon)
            {
                Flute(t=>t*(sweep*.771f+normal*(.276f*Sin(5*t))),t=>.163f*Round(t),
                    along,.132f,art.Body,art.Light,true,.056f);
            }
        }
    }
}
