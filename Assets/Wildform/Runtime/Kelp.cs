using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A swept, split ear with a tall upper margin and a second
        // listening vane. Both unfold from the same flexible ear socket.
        void KelpPinna(int side,Vector3 seat,int joint,float rank,SurfaceArt art)
        {
            float p=art.Power,open=Ease(.09f,.97f,p);
            float size=height*(.61f+1.34f*rank);
            float lift=.41f+.54f*rank;
            int blades=1+(p>.2f?1:0)+(p>.4f && rank>.2f?1:0)+(p>.6f && rank>.6f?1:0);
            for(int n=0;n<blades;n++)
            {
                float phase=n*2.1f+.57f*side;
                float row=n==0?1:n==1?.71f:n==2?.54f:.38f;
                Vector3 root=seat+new Vector3(-.09f*side,-.08f,.017f);
                Vector3 Axis(float t)
                {
                    float arch=Sin(PI*t);
                    float reach=t*row*(.38f+1.08f*open);
                    float height=t*(1-.118f*n)*(lift+.23f-.49f*open);
                    height+=.13f*arch+.113f*Sin(8*t+phase)*t;
                    height-=open*t*(n==1?.36f:n==2?.53f:n==3?.12f:-.255f);
                    float spread=t*(.32f+.078f*n)+.064f*arch;
                    float curl=Ease(.66f,1,t)*open*rank;
                    height+=.15f*curl*Sin(11*t-6.9f);
                    reach+=.157f*curl*Cos(11*t-6.9f);
                    return root+size*new Vector3(side*spread,height,reach);
                }
                int first=KelpBlade(Axis,t=>new Skin(head,joint,Ease(0,.21f,t)),
                    new Vector3(side*.47f,.93f,-.18f),size*(.165f+.068f*rank)*row,
                    phase,p,n>1?.96f:1-.94f*open,44,26);
                DetailRange(first,Detail.Pinna,phase,.055f*size);
            }
            // A lower lip of the ear cups the gill cover. Unlike the
            // streaming lobes, these grow downward and fold toward the jaw.
            for(int n=0;n<Min(3,genes[Trait.LongEars]-1) && p>.24f+.15f*n;n++)
            {
                float k=Ease(.16f+.15f*n,.87f,p);
                float f=n*.5f;
                var anchor=seat+new Vector3(side*.013f,-.22f,.04f);
                Vector3 Fold(float t)
                {
                    float wave=Sin(PI*t);
                    var v=new Vector3(side*(.04f+.11f*wave+.16f*t),-.08f-t*(.66f+.35f*f),
                        .54f*f*t+.23f*wave-.19f*t*t);
                    return anchor+v*(size*k);
                }
                int first=KelpBlade(Fold,t=>new Skin(head,joint,Ease(.03f,.49f,t)),
                    Vector3.forward+Vector3.right*(side*.14f),size*k*(.131f+.039f*f),
                    n*1.39f+side*.1f,p,.85f-.32f*f,33,22);
                DetailRange(first,Detail.Pinna,n*1.23f,.021f*size);
            }
            if(p>.51f)
                for(int j=0;j<1+(rank>.67f && p>.8f?1:0);j++)
                {
                    var end=seat+size*new Vector3(side*(.39f+.088f*j),.101f-.12f*j,.61f+.19f*j);
                    int first=KelpPearl(seat,end,size*(.046f+.024f*j)*p,joint,side+.3f*j);
                    DetailRange(first,Detail.Helix,j,.031f*size);
                }
        }

        // The lamina and its branching ribs share one transported frame.
        // A narrow stalk opens into a corrugated blade. At the free end
        // the two margins shrink at different rates and roll around the rib.
        int KelpBlade(Func<float,Vector3> axis,Func<float,Skin> bind,Vector3 across,
            float halfWidth,float phase,float power,float shade=0,int rows=42,int sides=24,bool ribs=true)
        {
            int first=mesh.Count;
            float green=Clamp01(shade);
            var rim=Mix(Hex(0xffeb94),Hex(0xc5c951),green);
            var vein=Mix(Hex(0x994012),Hex(0x103732),green);
            var dark=Mix(Hex(0x863712),Hex(0x073234),green);
            var light=Mix(Hex(0xffca28),Hex(0x9ba431),green);
            var amber=Mix(Hex(0xd87713),Hex(0x446322),green);
            var stem=Mix(Hex(0x29452c),Hex(0x07312c),green);
            var centers=new Vector3[rows+1];
            var spans=new Vector3[rows+1];
            var normals=new Vector3[rows+1];
            float curl=.33f+.67f*power;
            for(int j=0;j<=rows;j++)
            {
                float t=j/(float)rows;
                var p=axis(t);
                var forward=(axis(Min(1,t+.004f))-axis(Max(0,t-.004f))).normalized;
                if(forward.sqrMagnitude<.3f)forward=Vector3.forward;
                across=Vector3.ProjectOnPlane(across,forward);
                if(across.sqrMagnitude<.0001f)
                    across=Vector3.Cross(forward,Abs(forward.y)<.75f?Vector3.up:Vector3.right);
                across.Normalize();
                float roll=curl*(.38f*Sin(7*t+phase)+.26f*Sin(13*t-.8f*phase)+.74f*t*t);
                var x=Cos(roll)*across+Sin(roll)*Vector3.Cross(forward,across);
                var y=Vector3.Cross(forward,x);
                float w=Pow(Max(0,Sin(PI*t)),.8f)*(1-.23f*t+.18f*Sin(5*t-.62f));
                float span=halfWidth*(.069f*(1-t)+w*(.65f+.35f*power));
                span=Max(.00025f,span);
                centers[j]=p;
                spans[j]=x*span;
                normals[j]=y*span;
                int start=mesh.Count;
                var skin=bind(t);
                float depth=.29f*Ease(.27f,0,t)+.046f;
                float turn=Ease(.12f,.5f,t);
                for(int k=0;k<sides;k++)
                {
                    float a=2*PI*k/sides,u=Cos(a),v=Sin(a),e=Abs(u);
                    float ruffle=Sin(23*t+phase+2.4f*u)+.53f*Sin(48*t+6*u+phase);
                    float dent=Pow(Max(0,Sin(42*t+4.1f*u+phase)),8);
                    float hem=Ease(.72f,.998f,e);
                    float flap=(.152f*ruffle-.192f*dent)*hem*curl*turn;
                    float rib=Rounded(u/.108f);
                    float lattice=Abs(Sin(20*t-4.2f*e+.76f*Sin(5*e+9*t)+.36f*phase));
                    float cell=Pow(lattice,3);
                    float cup=KelpFold(t,u,phase,curl);
                    float h=cup+v*(depth+.073f*rib+.029f*cell);
                    var point=p+span*(x*u*(1+flap)+y*h);
                    float gleam=.5f+.5f*Sin(11*t+4*u+phase+1.9f*Sin(4*u));
                    var tissue=Mix(amber,light,.16f+.47f*gleam+.39f*cell);
                    tissue=Mix(tissue,dark,.52f*Ease(.07f,.91f,e)+.18f*(1-cell));
                    tissue=Mix(tissue,vein,.81f*rib);
                    tissue=Mix(tissue,rim,(.9f-.33f*dent)*Ease(.92f,.999f,e));
                    tissue=Mix(stem,tissue,Ease(.008f,.276f,t));
                    mesh.Point(point,tissue,skin,Finish.Petal,u,v,t);
                }
                if(j>0)mesh.Band(start-sides,sides);
                if(j==rows)mesh.Pole(start,sides,forward);
            }

            // Small leaflets carry a raised keel in the tissue itself.
            // On the larger blades trace the lateral veins on both faces.
            if(!ribs || rows<30 || halfWidth<.14f)return first;
            void Trace(float begin,float end,float limit,int face,float radius)
            {
                int cuts=limit==0?rows:Max(7,rows/5);
                for(int i=0;i<=cuts;i++)
                {
                    float a=i/(float)cuts,t=Lerp(begin,end,a);
                    float u=limit*SmoothStep(0,1,a);
                    float f=t*rows;
                    int j=Min(rows-1,(int)f);
                    float h=KelpFold(t,u,phase,curl)+face*Sqrt(Max(0,1-u*u))*
                        (.29f*Ease(.27f,0,t)+.053f+.073f*Rounded(u/.108f));
                    var x=Vector3.Lerp(spans[j],spans[j+1],f-j);
                    var y=Vector3.Lerp(normals[j],normals[j+1],f-j);
                    var p=Vector3.Lerp(centers[j],centers[j+1],f-j)+x*u+y*h;
                    int at=mesh.Count;
                    var skin=bind(t);
                    for(int k=0;k<5;k++)
                    {
                        float angle=k*(2*PI/5),c=Cos(angle),s=Sin(angle);
                        var tint=Mix(vein,rim,(.23f+.71f*Max(0,face*s))*(.87f+.13f*a));
                        mesh.Point(p+(x*c+y*s)*(radius*(1-.85f*a)),tint,skin,Finish.Petal,u,face,t);
                    }
                    if(i>0)mesh.Band(at-5,5);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                Trace(.01f,.96f,0,side,.046f);
                for(int j=0;j<8;j++)
                {
                    float a=.062f+.076f*j+.013f*Sin(j+phase);
                    Trace(a,a+.26f+.051f*Cos(phase+j),j%2==0?.88f:-.87f,side,.028f);
                }
            }
            return first;
        }

        static float KelpFold(float t,float u,float phase,float curl) =>
            u*u*(.215f+.133f*Sin(9*t+phase)+.21f*curl*Sin(18*t+phase+2*u))
            +u*.079f*Cos(8*t+phase)+.051f*Sin(12*u+4*t);

        // The pneumatocyst narrows into its stalk. The pale crescent is
        // the top of the sac, with a band of gold along the submerged rim.
        int KelpPearl(Vector3 basePoint,Vector3 tip,float radius,Skin bind,float phase)
        {
            int first=mesh.Count;
            var stem=tip-basePoint;
            var axis=stem.normalized;
            if(axis.sqrMagnitude<.1f)axis=Vector3.up;
            var x=Vector3.Cross(axis,Abs(axis.y)>.86f?Vector3.right:Vector3.up).normalized;
            var y=Vector3.Cross(axis,x);
            var bend=radius*(x*Sin(phase)+y*Cos(phase))*.57f;
            for(int j=0;j<=17;j++)
            {
                float u=Clamp01((j-6)/11f);
                float t=Min(1,j/6f);
                float h=Cos(PI*u);
                float r=Lerp(.133f,.094f,t)*(1-u)+Max(.002f,Sin(PI*u)*(.86f-.26f*h));
                var p=basePoint+t*(stem-axis*radius*1.4f)+bend*(4*t*(1-t))+axis*(radius*1.4f*(1-h));
                var ink=Mix(Hex(0x285037),Hex(0xfeca4f),t);
                ink=Mix(ink,Hex(0x286099),Ease(0,.32f,u));
                ink=Mix(ink,Hex(0x88e3ff),Ease(.31f,.77f,u));
                int start=mesh.Count;
                for(int k=0;k<12;k++)
                {
                    float a=k*PI/6,c=Cos(a),s=Sin(a);
                    float edge=Rounded((u-.71f)*9)*Max(0,Sin(a+phase));
                    mesh.Point(p+(x*c+y*s)*(radius*r),Mix(ink,Hex(0xf8ffff),edge),bind,
                        u>.51f?Finish.Luminous:Finish.Enamel,c,s,j/17f);
                }
                if(j>0)mesh.Band(start-12,12);
            }
            mesh.Pole(mesh.Count-12,12,axis);
            return first;
        }
    }
}
