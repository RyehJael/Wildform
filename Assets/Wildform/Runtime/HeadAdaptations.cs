using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int[] coilBones,petalTips;

        void CoiledFeeder()
        {
            int first=mesh.Count;
            float k=L(Trait.Coil);
            var seat=Cheek(0,-.164f,.016f);
            float radius=.137f+.157f*k;
            // Compensate for narrow heads so a round coil does not flatten
            // into itself when the thorax and skull are fitted.
            float aspect=hasProfile?Clamp(skullDepth/skullHeight,.69f,1.775f):1;
            var element=genes.AspectOf(Trait.Coil);
            float power=Power(Trait.Coil);
            float age=Ease(.2f,1,k);
            float turn=2*PI*(.754f+1.654f*k);
            var chitin=Mix(Hex(0x201720),Colors.Ink,.293f);
            Vector3 Spiral(float t)
            {
                float r=radius*(1-.874f*t);
                float angle=turn*t;
                float shape=element switch {
                    Aspect.Fire=>.134f*Sin(4*angle),Aspect.Frost=>.113f*Cos(6*angle),
                    Aspect.Bloom=>.19f*Sin(5*angle),Aspect.Storm=>.176f*Sin(3*angle),
                    Aspect.Moon=>.21f*Cos(2*angle),Aspect.Sun=>.094f*Cos(9*angle),_=>0
                };
                r*=1+power*shape;
                return seat+new Vector3(.073f*power*Sin(angle*.94f)*t,-aspect*r*Sin(angle),r*Cos(angle)-radius-.074f);
            }
            // A continuous tube rides a planar chain. Its bind pose is the
            // resting spiral, with finer segments near the tight inner curl.
            coilBones=new int[37];
            for(int i=0;i<coilBones.Length;i++)
                coilBones[i]=Joint("Feeding tube "+i,Spiral(i/36f),i==0?head:coilBones[i-1]);
            mesh.Oval(seat,new Vector3(.099f,.083f,.119f),chitin,head,Finish.Satin);
            if(element!=Aspect.None)
            {
                Vane(element,Spiral,t=>Chain(coilBones,t),Vector3.right,.064f+.035f*power,.027f,power,
                    0,0,element==Aspect.Moon,t=>1-.64f*t,144,14);
                Thread(Spiral,t=>Chain(coilBones,t),.029f,Mid(element),Light(element),
                    element==Aspect.Storm?Detail.Bolt:Detail.Inlay,144,.521f);
                Jewel(Spiral(1),Vector3.one*.061f,coilBones[^1],element);
            }
            else mesh.Tube(Spiral,t=>new Vector2(aspect,.879f*Sqrt(aspect))*(.039f-.019f*t)*(1+.133f*age*Cos(74*PI*t)),
                t=>Mix(chitin,Colors.Accent,.37f*Ease(.661f,1,t)),
                t=>Chain(coilBones,t),Finish.Satin,144,12,Vector3.right,0,
                (t,a)=>Mix(chitin,Gold,.264f*Pow(Abs(Cos(a)),7)+.511f*Ease(.937f,1,t)+
                    age*.521f*Ease(.241f,.928f,Cos(t*36*PI))));
            for(int s=-1;s<=1;s+=2)
            {
                var pad=seat+new Vector3(s*.085f,-.047f,0);
                for(int j=0;j<genes[Trait.Coil]-2;j++)
                {
                    int side=s;
                    var reach=new Vector3(side*(.087f+.018f*j),-.222f+.113f*j,-.09f-.089f*j);
                    mesh.Tube(t=>Curve(pad,pad+reach*.774f+Vector3.down*.043f,pad+reach,t),
                        t=>new Vector2(.031f,.061f)*Pow(1-t,.527f),t=>Mix(chitin,Colors.Accent,t),
                        _=>head,Finish.Satin,15,10,Vector3.right);
                }
                mesh.Oval(pad,new Vector3(.051f,.124f,.081f),chitin,head,Finish.Velvet,
                    Quaternion.Euler(25,0,s*11),16,12,Colors.Accent);
            }
            Bud(Trait.Coil,first,seat);
        }

        void UnrollFeeder(float bite,float breath,float stride)
        {
            // Solve each bend in the fitted skull frame. Removing curvature
            // from the base first preserves length as the distal coil opens.
            float previous=0;
            for(int i=0;i<coilBones.Length-1;i++)
            {
                float t=i/(float)(coilBones.Length-2);
                var d=pivots[coilBones[i+1]]-pivots[coilBones[i]];
                float angle=Atan2(d.y,-d.z)*Rad2Deg;
                float amount=Ease(.482f*t,.479f+.484f*t,bite);
                float correction=i==0 ? DeltaAngle(angle,19) : -.41f-DeltaAngle(previous,angle);
                float flick=i==0 ? breath*3+stride*1.6f : .079f*Sin(3*age+t*PI);
                bones[coilBones[i]].localRotation=Quaternion.Euler(correction*amount+flick,0,0);
                previous=angle;
            }
        }

        void ClubAntenna(int side,int index,int joint,Vector3 start,float height,float rank)
        {
            float span=height*(1.173f+.624f*rank);
            // Sweep forward out of the wing silhouette before fanning apart.
            float insect=L(Trait.Segmented);
            float spread=.483f+.71f*insect;
            var tip=start+new Vector3(side*spread,.949f-.344f*insect,-.592f-.635f*insect)*span;
            var tangent=new Vector3(side*.737f,.48f-.539f*insect,-.359f-.276f*insect).normalized;
            Vector3 Path(float t)=>Curve(start,start+new Vector3(side*.127f,.636f-.252f*insect,-.027f-.49f*insect)*span,
                tip-tangent*.526f*span,tip,t);
            var black=Mix(Hex(0x211826),Colors.Ink,.217f);
            var amber=Mix(Gold,Hex(0xffbc38),.73f);
            var light=Mix(amber,Hex(0xffec9d),.779f);
            mesh.Tube(Path,t=>Vector2.one*(.033f-.016f*Sin(t*2.168f))*(1+.451f*insect),
                t=>Mix(Colors.Base,black,Ease(0,.163f,t)),t=>new Skin(head,joint,Ease(0,.194f,t)),
                Finish.Satin,35,12,Vector3.right,0,(t,a)=>Mix(black,amber,
                    .558f*Ease(.746f,1,Cos(53*t))+.329f*Ease(.441f,.956f,t)));
            int club=lures[index]=Joint("Sensory club "+index,tip,joint);
            float length=.196f+.139f*rank+.082f*insect;
            mesh.Tube(t=>tip+tangent*((t-.047f)*length),
                t=>Vector2.one*(.051f+.024f*rank+.026f*insect)*(.531f+.821f*t)*Pow(1-t*t,.34f),
                t=>Mix(Mix(black,amber,Ease(.073f,.398f,t)),light,Ease(.634f,.937f,t)),
                _=>club,Finish.Gold,18,14);
        }

        void ButtonMuzzle()
        {
            int first=mesh.Count;
            float rank=L(Trait.ButtonSnout);
            var seat=Cheek(0,-.169f,-.044f);
            float r=.129f+.077f*rank;
            if(Has(Trait.Tusks))r*=.785f;
            Color cream=Mix(Colors.Belly,Colors.Base,.14f);
            Color leather=Mix(Hex(0x241526),Colors.Ink,.153f);
            mesh.Oval(seat+new Vector3(0,-.718f*r,-.507f*r),
                new Vector3(1.144f,.562f,.789f)*r,cream,jaw,Finish.Velvet);
            for(int side=-1;side<=1;side+=2)
            {
                int s=side;
                var pad=seat+new Vector3(s*.643f,-.146f,-.416f)*r;
                mesh.Oval(pad,new Vector3(.957f,.801f,1.107f)*r,cream,head,Finish.Satin,
                    Quaternion.Euler(0,side*8,0),27,17,Shade(cream,.836f));
                Vector3 Smile(float t)
                {
                    float x=t*1.278f-.643f;
                    float y=-.266f-.277f*Sin(t*PI)+.181f*t;
                    float z=-1.107f*Sqrt(Max(.001f,1-x*x/.916f-y*y/.642f));
                    return pad+Quaternion.Euler(0,side*8,0)*new Vector3(s*x,y,z-.024f)*r;
                }
                mesh.Tube(Smile,t=>Vector2.one*r*.077f*Pow(1-t*t,.466f),_=>leather,
                    _=>new Skin(head,jaw,.129f),Finish.Velvet,21,9,Vector3.up);
                int stage=genes[Trait.ButtonSnout];
                for(int j=0;j<stage;j++)
                {
                    float x=.138f+.236f*(j%3),y=.098f+.324f*(j/3);
                    float z=-1.107f*Sqrt(1-x*x/.916f-y*y/.642f);
                    var p=pad+Quaternion.Euler(0,side*8,0)*new Vector3(s*x,y,z)*r;
                    MuzzleHair(p,s,j,stage,r,cream,Mix(cream,Colors.Ink,.649f));
                }
            }
            var tip=seat+new Vector3(0,.203f,-1.421f)*r;
            mesh.Oval(tip,new Vector3(.699f,.46f,.419f)*r,leather,head,Finish.Enamel,default,25,16);
            mesh.Oval(tip+new Vector3(-.186f,.151f,-.361f)*r,new Vector3(.139f,.079f,.051f)*r,
                Mix(cream,leather,.374f),head,Finish.Enamel);
            if(genes.AspectRank(Trait.ButtonSnout)>0)AspectNose(Trait.ButtonSnout,tip,r);
            Bud(Trait.ButtonSnout,first,seat);
        }

        void LeafEar(int side,int index,Vector3 seat,int joint,float rank)
        {
            var root=seat-new Vector3(side*.096f,.127f,0);
            float k=Power(Trait.FanEars);
            float height=(.52f+.76f*rank)*(.68f+.32f*k);
            float span=(.83f+.78f*rank)*(.736f+.264f*k);
            float curl=.64f+.36f*k;
            var end=root+new Vector3(side*span,height,.092f+.077f*k);
            petalTips??=new int[2];
            int tip=petalTips[index]=Joint("Leaf tip "+index,Vector3.Lerp(root,end,.684f),joint);
            Skin BoneAt(float t)=>t<.28f ? new Skin(head,joint,Ease(0,.28f,t)) :
                new Skin(joint,tip,Ease(.536f,.864f,t));
            Vector3 Leaf(float t,float u,float v)
            {
                float shape=Pow(Max(0,Sin(t*PI)),.698f);
                float blade=(.45f+.38f*rank)*(.67f+.33f*k)*shape*(1-.16f*t)*(1+.048f*k*Sin(31*t));
                blade*=1+.17f*k*Sin(2*PI*t);
                float z=shape*(.116f-.274f*u*u*curl+.046f*v)+.084f*t*t*Cos(13*t)+.246f*t*k;
                return Vector3.Lerp(root,end,t)+new Vector3(-.639f*side*blade*u,
                    .161f*t*Sin(PI*t)+.811f*blade*u,z);
            }
            Color green=Mix(Hex(0x096244),Colors.Base,.082f);
            Color lime=Mix(Hex(0x97e83c),Colors.Glow,.084f);
            int lamina=mesh.Count;
            const int sides=48;
            for(int i=0;i<=41;i++)
            {
                float t=i/41f;
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=2*PI*j/sides, u=Cos(a),v=Sin(a);
                    var c=Mix(green,lime,.544f*t+.206f*(1-u*u));
                    c=Mix(c,Gold,Max(Ease(.918f,.994f,Abs(u)),Ease(.789f,.975f,t)));
                    mesh.Point(Leaf(t,u,v),Mix(Shade(green,.58f),c,Ease(.02f,.39f,t)),BoneAt(t),
                        Finish.Petal,u,v,t);
                }
                if(i>0)mesh.Band(start-sides,sides,side<0);
            }
            DetailRange(lamina,Detail.Leaf);
            int veins=mesh.Count;
            mesh.Tube(t=>Leaf(t,0,-1),t=>Vector2.one*.029f*(1-t*t)*Ease(.069f,.211f,t),
                t=>Mix(Colors.Belly,Gold,t),BoneAt,Finish.Petal,31,9);
            // Keep every vein paired with its earlier vertices. Short side
            // veins unfurl in turn without shrinking the whole leaf.
            int stage=genes.AspectRank(Trait.FanEars);
            const int pairs=3+Catalogue.MaxRank;
            for(int j=0;j<pairs;j++)
            for(int s=-1;s<=1;s+=2)
            {
                float reach=j%2==0?1:.116f+.884f*Ease(j/2+1,j/2+2,stage);
                float u=s*reach;
                float a=.169f+.567f*j/(pairs-1);
                float T(float t)=>a+.203f*reach*reach*t*t+.043f*reach*t;
                mesh.Tube(t=>Leaf(T(t),u*t*.953f,-Sqrt(1-.9082f*u*u*t*t)),
                    t=>Vector2.one*((.005f+.009f*reach)*(1-t*t)),t=>Mix(lime,Gold,t),t=>BoneAt(T(t)),Finish.Petal,16,7);
            }
            DetailRange(veins,Detail.Inlay);
        }
    }
}
