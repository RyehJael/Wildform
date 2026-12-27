using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int[] coilBones;

        void CoiledFeeder()
        {
            int first=mesh.Count;
            float k=L(Trait.Coil);
            var seat=Cheek(0,-.164f,.016f);
            float radius=.137f+.157f*k;
            // Compensate for narrow heads so a round coil does not flatten
            // into itself when the thorax and skull are fitted.
            float aspect=hasProfile?Clamp(skullDepth/skullHeight,.69f,1.775f):1;
            var art=new SurfaceArt(genes,Trait.Coil);
            var element=art.Family;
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
                if(power>0)
                {
                    var cut=MouthRelief(art,t,angle);
                    r*=1+art.Grow(t)*Ease(0,.12f,t)*(.68f*shape+.27f*cut.x);
                    angle+=.19f*art.Grow(t)*cut.y*t;
                }
                float lip=power>0?Lerp(-.016f,.074f,Ease(0,.079f,t)):.074f;
                return seat+new Vector3(.073f*power*Sin(angle*.94f)*t,-aspect*r*Sin(angle),r*Cos(angle)-radius-lip);
            }
            // A continuous tube rides a planar chain. Its bind pose is the
            // resting spiral, with finer segments near the tight inner curl.
            coilBones=new int[37];
            for(int i=0;i<coilBones.Length;i++)
                coilBones[i]=Joint("Feeding tube "+i,Spiral(i/36f),i==0?head:coilBones[i-1]);
            if(element!=Aspect.None)
            {
                // The first section grows straight out of the lip. Widen
                // across the coil, leaving room between successive turns.
                Vector2 Width(float t)
                {
                    float lip=1-Ease(0,.09f,t);
                    return new Vector2(.044f+.042f*art.Grow(t)+.029f*lip,.034f+.049f*lip)*
                        ((1-.57f*t)*Sqrt(aspect));
                }
                Color Paint(float t,float a)=>MouthPaint(art,chitin,t,MouthRelief(art,t,a).z+.116f*Cos(46*PI*t));
                mesh.Tube(Spiral,Width,t=>Paint(t,0),t=>Chain(coilBones,t),Finish.Enamel,
                    176,18,Vector3.right,0,Paint,(t,a)=>1+.69f*art.Grow(t)*MouthRelief(art,t,a).x);
            }
            else
            {
                mesh.Oval(seat,new Vector3(.099f,.083f,.119f),chitin,head,Finish.Satin);
                mesh.Tube(Spiral,t=>new Vector2(aspect,.879f*Sqrt(aspect))*(.039f-.019f*t)*(1+.133f*age*Cos(74*PI*t)),
                t=>Mix(chitin,Colors.Accent,.37f*Ease(.661f,1,t)),
                t=>Chain(coilBones,t),Finish.Satin,144,12,Vector3.right,0,
                (t,a)=>Mix(chitin,Gold,.264f*Pow(Abs(Cos(a)),7)+.511f*Ease(.937f,1,t)+
                    age*.521f*Ease(.241f,.928f,Cos(t*36*PI))));
            }
            for(int s=-1;s<=1;s+=2)
            {
                var pad=seat+new Vector3(s*.085f,-.047f,0);
                for(int j=0;j<genes[Trait.Coil]-2;j++)
                {
                    int side=s;
                    var reach=new Vector3(side*(.087f+.018f*j),-.222f+.113f*j,-.09f-.089f*j);
                    mesh.Tube(t=>Curve(pad,pad+reach*.774f+Vector3.down*.043f,pad+reach,t),
                        t=>new Vector2(.031f,.061f)*Pow(1-t,.527f)*(1+power*.49f*MouthRelief(art,t,0).x),
                        t=>MouthPaint(art,Mix(chitin,Colors.Accent,t),t,.29f+.36f*t),
                        _=>head,Finish.Satin,15,10,Vector3.right);
                }
                mesh.Oval(pad,new Vector3(.051f,.124f,.081f),Mix(chitin,art.Ink,power),head,Finish.Velvet,
                    Quaternion.Euler(25,0,s*11),16,12,Mix(Colors.Accent,art.Tip,power));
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
            if(genes.AspectRank(Trait.ButtonSnout)>0)
                SculptNoseRange(Trait.ButtonSnout,tip,r,first,mesh.Count);
            Bud(Trait.ButtonSnout,first,seat);
        }
    }
}
