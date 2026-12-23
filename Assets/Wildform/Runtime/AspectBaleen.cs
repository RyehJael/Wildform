using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Measure an angle from the median ridge on the actual fitted skull.
        // The two eyes sit aft of the splash guard, just below the lip.
        Vector3 Rostrum(int s,float u,float angle,float offset=0)
        {
            var p=Skull(Surface(-nose*u,PI*.5f-s*angle));
            return p+new Vector3(s*Sin(angle),Cos(angle),0)*offset;
        }

        void BaleenAspect(Aspect a,float k)
        {
            int stage=genes.AspectRank(Trait.BroadHead);
            float size=(.28f+.72f*k)*(.64f+.36f*baleen)*Min(1,nose/2.64f);
            // Leave room above the skull for an independent crown.
            float rise=HasSlot(Slot.Crown)?.61f:1;
            if(a==Aspect.Sun)SolarCrest(k,size*rise,stage);
            for(int s=-1;s<=1;s+=2)
            {
                switch(a)
                {
                    case Aspect.Fire: FireSpout(s,k,size,rise); break;
                    case Aspect.Frost: GlacierBrow(s,k,size,stage); break;
                    case Aspect.Bloom: FloweringKelp(s,k,size,stage); break;
                    case Aspect.Storm: StormBrow(s,k,size,stage); break;
                    case Aspect.Moon: TidalCrescent(s,k,size,stage); break;
                    case Aspect.Sun: SolarBrow(s,k,size,stage); break;
                }
            }
        }

        // Two separate plumes leave the breathing slits visible between
        // their roots. Hot streaks run up the lower sides of the rostrum.
        void FireSpout(int s,float k,float size,float rise)
        {
            const Aspect a=Aspect.Fire;
            var origin=Rostrum(s,.338f,.202f,-.057f);
            Vector3 Jet(float t)=>origin+size*new Vector3(
                s*(.67f*t+.096f*Sin(7*t)*t),rise*(1.63f*t-.53f*t*t),.27f*t+.82f*t*t);
            Blaze(Jet,_=>head,Vector3.forward,.196f*size,k,1.7f*s,4,k>.5f);
            Vector3 Streak(float t)=>Rostrum(s,.913f-.55f*t,1.037f-.34f*t+.088f*Sin(10*t),.014f*size);
            Thread(t=>Streak(1-t),_=>head,.046f*size,Light(a),Mid(a),Detail.Inlay,36);
            if(k<.39f)return;
            for(int j=0;j<(k>.79f?2:1);j++)
            {
                var root=Streak(.975f-.34f*j);
                Vector3 Flare(float t)=>root+size*new Vector3(s*(.45f-.13f*j)*t,
                    .27f*t+.201f*t*t+.042f*Sin(6*t),(.78f-.19f*j)*t);
                Blaze(Flare,_=>head,Vector3.up,.123f*size,k,s+j*2.3f,1,false);
            }
        }

        // A shelf of touching prisms rises from a long ice seam above the
        // mouth. Sweep the points aft, with the tallest at the temples.
        void GlacierBrow(int s,float k,float size,int stage)
        {
            const Aspect a=Aspect.Frost;
            Vector3 Seam(float t)=>Rostrum(s,.352f+.534f*t,.776f+.157f*t,-.014f);
            Thread(Seam,_=>head,.083f*size,Deep(a),Light(a),Detail.Ice,37);
            int count=stage+2;
            for(int j=0;j<count;j++)
            {
                float u=j/(float)count;
                float height=size*(1-.68f*u)*(j%2==0?1:.63f);
                var root=Seam(u)-Vector3.up*(.052f*size);
                var axis=new Vector3(s*(.44f+.27f*u),.87f-.27f*u,.456f+.49f*u);
                float w=.178f*size*(1-.49f*u);
                Vane(a,t=>root+t*height*axis,_=>head,Vector3.forward,w,.74f*w,k,j,0,false,
                    t=>Min(.54f+.89f*t,2.36f*(1-t)),10,8);
                if(k<.59f || j%2==1)continue;
                var splinter=new Vector3(s*.84f,.263f,.33f);
                Vane(a,t=>root+.095f*height*axis+t*height*.72f*splinter,
                    _=>head,Vector3.forward,.66f*w,.48f*w,k,j+.8f,0,false,null,8,8);
            }
        }

        // The stem hugs the jaw, then curls up and away from the eye.
        // New fronds open along it, with a flower at the free end.
        void FloweringKelp(int s,float k,float size,int stage)
        {
            const Aspect a=Aspect.Bloom;
            Vector3 Stem(float t)
            {
                float free=Ease(.54f,1,t);
                float angle=.881f+.187f*Sin(6.1f*t);
                return Rostrum(s,.898f-.6f*t,angle,.015f*size)+size*new Vector3(
                    s*.51f*free,.39f*free+.64f*free*free,.37f*Sin(free*PI)-.23f*free*free);
            }
            Thread(t=>Stem(1-t),_=>head,.039f*size,Mid(a),Deep(a),Detail.Leaf,48,.96f);
            int count=stage+2;
            for(int j=0;j<count;j++)
            {
                float u=.127f+.736f*j/(count-1);
                var start=Stem(u);
                bool side=j%2==0;
                float length=size*(.418f+.387f*u);
                Vector3 Leaf(float t)=>start+length*new Vector3(
                    s*(side?.98f:.18f)*t,(side?.27f:.93f)*t+.159f*Sin(PI*t),.63f*t+.18f*t*t);
                Vane(a,Leaf,_=>head,Vector3.forward,length*.273f,length*.058f,k,.86f*j,.034f*size);
                if(j==count-3 && stage>=4)
                    Daisy(Leaf(.77f)+new Vector3(s,1,-1)*(.022f*size),new Vector3(s,.83f,-1),.144f*size,head,j);
            }
            if(stage>=2)Daisy(Stem(1),new Vector3(s,.561f,-.954f),.268f*size,head,s*.64f,7);
        }

        // A charged bank hangs over each side of the snout. The bolts cross
        // the curved surface in short angular runs that split toward the lip.
        void StormBrow(int s,float k,float size,int stage)
        {
            const Aspect a=Aspect.Storm;
            Vector3 Arc(float t)
            {
                float crack=PingPong(8*t,1);
                return Rostrum(s,.327f+.59f*t,.574f+.265f*t+.213f*crack,
                    size*(.034f+.097f*crack));
            }
            Thread(Arc,_=>head,.043f*size,Light(a),Mid(a),Detail.Bolt,56,.92f,1.7f*s);
            for(int j=0;j<stage/2;j++)
            {
                float u=.375f+.25f*j;
                Vector3 Fork(float t)=>Rostrum(s,.327f+.59f*u+.10f*t,
                    .787f+.265f*u+.247f*t+.053f*PingPong(4*t,1),size*(.131f-.12f*t));
                Thread(Fork,_=>head,.024f*size,Light(a),Mid(a),Detail.Bolt,16,1,.7f*j);
            }
            for(int j=0;j<=stage;j++)
            {
                float u=j/(float)stage;
                float r=size*(.243f+.076f*Sin(PI*u))*(j%2==0?1:.77f);
                var p=Rostrum(s,.28f+.245f*u,.588f+.258f*u+.17f*Sin(7*u),r*.52f);
                Cloud(p,new Vector3(r,.87f*r,1.19f*r),head,j*.7f+s,k);
            }
            if(stage>=3)
            {
                // The flash climbs over the billows above the splash guard
                // before joining the forks running toward the nose.
                Vector3 Flash(float t)=>Rostrum(s,.307f+.239f*t,.45f+.502f*t+.273f*PingPong(4*t,1),
                    size*(.17f+.411f*Sin(PI*t)));
                Thread(Flash,_=>head,.026f*size,Light(a),Mid(a),Detail.Bolt,24,.54f,s);
            }
        }

        // The two sickles curve forward over the water. A pearl hangs in
        // the hollow of each, with smaller beads grading down the snout.
        void TidalCrescent(int s,float k,float size,int stage)
        {
            const Aspect a=Aspect.Moon;
            var root=Rostrum(s,.487f,.852f,.014f*size);
            var up=new Vector3(s*.339f,.941f,0);
            float radius=.421f*size;
            Vector3 center=root+up*radius;
            Vector3 Arc(float t)
            {
                float turn=PI*(-.5f+1.249f*t);
                return center+radius*(up*Sin(turn)+Vector3.forward*Cos(turn));
            }
            Vane(a,Arc,_=>head,up,.159f*size,.057f*size,k,s,0,false,
                t=>Pow(Max(0,Sin(PI*t)),.78f)*(1.47f-1.09f*t),42);
            if(stage>=2)
            {
                Jewel(center,.115f*size*Vector3.one,head,a);
                Thread(t=>Vector3.Lerp(center,Arc(.76f),t),_=>head,.013f*size,
                    Light(a),Mid(a),Detail.Pearl,9,0);
            }
            Vector3 Strand(float t)=>Rostrum(s,.487f+.399f*t,.852f+.18f*Sin(t*PI),.014f*size);
            Thread(Strand,_=>head,.024f*size,Light(a),Mid(a),Detail.Pearl,27);
            for(int j=0;j<=stage;j++)
            {
                float t=j/(float)(stage+1);
                Jewel(Strand(t),Vector3.one*(.084f*size*(1-.63f*t)),head,a);
            }
        }

        // A single embossed disk sits behind the splash guard. The rays
        // open radially along its rim, alternating long and short blades.
        void SolarCrest(float k,float size,int stage)
        {
            const Aspect a=Aspect.Sun;
            var rot=Quaternion.Euler(35,0,0);
            var normal=rot*Vector3.back;
            var up=rot*Vector3.up;
            float radius=.311f*size;
            var center=Rostrum(1,.206f,0)+up*(.53f*radius);
            Vector3 Axis(float angle)=>up*Cos(angle)+Vector3.right*Sin(angle);
            int first=mesh.Count;
            mesh.Oval(center,new Vector3(radius,radius,.44f*radius),Light(a),head,Finish.Petal,
                rot,32,15,Mid(a));
            DetailRange(first,Detail.Gilt);
            Thread(t=>center+radius*Axis(Tau*t),_=>head,.039f*size,Mid(a),Light(a),Detail.Gilt,48,0);
            Jewel(center+.386f*radius*normal,Vector3.one*(.44f*radius),head,a);
            int rays=stage+2;
            for(int j=-rays;j<=rays;j++)
            {
                float angle=1.95f*j/rays;
                var axis=Axis(angle);
                float length=(j%2==0?.559f:.303f)*size;
                Vector3 Ray(float t)=>center+axis*(radius*.88f+t*length)-normal*(.184f*t*t*size);
                Vane(a,Ray,_=>head,Axis(angle+PI*.5f),.071f*size,.031f*size,k,j,0,false,null,15,10);
            }
        }

        void SolarBrow(int s,float k,float size,int stage)
        {
            const Aspect a=Aspect.Sun;
            Vector3 Rim(float t)=>Rostrum(s,.865f-.608f*t,.807f+.231f*Sin(PI*t),.019f*size);
            Vector3 Band(float t)=>Rostrum(s,.206f+.051f*t*t,.807f*t,.019f*size);
            Thread(Band,_=>head,.052f*size,Mid(a),Light(a),Detail.Gilt,23,.31f);
            Thread(t=>Rim(1-t),_=>head,.038f*size,Light(a),Mid(a),Detail.Gilt,34);
            for(int j=0;j<stage;j++)
            {
                var root=Rim(.88f-.132f*j);
                Vector3 Ray(float t)=>root+size*t*(1-.147f*j)*new Vector3(s*.46f,.166f+.29f*t,.508f);
                Vane(a,Ray,_=>head,Vector3.up,.108f*size,.043f*size,k,j,0,false,null,15,10);
            }
        }
    }
}
