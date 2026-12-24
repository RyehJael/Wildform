using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The short coxa and bent femur share the same three moving links
        // as the other articulated legs. Tripods alternate across the body.
        void ThreadLeg(Limb l,int index)
        {
            float r=l.radius;
            var outwards=l.outward;
            var start=l.root;
            var end=l.ankle;
            l.knee=Vector3.Lerp(start,end,.515f)+outwards*.108f*LimbScale;
            l.knee.y=start.y+LimbScale*(.053f+.067f*LegRank);
            l.hock=Vector3.Lerp(l.knee,end,.68f)+outwards*.067f*LimbScale;
            l.footRadius=r*.61f;
            Articulate(l,index);
            int stage=genes.AspectRank(Trait.Filaments);
            var dark=Mix(Colors.Ink,Hex(0x171222),.55f);
            var warm=Mix(Colors.Glow,dark,.46f);
            void Span(Vector3 a,Vector3 b,int link,float width)
            {
                Vector3 arc=Vector3.Lerp(a,b,.46f)+Vector3.up*(.025f*LimbScale);
                mesh.Tube(t=>Curve(a,arc,b,t),t=>Vector2.one*r*width*(1+.27f*Sin(t*PI)-.25f*t),
                    t=>Mix(dark,warm,.81f*Ease(.68f,.77f,t)*(1-Ease(.8f,.89f,t))),
                    t=>LinkSkin(l,(link+t)/3),Finish.Leg,16,12);
            }
            if(stage<4) Span(start,l.knee,0,1.13f);
            if(stage<2) Span(l.knee,l.hock,1,.86f);
            Span(l.hock,end,2,.59f);
            if(stage>0)
            {
                AspectLinks(l,Trait.Filaments);
                return;
            }
            mesh.Oval(l.knee,Vector3.one*r*1.18f,dark,l.lower,Finish.Enamel);
            mesh.Oval(l.hock,Vector3.one*r*.84f,dark,l.heel,Finish.Enamel);
            TibialSpurs(l,outwards,Trait.Filaments);
        }

        void TibialSpurs(Limb l,Vector3 normal,Trait part)
        {
            bool fine=part==Trait.Filaments;
            int count=genes[part]-1;
            var ink=Mix(Colors.Ink,Colors.Accent,fine?.089f:.362f);
            for(int j=0;j<count;j++)
            {
                float t=(j+.657f)/(count+.399f);
                var start=Vector3.Lerp(l.knee,l.hock,t);
                float size=l.radius*(fine?2.974f:1.973f)*(1-.278f*t);
                var end=start+(normal+Vector3.up*(fine?.426f:-.671f))*size;
                mesh.Tube(u=>Curve(start,start+normal*size*.803f,end,u),
                    u=>new Vector2(.512f,.721f)*l.radius*(fine?.672f:1)*Pow(1-u,.827f),
                    u=>Mix(ink,Colors.Glow,u*u),_=>LinkSkin(l,(1+t)/3),Finish.Enamel,9,7,Vector3.up);
            }
        }

        void ThreadToe(Limb l)
        {
            float r=l.size;
            var p=l.ankle;
            var toe=p+l.outward*r*1.21f;
            toe.y=.34f*r;
            var dark=Mix(Colors.Ink,Hex(0x120e25),.64f);
            mesh.Stem(p,p-Vector3.up*.53f*r,toe,r*.48f,r*.27f,dark,Colors.Ink,l.sole,Finish.Foot);
            mesh.Oval(toe,new Vector3(.371f,.34f,.681f)*r,dark,l.sole,Finish.Foot,
                Quaternion.LookRotation(l.outward,Vector3.up),12,10);
        }

        void ChargedHoof(Vector3 anchor,Quaternion turn,float r,int joint,float rim)
        {
            float k=L(Branch.VoltHooves);
            float radius=r*(.976f+rim*.17f);
            var blue=Mix(Colors.Ink,Hex(0x4286ff),.74f);
            for(int row=0;row<=genes[Branch.VoltHooves]/2;row++)
            {
                float at=.235f+.213f*row;
                Vector3 Bolt(float f)
                {
                    float a=f*Tau;
                    float y=at+.068f*Sin(7*a)+.034f*Sin(15*a);
                    return anchor+turn*new Vector3(Cos(a)*radius*(.942f-at*.261f),y*r,(Sin(a)*1.09f-.147f)*radius*(1-at*.286f));
                }
                mesh.Tube(Bolt,t=>Vector2.one*(.036f+.023f*k)*r,t=>Mix(blue,Hex(0xbcffff),.5f+.5f*Sin(Tau*t*5)),_=>joint,Finish.Luminous,72,6);
            }
        }
    }
}
