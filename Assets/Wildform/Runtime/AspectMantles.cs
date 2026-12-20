using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void AspectMantles()
        {
            if(skullType is Trait face && Power(face)>0)HeadAspect(face);
            if(neckType is Trait neck && Power(neck)>0)NeckAspect(neck);
            if(genes.Equipped(Slot.Build) is Trait torso && Power(torso)>0)
                BodyAspectDesign(torso,hasProfile?NeckBase:-.25f,TailJoin());
        }

        // Grow out of a fitted contour. Each root shares the weights of its
        // parent ring. A free end can turn away from that ring without being
        // stretched across the full length of the neck.
        void PlumeEdge(Aspect a,float k,Vector3 seat,Vector3 outwards,Vector3 sweep,
            Vector3 across,float w,Skin anchor,float phase,bool focus=false)
        {
            float step=Ease(.17f,.91f,k);
            float scale=.24f+.76f*k;
            var n=outwards.normalized;
            var root=seat-n*(.036f+.07f*w);
            var side=across.normalized;
            var run=sweep*scale;
            float len=run.magnitude;
            w*=.4f+.6f*k;
            var bend=n*(.11f*len+.27f*w)*(a==Aspect.Storm?.31f:1);
            Vector3 Path(float t)
            {
                float wave=Sin(PI*t);
                float curve=a switch {
                    Aspect.Moon=>.49f*wave-.043f*t*t,
                    Aspect.Fire=>.102f*Sin(6.93f*t+phase)*t,
                    Aspect.Storm=>.044f*wave+.019f*Sin(3*PI*t),
                    Aspect.Bloom=>.184f*wave-.078f*t*t,
                    Aspect.Sun=>.074f*wave,_=>.024f*wave
                };
                var p=root+run*t+bend*wave+n*(len*step*curve);
                if(a==Aspect.Fire)p+=Vector3.up*(len*.275f*t*t*k);
                return p;
            }
            Skin Wear(float t)=>anchor;
            // The first rank leaves a small growth with a natural socket.
            if(a==Aspect.Fire)
            {
                Blaze(Path,Wear,side,w*.79f,k,phase,focus?3:1,focus && k>.75f);
                return;
            }
            if(a==Aspect.Storm)
            {
                // A bank of overlapping billows, with the darker undersides
                // of the next bank showing through the scalloped edge.
                float r=Max(w*1.16f,len*.268f)*(focus?1.16f:1);
                var rot=Quaternion.FromToRotation(Vector3.forward,run.normalized);
                var flank=Vector3.right*Sign(Abs(n.x)>.01f?n.x:seat.x);
                var crest=Path(.469f)+n*r*.129f;
                // Pin the first lobe to the seat. The curl above it can
                // drift independently as the animal stretches its neck.
                Cloud(root+run*.139f,new Vector3(r,.982f*r,len*.297f),anchor,phase,k,rot);
                if(k>=.39f)
                    Cloud(crest,new Vector3(r,r*.94f,Max(r,len*.26f)),anchor,phase+.77f,k,rot);
                if(k>=.59f)
                    Cloud(Path(.779f),new Vector3(.801f*r,.75f*r,Max(.74f*r,len*.186f)),anchor,phase+1.31f,k,rot);
                if(focus && k>=.59f)
                {
                    // Protruding vortex on the cheek of the lead cloud.
                    var up=Vector3.up;
                    var axis=Vector3.forward;
                    Vector3 Curl(float t)
                    {
                        float v=7.77f*t;
                        return crest+r*(flank*(1.08f-.52f*t*t)+
                            (.046f+.92f*t)*(up*Sin(v)+axis*Cos(v)));
                    }
                    Thread(Curl,Wear,.116f*r,Light(a),Mid(a),Detail.Inlay,31,.53f);
                    if(k>.79f)
                    {
                        Vector3 Flash(float t)
                        {
                            float d=t<.46f?t*.72f:t<.57f?Lerp(.331f,-.18f,(t-.46f)/.11f):t*1.81f-1.21f;
                            return crest+r*(flank*(1.01f+.36f*t)+axis*d-up*(1.96f*t+.34f));
                        }
                        Thread(Flash,Wear,r*.108f,Light(a),Hex(0xccefff),Detail.Bolt,22,1,phase);
                    }
                }
                return;
            }
            if(a==Aspect.Frost)
            {
                // Irregular, interlocking prisms with short shoulders and a
                // long polished point. Cut a second, asymmetric bevel at III.
                Vane(a,Path,Wear,side,w,w*.69f,k,phase,0,false,
                    t=>Min(.49f+1.12f*t,(1-t)*(2.09f+.36f*Cos(phase))),16,8);
                if(focus && k>=.59f)
                {
                    Vector3 Split(float t)=>Path(.24f+.59f*t)+side*(1.31f*w*t)+n*(.31f*w*t);
                    Vane(a,Split,Wear,side,w*.473f,w*.37f,k,phase,0,false,null,12,8);
                    if(k>.99f && Path(.49f).y>.72f)
                    {
                        var origin=Path(.49f)+n*w*.38f;
                        int mist=mesh.Count;
                        mesh.Tube(t=>origin+Vector3.down*(len*.72f*t)+n*w*(1.26f*t)+
                            Vector3.forward*(t*t*len*.58f),t=>new Vector2(.89f,.54f)*w*(.41f+t),
                            _=>Light(a),Wear,Finish.Petal,19,11);
                        DetailRange(mist,Detail.Mist,phase,w*.71f);
                    }
                }
                return;
            }
            bool moon=a==Aspect.Moon;
            Vane(a,Path,Wear,side,w,w*(moon?.263f:.34f),k,phase,0,moon && k>.59f,null,25,16);
            if(a==Aspect.Bloom)
            {
                Thread(t=>Path(t)+n*(.28f*w*Sin(PI*t)),Wear,w*.061f,Deep(a),Light(a),Detail.Inlay);
                if(focus && k>=.77f)
                    Daisy(Path(.34f)+n*.39f*w,n+Vector3.up*.27f,w*(.45f+.48f*step),anchor,phase,6);
            }
            else
            {
                int flutes=moon?1:k<.59f?1:3;
                for(int j=0;j<flutes;j++)
                {
                    float x=(j-(flutes-1)*.5f)*.473f;
                    Thread(t=>Path(t)+w*Sin(PI*t)*(side*x+n*.32f),Wear,
                        w*.069f,Mid(a),Light(a),Detail.Inlay,21,.98f,phase);
                }
                if(focus && k>.59f)
                    Jewel(Path(moon?.47f:.29f)+n*w*.31f,Vector3.one*(.265f*w),anchor,a);
            }
        }

        void NeckAspect(Trait part)
        {
            var a=genes.AspectOf(part);
            float k=Power(part);
            float size=.58f+.42f*neckRank;
            float breadth=HasSlot(Slot.Sides)?.73f:1;
            bool crowded=Has(Trait.Mane)||Has(Trait.FlowMane);
            int first=mesh.Count;
            // Local coordinates run from the skull to the shoulders. Sweep
            // along the tangent of the fitted neck, including the tower path.
            float Z(float u)=>Lerp(Occiput,NeckBase,u);
            Vector3 On(float u,float theta)=>Reshape(Surface(Z(u),PI*.5f-theta));
            void Grow(int s,float u,float theta,float length,float rise,float flare,float width,
                bool focus=false,bool broad=false)
            {
                float arc=s*theta;
                var p=On(u,arc);
                var along=(On(u+.012f,arc)-On(u-.012f,arc)).normalized;
                var round=(On(u,arc+s*.013f)-On(u,arc-s*.013f)).normalized;
                var n=Vector3.Cross(along,round)*s;
                if(n.sqrMagnitude<.001f)return;
                n.Normalize();
                float clear=crowded && theta<.69f?.53f:1;
                var dir=(along*length+n*rise*clear+round*flare)*size*breadth;
                if(p.y+dir.y<.31f)dir.y=.31f-p.y;
                PlumeEdge(a,k,p,n,dir,broad?along:round,width*size,Backbone(Z(u)),
                    u*16.8f+theta*3+s*.48f,focus);
            }
            for(int s=-1;s<=1;s+=2)
            {
                switch(part)
                {
                    case Trait.TaperNeck:
                        // The sideburns follow the line of the jaw.
                        for(int j=0;j<(k<.39f?1:k<.79f?3:4);j++)
                            Grow(s,.189f+.027f*j,.98f+.191f*j,.9f-.096f*j,.289f-.038f*j,
                                .224f+.037f*j,.218f-.017f*j,j==0);
                        break;
                    case Trait.ArchNeck:
                        // Fan along the high line of the arch. The end
                        // feathers bend backward over the withers.
                        int fan=2+genes.AspectRank(part);
                        for(int j=0;j<fan;j++)
                        {
                            float v=j/(fan-1f);
                            float h=.32f+.493f*Sin(PI*(.12f+.81f*v));
                            Grow(s,.115f+(.206f+.496f*k)*v,crowded?.786f:.237f,
                                .21f+.55f*v,h,.12f+.086f*v,.186f,j==fan/2,true);
                        }
                        break;
                    case Trait.HeavyNeck:
                        // Overlapping gorget around the forward collar fold.
                        int shields=2+RoundToInt(3*k);
                        for(int j=0;j<shields;j++)
                        {
                            float v=j/(shields-1f);
                            Grow(s,.36f+.08f*v,.69f+(.218f+.77f*k)*v,.65f-.155f*v,
                                .31f+.125f*Sin(v*PI),.184f+.129f*v,.24f-.038f*v,j==1);
                        }
                        break;
                    case Trait.HighNeck:
                        // Paired long pendant locks under the cheeks taper
                        // into much shorter tufts down the sides of the neck.
                        int count=2+RoundToInt(5*towerRank)+genes.AspectRank(part);
                        for(int j=0;j<count;j++)
                        {
                            float u=(j+.73f)/(count+.09f)*(.428f+.572f*k);
                            float h=.283f+.37f*(1-u);
                            Grow(s,u,1.04f-.39f*u,.713f-.37f*u,h,.207f-.068f*u,
                                .202f-.064f*u,j==0 || towerRank>0 && j==5);
                        }
                        break;
                    case Trait.NarrowNeck:
                        // Paired folding hoods flare behind the jaw.
                        int rays=2+genes.AspectRank(part)/2;
                        for(int j=0;j<rays;j++)
                        {
                            float v=j/(rays-1f);
                            Grow(s,.317f+.094f*v,.88f+.37f*v,.16f+.593f*v,
                                .76f-.31f*v,-.22f+.562f*v,.223f,j==0);
                        }
                        break;
                    case Trait.FlushNeck:
                        // Tuck a short stack of gill covers flat against
                        // the transition from skull to shoulder.
                        for(int j=0;j<(k<.4f?1:3);j++)
                            Grow(s,.32f-.076f*j,1.06f+.29f*j,.522f-.047f*j,
                                .25f-.035f*j,.096f+.148f*j,.19f,j==1);
                        break;
                }
            }
            Bud(part,first,On(.5f,0));
        }
    }
}
