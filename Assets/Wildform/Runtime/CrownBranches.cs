using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void ForeheadHorn()
        {
            int first=mesh.Count;
            int firstJoint=pivots.Count;
            float spiral=L(Branch.SpiralHorn), fork=L(Branch.ForkedHorn);
            float level=L(Trait.Horn);
            float h=.194f+.646f*level+.42f*spiral+.404f*fork;
            float w=.078f+.071f*level-.008f*spiral+.024f*fork;
            var seat=Surface(-(Has(Trait.ManyEyes)?.408f:.621f)*nose,PI*.5f);
            var rot=Quaternion.Euler(-21,0,0);
            mesh.Oval(seat-Vector3.up*.025f,new Vector3(w*1.33f,.104f,w*1.36f),
                Mix(Colors.Base,Colors.Accent,.31f),head,Finish.Satin,rot,30,14);
            float mature=spiral+fork>0?0:Ease(.2f,1,level);
            Vector3 Shaft(float t)=>seat+new Vector3(0,h*t-.066f,
                -.33f*h*t-.114f*spiral*t*t-.056f*fork*t*t+
                mature*h*(.185f*Sin(PI*t)-.143f*t*t*t));
            Color baseTint=Mix(Bone,Colors.Ink,.417f);
            Color tip=Mix(Bone,Colors.Glow,.32f);
            if(fork>0)
            {
                // A shared shaft swells just below the crotch, then the two
                // prongs diverge along the tangent of the same shaft.
                float split=.554f-.173f*fork;
                var root=Shaft(split);
                float spread=(.186f+.257f*fork)*(HasSlot(Slot.Ears)?.788f:1);
                float radius=w*(.718f+.079f*fork);
                if(genes.AspectRank(Trait.Horn)>0)
                    HornStock(Shaft,split,w);
                else mesh.Tube(t=>Shaft(t*(split+.149f)),
                    t=>Vector2.one*w*(1-.286f*t+.093f*Sin(PI*t*3)*t)*(1-Ease(.692f,1,t)),
                    t=>Mix(baseTint,Bone,.754f*t),_=>head,Finish.Enamel,30,26);
                for(int side=-1;side<=1;side+=2)
                {
                    int s=side;
                    Vector3 Prong(float t)=>Curve(root,
                        Shaft(split+.118f)+Vector3.right*(s*spread*.094f),
                        Shaft(.709f)+Vector3.right*(s*spread*1.133f),
                        Shaft(1)+new Vector3(s*spread,0,-.071f*fork),t);
                    if(genes.AspectRank(Trait.Horn)>0)CarveHorn(HornForm.Fork,Prong,radius,h*(1-split),s);
                    else mesh.Tube(Prong,t=>new Vector2(1,1.094f)*radius*Pow(1-t,.704f)*Lerp(.44f,1,Ease(0,.16f,t)),
                        t=>Mix(Bone,tip,t),_=>head,Finish.Enamel,32,22,Vector3.right,0,
                        (t,a)=>Mix(Mix(baseTint,Bone,.565f+.435f*t),Gold,
                            Ease(.702f,1,t)+.179f*Pow(Max(0,Sin(a)),7)));
                }
            }
            else if(genes.AspectRank(Trait.Horn)>0)
                CarveHorn(spiral>0?HornForm.Spiral:HornForm.Lance,Shaft,w,h,1);
            else
            {
                float twist=spiral>0?.071f+.048f*spiral:0;
                Color Pigment(float t,float a)
                {
                    if(spiral==0)
                    {
                        float ring=Ease(.191f,.884f,Cos((3+genes[Trait.Horn])*2*PI*t-.73f*Sin(a)));
                        float grain=Pow(Abs(Cos(4*a+t*2.4f)),9);
                        var dentine=Mix(baseTint,Bone,Ease(0,.694f,t));
                        var horn=Mix(dentine,Colors.Ink,mature*ring*Ease(.727f,.361f,t)*.394f);
                        return Mix(horn,Gold,mature*(.327f*grain+.721f*Ease(.691f,.937f,t)));
                    }
                    float ridge=Ease(.33f,1,-Sin(3*a-t*PI*7));
                    return Mix(Bone,Gold,(.198f+.201f*spiral)*ridge+.39f*Ease(.6f,1,t));
                }
                // The single horn develops a compressed cutting edge and a
                // stack of basal growth rings. Keep the spiral path smooth.
                float Profile(float t)=>w*Pow(1-t,.772f-.166f*mature)*
                    (1-mature*.149f*Cos((3+genes[Trait.Horn])*2*PI*t)*Ease(.659f,.369f,t));
                mesh.Tube(Shaft,t=>new Vector2(1-.349f*mature*t,1+.377f*mature)*Profile(t),
                    t=>Mix(Bone,tip,t),_=>head,Finish.Enamel,56,32,Vector3.right,twist,Pigment);
                if(mature>.5f)
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        int s=side;
                        mesh.Tube(t=>Shaft(.086f+.437f*t)+new Vector3(s*w*(.665f+.462f*t),0,w*(.567f*t-.039f)),
                            t=>new Vector2(.323f,.712f)*w*Pow(1-t,.649f),
                            t=>Mix(baseTint,Gold,t),_=>head,Finish.Enamel,18,10);
                    }
                }
                if(spiral>0)
                    mesh.Tube(t=>Shaft(.04f+t*(.038f+.028f*spiral)/h),
                        t=>Vector2.one*(w*1.079f+.008f*Sin(PI*t)),
                        _=>Gold,_=>head,Finish.Gold,8,28);
            }
            // Mount the entire fork in one frame to preserve the two prongs
            // even when the nose below it is very long and narrow.
            float scale=Lerp(1,skullHeight,.537f);
            Mount(first,seat,Quaternion.Euler(-10,0,0),new Vector3(skullWidth,scale,scale),firstJoint);
            Bud(Trait.Horn,first,seat);
        }

        void CombFeeler(int side,int joint,Vector3 start,float h,float rank)
        {
            float length=h*(1.103f+.276f*rank);
            var bend=start+new Vector3(side*.093f,.817f,-.21f)*length;
            var tip=start+new Vector3(side*.517f,.903f,-.488f)*length;
            Vector3 Path(float t)=>Curve(start,bend,tip,t);
            var shaft=Mix(Colors.Base,Colors.Ink,.584f);
            mesh.Tube(Path,t=>Vector2.one*(.048f-.039f*t),
                t=>Mix(Colors.Base,shaft,Ease(0,.33f,t)),t=>new Skin(head,joint,Ease(0,.239f,t)),
                Finish.Satin,32,14);
            int count=6+2*genes[Branch.FanFeelers];
            for(int j=0;j<count;j++)
            {
                float f=j/(float)(count-1);
                float t=.244f+.693f*f;
                var socket=Path(t);
                float fan=(.234f+.242f*rank)*(.368f+.632f*Pow(Sin(PI*(.001f+.998f*f)),.736f));
                for(int dir=-1;dir<=1;dir+=2)
                {
                    float reach=dir<0?Min(fan,Abs(socket.x)*.789f):fan;
                    var root=socket+new Vector3(side*dir,-.298f*dir,-.016f)*reach*.564f;
                    var end=socket+new Vector3(.916f*side*dir,.476f-.336f*dir,-.206f)*reach;
                    mesh.Tube(q=>Curve(socket,root,end,q),q=>new Vector2(.022f,.013f)*Pow(1-q,.649f),
                        q=>Mix(Mix(shaft,Colors.Accent,q),Colors.Glow,Ease(.69f,1,q)),
                        _=>joint,Finish.Satin,13,8,Vector3.up);
                }
            }
            mesh.Oval(tip,Vector3.one*.032f,Colors.Glow,joint,Finish.Gold);
        }

        readonly int[] lures=new int[2];
        void BeaconFeeler(int side,int i,int joint,Vector3 start,float h,float rank)
        {
            // The bulb hangs from a second pivot at the free end. The glossy
            // cap, pale core and lower droplet swing as a single weight.
            float length=h*(1.043f+.386f*rank);
            var end=start+new Vector3(side*.317f,.611f,-.905f)*length;
            var a=start+new Vector3(-.06f*side,1.146f,-.097f)*length;
            var b=end+new Vector3(-.094f*side,.719f,.063f)*length;
            Color dark=Mix(Colors.Ink,Colors.Base,.288f);
            mesh.Tube(t=>Curve(start,a,b,end,t),t=>Vector2.one*(.052f-.032f*Sin(PI*.716f*t)),
                t=>Mix(Colors.Base,dark,Ease(.052f,.791f,t)),t=>new Skin(head,joint,Ease(0,.189f,t)),
                Finish.Satin,42,16);
            int bulb=lures[i]=Joint("Lure "+i,end,joint);
            float r=.097f+.079f*rank;
            var center=end-Vector3.up*(1.063f*r);
            mesh.Oval(center,new Vector3(r,1.26f*r,r),Mix(Colors.Glow,Color.white,.656f),
                bulb,Finish.Gold,default,28,20,Colors.Glow);
            mesh.Tube(t=>end+Vector3.up*((.173f-.704f*t)*r),
                t=>Vector2.one*r*(.289f+.637f*Ease(0,.877f,t)),
                t=>Mix(dark,Gold,Ease(.69f,.907f,t)),_=>bulb,Finish.Enamel,16,22);
            mesh.Oval(center-Vector3.up*(1.228f*r),new Vector3(.274f,.44f,.274f)*r,
                Colors.Glow,bulb,Finish.Gold,default,16,10,Colors.Accent);
        }
    }
}
