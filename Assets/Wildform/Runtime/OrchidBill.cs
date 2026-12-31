using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Orchard opens the seed beak into the two folds of an orchid.
        // The upper plate turns up over the bridge and cups both eyes.
        // The lower plate keeps its jaw hinge and grows a long spotted lip.
        void OrchidBill(SurfaceArt art,Vector3 socket,Func<float,float,bool,Vector3> bill)
        {
            int first=mesh.Count;
            float stage=L(Trait.Beak);
            float opening=art.Power;
            float unfold=Ease(.1f,.95f,opening);
            float curl=Ease(.41f,1,opening);
            float widthDial=genes.Scale(Modifier.MuzzleWidth);
            float lengthDial=genes.Scale(Modifier.MuzzleLength);
            float curve=genes[Modifier.MuzzleCurve]*.033f;
            float mid=AxisY(-nose);

            // The eyes can sit close together on a narrow brow. Use their
            // actual pivots and keep the flared corners outside the lenses.
            var lens=pivots[eyes[1]];
            float eyeX=Clamp(Abs(lens.x)/width,.24f,.78f);
            float eyeY=Clamp((lens.y-mid)/height,-.12f,.46f);
            float margin=Min(.32f,.183f*genes.Scale(Modifier.EyeSize)/width);
            float bridge=Clamp(eyeX-margin,.09f,.39f);
            float hinge=eyeY-.24f-margin*1.06f;
            float span=(.79f+.33f*stage)*Clamp(Sqrt(widthDial),.73f,1.54f);
            float reach=(.64f+.36f*stage)*Sqrt(lengthDial);
            float clearance=hasProfile?(headY-.11f)/Max(.12f,skullHeight):mid-.11f;
            float drop=Min(.76f+reach*.94f,Max(.58f,clearance/height));
            var merlot=Hex(0x490c2c);
            var wine=Hex(0x93244a);
            var blush=Hex(0xd6698b);
            var cream=Hex(0xfff4dc);

            // The petal edges roll forward around the dark central chamber.
            // Shape the two free ends in the skull's unwarped coordinates so
            // the mask and its hinge pass through the normal neck fit together.
            Vector3 Fold(float t,float x,float v,bool lower)
            {
                float buried=1-Ease(0,.14f,t);
                float u=InverseLerp(.08f,1,t);
                float side=Abs(x);
                float w,y,z;
                if(lower)
                {
                    float bell=Sin(PI*Ease(.025f,.54f,t));
                    w=span*Pow(1-u,1.5f)*(.87f+.29f*bell+.23f*curl*bell);
                    float cup=Ease(.33f,1,side)*Pow(1-u,1.33f);
                    y=Lerp(hinge,-drop,u)+cup*(.18f+.105f*curl)-.09f*bell;
                    z=-.94f-.17f*Sin(PI*u)-.17f*reach*u+.32f*cup;
                    z+=v*(.304f-.12f*side)*Pow(1-u,.67f);
                    z-=.049f*Rounded(x/.18f)*(1-u);
                }
                else
                {
                    float upper=eyeY+.701f;
                    float pinch=Ease(.12f,.49f,u);
                    w=Lerp(.86f*span*(1-u),bridge*Pow(1-u,.79f)*1.32f,pinch);
                    float peak=Rounded((side-.69f)/.285f)*(1-u);
                    y=Lerp(upper,hinge-.22f*reach,u)+curl*.197f*peak;
                    y-=.04f*(1-side)*(1-u);
                    z=-.956f-.365f*reach*u+.32f*w*w*x*x+.22f*Max(y,0)*Max(y,0);
                    z+=v*.247f*Pow(1-u,.46f);
                    z-=.089f*Rounded(x/.18f)*(1-u);
                }
                // Length and curve act mainly at the free tips. The seat
                // stays inside the face even on very broad or narrow beaks.
                float bend=u*u;
                y+=curve*bend*(lower?.79f:.32f);
                z-=.22f*(lengthDial-1)*bend;
                float tuck=Lerp(1,.43f,buried);
                return new Vector3(width*w*x*tuck,mid+height*y*tuck,nose*Lerp(z,-.482f,buried));
            }

            Color Pigment(float t,float x,float v,bool lower)
            {
                float side=Abs(x);
                float rib=Rounded(x/.096f);
                float vein=Pow(.5f+.5f*Cos(41*side+6*t+1.2f*Sin(12*t+8*side)),4);
                if(!lower)
                {
                    float rim=Ease(.776f,.991f,side);
                    var lacquer=Mix(merlot,wine,.087f+.21f*vein+.34f*rim);
                    return Mix(lacquer,blush,(.43f*rib+.13f*rim)*Ease(.95f,.14f,t));
                }
                // Stagger the two directions of pigment growth. The cells
                // narrow as the sides draw in, leaving a pale central stripe.
                float row=9*t+.21f*Cos(11*side+7*t);
                float line=7*side+1.17f*Sin(5*t+4*side)+.23f*Sin(26*t);
                float a=Repeat(row,1)-.5f;
                float b=Repeat(line+.5f*Floor(row),1)-.5f;
                float size=.275f+.099f*Cos(13*Floor(line)+9*Floor(row));
                float spot=Ease(size+.089f,size-.061f,Sqrt(a*a+b*b));
                float pale=Ease(.04f,.296f,t)*Ease(.97f,.69f,side);
                var ground=Mix(blush,cream,pale+.18f*rib);
                var fleck=Mix(merlot,wine,.26f+.7f*side);
                float dots=spot*Ease(.047f,.21f,side)*Ease(.92f,.52f,t);
                var lip=Mix(ground,fleck,Max(dots,Ease(.214f,.115f,t)));
                lip=Mix(lip,wine,.69f*Ease(.62f,1,t)+.28f*Rounded(x/.045f));
                return Shade(lip,.89f+.09f*vein-.08f*v);
            }

            // Reuse a fixed set of rings at all five levels, letting growth
            // interpolate every point of the bill, including the scallops.
            const int sides=112,rows=58;
            for(int layer=0;layer<2;layer++)
            {
                bool lower=layer==1;
                for(int j=0;j<=rows;j++)
                {
                    float t=j/(float)rows;
                    int start=mesh.Count;
                    for(int k=0;k<sides;k++)
                    {
                        float angle=2*PI*k/sides,x=Cos(angle),v=Sin(angle);
                        var p=Fold(t,x,v,lower);
                        if(opening<1)
                        {
                            var from=bill(t,angle,lower)-socket;
                            from.x*=widthDial;
                            from.y=from.y*widthDial+curve*t*t;
                            from.z*=lengthDial;
                            p=Vector3.Lerp(socket+from,p,.27f*opening+.73f*unfold);
                        }
                        var dye=Pigment(t,x,v,lower);
                        if(opening<1)
                        {
                            var petal=art.Paint(MouthRelief(art,t,angle).z+.17f*t);
                            dye=Mix(petal,dye,art.At(t));
                        }
                        mesh.Point(p,dye,lower?jaw:head,Finish.Petal,x,v,t);
                    }
                    if(j>0)mesh.Band(start-sides,sides);
                    if(j==rows)mesh.Pole(start,sides,(mesh.Position(start)-mesh.Position(start-sides)).normalized);
                }
            }
            DetailRange(first,Detail.Cuticle);
            RecordBud(Trait.Beak,first,socket);
        }

        bool OrchidLip=>genes.AspectBranchOf(Trait.Beak)==AspectBranch.Orchard &&
            !Has(Branch.HookedBeak) && !Has(Branch.ProbingBeak) && !Has(Branch.Bill);

        void OrchidCheeks(Vector3 lens)
        {
            float mid=AxisY(-nose);
            float eyeX=Clamp(Abs(lens.x)/width,.24f,.78f);
            float eyeY=Clamp((lens.y-mid)/height,-.12f,.46f);
            var merlot=Hex(0x380823);
            var wine=Hex(0x6c0c30);
            float unfold=Ease(.1f,.95f,new SurfaceArt(genes,Trait.Beak).Power);
            // Continue the pigment up the cheek without placing a second
            // shell over the eyes. The eyelids can still close freely.
            for(int i=browRing;i<browRing+trunkRings*BodySides;i++)
            {
                var p=mesh.Position(i);
                float u=-p.z/nose;
                if(u<.38f)continue;
                float v=(p.y-mid)/height-eyeY;
                float x=Abs(p.x)/width;
                float corner=Rounded((x-eyeX)/.34f);
                float cover=Ease(.38f,.55f,u)*Ease(-1.23f,-.57f,v)*Ease(.55f+.4f*corner,.29f+.34f*corner,v);
                mesh.Tint(i,Mix(wine,merlot,.94f*corner),cover*unfold);
            }
        }
    }
}
