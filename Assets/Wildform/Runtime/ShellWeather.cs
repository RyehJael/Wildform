using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A crystal has six cut faces, a narrow bright bevel and a slanted
        // table. Keep independent vertices at each arris for a sharp break
        // in the reflection. Bands of trapped air follow the cut, not world Y.
        void ShellPrism(Vector3 foot,Vector3 summit,Vector3 wide,float w,float d,
            float peak,float phase,float glacier,float snow,float scale)
        {
            int first=mesh.Count;
            var axis=(summit-foot).normalized;
            var x=Vector3.ProjectOnPlane(wide,axis).normalized;
            if(x.sqrMagnitude<.001f)x=Vector3.Cross(axis,Abs(axis.y)>.94f?Vector3.forward:Vector3.up).normalized;
            var y=Vector3.Cross(axis,x);
            var baseColor=Mix(Hex(0x233d93),Hex(0x07577a),glacier);
            var mid=Mix(Hex(0x58cfff),Hex(0x1db9b6),glacier);
            var cap=Mix(Hex(0xe2ffff),Hex(0xade5fd),glacier);
            baseColor=Mix(baseColor,Hex(0x735ca4),snow);
            mid=Mix(mid,Hex(0xcecdea),snow);
            float lean=.106f+.084f*Cos(phase);
            for(int face=0;face<6;face++)
            {
                float hue=.54f+.45f*Sin(phase+face*4.91f);
                int strip=mesh.Count;
                for(int ring=0;ring<=8;ring++)
                {
                    float t=ring switch {
                        0=>0,1=>.12f,2=>.39f,3=>.432f,4=>.494f,5=>.69f,6=>.76f,7=>.811f,_=>1
                    };
                    float r=ring switch {
                        0=>.0005f,1=>.94f,2=>1,3=>.991f,4=>1,5=>.97f,6=>.94f,7=>.81f,_=>.0005f
                    };
                    var paint=Mix(baseColor,mid,hue*.23f+t*t*(.67f+.47f*hue));
                    if(ring==3)paint=Mix(paint,cap,.42f*hue);
                    if(ring>=6)paint=Mix(paint,cap,ring==7?.91f:.22f+.52f*hue);
                    for(int side=0;side<2;side++)
                    {
                        float a=(face+side)%6*(PI/3);
                        float lift=t+lean*Cos(a+phase)*t*r+(1-peak)*Ease(.58f,.81f,t)*(1-t);
                        float width=r*(1-peak*t*.76f);
                        var p=Vector3.LerpUnclamped(foot,summit,lift)+width*(x*(w*Cos(a))+y*(d*Sin(a)));
                        mesh.Point(p,paint,Backbone(p.z),Finish.Enamel,Cos(a),Sin(a),t);
                    }
                    if(ring>0)mesh.Band(strip+(ring-1)*2,2,false,false);
                }
            }
            ShellMark(first,phase,scale*(.016f+.027f*peak),.25f+.14f*glacier);
        }

        void FrozenShell(ShellForm f)
        {
            float glacier=f.Path==AspectBranch.Glacier?f.P:0;
            float snow=f.Path==AspectBranch.Snowfall?f.P:0;
            float mass=Ease(.03f,.92f,f.K);
            float h=f.H*(.13f*f.K+.87f*mass);
            float w=f.W*(f.Crowded?.81f:1);
            float d=f.D;
            float rake=f.Sea?.31f:.083f;
            float thorn=f.Thorn,plate=f.Plate;
            // The back first ices over from the low edge toward the spine.
            // The rows of a plated animal keep the broad transverse cut.
            int rows=2+RoundToInt(2*f.K+3*plate+2*thorn);
            for(int i=0;i<rows;i++)
            {
                float v=(i+.5f)/rows;
                float u=.069f+.86f*v;
                float crown=Sin(PI*v);
                for(int s=-1;s<=1;s+=2)
                {
                    float phase=i*2.26f+s*.68f;
                    float uneven=.88f+.14f*Sin(phase);
                    float width=.46f+.13f*crown+.09f*Cos(phase)-.24f*plate;
                    var seat=f.At(u,-s*width);
                    var near=f.At(u,-s*width*.59f);
                    var root=Vector3.Lerp(seat,near,mass)-Vector3.up*f.H*.107f;
                    float spread=(.17f+.29f*crown+.16f*thorn)*(1-.55f*glacier);
                    float crest=(.35f+.25f*thorn+.17f*plate+.23f*crown)*uneven;
                    float turn=.68f+.95f*glacier+.36f*thorn;
                    var top=seat+new Vector3(s*w*mass*spread,
                        h*crest*turn,d*mass*(rake+.16f*plate));
                    // A wind-loaded rim overhangs the old facet. Its point
                    // becomes a hanging icicle under the rolled cornice.
                    var drop=seat+new Vector3(s*w*(.28f+.16f*thorn),-h*(.21f+.18f*uneven),d*rake);
                    var start=Vector3.Lerp(root,seat-Vector3.up*.045f*h,snow);
                    top=Vector3.Lerp(top,drop,snow);
                    float breadth=d/rows*(.58f+.35f*mass)*(1-.43f*thorn);
                    ShellPrism(start,top,Vector3.forward,breadth*(1-.74f*snow),
                        (.106f+.13f*plate+.065f*glacier)*h*(1-.66f*snow),
                        Max(snow,.33f+.64f*thorn),phase,glacier,snow,h);
                    // The lower facets climb the side of the arch into the
                    // upper table. Only the pointed lip protrudes at first.
                    if(mass>.3f)
                    {
                        float weight=Ease(.3f,.83f,mass);
                        var ledge=f.At(u,-s*(.84f-.107f*plate));
                        var pillar=Vector3.Lerp(ledge,start,.79f)+new Vector3(
                            s*w*(.19f+.11f*thorn),h*(.16f+.21f*glacier),d*(rake+.06f*plate));
                        var low=ledge-Vector3.up*.059f*h;
                        ShellPrism(low,Vector3.Lerp(low,pillar,weight),Vector3.forward,
                            d/rows*weight*(.74f+.4f*plate-.24f*thorn),
                            h*weight*(.09f+.05f*glacier),.19f+.46f*thorn,phase+.27f,glacier,snow,h);
                    }
                }
            }

            // A glacier heaves the middle scutes into offset cliffs. Thorn
            // sockets part to either side of the ridge like a broken geode.
            int ridges=2+RoundToInt(3*mass+plate+glacier);
            for(int i=0;i<ridges;i++)
            {
                float v=(i+.5f)/ridges;
                float u=.113f+.76f*v;
                float bulge=Sin(PI*v);
                float lateral=Sin(i*2.51f)*(.072f+.12f*glacier);
                var basePoint=f.At(u,lateral);
                float summit=(.34f+.28f*bulge+.27f*thorn+.11f*plate)+
                    glacier*(.23f+1.11f*bulge)*(.69f+.31f*Cos(3.2f*i));
                float lift=h*summit*(1-.69f*snow)*(1+.19f*plate);
                float span=w*(.28f+.26f*plate-.11f*thorn+.1f*glacier)*(.48f+.52f*mass);
                var tip=basePoint+new Vector3(-w*mass*lateral,lift,d*(rake+.07f+thorn*.16f)*mass);
                ShellPrism(basePoint-Vector3.up*f.H*.11f,tip,Vector3.right,span,d/ridges*.98f,
                    .54f+.44f*thorn-.42f*glacier,i*1.36f,glacier,snow,h);
                if(glacier>0)
                for(int s=-1;s<=1;s+=2)
                {
                    float q=(.83f+.15f*Sin(4.34f*i+s))*(.77f+.23f*bulge);
                    var step=f.At(u,lateral*.51f-.24f*s);
                    var peak=step+new Vector3(s*w*(.19f+.21f*thorn)*glacier,h*glacier*q*(1+.42f*thorn),
                        d*glacier*(rake-.054f));
                    ShellPrism(step-Vector3.up*h*.09f,peak,Vector3.right,
                        span*.73f*glacier,d/ridges*glacier*.69f,.35f+.41f*thorn,i*2.87f+s,glacier,0,h);
                }
            }
            if(snow>0)ShellDrifts(f,rows,snow,h,w,d);
        }

        // Wide, rounded pillows over a darker shadow line. Wind draws each
        // crest over its lee side, exposing the frozen cut underneath.
        void ShellDrifts(ShellForm f,int rows,float snow,float h,float w,float d)
        {
            int count=rows-1;
            for(int i=0;i<count;i++)
            {
                float u=.136f+.73f*(i+.5f)/count;
                float phase=i*2.28f;
                float mound=(.29f+.14f*Sin(PI*u)+.059f*Sin(phase))*h*snow;
                float drift=.23f+.12f*f.Plate+(f.Sea?.12f:0);
                Vector3 Ridge(float t)
                {
                    float a=2*t-1;
                    float bow=1-a*a;
                    var p=f.At(u,.73f*a);
                    p.x+=w*snow*(.13f*bow*Sin(phase)-.12f*a);
                    p.y+=mound*(.3f+.47f*bow+.2f*Cos(7*a+phase));
                    p.z+=d*snow*(drift*bow+.06f*Sin(PI*a+phase));
                    return p;
                }
                float Width(float t)=>Pow(Max(0,Sin(PI*t)),.43f)*(.89f+.18f*Sin(phase+11*t));
                int start=mesh.Count;
                mesh.Tube(Ridge,t=>new Vector2(d*1.42f/count,mound/snow*.84f)*Width(t)*snow,
                    _=>Color.white,t=>Backbone(Ridge(t).z),Finish.Satin,38,18,Vector3.forward,0,
                    (t,a)=>Mix(Hex(0x635fab),Hex(0xe6edff),Ease(-.77f,.8f,Sin(a))+.12f*Cos(15*t+phase)));
                ShellMark(start,phase,.052f*h*snow,.079f);
                // Curls on the windward lip gather around the quills.
                for(int j=-1;j<=1;j++)
                {
                    float t=.5f+.27f*j;
                    var p=Ridge(t);
                    float high=mound*(1.17f+.68f*f.Thorn+.39f*Sin(phase+j)+.43f*u);
                    Vector3 Lip(float v)=>p+new Vector3(-w*snow*(.19f+j*.14f)*v,
                        high*(2.68f*v-1.87f*v*v),d*snow*(drift+.24f)*v*v);
                    start=mesh.Count;
                    mesh.Tube(Lip,v=>new Vector2(w*(.21f-.09f*f.Thorn),.17f*h)*
                        (snow*Pow(1-v,.53f)*(1+.46f*Sin(PI*v))),
                        v=>Mix(Hex(0x8782ce),Hex(0xe3efff),Ease(.05f,.76f,v)),v=>Backbone(Lip(v).z),
                        Finish.Satin,15,12,Vector3.right);
                    ShellMark(start,phase+j,.067f*h*snow,.11f);
                }
            }
        }

        // The sides of a storm scute turn back into its leading edge. Two
        // bands of conducting enamel run inside that edge. Their pointed
        // roots keep the cleft joined even when the tip divides.
        void PressureFin(Func<float,Vector3> path,Vector3 across,Func<float,float> breadth,
            float depth,float phase,float wind,float arc,float motion)
        {
            var shadow=Mix(Mix(Hex(0x12112e),Hex(0x091d39),wind),Hex(0x17042c),arc);
            var body=Mix(Mix(Hex(0x51569c),Hex(0x0a898f),wind),Hex(0x40207a),arc);
            var enamel=Mix(Mix(Hex(0x8de8ff),Hex(0x79ecde),wind),Hex(0xc18aff),arc);
            Color Paint(float t,float a)
            {
                float side=Abs(Cos(a));
                float mark=Ease(.72f+.19f*arc,.98f,side);
                float ripple=.5f+.5f*Cos(13*a+phase+3*t);
                // Twin streamlines converge into a bright point. The
                // outside one kinks into a fork on charged vanes.
                float streak=Pow(.5f+.5f*Cos(4*a+.91f*Sin(9*t+phase)),6);
                float surge=Ease(.04f,.47f,t)*(.47f+.23f*ripple+.21f*arc);
                var color=Mix(shadow,body,.12f+.25f*ripple+.54f*t);
                color=Mix(color,enamel,mark*.84f+.36f*Ease(.63f,1,t)+surge*streak);
                return Mix(color,Hex(0xedffff),(.28f+.58f*arc)*Ease(.9f,.99f,side)*(.43f+.57f*t));
            }
            int start=mesh.Count;
            mesh.Tube(path,t=>new Vector2(1,depth)*breadth(t),_=>shadow,t=>Backbone(path(t).z),
                Finish.Enamel,36,16,across,0,Paint);
            ShellMark(start,phase,motion,.19f+.28f*arc);
        }

        // Each bank starts just outside the still center and spirals down
        // the fitted arch. Sample the shell again at both shoulders of the
        // roll so it flattens with a marine shield and hugs a steep dome.
        void TempestShell(ShellForm f)
        {
            float wind=f.P,thorn=f.Thorn,plate=f.Plate;
            float scale=Min(f.H,Min(1.7f*f.W,1.42f*f.D));
            float lift=scale*(f.Sea?.81f:1)*wind;
            float turn=(.61f+.38f*wind+.18f*plate-.13f*thorn)*2*PI;
            int arms=3+RoundToInt(2*plate+thorn);
            int steps=72+RoundToInt(56*wind);
            const int sides=22;
            // Short banks spill down the outer slope, partly buried in
            // the larger rolls. Their trailing ends disappear into the rim.
            int wisps=RoundToInt(3*wind);
            for(int arm=0;arm<arms+wisps;arm++)
            {
                bool low=arm>=arms;
                int first=mesh.Count;
                float origin=low?.53f+(arm-arms)*2*PI/wisps:arm*2*PI/arms;
                int count=low?steps/2:steps;
                for(int i=0;i<=count;i++)
                {
                    float t=i/(float)count;
                    float a=origin+t*(low?2.74f:turn);
                    float v=10.37f*t+origin*2;
                    float roll=(low?19:39)*t+1.28f*Sin(v)+origin;
                    float billow=Sqrt(.5f+.5f*Cos(roll));
                    float taper=Ease(0,.13f,t)*Ease(1,.76f,t);
                    float band=(low?.57f+.335f*t:.123f+.735f*t)+.023f*Sin(v);
                    float breadth=(low?.117f:.134f+.091f*t)*(.48f+.52f*wind)*(1-.36f*plate-.14f*thorn);
                    breadth*=Sqrt(taper)*(.64f+.54f*billow);
                    float cap=lift*(.118f+.143f*billow+.023f*Cos(v)+.08f*thorn*Pow(billow,4));
                    if(low)cap*=.72f;
                    for(int j=0;j<sides;j++)
                    {
                        float b=2*PI*j/sides;
                        float x=-Sin(b),y=Cos(b);
                        float r=band+x*breadth*(1+.076f*Cos(roll*2.23f));
                        float phi=a-.14f*x*Sin(PI*t);
                        float lateral=Cos(phi)*r;
                        float u=.5f+.469f*Sin(phi)*r;
                        var p=f.At(u,-lateral);
                        float rise=Max(0,y);
                        float lobe=.5f+.5f*Cos(7*x+3.6f*t+1.57f*Sin(v)+.7f*Cos(roll));
                        float weight=rise*taper*(.62f+.24f*lobe+.19f*billow);
                        float height=cap*taper*(y+.21f*rise*lobe-.16f*x*plate);
                        var outward=new Vector3(1.38f*lateral,1,(u-.5f)*1.89f).normalized;
                        p+=outward*(height-.045f*scale*(1-weight));
                        mesh.Point(p,Color.white,Backbone(p.z),Finish.Satin,
                            a+.22f*x+.095f*Sin(v),x,weight);
                    }
                    if(i>0)mesh.Band(mesh.Count-2*sides,sides);
                }
                DetailRange(first,Detail.Tempest,origin,(low?.058f:.088f)*lift);
            }
        }

        // The storm vanes fold into the arch as the cloud banks develop.
        // Preserve a few short peaks in the breaks between thorn banks.
        void GaleShell(ShellForm f)
        {
            float wind=f.Path==AspectBranch.Tempest?f.P:0;
            float arc=f.Path==AspectBranch.Lightning?f.P:0;
            float k=f.K,thorn=f.Thorn,plate=f.Plate;
            if(wind>0)TempestShell(f);
            float fold=1-Ease(0,.92f,wind);
            float carry=fold+.29f*thorn*(1-fold);
            if(carry<=0)return;
            float height=f.H*(.21f*k+.79f*Ease(.12f,1,k))*carry;
            float width=f.W*(f.Crowded?.68f:1);
            float depth=f.D;
            float marine=f.Sea?.32f:0;
            float push=(.64f+.24f*thorn+marine)*carry;
            float motion=height*(.094f+.041f*wind-.05f*arc);
            int rails=2+RoundToInt(2*k+3*plate+thorn);
            int blades=2*rails;
            for(int i=0;i<blades;i++)
            {
                int side=i<rails?1:-1;
                int index=side==1?i:blades-i-1;
                float v=(index+.5f)/rails;
                float bulge=Sin(PI*v);
                float phase=(v-.5f)*PI*side+(side<0?PI:0);
                float pressure=.78f+.22f*Sin(i*5.39f)+.23f*bulge;
                float u=.07f+.79f*v;
                float spread=(.45f+.097f*bulge+.096f*thorn-.18f*plate)*side;
                var seat=f.At(u,-spread);
                var root=seat-Vector3.up*height*.14f;
                float breadth=Min(width*.48f,depth*1.35f/rails)*(.47f+.53f*k)*(1+.44f*plate-.46f*thorn)*carry;
                var aim=new Vector3(side*width,0,0);

                Vector3 Scute(float t)
                {
                    float curve=Sin(PI*t),square=t*t;
                    float lift=(.25f+.36f*bulge+.24f*thorn+.137f*side)*pressure;
                    float rise=lift*(.94f*t+.47f*curve+.14f*square);
                    var gale=root+new Vector3(
                        width*(side*(.25f*t+.128f*curve)+.38f*square)*k*carry,
                        height*rise,depth*k*(push*square+.117f*curve*carry));
                    if(arc>0)
                    {
                        float bend=.33f+.096f*Sin(i*5.39f);
                        float jolt=Clamp01(t/bend)-(.73f+.18f*Cos(phase))*Clamp01((t-bend)/.18f)+
                            .68f*Ease(bend+.14f,1,t);
                        var spark=root+new Vector3(
                            side*width*((.22f+.32f*bulge)*jolt+.21f*t),
                            height*(t*(.86f+.51f*thorn+.54f*bulge)*pressure+.088f*jolt),
                            depth*(.29f*t+.117f*jolt+marine*square));
                        return Vector3.Lerp(gale,spark,arc);
                    }
                    return gale;
                }
                float Fan(float t)
                {
                    float tip=Pow(Max(0,1-t),.72f+.39f*thorn);
                    float kick=Ease(.29f,.33f,t)*Ease(.62f,.5f,t);
                    float wide=.59f+1.54f*Sin(PI*t)+wind*(1.19f*t-.53f*Sin(PI*t));
                    return Max(.0001f,breadth*tip*Lerp(wide,.68f+.56f*kick,arc));
                }
                var across=Vector3.Lerp(aim,new Vector3(-Sin(phase),0,Cos(phase))*width,wind);
                PressureFin(Scute,across,Fan,.32f+.23f*thorn-.13f*plate,
                    phase,wind,arc,motion);

                // Each raised spur originates at the shoulder of a facet.
                // It forks independently from the central arc, with a pale
                // conductive seam contained in the dark material.
                if(arc>0 && (index%2==0 || thorn>0))
                {
                    float origin=.33f+.096f*Sin(i*5.39f);
                    var joint=Scute(origin);
                    Vector3 Prong(float t)
                    {
                        float z=Clamp01(t*2.4f)-.74f*Clamp01(t*6-2.5f)+.63f*Clamp01(2*t-1);
                        return joint+arc*new Vector3(side*width*(.26f+.13f*thorn)*z,
                            height*(.31f+.35f*thorn+.17f*pressure)*t,
                            depth*(.244f+.12f*plate)*z);
                    }
                    PressureFin(Prong,Vector3.forward,t=>arc*breadth*.39f*(1-t*t),.43f,
                        phase,0,arc,motion*arc*.54f);
                }
            }

            // A broad storm has one rising dorsal wave. The thorn form
            // combs it into high sickles, the plated one into shingled fans.
            // Lower the dorsal wave first to leave the center clear.
            int crest=2+RoundToInt((1+3*plate+2*thorn)*k);
            float spine=fold;
            if(spine<=0)return;
            for(int i=0;i<crest;i++)
            {
                float v=(i+.5f)/crest;
                float phase=2.39f*i;
                float size=(.61f+.48f*Sin(PI*v))*(.91f+.15f*Cos(phase));
                var root=f.At(.13f+.64f*v,.086f*Sin(phase))-Vector3.up*height*.103f;
                var baseSpan=width*(.27f+.28f*plate-.13f*thorn)*(.34f+.66f*k);
                Vector3 Dorsal(float t)
                {
                    float bend=.33f+.11f*Cos(phase);
                    float zig=Clamp01(t/bend)-(1+.24f*Sin(phase))*Clamp01((t-bend)/.19f)+
                        .81f*Ease(bend+.19f,1,t);
                    float travel=(push+.23f)*t*t+.23f*Sin(PI*t);
                    return root+spine*new Vector3(
                        width*k*Lerp(.46f*t-.35f*Sin(PI*t),(.16f+.27f*thorn)*zig,arc),
                        height*size*((1.18f+.41f*thorn-.31f*plate)*t+.38f*Sin(PI*t)+arc*(.43f*t+.2f*zig)),
                        depth*k*Lerp(travel,.36f*zig+marine*t,arc));
                }
                float Cut(float t)=>baseSpan*spine*Pow(1-t,.63f+.43f*thorn)*
                    (.82f+.55f*Sin(PI*t)-.37f*arc*Ease(.333f,.5f,t));
                PressureFin(Dorsal,Vector3.right,Cut,.54f+.18f*thorn-.27f*plate,
                    phase,wind,arc,motion*spine);
            }
        }
    }
}
