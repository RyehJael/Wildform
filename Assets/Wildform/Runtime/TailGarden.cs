using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Three cambium strands and a younger runner climb the existing
        // switch. Each sample takes the exact bone weights of its tail ring.
        void SwitchVines(TailArt art,Func<float,Vector3> shaft,Func<float,Vector2> size,
            float collar,float rank)
        {
            float spring=art.Strength;
            float fruit=art.Path==AspectBranch.Orchard?art.Power:0;
            float thorn=art.Path==AspectBranch.Briar?art.Power:0;
            float start=Lerp(.69f,0,spring);
            float turns=1.35f+.86f*rank+.42f*fruit+.23f*tailExtension;
            int first=mesh.Count;
            Skin Bind(float t)=>Chain(tail,Ease(0,.29f,t)*t);
            float Winding(float t,float a)=>a+turns*2*PI*t+.25f*Sin(10*t+a);
            // The first bands are a cubic join with the actual pelvis, wider
            // than the shaft profile. Trace the skin all the way into the join.
            Vector3 OnRing(float t,float angle,float rise)
            {
                float row=t*TailRings;
                int i=Min((int)row,TailRings-1);
                float a=Repeat(angle/(2*PI),1)*BodySides;
                int j=Min((int)a,BodySides-1);
                Vector3 Ring(int index)
                {
                    int from=tailStart+(index-1)*BodySides;
                    return Vector3.Lerp(mesh.Position(from+j),mesh.Position(from+(j+1)%BodySides),a-j);
                }
                var seat=Vector3.Lerp(Ring(i),Ring(i+1),row-i);
                return Vector3.LerpUnclamped(shaft(t),seat,rise);
            }

            // The runner winds against the woody strands, passing under
            // them at the nodes before climbing over the next one.
            for(int j=0;j<4;j++)
            {
                bool runner=j==3;
                float a=j*2*PI/3;
                float U(float t)=>Lerp(start,.998f,t);
                float Turn(float t)=>runner?Winding(t,a)-1.83f*turns*2*PI*t:Winding(t,a);
                float Fade(float t)=>Ease(0,.017f,t)*(1-Ease(.951f,1,t));
                float Braid(float t)=>.13f*Cos(2*Turn(t)-a)+.064f*Sin(13*t+a);
                Vector3 Stem(float t)
                {
                    float relief=runner?1.41f+.14f*Cos(2*PI*turns*3*t):1+Braid(t);
                    return OnRing(U(t),Turn(t),Lerp(.59f,relief,Fade(t)));
                }
                float Radius(float t)=>size(U(t)).x*Fade(t)*spring*(runner?.246f:.57f+.35f*Braid(t))
                    *(1+.42f*Ease(.16f,0,t));
                var wood=runner?Hex(0x65932a):j==1?Hex(0x704534):j==2?Hex(0x905836):Hex(0x442326);
                var lip=runner?Hex(0xd5db61):Hex(0xffb44c);
                int root=mesh.Count;
                mesh.Tube(Stem,t=>new Vector2(1,.89f)*Radius(t),_=>wood,
                    t=>Bind(U(t)),Finish.Satin,Max(72,RoundToInt(turns*42)),10,Vector3.right,.071f,
                    (t,v)=>Mix(wood,lip,.45f*Pow(.5f+.5f*Cos(3*v-11*t+a),9)));
                DetailRange(root,Detail.TailRidge,.27f*j,0,start,.998f);
            }

            // Narrow, folded leaves emerge tip first and then open down the
            // length. The bases are embedded in the shaft even on tight curls.
            for(int j=0;j<12;j++)
            {
                float u=(j+.5f)/12;
                float at=Lerp(Max(collar,start),.916f,u);
                float phase=j*2.39996f+.61f;
                float grow=Ease(.08f+.48f*(1-u),.52f+.48f*(1-u),spring);
                float open=(.075f+.925f*grow)*(.73f+.27f*rank)*(1-.65f*thorn);
                float reach=(.18f+.29f*open)*(.91f+.19f*Cos(phase*7));
                float span=Min(.988f-at,reach/Max(2.08f,tailReach));
                float wide=(.066f+.021f*Sin(phase))*(1+.35f*fruit)*open;
                float U(float t)=>at+span*t;
                // Anchor each leaf to the ridge of one strand. Follow that
                // same curve through the petiole before the free end lifts.
                float strand=(j%3)*2*PI/3;
                float Angle(float t)=>Winding(InverseLerp(start,.998f,U(Min(t,.28f))),strand)
                    +.47f*Max(0,t-.28f);
                Vector3 Leaf(float t)
                {
                    float v=U(t);
                    float lift=Ease(.27f,.97f,t)*(.044f+.061f*Sin(t*PI));
                    float distance=Lerp(.58f,1.12f+.39f*spring,Ease(0,.44f,t))+open*lift/Max(.015f,size(v).x);
                    return OnRing(v,Angle(t),distance);
                }
                var across=OnRing(at,Angle(0)+1.17f,1)-shaft(at);
                var mid=Mix(Hex(0x134533),Hex(0x5d8228),.42f+.35f*Cos(phase));
                int blade=mesh.Count;
                mesh.Tube(Leaf,t=>new Vector2(1,.15f)*wide*Pow(Max(0,Sin(t*PI)),.86f),
                    t=>Mix(mid,Hex(0x8da83e),t*t),t=>Bind(U(t)),Finish.Leaf,18,12,across.normalized,
                    paint:(t,v)=>Mix(mid,Hex(0xb7d565),.31f*t*t+.28f*Pow(Abs(Sin(v)),12)));
                DetailRange(blade,Detail.TailBlade,phase,.009f*grow,at,U(1));
            }
            Bud(Trait.TuftTail,first,shaft(.52f));
        }

        // The Orchard tuft sets fruit. A short stalk grows out of the
        // last ring, its carpels swell together and the broad sepals peel
        // away to reveal a single fluted, peach-coloured pendant.
        void OrchardTuft(TailArt art,Func<float,Vector3> shaft,float rank)
        {
            float mass=(10+genes[Modifier.TuftSize])*.1f;
            if(mass<=0)return;
            float stage=art.Power;
            var tip=shaft(1);
            var approach=(tip-shaft(.983f)).normalized;
            float scale=(.58f+.42f*rank)*Sqrt(mass)*Pow(genes.Scale(Modifier.TailThickness),.36f);
            float close=Ease(.15f,.94f,stage);
            float weight=Ease(.08f,1,stage)*Ease(.31f,1.16f,tip.y/scale);
            // A slender stalk bows outward as the centre ripens. At a low
            // dock the fruit grows along the tangent instead of into the floor.
            var gravity=(Vector3.down+Vector3.forward*.084f).normalized;
            var axis=Vector3.Slerp(approach,gravity,weight);
            if(tip.y<.86f*scale && axis.y<0)
                axis=Vector3.Slerp(axis,Vector3.forward,1-Ease(.18f,.86f,tip.y/scale));
            float sweep=Max(0,approach.y)*weight;
            float neck=(.12f+.27f*stage+.13f*BrushCoverage)*scale;
            var origin=tip+neck*(approach*.69f+axis*.48f+Vector3.forward*sweep);
            var root=shaft(.975f);
            var tangent=Vector3.ProjectOnPlane(Vector3.right,axis).normalized;
            if(tangent.sqrMagnitude<.1f)tangent=Vector3.Cross(axis,Vector3.up).normalized;
            var cross=Vector3.Cross(axis,tangent);
            int first=mesh.Count;
            var green=Hex(0x335a25);
            var gold=Hex(0xffcf66);
            var coral=Mix(Hex(0xffe09a),Hex(0xe3724c),stage);
            var blush=Mix(Hex(0xb85333),Hex(0x963930),stage);
            mesh.Tube(t=>Curve(root,tip+approach*(.39f*neck),origin-axis*(.47f*neck),origin,t),
                t=>Vector2.one*scale*(.027f+.008f*Cos(2*PI*t)+.025f*t*t),
                t=>Mix(Hex(0x624128),green,t),_=>tail[^1],Finish.Satin,25,12,Vector3.right,.04f);
            DetailRange(first,Detail.TailRidge,0,0,.975f,1);

            float length=(.236f+.431f*stage)*scale;
            float girth=(.065f+.089f*Ease(.14f,.9f,stage))*scale;
            // A slender throat gathers into the swollen heart, then the
            // petal seams draw together again into a long golden point.
            float Radius(float t)=>girth*Pow(Max(0,Sin(PI*t)),1.15f)*(.5f+t)*
                (1-.44f*Ease(.68f,.96f,t));
            int core=mesh.Count;
            mesh.Tube(t=>origin+axis*(length*t),t=>Vector2.one*Radius(t),
                t=>Mix(blush,gold,Ease(.13f,.98f,t)),_=>tail[^1],Finish.Petal,25,32,tangent,0,
                (t,a)=>Mix(Mix(blush,coral,t),gold,.53f*Pow(.5f+.5f*Cos(a*8-1.12f*t),6)),
                (t,a)=>.953f+.06f*Cos(a*8-1.12f*t));
            DetailRange(core,Detail.TailBlade,.17f,0,.91f,1);

            // Closing each petal around the same cross-section keeps the
            // seams in register at the tip. The five green sepals stay free.
            const int rings=24, sides=12;
            for(int j=0;j<13;j++)
            {
                bool sepal=j>=8;
                float a=sepal?(j-8)*2*PI/5+.24f:j*2*PI/8;
                float variation=Cos(4.36f*j);
                float bloom=(.44f+.084f*variation)*scale;
                int firstPetal=mesh.Count;
                for(int i=0;i<=rings;i++)
                {
                    float t=i/(float)rings;
                    float taper=Pow(Max(0,Sin(PI*t)),.73f);
                    float radius=Radius(t);
                    float r,h,w;
                    if(sepal)
                    {
                        h=(t*(.245f-.052f*stage+.052f*variation)-.056f*taper)*scale;
                        r=(.307f-.12f*stage+.069f*variation)*scale*t+.046f*scale*taper;
                        w=.048f*taper*scale;
                    }
                    else
                    {
                        h=Lerp(scale*(.18f*t+.22f*taper+.061f*t*variation),length*t,close);
                        r=Lerp(bloom*Ease(0,.88f,t),radius*1.026f,close);
                        w=Lerp(.15f*scale*taper,.43f*radius,close);
                    }
                    int row=mesh.Count;
                    for(int k=0;k<sides;k++)
                    {
                        float theta=k*2*PI/sides;
                        float x=Cos(theta),y=Sin(theta);
                        float angle=a+.14f*t+variation*.27f*(1-close);
                        var outward=tangent*Cos(angle)+cross*Sin(angle);
                        var across=Vector3.Cross(axis,outward);
                        float ridge=Pow(1-Abs(x),3);
                        float camber=.11f*ridge-.28f*x*x+.136f*y;
                        var p=origin+axis*h+outward*(r+w*camber)+across*(x*w);
                        var tone=sepal?Mix(green,Hex(0x749328),t):Mix(blush,coral,Ease(.07f,.72f,t));
                        if(!sepal)tone=Mix(tone,gold,.24f*ridge+.14f*x*x+.54f*Ease(.79f,1,t));
                        mesh.Point(p,tone,tail[^1],sepal?Finish.Leaf:Finish.Petal,x,y,t);
                    }
                    if(i>0)mesh.Band(row-sides,sides,true);
                    if(i==0 || i==rings)mesh.Pole(row,sides,i==0?-axis:axis);
                }
                DetailRange(firstPetal,Detail.TailBlade,a,sepal?.009f:0,.92f,1);
            }
            Bud(Trait.TuftTail,first,tip);
        }
    }
}
