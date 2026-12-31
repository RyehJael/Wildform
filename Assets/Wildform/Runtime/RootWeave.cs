using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Both grafts follow the existing skin. Two opposing runs pass
        // over and under one another, with finer strands at the crossings.
        static Color Cambium(float t,float phase,float angle)
        {
            float vein=.5f+.5f*Cos(3*angle+.72f*Sin(17*t+phase));
            float band=.51f+.28f*Cos(phase)+.18f*Sin(9*t+phase);
            float grain=.16f*Cos(5*angle+1.32f*Sin(22*t+phase));
            var bark=Mix(Hex(0x351c21),Hex(0xb8542a),band+grain);
            bark=Mix(bark,Hex(0x43201b),.54f*Pow(vein,4));
            return Mix(bark,Hex(0xeab975),.46f*Pow(1-vein,6));
        }

        bool RootedHide=>genes.AspectOf(Trait.Hide)==Aspect.Bloom;

        // Hide follows the skin from nape to tail seam. No back socket
        // or foot type is needed to carry these roots.
        void WovenFlanks()
        {
            float power=genes.AspectRank(Trait.Hide)*.2f;
            var art=new SurfaceArt(genes,Trait.Hide);
            float maturity=L(Trait.Hide);
            float spread=Ease(.17f,1,power)*maturity;
            float cover=power*(.46f+.54f*maturity)*Lerp(.32f,1,maturity);
            float join=HasSlot(Slot.Tail)?TailJoin():rear;
            float baseZ=hasProfile?Occiput:-.31f*nose;
            bool covered=genes.AtSocket(Slot.Back).HasValue;
            bool orchard=art.Path==AspectBranch.Orchard;
            float crown=Ease(.32f,1,art.Power);
            for(int row=0;row<trunkRings;row++)
            {
                int start=browRing+row*BodySides;
                float z=mesh.Position(start).z;
                float along=Ease(baseZ-.18f,baseZ+.034f,z);
                if(along==0)continue;
                for(int j=0;j<BodySides;j++)
                {
                    float a=2*PI*j/BodySides;
                    float depth=Ease(-1.8f+1.91f*(1-spread),.87f*(1-spread)-.96f*spread,Sin(a));
                    float bark=.44f+.17f*Sin(8*a+6*z)+.24f*Cos(5*a-4*z);
                    mesh.Tint(start+j,Mix(Hex(0x1e1419),Hex(0x673425),bark),along*depth*cover);
                }
            }
            int count=6+2*(genes[Trait.Hide]+genes.AspectRank(Trait.Hide));
            float breadth=Min(width,height)*(.092f+.089f*maturity)*cover;
            for(int i=0;i<count;i++)
            {
                float phase=2.39996f*i;
                float lane=(i+.5f)/count-.5f;
                float sweep=i%2==0?1:-1;
                float end=join-(.007f+.023f*(1+Sin(phase)));
                float start=Lerp(.11f*join,baseZ+.021f,spread);
                // Give the neck its share of the curve even when its
                // unwarped rings occupy a very short length of the spine.
                float neck=hasProfile && start<NeckBase?Min(.4f,(NeckBase-start+reach)/Max(.1f,end-start+reach)):0;
                float Z(float t)=>neck<=0?Lerp(start,end,t):t<neck?
                    Lerp(start,NeckBase,t/neck):Lerp(NeckBase,end,(t-neck)/(1-neck));
                float A(float t)=>PI*.5f+lane*(1.29f+5.05f*spread)
                    +(.39f*Sin(7*t+phase)+1.23f*(t-.5f))*sweep*spread+.126f*Sin(13*t+phase);
                // Flowering roots arch in pairs over the shoulder and hip.
                // Briars instead pull tight, lifting at the turn of a hook.
                float Knot(float t)
                {
                    if(crown==0)return 0;
                    float top=Sin(A(t));
                    float clear=Ease(-.47f,.71f,top)*(covered?1-Ease(.03f,.55f,top):1);
                    float s=t+.062f*Sin(phase);
                    float swell=orchard?MantleBell(s,.36f,.2f)+.72f*MantleBell(s,.72f,.18f):
                        MantleRake(s,.58f,.36f,.111f);
                    return crown*clear*swell;
                }
                Vector3 At(float t,float side,float raise=0)
                {
                    float z=Z(t),a=A(t)+side;
                    var p=Reshape(Surface(z,a));
                    var normal=(p-Reshape(Surface(z,a+PI))).normalized;
                    float shift=.28f*Sin(13*t+phase)-.77f*(1-Ease(0,.087f,t)*Ease(1,.94f,t));
                    // Compress the upper strands under a fitted back piece,
                    // retaining every root when the covering comes off.
                    if(covered)shift-=.85f*Ease(.03f,.8f,Sin(a))*Ease(.02f,.37f,z);
                    return p+normal*breadth*(shift+raise+Knot(t)*(orchard?1.39f:.83f));
                }
                float Size(float t)=>breadth*(.80f+.22f*Cos(phase+11*t))*
                    Pow(Clamp01(Sin(PI*t)),.29f)*(1+.43f*Knot(t));
                mesh.Tube(t=>At(t,0),t=>Vector2.one*Size(t),_=>Color.white,
                    t=>Backbone(Z(t)),Finish.Satin,77,13,Vector3.up,.058f,
                    (t,a)=>Cambium(t,phase,a));
                if(art.Power>0)
                {
                    // A bud or spur has its own internode on the actual root.
                    // As the runner matures, growth works down both flanks.
                    int knots=1+FloorToInt(art.Power*3.18f);
                    for(int knot=0;knot<knots;knot++)
                    {
                        float t=.12f+.79f*(knot+.42f+.36f*Cos(phase+knot))/knots;
                        float a=A(t);
                        if(Sin(a)<-.45f || covered && Sin(a)>.29f)continue;
                        var n=(At(t,0,1)-At(t,0)).normalized;
                        var d=(At(t+.002f,0)-At(t-.002f,0)).normalized;
                        RootSprout(At(t,0)+n*Size(t)*.66f,n,d,Backbone(Z(t)),
                            (.79f+.78f*art.Power+.55f*Knot(t))*Size(t),phase+knot,art);
                    }
                }
                if(power<.74f || maturity<.74f || i%3==0)continue;
                // Interrupted threads of golden sap show between the roots.
                mesh.Tube(t=>At(t,.105f,.57f+.22f*Sin(19*t+phase)),t=>Vector2.one*Size(t)*.115f,
                    t=>Mix(Hex(0xb2540c),Hex(0xffcd37),.62f+.38f*Sin(19*t+phase)),
                    t=>Backbone(Z(t)),Finish.Luminous,67,5);
            }
        }

        // The hide continues down the limb. Read the already fitted
        // muscle rings so the grain follows the thigh, hock and foot roll.
        void RootGlove(Limb l,int first,int sides,int rings)
        {
            int stage=genes.AspectRank(Trait.Hide);
            float power=stage*.2f;
            float top=1-.96f*power;
            float width=Min(l.radius,.26f*(l.root.y-l.ankle.y))*(.227f+.148f*L(Trait.Hide));
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                float mix=Ease(top-.18f,top+.10f,t)*Min(1,1.6f*power);
                for(int k=0;k<sides;k++)
                {
                    float grain=.43f+.31f*Cos(2*PI*5*k/sides+5*t);
                    mesh.Tint(first+j*sides+k,Mix(Hex(0x30151c),Hex(0x82412b),grain),mix);
                }
            }
            Vector3 Ring(float t,float a)
            {
                float row=t*rings, lane=Repeat(a/(2*PI),1)*sides;
                int j=Min(rings-1,(int)row),k=Min(sides-1,(int)lane);
                Vector3 P(int r)=>Vector3.Lerp(mesh.Position(first+r*sides+k),
                    mesh.Position(first+r*sides+(k+1)%sides),lane-k);
                return Vector3.Lerp(P(j),P(j+1),row-j);
            }
            int count=5+2*stage;
            for(int i=0;i<count;i++)
            {
                float seed=i*2.4f+(l.hind?.84f:0);
                float start=top+power*(.037f+.028f*Cos(seed));
                float T(float u)=>Lerp(start,1,u);
                float Angle(float t)=>i*2*PI/count+l.side*(.33f*Sin(9*t+seed)+
                    (i%2==0?-1:1)*(.85f*Sin(4*t)+.66f*t));
                Vector3 Path(float u)
                {
                    float t=T(u),a=Angle(t);
                    var p=Ring(t,a);
                    var n=(p-Ring(t,a+PI)).normalized;
                    return p+n*width*(.37f*Sin(t*11+seed)-1.4f*(1-Ease(0,.23f,u)));
                }
                float Size(float u)=>width*Min(1,1.53f*power)*(.92f+.26f*Cos(12*u+seed))*
                    (.59f+1.13f*Ease(.63f,.23f,T(u)))*Pow(Clamp01(Sin(PI*u)),.21f);
                mesh.Tube(Path,u=>Vector2.one*Size(u),_=>Color.white,
                    u=>LinkSkin(l,T(u)),Finish.Satin,35,9,Vector3.forward,.066f,
                    (u,a)=>Cambium(u,seed,a));
                if(genes.AspectBranchRank(Trait.Hide)>0 && i%2==0)
                {
                    var art=new SurfaceArt(genes,Trait.Hide);
                    float u=.27f+.38f*(.5f+.5f*Sin(seed));
                    float t=T(u),a=Angle(t);
                    if(l.side*Cos(a)<.27f)continue;
                    var n=(Ring(t,a)-Ring(t,a+PI)).normalized;
                    RootSprout(Path(u)+n*Size(u)*.63f,n,(Path(u+.01f)-Path(u-.01f)).normalized,
                        LinkSkin(l,t),Size(u)*(.81f+.41f*art.Power),seed,art);
                }
            }
            // The outside of each guard bears a pair of folded bracts.
            // Their midribs share the weights of the underlying muscle.
            for(int i=0;i<stage-2;i++)
            {
                float from=.10f+.117f*i+.15f*(1-power);
                float T(float t)=>from+t*(i==0?.296f:.245f)*power;
                float a=(i==0?-.59f:i==1?.46f:-.14f);
                float radius=Min(l.radius*1.43f,.114f*(l.root.y-l.ankle.y))*power;
                Vector3 Bract(float t,float x)
                {
                    float yaw=a+.56f*(i==1?-t:t)+.12f*Sin(PI*t);
                    float angle=l.side<0?PI-yaw:yaw;
                    float u=T(t);
                    var p=Ring(u,angle);
                    var n=new Vector3(Cos(angle),0,Sin(angle));
                    float roll=Pow(Max(0,Sin(PI*t)),.81f);
                    return p+radius*(n*(.54f*t+.81f*roll-.35f*roll*Abs(x)-.05f)+
                        Vector3.Cross(n,Vector3.up)*(roll*x*.83f));
                }
                const int rows=16,segments=12;
                for(int j=0;j<=rows;j++)
                {
                    float t=j/(float)rows;
                    int start=mesh.Count;
                    for(int k=0;k<segments;k++)
                    {
                        float theta=k*2*PI/segments;
                        float x=Cos(theta);
                        var p=Bract(t,x)+Vector3.right*(l.side*radius*.086f*Sin(theta)*Sin(PI*t));
                        var hue=Mix(Hex(0x163d31),Hex(0x569461),.24f+.46f*t+.21f*Abs(x));
                        mesh.Point(p,hue,LinkSkin(l,T(t)),Finish.Leaf);
                    }
                    if(j>0)mesh.Band(start-segments,segments);
                }
                mesh.Tube(t=>Bract(t,0)+Vector3.right*(l.side*radius*.087f*Sin(PI*t)),
                    t=>Vector2.one*(radius*.055f*Sin(PI*t)),t=>Mix(Hex(0xdba857),Hex(0xb9d76b),t),
                    t=>LinkSkin(l,T(t)),Finish.Satin,rows,5);
            }
        }
    }
}
