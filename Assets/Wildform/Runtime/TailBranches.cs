using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Sample the same moving cross section as the core. Each pair of
        // spikes sits in enlarged lateral pads, with the rear pair raked aft.
        void Thagomizer(Func<float,Vector3> path,Func<float,Vector2> size,float rank,bool spear=false)
        {
            int count=!spear && rank>=.8f?3:2;
            float mass=.861f+.163f*width;
            var element=genes.AspectOf(Trait.Tail);
            var art=element==Aspect.None?default:new TailArt(genes,Trait.Tail);
            Color enamel=Mix(Colors.Belly,Colors.Glow,.197f);
            Color horn=Mix(Colors.Ink,Hex(0x563c38),.296f);
            if(element!=Aspect.None)armedHinges=new int[count*4];
            for(int j=0;j<count;j++)
            {
                float station=spear?.933f-.132f*j:.876f-.166f*j;
                var section=new TailSection(path,size(station),station);
                var seat=path(station);
                var skin=Chain(tail,station);
                float arc=spear?.356f+.303f*j:.143f+.32f*j;
                float span=(.497f+.782f*rank)*mass*(1-.14f*j)*(spear?.93f:1);
                float radius=(.102f+.082f*rank)*mass*(1-.143f*j)*(spear?.724f:1);
                int first=mesh.Count;
                for(int side=-1;side<=1;side+=2)
                {
                    var at=element==Aspect.None?section.Point(new Vector2(side*Cos(arc),Sin(arc))):
                        TailSurface(station,side*(PI*.5f-arc));
                    var normal=(at-seat).normalized;
                    var tip=(normal+section.Axis*((spear?.983f:.731f)-.278f*j)).normalized;
                    var start=at-normal*(radius*.972f);
                    var end=at+tip*span;
                    Vector3 Spike(float t)=>Curve(start,at+normal*(span*.43f),end,t);
                    // Dark keratin skirts around the bone fade into the body.
                    Vector2 Section(float t)
                    {
                        float cuff=1-Ease(.109f,.223f,t);
                        float ring=Exp(-Pow((t-.181f)/.028f,2));
                        float r=radius*(1+.318f*cuff+.132f*ring)*Pow(1-t,.803f);
                        return new Vector2(r,r*.914f);
                    }
                    if(element!=Aspect.None)
                    {
                        ArmedBarb(art,spear,j,side,station,section.Axis,normal,at,skin,span,radius,Spike,Section);
                        continue;
                    }
                    mesh.Tube(Spike,Section,_=>horn,_=>skin,Finish.Enamel,31,20,section.Axis,0,
                    (t,a)=>
                    {
                        var c=Mix(horn,enamel,Ease(.162f,.479f,t+.026f*Cos(6*a)));
                        c=Mix(c,Gold,.46f*Exp(-Pow((t-.176f)/.018f,2)));
                        return Shade(c,1-.064f*Sin(6*a+t)*Sin(PI*t));
                    });
                }
                Bud(Trait.Tail,first,seat);
            }
        }

        // A narrow flexor leads into a broad, low, bony hammer. The lobes
        // belong to the main loft, so there is no seam around the neck.
        static Vector2 ClubSize(float t,float rank)
        {
            float shaft=(.36f-.192f*t)*Sqrt(Max(0,1-Pow(t,7)));
            float swell=Ease(.509f,.804f,t)*Sqrt(1-Pow(t,13));
            return Vector2.one*shaft+new Vector2(.286f+.404f*rank,.199f+.218f*rank)*swell;
        }

        // Inset beveled scutes follow the changing curvature of the club.
        // Each point has the skin weights of the surface directly beneath it.
        void Osteoderms(Func<float,Vector3> path,Func<float,Vector2> size,float rank)
        {
            var element=genes.AspectOf(Trait.Tail);
            var art=element==Aspect.None?default:new TailArt(genes,Trait.Tail);
            Color seam=Shade(Colors.Ink,.752f);
            Color ridge=Mix(Mix(Colors.Accent,Colors.Base,.31f),Gold,.305f);
            int rows=genes[Branch.ClubTail]>=3?4:3;
            int plates=genes[Branch.ClubTail]>=4?10:8;
            for(int row=0;row<rows;row++)
            {
                float center=.942f-.096f*row;
                float step=2*PI/plates;
                int first=mesh.Count;
                for(int i=0;i<plates;i++)
                {
                    float arc=PI*.5f+step*(i+(row%2)*.5f);
                    float boss=.072f+.066f*rank+.046f*Abs(Cos(arc));
                    float width=.524f*step;
                    float span=row==0?.049f:.055f;
                    int startScale=mesh.Count;
                    float seed=Repeat(row*.33f+i*.237f,1);
                    var cut=element==Aspect.None?Vector4.zero:TailCut(art,center,seed);
                    var crown=element==Aspect.None?Vector4.zero:ClubFacet(art,center,arc,row);
                    float bevel=art.Path==AspectBranch.Caldera?art.At(center):0;
                    const int sides=18,rings=7;
                    for(int j=0;j<=rings;j++)
                    {
                        float layer=j/(float)rings;
                        float r=Max(.001f,Cos(layer*PI*.5f));
                        float h=Sin(layer*PI*.5f);
                        // Broad basalt faces meet along squared bevels.
                        r=Lerp(r,Sqrt(r),bevel)*(1+crown.w*h);
                        int start=mesh.Count;
                        for(int k=0;k<sides;k++)
                        {
                            float angle=k*(2*PI/sides);
                            float contour=r*(.96f+.043f*Cos(6*angle));
                            if(bevel>0)contour=Lerp(contour,r*(1.08f-.093f*Cos(4*angle)),bevel);
                            float t=center+span*Sin(angle)*contour+.009f*h*h;
                            float a=arc+width*Cos(angle)*contour;
                            var direction=new Vector2(Cos(a),Sin(a));
                            var section=new TailSection(path,size(t),t);
                            var at=element==Aspect.None?section.Point(direction):TailSurface(t,.5f*PI-a);
                            var n=(at-path(t)).normalized;
                            // Tip the last row aft to cover the rounded cap.
                            n=(n+section.Axis*(1.132f*Ease(.794f,.978f,t)-.53f*Ease(.8f,.59f,t))).normalized;
                            var p=at+n*(boss*h-.028f);
                            Color tint=Mix(seam,ridge,Ease(.11f,.87f,h));
                            tint=Mix(tint,Colors.Belly,.316f*Ease(.91f,1,h));
                            if(element!=Aspect.None)
                            {
                                // Plate rim and crown share the same sloping
                                // shoulders as the club, including its underside.
                                float energy=art.Strength*Ease(.9f-.89f*art.Strength,1.14f-.62f*art.Strength,t);
                                float flute=Abs(Cos(3*angle+cut.z))*Min(1,2.82f*r);
                                var flank=Vector3.Cross(section.Axis,n);
                                p+=boss*h*energy*(n*(crown.x+.26f*flute)+h*
                                    (section.Axis*crown.y+flank*crown.z));
                                tint=Mix(tint,art.Paint(.18f+.59f*h+.2f*flute),energy);
                            }
                            var skin=Chain(tail,t);
                            if(element==Aspect.None)mesh.Point(p,tint,skin,Finish.Enamel);
                            else mesh.Point(p,tint,skin,Finish.Enamel,Cos(angle)*r,Sin(angle)*r,h);
                        }
                        if(j>0)mesh.Band(start-sides,sides);
                    }
                    if(element!=Aspect.None)DetailRange(startScale,Detail.TailScale,seed,0,center-span,center+span);
                }
                Bud(Trait.Tail,first,path(center));
            }
        }

        static Vector3 StingerArc(Vector3 seat,float t,float rank)
        {
            float h=1.087f+1.546f*rank;
            return seat+Curve(Vector3.zero,new Vector3(.133f,-.238f,2.498f),
                new Vector3(-.227f,h*.722f,3.213f),new Vector3(0,h,2.017f-.328f*rank),t);
        }

        static float Segment(float t,float rank) => (t-.296f)*PI*(4+rank*6);

        static Vector2 StingerSize(float t,float rank,float girth)
        {
            float seam=Pow(.5f+.5f*Cos(2*Segment(t,rank)),3)*Ease(.22f,.351f,t);
            float shaft=(.147f+girth*.56f*Pow(1-t,1.66f))*(1-.242f*seam);
            float sac=(.104f+.108f*rank)*Ease(.771f,.906f,t);
            return new Vector2(shaft+sac,shaft+1.116f*sac)*Sqrt(1-Pow(t,24));
        }

        Color StingerPigment(float t,float rank)
        {
            float seam=Pow(.5f+.5f*Cos(2*Segment(t,rank)),2);
            Color plate=Mix(Colors.Accent,Colors.Ink,.321f+.622f*seam);
            var coat=Mix(Colors.Base,plate,Ease(.132f,.41f,t));
            return Mix(coat,Colors.Ink,Ease(.761f,.921f,t));
        }

        void VenomSpur(Func<float,Vector3> path,Func<float,Vector2> size,float rank)
        {
            int first=mesh.Count;
            float station=.917f;
            var seat=path(station);
            var section=new TailSection(path,size(station),station);
            Color poison=Mix(Hex(0x96ffb8),Colors.Glow,.469f);
            Color barb=Mix(Colors.Ink,Hex(0x1b132e),.533f);
            var axis=section.Axis;
            // A flexible last segment carries the whole reservoir and lancet.
            float length=.613f+.556f*rank;
            var start=path(.96f);
            Vector3 Spur(float t)=>Curve(start,start+axis*(.622f*length),
                start+new Vector3(0,.321f,-1.139f)*length,
                start+new Vector3(0,-.631f,-.999f)*length,t);
            bool carved=genes.AspectOf(Trait.TaperTail)!=Aspect.None;
            var art=carved?new TailArt(genes,Trait.TaperTail):default;
            Vector2 Lancet(float t)=>new Vector2(.161f,.186f)*(.78f+.41f*rank)*Pow(1-t,.949f);
            if(carved)SentinelBarb(art,start,axis,length,Spur);
            else mesh.Tube(Spur,Lancet,_=>barb,_=>tail[^1],Finish.Enamel,34,18,Vector3.right,0,
                (t,a)=>Mix(barb,poison,.224f*Pow(Abs(Cos(3*a)),7)+.66f*Ease(.61f,.997f,t)));
            for(int side=-1;side<=1;side+=2)
            {
                // Thin luminous vents wrap the flanks of the venom bulb.
                Vector3 Vent(float t)
                {
                    float u=Lerp(.809f,.958f,t);
                    var ring=new TailSection(path,size(u),u);
                    float a=.138f+.247f*Sin(PI*t);
                    if(carved)
                    {
                        float roll=.2f*TailCut(art,u,t*.66f).z;
                        return TailSurface(u,side*(.5f*PI-a-roll));
                    }
                    return ring.Point(new Vector2(side*Cos(a),Sin(a)));
                }
                int blade=mesh.Count;
                mesh.Tube(Vent,t=>Vector2.one*((.043f+.038f*rank)*Pow(Clamp01(Sin(t*PI)),.74f)),
                    t=>carved?art.Paint(.4f+.56f*Sin(t*PI)):Mix(Colors.Accent,poison,Sin(t*PI)),
                    t=>Chain(tail,Lerp(.809f,.958f,t)),Finish.Gold,16,10);
                if(carved)DetailRange(blade,Detail.TailRidge,side<0?.3f:.8f,0,.809f,.958f);
            }
            Bud(Trait.TaperTail,first,seat);
        }

        void KeratinRattle(Func<float,Vector3> path,float rank)
        {
            int count=2+genes[Branch.Rattle];
            float from=.816f-.227f*rank;
            float step=(1-from)/count;
            bool carved=genes.AspectOf(Trait.TaperTail)!=Aspect.None;
            var art=carved?new TailArt(genes,Trait.TaperTail):default;
            Color amber=Mix(Hex(0xe68f3b),Colors.Accent,.231f);
            Color pale=Mix(Colors.Glow,Colors.Belly,.539f);
            for(int j=0;j<count;j++)
            {
                float f=j/(float)(count-1);
                float start=from+step*j;
                float width=(.176f+.096f*rank)*(1-.39f*f);
                bool end=j==count-1;
                int first=mesh.Count;
                float U(float t)=>start+step*(1.201f*t-.105f);
                float energy=carved?art.Strength*Ease(.92f-.95f*art.Strength,1.17f-.65f*art.Strength,start):0;
                // Each bell sits inside the following one, with dark seams
                // separating the buff keratin rings and a round terminal button.
                Vector3 Center(float t)=>path(U(t));
                mesh.Tube(Center,t=>
                {
                    float roll=Pow(Clamp01(Sin(t*PI)),.491f);
                    float w=(.72f+.328f*roll)*(1-.093f*Ease(.71f,.816f,t));
                    if(end)w*=Sqrt(1-Pow(t,4));
                    return new Vector2(w*.834f,w)*width;
                },t=>Mix(Colors.Ink,amber,t),t=>Chain(tail,U(t)),Finish.Enamel,
                carved?BellRows:17,carved?BellSides:20,Vector3.right,.012f,
                (t,a)=>
                {
                    var color=Mix(Colors.Ink,amber,Ease(.087f,.394f,t));
                    color=Mix(color,pale,Ease(.371f,.63f,t));
                    color=Mix(color,Colors.Ink,.723f*Ease(.66f,.954f,t)*(end?0:1));
                    if(!carved)return color;
                    float seam=Pow(Abs(Cos(3*a+.49f*t)),7);
                    return Mix(color,art.Paint(.14f+.59f*Sin(t*PI)+.23f*seam),energy);
                });
                if(carved)
                {
                    FluteRattle(art,Center,first,j,f,energy,width);
                    DetailRange(first,Detail.TailScale,f,0,U(0),Min(1,U(1)));
                }
                Bud(Trait.TaperTail,first,path(start));
            }
        }

        // A display consists of two tiers. Long guard plumes surround a
        // shorter row of coverts, staggered so each eye has room to show.
        Vector3 DisplayCurve(Vector3 seat,float length,float angle,float t,bool covert)
        {
            float edge=Abs(Sin(angle));
            float reach=length*(covert?.689f:1);
            float arc=t*(.73f+.27f*t);
            float opening=arc-.083f*Sin(PI*t);
            float radius=reach*(1-.035f*Sin(6.12f*angle)*Sin(6.12f*angle));
            float bow=.142f*Sin(PI*t);
            // Sweep clear of folded wings before fanning out sideways.
            float space=HasSlot(Slot.Sides)?1.046f:0;
            float trail=(space+.107f*edge)*t*(2-t)+length*((covert?.351f:.546f)*t+bow);
            return seat+new Vector3(radius*Sin(angle)*opening,radius*Cos(angle)*arc,trail);
        }

        static Vector2 DisplayProfile(float t,float rank,bool covert)
        {
            float fall=Pow(Clamp01(1-Pow(t,11)),.68f);
            float eye=Ease(.542f,.781f,t);
            float fringe=1-.116f*Pow(.5f+.5f*Cos(t*138),5)*(1-.79f*eye);
            // Adjacent blades overlap at the barbs but leave both irises clear.
            float w=(.163f+.089f*rank)*(covert?.831f:1);
            float span=w*(.331f+.669f*Ease(.013f,.489f,t)+.218f*eye);
            return new Vector2(span*fringe,.038f+.011f*eye)*fall;
        }

        Color DisplayPigment(float t,float side,float phase)
        {
            float x=Abs(side);
            float fibre=.5f+.5f*Cos(11*side+phase+.71f*Sin(t*PI*2));
            Color vane=Mix(Hex(0x00625f),Hex(0x14bb82),fibre*.56f+.318f*t);
            vane=Mix(vane,Colors.Accent,.189f);
            vane=Mix(vane,Hex(0x08649a),.689f*Ease(.792f,1,x));
            vane=Mix(Colors.Base,vane,Ease(.018f,.283f,t));
            vane=Mix(vane,Gold,.708f*Ease(.092f,.033f,x)*Ease(.753f,.606f,t));
            if(t<.569f)return vane;

            // Bronze surround, blue-green iris and an indented violet pupil.
            // These coordinates live on the curved vane, including its reverse.
            float y=(t-.779f)/.083f;
            float d=Sqrt(1.463f*x*x+y*y);
            Color halo=Mix(Hex(0xf1b337),Colors.Glow,.217f);
            var color=Mix(vane,Hex(0x174d5c),Ease(1.166f,1.026f,d));
            color=Mix(color,halo,Ease(1.061f,.921f,d));
            color=Mix(color,Hex(0x036ca1),Ease(.803f,.693f,d));
            color=Mix(color,Hex(0x46e4db),Ease(.719f,.612f,d));
            float notch=.244f*Exp(-Pow(x/.133f,2));
            float pupil=Sqrt(1.795f*x*x+Pow(y-.059f-notch,2));
            color=Mix(color,Hex(0x2843b1),Ease(.601f,.438f,pupil));
            color=Mix(color,Hex(0x101238),Ease(.447f,.269f,pupil));
            return color;
        }

        void DisplayFan(Vector3 seat,float length,float rank)
        {
            float arc=.758f+.654f*rank;
            int pairs=3+genes[Branch.EyeFan];
            for(int i=-pairs;i<=pairs;i++)
            {
                if(i==0)continue;
                float spread=i/(float)pairs;
                var chain=new int[tail.Length];
                chain[0]=hip;
                float angle=spread*arc;
                Vector3 Path(float t)=>DisplayCurve(seat,length,angle,t,false)+Vector3.forward*(tailExtension*t);
                for(int k=1;k<chain.Length;k++)
                    chain[k]=Joint("Display "+i+"."+k,Path((k-.7f)/chain.Length),chain[k-1]);
                tailFan.Add((chain,spread));
                for(int row=0;row<2;row++)
                {
                    // Keep opposite sides in mirrored socket order so the
                    // existing eyes persist as a fresh pair unfolds at the rim.
                    bool covert=i<0?row==0:row==1;
                    if(covert && Abs(i)==pairs)continue;
                    int first=mesh.Count;
                    float a=covert?arc*(i-.5f*Sign(i))/(pairs-1):angle;
                    var across=new Vector3(Cos(a),-Sin(a),-.081f*Sin(3*a));
                    Vector3 Quill(float t)=>DisplayCurve(seat,length,a,t,covert)
                        +Vector3.forward*(tailExtension*t*(covert?.756f:1));
                    // Sample more closely through the ocellus than the stem.
                    float U(float t)=>t+.121f*Sin(PI*t);
                    mesh.Tube(t=>Quill(U(t)),t=>DisplayProfile(U(t),rank,covert),
                        _=>Colors.Base,t=>Chain(chain,Ease(0,.29f,U(t))*U(t)*(covert?.756f:1)),
                        Finish.Iridescent,44,40,across,0,
                        (t,phi)=>DisplayPigment(U(t),Cos(phi),.46f*i+.716f*row));
                    Bud(Trait.PlumeTail,first,seat);
                }
            }
        }

        // Longer vanes split into independent flame-shaped tongues. Their
        // roots travel with the central rib, leaving the free tips to flutter.
        void FlameBarbs(Func<float,Vector3> path,Func<float,Skin> skin,Vector3 across,
            float spread,float width,float rank)
        {
            int count=1+genes[Branch.FlameTrain]/2;
            float side=Sign(spread);
            for(int i=0;i<count;i++)
            {
                float s=(i%2==0?1:-1)*side;
                float from=.517f+.107f*i+.029f*Sin(spread*9);
                float reach=(.182f+.126f*rank)*(1-.134f*i);
                float U(float t)=>from+reach*t;
                Vector3 Tongue(float t)
                {
                    float u=U(t);
                    var axis=(path(u+.003f)-path(u-.003f)).normalized;
                    var n=Vector3.ProjectOnPlane(across,axis).normalized;
                    float curl=t+.346f*Sin(t*PI*1.47f);
                    float flutter=Sin(5*t+spread)*t;
                    return path(u)+s*n*width*(.49f+1.039f*curl)+
                        Vector3.up*(.137f*flutter+.256f*t*t)*rank;
                }
                var fire=Mix(Colors.Accent,Hex(0xfe3911),.864f);
                mesh.Tube(Tongue,t=>new Vector2(.403f*width,.024f)*Pow(Clamp01(Sin(PI*t)),.751f),
                    t=>Mix(Mix(fire,Gold,Ease(.083f,.68f,t)),Colors.Glow,Ease(.59f,1,t)),
                    t=>skin(U(t)),Finish.Feather,22,10,across);
            }
        }
    }
}
