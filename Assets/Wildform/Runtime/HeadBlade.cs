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

        void BladeCrest()
        {
            int first=mesh.Count;
            float k=L(Trait.CranialBlade);
            float charge=L(Branch.StormCrown);
            bool high=HasSlot(Slot.Back) || !HasSlot(Slot.Neck);
            // A crest paired with a dorsal ridge stands above the brow.
            // Reserve the nape for the roots of a mane or the first spine.
            bool ridge=Has(Trait.FlowMane)||Has(Trait.Spines);
            var seat=Surface((ridge && !Has(Trait.ManyEyes)?-.67f:-.573f)*nose,PI*.5f);
            float span=nose*(.748f+1.382f*k)*(ridge?.189f:high?.663f:1);
            float rise=height*(.361f+.714f*k)*(high?1.36f:1);
            float mature=Ease(.2f,1,k);
            Vector3 Spine(float t)=>seat+new Vector3(0,-.297f*height+rise*1.138f*t+.093f*Sin(PI*t),
                span*t*(1-.388f*mature*(1-t)));
            var baseColor=Mix(Colors.Base,Colors.Accent,.153f);
            var tip=Mix(Hex(0xbf4220),Colors.Accent,.39f);
            tip=Mix(tip,Colors.Ink,charge);
            float thickness=.272f+.152f*k;
            // A flattened back-swept keel. The front of its high, convex
            // leading edge rises directly out of the occipital surface.
            if(genes.AspectRank(Trait.CranialBlade)>0)
            {
                CrownKeel(Spine,charge,span,rise,thickness,ridge);
                Bud(Trait.CranialBlade,first,seat);
                return;
            }
            mesh.Tube(Spine,t=>new Vector2(.171f*width,thickness*(1+.317f*Sin(PI*t)))*
                    (Pow(1-t,.816f)*Sqrt(Ease(0,.227f,t))),t=>Mix(baseColor,tip,t),_=>head,Finish.Leg,48,38,Vector3.right,0,
                (t,a)=>{
                    float bar=Ease(-.191f,.616f,Sin(a));
                    var c=Mix(baseColor,tip,Ease(.044f,.61f,t+.276f*bar));
                    float line=Ease(.809f,1,Sin(73*t+4*Sin(a)))*.093f;
                    var pigment=Mix(c,Gold,.413f*Ease(.731f,1,t)+line+.184f*Ease(.83f,.97f,Sin(a)));
                    return Mix(Colors.Base,pigment,Ease(.073f,.357f,t));
                });
            // Backward-facing denticles grow along the trailing edge.
            if(charge==0)
            for(int j=1;j<genes[Trait.CranialBlade];j++)
            {
                float f=j/(float)genes[Trait.CranialBlade];
                float at=.239f+.597f*f;
                var root=Spine(at);
                float reach=(1.537f-.647f*f)*thickness*(.961f+.413f*mature)*(ridge?.563f:1);
                var tipPoint=root+new Vector3(0,reach*(.063f+.537f*f),reach);
                mesh.Tube(u=>Curve(root+Vector3.down*.074f,root+Vector3.forward*reach*.726f,tipPoint,u),
                    u=>new Vector2(.076f*width,.148f)*Pow(1-u,.963f),
                    u=>Mix(tip,Gold,u*u),_=>head,Finish.Enamel,18,12,Vector3.right);
            }
            if(charge>0)
            {
                int count=2+(genes[Branch.StormCrown]+1)/2;
                for(int side=-1;side<=1;side+=2)
                for(int j=0;j<count;j++)
                {
                    float f=j/(float)(count-1);
                    float t=.231f+.501f*f;
                    var root=Spine(t);
                    float h=(.491f+.496f*charge)*(1-.394f*f);
                    float spread=(.318f+.291f*charge)*(HasSlot(Slot.Ears)?.562f:1);
                    var p1=root+new Vector3(side*spread*.72f,h*.434f,.074f);
                    var p2=root+new Vector3(side*spread*.398f,h*.527f,.101f);
                    var end=root+new Vector3(side*spread*(1-.306f*f),h,.133f+.226f*f);
                    Vector3 Bolt(float u)=>u<.427f?Vector3.Lerp(root,p1,u/.427f):
                        u<.611f?Vector3.Lerp(p1,p2,(u-.427f)/.184f):Vector3.Lerp(p2,end,(u-.611f)/.389f);
                    mesh.Tube(Bolt,u=>new Vector2(.084f,.071f)*Pow(1-u,.66f),
                        u=>Mix(Colors.Accent,Colors.Glow,Ease(.067f,.891f,u)),_=>head,
                        Finish.Luminous,28,7,Vector3.forward);
                    mesh.Stem(p1,Vector3.Lerp(p1,end,.34f),end+new Vector3(side*.1f,-.181f,-.074f),
                        .041f,0,Colors.Accent,Colors.Glow,head,Finish.Luminous,9,6);
                }
            }
            Bud(Trait.CranialBlade,first,seat);
        }
    }
}
