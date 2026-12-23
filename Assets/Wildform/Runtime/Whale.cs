using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        float rorqual,baleen;

        void BaleenProfile()
        {
            // The rostrum is built into the loft. Preserve the neck pose
            // and an independently equipped muzzle on mixed creatures.
            skullWidth=Lerp(skullWidth,1,baleen);
            skullDepth=Lerp(skullDepth,1,baleen);
            skullHeight=Lerp(skullHeight,1,baleen);
            temple*=1-baleen;
            brow*=1-baleen;
            jawDrop*=1-baleen;
            if(Has(Trait.FlushNeck))
            {
                float flush=baleen*neckRank;
                headY=Lerp(headY,baseAxis.y,flush);
                reach*=1-flush;
                arch*=1-flush;
                neckWaist*=1-flush;
            }
        }

        // The rostrum is broad in plan but thin in profile. Its upper and
        // lower contours meet at the chin and widen into the throat pouch.
        void WhaleSection(float z,float a,ref float x,ref float y)
        {
            float u=Clamp01(-z/nose);
            float join=HasSlot(Slot.Tail)?TailJoin():rear;
            float t=Clamp01(z/join);
            float end=HasSlot(Slot.Tail)?1:Sqrt(Max(.000001f,1-Pow(t,10)));
            float k=Lerp(rorqual,baleen,Ease(.04f,.29f,u));
            float side=Cos(a),up=Sin(a);
            float wide=.79f+.054f*Sin(PI*t)-.38f*t*t;
            float deep=.924f+.092f*Sin(PI*t)-.34f*t*t;
            float mid=-.025f+.042f*Sin(PI*t);
            float tip=Sqrt(Max(.000001f,1-Pow(u,7)));
            float taper=Ease(.023f,1.21f,u);
            // A rounded mandibular rim sits outside the upper jaw.
            float lip=Rounded((up-WhaleLip(u))/.128f)*Ease(.12f,.31f,u);
            float opening=.075f*Ease(.08f,.72f,u);
            wide*=tip*(1-.312f*taper+.033f*lip-.124f*Max(0,up)*taper);
            deep*=tip*(1-.705f*Ease(.04f,1.04f,u));
            mid+=.132f*taper-.079f*Sin(PI*u);
            float xx=width*wide*side*(1-.055f*up)*end;
            float yy=mid+height*deep*up*end-opening*tip*(1-up*up);
            x=Lerp(x,xx,k);
            y=Lerp(y,lift+yy,k);
        }

        static float WhaleLip(float u)=>.17f+.135f*Sin(PI*u)-.336f*(1-Ease(.14f,.42f,u));

        Color WhaleCoat(float z,float a)
        {
            float u=Clamp01(-z/nose);
            float y=Sin(a);
            float shade=Ease(-.73f,-.076f,y);
            var back=Mix(Colors.Accent,Colors.Base,shade);
            back=Mix(back,Colors.Ink,.209f*Ease(.29f,.96f,y));
            float throat=Ease(.055f,.43f,u)*Ease(.22f,-.11f,y-WhaleLip(u));
            return Mix(Colors.Base,Mix(back,Colors.Belly,.47f*throat),rorqual);
        }

        void WhaleEyes()
        {
            float rank=L(Trait.BeadEyes);
            float radius=(Lerp(.113f,.041f,baleen)+.047f*rank)*genes.Scale(Modifier.EyeSize);
            for(int i=0;i<2;i++)
            {
                int side=i*2-1;
                int first=mesh.Count;
                float line=-.144f+.033f*genes[Modifier.EyeHeight];
                var seat=Surface((-.132f+.013f*genes[Modifier.EyeSpacing])*nose,side==1?line:PI-line);
                seat.x+=side*.009f;
                var size=new Vector2(radius,radius*.883f);
                var style=genes.Equipped(Slot.Eyes);
                eyes[i]=Lens(side,line,size,style,rank,seat);
                var rotation=LensRotation(seat,line);
                float power=Power(Trait.BeadEyes);
                float lid=radius*(1+.457f*power);
                for(int j=0;j<2;j++)
                {
                    float sign=j==0?1:-1;
                    Vector3 Lid(float t)=>seat+rotation*new Vector3(
                        side*lid*Lerp(-1.63f,1.66f,t),
                        sign*lid*(.94f*Sin(t*PI)+.074f),lid*.024f);
                    mesh.Tube(Lid,t=>Vector2.one*(.291f*lid*Sin(t*PI)),
                        t=>Mix(Colors.Ink,Colors.Base,.61f),_=>head,Finish.Velvet,27,9,Vector3.forward);
                }
                if(power>0)WhaleEyeTrim(side,seat,rotation,lid,power);
                Mount(first,seat,SurfaceTurn(seat,rotation),Vector3.one);
                if(style.HasValue)Bud(style.Value,first,seat);
            }
        }

        // Grow out of the outer canthus, away from the jaw line. The rim
        // stays on the skull while the underlying iris closes in a blink.
        void WhaleEyeTrim(int side,Vector3 seat,Quaternion rotation,float radius,float k)
        {
            var a=genes.AspectOf(Trait.BeadEyes);
            var up=rotation*Vector3.up;
            Vector3 Point(float x,float y,float depth=.08f)=>
                seat+rotation*(new Vector3(side*x,y,-depth)*radius);
            Skin Bind(float t)=>head;
            float scale=.41f+.59f*k;
            if(a==Aspect.Moon)
            {
                Vector3 Arch(float t)=>Point(1.19f+scale*Sin(PI*t),scale*(2.58f*t-1.29f),.18f);
                Vane(a,Arch,Bind,rotation*Vector3.right,radius*.33f,radius*.12f,k);
                Jewel(Point(1.24f,0,.22f),Vector3.one*(.25f*radius*scale),head,a);
                return;
            }
            if(a==Aspect.Storm)
            {
                Vector3 Flash(float t)=>Point(.72f+t*2.64f*scale,
                    scale*(.52f-.17f*t-.57f*PingPong(3*t,1)),.21f);
                Thread(Flash,Bind,radius*.177f*scale,Mid(a),Light(a),Detail.Bolt,12);
                return;
            }
            int rays=a==Aspect.Sun?7:a==Aspect.Fire?2:3;
            for(int j=0;j<rays;j++)
            {
                float angle=Lerp(-.96f,.96f,j/(rays-1f));
                float span=scale*(j%2==0?1.76f:1.08f);
                Vector3 Lash(float t)
                {
                    float r=.94f+t*span;
                    return Point(r*Cos(angle),r*Sin(angle)+(a==Aspect.Fire?.91f*t*t:0),.03f+.18f*t);
                }
                if(a==Aspect.Fire)Blaze(Lash,Bind,up,radius*.39f,k,j,1,false);
                else Vane(a,Lash,Bind,up,radius*(a==Aspect.Sun?.19f:.39f),radius*.156f,k,j,0,false,null,11,8);
            }
            if(a==Aspect.Bloom && k>=.6f)Daisy(Point(1.57f,.08f,.39f),rotation*Vector3.back,.54f*radius*k,head);
        }

        void WhaleFeatures()
        {
            var dark=Mix(Colors.Ink,Hex(0x081527),.69f);
            // A single median ridge leads to the raised splash guard.
            Vector3 Dorsum(float t)=>Surface(-nose*t,PI*.5f);
            mesh.Tube(t=>Dorsum(Lerp(.318f,.962f,t))-Vector3.up*.006f,
                t=>baleen*new Vector2(.058f,.027f)*Pow(Sin(PI*Clamp(t,0,.9999f)),.48f),
                t=>Mix(Colors.Base,Colors.Accent,.35f),_=>head,Finish.Coat,54,12,Vector3.right);
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Guard(float t)
                {
                    float a=t*Tau;
                    return Surface(-nose*(.345f+.067f*Cos(a)),.5f*PI-s*(.071f+.059f*Sin(a)+.027f*Cos(a)));
                }
                mesh.Tube(Guard,t=>Vector2.one*baleen*(.057f+.022f*Cos(t*Tau)),
                    t=>Mix(Colors.Base,Colors.Accent,.24f),_=>head,Finish.Coat,38,12,Vector3.up);
                mesh.Tube(t=>Surface(-nose*Lerp(.306f,.387f,t),PI*.5f-s*(.047f+.047f*t))+
                    Vector3.up*.031f*baleen,t=>Vector2.one*(baleen*.033f*Sin(PI*t)),
                    t=>dark,_=>head,Finish.Velvet,24,9,Vector3.right);
                if(HasSlot(Slot.Mouth))continue;

                Vector3 Lip(float t,float offset)
                {
                    float u=Lerp(.167f,1,1-(1-t)*(1-t));
                    float angle=Asin(WhaleLip(u));
                    var p=Surface(-nose*u,s==1?angle:PI-angle);
                    p.x*=1-.014f*Ease(.68f,.96f,u);
                    p.y+=offset*Ease(1,.89f,t);
                    return p;
                }
                mesh.Tube(t=>Lip(t,-.029f),t=>Vector2.one*(baleen*.033f*Ease(0,.061f,t)*Ease(.994f,.86f,t)),
                    t=>Mix(Colors.Belly,Colors.Base,.33f),_=>head,Finish.Coat,88,10,Vector3.up);
                mesh.Tube(t=>Lip(t,0),t=>Vector2.one*(baleen*.016f*Ease(0,.038f,t)*(1-.29f*t)),
                    t=>dark,_=>head,Finish.Velvet,88,10,Vector3.up);
            }
        }
    }
}
