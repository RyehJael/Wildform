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
            // Leave the shoulder and its hinge intact. Each blade grows over
            // the outer span, preserving the white belly and rolled root.
            Vector3 Center(float t)
            {
                float outboard=span*t*(.901f-.321f*t)-chord*(.73f+.273f*(1-Ease(0,.267f,t)));
                float sweep=span*t*(.476f+.346f*t)-.33f*chord;
                float depth=drop*(1.46f*t-.46f*t*t)-.045f*span*t*t*t;
                return seat+new Vector3(s*outboard,-depth,sweep);
            }
            int first=mesh.Count;
            int joint=FinRoots[i]=Joint(FinBone+" root "+i,seat,body,waveRoot:true);
            int tip=FinTips[i]=Joint(FinBone+" tip "+i,Center(.581f),joint);
            Skin Bind(float t)=>new Skin(joint,tip,Ease(.412f,.816f,t));

            float heightAtShoulder=Max(.22f,.5f*(Reshape(Surface(mount,PI*.5f)).y-Reshape(Surface(mount,-PI*.5f)).y));
            var surface=Vector3.Cross(Reshape(Surface(mount,arc+.008f))-seat,
                Reshape(Surface(mount+.008f,arc))-seat).normalized;
            var underside=Mix(Colors.Belly,Hex(0xf3f8f6),.79f);
            var edge=Mix(Colors.Base,Colors.Ink,.397f);
            Vector2 Chord(float t)
            {
                float taper=Pow(1-t,.626f);
                // The rounded shoulder grades into a thin distal blade.
                float shoulder=Exp(-Pow((t-.052f)/.224f,2));
                float width=chord*taper*(.845f+.367f*Sin(t*PI)+.294f*t+.289f*shoulder);
                float thick=chord*taper*(.311f+.413f*shoulder);
                return new Vector2(width,thick);
            }
            Color Coat(Vector3 point,float t,float u,float v)
            {
                float light=.247f+.146f*Sin(19*t+4*u)+.095f*Cos(34*t-7*u);
                float leading=Ease(.57f,.994f,-u);
                var top=Mix(Mix(Colors.Base,Colors.Accent,light),edge,leading);
                float white=Ease(.027f,.438f,-v-.234f*leading)*Ease(.114f,.418f,t);
                // Carry the flank's gradient over the joint. The white
                // underside starts beyond the muscle and below its rim.
                float gap=Vector3.Dot(point-seat,surface);
                float bearing=arc+s*(point.y-seat.y)/heightAtShoulder;
                return Mix(WhaleCoat(point.z,bearing),Mix(top,underside,white),Ease(.003f,.319f,gap));
            }
            if(Power(Trait.BladeFins)>0)
            {
                CarveBlade(BladeKind.Flipper,s,span,Center,Chord,Bind,false,Coat);
                Bud(Trait.BladeFins,first,seat);
                return;
            }
            const int rings=48,sides=32;
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                var center=Center(t);
                var forward=(Center(t+.004f)-Center(t-.004f)).normalized;
                var across=Vector3.Cross(forward,Vector3.up).normalized*s;
                // Rotate the chord gradually toward the fine trailing edge.
                across=Quaternion.AngleAxis(s*Lerp(13,-8,t),forward)*across;
                var up=Vector3.Cross(across,forward)*s;
                var chordAt=Chord(t);
                float width=chordAt.x,thick=chordAt.y;
                var skin=Bind(t);
                int start=mesh.Count;
                for(int k=0;k<sides;k++)
                {
                    float a=k*Tau/sides;
                    float u=Cos(a),v=Sin(a);
                    // A blunt leading edge, shallow camber and a thin rear lip.
                    float height=thick*(v*(1-.57f*u)+.185f*v*v);
                    var point=center+across*(width*u)+up*height;
                    var color=Coat(point,t,u,v);
                    mesh.Point(point,color,skin,Finish.Satin,u,v,t);
                }
                if(j>0)mesh.Band(start-sides,sides,s>0);
                if(j==rings)mesh.Pole(start,sides,(Center(t+.004f)-Center(t-.004f)).normalized);
            }
            BlendLimb(first,first+16*sides,.185f);
            Bud(Trait.BladeFins,first,seat);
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
                bones[FinRoots[i]].localRotation=Quaternion.Euler(-.36f*bank,s*sweep,s*bank);
                bones[FinTips[i]].localRotation=Quaternion.Euler(-.47f*flex,-s*.74f*flex,s*flex);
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
