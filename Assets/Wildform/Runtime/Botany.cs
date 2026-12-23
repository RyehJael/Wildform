using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int flowerStem;
        int[] corolla, flameJoints;
        Color LeafGreen=>Mix(Hex(0x218758),Colors.Accent,.146f);
        static Vector3 RadialBlade(float a)=>new Vector3(Cos(a),0,Sin(a));

        // A leaf is a curved, closed blade. Sweep the rim ahead of the
        // midrib and lift it slightly to retain a cup in the open flower.
        void Blade(Vector3 root,Vector3 direction,float length,float rise,float width,
            float curl,Func<float,Skin> skin,Color baseColor,Color center,Color edge,
            Finish finish=Finish.Petal,float depth=1,bool leaf=false)
        {
            var across=Vector3.Cross(Vector3.up,direction).normalized;
            float size=Sqrt(length*length+rise*rise);
            Vector3 Path(float t)=>root+direction*(length*t*(1-.276f*Sin(PI*t)))+
                Vector3.up*(rise*t+curl*Sin(t*PI));
            const int sides=20,rings=17;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float roll=Pow(Clamp01(Sin(t*PI)),leaf?.729f:.652f);
                float span=width*roll*(leaf?1+.174f*Sin(PI*t*2):1-.127f*Cos(PI*t));
                var along=(Path(t+.003f)-Path(t-.003f)).normalized;
                var normal=Vector3.Cross(along,across).normalized;
                var tint=Mix(baseColor,center,Ease(.017f,.56f,t));
                int start=mesh.Count;
                var weight=skin(t);
                for(int j=0;j<sides;j++)
                {
                    float a=j*2*PI/sides, x=Cos(a), y=Sin(a);
                    float midrib=Pow(1-Abs(x),7);
                    float ridge=.024f*Cos(9*x+1.6f*t);
                    float cup=x*x*(leaf?-.207f:.281f)+ridge+.09f*midrib;
                    var delta=Path(t)-root+across*(x*span)+normal*(span*(cup+.154f*y))-
                        along*(size*.074f*x*x*roll);
                    delta.z*=depth;
                    Color c=Mix(tint,edge,Max(Ease(.612f,1,t),.71f*Ease(.719f,1,Abs(x))));
                    c=Mix(c,leaf?Hex(0xd9ef72):Colors.Belly,midrib*(leaf?.397f:.172f));
                    mesh.Point(root+delta,Shade(c,1+ridge),weight,finish,x,y,t);
                }
                if(i>0)mesh.Band(start-sides,sides);
                if(i==0 || i==rings)mesh.Pole(start,sides,i==0?-along:along);
            }
        }

        void Blossom()
        {
            float rank=L(Trait.Shell);
            bool night=genes.AspectOf(Trait.Shell)==Aspect.Moon;
            float k=Power(Trait.Shell);
            float open=Ease(.2f,1,k);
            float end=TailJoin();
            float z=Slide(Lerp(.113f,end-.149f,.537f),Modifier.BackPosition);
            var seat=Surface(z,PI*.5f);
            var anchor=Backbone(z);
            int parent=anchor.T<.5f?anchor.A:anchor.B;
            flowerStem=Joint("Flower stem",seat,parent,waveRoot:true);
            float scale=(.49f+.51f*rank)*(.875f+.144f*width)*(.58f+.54f*k);
            float span=HasSlot(Slot.Sides)?.62f:1;
            float depth=Min(1,Max(.308f,Min(z-.052f,end-z-.034f))/(.996f*scale));
            float liftFlower=scale*(.167f+.131f*open);
            var core=seat+Vector3.up*liftFlower;
            int first=mesh.Count;
            int baseLeaves=first;
            Skin Root(float t)=>t<.394f?new Skin(anchor.A,anchor.B,Lerp(anchor.T,parent==anchor.A?0:1,t/.394f)):
                new Skin(parent,flowerStem,Ease(.394f,.778f,t));
            mesh.Tube(t=>Vector3.Lerp(seat-Vector3.up*.134f,core,t),
                t=>Vector2.one*scale*(.187f+.079f*Sin(PI*t)),
                t=>Mix(Colors.Base,LeafGreen,Ease(.13f,.59f,t)),Root,Finish.Satin,12,18);
            BlendSocket(first,.091f);
            for(int j=0;j<9;j++)
            {
                float a=j*2*PI/9;
                var axis=RadialBlade(a);
                float reach=(.829f+.125f*Cos(7*a))*scale*span;
                Blade(seat+Vector3.up*(.035f*scale),axis,reach,scale*(.059f+.114f*Cos(a*3)),.282f*scale*span,
                    scale*.206f,Root,Hex(0x12563e),LeafGreen,Hex(0xb9ec5f),Finish.Petal,depth,true);
            }
            DetailRange(baseLeaves,night?Detail.Pearl:Detail.Leaf);
            RecordBud(Trait.Shell,first,seat);
            Color rootTint=night?Hex(0x32246d):Hex(0xffb054);
            Color tint=night?Hex(0x206cff):Hex(0xff90b3);
            Color rim=night?Hex(0x63fdff):Hex(0xe62e79);
            var finish=night?Finish.Luminous:Finish.Petal;
            const int groups=12;
            corolla=new int[groups];
            for(int j=0;j<groups;j++)corolla[j]=Joint("Petals "+j,core,flowerStem);
            // Closed, overlapping bracts part as the outer petals unfurl.
            // Successive rings overlap the gaps in the previous ring.
            for(int row=0;row<4;row++)
            {
                bool green=row==0;
                int count=green?7:row==1?12:row==2?10:7;
                for(int j=0;j<count;j++)
                {
                    float a=2*PI*(j+.393f*row)/count;
                    var axis=RadialBlade(a);
                    float stagger=1+.057f*Sin(j*3.79f+row);
                    float closed=green?.516f:.352f-.072f*row;
                    float spread=green?.707f:1.132f-.214f*row;
                    float reach=scale*Lerp(closed,spread,open)*span*stagger;
                    float rise=green?.385f-.237f*open:
                        Lerp(.658f+.063f*row,.089f+.181f*row,open);
                    float w=scale*span*(green?.186f:.203f+.094f*open-.017f*row)*(night?.569f:1);
                    var origin=core+axis*(.062f*scale)+Vector3.up*(green?-.084f:.036f*row)*scale;
                    int joint=corolla[RoundToInt(a*groups/(2*PI))%groups];
                    Skin Petal(float t)=>new Skin(flowerStem,joint,Ease(.078f,.884f,t));
                    first=mesh.Count;
                    if(open==0 && !green)
                    {
                        // Curved petals meet at a point above a swelling bud.
                        Vector3 Wrap(float t)
                        {
                            var x=axis*(reach*(.391f*(1-t)+.945f*Sin(PI*t)));
                            x.z*=depth;
                            return core+x+Vector3.up*(t*rise*scale);
                        }
                        mesh.Tube(Wrap,t=>new Vector2(w,.048f*scale)*Pow(1-t,.581f)*(1+.741f*Sin(PI*t)),
                            t=>Mix(tint,rim,t),Petal,Finish.Petal,18,12,Vector3.Cross(axis,Vector3.up));
                    }
                    else
                    {
                        float bend=green?.076f:night?.108f:-.067f;
                        Blade(origin,axis,reach,scale*rise*stagger,w,scale*bend,Petal,
                            green?Hex(0x1a6045):rootTint,green?LeafGreen:Mix(tint,Colors.Belly,.151f*row),
                            green?Hex(0x91d652):rim,green?Finish.Petal:finish,depth,green);
                    }
                    DetailRange(first,night?Detail.Pearl:green?Detail.Leaf:Detail.Blossom);
                    RecordBud(Trait.Shell,first,core);
                }
            }
            if(open==0)
            {
                ShapeBack(Trait.Shell,baseLeaves,seat);
                return;
            }
            first=mesh.Count;
            float h=(.634f-.236f*open)*scale;
            var heart=core+Vector3.up*h;
            var gold=night?Hex(0x388eca):Hex(0xffac17);
            mesh.Oval(heart,new Vector3(.195f,.141f,.195f*depth)*scale,gold,flowerStem,finish);
            for(int j=0;j<23;j++)
            {
                float u=Sqrt((j+.5f)/23);
                var axis=RadialBlade(2.39996f*j);
                axis.z*=depth;
                var tip=heart+(axis*(.28f*u)+Vector3.up*(.151f+.126f*u+.034f*Sin(j*2.7f)))*scale;
                mesh.Stem(core,heart+axis*(u*.161f*scale),tip,.014f*scale,.009f*scale,
                    gold,night?Hex(0x3652be):Colors.Belly,flowerStem,finish,9,6);
                mesh.Oval(tip,new Vector3(.029f,.047f,.029f)*scale,
                    night?Hex(0x82fff2):Hex(0xffde35),flowerStem,finish,default,10,7);
            }
            DetailRange(first,Detail.Inlay);
            RecordBud(Trait.Shell,first,core);
            // Every petal shares the stem and several share a hinge. Apply
            // the shape once after collecting their individual growth ranges.
            ShapeBack(Trait.Shell,baseLeaves,seat);
        }

        void AnimateBotany(float time,float travel,float shine)
        {
            if(corolla!=null)
            {
                bones[flowerStem].localRotation=Quaternion.Euler(
                    2.21f*Sin(time*2.17f)-travel*(3.61f+2.84f*Sin(gait)),0,2.36f*Sin(time*1.79f));
                for(int i=0;i<corolla.Length;i++)
                {
                    float angle=i*2*PI/corolla.Length;
                    float bend=2.74f*Sin(time*2.42f-angle)+travel*2.23f*Sin(gait+angle)-7*shine;
                    bones[corolla[i]].localRotation=Quaternion.AngleAxis(bend,Vector3.Cross(Vector3.up,RadialBlade(angle)));
                }
            }
            if(flameJoints==null)return;
            for(int i=0;i<flameJoints.Length;i++)
            {
                float flick=Sin(time*(9.13f+i*.437f)+i*2.34f);
                var tongue=bones[flameJoints[i]];
                tongue.localScale=new Vector3(1+.102f*flick,1-.179f*flick+.218f*shine,1);
                tongue.localRotation=Quaternion.Euler(8.1f*flick+17*travel,0,10*Sin(time*11.38f+i*4));
            }
        }
    }
}
