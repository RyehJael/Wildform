using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly List<(int[] chain, float angle, bool club)> arms=new();

        // The buccal mass is encircled by four pairs of arms. The fifth
        // pair emerges between them and ends in expanded catching clubs.
        void ArmCrown()
        {
            int first=mesh.Count;
            float rank=L(Trait.ArmCrown);
            bool crowded=Has(Trait.ManyEyes) || Has(Trait.FacetEyes) || Has(Trait.MysticEyes);
            var at=Cheek(0,crowded?-.241f:-.048f);
            float size=Min(width,height)*(.661f+.343f*rank)*(crowded?.76f:1);
            mesh.Oval(at,new Vector3(.318f,.318f,.184f)*size,Colors.Ink,head,Finish.Velvet);
            for(int i=0;i<2;i++)
            {
                float direction=i==0?1:-1;
                mesh.Tube(t=>at+new Vector3(0,direction*(.079f-.099f*t*t),-.309f*t)*size,
                    t=>new Vector2(.143f,.089f)*(size*Pow(1-t,.64f)),t=>Mix(Mouth,Bone,t*t*.562f),
                    _=>i==0?head:jaw,Finish.Enamel,16,14);
            }
            int pairs=genes[Modifier.ArmPairs];
            for(int pair=0;pair<pairs;pair++)
            for(int side=-1;side<=1;side+=2)
            {
                int s=side;
                int begin=mesh.Count;
                bool club=pairs>=5 && pair==pairs-1;
                float angle=club?1.576f:(pair+.5f)*PI/(pairs>=5?pairs-1:pairs);
                var outward=new Vector3(s*Sin(angle),Cos(angle),0);
                var across=new Vector3(s*Cos(angle),-Sin(angle),0);
                float length=(club?4.246f:2.485f+.343f*Sin(pair*1.86f+.35f))*size;
                length*=Has(Trait.Streamlined)?.64f:1;
                length*=genes.Scale(Modifier.MuzzleLength);
                float radius=size*(club?.083f:.161f)*genes.Scale(Modifier.MuzzleWidth)*Sqrt(Min(1,5f/pairs));
                float drop=Max(.04f,(hasProfile?headY/skullHeight:lift)-.221f);
                Vector3 Path(float t)
                {
                    float curl=Sin(PI*t);
                    float spread=(club?.281f+.694f*t:.269f+.869f*t+.134f*Sin(t*PI*2));
                    float wave=club?.289f*Sin(t*PI*2.13f):.13f*Sin(PI*t*2.17f+pair*1.264f);
                    spread*=Lerp(1,genes.Scale(Modifier.ArmSpread),Ease(0,.73f,t));
                    wave*=Sqrt(genes.Scale(Modifier.ArmFlex));
                    var offset=size*(outward*spread+across*(wave*t+.106f*curl));
                    offset.y+=genes[Modifier.MuzzleCurve]*.062f*t*t;
                    offset.y-=size*(club?.335f:.268f)*t;
                    offset.y+=size*(club?.141f:.362f)*t*t*t;
                    // Avoid flattening the distal suckers against the stage on
                    // short necks. Relax the ventral arms out to the sides.
                    if(offset.y<0)
                    {
                        float y=offset.y;
                        offset.y=y/Sqrt(1+y*y/(drop*drop));
                        offset.x+=s*(offset.y-y)*.63f;
                    }
                    offset.z=(crowded?.09f:.156f)*size-length*t+(club?0:.302f*Pow(t,6));
                    return at+offset;
                }
                float Radius(float t) => radius*(club?
                    (.855f-.318f*t+1.36f*Exp(-Pow((t-.892f)/.078f,2)))*Sqrt(Max(0,1-Pow(t,36))):
                    Pow(1-t,.649f)*(1.038f+.052f*Cos(11*t)));
                int[] chain=new int[6];
                for(int j=0;j<chain.Length;j++)
                    chain[j]=Joint((club?"Club ":"Arm ")+arms.Count+"."+j,Path(j/6f),j==0?head:chain[j-1]);
                arms.Add((chain,s*angle,club));
                Skin Weight(float t)=>t<.092f?new Skin(head,chain[0],Ease(0,.092f,t)):Chain(chain,(t-.092f)/.908f);
                var element=genes.AspectOf(Trait.ArmCrown);
                if(element!=Aspect.None)
                {
                    float power=Power(Trait.ArmCrown);
                    Vector3 Arm(float t)
                    {
                        float twist=element switch {
                            Aspect.Frost=>.09f*t, Aspect.Bloom=>.15f*Sin(7*t),
                            Aspect.Storm=>.14f*Sin(t*PI*5),Aspect.Moon=>-.28f*Sin(PI*t),
                            Aspect.Sun=>.14f*Sin(PI*t),_=>0
                        };
                        return Path(t)+power*t*twist*across;
                    }
                    if(element==Aspect.Fire)Blaze(Arm,Weight,across,radius,power,s*pair,1,false);
                    else
                    {
                        Vane(element,Arm,Weight,across,radius*(1+.58f*power),radius*.61f,power,pair,
                            0,element==Aspect.Moon,t=>Radius(t)/radius*(1+.34f*Sin(PI*t)),41,14);
                        Thread(Arm,Weight,.043f,Mid(element),Light(element),
                            element==Aspect.Storm?Detail.Bolt:Detail.Inlay,38);
                        if(element==Aspect.Bloom)Daisy(Arm(.92f),Vector3.back,radius,Weight(.92f),pair);
                        if(club)Jewel(Arm(.91f),Vector3.one*radius*1.82f,Weight(.91f),element);
                    }
                    Sprout(Trait.ArmCrown,pair+1,begin,Path(0));
                    continue;
                }
                mesh.Tube(Path,t=>new Vector2(1,club?.783f:.914f)*Radius(t),
                    _=>Colors.Base,Weight,Finish.Satin,56,16,across,.019f,
                    (t,a)=>Mix(Colors.Base,Colors.Belly,Ease(.024f,.869f,s*Sin(a))*.741f));
                // Two staggered sucker rows sit on the oral surface only.
                int count=club?8:12;
                for(int j=0;j<count;j++)
                for(int row=-1;row<=1;row+=2)
                {
                    float t=Lerp(club?.799f:.123f,club?.972f:.849f,(j+.5f+.22f*row)/count);
                    var tangent=(Path(t+.005f)-Path(t-.005f)).normalized;
                    var inward=Vector3.ProjectOnPlane(-outward+across*(row*.347f),tangent).normalized;
                    Vector3 socket=Path(t)+inward*Radius(t)*(club?.667f:.827f);
                    float r=Radius(t)*(club?.232f:.303f);
                    var rotation=Quaternion.LookRotation(inward,tangent);
                    var cup=Mix(Colors.Belly,Colors.Accent,.313f);
                    for(int ring=0;ring<4;ring++)
                    {
                        float w=ring==0?.654f:ring==1?1:ring==2?.63f:.003f;
                        float h=ring==0?-.319f:ring==1?.358f:ring==2?.38f:.14f;
                        int start=mesh.Count;
                        for(int n=0;n<8;n++)
                        {
                            float a=2*PI*n/8;
                            var p=socket+rotation*new Vector3(w*Cos(a),w*Sin(a),h)*r;
                            mesh.Point(p,ring<3?cup:Colors.Ink,Weight(t),Finish.Velvet);
                        }
                        if(ring>0)mesh.Band(start-8,8);
                    }
                }
                Sprout(Trait.ArmCrown,pair+1,begin,Path(0));
            }
            Bud(Trait.ArmCrown,first,at);
        }

        static float Pulse(float cycle)
        {
            float t=Repeat(cycle,1);
            return Ease(.012f,.324f,t)*(1-Ease(.366f,.981f,t));
        }

        float JetPressure => Pulse(motion.wave);

        void AnimateArms(float speed,float lash)
        {
            float drive=Has(Trait.Mantled)?swim*run:0;
            foreach(var arm in arms)
            {
                float a=arm.angle;
                for(int i=0;i<arm.chain.Length;i++)
                {
                    float wave=age*1.816f-i*.832f+1.683f*a;
                    float current=Sin(Tau*motion.fin-i*.74f+1.58f*a);
                    float tension=Pulse(motion.wave-.037f*(i+1));
                    float pull=drive*(.64f+1.68f*tension)*(arm.club?.57f:1)*(1.888f-.202f*i);
                    float power=(1.074f+.511f*i)*(arm.club?.671f:1)*(1-.564f*drive);
                    power*=genes.Scale(Modifier.ArmFlex);
                    float pitch=power*(Sin(wave)+speed*.784f*current)-Cos(a)*pull;
                    float sweep=power*Cos(wave)+Sign(a)*lash*3.37f+Sin(a)*pull;
                    bones[arm.chain[i]].localRotation=Quaternion.Euler(pitch,sweep,Sin(wave)*2.183f);
                }
            }
        }

        // Each ray has its own pivot on the mantle margin. A wave can travel
        // along the fin without swinging the tissue away from its attachment.
        const int FinRays=9;
        readonly int[,] finRays=new int[2,FinRays];

        void RippleFins(float glide)
        {
            float thrust=swim*run;
            float motionScale=HasLegs?.46f:Lerp(.656f,1,L(Trait.Mantled));
            for(int i=0;i<2;i++)
            for(int j=0;j<FinRays;j++)
            {
                int s=i*2-1;
                float t=j/(FinRays-1f);
                float angle=Tau*(motion.fin-.818f*t)+i*.136f;
                float amp=Lerp(7.94f,27.5f,Max(walk,glide))*(1-.733f*thrust)*motionScale;
                float roll=amp*(Sin(angle)+.14f*Sin(2*angle+.619f));
                float trail=thrust*(16+12*JetPressure);
                bones[finRays[i,j]].localRotation=Quaternion.Euler(0,-s*trail,s*roll);
            }
        }

        void MantleFin(int s,float rank,int index,bool fitted)
        {
            float end=HasSlot(Slot.Tail)?TailJoin()-.021f:rear-.027f;
            float span=Min(end-.12f,.807f+1.329f*rank);
            float fan=0;
            Vector3 Fit(Vector3 p)=>fitted && Shaped?Reshape(p):p;
            if(genes.HasChanges(Modifier.FinPosition) || genes.HasChanges(Modifier.FinWidth))
            {
                float edge=end;
                float requested=span*genes.Scale(Modifier.FinWidth);
                span=Min(edge-.049f,requested);
                fan=requested-span;
                float shift=genes[Modifier.FinPosition]/16f;
                if(shift>0)span*=1-shift*.54f;
                else end+=(edge-span-.046f)*shift;
            }
            float mid=end-span*.493f;
            // A legged hybrid needs the fin above the hip. Follow the flank
            // through the narrowing mantle so the margin stays buried.
            float angle=HasLegs?.675f:.011f;
            float arc=s>0?angle:PI-angle;
            int first=mesh.Count;
            for(int j=0;j<FinRays;j++)
            {
                float z=Lerp(end-span,end,j/(FinRays-1f));
                finRays[index,j]=Joint("Fin ray "+index+"."+j,Fit(Surface(z,arc)),hip);
            }
            wings[index]=finRays[index,FinRays/2];
            wingTips[index]=finRays[index,FinRays-1];
            var aspect=genes.AspectOf(Trait.MantleFins);
            float mature=Ease(.2f,1,rank);
            int ribs=genes[Trait.MantleFins]+1;
            float power=Power(Trait.MantleFins);
            const int sides=24;
            for(int i=0;i<=52;i++)
            {
                float t=i/52f;
                float z=Lerp(end-span,end,t);
                float sine=Max(.0001f,Sin(PI*t));
                float ripple=Sin(t*2*PI*ribs);
                float ray=t*(FinRays-1);
                int id=Min(FinRays-2,FloorToInt(ray));
                int root=finRays[index,id], tip=finRays[index,id+1];
                float reach=genes.Scale(Modifier.FinLength)*(.767f+1.496f*rank)*Pow(sine,.76f)*(.657f+.948f*t);
                // The root stops growing at the throat. Let the leading
                // and trailing lobes keep opening with each width step.
                // Taper the overhang to zero at both ends of the seam.
                float lobe=fan*(.091f*sine-.434f*Sin(2*PI*t));
                float thick=.096f*Sqrt(sine);
                var edge=Surface(z,arc);
                float seam=Min(.192f,Abs(edge.x)*.351f);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*2*PI/sides;
                    float u=.4999f+.5f*Cos(a);
                    float bend=.258f*Sin(t*PI*1.97f)*u+.136f*u*u;
                    float fold=aspect switch {
                        Aspect.Fire=>.139f*Sin(28*t+u*4),
                        Aspect.Frost=>.28f*(Abs(Repeat(t*8,1)*2-1)-.5f),
                        Aspect.Bloom=>.18f*Sin(PI*6*t),
                        Aspect.Storm=>.137f*Sin(PI*10*t),
                        Aspect.Moon=>.39f*Sin(PI*2*t+.73f),
                        Aspect.Sun=>.263f*Cos(26*PI*t),_=>0
                    };
                    float r=u*(1+fold*power*u*u);
                    r*=1+mature*(.114f*ripple+.149f*Cos(PI*2*t))*u;
                    bend+=mature*.187f*sine*u*u*Cos(t*2*PI*ribs);
                    bend+=power*fold*u*.42f;
                    var pt=Fit(edge+new Vector3(s*(reach*r-seam),bend+thick*Sin(a),(.303f+.068f*genes[Modifier.FinSweep])*sine*r));
                    if(fan>0)pt.z+=lobe*Ease(.08f,1,u);
                    var color=Mix(Colors.Base,Colors.Belly,.546f*Ease(.409f,.976f,u));
                    color=Mix(color,Colors.Accent,mature*Ease(.511f,.874f,u)*(.57f+.364f*ripple));
                    color=Mix(color,Colors.Ink,mature*Ease(.92f,.998f,u)*.781f);
                    var skin=u<.09f?new Skin(body,hip,Lerp(Backbone(z).T,1,Ease(.021f,.09f,u))):
                        u<.236f?new Skin(hip,root,Ease(.09f,.236f,u)):new Skin(root,tip,ray-id);
                    if(aspect!=Aspect.None)
                    {
                        float vein=Pow(Abs(Sin(t*PI*12+.416f*u)),19);
                        color=Mix(Mix(Deep(aspect),Mid(aspect),u),Light(aspect),Max(Ease(.86f,1,u),vein));
                        mesh.Point(pt,color,skin,Finish.Petal,2*t-1,Sin(a),u);
                    }
                    else mesh.Point(pt,color,skin,Finish.Satin);
                }
                if(i>0)mesh.Band(start-sides,sides,s<0);
            }
            if(aspect!=Aspect.None)DetailRange(first,aspect==Aspect.Moon?Detail.Veil:
                aspect==Aspect.Storm?Detail.Blossom:SurfaceOf(aspect));
            Bud(Trait.MantleFins,first,Fit(Surface(mid,arc)));
        }
    }
}
