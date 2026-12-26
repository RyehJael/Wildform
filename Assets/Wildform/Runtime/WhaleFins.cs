using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Attach at the fitted shoulder. The long outer blade keeps its
        // own section as the rib cage narrows behind the joint.
        void WhaleFlipper(int i,float mount,float angle,float rank,float whale)
        {
            int s=2*i-1;
            float arc=s>0?angle:PI-angle;
            var seat=Reshape(Surface(mount,arc));
            float length=(.876f+1.77f*rank)*(.77f+.23f*whale);
            float span=Min(length,.792f+.51f*TailJoin());
            float chord=(.138f+.136f*rank)*(.863f+.137f*whale);
            float drop=Min(span*(.124f+.046f*whale),Max(0,.68f*seat.y-.063f));
            var aspect=genes.AspectOf(Trait.BladeFins);
            float power=Power(Trait.BladeFins);
            // Leave the shoulder and its hinge intact. Each blade grows over
            // the outer span, preserving the white belly and rolled root.
            Vector3 Center(float t)
            {
                float outboard=span*t*(.901f-.321f*t)-chord*(.73f+.273f*(1-Ease(0,.267f,t)));
                float sweep=span*t*(.476f+.346f*t)-.33f*chord;
                float depth=drop*(1.46f*t-.46f*t*t)-.045f*span*t*t*t;
                float q=power*span*Ease(.17f,.89f,t);
                switch(aspect)
                {
                    case Aspect.Fire:
                        depth-=q*(.091f*t+.026f*Sin(10*t));
                        sweep+=q*.105f*t;
                        break;
                    case Aspect.Frost:
                        outboard+=q*.192f*t;
                        depth-=q*.032f;
                        break;
                    case Aspect.Bloom:
                        outboard+=q*.093f*Sin(t*PI);
                        depth-=q*.126f*t*t;
                        break;
                    case Aspect.Storm:
                        outboard+=q*.117f;
                        sweep+=q*.204f*t*t;
                        depth-=q*.077f;
                        break;
                    case Aspect.Moon:
                        outboard+=q*(.165f-.379f*t*t*t);
                        depth-=q*.201f*t*t*t;
                        sweep+=q*.122f*t;
                        break;
                    case Aspect.Sun:
                        outboard+=q*.236f*t;
                        sweep-=q*.111f;
                        depth-=q*.05f;
                        break;
                }
                return seat+new Vector3(s*outboard,-depth,sweep);
            }
            int first=mesh.Count;
            int joint=wings[i]=Joint("Wing root "+i,seat,body,waveRoot:true);
            int tip=wingTips[i]=Joint("Wing tip "+i,Center(.581f),joint);
            Skin Bind(float t)=>new Skin(joint,tip,Ease(.412f,.816f,t));

            float heightAtShoulder=Max(.22f,.5f*(Reshape(Surface(mount,PI*.5f)).y-Reshape(Surface(mount,-PI*.5f)).y));
            var surface=Vector3.Cross(Reshape(Surface(mount,arc+.008f))-seat,
                Reshape(Surface(mount+.008f,arc))-seat).normalized;
            var underside=Mix(Colors.Belly,Hex(0xf3f8f6),.79f);
            var edge=Mix(Colors.Base,Colors.Ink,.397f);
            // The inlays and trailing lobes use this same moving section,
            // so their bases track the camber through the bend at the tip.
            (Vector3 across,Vector3 up,float width,float thick) Section(float t)
            {
                var forward=(Center(t+.004f)-Center(t-.004f)).normalized;
                var across=Vector3.Cross(forward,Vector3.up).normalized*s;
                // Rotate the chord gradually toward the fine trailing edge.
                across=Quaternion.AngleAxis(s*Lerp(13,-8,t),forward)*across;
                var up=Vector3.Cross(across,forward)*s;
                float taper=Pow(1-t,.626f);
                // The rounded shoulder grades into a thin distal blade.
                float shoulder=Exp(-Pow((t-.052f)/.224f,2));
                float width=chord*taper*(.845f+.367f*Sin(t*PI)+.294f*t+.289f*shoulder);
                float thick=chord*taper*(.311f+.413f*shoulder);
                float flare=aspect switch {
                    Aspect.Fire=>.27f+.142f*Sin(7*PI*t),
                    Aspect.Frost=>.11f+.42f*PingPong(t*10,1),
                    Aspect.Bloom=>.77f*Sin(PI*t)+.137f*Sin(11*PI*t),
                    Aspect.Storm=>.063f+.72f*PingPong(t*6,1),
                    Aspect.Moon=>.57f-.73f*t,
                    Aspect.Sun=>.62f*Sin(t*PI),
                    _=>0
                };
                width*=1+power*Ease(.16f,.44f,t)*flare;
                return (across,up,width,thick);
            }
            Vector3 OnFin(float t,float u)
            {
                var (across,up,width,thick)=Section(t);
                float v=Sqrt(Max(0,1-u*u));
                return Center(t)+across*(width*u)+up*(thick*(v*(1-.57f*u)+.185f*v*v));
            }
            const int rings=48,sides=32;
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                var center=Center(t);
                var (across,up,width,thick)=Section(t);
                var skin=Bind(t);
                int start=mesh.Count;
                for(int k=0;k<sides;k++)
                {
                    float a=k*Tau/sides;
                    float u=Cos(a),v=Sin(a);
                    // A blunt leading edge, shallow camber and a thin rear lip.
                    float height=thick*(v*(1-.57f*u)+.185f*v*v);
                    var point=center+across*(width*u)+up*height;
                    float light=.247f+.146f*Sin(19*t+4*u)+.095f*Cos(34*t-7*u);
                    float leading=Ease(.57f,.994f,-u);
                    var top=Mix(Mix(Colors.Base,Colors.Accent,light),edge,leading);
                    float white=Ease(.027f,.438f,-v-.234f*leading)*Ease(.114f,.418f,t);
                    // Carry the flank's gradient over the joint. The white
                    // underside starts beyond the muscle and below its rim.
                    float gap=Vector3.Dot(point-seat,surface);
                    float bearing=arc+s*(point.y-seat.y)/heightAtShoulder;
                    var color=Mix(WhaleCoat(point.z,bearing),Mix(top,underside,white),Ease(.003f,.319f,gap));
                    if(aspect!=Aspect.None)
                    {
                        float lip=Ease(.6f,.99f,Abs(u));
                        var pigment=Mix(Deep(aspect),Mid(aspect),.29f+.62f*t+.13f*v);
                        pigment=Mix(pigment,Light(aspect),.65f*lip+.29f*t*t);
                        color=Mix(color,pigment,Ease(.76f-.67f*power,1.07f-.57f*power,t));
                    }
                    mesh.Point(point,color,skin,Finish.Satin,u,v,t);
                }
                if(j>0)mesh.Band(start-sides,sides,s>0);
                if(j==rings)mesh.Pole(start,sides,(Center(t+.004f)-Center(t-.004f)).normalized);
            }
            BlendLimb(first,first+16*sides,.185f);
            if(aspect!=Aspect.None)
            {
                DetailRange(first,SurfaceOf(aspect));
                WhaleBladeTrim(aspect,power,s,span,OnFin,Bind);
            }
            Bud(Trait.BladeFins,first,seat);
        }

        void WhaleBladeTrim(Aspect a,float k,int s,float span,Func<float,float,Vector3> onFin,Func<float,Skin> bind)
        {
            // Scale the secondary growth to the fitted span. The smallest
            // fins keep a compact border even with a high Aspect rank.
            float size=.38f*span*(.21f+.79f*k);
            float start=.77f-.52f*k;
            var outboard=Vector3.right*s;
            var up=Vector3.up;
            var aft=Vector3.forward;
            if(a==Aspect.Moon)
            {
                // Roll a thin iridescent veil away from the trailing edge.
                float T(float u)=>Lerp(start,.991f,u);
                Vector3 Veil(float u)=>onFin(T(u),.82f)+size*(.24f*up-.144f*outboard+.23f*aft)*Sin(PI*u);
                Vane(a,Veil,u=>bind(T(u)),outboard,.234f*size,.018f*size,k,0,.046f*size,true);
                Thread(u=>onFin(T(u),-.86f),u=>bind(T(u)),.036f*size,Mid(a),Light(a));
                int pearls=2+RoundToInt(k*5);
                for(int i=0;i<pearls;i++)
                {
                    float t=T((i+.21f)/pearls);
                    float r=size*Lerp(.083f,.026f,i/(float)pearls);
                    Jewel(onFin(t,-.49f),Vector3.one*r,bind(t),a);
                }
                return;
            }
            if(a==Aspect.Storm)
            {
                // The prongs break away from the conductor just before its
                // last turn. Their lit edges follow its alternating elbows.
                float T(float u)=>Lerp(start,.982f,u);
                float Bend(float u)=>PingPong(6*u,1)-.5f;
                Thread(u=>onFin(T(u),Bend(u)*1.22f),u=>bind(T(u)),size*.041f,
                    Mid(a),Light(a),Detail.Bolt,36,.58f);
                for(int j=0;j<2;j++)
                {
                    float t=T(j==0?.164f:.5f);
                    var anchor=onFin(t,.61f);
                    Vector3 Fork(float u)=>anchor+size*(u*(aft*(.95f+.1f*j)+up*(.32f-.21f*j))+
                        outboard*(.177f*Bend(u*.5f)-.19f+.16f*j)*u-.263f*u*outboard);
                    Vane(a,Fork,_=>bind(t),outboard,.135f*size,.034f*size,k,j);
                    Thread(u=>Fork(u)+up*(.026f*size*Sin(PI*u)),_=>bind(t),size*.03f,
                        Mid(a),Light(a),Detail.Bolt,18,.8f,j);
                }
                return;
            }
            // Diverging spines grow out of successive stations on the foil.
            if(a==Aspect.Sun)
                Thread(u=>onFin(Lerp(start,.985f,u),-.61f),u=>bind(Lerp(start,.985f,u)),
                    size*.033f,Deep(a),Light(a));
            int count=1+RoundToInt(k*(a is Aspect.Fire or Aspect.Bloom?3:5));
            for(int i=0;i<count;i++)
            {
                float f=i/(float)(count-1);
                float t=Lerp(start,.88f,f);
                var skin=bind(t);
                var p=onFin(t,.64f)-up*(.039f*size);
                if(a==Aspect.Fire)
                {
                    float plume=size*(.61f+.53f*f);
                    Blaze(u=>p+plume*(aft*u+outboard*(u*(f-.46f)*.56f)+
                        up*(.288f*u*u+.093f*Sin(u*Tau))),_=>skin,Vector3.right,.128f*size,k,2*i,1,i==count-1);
                }
                else if(a==Aspect.Frost)
                {
                    float reach=size*(.519f+.39f*f+.141f*Cos(i*PI));
                    var direction=aft+outboard*(.71f*f-.62f)+up*(.21f+.15f*Sin(i*1.8f));
                    Vane(a,u=>p+direction*(reach*u),_=>skin,Vector3.right,.14f*size,.08f*size,k,i,
                        rings:10,sides:6);
                }
                else if(a==Aspect.Bloom)
                {
                    Vane(a,u=>p+size*(aft*(.618f*u)+up*(.286f*u*u)+outboard*(f-.76f)*u),
                        _=>skin,Vector3.right,.169f*size,.029f*size,k,i,.043f*size);
                    if(i%2==0)Daisy(onFin(t,-.09f),up+.18f*outboard,size*(.165f-.071f*f),skin,i);
                }
                else
                {
                    // Sweep a broad, overlapping fan of hammered sun rays.
                    float angle=Lerp(-.812f,.451f,f);
                    var direction=outboard*Sin(angle)+aft*Cos(angle);
                    float reach=size*(.86f+.403f*Sin(PI*f)-.081f*Cos(i*PI));
                    Vector3 Ray(float u)=>p+reach*u*(direction+up*(.117f+.24f*u)-
                        outboard*(.26f*(1-u)));
                    Vane(a,Ray,_=>skin,Vector3.Cross(up,direction),.217f*size,.043f*size,k,i,
                        outline:u=>Min(.58f+1.17f*u,2.418f*(1-u)));
                    Thread(u=>Ray(u)+up*(.051f*size*Sin(PI*u)),_=>skin,.019f*size,Mid(a),Light(a));
                }
            }
        }

        // The flukes supply propulsion. The paired flippers bank against
        // the body roll, with a small delayed flex at their ends.
        void TrimFlippers(float glide)
        {
            float wave=Tau*motion.wave;
            float effort=swim*(1+.31f*run);
            for(int i=0;i<2;i++)
            {
                int s=2*i-1;
                float turn=Sin(.938f*age+s*.76f);
                float bank=1.61f*turn+2.47f*effort*Sin(wave-.45f)-2.43f*(1-swim)+glide*4;
                float sweep=2*turn-effort*(3.57f+1.87f*Cos(wave));
                float flex=1.37f*Sin(age*.974f-.51f)+2.66f*effort*Sin(wave-1.12f);
                bones[wings[i]].localRotation=Quaternion.Euler(-.36f*bank,s*sweep,s*bank);
                bones[wingTips[i]].localRotation=Quaternion.Euler(-.47f*flex,-s*.74f*flex,s*flex);
            }
        }

        // A low sickle rises from a broad base just ahead of the tail.
        // Each chord follows the narrowing back before turning up and aft.
        void WhaleDorsal()
        {
            float rank=L(Trait.DorsalFin);
            float size=(.788f+1.06f*rank)*(.83f+.17f*L(Branch.Rorqual));
            float at=Slide(Min(rear*.91f,TailJoin()-.318f*size),Modifier.BackPosition);
            var seat=Surface(at,PI*.5f);
            int first=mesh.Count;
            if(genes.AspectRank(Trait.DorsalFin)>0)
                CarveDorsal(at,seat,size*.317f,size*.656f,size*.057f,whale:true);
            else
            {
                const int rings=32,sides=26;
                for(int j=0;j<=rings;j++)
                {
                    float t=j/(float)rings;
                    float leading=-.411f+.701f*(.743f*t+.257f*Sqrt(t));
                    float chord=.484f*(1-t)*(1-t)+.172f*Pow(1-t,.64f);
                    float width=size*(.058f+.045f*Exp(-15*t))*Pow(1-t,.68f);
                    int start=mesh.Count;
                    for(int k=0;k<sides;k++)
                    {
                        float a=k*Tau/sides;
                        float z=at+size*(leading+chord*(.5f+.5f*Cos(a)));
                        float y=Lerp(Surface(z,PI*.5f).y,seat.y,Ease(.1f,.92f,t))+size*(.317f*t-.057f);
                        var p=new Vector3(width*Sin(a)*(1-.36f*Cos(a)),y,z);
                        var color=Mix(Colors.Base,Colors.Ink,.224f*t);
                        mesh.Point(p,color,Backbone(z),Finish.Coat,Cos(a),Sin(a),t);
                    }
                    if(j>0)mesh.Band(start-sides,sides);
                }
            }
            BlendSocket(first,.083f);
            Bud(Trait.DorsalFin,first,seat);
        }
    }
}
