using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Continue the torso meridians all the way through both flukes.
        // A longer tail extends the stock without stretching the terminal foil.
        void WhaleTail(Vector3 seat,int sides,float length,float rank,Aspect aspect,float power)
        {
            float scale=.561f+.439f*rank;
            float stock=length-.547f*scale;
            float chord=1.493f*scale;
            float span=1.943f*scale;
            float waist=(.126f+.043f*rank)*genes.Scale(Modifier.TailThickness);
            float depth=(.157f+.064f*rank)*genes.Scale(Modifier.TailThickness);
            tail[0]=hip;
            for(int i=1;i<tail.Length;i++)
                tail[i]=Joint("Tail "+i,seat+Vector3.forward*(length*(i-.7f)/tail.Length),tail[i-1]);

            // Match the height, position and tangent of every incoming point,
            // including the flatter underside of low, legless builds.
            tailStart=mesh.Count;
            int shaft=TailRings;
            const int blade=52;
            TailRings+=blade;
            var from=new Vector3[sides];
            var tangent=new Vector3[sides];
            var direction=new Vector2[sides];
            var underside=new Color[sides];
            for(int j=0;j<sides;j++)
            {
                float angle=Tau*j/sides;
                direction[j]=new Vector2(Cos(angle),Sin(angle));
                var p=from[j]=mesh.Position(tailStart-sides+j);
                var run=(p-Surface(seat.z-.008f,angle))*(stock/.024f);
                run.z=0;
                // Limit the lever on very long stocks so the joining curve
                // cannot overshoot the center of a narrow pelvis.
                tangent[j]=p+Vector3.ClampMagnitude(run,.427f*(p-seat).magnitude)+Vector3.forward*(stock/3);
                underside[j]=BodyCoat(seat.z,angle,CoatAt(seat.z,angle));
            }
            for(int ring=1;ring<=TailRings;ring++)
            {
                float t=Min(1,ring/(float)shaft);
                float u=Max(0,(ring-shaft)/(float)blade);
                float along=Lerp(stock*t,length,Ease(0,.413f,u))/length;
                Skin skin=Chain(tail,Ease(0,.29f,along)*along);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    var d=direction[j];
                    // Bias the rim samples toward the notch. The tall narrow
                    // keel of the peduncle blends into the root of the foil.
                    float lane=d.x*(.713f+.287f*d.x*d.x);
                    Vector3 p;
                    var coat=Mix(Colors.Base,Colors.Belly,.512f*Ease(-.18f,-.93f,d.y));
                    if(ring<=shaft)
                    {
                        var root=seat+new Vector3(waist*lane,depth*d.y,stock);
                        var control=root+new Vector3(0,.142f*d.y*Min(stock,3.81f),-stock)/3;
                        p=Curve(from[j],tangent[j],control,root,t);
                        float keel=.035f*Sin(PI*t)*t*Pow(Abs(d.y),8);
                        p.y+=d.y*keel;
                        coat=Mix(underside[j],coat,Ease(0,.718f,t));
                    }
                    else
                    {
                        // Viewed from above the leading edge sweeps aft, then
                        // turns slightly inward at each tip. A shallow concave
                        // trailing edge is interrupted by the medial V.
                        float flare=u*u*(3.612f-2.635f*u);
                        float x=lane*LerpUnclamped(waist,span,flare);
                        float v=Abs(x)/span;
                        float notch=.174f*Pow(Clamp01(1-v/.105f),1.428f);
                        float scallop=.179f*(1-v*v*v)+.104f*Sin(PI*v);
                        float trim=notch+scallop;
                        float relief=0;
                        if(aspect!=Aspect.None)
                        {
                            // Carry the pattern down each meridian. This
                            // keeps even pointed rays from folding over.
                            float f=Abs(lane);
                            float pattern=aspect switch {
                                Aspect.Fire=>.072f*Sin(14*f)+.041f*Sin(31*f),
                                Aspect.Storm=>.179f*(PingPong(9*f,1)-.5f),
                                Aspect.Frost=>.172f*(Abs(Cos(14*f))-.37f),
                                Aspect.Bloom=>.173f*(Abs(Sin(11*f))-.7f),
                                Aspect.Moon=>-.236f*Sin(PI*f),
                                _=>.082f*Cos(23*f)
                            };
                            relief=power*pattern*Ease(.08f,.36f,f);
                            trim-=relief*u;
                            coat=Mix(coat,Mid(aspect),power*Ease(.29f,.88f,u));
                        }
                        float z=chord*u-trim*scale*u*u;
                        // Thicker leading edge and smooth undersurface. Cup
                        // the lobes and let the outer tips flex down a little.
                        float thickness=depth*(1-.372f*u)*Pow(1-u,.612f);
                        thickness*=.662f+.338f*Rounded(v/.186f);
                        float bow=.148f*Sin(PI*v)*Ease(0,.47f,u)-.115f*v*v*v;
                        float camber=scale*(bow+.073f*u*u+relief*.463f*u);
                        p=seat+new Vector3(x,camber+Max(.0005f,thickness)*d.y,stock+z);
                        float rim=Max(Ease(.219f,.036f,Abs(d.y)),Ease(.924f,1,u));
                        coat=Mix(coat,Colors.Ink,(.194f+.203f*v)*rim);
                        coat=Mix(coat,Colors.Accent,.192f*Ease(.109f,.756f,v)*(1-rim));
                    }
                    mesh.Point(p,coat,skin,Finish.Coat,d.x,d.y,along);
                }
                mesh.Band(start-sides,sides);
            }
            // Pair the dorsal and ventral vertices into a fine trailing edge.
            int end=mesh.Count-sides;
            for(int j=0;j<sides/2;j++)
            {
                int upper=end+j, lower=end+sides-j;
                if(j+1<sides/2)mesh.Tri(upper,upper+1,lower-1);
                if(j>0)mesh.Tri(upper,lower-1,lower);
            }
            if(aspect!=Aspect.None)
                FlukeAspects(tailStart+(shaft-1)*sides,sides,blade,scale,aspect,power);
        }

        // Anchor each ornament on the actual upper surface of the loft.
        // From row .413 onwards the entire foil follows the terminal joint.
        // All of these points still go through the same swimming wave.
        void FlukeAspects(int root,int sides,int rows,float scale,Aspect a,float k)
        {
            int rank=genes.AspectRank(Trait.CrescentTail);
            float size=scale*(.228f+.772f*k);
            Skin Tip(float t)=>tail[^1];
            var up=Vector3.up;
            var aft=Vector3.forward;
            for(int s=-1;s<=1;s+=2)
            {
                int first=mesh.Count;
                var outward=s*Vector3.right;
                // Keep the Vane frame right-handed on both lobes, so the
                // upper face and the curl of its edges agree across the V.
                var across=Vector3.right;
                Vector3 OnBlade(float u,float f)
                {
                    // Invert the cubic spacing at the notch to spread the roots
                    // evenly from the midline to the leading edge of either tip.
                    float x=f;
                    for(int i=0;i<3;i++)
                        x-=(x*(.713f+.287f*x*x)-f)/(.713f+.861f*x*x);
                    float col=Acos(Clamp(s*x,-1,1))*sides/Tau;
                    float row=Clamp(u,.42f,1)*rows;
                    int j=FloorToInt(col),i0=Min(rows-1,FloorToInt(row));
                    int at=root+i0*sides+j;
                    Vector3 Read(int p)=>Vector3.Lerp(mesh.Position(p),mesh.Position(p+1),col-j);
                    return Vector3.Lerp(Read(at),Read(at+sides),row-i0);
                }
                var socket=OnBlade(.5f,.12f);
                // Bury the pinched end of a tongue, leaf or crescent in
                // the blade so its narrow root stays attached in profile.
                Vector3 RootAt(float u,float f)=>OnBlade(u,f)-.021f*scale*up;
                Vector3 Inlay(float u,float f,float t)=>
                    OnBlade(u,f)-up*(.052f*size*Ease(.124f,0,t));
                if(a==Aspect.Fire)
                {
                    // A glowing vein runs from the heel into each wake of
                    // flame. The hottest jet curls up off the outer tip.
                    int count=2+(rank-1)/2;
                    for(int j=0;j<count;j++)
                    {
                        float f=Lerp(.22f,.956f,j/(count-1f));
                        float phase=j*2.38f+s;
                        var rootPoint=RootAt(.712f,f);
                        var end=OnBlade(.99f,f)+size*(outward*(.032f+.39f*f*f)+
                            up*(.23f+.46f*f*f)+aft*(.563f+.438f*f+.117f*Cos(6*phase)));
                        Thread(t=>Inlay(.442f+.362f*t,f*Lerp(.24f,1,t)+.067f*Sin(PI*t),t),
                            Tip,.023f*size,Deep(a),Light(a),Detail.Ember,24,0,phase);
                        Vector3 Jet(float t)=>Curve(rootPoint,rootPoint+size*(.183f*up+.31f*aft-.126f*outward),
                            end-size*(.08f*up+.24f*aft-.197f*outward),end,t);
                        Blaze(Jet,Tip,outward,size*(.14f+.071f*f),k,phase,1,j==count-1);
                        if(j>0 && rank>=3)
                        {
                            float gap=f-.368f/(count-1);
                            var p=RootAt(.744f,gap);
                            var q=OnBlade(.982f,gap)+size*(.22f*up+.314f*aft+.094f*outward);
                            Blaze(t=>Curve(p,p+size*(.139f*up-.124f*outward),q,t),
                                Tip,outward,.084f*size,k,-phase,0,false);
                        }
                    }
                }
                else if(a==Aspect.Frost)
                {
                    // Faceted slabs shear out of the trailing edge in two
                    // overlapping strata, with a high shard along each rim.
                    int count=rank+2;
                    for(int j=0;j<count;j++)
                    {
                        float f=Lerp(.126f,.973f,j/(count-1f));
                        bool high=(count-j)%2==1;
                        var p=RootAt(.66f,f);
                        var q=OnBlade(.956f,f);
                        var end=q+size*(outward*(.56f*f-.045f)+up*(high?.232f+.26f*f:.107f)
                            +aft*((high?.47f:.249f)+.226f*f));
                        Vane(a,t=>Vector3.Lerp(p,end,t),Tip,across,.171f*size,.088f*size,k,j,0,false,null,10,8);
                        if(high) Vane(a,t=>Vector3.Lerp(p,q+size*(.42f*up+.11f*aft+.06f*outward),t),
                            Tip,across,.12f*size,.081f*size,k,j,0,false,null,10,8);
                    }
                }
                else if(a==Aspect.Bloom)
                {
                    // The inner leaves drape behind the flukes, the outer
                    // ones peel up around a flowering stem.
                    int count=2+(rank+1)/2;
                    for(int j=0;j<count;j++)
                    {
                        float f=Lerp(.174f,.948f,j/(count-1f));
                        var p=RootAt(.682f,f*.89f);
                        var q=OnBlade(.934f,f);
                        var end=q+size*(outward*(.61f*f-.042f)+up*(.078f+.337f*f*f)
                            +aft*(.437f+.198f*Sin(PI*f)+.114f*Cos(PI*j)));
                        Vane(a,t=>Curve(p,q+size*up*(.146f+.24f*f),end,t),Tip,across,
                            .277f*size,.059f*size,k,j);
                    }
                    Thread(t=>Inlay(.47f+.182f*t,.08f+.82f*t,t),Tip,.037f*size,Deep(a),Light(a),Detail.Leaf,29);
                    var normal=(up-.37f*aft+.12f*outward).normalized;
                    Daisy(OnBlade(.605f,.612f)+up*.045f*size,normal,.237f*size,tail[^1],.3f,7);
                    if(rank>=3)Daisy(OnBlade(.531f,.298f)+up*.045f*size,normal,.134f*size,tail[^1]);
                }
                else if(a==Aspect.Storm)
                {
                    // The lightning jumps from one rolling cloud bank to
                    // two hard-edged forks cut across the trailing lip.
                    for(int j=0;j<rank+2;j++)
                    {
                        float f=(j+.59f)/(rank+2);
                        var p=OnBlade(.666f+.125f*Sin(j*1.91f),f);
                        Cloud(p,new Vector3(.233f,.145f+.053f*Cos(j*5),.19f)*size,tail[^1],j+s,k);
                        if(j%2==1)Cloud(p+size*(.07f*up-.116f*aft),
                            new Vector3(.163f,.114f,.129f)*size,tail[^1],j+2.4f,k);
                    }
                    for(int j=0;j<2;j++)
                    {
                        float f=j==0?.326f:.819f;
                        var p=OnBlade(.736f,f);
                        var z=size*(.73f+.27f*j);
                        var crest=z*(up*.436f+aft*1.142f);
                        var offset=outward*z;
                        Vector3 Bolt(float t)
                        {
                            float zig=t<.42f?Lerp(0,.497f,t/.42f):t<.53f?
                                Lerp(.497f,.049f,(t-.42f)/.11f):Lerp(.049f,.708f,(t-.53f)/.47f);
                            return p+crest*t+offset*zig;
                        }
                        // Follow the raised ridge of the actual folded blade
                        // through the two switchbacks of the bolt.
                        const int sections=37, edges=12;
                        int ridge=mesh.Count+(s>0?0:edges/2);
                        Vane(a,Bolt,Tip,s*up,.167f*z,.083f*z,k,j,0,false,
                            t=>.83f*(1-t)+.481f*Sin(PI*t),sections,edges);
                        Vector3 Core(float t)
                        {
                            float at=t*sections;
                            int i=Min(sections-1,FloorToInt(at));
                            int p0=ridge+i*edges;
                            return Vector3.Lerp(mesh.Position(p0),mesh.Position(p0+edges),at-i);
                        }
                        Thread(Core,Tip,.048f*z,Mid(a),Light(a),Detail.Bolt,sections,.98f,j);
                    }
                    Thread(t=>Inlay(.49f+.236f*PingPong(7*t,1),.07f+.916f*t,t)+.15f*size*up*Sin(PI*t),
                        Tip,.024f*size,Mid(a),Light(a),Detail.Bolt,35,.87f,s);
                }
                else if(a==Aspect.Moon)
                {
                    // An upturned crescent cups a pearl. A translucent
                    // second arc fans out behind the first at higher ranks.
                    var p=RootAt(.784f,.887f);
                    var plane=(aft+.413f*up).normalized;
                    Vector3 Crescent(float t)=>p+size*(plane*(.675f*(1-Cos(3.47f*t)))
                        +outward*(.604f*Sin(3.47f*t)-.224f*t));
                    Vane(a,Crescent,Tip,s*plane,.219f*size,.086f*size,k,0,0,false,null,42);
                    var pearl=OnBlade(.963f,.62f)+size*(up*.099f+aft*.049f);
                    Jewel(pearl,Vector3.one*.157f*size,tail[^1],a);
                    if(rank>=3)
                        Vane(a,t=>Curve(OnBlade(.67f,.255f),pearl+size*plane*.44f,
                            Crescent(.87f)-outward*.109f*size,t),Tip,across,.219f*size,.034f*size,k,0,.034f*size,true);
                    Thread(t=>Inlay(.932f-.44f*Sin(PI*t),.082f+.886f*t,t),
                        Tip,.029f*size,Mid(a),Light(a),Detail.Pearl,36);
                }
                else
                {
                    // Gilt rays radiate from a single embossed solar disc.
                    int count=3+rank;
                    var center=OnBlade(.59f,0);
                    if(s==1)
                    {
                        Jewel(center,new Vector3(.237f,.119f,.237f)*size,tail[^1],a);
                        Thread(t=>center+size*(.05f*up+.269f*(outward*Cos(Tau*t)+aft*Sin(Tau*t))),
                            Tip,.04f*size,Deep(a),Light(a),Detail.Gilt,36,0);
                    }
                    for(int j=0;j<count;j++)
                    {
                        float f=(j+.53f)/count;
                        var p=RootAt(.591f,.64f*f)-up*.034f*size;
                        var q=OnBlade(.872f,f);
                        var end=q+size*(up*(.084f+.31f*f)+outward*(.819f*f)
                            +aft*((j%2==0?.931f:.622f)-.35f*f*f));
                        Vane(a,t=>Curve(p,q+size*up*.114f,end,t),Tip,across,
                            .143f*size,.055f*size,k,j,0,false,null,17,12);
                    }
                }
                Bud(Trait.CrescentTail,first,socket);
            }
        }
    }
}
