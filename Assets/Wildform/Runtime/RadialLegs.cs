using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void CarapaceLimb(Limb l,int index)
        {
            float scale=LimbScale;
            Vector3 start=l.root, end=l.ankle;
            float r=l.radius;
            var outside=Vector3.Lerp(l.outward,Vector3.right*l.side,.31f).normalized;
            var across=Vector3.Cross(outside,Vector3.up);
            l.knee=Vector3.Lerp(start,end,.68f)+outside*(.132f*scale);
            // Tuck the arch below the sweep of an ear, fin or folding wing.
            bool overhang=HasSlot(Slot.Sides) || Has(Trait.FanEars);
            // A shallow rib cage brings the trailing membrane close to the
            // knees. Lower the upper link as the space between them narrows.
            float tuck=Has(Trait.BatWings)?L(Trait.Sinuous):0;
            float arch=overhang?.013f+.047f*LegRank:.09f+.173f*LegRank;
            l.knee.y=start.y+scale*(arch-.134f*tuck);
            l.hock=Vector3.Lerp(l.knee,end,.644f)+outside*(.094f*scale);
            l.footRadius=.52f*r;
            Articulate(l,index);
            int stage=genes.AspectRank(Trait.Crawler);
            var enamel=Mix(Colors.Accent,Colors.Ink,.38f);
            var coxa=Vector3.Lerp(start,l.knee,.24f);
            mesh.Oval(coxa,new Vector3(1.16f,1.16f,1.44f)*r,Colors.Base,l.upper,Finish.Leg,
                Quaternion.LookRotation(l.knee-start,Vector3.up));
            // Tube adds independent end caps after the loft. Anchor the
            // skin to its first ring so every vein lands on the right link.
            int first=mesh.Count;
            mesh.Tube(t=>Curve(start,coxa+Vector3.up*((.053f-.041f*tuck)*scale),l.knee,t),
                t=>Vector2.one*(r*(1+.32f*Sin(t*PI)-.34f*Ease(.6f,.94f,t))),
                t=>Mix(Colors.Base,enamel,Ease(.21f,.86f,t)),t=>LinkSkin(l,t*.333f),Finish.Leg,16,14,across);
            LinkCoat(first,17,14);
            if(stage>0)AspectLinks(l,Trait.Crawler);
            else
            {
                mesh.Oval(l.knee,Vector3.one*r*1.114f,Colors.Ink,l.lower,Finish.Enamel);
                mesh.Oval(l.knee+outside*(r*.49f),Vector3.one*r*.735f,enamel,l.lower,Finish.Enamel);
                mesh.Oval(l.hock,Vector3.one*r*.715f,Colors.Ink,l.heel,Finish.Enamel);
            }
            if(stage<2 || Has(Branch.ArmoredLegs))
            {
                first=mesh.Count;
                mesh.Tube(t=>Curve(l.knee,Vector3.Lerp(l.knee,l.hock,.4f)+outside*(.038f*scale),l.hock,t),
                    t=>Vector2.one*r*(.85f-.22f*t+.38f*Sin(t*PI)),
                    t=>Mix(enamel,Colors.Glow,.52f*Ease(.63f,.68f,t)*(1-Ease(.76f,.81f,t))),
                    t=>LinkSkin(l,(1+t)/3),Finish.Enamel,18,14,across);
                LinkCoat(first,19,14);
            }
            first=mesh.Count;
            mesh.Tube(t=>Vector3.Lerp(l.hock,end,t),t=>Vector2.one*r*(.54f+.108f*Sin(t*PI)),
                t=>Mix(enamel,Colors.Base,Ease(.51f,1,t)),t=>LinkSkin(l,(2+t)/3),Finish.Enamel,10,12);
            if(genes.AspectBranchOf(Trait.Sleek)==AspectBranch.Orchard)LinkCoat(first,11,12);
            if(Has(Branch.ArmoredLegs))LegPlates(l,outside,L(Branch.ArmoredLegs));
            else if(stage==0)TibialSpurs(l,outside,Trait.Crawler);
            if(index<2 && Has(Branch.BladeLegs))ForelegScythe(l,outside,L(Branch.BladeLegs));
        }

        // Open a corridor for the tail from the socket all the way to the
        // tips. Spread the adjustment over both pairs behind the midline.
        float ArmSpread(float row)
        {
            float angle=(row-.5f)*.75f*PI;
            return HasSlot(Slot.Tail) && angle>0?angle*.684f:angle;
        }

        // An arm follows a shallow, travelling S between the mantle and
        // its planted contact patch. The web samples this same centerline.
        Vector3 ArmPath(Limb l,int index,float t)
        {
            var a=l.root;
            var d=l.ankle;
            var b=Vector3.Lerp(a,d,.225f);
            var c=Vector3.Lerp(a,d,.664f);
            b.y=Lerp(a.y,d.y,.459f);
            c.y=d.y+.26f*l.radius;
            var across=Vector3.Cross(l.outward,Vector3.up);
            float bend=Sin(2*PI*t+.91f*index)*Sin(PI*t)*(1-Ease(.68f,1,t));
            bend*=(.581f+.76f*LegRank)*(1+.054f*genes[Modifier.Curl]);
            return Curve(a,b,c,d,t)+across*(bend*l.radius*.741f);
        }

        static float ArmRadius(Limb l,float t) =>
            Lerp(l.radius*1.52f,l.footRadius,1-Pow(1-Clamp01(t),1.49f));

        void Tendril(Limb l,int index,bool shod)
        {
            var outDir=l.ankle-l.root;
            outDir.y=0;
            outDir.Normalize();
            l.outward=outDir;
            var across=Vector3.Cross(outDir,Vector3.up);
            float r=l.radius;
            float web=L(Branch.WebbedArms);
            if(!shod)l.ankle.y=.556f*r;
            var end=l.ankle;
            Vector3 Path(float t)=>ArmPath(l,index,t);
            float Radius(float t)=>ArmRadius(l,t);
            l.knee=Path(1/3f);
            l.hock=Path(2/3f);
            l.footRadius=shod?Min(.59f*r,l.size*.7f):.59f*r;
            Articulate(l,index);
            if(web>0)l.web=Joint("Arm web "+index,l.root);
            Skin Flex(float t)=>t>.735f?new Skin(l.heel,l.sole,Ease(.735f,.859f,t)):LinkSkin(l,t);

            var element=genes.AspectOf(Trait.Tentacles);
            float power=Power(Trait.Tentacles);
            bool cups=Has(Branch.Suckers);
            bool barbs=Has(Branch.BarbedArms);
            float display=Max(web,L(Branch.Suckers));
            float roll=-l.side*(l.hind?-1:1);
            bool lifted=index==1 || index%4 is 0 or 3;
            // Turn the front pair out laterally as they leave the ground.
            // Follow the turn with the cross section and both ranks of cups.
            float yaw=roll*(index<2?21+42*web:14*Sin(index*3.746f));
            float bank=index==1?43:0;
            var rise=Quaternion.AngleAxis(bank,outDir)*Vector3.up;
            float Turn(float t)=>yaw*Ease(0,lifted?.288f:.551f,t);
            Vector3 Edge(Vector3 v,float t,bool free)
            {
                var side=across;
                if(free)side=Quaternion.AngleAxis(Turn(t),Vector3.up)*
                    Quaternion.AngleAxis(bank*Ease(0,.224f,t),outDir)*across;
                return Vector3.ProjectOnPlane(side,v).normalized;
            }
            // Keep the channel of pale, raised cups along the inside edge.
            // It rotates up as each arm turns, exposing both rows.
            var lip=Mix(Colors.Belly,Colors.Accent,.28f);
            var tone=Mix(Colors.Base,Colors.Accent,.55f);
            const int sides=20,rings=45,tipRings=44;
            int first=mesh.Count;
            void Ring(Vector3 p,Vector3 v,float radius,Skin skin,float along,float gap,bool free)
            {
                var edge=Edge(v,along-1,free);
                var down=Vector3.Cross(v,edge);
                int from=mesh.Count;
                float fade=Ease(.139f,.68f,along);
                var pigment=Mix(Colors.Base,tone,fade);
                for(int j=0;j<sides;j++)
                {
                    float angle=j*2*PI/sides;
                    float x=Cos(angle),y=Sin(angle);
                    float band=roll*x-(free?.49f:.21f)*y;
                    var point=p+(edge*x+down*y)*radius;
                    point.y=Max(point.y,gap);
                    float wash=fade*Ease(.58f,.932f,band);
                    float speckle=Ease(.84f,1,Sin(51*along+2*Sin(5*angle))*Cos(8*angle));
                    var c=Mix(pigment,lip,wash);
                    c=Mix(c,Colors.Accent,fade*speckle*Ease(.42f,.99f,LegRank));
                    mesh.Point(point,c,skin,Finish.Satin,roll*x,y,-2-along);
                }
                if(from>first)mesh.Band(from-sides,sides);
            }
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                var tangent=(Path(Min(1,t+.008f))-Path(Max(0,t-.008f))).normalized;
                float gap=Lerp(.069f,shod?.021f:0,Ease(.816f,.943f,t));
                Ring(Path(t),tangent,Radius(t),Flex(t),t,gap,false);
            }
            BlendLimb(first,first+14*sides,.189f);

            if(!shod)
            {
                l.tip=Joint("Curl "+index,end);
                if(element==Aspect.None)
                {
                    // Alternate searching arms with tall, inward spirals. The
                    // radius contracts along the spiral to keep its tip clear.
                    float seed=Sin(1.76f*index+.61f);
                    float size=r*(1.54f+.27f*seed+.14f*web);
                    float angle=lifted?3.92f+.43f*seed+1.16f*web:1.12f+.34f*seed;
                    angle*=1+.058f*genes[Modifier.Curl];
                    Vector3 Tip(float t)
                    {
                        float a=angle*t;
                        float radius=size*(1-(lifted?.728f:.346f)*t*t);
                        float length=lifted?1.58f*r*Ease(0,.51f,t):3.16f*r*t;
                        float sweep=Sin(PI*t*1.213f)*Ease(0,.8f,t);
                        var turn=Quaternion.AngleAxis(Turn(t),Vector3.up);
                        float arc=(lifted?1.4f:1.19f)*r;
                        var forward=outDir*arc+turn*outDir*(length+radius*Sin(a)-arc);
                        return end+forward+turn*rise*(size-radius*Cos(a))
                            +turn*across*(roll*r*(lifted?.517f:.896f)*sweep);
                    }
                    float Taper(float t)=>l.footRadius*Pow(1-Clamp01(t),.778f);
                    l.curl=new int[5]{l.sole,l.tip,0,0,0};
                    for(int j=2;j<l.curl.Length;j++)
                        l.curl[j]=Joint("Arm tip "+index+"."+j,Tip((j-1)*.25f),l.curl[j-1]);
                    Skin Hold(float t)=>Chain(l.curl,t);
                    for(int j=1;j<=tipRings;j++)
                    {
                        float t=j/(float)tipRings;
                        var v=(Tip(Min(1,t+.005f))-Tip(t-.005f)).normalized;
                        Ring(Tip(t),v,Max(.0002f,Taper(t)),Hold(t),1+t,.029f*Ease(.01f,.28f,t),true);
                    }
                    if(!barbs)Cups(Tip,Taper,Hold,.077f,.74f,lifted?10:7,true);
                }
                else mesh.Oval(end,Vector3.one*l.ankle.y,Colors.Accent,l.sole,Finish.Satin,default,16,10);
            }
            // The curl is part of the same loft until an actual shoe
            // takes over. Stop before the separate suction cups.
            LinkCoat(first,rings+1+(!shod && element==Aspect.None?tipRings:0),sides);
            if(element!=Aspect.None)AspectTentacle(l,Path,Radius,Flex,across,shod);

            void Cups(System.Func<float,Vector3> path,System.Func<float,float> girth,
                System.Func<float,Skin> skin,float from,float to,int count,bool free)
            {
                int rows=display>0?2:1;
                float pitch=(to-from)/(count-.5f);
                for(int j=0;j<count;j++)
                for(int row=0;row<rows;row++)
                {
                    float t=from+(j+.39f*row)*pitch;
                    var slope=path(t+.004f)-path(t-.004f);
                    float space=slope.magnitude*pitch/.008f;
                    var v=slope.normalized;
                    var edge=Edge(v,t,free);
                    var upper=Vector3.Cross(edge,v);
                    float lane=rows==1?.22f:row==0?.071f:1.21f;
                    var n=(edge*roll+upper*lane).normalized;
                    float radius=girth(t);
                    float width=Min(radius*(.285f+.13f*display),space*.45f);
                    var center=path(t)+radius*n;
                    center.y=Max(center.y,width*1.31f+.015f);
                    int detail=mesh.Count;
                    var treatment=t>1-1.49f*power?element:Aspect.None;
                    SuctionCup(center,v,n,width,width,skin(t),treatment,power);
                    int ring=free?rings+RoundToInt(tipRings*t):RoundToInt(rings*t);
                    int slot=(sides+RoundToInt(Atan2(-lane,roll)*sides/Tau))%sides;
                    l.armCups??=new();
                    l.armCups.Add((detail,mesh.Count,first+ring*sides+slot));
                    if(cups)LimbDetail(Branch.Suckers,detail,center,free?1:Max(1,j-4));
                }
            }
            if(!barbs)
            {
                Cups(Path,Radius,Flex,web>0?.48f:.269f,shod?.805f:.964f,display>0?9:6,false);
                return;
            }
            float rank=L(Branch.BarbedArms);
            int spikes=3+genes[Branch.BarbedArms];
            float step=(shod?.488f:.557f)/(spikes-1);
            for(int i=0;i<spikes;i++)
            {
                float t=.321f+i*step;
                var tangent=Path(t+.01f)-Path(t-.01f);
                float space=tangent.magnitude*step/.02f;
                var v=tangent.normalized;
                var n=Vector3.Cross(across,v).normalized;
                if(n.y<0)n=-n;
                n=(n+Vector3.ProjectOnPlane(across,v).normalized*((i%2==0?1:-1)*l.side*.167f)).normalized;
                int detail=mesh.Count;
                var treatment=i>=spikes-CeilToInt(1.54f*power*spikes)?element:Aspect.None;
                HookedBarb(Path(t),v,n,Min(Radius(t),space*.686f),rank,Flex(t),treatment,power);
                LimbDetail(Branch.BarbedArms,detail,Path(t)+n*Radius(t),Max(1,i-2));
            }
        }

        // Connect each pair with a fleshy, scalloped skirt. The sector
        // edges sink into the adjacent arms. Each web joint spans the
        // inner two links, keeping the lip attached as the arm undulates.
        void ArmWeb(float rank)
        {
            int first=mesh.Count;
            // Traverse from the front left, down the right flank, then
            // back up the left. Two isolated arms do not enclose a skirt.
            if(pairCount<2)return;
            var order=new int[pairCount*2];
            for(int pair=0;pair<pairCount;pair++)
            {
                order[pair+1]=2*pair+1;
                order[(order.Length-pair)%order.Length]=2*pair;
            }
            const int segments=16,sides=32;
            for(int k=0;k<order.Length;k++)
            {
                int a=order[k],b=order[(k+1)%order.Length];
                if(a==order.Length-1 && HasSlot(Slot.Tail))continue;
                var left=limbs[a];
                var right=limbs[b];
                int start=mesh.Count;
                for(int j=0;j<=segments;j++)
                {
                    float t=j/(float)segments;
                    int begin=mesh.Count;
                    for(int i=0;i<sides;i++)
                    {
                        float phi=2*PI*i/sides;
                        float u=.5f-.5f*Cos(phi);
                        float length=(.403f+.261f*rank)*(1-.261f*Sin(PI*u)*t);
                        float at=length*t;
                        var p=Vector3.Lerp(ArmPath(left,a,at),ArmPath(right,b,at),u);
                        float r=Lerp(ArmRadius(left,at),ArmRadius(right,at),u);
                        float edge=Ease(.658f,1,t);
                        p.y=Max(.105f,p.y+r*(.298f+.773f*Sin(phi)*Sqrt(1-edge)));
                        var skin=new Skin(left.web,right.web,u);
                        mesh.Point(p,Mix(Colors.Base,Colors.Accent,.42f*edge),skin,Finish.Satin,-.5f,-Sin(phi),-2-at);
                    }
                    if(j>0)mesh.Band(begin-sides,sides);
                }
                LimbDetail(Branch.WebbedArms,start,(left.root+right.root)*.5f);
            }
            Bud(Trait.Tentacles,first,limbs[0].root);
        }
    }
}
