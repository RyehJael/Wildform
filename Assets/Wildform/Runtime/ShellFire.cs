using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Hot seams open between the folds. A Phoenix carries them out
        // into long swept vanes. A Caldera welds the banks into one crater.
        void ShellFire(ShellForm f)
        {
            float volcano=f.Path==AspectBranch.Caldera?f.P:0;
            float phoenix=f.Path==AspectBranch.Phoenix?f.P:0;
            float k=f.K,thorn=f.Thorn,plates=f.Plate;
            float h=f.H*(.32f+.68f*k);
            float width=Min(f.W,1.65f*f.H);
            int rows=2+RoundToInt(k*(3+plates*3));
            float grow=k*(1-.96f*volcano);
            Color coal=Hex(0x301327),red=Hex(0xa61b23),heart=Hex(0xff7214),gold=Hex(0xffee8a);
            for(int side=-1;side<=1;side+=2)
            for(int j=0;j<rows;j++)
            {
                float u=(j+.62f)/(rows+.27f);
                float mid=Sin(PI*u);
                float flicker=Sin(4.17f*j);
                int layers=1+(k>=.4f?1:0)+(k>=.8f && plates==0?1:0);
                for(int row=0;row<layers;row++)
                {
                    float r=(row+.33f)/layers;
                    float phase=5*u+side+r*8;
                    float root=r*.87f;
                    float size=(.68f+.41f*mid)*(.94f+.17f*flicker);
                    float height=h*grow*size*(1-.53f*r)*(.95f+thorn*.62f+phoenix*(.42f+1.03f*mid)-.19f*plates);
                    height*=1-.49f*phoenix*Ease(.63f,1,u);
                    float span=(f.Sea?1.14f:1)*width*grow*(f.Crowded?.57f:1);
                    float reach=span*(.18f+.24f*r+phoenix*(.63f+.55f*mid))*(1-.41f*thorn);
                    float breadth=Max(.014f,Min(.27f*width,f.D*1.21f/rows)*(.94f+.39f*plates-.34f*thorn)*(1-.34f*phoenix))*grow;
                    float lean=(f.Sea?.35f:.17f)+phoenix*(.64f+.73f*u);
                    float tail=Min(f.D*.71f,h)*(lean+.23f*(1-phoenix))*grow;
                    Vector3 Plume(float t)
                    {
                        float curve=Sin(PI*t);
                        float curl=Sin(2*PI*t-.51f+.67f*flicker)*t*(1-.72f*thorn);
                        var seat=f.At(u,side*(root+.14f*curve*plates));
                        return seat+new Vector3(-side*reach*(t+.21f*curve+.61f*curl),
                            height*(t+.18f*curve-.056f*curl)-.047f*(1-t),
                            tail*(t*t+.154f*Sin(2*PI*t+phase)*t));
                    }
                    int first=mesh.Count;
                    mesh.Tube(Plume,t=>{
                        float lobe=Pow(1-t,1.08f)*(1.05f+.76f*Sin(PI*t))*(1+.17f*Sin(11*t+phase));
                        return new Vector2(breadth,.071f*h*grow*(1+.45f*plates))*lobe;
                    },t=>Mix(red,gold,t),t=>Backbone(Plume(t).z),Finish.Petal,19,12,Vector3.forward,0,(t,a)=>{
                        float edge=Abs(Cos(a));
                        var c=Mix(Mix(coal,red,Ease(-.08f,.38f,t)),heart,Ease(.26f,.88f,t));
                        float vein=Max(.78f*Pow(edge,7),Ease(.56f,.03f,edge));
                        c=Mix(c,Hex(0xd70e4d),phoenix*.58f*Ease(.94f,.27f,t));
                        return Mix(c,gold,vein*(.59f+.23f*t)*Ease(.02f,.47f,t)+.81f*Ease(.61f,1,t));
                    });
                    float sway=(.115f+.045f*phoenix)*grow*h;
                    ShellMark(first,phase,sway,.27f+.17f*r);
                    if(k<.6f || volcano>.6f)continue;
                    // A fine returning flame branches from the bright fold.
                    // Its root and the large vane move in phase.
                    Vector3 Tongue(float v)
                    {
                        var on=Plume(.31f+.69f*v);
                        float q=Sin(PI*v);
                        return on+new Vector3(side*reach*(.23f*q-.14f*v),
                            height*(.16f*v+.074f*q),breadth*(.79f*q+.85f*v));
                    }
                    first=mesh.Count;
                    mesh.Tube(Tongue,v=>new Vector2(.42f,.18f)*breadth*(.76f+.63f*phoenix)*
                        Pow(1-v,.78f)*(.43f+Sin(PI*v)),v=>Mix(heart,gold,v),
                        v=>Backbone(Tongue(v).z),Finish.Petal,13,7,Vector3.forward);
                    DetailRange(first,Detail.Shell,19+.99f*Repeat(phase/(2*PI),1),sway,.31f,1);
                }
            }
            if(volcano>0) CalderaShell(f,volcano);
        }

        void CalderaShell(ShellForm f,float p)
        {
            float h=f.H,thorn=f.Thorn,plates=f.Plate;
            float height=h*p*(.96f+.16f*thorn-.16f*plates);
            float mouth=(.23f+.21f*p+.073f*plates-.041f*thorn)*(f.Sea?.91f:1);
            float w=f.W,d=f.D;
            float slope=Min(w,d);
            var center=f.Center+Vector3.forward*(f.Sea?-.067f*d:.019f*d);
            Color soot=Hex(0x1c1527),basalt=Hex(0x53313c),crust=Hex(0x912c1c);
            Color red=Hex(0xe62209),orange=Hex(0xff700c),yellow=Hex(0xffda4a);
            const int sides=112;
            float Wall(float a)=>.97f+.047f*Sin(5*a+.8f)+.034f*Sin(13*a)+.024f*Cos(23*a)+
                thorn*(.117f*Sin(7*a)+.077f*Cos(14*a));
            Vector3 Lip(float a)
            {
                float size=mouth*(1+.081f*Sin(3*a)+.063f*Cos(7*a));
                return center+new Vector3(w*size*Cos(a),height*Wall(a),d*size*Sin(a));
            }
            Vector3 Bank(float a,float t)
            {
                float radius=Lerp(mouth,.994f,t);
                var lip=Lip(a);
                float cliff=Sin(t*PI);
                var strike=RadialBlade(a);
                float ledge=Sin(PI*(t*10+.13f*Sin(4*a)));
                float groove=.039f*Sin(13*a+t)+.017f*Sin(37*a-t);
                var ground=f.At(.5f+.477f*radius*strike.z,-radius*strike.x);
                float fall=Lerp(Pow(t,.83f),t,.43f*plates);
                // On plated shells the front of each old scute becomes
                // a jutting sill. Both the lava and the rock traverse it.
                float ledges=plates*(.071f*ledge+.025f*Sin(PI*20*t))*(.81f+.22f*Cos(6*a));
                var point=Vector3.Lerp(lip,ground,fall);
                point.y=ground.y+(lip.y-ground.y)*Pow(1-t,1.51f)+
                    height*cliff*(groove*1.5f+ledges+.09f*thorn*Sin(9*a))-.048f*t*t*t;
                point.x=Lerp(lip.x,w*strike.x*radius,cliff)*(1-t)+ground.x*t;
                point.z=Lerp(lip.z,center.z+strike.z*d*radius,cliff)*(1-t)+ground.z*t;
                float shelf=Pow(.5f-.5f*Cos(8*PI*t+.21f*Sin(6*a)),2);
                point+=strike*(plates*cliff*shelf*slope*.174f*p);
                return point;
            }

            // Radial rings run from a sunken, glowing lake, up the inner
            // cliff and over the broken rim. The skirt sinks into the
            // basalt folds. Each ring follows the spine.
            const int lake=8,rim=13,end=rim+32;
            int first=mesh.Count;
            for(int i=0;i<=end;i++)
            {
                if(i==lake+1){DetailRange(first,Detail.Lava);first=mesh.Count;}
                float t=(i-rim)/(float)(end-rim);
                for(int j=0;j<sides;j++)
                {
                    float a=2*PI*j/sides;
                    var lip=Lip(a);
                    Vector3 point;
                    Color tint;
                    float u=i/(float)lake;
                    if(i<=rim)
                    {
                        var pool=Vector3.Lerp(center,lip,.79f*Min(1,u));
                        pool.y=center.y+height*(.855f+.008f*Min(u,1)*Cos(3*a+6*u));
                        point=Vector3.Lerp(pool,lip,Max(0,(i-lake)/(float)(rim-lake)));
                        tint=i<=lake?Mix(yellow,orange,u*.71f):Mix(red,soot,Ease(lake,rim-1,i));
                        if(i==rim)tint=crust;
                    }
                    else
                    {
                        point=Bank(a,t);
                        float col=Cos(19*a+2.12f*t)+.57f*Sin(7*a-.82f*t);
                        float strata=Pow(.5f-.5f*Cos(8*PI*t+.21f*Sin(6*a)),3);
                        tint=Mix(soot,basalt,.47f+.34f*col+.26f*Cos(10*PI*t)*plates);
                        tint=Mix(tint,Hex(0xa36453),strata*.72f*plates);
                        tint=Mix(tint,red,.71f*Ease(.096f,0,t));
                    }
                    mesh.Point(point,tint,Backbone(point.z),Finish.Stone,Cos(a)*u,Sin(a)*u,i<=lake?u:Clamp01(t));
                }
                if(i>0)mesh.Band(mesh.Count-2*sides,sides);
            }
            ShellMark(first,0,0,.02f);

            // A branching lava stream is sampled on the very same radial
            // surface as the rock, including across every plated terrace.
            void River(float angle,float start,float stop,float branch,float breadth)
            {
                const int divisions=36,rails=9;
                int from=mesh.Count;
                for(int i=0;i<=divisions;i++)
                {
                    float v=i/(float)divisions;
                    float t=Lerp(start,stop,v);
                    float a=angle+t*(.169f*Sin(10*t+angle)+.089f*Sin(24*t+angle*3))+branch*v;
                    float spread=breadth*(1-.55f*v+.11f*Sin(17*v+angle))*Ease(1,.91f,v);
                    for(int j=0;j<rails;j++)
                    {
                        float x=j*.25f-1;
                        float phi=a+spread*x;
                        var point=t<0?Lip(phi):Bank(phi,t);
                        if(t<0)
                        {
                            var pool=Vector3.Lerp(center,point,.76f);
                            pool.y=center.y+.856f*height;
                            point=Vector3.Lerp(pool,point,1+t*8);
                        }
                        point+=Vector3.up*(.018f+(.033f+.021f*plates)*p*(1-x*x))+
                            RadialBlade(phi)*slope*.013f;
                        Color tint=Mix(yellow,orange,Ease(.04f,.68f,Abs(x)));
                        tint=Mix(tint,crust,Ease(.61f,1,Abs(x)));
                        mesh.Point(point,tint,Backbone(point.z),Finish.Luminous,x,phi,t+.125f);
                    }
                    if(i>0)mesh.Band(mesh.Count-2*rails,rails,false,false);
                }
                DetailRange(from,Detail.Lava,angle,0,0,1);
            }
            int streams=3+RoundToInt(p*4+2*plates);
            for(int j=0;j<streams;j++)
            {
                float angle=2*PI*j/streams+.19f+.103f*Sin(27*j);
                float stop=(.53f+.44f*p)*(.93f+.07f*Cos(3*j));
                River(angle,-.125f,stop,0,(.114f+.064f*p)*(1+.19f*Sin(j*1.7f)));
                if(p>.42f && j%2==0)River(angle,.24f,stop*.93f,.43f,.079f*p);
            }
            // Thorn armor retains a fence of steep, cleaved basalt teeth.
            if(thorn>0)
            for(int j=0;j<streams*2;j++)
            {
                float a=(j+.55f)*PI/streams+.19f;
                var socket=Bank(a,j%2==0?.41f:.65f);
                var axis=RadialBlade(a);
                float size=p*thorn*(.89f+.27f*Sin(7*j));
                Vector3 Tooth(float t)=>socket+size*(axis*(t*t*.47f*w)+
                    Vector3.up*((1.02f+.36f*Cos(4*j))*t-.12f)*h);
                first=mesh.Count;
                mesh.Tube(Tooth,t=>new Vector2(.26f,.16f)*slope*size*Pow(1-t,.58f),
                    t=>Mix(soot,basalt,t),t=>Backbone(Tooth(t).z),Finish.Stone,8,6,axis,0,
                    (t,b)=>Mix(Mix(soot,basalt,.5f+.48f*Cos(b)),orange,Ease(.72f,1,t)));
                ShellMark(first,a,0,.14f);
            }
        }
    }
}
