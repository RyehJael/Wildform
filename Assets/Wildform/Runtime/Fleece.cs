using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        float Nap=>genes[Modifier.FurLength]/20f;

        // A lock begins inside the coat with a narrow root, opens out
        // over the skin and tapers to a point. Pivot with the pad or jaw.
        void Fringe(Vector3 start,Vector3 middle,Vector3 end,Vector3 across,float halfWidth,
            float pearl,Skin support,float phase,int rings=7)
        {
            float sheen=.85f+.092f*Cos(phase);
            var baseColor=Mix(Colors.Base,Colors.Belly,pearl*.24f);
            var tips=Mix(Colors.Base,Colors.Belly,pearl);
            var offset=across.normalized*(halfWidth*.46f*Sin(phase*2));
            mesh.Tube(t=>Curve(start,middle+offset,end,t),
                t=>new Vector2(1,.35f)*(halfWidth*Pow(Clamp01(Sin(PI*t)),.62f)*(1.25f-.73f*t)),
                t=>Shade(Mix(baseColor,tips,Ease(.06f,.79f,t)),sheen+.175f*t),
                _=>support,Finish.Down,rings,5,across,.043f);
        }

        void PawFur(Vector3 toe,Quaternion frame,float w,float h,float d,int joint)
        {
            // Comb the tips over the crown of each toe. The pads still
            // define the contact plane at every width, length and height.
            for(int j=0;j<11;j++)
            {
                float phase=j*2.39996f;
                float f=j/5f-1;
                float edge=Sqrt(1-.75f*f*f);
                float depth=Nap*(.83f+.2f*Cos(phase));
                var root=new Vector3(.65f*w*f,.84f*h,.12f*d);
                var arch=new Vector3(1.24f*w*f,(1.15f-.19f*f*f)*h,-1.31f*d*edge);
                var tip=new Vector3(1.19f*w*f+.22f*w*Cos(phase),h*(.72f-.61f*depth),-d*edge*(1+.16f*depth));
                Fringe(toe+frame*root,toe+frame*arch,toe+frame*tip,frame*Vector3.right,
                    (.296f+.134f*Sin(phase))*w*Nap,.931f*Nap,joint,phase,7);
            }
        }

        void LegFur(Limb limb,int start,int sides,int rings)
        {
            // Use the same ring samples, pigment coordinates and weights as
            // the calf beneath the coat. The knee can flex through the locks.
            float length=Nap;
            int count=89+RoundToInt(109*L(Trait.Fur));
            float scale=Min(.421f,limb.radius*1.4f)*length;
            const int steps=6,corners=4;
            for(int j=0;j<count;j++)
            {
                float phase=j*2.39996f;
                // Shorter wisps break up the front edge. The longer
                // overlapping layers grow down the back of the calf.
                float angle=j%4==0?-PI*Repeat(.618034f*j,1):-.18f+3.5f*Repeat(.618034f*j,1);
                int column=RoundToInt(angle*sides/(2*PI)+sides)%sides;
                float a=column*2*PI/sides;
                var outwards=new Vector3(Cos(a),0,Sin(a));
                var across=new Vector3(-outwards.z,0,outwards.x);
                float rear=Ease(-.35f,.98f,outwards.z);
                float from=.176f+.74f*((j+.5f)/count);
                float to=Min(.987f+.011f*Cos(phase),from+length*(.113f+.094f*rear+.046f*Sin(j*7.31f)));
                float drift=scale*(.124f+.051f*Sin(j*1.41f));
                float span=scale*(.211f+.089f*Cos(phase*4));
                float rise=scale*(.158f+.465f*rear)*(.86f+.3f*Sin(phase*3));
                for(int i=0;i<=steps;i++)
                {
                    float t=i/(float)steps;
                    float station=Lerp(from,to,t);
                    float row=station*rings;
                    int r=(int)row;
                    int first=start+r*sides+column;
                    var seat=Vector3.Lerp(mesh.Position(first),mesh.Position(first+sides),row-r);
                    float shape=Pow(Clamp01(Sin(t*PI)),.63f);
                    float width=span*shape*(1.35f-.75f*t);
                    float ankle=Ease(.86f,.984f,station);
                    float lift=rise*(.51f*Sin(PI*t)+.82f*t)*(1-.91f*ankle)-.044f*(1-t);
                    var center=seat+outwards*lift+across*(span*.61f*Sin(4*t+phase)*t);
                    center.z+=t*t*drift*(1-ankle);
                    center.y-=t*t*scale*(.045f+.153f*rear)*(1-ankle);
                    var skin=LinkSkin(limb,station);
                    int ring=mesh.Count;
                    var tint=Shade(Colors.Base,.946f+.14f*t+.095f*Sin(phase));
                    for(int k=0;k<corners;k++)
                    {
                        float v=k*2*PI/corners;
                        var p=center+width*(across*Cos(v)-outwards*(.33f*Sin(v)));
                        int id=mesh.Point(p,tint,skin,Finish.Leg,outwards.x,outwards.z,station);
                        mesh.BlendNormal(id,outwards,.72f);
                    }
                    if(i>0)mesh.Band(ring-corners,corners);
                }
            }
        }

        void BellyFur()
        {
            // A soft irregular hem below the flank. Keep it above the
            // ground on a low slung animal and follow each spine station.
            float fur=Nap;
            float end=TailJoin()-.17f;
            int count=Clamp(RoundToInt(57*end),54,320);
            for(int i=0;i<count;i++)
            {
                float seed=i*2.39996f;
                float a=-PI*.5f+1.017f*Sin(seed);
                float z=Lerp(.036f,end,(i+.5f)/count);
                var p=Surface(z,a);
                float fall=Min(.426f,Max(0,p.y-.115f))*fur*(.68f+.29f*Cos(seed*5));
                if(fall<.001f)continue;
                var n=new Vector3(Cos(a),Sin(a),0);
                float span=Min((.368f+.126f*Sin(5.46f*i))*fur,end-z+.15f);
                var tip=p+n*fall*.413f+new Vector3(0,-fall*(.43f+.13f*Sin(seed)),span*1.172f);
                var middle=p+n*fall*.89f+Vector3.forward*span*.39f;
                Fringe(p-n*.081f,middle,tip,new Vector3(-n.y,n.x,0),
                    (.084f+.032f*Sin(seed*7))*fur,(.746f+.17f*Cos(seed))*fur,Backbone(z),seed,6);
            }
        }
    }
}
