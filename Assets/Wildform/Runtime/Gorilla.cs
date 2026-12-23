using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Grow the sagittal crest out of the existing head rings. Accessories
        // follow the same surface, including the slope back toward the neck.
        float ApeDome(Vector3 p)
        {
            float forehead=Ease(.369f,.865f,(p.y-lift)/height);
            float arch=Rounded((p.z/nose+.47f)/.327f);
            float ridge=Rounded(p.x/(width*.441f));
            return height*skullHeight*L(Branch.ApeMuzzle)*forehead*arch*(.099f+.193f*ridge);
        }

        Color ApeCoat(float z,float angle)
        {
            float k=L(Branch.ApeMuzzle);
            float r=CrossSection(z);
            float x=Abs(Cos(angle))*r,y=Sin(angle)*r;
            float mask=Ease(.44f,.87f,-z/nose)*(1-Ease(.44f,.83f,x));
            float socket=Exp(-Pow((x-.285f)/.285f,2)-Pow((y-.224f)/.21f,2));
            return Mix(Colors.Base,Colors.Ink,k*mask*(.442f+.536f*socket));
        }

        void ApeOrbit(int s,float y,Vector2 size,int lens)
        {
            // The orbital ridges stay with the skull while the lens blinks.
            var seat=pivots[lens];
            var rot=LensRotation(seat,y);
            Vector3 At(float x,float h,float z)=>seat+rot*new Vector3(s*x*size.x,h*size.y,z*size.y);
            var hide=Mix(Colors.Base,Hex(0x433a3b),.36f);
            var pit=Mix(Colors.Ink,Hex(0x0d0a0c),.68f);
            // A low, forward-projecting brow with a continuous medial bridge.
            // Keep the eye slit entirely clear under the upper orbital shelf.
            Vector3 Brow(float t)=>Curve(At(-2.948f,1.826f,.132f),At(-1.247f,2.525f,-2.399f),
                At(1.275f,2.997f,-1.638f),At(2.608f,.596f,.839f),t);
            mesh.Tube(Brow,t=>new Vector2(1.669f,1.219f)*size.y*Pow(Clamp01(Sin(PI*t)),.483f),
                t=>Mix(hide,Colors.Base,t),_=>head,Finish.Leg,28,18,Vector3.forward);
            mesh.Tube(t=>Curve(At(-1.41f,.161f,.114f),At(-.83f,1.298f,-.804f),
                At(.64f,1.51f,-.684f),At(1.46f,.166f,.163f),t),
                t=>new Vector2(.493f,.241f)*size.y*Sin(PI*t),_=>pit,_=>head,Finish.Velvet,21,11,Vector3.forward);
            mesh.Tube(t=>Curve(At(-1.272f,-.064f,.099f),At(-.754f,-1.786f,-.787f),
                At(.852f,-1.596f,-.531f),At(1.351f,-.173f,.11f),t),
                t=>new Vector2(.537f,.352f)*size.y*Sin(PI*t),_=>hide,_=>head,Finish.Velvet,21,11,Vector3.forward);
            for(int crease=0;crease<2;crease++)
                mesh.Tube(t=>Curve(At(-1.08f,-.831f-.35f*crease,-.102f),
                    At(.26f,-2.727f-.77f*crease,-.459f),At(1.372f,-.576f-.38f*crease,.138f),t),
                    t=>Vector2.one*size.y*.103f*Sin(PI*t),_=>pit,_=>head,Finish.Velvet,15,7);
        }

        // Taper the guard hairs into the undercoat at the root, and soften
        // their specular edges with the normal of the surface underneath.
        void ApeHair(System.Func<float,Vector3> path,Vector3 outward,float w,Color tip,
            System.Func<float,Skin> skin)
        {
            var across=Vector3.Cross(path(1)-path(0),outward).normalized;
            var shade=Mix(Colors.Base,Colors.Ink,.12f);
            int start=mesh.Count;
            mesh.Tube(path,t=>new Vector2(w,.477f*w)*(Sqrt(Clamp01(t*4.2f))*Pow(1-t,.858f)),
                t=>Mix(shade,tip,.143f+.857f*t),skin,Finish.Hair,7,5,across);
            for(int i=start;i<mesh.Count;i++)mesh.BlendNormal(i,outward,.739f);
        }

        void ApeRuff(float k)
        {
            // Stagger the follicles and vary the span along the same curved
            // surface as the skull, so there is no raised edge around the mane.
            if(!HasSlot(Slot.Crown))
            {
                for(int j=0;j<118;j++)
                {
                    float side=2*Repeat(.618034f*j,1)-1;
                    float sweep=Sin(2.38f*j),wave=Sin(1.74f*j);
                    float z0=Lerp(-.827f,-.413f,j/117f)+.103f*side*side+.042f*sweep;
                    float span=Min(.247f+.072f*wave,-.224f-z0);
                    var tone=Mix(Colors.Base,Colors.Accent,.178f+.132f*sweep);
                    var normal=new Vector3(.616f*side,.797f,z0*.781f).normalized;
                    Vector3 Bristle(float t)
                    {
                        float z=nose*(z0+span*t);
                        float angle=PI*.5f-side*(.853f+.13f*t)+.039f*t*sweep;
                        float puff=.018f*Sin(PI*t)+(.037f+.026f*wave)*t*t-.039f*(1-t);
                        return Surface(z,angle)+normal*(height*k*puff);
                    }
                    ApeHair(Bristle,normal,height*k*(.041f+.015f*wave),tone,_=>head);
                }
            }
            bool ears=Has(Trait.RoundEars);
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<94;j++)
            {
                float u=(j+.35f)/94;
                float wave=Sin(2.47f*j+s),split=Cos(j*1.371f);
                float angle=Lerp(.851f,-.774f,u)+.061f*wave;
                float z0=-.847f+.17f*Repeat(.618034f*j,1)+.071f*angle*angle;
                float span=.153f+.067f*wave+.076f*u;
                float trim=ears?Rounded((angle-.419f)/.316f):0;
                var normal=new Vector3(s*Cos(angle),Sin(angle),z0).normalized;
                var tip=Mix(Colors.Base,Colors.Accent,.164f+.144f*split);
                Vector3 Guard(float t)
                {
                    // Flow down from the temples and turn in under the jaw.
                    float a=angle-(.303f+.154f*u+.092f*split)*t;
                    float puff=.061f*Sin(PI*t)+(.081f+.026f*split)*t*t-.027f*(1-t);
                    var p=Surface(nose*(z0+span*(1-.36f*trim)*t),s==1?a:PI-a);
                    p+=normal*(width*k*(puff-.091f*trim*t));
                    p.y-=height*k*.086f*u*t*t;
                    return p;
                }
                ApeHair(Guard,normal,k*height*(.044f+.017f*split),tip,_=>head);
            }
        }

        void ApeMuzzle(float k)
        {
            ApeRuff(k);
            var shade=Mix(Colors.Base,Colors.Ink,.47f);
            // Build the projecting mouth and nose in a tangent frame so
            // that the lips still meet as the nasal bridge is shortened.
            int first=mesh.Count;
            var muzzle=Surface(-nose,0);
            var dark=Mix(Colors.Ink,Hex(0x110f11),.73f);
            var leather=Mix(Colors.Base,Hex(0x504747),.44f);
            var lip=Mix(dark,Hex(0x543f40),.58f);
            float widthLip=.329f+.127f*k;
            Vector3 At(float x,float y,float z)=>muzzle+new Vector3(x,y,z);
            mesh.Oval(At(0,-.369f,.129f),new Vector3(widthLip,.317f,.362f),shade,jaw,
                Finish.Leg,Quaternion.identity,40,25,dark);
            mesh.Oval(At(0,-.151f,.112f),new Vector3(widthLip*1.098f,.364f,.414f),
                leather,head,Finish.Leg,Quaternion.identity,42,28,shade);
            // The lower lip follows the jaw. Upper corners turn into the cheeks.
            Vector3 Line(float t)
            {
                float x=2*t-1;
                return At(widthLip*.966f*x,-.359f+.012f*x*x,-.244f+.231f*x*x);
            }
            mesh.Tube(t=>Line(t)-new Vector3(0,.054f,-.028f),
                t=>new Vector2(.106f,.078f)*Pow(Clamp01(Sin(PI*t)),.51f),_=>lip,
                _=>jaw,Finish.Leg,34,14,Vector3.forward);
            mesh.Tube(Line,t=>Vector2.one*.029f*Pow(Clamp01(Sin(PI*t)),.347f),
                _=>dark,_=>head,Finish.Velvet,36,10,Vector3.up);
            // Radiating furrows texture the upper lip.
            for(int n=-6;n<=6;n++)
            {
                float u=n/6f;
                var bottom=Line(.5f+.266f*u);
                var top=At(.214f*u,-.076f,-.303f+.042f*u*u);
                mesh.Tube(t=>Curve(top,Vector3.Lerp(top,bottom,.57f)+Vector3.back*.036f,bottom,t),
                    t=>Vector2.one*(.006f*Sin(PI*t)),_=>shade,_=>head,Finish.Velvet,11,6,Vector3.right);
            }
            int padStart=mesh.Count;
            float half=.192f+.151f*k;
            mesh.Oval(At(0,.082f,-.209f),new Vector3(half,.183f,.161f),shade,head,
                Finish.Leg,Quaternion.identity,40,24,dark);
            mesh.Oval(At(0,.18f,-.061f),new Vector3(half*.646f,.215f,.252f),shade,head,
                Finish.Leg,Quaternion.identity,30,16);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*half*.495f;
                var wing=At(x,.063f,-.268f);
                var rotation=Quaternion.Euler(0,-s*17,24*s);
                mesh.Oval(wing,new Vector3(half*.54f,.139f,.127f),shade,head,Finish.Leg,
                    rotation,26,18,dark);
                var nostril=wing+new Vector3(s*.008f,-.006f,-.109f);
                mesh.Oval(nostril,new Vector3(half*.322f,.076f,.045f),Hex(0x09070a),head,Finish.Velvet,rotation,26,15);
                mesh.Tube(t=>nostril+rotation*new Vector3(half*.376f*Cos(PI*t),.085f*Sin(PI*t),-.022f),
                    t=>Vector2.one*(.019f*Sin(PI*t)),_=>leather,_=>head,Finish.Leg,17,8);
            }
            if(genes.AspectRank(Trait.Snout)>0)AspectNose(Trait.Snout,At(0,.077f,-.386f),half);
            ShapeNose(padStart,mesh.Count,At(0,.065f,-.247f));
            Mount(first,muzzle,Quaternion.identity,new Vector3(width*skullWidth,height*skullHeight,skullDepth));
            Bud(Trait.Snout,first,muzzle);
        }

        bool ApeDigits(Trait? shoe)=>!shoe.HasValue || shoe==Trait.Paws &&
            !Has(Trait.RaptorFeet) && !Has(Branch.GrippingPaws) && !Has(Branch.SnowPaws);

        void ApeLimb(Limb l,int index,float k)
        {
            bool hind=l.hind;
            float scale=LimbScale*legSupport;
            float bend=Min(l.root.y-l.ankle.y,1.94f*scale);
            float flex=Min(.265f*bend,l.spacing*.324f);
            l.knee=Vector3.Lerp(l.root,l.ankle,hind?.467f:.438f)+
                new Vector3(l.side*(hind?.034f:.143f)*scale,0,flex*(hind?-1:.587f));
            l.hock=Vector3.Lerp(l.root,l.ankle,hind?.801f:.794f)+
                new Vector3(l.side*.017f*scale,0,flex*(hind?.392f:.161f));
            Articulate(l,index);
            float width=Min(l.radius*(hind?2.024f:1.931f+.862f*k),l.socketWidth*1.033f);
            float depth=Min(width*(hind?1.223f:1.091f),l.spacing*.43f);
            l.depth=depth;
            l.footRadius=Min(l.size*(hind?.785f:.946f),l.radius*1.28f);
            Color skin=Mix(Colors.Base,Colors.Ink,.423f);
            const int rings=65,sides=48;
            int first=mesh.Count;
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                float shoulder=Rounded((t-.15f)/.127f);
                float biceps=Rounded((t-.247f)/.091f);
                float elbow=Rounded((t-.347f)/.048f);
                float forearm=Rounded((t-.487f)/.135f);
                float wrist=Rounded((t-.795f)/.082f);
                float taper=Ease(.154f,hind?.589f:.722f,t);
                float muscle=hind?.934f+.083f*shoulder:.741f+.316f*shoulder+.116f*biceps-.071f*elbow;
                float size=Lerp(width*muscle,l.footRadius,taper)+
                    width*(forearm*(hind?.163f:.292f)+.041f*wrist);
                float reach=Lerp(depth*muscle,l.footRadius,taper)+width*.286f*forearm;
                float crown=Sqrt(1-Pow(1-Clamp01(t/.148f),2));
                Vector3 center=Contour(l,t);
                if(!hind)center.z+=.306f*depth*k*shoulder;
                int from=mesh.Count;
                for(int n=0;n<sides;n++)
                {
                    float a=n*2*PI/sides;
                    float x=Cos(a),z=Sin(a);
                    // Sweep the deltoid down the outside of the upper arm.
                    // A second pair of ridges twists toward the wrist.
                    float outer=x*l.side;
                    float groove=Rounded((z+.29f-2*(t-.28f))/.173f);
                    float split=Rounded((outer-.526f+1.54f*(t-.24f))/.147f)*Max(0,-z);
                    float flexor=Rounded((outer+.177f-1.881f*(t-.46f))/.362f)*Max(0,-z);
                    float relief=.138f*biceps*z*z+.093f*elbow*Max(0,z)+.134f*forearm*flexor;
                    float crease=.112f*groove*(shoulder+forearm)+.126f*(biceps+.493f*forearm)*split;
                    float stripe=1+.043f*Cos(3*a+l.side*t*3)+relief-crease;
                    float radius=Max(.0003f,crown*stripe);
                    var p=center+new Vector3(size*x*radius,0,reach*z*radius);
                    float glint=shoulder*.296f*Ease(-.21f,.82f,z)+.041f*Sin(21*a+4*t)+relief*.97f;
                    var coat=Mix(Mix(Colors.Base,Colors.Accent,glint),skin,Ease(.562f,.826f,t)+2.736f*crease);
                    mesh.Point(p,coat,LinkSkin(l,t),Finish.Leg,x,z,t);
                }
                if(j>0)mesh.Band(from-sides,sides);
                else mesh.Pole(from,sides,Vector3.up);
            }
            BlendLimb(first,first+21*sides,width*.566f);
            WalkingAspect(l,Trait.Haunches,first,sides,rings);
            if(Has(Trait.Fur))ApeLimbFur(l,k,first,rings,sides);
        }

        void ApeLimbFur(Limb limb,float k,int first,int rings,int sides)
        {
            // Sample from the muscle loft to keep the hair roots attached as
            // the editor changes limb length, bulk, stance and foot size.
            Vector3 SurfacePoint(float t,float angle)
            {
                float h=t*rings,c=Repeat(angle/Tau,1)*sides;
                int j=Min((int)h,rings-1),n=Min((int)c,sides-1);
                Vector3 Point(int row)
                {
                    int start=first+row*sides;
                    return Vector3.Lerp(mesh.Position(start+n),mesh.Position(start+(n+1)%sides),c-n);
                }
                return Vector3.Lerp(Point(j),Point(j+1),h-j);
            }
            int count=limb.hind?76:222;
            float loft=limb.radius*k*(.741f+.464f*L(Trait.Fur));
            for(int j=0;j<count;j++)
            {
                float wave=Sin(9.37f*j+limb.side),flick=Cos(6.946f*j);
                float angle=Lerp(-1.909f,1.876f,Repeat(.618034f*j,1));
                float root=Lerp(.019f,limb.hind?.46f:.642f,j/(float)count);
                float span=(limb.hind?.103f:.116f)+.046f*flick;
                float curl=.28f*Sin(7.176f*root)+.184f*wave;
                float shoulder=Rounded((root-.143f)/.137f);
                var normal=new Vector3(limb.side*Cos(angle),shoulder*.45f,Sin(angle)).normalized;
                var tip=Mix(Colors.Base,Colors.Accent,.11f+.113f*wave+shoulder*.144f);
                Vector3 Strand(float t)
                {
                    float a=angle+curl*t;
                    float length=(.184f+.102f*wave)*t*t+.073f*Sin(PI*t)-.083f*(1-t);
                    return SurfacePoint(root+span*t,limb.side>0?a:PI-a)+normal*(loft*length);
                }
                ApeHair(Strand,normal,loft*(.228f+.072f*wave),tip,t=>LinkSkin(limb,root+span*t));
            }
        }
    }
}
