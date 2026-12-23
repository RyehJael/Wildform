using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        Color MantleColor(float z,float a)
        {
            float y=Sin(a);
            float warm=.38f+.216f*Cos(7*z+2*a)+.114f*Sin(12*a-2*z);
            float fold=Rounded((y-.303f-.06f*Cos(4*z))/.079f);
            var tint=Mix(Colors.Base,Colors.Accent,warm*Ease(-.71f,.63f,y));
            return Mix(Colors.Base,Mix(tint,Colors.Ink,.35f*fold),mantleRank);
        }

        // Both lobes project out of the mantle below its soft upper fold.
        // Keep the iris and its blinking joint in a rigid tangent frame.
        void OctopusFace()
        {
            float rank=L(Trait.SlitEyes);
            float k=mantleRank;
            for(int i=0;i<2;i++)
            {
                int side=i*2-1;
                float x=side*(.491f+.157f*k-(HasSlot(Slot.Ears)?.103f:0));
                float y=.084f;
                int first=mesh.Count;
                float radius=.149f+.074f*rank+.059f*k;
                var size=new Vector2(radius,radius*.794f);
                PlaceEyes(ref x,ref y,ref size);
                radius=size.x;
                int lens=eyes[i]=Lens(x,y,size,Trait.SlitEyes,rank);
                var seat=pivots[lens];
                var turn=LensRotation(seat,y);
                Vector3 At(float u,float v,float z)=>seat+turn*new Vector3(side*u*size.x,v*size.y,z*radius);
                var shade=Mix(Colors.Base,Colors.Ink,.427f);
                // A raised orbital hood and folded lower lid shade the eye.
                mesh.Oval(At(0,.15f,.923f),new Vector3(1.59f,1.52f,.766f)*radius,
                    Colors.Base,head,Finish.Coat,turn,34,22,shade);
                for(int j=0;j<2;j++)
                {
                    bool upper=j==0;
                    Vector3 Lid(float t)
                    {
                        float a=t*PI;
                        float v=upper?1.336f:-1.147f;
                        return At(-1.244f*Cos(a),v*Sin(a)+.081f*Cos(a),.026f+.038f*Cos(2*a));
                    }
                    mesh.Tube(Lid,t=>Vector2.one*radius*(.035f+(upper?.39f:.203f)*Pow(Clamp01(Sin(PI*t)),.66f)),
                        t=>Mix(shade,upper?Colors.Accent:Colors.Base,Sin(PI*t)),_=>head,Finish.Satin,32,14,Vector3.forward);
                }
                for(int j=0;j<3;j++)
                {
                    float u=(j-1)*.63f;
                    var from=At(u,1.42f,.54f);
                    var tip=At(u*1.49f,1.61f+k*(j==1?.908f:.468f),.392f);
                    mesh.Tube(t=>Curve(from,from+Vector3.up*.117f,tip,t),
                        t=>Vector2.one*radius*.352f*Pow(1-t,.643f),t=>Mix(Colors.Base,Colors.Glow,t*t),
                        _=>head,Finish.Coat,15,10,Vector3.right);
                }
                float scale=Sqrt(skullWidth*skullHeight);
                Mount(first,seat,SurfaceTurn(seat,turn),Vector3.one*scale);
                Bud(Trait.SlitEyes,first,seat);
            }
        }

        void MantlePapillae()
        {
            // Small tapered skin projections follow the same loft and bone
            // weights as the skin, including when the animal bends its neck.
            for(int row=0;row<4;row++)
            for(int i=0;i<13;i++)
            {
                float a=.48f+.197f*row+.069f*Sin(5.41f*i+row);
                if(i%2!=0)a=PI-a;
                float z=-.832f+.107f*i+.067f*Cos(6.57f*row+3.71f*i);
                float s=mantleRank*(.027f+.042f*(.5f+.5f*Sin(23.6f*z+8*a)));
                var origin=Surface(z,a);
                var axis=new Vector3(Cos(a),Sin(a),Min(.23f,z)).normalized;
                var skin=Backbone(z);
                mesh.Tube(t=>origin+axis*s*(t-.28f),t=>Vector2.one*s*1.21f*Pow(1-t,.636f),
                    t=>Mix(Colors.Base,Colors.Glow,.574f*t*t),_=>skin,Finish.Coat,7,9,Vector3.forward);
            }
        }
    }
}
