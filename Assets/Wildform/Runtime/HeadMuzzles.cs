using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Both keratin plates follow the same cutting edge, with a shorter
        // lower plate on the jaw bone. The hooked upper tip grows beyond it.
        void Bill()
        {
            int first=mesh.Count;
            float rank=L(Trait.Beak);
            var art=new SurfaceArt(genes,Trait.Beak);
            float hook=L(Branch.HookedBeak),probe=L(Branch.ProbingBeak),bill=L(Branch.Bill);
            bool hooked=hook>0, probing=probe>0, flat=bill>0;
            float length=nose*(hooked?.644f+.118f*hook:
                flat?.771f+.215f*bill:.318f+.36f*rank);
            float widthBase=width*(hooked?.382f+.071f*hook:
                flat?.404f+.158f*bill:.204f+.164f*rank);
            float heightBase=height*(hooked?(Has(Trait.RaptorFeet)?.54f:.417f)*(.828f+.172f*hook):
                flat?.208f-.047f*bill:.172f+.159f*rank);
            float fine=probing ? Max(L(Trait.FineHead),L(Branch.HoverWings))*probe : 0;
            float cutter=hooked||flat||probing ? 0 : fineJaw;
            if(cutter>0)
            {
                length*=1-.164f*cutter;
                heightBase*=1+.789f*cutter;
                widthBase*=1+.903f*cutter;
            }
            // The style stretches the existing seed bill in five steps.
            // At every step a young bill keeps a short, broad cutting edge.
            float juvenile=1-rank;
            if(probing)
            {
                length=Lerp(nose*1.775f*(1-.52f*juvenile),length,1-probe)*(1+.137f*fine);
                heightBase=Lerp(height*.147f*(1+.31f*juvenile),heightBase,1-probe)*(1-.142f*fine);
                widthBase=Lerp(width*(.297f-.089f*probe)*(1+.24f*juvenile),widthBase,1-probe)*(1-.153f*fine);
            }
            if(Has(Trait.ManyEyes))widthBase*=.795f;
            if(Has(Trait.ManyEyes)||Has(Trait.FacetEyes)||Has(Trait.MysticEyes))heightBase*=.674f;
            if(flat && Has(Trait.Tusks))widthBase=Min(widthBase,width*.462f);
            float mature=hooked||flat||cutter>0?0:Ease(.2f,1,rank)*(1-probe);
            float lowerLength=hooked?.895f-.079f*hook:probing?Lerp(.978f,.919f,1-probe):flat?.964f:.919f;
            var seat=Cheek(0,-.17f,-.184f);
            Color amber=Mix(Hex(0xe9891b),Gold,.293f);
            Color cere=Mix(Gold,Hex(0xffde6d),.417f);
            Color tip=Mix(Hex(0x25182a),Colors.Ink,.212f);
            if(cutter>0)
            {
                float weight=Min(1,cutter*1.38f);
                cere=Mix(cere,Mix(Colors.Base,Hex(0x634d39),.57f),weight);
                amber=Mix(amber,Hex(0x544235),weight);
                tip=Mix(tip,Hex(0x211e1b),weight);
            }
            if(fine>0)
            {
                amber=Mix(amber,Hex(0x14141d),fine);
                cere=Mix(cere,Hex(0x28232a),fine);
                tip=Mix(tip,Hex(0x090b11),fine);
            }
            Vector3 BillPoint(float t,float angle,bool lower)
            {
                float u=lower ? t*lowerLength : t;
                float z=u*length;
                float w=Pow(1-t,.837f), h=Pow(1-t,.797f);
                float seam=-.015f*u;
                if(hooked)
                {
                    float bend=Ease(.612f,1.084f,t);
                    z*=1.238f-.238f*t*t;
                    w=Pow(1-t,.641f)*(1+.207f*Sin(PI*t));
                    h=Pow(1-t,.562f)*(1+.303f*Sin(PI*t));
                    seam=.078f*Sin(PI*t)-(lower?.112f:.186f+.182f*hook)*bend*bend;
                }
                else if(flat)
                {
                    // A flared paddle with a blunt elliptical leading edge.
                    w=(.695f+.346f*Ease(.267f,.742f,t))*Sqrt(1-Pow(t,5.7f));
                    h=(1-.294f*Ease(.208f,.836f,t))*Sqrt(1-Pow(t,6));
                    seam=-.03f*Sin(PI*u)+.023f*bill*u*u;
                }
                else if(cutter>0)
                {
                    w=Pow(1-t*t,.631f);
                    h=Pow(1-t,.494f);
                    seam=-.059f*u*u-(lower?.043f:.103f)*cutter*u*u*u;
                }
                else
                {
                    // A short seed bill narrows into a keeled upper plate.
                    // The lower cutting edge follows the same curved seam.
                    w*=1+.312f*mature*Sin(PI*t);
                    float ridge=Pow(Max(0,-Sin(angle)),11);
                    h*=1+mature*(.417f*ridge+.114f)*Sin(PI*t);
                    seam+=mature*(.047f*Sin(PI*u)-.091f*u*u*u);
                    if(probing)
                    {
                        float shaft=1-(.563f+.181f*probe-.152f*fine)*Ease(.031f,.501f+.38f*juvenile,t);
                        w=Lerp(shaft*Pow(1-t,.398f),w,1-probe);
                        h=Lerp(shaft*Pow(1-t,.34f),h,1-probe);
                        float arc=.042f*Sin(PI*u)-(.041f+.243f*probe)*u*u*u;
                        seam=Lerp(Lerp(arc,.014f*u,fine),seam,1-probe);
                    }
                }
                float side=Sin(angle), top=Max(0,-side), baseEdge=Max(0,side);
                float y=lower ? .032f*top-(flat?.677f:.503f)*baseEdge : .986f*top-.055f*baseEdge;
                float gap=lower ? (hooked?.042f:flat?.023f:probing?.015f:.027f)*Sqrt(h) : 0;
                return seat+AspectBill(art,new Vector3(widthBase*w*Cos(angle)*(lower?(flat?.97f:.898f):1),
                    seam+heightBase*h*y-gap,-z),t,angle,lower);
            }
            if(art.Path==AspectBranch.Orchard && !hooked && !probing && !flat)
            {
                OrchidBill(art,seat,BillPoint);
                return;
            }
            const int sides=40,rows=48;
            for(int layer=0;layer<2;layer++)
            {
                bool lower=layer==1;
                for(int j=0;j<=rows;j++)
                {
                    float t=j/(float)rows;
                    int start=mesh.Count;
                    for(int k=0;k<sides;k++)
                    {
                        float a=2*PI*k/sides;
                        float edge=lower?Ease(.27f,-.096f,Sin(a)):Ease(-.19f,.059f,Sin(a));
                        Color c=Mix(cere,amber,Ease(.277f,.559f,t));
                        // The bill's terminal nail follows the narrowing
                        // edge, with one consistent pigment at the pole.
                        float dark=hooked?.942f*Ease(.707f,.97f,t):
                            probing?Lerp(.875f*Ease(.198f,.655f,t),.436f*Ease(.736f,1,t),1-probe):
                            flat?.607f*Ease(.888f,.993f,t-.449f*Cos(a)*Cos(a)*(1-Pow(t,5.7f))):
                            .436f*Ease(.736f,1,t);
                        if(flat)edge*=1-Ease(.902f,1,t);
                        if(mature>0)
                        {
                            float edgeLine=Ease(.539f,.061f,Abs(Sin(a)));
                            c=Mix(c,Gold,mature*.722f*edgeLine);
                            dark+=mature*(.534f*Ease(.73f,.889f,t)+.424f*Rounded((t-.642f+.051f*Sin(a))/.044f));
                        }
                        c=Mix(c,tip,dark);
                        if(art.Strength>0)
                        {
                            var cut=MouthRelief(art,t,a);
                            float keel=Pow(Abs(Sin(a)),8);
                            c=MouthPaint(art,c,t,cut.z+.23f*keel-.17f*dark);
                        }
                        c=Mix(c,Mouth,edge*.913f);
                        mesh.Point(BillPoint(t,a,lower),c,lower?jaw:head,Finish.Enamel,Cos(a),Sin(a),t);
                    }
                    if(j>0)mesh.Band(start-sides,sides);
                    if(j==rows)
                    {
                        var behind=.5f*(BillPoint(.99f,0,lower)+BillPoint(.99f,PI,lower));
                        mesh.Pole(start,sides,(BillPoint(1,0,lower)-behind).normalized);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                float arc=flat?1.073f:.674f;
                float a=s>0?-arc:PI+arc;
                float f=hooked?.398f:probing?.244f:flat?.372f:.289f;
                var p=BillPoint(f,a,false);
                var along=BillPoint(f+.014f,a,false)-BillPoint(f-.014f,a,false);
                var across=BillPoint(f,a+.025f,false)-BillPoint(f,a-.025f,false);
                var normal=Vector3.Cross(across,along).normalized;
                var rot=Quaternion.LookRotation(along,normal);
                float r=hooked?.039f:flat?.032f:probing?.019f:.02f+.009f*rank;
                mesh.Oval(p,new Vector3(r*1.32f,r*.46f,r*2.083f),Mix(amber,art.Tip,art.Strength),head,Finish.Enamel,rot);
                mesh.Oval(p+normal*(r*.336f),new Vector3(r,r*.31f,r*1.757f),tip,head,Finish.Velvet,rot);
                if(cutter>0)
                {
                    int side=s;
                    mesh.Tube(t=>Cheek(side*(.391f+.443f*t),-.174f-.064f*Sin(PI*t),.009f),
                        t=>Vector2.one*.021f*Pow(1-t*t,.619f),_=>tip,
                        _=>new Skin(head,jaw,.411f),Finish.Velvet,23,9,Vector3.up);
                }
            }
            Bud(Trait.Beak,first,seat);
        }

        // The lips, nostril rims and teeth all sample the same meridians as
        // the cranium. No plug or second sphere is needed at the muzzle root.
        void NasalDetails()
        {
            if(OrchardSnout)
            {
                KelpMuzzle();
                return;
            }
            int first=mesh.Count;
            bool canine=Has(Trait.Snout) && bluntRank==0, reptile=Has(Branch.ArmoredJaw);
            bool equine=!canine && !reptile;
            Color dark=Mix(Hex(0x1b141a),Colors.Ink,.208f);
            Color flesh=Mix(Colors.Base,dark,.447f);
            var tip=Surface(-nose,0);
            float pad=(10+genes[Modifier.NosePad])*.1f;
            if(canine && pad>0)
            {
                var leather=tip+new Vector3(0,.024f,-.021f);
                mesh.Oval(leather,new Vector3(.209f,.118f,.072f)*pad,dark,head,Finish.Velvet,default,32,20);
                mesh.Oval(leather+Vector3.down*.045f,new Vector3(.117f,.113f,.069f)*pad,dark,head,Finish.Velvet);
            }
            for(int side=-1;side<=1;side+=2)
            {
                int s=side;
                float start=reptile?.665f:canine?.722f:.868f;
                Vector3 Lip(float t)
                {
                    float x=Sqrt(1-start*start)*(.91f+.04f*t)*(1-t);
                    float y=equine?-.181f-.028f*Sin(PI*t)+.096f*t:-.166f-.056f*Sin(PI*t)+.016f*t;
                    return Cheek(s*x,y,equine?.0004f:.003f);
                }
                mesh.Tube(Lip,t=>new Vector2(.013f,.017f)*(equine?.583f:1)*(.48f+.55f*Sin(t*PI)),
                    _=>dark,t=>new Skin(head,jaw,.46f*Ease(0,.57f,t)),Finish.Velvet,42,9,Vector3.up);
                if(canine)
                {
                    int stage=genes[Trait.Snout];
                    for(int j=0;j<stage-1;j++)
                    {
                        var at=Cheek(s*(.303f+.041f*j),-.038f-.048f*(j%2),.011f);
                        MuzzleHair(at,s,j,stage,.139f,Colors.Belly,dark);
                    }
                    if(pad>0)mesh.Oval(tip+new Vector3(s*.114f,.047f,-.076f)*pad,new Vector3(.046f,.041f,.018f)*pad,
                        Hex(0x09060a),head,Finish.Velvet,Quaternion.Euler(0,-s*23,s*17));
                }
                else
                {
                    int nostril=mesh.Count;
                    float angle=reptile?.721f:.119f;
                    if(bluntRank>0)angle=-.081f;
                    bool crowded=Has(Trait.ManyEyes);
                    if(crowded)angle=.074f;
                    var at=Surface(-nose*(crowded?.966f:reptile?.932f:.943f),s>0?angle:PI-angle);
                    var n=new Vector3(s*Cos(angle),Sin(angle),reptile?-.319f:-.625f).normalized;
                    var rot=Quaternion.LookRotation(n,Vector3.up)*Quaternion.Euler(0,0,equine?-s*27:0);
                    var r=new Vector3(reptile?.062f:.078f,reptile?.057f:.126f,.031f)*(crowded?.802f:1);
                    if(bluntRank>0)r=Vector3.Scale(r,new Vector3(1.34f,1.09f,1.04f));
                    mesh.Oval(at,r*(equine?1.318f:1.39f),flesh,head,Finish.Satin,rot,24,14);
                    mesh.Oval(at+n*.029f,r,dark,head,Finish.Velvet,rot,24,14);
                    if(bluntRank>0)ShapeNose(nostril,mesh.Count,at);
                    Mount(nostril,at,SurfaceTurn(at,rot),Vector3.one*skullHeight);
                }
                if(!reptile) continue;
                int teeth=genes[Branch.ArmoredJaw]+2;
                float armor=L(Branch.ArmoredJaw);
                for(int j=0;j<teeth;j++)
                {
                    float f=(j+.36f)/(teeth-.6f);
                    var p=Lip(.021f+.773f*f);
                    float h=.102f+.027f*armor+(.096f+.084f*armor)*Exp(-Pow((f-.691f)/.106f,2));
                    if(genes.AspectRank(Trait.Fangs)>0)
                    {
                        AspectQuill(Trait.Fangs,t=>p+new Vector3(s*.024f*(1-t),-h*t+.026f,.023f*t*t),
                            _=>head,Vector3.forward,.054f,.039f,s*(j+1));
                        continue;
                    }
                    mesh.Tube(t=>p+new Vector3(s*.024f*(1-t),-h*t+.026f,.023f*t*t+.019f*(1-Ease(0,.26f,t))),
                        t=>new Vector2(.046f,.034f)*(1.338f-.338f*armor)*Pow(1-t,.843f)*Sqrt(Ease(0,.203f,t)),
                        t=>Mix(Shade(Bone,.635f),Bone,Ease(.07f,.479f,t)),_=>head,Finish.Enamel,16,12);
                }
            }
            Bud(HasMouthpiece?genes.Equipped(Slot.Mouth).Value:Trait.EquineHead,first,Cheek(0,0));
        }

        // Follicles emerge before the long tactile whiskers. Fan a second
        // row down and behind the first instead of stacking parallel wires.
        void MuzzleHair(Vector3 p,int s,int j,int stage,float r,Color hair,Color pad)
        {
            mesh.Oval(p,Vector3.one*(.079f*r),pad,head,Finish.Velvet,default,9,6);
            if(stage<3)return;
            float length=(.93f+.498f*(stage-2)+.138f*Sin(j*1.39f))*r;
            float tilt=.271f-.21f*j;
            var elbow=p+new Vector3(s*.433f,tilt+.213f,-.717f)*length;
            var end=p+new Vector3(s*1.358f,tilt,-.543f+.189f*j)*length;
            int first=mesh.Count;
            mesh.Tube(t=>Curve(p,elbow,end,t),t=>Vector2.one*(.044f*r)*Pow(1-t,.646f),
                t=>Mix(pad,hair,Ease(0,.61f,t)),_=>head,Finish.Satin,13,6,Vector3.up);
            MarkWhisker(first,p);
        }

        void ForkedTongue()
        {
            int first=mesh.Count;
            float rank=L(Trait.ForkedTongue);
            var mouth=Cheek(0,-.216f,.016f);
            float w=(.364f+.34f*L(Trait.DiamondHead))*(Has(Trait.Tusks)?.46f:1);
            for(int side=-1;side<=1;side+=2)
            {
                int s=side;
                Vector3 Seam(float t)=>Cheek(w*s*t,-.216f-.069f*Sin(PI*t)-.013f*t*t,.011f);
                mesh.Tube(Seam,t=>Vector2.one*(.021f*(1-t*t*t*t)),_=>Mouth,_=>head,Finish.Velvet,33,9,Vector3.up);
                int pits=2+genes[Trait.ForkedTongue];
                for(int scale=0;scale<pits;scale++)
                {
                    float at=(scale+.6f)/pits;
                    var p=Seam(at)+Vector3.up*.072f;
                    mesh.Oval(p,new Vector3(.013f,.023f,.011f),Colors.Ink,head,Finish.Velvet);
                }
            }
            tongueJoint=Joint("Tongue",mouth,jaw);
            var red=Mix(Hex(0xd72a52),Colors.Accent,.139f);
            var coral=Mix(Hex(0xff6d71),Colors.Glow,.183f);
            float length=nose*(.209f+.494f*rank);
            var art=new SurfaceArt(genes,Trait.ForkedTongue);
            var aspect=art.Family;
            float power=Power(Trait.ForkedTongue);
            float age=Ease(.2f,1,rank);
            float split=aspect!=Aspect.None?.53f:.76f-.386f*age;
            Vector3 Tip(float t)=>mouth+new Vector3(0,-.141f*Sin(PI*t)+age*.083f*Sin(2*PI*t)*t,-length*t*(1+.31f*power));
            Color Scales(float t)=>Mix(Mix(red,coral,t),Colors.Ink,age*Ease(.697f,.976f,t));
            if(aspect==Aspect.None)
                mesh.Tube(t=>Tip(t*(split+.038f)),t=>new Vector2(.052f,.021f)*(1-.42f*t),
                    t=>Scales(t*split),_=>tongueJoint,Finish.Enamel,18,13);
            else
            {
                Color Paint(float t,float a)=>MouthPaint(art,Scales(t*split),t*split,MouthRelief(art,t*split,a).z);
                mesh.Tube(t=>Tip(t*(split+.038f)),t=>new Vector2(.064f,.029f)*(1-.24f*t+.19f*power),
                    t=>Paint(t,0),_=>tongueJoint,Finish.Enamel,27,20,Vector3.right,0,Paint,
                    (t,a)=>1+.75f*art.Grow(t*split)*MouthRelief(art,t*split,a).x);
            }
            for(int side=-1;side<=1;side+=2)
            {
                int s=side;
                if(aspect!=Aspect.None)
                    AspectQuill(Trait.ForkedTongue,t=>Tip(.53f+.47f*t)+Vector3.right*s*t*(.094f+.106f*rank),
                        _=>tongueJoint,Vector3.right,.089f,.039f,s);
                else mesh.Tube(t=>Tip(Lerp(split,1,t))+new Vector3(s*t*(.047f+.184f*age),
                        .129f*age*t*t*t,0),t=>new Vector2(.031f,.018f)*Pow(1-t,.721f),
                    t=>Scales(Lerp(split,1,t)),_=>tongueJoint,Finish.Enamel,19,9);
                mesh.Oval(Cheek(s*.122f,-.031f,.008f),new Vector3(.016f,.029f,.012f),
                    Mouth,head,Finish.Velvet,Quaternion.Euler(0,0,-s*22),13,8);
            }
            Bud(Trait.ForkedTongue,first,mouth);
        }

        const float BiteArc=1.265f;
        bool VentralBite => longBite==0 && Has(Trait.Maw) && Has(Trait.Streamlined) && hasProfile && !Has(Trait.Tusks);
        static float BiteTop(float u) => -.913f+.347f*u*u;
        float BiteGape(float u) => (.054f+.089f*L(Trait.Maw))*Pow(Clamp01(1-u*u),.657f);
        static float LowerJaw(float u) => .896f*(1-Ease(.645f,1,Abs(u)));

        // Project the gumline and every tooth against the same analytical
        // cheek as the eye sockets. The corners narrow before the tusk seats.
        void Maw()
        {
            int first=mesh.Count;
            float rank=L(Trait.Maw);
            float reach=.379f+(Has(Trait.Tusks)?.134f:.256f)*rank;
            if(Has(Trait.Tusks) && HasLegs)reach*=.741f;
            if(Has(Trait.Tentacles))reach*=.819f;
            float Top(float u)=>-.14f-.063f*u*u;
            float depth=Has(Trait.Tentacles)?.755f:1;
            float Bottom(float u)=>Top(u)-depth*(.252f+.173f*rank)*Pow(Clamp01(1-u*u),.67f);
            bool ventral=VentralBite;
            Skin Gum(float u,float t)
            {
                if(!ventral)return new Skin(head,jaw,.43f*(1-t));
                float z=BiteTop(u)+BiteGape(u)*(1-t);
                return new Skin(head,jaw,LowerJaw(u)*(1-t)*Ease(.49f,.684f,-z));
            }
            Vector3 At(float u,float t,float inset)
            {
                if(!ventral)return Cheek(u*reach,Lerp(Bottom(u),Top(u),t),inset);
                // A subterminal, horseshoe-shaped bite behind the rostrum.
                // The teeth follow the lower arc of the head back to the hinge.
                float z=nose*(BiteTop(u)+BiteGape(u)*(1-t));
                float a=-PI*.5f+u*BiteArc;
                return Surface(z,a)+inset*new Vector3(Cos(a),Sin(a),-.276f);
            }
            var art=new SurfaceArt(genes,Trait.Maw);
            var element=art.Family;
            float power=Power(Trait.Maw);
            const int columns=61;
            for(int i=0;i<=10;i++)
            {
                float t=i*.1f;
                int start=mesh.Count;
                for(int j=0;j<columns;j++)
                {
                    float u=j/30f-1;
                    Color c=Mix(Mouth,Hex(0x973d54),.76f*Ease(.61f,.031f,t));
                    c=Mix(c,Mix(art.Ink,art.Body,.57f*Abs(2*t-1)),power);
                    mesh.Point(At(u,t,ventral?.014f:.008f),c,Gum(u,t),Finish.Velvet);
                }
                if(i>0)mesh.Band(start-columns,columns,true,false);
            }
            for(int row=0;row<2;row++)
            {
                bool upper=row==1;
                int count=(upper?5:4)+genes[Trait.Maw]+(ventral?7:0);
                for(int j=0;j<count;j++)
                {
                    float u=.945f*((j+.5f)*2/count-1);
                    float heightRatio=(upper?.535f:.367f)+.031f*Cos(23*u);
                    // Each tapered tooth bends around the cheek, so it keeps
                    // its triangular front surface even near the mouth corner.
                    const int sides=10;
                    for(int k=0;k<=8;k++)
                    {
                        float t=k/8f;
                        float r=Max(.0002f,1-t);
                        float y=upper?1-t*heightRatio:t*heightRatio;
                        int toothStart=mesh.Count;
                        for(int a=0;a<sides;a++)
                        {
                            float phi=2*PI*a/sides;
                            var cut=element==Aspect.None?Vector3.zero:MouthRelief(art,t,phi);
                            float growth=art.Grow(t);
                            float width=.898f*r*(1+growth*cut.x*.8f);
                            float bend=growth*cut.y*Ease(0,.68f,t);
                            float x=u+(width*Cos(phi)+Sign(u)*.59f*bend)/count;
                            Vector3 p=At(x,y,(ventral?.029f:.019f)+.009f*r*Sin(phi)+.012f*growth*Abs(cut.y));
                            if(element!=Aspect.None)
                                mesh.Point(p,MouthPaint(art,Bone,t,cut.z+.17f*t),Gum(u,upper?1:0),
                                    Finish.Enamel,Cos(phi),Sin(phi),t);
                            else mesh.Point(p,Mix(Shade(Bone,.885f),Colors.Belly,t),
                                Gum(u,upper?1:0),Finish.Enamel);
                        }
                        if(k>0)mesh.Band(toothStart-sides,sides,upper);
                    }
                }
                mesh.Tube(t=>At(t*2-1,upper?1:0,ventral?.018f:.011f),t=>Vector2.one*(.009f+.003f*rank),
                    _=>Mouth,t=>Gum(t*2-1,upper?1:0),Finish.Velvet,49,7,Vector3.up);
            }
            for(int side=-1;side<=1;side+=2)
                mesh.Oval(Cheek(.18f*side,-.041f,.008f),new Vector3(.044f,.012f,.013f),
                    Mouth,head,Finish.Velvet,Quaternion.Euler(0,-side*8,side*12),16,8);
            Bud(Trait.Maw,first,Cheek(0,-.211f));
        }

        bool HasMawVents=>Has(Trait.Maw) && Has(Trait.Streamlined) && !HasSlot(Slot.Ears) && !Has(Trait.GillFrills);
        int GillCount=>2+(genes[Trait.Maw]+1)/2;
        float SlitZ(int i,float t)
        {
            float spacing=.077f-.011f*streamlinedNeck;
            float z=(-.401f+spacing*i)*nose+.017f*Sin(PI*t)-.028f*t;
            if(streamlinedNeck==0 || z<=Occiput || reach<=0)return z;
            // Keep the spacing at the jaw as the rear vents cross the
            // stretched neck. The fins still have room behind the last slit.
            float span=(z-Occiput)*Min(skullDepth,2);
            return Lerp(z,Occiput+CoatSpan(Occiput,span),streamlinedNeck);
        }
        static float SlitAngle(int i,float t)=>-.435f+t*(.823f-.052f*i);

        void GillVents()
        {
            for(int side=-1;side<=1;side+=2)
            for(int i=0;i<GillCount;i++)
            {
                int s=side;
                float Section(float t)=>SlitZ(i,t);
                Vector3 Vent(float t)
                {
                    float theta=PI*.5f-s*(PI*.5f-SlitAngle(i,t));
                    return Surface(Section(t),theta)+Vector3.right*(s*.006f);
                }
                mesh.Tube(Vent,t=>Vector2.one*(.0121f*Pow(Max(0,Sin(t*PI)),.612f)),
                    _=>Shade(Colors.Ink,.39f),t=>Backbone(Section(t)),Finish.Velvet,19,9);
                mesh.Tube(t=>Vent(t)+Vector3.forward*.018f,t=>new Vector2(.017f,.014f)*Sin(PI*t),
                    _=>Shade(Colors.Base,.878f),t=>Backbone(Section(t)),Finish.Satin,19,8,Vector3.forward);
            }
        }
    }
}
