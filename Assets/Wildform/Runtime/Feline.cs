using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        Color FelineCoat(float z,float angle)
        {
            // Paint along the same meridians as the face so the markings
            // follow the orbit, jaw and throat through head and neck edits.
            float radius=CrossSection(z);
            float x=Abs(Cos(angle))*radius, y=Sin(angle)*radius;
            float front=Ease(.43f,.83f,-z/nose);
            float chin=Ease(-.21f,-.58f,y)*(1-Ease(-.24f,.31f,z));
            float cheek=Exp(-Pow((x-.61f)/.235f,2)-Pow((y-.033f)/.29f,2));
            float arch=Exp(-Pow((x-.459f)/.28f,2)-Pow((y-.38f)/.244f,2));
            float bridge=Exp(-Pow((x-.219f)/.107f,2)-Pow((y-.15f)/.409f,2));
            var coat=Mix(Colors.Base,Colors.Belly,.79f*chin+.428f*front*cheek);
            coat=Mix(coat,Colors.Ink,front*(.55f*arch+.343f*bridge)*felineRank);
            if(genes.AspectOf(Trait.Snout)==Aspect.Bloom)
            {
                float k=Power(Trait.Snout)*felineRank*Ease(.19f,.53f,-z/nose);
                float grain=.5f+.5f*Cos(29*x-18*y+4*Sin(3*y-5*x));
                float blade=Pow(grain,3);
                var ivory=Mix(Hex(0x406550),Hex(0xcee0b1),.23f+.77f*blade+.5f*bridge);
                coat=Mix(coat,Mix(ivory,Hex(0x13352d),.76f*arch+.44f*cheek),k);
            }
            return coat;
        }

        void FelineOrbit(int side,float y,Vector2 size,int lens)
        {
            var seat=pivots[lens];
            var rot=LensRotation(seat,y);
            float k=felineRank;
            Vector3 At(float u,float v,float d)=>
                seat+rot*new Vector3(side*u*size.x,v*size.y,d*size.y);
            var liner=Mix(Colors.Ink,Hex(0x160f10),.75f);
            var high=Mix(Mix(Colors.Base,Colors.Belly,.72f),Hex(0xb8b7bd),Nap);
            var brows=Mix(Colors.Accent,Colors.Ink,Nap);
            var browTint=Mix(Colors.Base,Colors.Ink,.42f*Nap);
            if(genes.AspectOf(Trait.Snout)==Aspect.Bloom)
            {
                float leaf=Power(Trait.Snout)*k;
                brows=Mix(brows,Hex(0x284634),leaf);
                browTint=Mix(browTint,Hex(0x7c9858),leaf);
                high=Mix(high,Hex(0xe6dda0),leaf);
            }
            // Heavy supraorbital arch and pale crescent below the eye.
            mesh.Tube(t=>Curve(At(-1.06f,.31f,.17f),At(-.62f,1.51f,-.26f),
                At(.69f,1.93f,-.18f),At(1.61f,.71f,.41f),t),
                t=>new Vector2(.43f,.69f)*size.y*Pow(Clamp01(Sin(PI*t)),.72f),
                t=>Mix(brows,browTint,.61f*t),_=>head,Nap>0?Finish.Down:Finish.Velvet,25,12,Vector3.forward);
            mesh.Tube(t=>Curve(At(-.89f,-.682f,-.04f),At(-.51f,-1.51f,-.144f),
                At(.83f,-1.18f,-.218f),At(1.38f,.19f,.12f),t),
                t=>new Vector2(.279f,.388f)*size.y*Sin(PI*t),
                _=>high,_=>head,Finish.Velvet,22,10,Vector3.forward);
            mesh.Tube(t=>Curve(At(-1.15f,-.24f,-.024f),At(-.72f,1.21f,-.235f),
                At(.86f,1.13f,-.195f),At(1.47f,.51f,.174f),t),
                t=>Vector2.one*(.015f+.007f*k)*Pow(Clamp01(Sin(PI*t)),.34f),
                _=>liner,_=>head,Finish.Velvet,25,9,Vector3.forward);
            mesh.Tube(t=>Curve(At(-.89f,-.36f,-.17f),At(-1.19f,-.63f,-.192f),
                At(-.86f,-1.37f,-.12f),At(-.71f,-1.89f,.12f),t),
                t=>Vector2.one*size.y*.178f*(1-t*t),t=>Mix(liner,Colors.Accent,t*t),
                _=>head,Finish.Velvet,18,9,Vector3.forward);
        }

        // Shape all the soft tissues in the nose's tangent frame. In
        // particular, the two whisker pads stay round on a narrow skull.
        int sepalStart,sepalEnd;
        void SepalMask()
        {
            sepalStart=mesh.Count;
            float k=Power(Trait.Snout)*felineRank;
            int rank=genes.AspectRank(Trait.Snout);
            // A central lance above the nose divides into a pair of
            // folded blades framing the bridge. Keep the lids exposed.
            for(int blade=0;blade<(rank<3?1:rank<5?3:5);blade++)
            {
                int sign=blade==0?0:blade%2==1?1:-1;
                bool brow=blade>2;
                float root=brow?.52f:.118f;
                float length=brow?.16f:sign==0?.571f:.46f;
                float span=(brow?.029f:sign==0?.068f:.041f)*k;
                Vector3 Leaf(float t,float across)
                {
                    float roll=Pow(Clamp01(Sin(PI*t)),.68f);
                    float x=sign*(brow?.057f+.048f*t*t:.024f+.053f*t*t);
                    x+=across*span*roll;
                    float y=root+t*length*(.41f+.59f*k);
                    float height=k*(.011f+.043f*roll*(1-.61f*Abs(across)))+.022f*t*t;
                    return Cheek(x,y,height);
                }
                const int steps=15, sides=10;
                for(int j=0;j<=steps;j++)
                {
                    float u=j/(float)steps;
                    int from=mesh.Count;
                    for(int n=0;n<sides;n++)
                    {
                        float a=2*PI*n/sides;
                        var p=Leaf(u,Cos(a))+Vector3.forward*(.013f*Sin(a)*k);
                        var c=Mix(Hex(0x47765e),Hex(0xd4e3a9),.27f+.55f*Abs(Cos(a))+.22f*u);
                        mesh.Point(p,c,head,Finish.Leaf);
                    }
                    if(j>0)mesh.Band(from-sides,sides);
                }
                mesh.Tube(t=>Leaf(t,0)-Vector3.forward*.012f,
                    t=>Vector2.one*(.009f*k*Sin(t*PI)),_=>Hex(0xffde82),_=>head,Finish.Satin,15,5);
            }
            sepalEnd=mesh.Count;
        }

        void FelineMuzzle()
        {
            float k=felineRank;
            int first=mesh.Count;
            var tip=Surface(-nose,0);
            float bloom=genes.AspectOf(Trait.Snout)==Aspect.Bloom?Power(Trait.Snout)*k:0;
            var dark=Mix(Hex(0x180f13),Colors.Ink,.23f);
            var lip=Mix(dark,Hex(0x57342a),.41f);
            var ivory=Mix(Mix(Colors.Belly,Hex(0xffecd0),.47f),Hex(0xbdbdc4),Nap);
            var whisker=Mix(Mix(ivory,Hex(0xfffcdf),.75f),Hex(0xfffdf8),Nap);
            float half=.152f+.083f*k;
            float span=.212f+.062f*k;
            float noseSpan=.145f+.072f*k;
            var chin=tip+new Vector3(0,-.339f,.078f);
            mesh.Oval(chin,new Vector3(span*1.36f,.187f,.237f),ivory,jaw,Finish.Velvet,
                Quaternion.identity,34,20,Mix(Colors.Belly,Hex(0x8d8a98),Nap));
            // The lower fringe and whiskers inherit the jaw and the padded
            // upper lip separately, so the mouth opens between them.
            if(Nap>0)
            {
                for(int j=0;j<29;j++)
                {
                    float f=j/14f-1;
                    float angle=2.39996f*j;
                    float h=Nap*(.142f+.108f*Cos(f*1.66f)+.036f*Cos(angle));
                    var at=chin+new Vector3(span*f,-.083f,-.126f+.042f*f*f);
                    Fringe(at,at+new Vector3(.056f*f,-.083f,-.123f),
                        at+new Vector3(.084f*f,-h,-.086f+.045f*Sin(angle)),
                        Vector3.right,.046f*Nap,.94f,jaw,angle);
                }
            }
            mesh.Oval(chin+new Vector3(0,.071f,-.021f),new Vector3(span*1.5f,.098f,.23f),
                dark,jaw,Finish.Velvet,Quaternion.identity,32,16);

            for(int s=-1;s<=1;s+=2)
            {
                int side=s;
                var cheek=tip+new Vector3(s*half,-.12f,.034f);
                var pad=new Vector3(span,.218f,.236f);
                var muzzle=Mix(Mix(Mix(Colors.Base,ivory,.57f),Hex(0x616470),Nap),Hex(0x508366),bloom);
                mesh.Oval(cheek,pad,muzzle,head,Finish.Velvet,
                    Quaternion.identity,40,24,ivory);

                // Follow the pad down to the corners of the mouth.
                var seam=tip+new Vector3(0,-.242f,-.173f);
                var corner=cheek+new Vector3(s*span*.83f,-.093f,-.092f);
                mesh.Tube(t=>Curve(seam,seam+new Vector3(.158f*side,-.094f,-.017f),
                    corner+new Vector3(-side*.062f,-.141f,-.033f),corner,t),
                    t=>Vector2.one*(.012f+.014f*Sin(t*PI)),t=>Mix(dark,lip,t),_=>head,
                    Finish.Velvet,24,8,Vector3.up);
                for(int row=0;row<3;row++)
                for(int j=0;j<5;j++)
                {
                    float u=.058f+.178f*j+.033f*row;
                    float v=.328f-.281f*row+.053f*Sin(5*u+row*.38f);
                    var ray=new Vector3(s*u,v,-Sqrt(1-u*u-v*v));
                    var root=cheek+Vector3.Scale(pad,ray);
                    float dot=.014f-.002f*row;
                    mesh.Oval(root,new Vector3(dot,dot*.84f,dot*.68f),lip,head,Finish.Velvet,
                        Quaternion.identity,8,5);
                    if((j+row)%2!=0)continue;
                    float length=(.38f+.284f*k)*(.89f+.179f*Sin(2.41f*j+row))*(1+1.049f*Nap+.85f*bloom);
                    var end=root+new Vector3(s*length,-.089f-.102f*row+.157f*u+Nap*(-.087f-.081f*row),-.264f+.277f*u);
                    var bend=root+new Vector3(s*.33f*length,.056f-.069f*row+.242f*Nap,-.204f+.08f*u);
                    int strand=mesh.Count;
                    mesh.Tube(t=>Curve(root,bend,end,t),t=>Vector2.one*(.0073f*(1+Nap*.68f)*(1-t)),
                        t=>Mix(Mix(Colors.Base,lip,Nap),whisker,Ease(0,.28f,t)),_=>head,
                        Nap>0?Finish.Velvet:Finish.Satin,16,5,Vector3.up);
                    MarkWhisker(strand,root);
                }
            }

            // A dark inverted triangle with raised wings and two swept nostrils.
            int padStart=mesh.Count;
            var basePoint=tip+new Vector3(0,-.09f,-.183f);
            mesh.Tube(t=>basePoint+new Vector3(0,.246f*t,.052f*t),
                t=>new Vector2(noseSpan*(.293f+.822f*Ease(0,.751f,t)),.122f)*
                    Pow(Clamp01(Sin(PI*t)),.44f),
                t=>Mix(dark,Mix(Hex(0x694036),Hex(0x877783),Nap),.68f*Ease(.39f,.84f,t)),_=>head,
                Finish.Velvet,26,34,Vector3.right);
            ShapeNose(padStart,mesh.Count,basePoint);
            mesh.Stem(basePoint,tip+new Vector3(0,-.156f,-.171f),
                tip+new Vector3(0,-.255f,-.181f),.023f,.012f,dark,lip,head,Finish.Velvet);
            int rimStart=mesh.Count;
            for(int s=-1;s<=1;s+=2)
            {
                var from=basePoint+new Vector3(s*.067f,.102f,-.083f);
                var bend=basePoint+new Vector3(s*noseSpan*.755f,.121f,-.098f);
                var end=basePoint+new Vector3(s*noseSpan*.974f,.184f,.012f);
                mesh.Tube(t=>Curve(from,bend,end,t),t=>Vector2.one*(.008f+.023f*Sin(PI*t)),
                    _=>Hex(0x120f10),_=>head,Finish.Velvet,18,9,Vector3.up);
            }
            ShapeNose(rimStart,mesh.Count,basePoint);
            Mount(first,tip,Quaternion.identity,new Vector3(width*skullWidth,height*skullHeight,skullDepth));
            if(genes.AspectOf(Trait.Snout)==Aspect.Bloom)SepalMask();
            Bud(Trait.Snout,first,tip);
        }
    }
}
