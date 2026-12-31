using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The other muzzle styles have their own bridge and jaw landmarks.
        bool OrchardSnout => genes.AspectBranchOf(Trait.Snout)==AspectBranch.Orchard &&
            !Has(Branch.BluntMuzzle) && !Has(Branch.ApeMuzzle) && !Has(Branch.FelineMuzzle);

        // The nostril, lip and overlapping scales all follow the same pressed
        // cross section as the skull. Leave the eye socket behind the stop.
        Vector3 KelpSection(Vector3 p,float power,float rank)
        {
            float u=-p.z/nose;
            float stop=Ease(.784f,.923f,u)*power;
            float arch=Ease(.912f,1,u);
            float hollow=Rounded((u-.913f)/.093f);
            float y=AxisY(p.z);
            p.x*=1-stop*(.091f+.12f*rank-.24f*arch);
            p.y=y+(p.y-y)*(1-stop*(.263f+.245f*hollow-.21f*arch));
            p.y+=height*stop*((.079f+.095f*rank)*arch-.079f*hollow);
            return p;
        }

        void KelpBridge(SurfaceArt art)
        {
            float rank=L(Trait.Snout);
            var moss=Hex(0x617128);
            var deep=Hex(0x143d36);
            var light=Hex(0xe5af41);
            for(int ring=0;ring<trunkRings;ring++)
            {
                float u=-trunkStations[ring];
                if(u<.784f)break;
                for(int j=0;j<BodySides;j++)
                {
                    int i=browRing+ring*BodySides+j;
                    float a=2*PI*j/BodySides;
                    float crest=Rounded((Sin(a)-.48f)/.24f);
                    float furrow=Pow(.5f+.5f*Cos(12*a-24*u),3);
                    var green=Mix(deep,moss,.26f+.29f*crest+.21f*furrow+.19f*Sin(a));
                    var tint=Mix(green,light,.47f*Ease(.93f,1,u)+.24f*Ease(-.4f,-.98f,Sin(a)));
                    mesh.SetPosition(i,KelpSection(mesh.Position(i),art.Power,rank));
                    mesh.Tint(i,Mix(art.Paint(.46f+.21f*furrow),tint,art.Power),Ease(.784f,.854f,u));
                }
            }
        }

        void KelpMuzzle()
        {
            int first=mesh.Count;
            var art=new SurfaceArt(genes,Trait.Snout);
            float p=art.Power,rank=L(Trait.Snout);
            float bud=Ease(.06f,.69f,p),curl=Ease(.4f,1,p);
            var gold=Hex(0xfcc854);
            var edge=Hex(0xffeb8b);
            var olive=Hex(0x7e891d);
            var shadow=Hex(0x073432);
            var ink=Hex(0x071827);

            Vector3 At(float u,float a)=>KelpSection(Surface(-nose*u,a),p,rank);
            float Mouth(float u)=>-.184f-.194f*Rounded((u-.813f)/.069f)+.11f*Ease(.849f,.982f,u);

            for(int side=-1;side<=1;side+=2)
            {
                float Angle(float a)=>side>0?a:PI-a;
                // A fine crease dips under the eye and returns to the
                // underside of the rolled tip. It moves with the lower lip.
                float U(float t)=>1-(.231f+.028f*rank)*(1-t)*(1-t);
                Vector3 Lip(float t)
                {
                    float u=U(t);
                    var a=Angle(Mouth(u));
                    return At(u,a)+new Vector3(Cos(a)*.004f*(1-t),.001f,-.002f*t);
                }
                mesh.Tube(Lip,t=>new Vector2(.015f,.008f)*(.15f+.85f*Ease(0,.16f,t)),
                    _=>ink,t=>SkinAt(-nose*U(t),Angle(Mouth(U(t))),head),Finish.Velvet,48,10,Vector3.up);

                // The longest fold starts near the nostril. Successive
                // ridges peel back toward the brow and part at the midrib.
                int folds=1+genes[Trait.Snout]/2;
                const int rows=38,sides=24;
                for(int j=0;j<folds;j++)
                {
                    float launch=.997f-.027f*j;
                    float reach=(.114f+.049f*rank+.043f*j)*(.51f+.49f*bud);
                    for(int i=0;i<=rows;i++)
                    {
                        int start=mesh.Count;
                        float t=i/(float)rows;
                        float u=launch-reach*t;
                        float f=Pow(Max(0,Sin(PI*t)),.68f);
                        float theta=.213f+.407f*j+(.29f+.12f*j)*t-.113f*Sin(2*PI*t);
                        float spread=(.269f+.053f*rank)*f*(.61f+.39f*bud);
                        float lift=(.011f+.047f*p+.014f*j)*f+.103f*curl*t*t*t;
                        for(int k=0;k<sides;k++)
                        {
                            float a=2*PI*k/sides,x=Cos(a),v=Sin(a);
                            float angle=Angle(theta+spread*x);
                            float line=Rounded(x/.163f);
                            float rim=Ease(.77f,.995f,Abs(x));
                            float vein=Pow(.5f+.5f*Cos(33*t-7*Abs(x)),6);
                            float r=lift+f*(v*.029f+.012f*line+.021f*rim+.006f*vein);
                            var pos=At(u,angle)+new Vector3(Cos(angle),Sin(angle),0)*r;
                            var color=Mix(shadow,olive,.27f+.29f*Sin(theta)+.17f*vein+.16f*v);
                            color=Mix(color,gold,.24f*line+.32f*rim+.19f*t);
                            color=Mix(color,edge,.42f*rim*Ease(.43f,1,t));
                            mesh.Point(pos,Mix(art.Paint(.43f+.23f*rim),color,p),head,Finish.Petal,x,v,t);
                        }
                        if(i>0)mesh.Band(start-sides,sides,side>0);
                    }
                }
            }

            // A central blade curves back on itself at the very end of the
            // nose. Its thick root fades into a fine, gilded, split rim.
            var tip=At(1,0);
            var basePoint=At(.955f,PI*.5f)-Vector3.up*.117f;
            float rise=height*(.215f+.197f*curl)*(.58f+.42f*rank);
            var hinge=tip+new Vector3(0,.046f,-.037f*nose);
            var end=tip+new Vector3(0,rise,nose*(.017f+.031f*curl));
            Vector3 Blade(float t)=>Curve(basePoint,hinge,hinge+Vector3.up*rise*.87f,end,t);
            const int rings=48,breadth=40;
            for(int j=0;j<=rings;j++)
            {
                int start=mesh.Count;
                float t=j/(float)rings;
                var center=Blade(t);
                var axis=(Blade(Min(1,t+.002f))-Blade(Max(0,t-.002f))).normalized;
                var normal=Vector3.Cross(axis,Vector3.right);
                float span=width*(.107f+.103f*bud)*Pow(1-t,.78f)*(.74f+.26f*rank);
                for(int k=0;k<breadth;k++)
                {
                    float a=2*PI*k/breadth,x=Cos(a),v=Sin(a);
                    float ridge=Rounded((Abs(x)-.42f)/.17f);
                    float flute=Rounded(x/.23f);
                    var local=Vector3.right*x+normal*(.27f*v-.16f*x*x+.13f*ridge-.08f*flute);
                    var dye=Mix(olive,gold,.32f+.43f*ridge+.34f*t-.35f*flute);
                    dye=Mix(dye,edge,.73f*Ease(.64f,1,t));
                    mesh.Point(center+span*local,Mix(art.Paint(.42f+.32f*t),dye,p),head,Finish.Petal,x,v,t);
                }
                if(j>0)mesh.Band(start-breadth,breadth);
            }
            DetailRange(first,Detail.Cuticle);
            RecordBud(Trait.Snout,first,tip);
        }
    }
}
