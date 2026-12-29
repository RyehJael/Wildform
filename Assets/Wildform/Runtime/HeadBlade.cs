using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void SpearBill()
        {
            float rank=L(Branch.SpearBeak);
            var art=new SurfaceArt(genes,Trait.Beak);
            int first=mesh.Count;
            bool crowded=CrowdedNose;
            var seat=Cheek(0,-.168f,-.211f);
            float span=nose*(1.426f+1.274f*rank);
            float girth=width*(.411f+.103f*rank)*(crowded?.787f:1);
            float depth=height*(.406f+.179f*rank)*(crowded?.776f:1);
            var amber=Mix(Hex(0xe68c34),Colors.Accent,.242f);
            var bone=Mix(Hex(0xf7cb72),Colors.Belly,.266f);
            var slate=Mix(Hex(0x402331),Colors.Ink,.436f);
            Vector3 Shell(float t,float a,bool lower)
            {
                float u=t*(lower?.964f:1);
                float w=girth*(1-t)*(.837f+.163f*(1-Ease(.023f,.538f,t)));
                float h=depth*(1-t)*(1-.161f*Ease(.077f,.494f,t));
                float y=.113f*u*u-.029f*Sin(PI*u);
                y+=h*Max(0,(lower?1:-1)*Sin(a))*(lower?-.549f:1);
                if(lower)y-=.017f*(1-.717f*t);
                return seat+AspectBill(art,new Vector3(w*Cos(a)*(lower?.908f:1),y,-span*u),t,a,lower);
            }
            const int sides=40;
            for(int layer=0;layer<2;layer++)
            {
                bool lower=layer==1;
                for(int row=0;row<=57;row++)
                {
                    float t=row/57f;
                    int ring=mesh.Count;
                    for(int j=0;j<sides;j++)
                    {
                        float a=j*PI*2/sides;
                        float edge=Ease(.218f,.014f,(lower?1:-1)*Sin(a));
                        var keratin=Mix(amber,bone,.704f*Ease(.068f,.791f,t));
                        keratin=Mix(keratin,Colors.Base,.515f*(1-Ease(.063f,.254f,t)));
                        var c=Mix(keratin,slate,Max(.86f*edge,Ease(.726f,.962f,t)));
                        if(art.Strength>0)c=MouthPaint(art,c,t,MouthRelief(art,t,a).z-.31f*edge);
                        mesh.Point(Shell(t,a,lower),c,lower?jaw:head,Finish.Enamel,Cos(a),Sin(a),t);
                    }
                    if(row>0)mesh.Band(ring-sides,sides);
                    if(row==57)mesh.Pole(ring,sides,Vector3.back);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                float a=side<0?PI+.594f:-.594f;
                var p=Shell(.194f,a,false);
                var axis=Shell(.162f,a,false)-Shell(.235f,a,false);
                var rot=Quaternion.LookRotation(axis,new Vector3(side,.691f,0));
                mesh.Oval(p,new Vector3(.071f,.02f,.149f),Mix(amber,art.Tip,art.Strength),head,Finish.Enamel,rot,22,12);
                mesh.Oval(p+rot*Vector3.up*.016f,new Vector3(.044f,.014f,.111f),slate,head,Finish.Velvet,rot,22,12);
            }
            Bud(Trait.Beak,first,seat);
        }
    }
}
