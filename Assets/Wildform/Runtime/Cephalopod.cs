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
            int pairs=genes[Modifier.ArmPairs];
            var art=new SurfaceArt(genes,Trait.ArmCrown);
            bool fitted=art.Family!=Aspect.None;
            if(fitted)ArmRosette(art,at,size,pairs);
            else
            {
                mesh.Oval(at,new Vector3(.318f,.318f,.184f)*size,Colors.Ink,head,Finish.Velvet);
                for(int i=0;i<2;i++)
                {
                    float direction=i==0?1:-1;
                    mesh.Tube(t=>at+new Vector3(0,direction*(.079f-.099f*t*t),-.309f*t)*size,
                        t=>new Vector2(.143f,.089f)*(size*Pow(1-t,.64f)),t=>Mix(Mouth,Bone,t*t*.562f),
                        _=>i==0?head:jaw,Finish.Enamel,16,14);
                }
            }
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
                float phase=pair*1.73f;
                Vector3 Path(float t)
                {
                    float curl=Sin(PI*t);
                    float spread=(club?.281f+.694f*t:.269f+.869f*t+.134f*Sin(t*PI*2));
                    float wave=club?.289f*Sin(t*PI*2.13f):.13f*Sin(PI*t*2.17f+pair*1.264f);
                    spread*=Lerp(1,genes.Scale(Modifier.ArmSpread),Ease(0,.73f,t));
                    wave*=Sqrt(genes.Scale(Modifier.ArmFlex));
                    var offset=size*(outward*spread+across*(wave*t+.106f*curl));
                    float reach=t;
                    if(fitted)
                    {
                        // Fit the joints along the sculpted arm itself.
                        var bend=ArmBend(art,t,phase);
                        offset+=size*(outward*bend.x+across*bend.y);
                        reach*=1+bend.z;
                    }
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
                    offset.z=(crowded?.09f:.156f)*size-length*reach+(club?0:.302f*Pow(t,6));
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
                if(fitted)
                {
                    // The two sucker rows become luminous inlays on the
                    // oral face, including on the flared catching clubs.
                    Color Pigment(float t,float a)
                    {
                        float u=Cos(a),v=s*Sin(a);
                        float edge=Pow(Abs(u),6);
                        float vein=Rounded(u/.16f);
                        float rows=Rounded((Abs(u)-.49f)/.19f)*Ease(.17f,.61f,v);
                        float ripple=.5f+.5f*Cos(Tau*(t*(club?14:10)+.17f*Sign(u)));
                        float cups=rows*ripple*ripple*(club?Ease(.73f,.85f,t):1);
                        float light=.12f+.48f*t+.086f*Cos(15*t+phase+3*u);
                        return art.Paint(light+.53f*cups+.38f*edge+.23f*vein);
                    }
                    Vector2 Profile(float t)
                    {
                        var section=TendrilSection(art,t,phase);
                        // Keep adjacent arms together around the beak.
                        float room=.54f+.46f*Ease(0,.26f,t);
                        return Radius(t)*Vector2.Lerp(Vector2.one,section,room);
                    }
                    bool crystal=art.Family==Aspect.Frost;
                    mesh.Tube(Path,Profile,t=>Pigment(t,0),Weight,Finish.Petal,80,
                        crystal?12:24,across,crystal?0:.08f*art.Strength,Pigment);
                    DetailRange(begin,TendrilMaterial(art),phase);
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

        // One pleated cup holds the arms together. Its folds turn into
        // the two moving jaws and pick up the same finish as the arms.
        void ArmRosette(SurfaceArt art,Vector3 at,float size,int pairs)
        {
            const int rings=24;
            int lobes=2*(pairs>=5?pairs-1:pairs);
            int sides=Max(48,lobes*10);
            int first=mesh.Count;
            var section=TendrilSection(art,.36f,0);
            for(int i=0;i<=rings;i++)
            {
                float theta=PI*i/rings;
                float r=Max(0,Sin(theta));
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float angle=Tau*j/sides;
                    float rib=.5f-.5f*Cos(lobes*angle);
                    float lip=r*(.33f+(.039f*section.x+.035f)*rib);
                    float z=-.18f*Cos(theta)-r*r*(.087f*rib+.065f*section.y);
                    var p=at+size*new Vector3(lip*Sin(angle),lip*Cos(angle),z);
                    mesh.Point(p,art.Paint(.09f+r*(.17f+.32f*rib)),head,Finish.Petal,
                        r*Sin(angle),r*Cos(angle),r);
                }
                if(i>0)mesh.Band(start-sides,sides,true);
                if(i==0 || i==rings)mesh.Pole(start,sides,i==0?Vector3.back:Vector3.forward);
            }
            DetailRange(first,TendrilMaterial(art));
            for(int i=0;i<2;i++)
            {
                int start=mesh.Count;
                float direction=i==0?1:-1;
                mesh.Tube(t=>at+size*new Vector3(0,direction*(.096f-.114f*t*t),-.36f*t),
                    t=>size*Pow(1-t,.63f)*Vector2.Scale(new Vector2(.104f,.087f),TendrilSection(art,t,0)),
                    t=>art.Paint(.3f+.68f*t),_=>i==0?head:jaw,Finish.Petal,32,16);
                DetailRange(start,TendrilMaterial(art));
            }
        }

        // Radial splay, sweep across the neighbouring fold, forward reach.
        // The reach is constant along an arm to keep the tip from doubling back.
        static Vector3 ArmBend(SurfaceArt art,float t,float phase)
        {
            float arc=Sin(PI*t),wave=Sin(8*t+phase);
            float wind=12*t+phase;
            float fold=Asin(Sin(wind));
            Vector3 family=art.Family switch {
                Aspect.Fire=>new(.32f*t*wave,.17f*t*Cos(wind),.06f),
                Aspect.Frost=>new(.21f*t,.12f*t*fold,.14f),
                Aspect.Bloom=>new(.41f*arc,-.39f*t*wave,-.11f),
                Aspect.Storm=>new(.26f*t*fold,.17f*t*Sin(wind),.04f),
                Aspect.Moon=>new(-.47f*arc,.39f*t,.09f),
                _=>new(.44f*t,.16f*arc,.12f)
            };
            Vector3 branch=art.Path switch {
                AspectBranch.Phoenix=>new(.63f*t*t-.22f*arc,.23f*t*wave,.18f),
                AspectBranch.Caldera=>new(-.28f*t,.14f*t*fold,-.18f),
                AspectBranch.Glacier=>new(.16f*arc,.11f*t,.29f),
                AspectBranch.Snowfall=>new(.34f*t*wave,.47f*arc,.04f),
                AspectBranch.Orchard=>new(.52f*arc-.31f*t,.24f*t*wave,-.19f),
                AspectBranch.Briar=>new(.29f*t*fold,-.47f*arc,-.07f),
                AspectBranch.Tempest=>new(.39f*t*Cos(wind),.39f*t*Sin(wind),.09f),
                AspectBranch.Lightning=>new(.32f*t*fold,.21f*t*Asin(Cos(wind)),.24f),
                AspectBranch.Aurora=>new(.58f*arc,.46f*t*wave,.21f),
                AspectBranch.Eclipse=>new(-.41f*t,.52f*arc,-.17f),
                AspectBranch.Daybreak=>new(.73f*t,-.26f*t,.04f),
                AspectBranch.Starfall=>new(-.33f*arc,.17f*t*Sin(wind),.4f),
                _=>family
            };
            return Vector3.Lerp(family,branch,art.Power)*(.37f+.63f*art.Strength);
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
                float power=Power(Trait.MantleFins);
                if(power>0)
                {
                    var wave=FinImpulse(Trait.MantleFins,t*5.13f);
                    float hard=genes.AspectBranchOf(Trait.MantleFins) is AspectBranch.Caldera or AspectBranch.Glacier?
                        genes.AspectBranchRank(Trait.MantleFins)/5f:0;
                    roll=roll*(1-.69f*hard)+power*motionScale*(8.6f*wave.z+2.4f*wave.x);
                    trail+=power*motionScale*4.1f*wave.y;
                }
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
            float angle=genes.CanFly?(HasLegs?-.102f:-.347f):HasLegs?.675f:.011f;
            float arc=s>0?angle:PI-angle;
            int first=mesh.Count;
            for(int j=0;j<FinRays;j++)
            {
                float z=Lerp(end-span,end,j/(FinRays-1f));
                finRays[index,j]=Joint("Fin ray "+index+"."+j,Fit(Surface(z,arc)),hip);
            }
            FinRoots[index]=finRays[index,FinRays/2];
            FinTips[index]=finRays[index,FinRays-1];
            if(Power(Trait.MantleFins)>0)
            {
                SculptMantle(s,rank,index,Fit,end,span,arc,fan);
                Bud(Trait.MantleFins,first,Fit(Surface(mid,arc)));
                return;
            }
            float mature=Ease(.2f,1,rank);
            int ribs=genes[Trait.MantleFins]+1;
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
                    float r=u;
                    r*=1+mature*(.114f*ripple+.149f*Cos(PI*2*t))*u;
                    bend+=mature*.187f*sine*u*u*Cos(t*2*PI*ribs);
                    var pt=Fit(edge+new Vector3(s*(reach*r-seam),bend+thick*Sin(a),(.303f+.068f*genes[Modifier.FinSweep])*sine*r));
                    if(fan>0)pt.z+=lobe*Ease(.08f,1,u);
                    var color=Mix(Colors.Base,Colors.Belly,.546f*Ease(.409f,.976f,u));
                    color=Mix(color,Colors.Accent,mature*Ease(.511f,.874f,u)*(.57f+.364f*ripple));
                    color=Mix(color,Colors.Ink,mature*Ease(.92f,.998f,u)*.781f);
                    var skin=u<.09f?new Skin(body,hip,Lerp(Backbone(z).T,1,Ease(.021f,.09f,u))):
                        u<.236f?new Skin(hip,root,Ease(.09f,.236f,u)):new Skin(root,tip,ray-id);
                    mesh.Point(pt,color,skin,Finish.Satin);
                }
                if(i>0)mesh.Band(start-sides,sides,s<0);
            }
            Bud(Trait.MantleFins,first,Fit(Surface(mid,arc)));
        }
    }
}
