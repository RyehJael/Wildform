using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The conductor grows from the swept horn's socket. Its shaft curls
        // inward while successively taller forks open along the outside.
        void ConductorHorn(int side,Vector3 seat,Func<float,Vector3> natural,float radius,float length,float age)
        {
            const Trait part=Trait.SweptHorns;
            const int rings=64,sides=32;
            var art=new CrownArt(genes,part);
            int first=mesh.Count,firstJoint=pivots.Count;
            // Turn up out of the brow before sweeping outward. Bury the
            // cut end of the shaft so the brow flows into the enamel.
            var root=seat+new Vector3(side*.018f,-1.47f*radius,0);
            float span=side*(HasSlot(Slot.Ears)?.74f:1)*(.73f+.27f*age);
            Vector3 Axis(float t)
            {
                var bow=HornBow(HornForm.Swept,art,t);
                bow.x*=side;
                if(HasSlot(Slot.Back))bow.z*=.64f;
                var hook=Curve(Vector3.zero,new Vector3(.64f*span,.49f,.04f),
                    new Vector3(.94f*span,1.07f,.21f),new Vector3((.46f-.31f*age)*span,1.24f,.09f),t);
                return Vector3.Lerp(natural(t)+length*bow,root+length*hook,art.At(t));
            }
            var joints=HornRig(HornForm.Swept,side,Axis);
            Skin Bind(float t)=>Chain(joints,Ease(.061f,.294f,t)*t);

            // Four polished, raised flutes run the length of each prong.
            // The gold is confined to the ridges and the charging points.
            float Rib(float t,float a)=>Cos(4*a+.63f*Sin(5*t));
            float Relief(float t,float a)=>1+.12f*Rib(t,a);
            Color Enamel(float t,float a)
            {
                float ridge=.5f+.5f*Rib(t,a);
                float flash=.58f*Pow(ridge,16);
                float stop=.09f+.2f*t+.23f*ridge+.05f*Cos(29*t+2*a)+flash;
                return art.Paint(Lerp(stop,1,Ease(.86f,1,t)));
            }
            Vector2 Section(float t)
            {
                var shape=new Vector2(.69f,.84f)*(Pow(1-t,.72f)*(1+.25f*Pow(1-t,6)));
                return radius*Vector2.Lerp(HornSection(HornForm.Swept,art,t),shape,art.At(t));
            }
            mesh.Tube(Axis,Section,t=>Enamel(t,0),Bind,Finish.Enamel,rings,sides,
                Vector3.forward,0,Enamel,Relief);
            void Tine(float at,float rise,float reach,float lean,float girth,float growth)
            {
                if(growth<=0)return;
                var start=Axis(at);
                float extent=length*growth;
                var shoulder=new Vector3(.25f*span,.42f*rise,lean*.3f);
                var end=new Vector3(reach*span,rise,lean);
                Vector3 Line(float t)=>start+extent*Curve(Vector3.zero,shoulder,end,t);
                mesh.Tube(Line,t=>new Vector2(.83f,1)*(radius*girth*growth*Pow(1-t,.77f)),
                    t=>Enamel(t,0),t=>Bind(at+(1-at)*t*.82f),Finish.Enamel,24,16,
                    Vector3.forward,0,Enamel,Relief);
            }
            Tine(.32f,.63f,.235f,-.13f,.51f,Ease(0,.77f,art.Power));
            Tine(.63f,.75f,-.225f,.16f,.49f,Ease(.21f,.97f,art.Power));
            Tine(.775f,.365f,-.146f,-.05f,.34f,Ease(.61f,1,art.Power));
            DetailRange(first,Detail.Crown,15);

            // Fit each solid before joining the tips. A flattened skull
            // still supports a tall crown, just as it does a forked horn.
            SculptAttachment(part,first,seat);
            bool mounted=hasProfile || Has(Trait.Sinuous);
            float scale=mounted?Lerp(1,Min(skullWidth,skullHeight),.45f):1;
            if(genes.AspectBranchRank(part)==AspectBranches.MaxRank)
            {
                int rim=first+rings*sides;
                var tip=.5f*(mesh.Position(rim)+mesh.Position(rim+sides/2));
                var center=new Vector3(0,seat.y,seat.z);
                Vector3 Fitted(Vector3 p)=>hasProfile?Skull(p):mounted?BodyMap(p):p;
                var middle=seat+(Fitted(center)-Fitted(seat))/scale;
                HornDischarge(side,tip,middle.x,joints[^1]);
            }
            Mount(first,seat,Quaternion.identity,Vector3.one*scale,firstJoint);
            RecordBud(part,first,seat);
        }

        // Each half follows its moving prong at one end and the same fixed
        // skull point at the other. The two paths meet above the forehead.
        void HornDischarge(int side,Vector3 tip,float center,int joint)
        {
            int first=mesh.Count;
            float span=tip.x-center;
            float size=Abs(span);
            float radius=Clamp(.043f*size,.006f,.024f);
            Skin Link(float t)=>new(joint,head,t);
            Vector3 Bolt(float t)
            {
                float ragged=Sin(PI*t);
                float flash=Sin(21*t+side)+.71f*Sin(47*t+side);
                return tip+new Vector3(-span*t,size*(.39f*t+.103f*ragged*flash),
                    size*.066f*ragged*Cos(17*t+side));
            }
            mesh.Tube(Bolt,t=>Vector2.one*radius*(1+.18f*Sin(32*t)),_=>Hex(0xffefae),
                Link,Finish.Luminous,16,8,Vector3.up);
            const float split=.625f;
            var origin=Bolt(split);
            mesh.Tube(t=>origin+size*t*new Vector3(-side*(.24f+.05f*Sin(19*t)),.55f*side,.09f),
                t=>Vector2.one*(radius*.69f*(1-t)),t=>Mix(Hex(0xffedac),Hex(0xff9d39),t),
                _=>Link(split),Finish.Luminous,10,6,Vector3.up);
            DetailRange(first,Detail.Crown,16);
        }
    }
}
