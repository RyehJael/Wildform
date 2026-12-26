using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int bellJoint;

        void CrownBuds()
        {
            float rank=L(Branch.HornBuds);
            Color dark=Mix(Colors.Ink,Hex(0x312420),.66f);
            for(int s=-1;s<=1;s+=2)
            {
                int side=s;
                int first=mesh.Count;
                var seat=Surface(-.433f*nose,PI*.5f-side*.286f);
                var tip=seat+new Vector3(side*.103f,.224f+.319f*rank,.124f);
                var bend=Vector3.Lerp(seat,tip,.53f)+Vector3.forward*.029f;
                float r=.082f+.036f*rank;
                if(genes.AspectRank(Trait.Horn)>0)
                {
                    CarveHorn(HornForm.Velvet,t=>Curve(seat-Vector3.up*.081f,bend,tip,t),
                        r,(tip-seat).magnitude,side);
                    Bud(Trait.Horn,first,seat);
                    continue;
                }
                mesh.Tube(t=>Curve(seat-Vector3.up*.081f,bend,tip,t),
                    t=>Vector2.one*r*(.808f+.558f*Pow(1-t,4)+.22f*Ease(.68f,1,t)),
                    t=>Mix(Colors.Base,dark,.719f*Ease(.381f,.96f,t)),_=>head,Finish.Leg,27,18);
                mesh.Oval(tip,Vector3.one*r*1.114f,dark,head,Finish.Satin,default,18,13,Colors.Ink);
                for(int j=0;j<11;j++)
                {
                    float a=2*PI*j/11;
                    var d=new Vector3(Cos(a),0,Sin(a));
                    mesh.Stem(tip+d*r*.586f,tip+Vector3.up*r*.99f+d*r*.889f,
                        tip+new Vector3(0,r*(1.216f+.316f*Cos(13*a)),r*.51f)+d*r*.798f,
                        r*.397f,0,dark,Mix(dark,Colors.Ink,.199f),head,Finish.Velvet,6,7);
                }
                Bud(Trait.Horn,first,seat);
            }
        }

        void LateralEar(int side,Vector3 seat,int joint,float rank)
        {
            float w=.178f+.146f*rank;
            float span=.547f+.483f*rank;
            Color lining=Mix(Colors.Belly,Hex(0xe58e79),.332f);
            const int sides=28;
            for(int i=0;i<=28;i++)
            {
                float t=i/28f;
                float r=w*Pow(Max(0,Sin(PI*t)),.687f);
                int first=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=2*PI*j/sides;
                    float v=Sin(a), f=Cos(a);
                    float cup=.544f*f-.641f*Max(0,f*f*f)*Max(0,f);
                    var p=seat+new Vector3(side*(span*t-.114f),
                        .257f*t+.128f*t*t+v*r,.116f*t-r*cup);
                    float bowl=Ease(.041f,.449f,f)*Ease(.094f,.39f,t)*(1-Ease(.716f,.944f,t));
                    var c=Mix(Colors.Base,Colors.Ink,Ease(.708f,.987f,t)*.63f);
                    mesh.Point(p,Mix(c,lining,bowl),new Skin(head,joint,Ease(.046f,.247f,t)),
                        Finish.InnerEar,v,bowl,.45f);
                }
                if(i>0)mesh.Band(first-sides,sides,side<0);
            }
        }

        // A standing brush follows the back of the fitted neck. The comb
        // is generated on the deformed rings so it keeps an even hair length.
        void CroppedCrest()
        {
            int first=mesh.Count;
            Color dark=Mix(Colors.Ink,Hex(0x35211b),.693f);
            int count=24+genes[Branch.TowerNeck]*5;
            float step=(NeckBase-Occiput-.029f)/count;
            Vector3 At(float z)=>Reshape(Surface(z,.5f*PI));
            for(int i=0;i<count;i++)
            {
                float f=(i+.5f)/count;
                float z=Lerp(NeckBase-.023f,Occiput+.006f,f);
                var p=At(z);
                var along=(At(z-.002f)-At(z+.002f)).normalized;
                var n=Vector3.Cross(Vector3.right,along).normalized;
                float h=(.116f+.063f*towerRank)*(.91f+.17f*Sin(i*11.17f))*
                    Lerp(.5f,1,Pow(Sin(PI*f),.476f));
                var root=p-n*.064f;
                var tip=p+n*h-along*(.072f+.042f*Sin(i*3.65f));
                // Widen each tuft along the curve as its neighbours spread.
                // A constant tuft count keeps the face and crest aligned
                // throughout the neck's growth blend.
                float spacing=Vector3.Distance(At(z-step*.5f),At(z+step*.5f));
                float half=.109f+.53f*spacing*(1-1/Max(1,neckScale));
                var skin=Backbone(z);
                mesh.Tube(t=>Curve(root,p+n*h*.62f,tip,t),
                    t=>new Vector2(.061f,half)*Pow(1-t*t,.739f),
                    t=>Mix(dark,Colors.Ink,t*t*.427f),_=>skin,Finish.Velvet,9,9);
            }
            mounts.Add((first,mesh.Count,Matrix4x4.identity));
            Bud(Trait.HighNeck,first,At(-.081f));
        }

        void ThroatBell()
        {
            int first=mesh.Count;
            var seat=Surface(-.463f*nose,-PI*.5f);
            float length=Min(.375f+.397f*bluntRank,Max(.105f,(Skull(seat).y-.078f)/skullHeight));
            float w=Min(.183f,.36f*length);
            bellJoint=Joint("Dewlap",seat,head);
            var dark=Mix(Colors.Ink,Hex(0x30201d),.651f);
            Vector3 Path(float t)=>seat+new Vector3(.013f*Sin(5*t),.108f-t*(length+.108f),.117f*t*t);
            Skin Bend(float t)=>new Skin(head,bellJoint,Ease(.084f,.491f,t));
            mesh.Tube(Path,t=>new Vector2(w,w*1.467f)*Pow(1-t,.681f)*(1+.316f*Sin(PI*t)),
                t=>Mix(Colors.Base,dark,Ease(.076f,.82f,t)),Bend,Finish.Satin,27,19);
            for(int i=0;i<15;i++)
            {
                float a=2*PI*i/15;
                var d=new Vector3(Cos(a),0,Sin(a));
                var p=Path(.209f)+d*w*.761f;
                var end=Path(.761f+.227f*Sin(7.4f*i))+d*w*.622f+Vector3.forward*.044f;
                mesh.Stem(p,p+Vector3.down*length*.381f+d*w*.51f,end,w*.414f,0,
                    Mix(Colors.Base,dark,.514f),dark,bellJoint,Finish.Velvet,11,8);
            }
            Bud(Trait.Snout,first,seat);
        }

        void LongMandible()
        {
            // Lay out the teeth in fitted space. Each socket follows the
            // scalloped lip, without stretching teeth along the nasal bridge.
            int first=mesh.Count;
            float size=Sqrt(skullHeight*skullWidth);
            var enamel=Mix(Hex(0xfef5cf),Colors.Belly,.41f);
            var dark=Mix(Mouth,Colors.Ink,.35f);
            for(int side=-1;side<=1;side+=2)
            {
                int s=side;
                Vector3 Lip(float t)
                {
                    float u=1-.491f*Pow(1-t,1.297f);
                    float a=-.086f+.064f*Sin(t*PI*5.1f);
                    var p=Skull(Surface(-nose*u,s>0?a:PI-a));
                    return p+new Vector3(s*.016f*size,0,-.012f*t);
                }
                mesh.Tube(Lip,t=>new Vector2(.038f,.031f)*size,
                    _=>dark,t=>new Skin(head,jaw,.45f*Ease(0,.46f,t)),Finish.Velvet,72,12,Vector3.up);
                int count=8+genes[Branch.LongJaws]*2;
                for(int row=0;row<2;row++)
                for(int j=0;j<count;j++)
                {
                    float t=(j+.228f+.504f*row)/count;
                    var p=Lip(t)+Vector3.right*(s*.012f*size);
                    bool lower=row==1;
                    float h=size*(.101f+.084f*Pow(Cos(17*t+row),4)+
                        .125f*Exp(-Pow((t-(lower?.659f:.308f))/.054f,2)));
                    var down=Vector3.up*(lower?1:-1);
                    var root=p-down*.071f*size;
                    var tip=p+down*h+Vector3.forward*.022f;
                    var skin=lower ? new Skin(head,jaw,Ease(0,.484f,t)) : new Skin(head);
                    if(genes.AspectRank(Trait.Maw)>0)
                    {
                        var element=genes.AspectOf(Trait.Maw);
                        float power=Power(Trait.Maw);
                        Vector3 Tooth(float u)
                        {
                            float curl=element switch {
                                Aspect.Moon=>.067f,Aspect.Storm=>.046f*Sin(10*u),
                                Aspect.Bloom=>-.034f,Aspect.Fire=>.061f*Sin(5*u),
                                Aspect.Frost=>.018f,_=>.033f
                            };
                            return Curve(root,p+Vector3.right*s*.052f*size,tip,u)+
                                size*power*Sin(PI*u)*Vector3.forward*curl;
                        }
                        Vane(element,Tooth,_=>skin,Vector3.forward,.054f*size,.047f*size,power,
                            j,0,false,null,12,10);
                        continue;
                    }
                    mesh.Tube(q=>Curve(root,p+Vector3.right*s*.052f*size,tip,q),
                        q=>Vector2.one*(.044f*size*Pow(1-q,.688f)*Sqrt(Ease(0,.174f,q))),
                        q=>Mix(Shade(enamel,.662f),enamel,Ease(0,.429f,q)),_=>skin,
                        Finish.Enamel,10,9,Vector3.forward);
                }
                var seat=Skull(Surface(-nose*.962f,s>0?1.017f:PI-1.017f));
                var rot=Quaternion.Euler(-62,0,-s*9);
                mesh.Oval(seat,new Vector3(.138f,.206f,.099f)*size,
                    Colors.Base,head,Finish.Leg,rot,20,12);
                mesh.Oval(seat+Vector3.up*.082f*size,new Vector3(.082f,.122f,.046f)*size,
                    dark,head,Finish.Velvet,rot,19,12);
                for(int j=0;j<8;j++)
                {
                    float u=.61f+.293f*(j+.5f)/8;
                    float angle=1.12f+.097f*Sin(6.75f*j);
                    var p=Skull(Surface(-nose*u,s>0?angle:PI-angle));
                    mesh.Oval(p,new Vector3(.07f,.032f,.131f)*size,
                        Mix(Colors.Base,Colors.Ink,.22f),head,Finish.Leg,default,10,7);
                }
            }
            mounts.Add((first,mesh.Count,Matrix4x4.identity));
            Bud(Trait.Maw,first,Skull(Cheek(0,0)));
        }
    }
}
