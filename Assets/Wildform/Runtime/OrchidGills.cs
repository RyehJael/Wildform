using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The ventral ray turns outward, unfurls a lip, then recurves into
        // a trap. All distances are measured from the fitted gill socket.
        // The host's frill hinge, stroke and flexible tip drive the blade.
        void OrchidGill(SurfaceArt art,Vector3 root,Vector3 seat,int sign,float rank,
            float longRay,float seed,int joint,int tip)
        {
            var bloom=new SurfaceArt(genes,Trait.GillFrills,true);
            float size=.56f+.44f*rank;
            float length=genes.Scale(Modifier.FinLength);
            float width=genes.Scale(Modifier.FinWidth);
            float sweep=genes[Modifier.FinSweep]*.052f;
            float p=art.Power;
            float open=Ease(.05f,.81f,p),curl=Ease(.27f,1,p);
            // A squat host grows the same curve in a shallower plane.
            float fall=Clamp(.79f*(seat.y-.52f),.18f,1.58f);
            float outwards=size*Sqrt(length);
            float forward=size*length;
            float gauge=size*width;
            float clear=Max(.21f,.55f-Abs(seat.x));
            float hinge=1.96f+(Has(Trait.Shell)?.22f:0);
            float shoulder=size*(.265f+.32f*curl);
            var elbow=new Vector3(hinge*.621f*outwards,shoulder,-1.047f*forward);
            var bow=new Vector3(hinge*outwards,-.095f*size,-2.21f*forward);
            var endPoint=new Vector3(Lerp(hinge+.18f,clear,curl)*outwards,-fall,-(2.73f+.34f*curl)*forward);
            var liftTangent=new Vector3(1.86f*outwards,.29f*shoulder,-1.29f*forward);
            var bowTangent=new Vector3(.086f*outwards,-.938f*(shoulder+fall),-1.87f*forward);
            var start=root-seat;
            start.x*=sign;
            Vector3 Local(Vector3 v)=>new(sign*v.x,v.y,v.z);
            Vector3 Axis(float t)
            {
                var baseRay=GillLine(bloom,t,1,longRay,seed);
                if(HasLegs && baseRay.y<0)baseRay.y*=.28f;
                baseRay=Vector3.Lerp(start,Vector3.zero,t)+baseRay*size*length;
                // A petiole lifts to a high elbow. Continue the same arc
                // out and forward, then curl the taper back under the bow.
                const float rise=.282f,turn=.586f;
                var target=t<rise?
                    Curve(start,new Vector3(.347f*outwards,.48f*shoulder,-.059f*forward),
                        elbow-liftTangent*rise,elbow,t/rise):
                    t<turn?Curve(elbow,elbow+liftTangent*(turn-rise),bow-bowTangent*(turn-rise),bow,InverseLerp(rise,turn,t)):
                    Curve(bow,bow+bowTangent*(1-turn),endPoint+new Vector3((.39f+.51f*curl)*outwards,
                        -.05f*fall,-.294f*curl*forward),endPoint,InverseLerp(turn,1,t));
                var v=Vector3.Lerp(baseRay,target,open);
                v.z+=sweep*size*Sqrt(length)*t;
                return seat+Local(v);
            }
            Skin Bind(float t)=>new(joint,tip,Ease(.31f,.75f,t));

            // Use one curved cross-section for both surfaces, the reticulate
            // veins and the thorn sockets. The underside rolls away from the
            // ribs, leaving a fine scalloped cutting edge.
            const int rings=110,sides=44;
            const float phase=1.17f;
            float sway=.071f*size;
            var center=new Vector3[rings+1];
            var across=new Vector3[rings+1];
            var face=new Vector3[rings+1];
            var breadth=new float[rings+1];
            var depth=new float[rings+1];
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                center[j]=Axis(t);
                var direction=(Axis(Min(1,t+.002f))-Axis(Max(0,t-.002f))).normalized;
                // A rolled lip exposes the underside in profile. The
                // width turns with the stem, including at its high point.
                float roll=Sin(PI*t);
                var n=new Vector3(-sign*(.15f+.455f*curl*roll),.73f,-.52f-.47f*roll);
                across[j]=Vector3.Cross(direction,n).normalized*sign;
                face[j]=Vector3.Cross(across[j],direction)*sign;
                float petal=Ease(.13f,.47f,t)*(1-Ease(.483f,1,t));
                float flare=1+.066f*Cos(25*t+.7f)+.029f*Sin(41*t);
                var natural=GillWidth(bloom,t);
                float neck=.111f*(1-t);
                breadth[j]=gauge*Lerp(natural.x,neck+(.176f+.165f*curl)*petal*flare,open);
                depth[j]=gauge*Lerp(natural.y,.084f*(1-t)+.064f*petal,open);
            }

            Vector3 Point(int j,float u,float v)
            {
                float t=j/(float)rings;
                float rim=u*u;
                float fluting=.073f*Cos(8*u-4*t)+rim*(.19f+.079f*Sin(31*t+2*u));
                float cup=fluting+.21f*u*Sin(14*t)+.021f*Cos(19*u+7*t);
                float edge=1+.041f*curl*rim*Cos(49*t+2*u);
                return center[j]+across[j]*(u*edge*breadth[j])+
                    face[j]*(v*depth[j]+cup*breadth[j]*open);
            }
            var wine=Hex(0x490c2c);
            var garnet=Hex(0x93244a);
            var blush=Hex(0xd6698b);
            var ivory=Hex(0xfff4dc);
            var pink=Hex(0xffd6da);
            Color Petal(float t,float u,float v,float angle)
            {
                float ridge=Ease(.21f,0,Abs(u));
                float grain=.5f+.5f*Cos(23*u+2*Sin(28*t+4*u)+4*t);
                float mottle=.5f+.5f*Cos(8*u-15*t+.8f*grain);
                float fleck=Ease(.63f,1,Cos(27*u+5*t)*Cos(51*t+u*7));
                float tipDye=Ease(.72f,1,t);
                var color=Mix(ivory,pink,.39f+.39f*mottle+.18f*u);
                color=Mix(blush,color,Ease(.03f,.32f,t)*(.83f+.1f*grain));
                color=Mix(color,garnet,.84f*Ease(-.70f,-1,u)+.45f*tipDye+.2f*ridge);
                color=Mix(color,wine,.51f*Ease(.87f,1,t)+.44f*fleck*Ease(.48f,.23f,t));
                color=Shade(color,.75f+.094f*mottle+.063f*grain+.058f*Abs(u));
                if(v<0)color=Mix(color,blush,.31f);
                return Mix(GillTone(bloom,t,angle,false),color,Ease(.02f,.82f,p));
            }
            int blade=mesh.Count;
            for(int j=0;j<=rings;j++)
            {
                int row=mesh.Count;
                float t=j/(float)rings;
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides,u=Cos(angle),v=Sin(angle);
                    mesh.Point(Point(j,u,v),Petal(t,u,v,angle),Bind(t),Finish.Petal,u,v,t);
                }
                if(j>0)mesh.Band(row-sides,sides,sign>0);
            }
            mesh.Pole(blade+rings*sides,sides,(center[rings]-center[rings-1]).normalized);
            DetailRange(blade,Detail.Side,phase,sway);

            // Trace a dark keel on both faces. Smaller veins divide as
            // they approach the margin and share the blade's ripple.
            Vector3 OnBlade(float t,float u,float surface)
            {
                int j=Min(rings-1,(int)(t*rings));
                float v=surface*Sqrt(Max(0,1-u*u));
                return Vector3.Lerp(Point(j,u,v),Point(j+1,u,v),t*rings-j);
            }
            void Vein(float a,float b,float delta,float radius,float surface=1,float offset=0)
            {
                int first=mesh.Count;
                Vector3 Trace(float k)
                {
                    float t=Lerp(a,b,k);
                    float u=.053f*Sin(11*t+seed)+Lerp(offset,delta,k*(.51f+.49f*k));
                    return OnBlade(t,u,surface);
                }
                mesh.Tube(Trace,k=>Vector2.one*(radius*open*Sqrt(gauge)*(1-k*k)*Ease(0,.07f,k)),
                    k=>Mix(garnet,blush,k*.83f),k=>Bind(Lerp(a,b,k)),Finish.Petal,delta==0?66:16,6);
                DetailRange(first,Detail.Side,phase,sway,a,b);
            }
            Vein(.012f,.961f,0,.012f);
            Vein(.047f,.945f,0,.0085f,-1);
            for(int i=0;i<5;i++)
            {
                float t=.134f+.114f*i;
                Vein(t,t+.275f,.91f,.0078f);
                Vein(t+.056f,t+.26f,-.83f,.0067f);
                Vein(t+.138f,t+.221f,.83f,.0047f,1,.344f);
                Vein(t+.081f,t+.313f,.88f,.005f,-1);
                Vein(t+.032f,t+.278f,-.91f,.0046f,-1);
            }
            // Teeth develop outward from the throat as the blade unwinds.
            // Each is broad at its insertion and hooked toward the tip.
            int teeth=5+genes[Trait.GillFrills];
            for(int i=0;i<teeth;i++)
            {
                float lane=i/(float)(teeth-1);
                float t=.365f+.56f*lane+.006f*Sin(2.4f*i);
                int j=RoundToInt(t*rings);
                var bed=Point(j,-.91f,0);
                var outDir=-across[j];
                var along=(center[j+1]-center[j-1]).normalized;
                float emerge=Ease(.13f+.46f*lane,.55f+.45f*lane,p);
                float taper=(1-.69f*lane)*(.94f+.11f*Cos(5.4f*i));
                float height=gauge*taper*(.041f+.197f*emerge);
                var heel=Point(j,-1,0);
                var bend=heel+(outDir*.86f-along*.141f)*height;
                var end=heel+(outDir*.84f+along*.525f+face[j]*.058f)*height;
                float thick=height*(.273f+.056f*curl);
                int first=mesh.Count;
                mesh.Tube(k=>Curve(bed,bend,end,k),
                    k=>new Vector2(1,.66f)*thick*(1-k)*(1-.29f*k),
                    k=>Mix(Mix(garnet,blush,k),ivory,.77f*k*k),
                    _=>Bind(j/(float)rings),Finish.Petal,11,9,along);
                DetailRange(first,Detail.Side,phase,sway,j/(float)rings,j/(float)rings);
            }
        }
    }
}
