using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A fan of flexible lepidotrichia. Each meridian is a radial cut
        // through one membrane. Ribs, smaller veins and the free edge are
        // sampled from the same curves and follow the same three joints.
        int[] veilKnuckles;

        void BuildVeiledFins()
        {
            const Trait part=Trait.VeiledFins;
            var art=new SurfaceArt(genes,part);
            int stage=genes[part];
            float growth=(stage-1)*.25f;
            float length=genes.Scale(Modifier.FinLength)*(.59f+1.35f*growth);
            float span=genes.Scale(Modifier.FinWidth)*(.71f+1.32f*growth);
            float socket=HasLegs ? ShoulderZ : Lerp(.157f,.044f,L(Trait.Sinuous));
            float arc=HasLegs ? Has(Trait.Shell)?.25f:.53f : .19f;
            // Follow the lowest rising section of an arched throat.
            // Its own vertebra carries the cuff through a nod.
            if(!HasLegs && Has(Trait.ArchNeck) && !genes.CanFly)
            {
                float rise=Ease(.35f,1.92f,headY-baseAxis.y);
                socket=Lerp(socket,Lerp(NeckBase,Occiput,.263f),rise);
            }
            // In a hybrid the flight shoulders own the high side of the
            // ribcage. Mount the fins farther forward and below the fold.
            if(genes.CanFly)
            {
                socket=Min(socket,.098f);
                arc=HasLegs?-.146f:-.29f;
            }
            var mount=Backbone(socket);
            int parent=mount.T>.5f?mount.B:mount.A;
            veilKnuckles=new int[2];
            for(int i=0;i<2;i++)
            {
                int side=i*2-1;
                var seat=Surface(socket,side>0?arc:PI-arc);
                if(Shaped)seat=Reshape(seat);
                // The animal faces -Z. Reverse the port/starboard frame
                // only once, here, leaving both controls positive for lift.
                float tilt=5*genes[side>0?Modifier.PortTilt:Modifier.StarboardTilt];
                if(genes.CanFly)tilt=-9+tilt*(tilt<0?.58f:.34f);
                else if(HasLegs)tilt=23+tilt*(tilt<0?.27f:.68f);
                bool kelp=art.Path==AspectBranch.Orchard;
                var cut=new VeilCut(kelp?new SurfaceArt(genes,part,true):art,seat,side,stage,length,span,tilt,HasLegs,genes.CanFly);
                int first=mesh.Count;
                int cuff=FinRoots[i]=Joint(FinBone+" root "+i,seat,parent,waveRoot:true);
                if(kelp)
                {
                    KelpVeil(cut,art.Power,seat,i,cuff,stage,length,span,tilt);
                    RecordBud(part,first,seat);
                    continue;
                }
                int knuckle=veilKnuckles[i]=Joint("Veil knuckle "+i,cut.Point(.44f,.34f),cuff);
                int tip=FinTips[i]=Joint(FinBone+" tip "+i,cut.Point(.5f,.66f),knuckle);
                Skin Bind(float d)=>d<.48f ? new Skin(cuff,knuckle,Ease(.09f,.48f,d)):
                    new Skin(knuckle,tip,Ease(.48f,.87f,d));

                float weight=Min(.115f,.025f*Sqrt(length*span));
                if(art.Strength==0)
                {
                    int start=mesh.Count;
                    mesh.Oval(seat,new Vector3(1.34f,1.7f,2.55f)*(.071f+weight),Colors.Ink,cuff,Finish.Enamel);
                    DetailRange(start,Detail.Side);
                }

                int bays=cut.Bays;
                const int flute=16, rows=28;
                int columns=flute*bays;
                float sway=.067f*Min(3.8f,Sqrt(length*span))*(HasLegs?.48f:1);
                Vector4 Phase(float u,float d)=>new(0,Min(d,1),u*bays,sway);
                // Wind the two faces independently. Keep the full span
                // coordinate on both sides even at deep clefts in the edge.
                for(int face=0;face<2;face++)
                {
                    int web=mesh.Count;
                    for(int j=0;j<=columns;j++)
                    {
                        float u=j/(float)columns;
                        float cutback=cut.Cleft(u);
                        int line=mesh.Count;
                        for(int k=0;k<=rows;k++)
                        {
                            float t=k/(float)rows;
                            float d=VeilCut.Reach(t,cutback);
                            mesh.Point(cut.Point(u,d),cut.Silk(Colors,u,t),Bind(d),
                                Finish.Membrane,u,t,d);
                        }
                        if(j>0)mesh.Band(line-rows-1,rows+1,(side>0)==(face==0),false);
                    }
                    SurfaceRange(web,Detail.TideFilm,v=>{
                        var uv=mesh.Parameters(v);
                        return Phase(uv.x,uv.w);
                    });
                }

                // A fine filament runs over the crown of each rib and
                // continues around the curl.
                const int sides=9, rings=35;
                for(int j=0;j<=bays;j++)
                {
                    float u=j/(float)bays;
                    float lip=1-cut.Cleft(u);
                    float reach=lip+cut.Shank(u);
                    float gauge=weight*(j==0||j==bays?1.21f:j%2==1?.81f:1);
                    int rib=mesh.Count;
                    Color Ridge(float t,float a)
                    {
                        var hue=cut.Rib(Colors,t,u);
                        float highlight=Pow(.5f+.5f*Cos(2*a+.83f*t),5);
                        return Mix(hue,Mix(Colors.Glow,art.Light,art.Strength),highlight*(.16f+.46f*t*t));
                    }
                    mesh.Tube(t=>cut.Point(u,t*reach),t=>Vector2.one*(gauge*(.026f+.974f*Pow(1-t,.82f))),
                        t=>cut.Rib(Colors,t,u),t=>Bind(t*reach),Finish.Enamel,rings,sides,Vector3.up,0,Ridge);
                    // End caps don't carry the source UVs of the ring.
                    SurfaceRange(rib,Detail.Side,v=>{
                        int k=v-rib;
                        float t=k<(rings+1)*sides?(k/sides)/(float)rings:v<mesh.Count-sides-1?1:0;
                        return Phase(u,t*reach);
                    });
                }
                // Fine veins branch off the stiffer spines into the cloth.
                // A soft edge cord traces the actual scallops between them.
                void Trace(float a,float b,float from,float to,float gauge,int steps)
                {
                    int edge=mesh.Count;
                    const int sections=5;
                    float U(float t)=>Lerp(a,b,t*(1.32f-.32f*t));
                    float D(float t)=>VeilCut.Reach(Lerp(from,to,t),cut.Cleft(U(t)));
                    mesh.Tube(t=>cut.Point(U(t),D(t)),
                        t=>Vector2.one*gauge*(from==1?1:1-.92f*t),
                        t=>from==1?Mix(cut.Rib(Colors,.86f,U(t)),art.Light,.27f*art.Strength):
                            Mix(cut.Rib(Colors,.49f,a),cut.Silk(Colors,U(t),to),t),
                        t=>Bind(D(t)),Finish.Petal,steps,sections);
                    SurfaceRange(edge,from==1?Detail.SideEdge:Detail.Side,v=>{
                        int k=v-edge;
                        float t=k<(steps+1)*sections?(k/sections)/(float)steps:v<mesh.Count-sections-1?1:0;
                        return Phase(U(t),D(t));
                    });
                }
                for(int j=0;j<bays;j++)
                {
                    float a=j/(float)bays;
                    float b=(j+1)/(float)bays;
                    Trace(a,b,1,1,.205f*weight,flute*2);
                    if(stage>=3 || art.Strength>=.4f)
                        Trace(a,Lerp(a,b,.39f),.27f,.917f,.31f*weight,18);
                    if(stage>=5 || art.Power>=.6f)
                        Trace(b,Lerp(a,b,.62f),.41f,.993f,.2f*weight,16);
                    // Narrow, staggered filaments grow across the pleat.
                    // Both ends stay on the moving sail at every stage.
                    if(art.Path==AspectBranch.Starfall)
                    {
                        float wake=art.Power;
                        float head=.34f+.23f*Sin(2.3f*j);
                        Trace(b,Lerp(b,a,.32f*wake),head,head+.39f*wake,.19f*weight*wake,14);
                        if(wake>.5f)
                            Trace(a,Lerp(a,b,.49f*wake),.13f,.78f+.09f*Cos(j),.14f*weight*wake,17);
                    }
                }
                RecordBud(part,first,seat);
            }
        }

        // The leaf paddle narrows into a free, recurved stipe. Two lateral
        // folds separate from the same cuff as the web ripens. Use the
        // original fan's three joints, seated along the new midrib.
        void KelpVeil(VeilCut fan,float power,Vector3 seat,int index,int cuff,int stage,float length,float span,float tilt)
        {
            int side=index*2-1;
            float age=(stage-1)*.25f;
            float curl=Ease(.36f,1,power)*(.37f+.63f*age);
            float opening=Ease(.03f,.74f,power);
            float width=Min(span*.48f,length*.49f)*(.63f+.24f*age);
            float bank=tilt*Deg2Rad;
            float sway=.081f*Min(3.8f,Sqrt(length*span))*(HasLegs?.48f:1);
            var outward=new Vector3(side*Cos(bank),Sin(bank),0);
            var up=new Vector3(-side*Sin(bank),Cos(bank),0);
            Vector3 Place(Vector3 v)=>seat+span*(outward*v.x+up*v.y)+Vector3.forward*(length*v.z);
            Vector3 root=new(-Min(.049f,.052f/span),0,0);
            Vector3 Primary(float t)
            {
                // A cupped leading half turns into a thinner hooked end.
                // The tip bends back over the crest as the folds deepen.
                var elbow=new Vector3(.78f+.082f*age,-.061f-.119f*age,.24f+.065f*age);
                var slope=new Vector3(.221f,.093f,.327f+.066f*age);
                var tip=new Vector3(1.14f-.144f*curl,.116f-.29f*curl,.9f+.214f*age);
                var point=t<.57f ?
                    Curve(root,new Vector3(.31f,-.01f,-.125f*age),elbow-slope,elbow,t/.57f):
                    Curve(elbow,elbow+.754f*slope,tip+new Vector3(-.065f+.138f*curl,
                        .037f+.206f*curl,-.31f+.4f*curl),tip,(t-.57f)/.43f);
                point.y+=.064f*curl*Sin(3*PI*t)*Sin(PI*t);
                return Place(point);
            }
            // Map the developing web back to the round Bloom paddle.
            // Narrow the final chord so both sides meet at the central ray.
            Vector3 Paddle(float t,float x)
            {
                float u=.5f+.485f*x*(1-Ease(.52f,1,t));
                return fan.Point(u,VeilCut.Reach(t,fan.Cleft(u)));
            }
            Vector3 JointAt(float t)=>Vector3.Lerp(Paddle(t,0),Primary(t),opening);
            int knuckle=veilKnuckles[index]=Joint("Veil knuckle "+index,JointAt(.34f),cuff);
            int tip=FinTips[index]=Joint(FinBone+" tip "+index,JointAt(.66f),knuckle);
            Skin Bind(float t)=>t<.48f?new Skin(cuff,knuckle,Ease(.09f,.48f,t)):
                new Skin(knuckle,tip,Ease(.48f,.87f,t));

            void Blade(System.Func<float,Vector3> axis,Vector3 across,float radius,float seed,float green,
                float reach,int rows,int sides,bool primary=false)
            {
                int first=KelpBlade(axis,t=>Bind(reach*t),across,radius,seed,power,green,rows,sides,ribs:false);
                int veins=first+(rows+1)*sides;
                var sap=Hex(0x54200c);
                var copper=Hex(0xa34611);
                for(int i=first;i<mesh.Count;i++)
                {
                    var uv=mesh.Parameters(i);
                    float t=uv.w,x=uv.x,e=Abs(x);
                    var v=mesh.Position(i);
                    // The membrane splits between lateral veins. Stagger
                    // the clefts on opposite margins, rolling the torn lip
                    // away from the neighbouring lobe on the way back out.
                    float station=t+(x<0?.067f:0)+.018f*Sin(seed+15*t);
                    float Tear(float a,float gap)=>Pow(Clamp01(1-Abs(station-a)/gap),1.36f);
                    float cut=.31f*Tear(.278f,.043f)+.47f*Tear(.433f,.053f)+
                        .23f*Tear(.509f,.027f)+.49f*Tear(.631f,.042f)+
                        .29f*Tear(.743f,.036f)+.4f*Tear(.794f,.028f);
                    float fold=Sin(33*station+seed)+.36f*Sin(73*t+1.6f*seed);
                    float roll=curl*Ease(.098f,.31f,t)*Ease(.958f,.77f,t);
                    if(e>.01f && roll>0)
                    {
                        var center=axis(t);
                        var normal=Vector3.Cross(axis(t+.002f)-axis(t-.002f),v-center).normalized*Sign(x);
                        float inset=cut+(x<0?.09f:0)*Ease(.6f,.36f,t);
                        v=Vector3.Lerp(v,center,roll*inset*Pow(e,1.24f));
                        v+=normal*(radius*roll*e*e*(.106f*fold-.25f*cut));
                    }
                    float light=Ease(.11f,.38f,t)*Ease(.88f,.54f,t)*Ease(.92f,.32f,e);
                    mesh.Tint(i,Hex(0xffbc14),.34f*light*power);
                    mesh.Tint(i,Hex(0xffdf77),cut*Ease(.72f,1,e)*power);
                    if(primary && opening<1)
                    {
                        v=Vector3.Lerp(Paddle(t,uv.x),v,opening);
                        mesh.Tint(i,fan.Silk(Colors,.5f+.49f*uv.x,t),1-opening);
                    }
                    // Keep the rolled edges outside the flanks at steep
                    // banks. Walking hosts lift their trailing margins.
                    var d=v-seat;
                    d.x=side*Max(side*d.x,span*(genes.CanFly?.52f:.27f)*t*reach-.059f*(1-t));
                    if(genes.CanFly)d.y=Min(d.y,span*t*reach*(.38f*t-.11f));
                    if(HasLegs)d.y=Max(d.y,(genes.CanFly?-.34f*Min(.82f,seat.y):.087f*span)*t*reach);
                    mesh.SetPosition(i,seat+d);
                }
                // Sample both rolled faces to keep the finer forks in the
                // membrane even where the trailing edge turns back on itself.
                Vector3 Web(float t,float x,int face)
                {
                    float chord=Acos(x)*sides/(2*PI);
                    if(face<0)chord=sides-chord;
                    int j=(int)chord,k=first+(int)(t*rows)*sides+j;
                    return Vector3.Lerp(Vector3.Lerp(mesh.Position(k),mesh.Position(k+1),chord-j),
                        Vector3.Lerp(mesh.Position(k+sides),mesh.Position(k+sides+1),chord-j),Repeat(t*rows,1));
                }
                void Branch(int face,float t0,float t1,float x0,float x1,float gauge)
                {
                    const int steps=26;
                    for(int k=0;k<=steps;k++)
                    {
                        float d=k/(float)steps,t=Lerp(t0,t1,d);
                        float u=Lerp(x0,x1,d*(.52f+.48f*d));
                        float r=gauge*(1-.95f*d);
                        var n=(Web(t,u,face)-Web(t,u,-face)).normalized;
                        int start=mesh.Count;
                        for(int j=0;j<5;j++)
                        {
                            float a=j*2*PI/5,x=u+r*Cos(a);
                            var point=Web(t,x,face)+n*(.63f*radius*r*(.59f+Sin(a)));
                            mesh.Point(point,Mix(sap,copper,d),Bind(reach*t),Finish.Petal,x,face,t);
                        }
                        if(k>0)mesh.Band(start-5,5);
                    }
                }
                if(primary && power>.4f)
                    for(int face=-1;face<=1;face+=2)
                    for(int j=0;j<stage+1;j++)
                    {
                        float from=.093f+.098f*j+.023f*Sin(2.74f*j);
                        float end=from+.252f+.029f*Cos(j);
                        float edge=j%2==0?-.93f:.93f;
                        Branch(face,from,end,0,edge,.023f*power);
                        Branch(face,Lerp(from,end,.61f),end+.044f,.496f*edge,.681f*edge,.013f*power);
                    }
                // The raised veins and translucent membrane must ripple at
                // the same rate. Share both stroke weight and lateral phase.
                Vector4 Flow(int v)
                {
                    var uv=mesh.Parameters(v);
                    return new Vector4(0,uv.w*reach,seed+.72f*uv.x,sway);
                }
                SurfaceRange(first,Detail.TideFilm,Flow);
                SurfaceRange(veins,Detail.Side,Flow);
            }
            Blade(Primary,Vector3.forward+up*.28f-outward*.28f,width,1.93f,0,1,108,48,true);
            if(stage>=2 && power>.2f)
            {
                float open=Ease(.21f,.85f,power)*(.61f+.39f*age);
                Vector3 Leading(float t)=>Place(Vector3.Lerp(root,
                    Curve(root,new Vector3(.32f,-.036f,-.049f),new Vector3(.68f,.123f,-.42f),
                        new Vector3(.99f,.109f-.26f*curl,-.17f+.19f*age),t),open));
                Blade(Leading,Vector3.forward-up*.44f,width*.39f*open,4.31f,.12f,.85f*open,44,24);
            }
            if(stage>=3 && power>.4f)
            {
                float open=Ease(.41f,.96f,power)*(.59f+.41f*age);
                Vector3 Trailing(float t)=>Place(Vector3.Lerp(root,
                    Curve(root,new Vector3(.27f,.029f,.21f),new Vector3(.35f,-.24f,.69f),
                        new Vector3(.68f,.029f+.18f*curl,.87f+.12f*age),t),open));
                Blade(Trailing,outward+up*.56f,width*.45f*open,6.4f,.07f,.87f*open,48,28);
            }
        }

        void AnimateVeiledFins(float glide)
        {
            const Trait part=Trait.VeiledFins;
            float strength=Power(part);
            float flow=Max(walk,glide);
            float amplitude=Lerp(2.7f,7.1f,flow)*(HasLegs?.41f:1);
            float path=genes.AspectBranchRank(part)/(float)AspectBranches.MaxRank;
            float flame=genes.AspectOf(part)==Aspect.Fire?strength*(1-path):0;
            float silk=genes.AspectBranchOf(part)==AspectBranch.Starfall?path:0;
            // Delay each wake downstream. The forearm leads the wrist
            // through a bank, then the lip turns over on the recovery.
            for(int j=0;j<3;j++)
            {
                float lag=j*.94f;
                float wave=Tau*motion.fin-lag;
                var impulse=FinImpulse(part,lag)*strength;
                // A broad sheet trails its shoulder by a half beat.
                // Bursts of heat run down the free edge much faster.
                if(silk>0)
                {
                    float swell=1.18f*age-1.31f*lag;
                    impulse=Vector3.Lerp(impulse,
                        new Vector3(.42f*Cos(swell),-.36f*Sin(swell),.68f*Sin(swell-.84f)),silk);
                }
                if(flame>0)
                {
                    float pulse=age*6.7f-1.39f*lag+.74f*Sin(3.1f*age);
                    impulse.z+=j*flame*(.5f*Sin(pulse)+.19f*Sin(1.8f*pulse));
                    impulse.x-=j*flame*.36f*Cos(pulse);
                }
                float beat=Sin(wave)*(.73f+.15f*j);
                float pitch=.38f*Cos(wave)+.51f*impulse.x;
                float yaw=-.26f*Sin(wave+.94f)+.55f*impulse.y;
                float bank=beat+.61f*impulse.z;
                for(int i=0;i<2;i++)
                {
                    int s=i*2-1;
                    int joint=j==0?FinRoots[i]:j==1?veilKnuckles[i]:FinTips[i];
                    float roll=.14f*Cos(age*1.17f-lag);
                    bones[joint].localRotation=Quaternion.Euler(pitch*amplitude,s*yaw*amplitude,
                        (s*bank+roll)*amplitude);
                }
            }
        }

        // In pattern space +X is outboard, +Y cups the cloth and +Z
        // trails aft. Cut the lobes here, before banking either fin.
        readonly struct VeilCut
        {
            readonly SurfaceArt art;
            readonly Vector3 hinge;
            readonly float length,span,age,tilt;
            readonly int side;
            readonly bool land,winged;
            public readonly int Bays;

            public VeilCut(SurfaceArt art,Vector3 seat,int side,int stage,
                float length,float span,float degrees,bool land,bool winged)
            {
                this.art=art;
                hinge=seat;
                this.side=side;
                this.length=length;
                this.span=span;
                tilt=degrees*Deg2Rad;
                age=(stage-1)*.25f;
                this.land=land;
                this.winged=winged;
                // The rays diverge from the same cuff. A new ray divides
                // one panel rather than attaching an extra leaf to its tip.
                int extra=art.Path switch {
                    AspectBranch.Snowfall=>4,
                    AspectBranch.Daybreak or AspectBranch.Lightning=>3,
                    AspectBranch.Aurora or AspectBranch.Phoenix=>2,
                    AspectBranch.Glacier=>-1,
                    _=>0
                };
                Bays=Max(2,stage+1+RoundToInt(extra*art.Power));
            }

            public static float Reach(float t,float depth)=>t*(1-depth)/(1-depth*(1-t));
            public float Cleft(float u)
            {
                float slot=u*Bays;
                float gap=Abs(Sin(PI*slot));
                float tooth=2*Abs(Repeat(slot+.5f,1)-.5f);
                float notch=.5f-.5f*Cos(8*PI*slot);
                float tip=Pow(gap,.53f);
                float shape=art.Family switch {
                    // Each lick tapers to one ray, with a smaller tongue
                    // breaking away into the trough just behind it.
                    Aspect.Fire=>Pow(gap,.76f)*(.21f+.25f*art.Strength+.066f*Sin(17*u))
                        *(1-.39f*Ease(.25f,.94f,art.Strength)*Pow(.5f-.5f*Sin(2*Tau*slot),4)),
                    Aspect.Frost=>.275f*tooth,
                    Aspect.Bloom=>.143f*gap*gap+.024f*notch,
                    Aspect.Storm=>.17f*gap+.093f*tooth*Sin(PI*slot),
                    Aspect.Moon=>.214f*tip,
                    Aspect.Sun=>.161f*tooth+.063f*notch,
                    _=>0
                };
                float native=(.032f+.071f*age)*tip;
                float depth=Lerp(native,shape,art.Strength);
                float rolled=Pow(gap,4);
                float target=art.Path switch {
                    AspectBranch.Phoenix=>.47f*gap*gap+.047f*notch,
                    AspectBranch.Caldera=>.044f*tooth+.13f*Ease(.69f,.83f,tooth),
                    AspectBranch.Glacier=>.34f*Ease(.7f,.76f,tooth)+.076f*tooth,
                    AspectBranch.Snowfall=>.29f*rolled+.063f*notch,
                    AspectBranch.Briar=>.46f*tip+.074f*notch,
                    AspectBranch.Tempest=>.083f*gap*gap,
                    AspectBranch.Lightning=>.541f*tooth,
                    AspectBranch.Aurora=>.156f*gap*gap,
                    AspectBranch.Eclipse=>.702f*gap*gap,
                    AspectBranch.Daybreak=>.385f*tip,
                    AspectBranch.Starfall=>tip*(.164f+.046f*Cos(Tau*u))+.008f*notch,
                    _=>depth
                };
                return Lerp(depth,target,art.Power);
            }

            // At full bloom the hooks overshoot the margin, then turn
            // back towards the web. Frozen cuts end in a chisel instead.
            public float Shank(float u)
            {
                float tip=art.Family switch {
                    Aspect.Fire=>.012f,Aspect.Frost=>.016f,
                    Aspect.Storm=>.103f,Aspect.Moon=>.076f,Aspect.Bloom=>.046f,
                    _=>.095f
                };
                var blade=art.Path switch {
                    AspectBranch.Briar or AspectBranch.Eclipse=>.187f,
                    AspectBranch.Starfall=>.071f+.026f*Cos(19*u),
                    AspectBranch.Phoenix=>.147f,
                    AspectBranch.Daybreak or AspectBranch.Lightning=>.08f,
                    _=>.021f
                };
                return Lerp(Lerp(.01f+.083f*age,tip,art.Strength),blade,art.Power);
            }

            public Vector3 Point(float u,float d)
            {
                float t=Min(1,d);
                float a=u*PI;
                float arch=Sin(a),turn=Cos(a),rim=Cos(2*a*Bays);
                float flare=t*t;
                float mature=art.Grow(t);
                // The forward ray opens out in a downward bank. When it
                // rises it sweeps aft to leave the animal's head clear.
                float bankLift=Sin(tilt);
                float leading=-.275f+.59f*bankLift;
                // A lowered sail casts its leading ray forward. Raised
                // sails spill aft around the third and fourth rays and
                // curl back to the shoulder at the free lower corner.
                float lift=Ease(.02f,.54f,bankLift);
                float copperLead=-.45f+.8f*bankLift;
                float taper=.14f*Cos(2*a+.79f);
                var shape=new Vector3(
                    .81f+.22f*arch-taper-.19f*u*age,
                    .063f*arch-.21f*age*u,
                    Lerp(leading*.59f,.74f+.67f*age,u));
                float curve=.32f*age*Sin(PI*t);
                var baseCut=art.Family switch {
                    // The longest tongue leans aft above the shorter ones.
                    // Its root stays low and broad as the tips draw upward.
                    Aspect.Fire=>new Vector3(.58f+.44f*arch+.11f*Cos(Bays*a)-.22f*u,
                        .17f+.69f*Sin(a+.47f)+.16f*Cos(Bays*a)+.12f*Sin(11*u),
                        Lerp(leading*.56f,1.46f,u)+.29f*arch),
                    // A taut, angled V with alternating long and short ribs.
                    Aspect.Frost=>new Vector3(.56f+.8f*(1-Abs(2*u-.83f))+.104f*Cos(a*Bays),
                        .273f*arch-.12f*u,Lerp(leading-.2f,1.077f,u)),
                    // The cupped, rounded paddle of a floating leaf.
                    Aspect.Bloom=>new Vector3(.32f+.79f*arch,.29f-.33f*arch,Lerp(leading-.46f,1.12f,.5f-.5f*turn)),
                    // Compression on the leading edge, a wave breaking aft.
                    Aspect.Storm=>new Vector3(.61f+.37f*Sin(a*2+.24f)+.26f*u,.37f*Sin(2*a-.39f),
                        Lerp(leading+.19f,1.91f,u)+.074f*Sin(3*a)),
                    // The two horns of a crescent draw out the thin middle.
                    Aspect.Moon=>new Vector3(1.22f-.72f*arch,.26f*turn-.18f*arch,
                        Lerp(leading-.35f,1.656f,u)-.21f*arch),
                    Aspect.Sun=>new Vector3(.58f+.6f*arch+.16f*Cos(Bays*a),.42f*arch+.13f*turn,
                        Lerp(leading-.47f,1.42f,u)),
                    _=>shape
                };
                shape=Vector3.Lerp(shape,baseCut,mature);
                float path=art.At(t);
                float ray=Cos(a*Bays);
                float wave=Sin(5*a-.57f);
                var branch=art.Path switch {
                    // The same web burns open into soft, swept vanes or
                    // stiffens into a broad basalt shelf with squared clefts.
                    AspectBranch.Phoenix=>new Vector3(.42f+.49f*arch+.19f*wave+.23f*u,
                        .35f*Sin(2*a-.8f)+.2f,Lerp(leading+.3f,2.12f,u)+.18f*arch),
                    AspectBranch.Caldera=>new Vector3(.893f+.142f*ray+.14f*arch,-.326f+.19f*arch,
                        Lerp(leading-.21f,1.06f,u)),
                    AspectBranch.Glacier=>new Vector3(.39f+.96f*u+.13f*ray,.58f*u+.18f*arch,
                        Lerp(leading-.36f,.98f,u)),
                    AspectBranch.Snowfall=>new Vector3(.412f+.285f*arch+.08f*wave,-.526f-.315f*u,
                        Lerp(leading-.21f,1.45f,u)+.13f*ray),
                    AspectBranch.Briar=>new Vector3(.67f+.197f*ray+.231f*wave,-.23f-.32f*turn,
                        Lerp(leading,1.81f,u)),
                    AspectBranch.Tempest=>new Vector3(.768f+.29f*Sin(2*a+.84f),.15f+.58f*Sin(2*a-.93f),
                        Lerp(leading+.39f,1.244f,u)+.19f*arch),
                    AspectBranch.Lightning=>new Vector3(.58f+.68f*(1-u)+.27f*ray,.155f*ray+.15f*turn,
                        Lerp(leading-.18f,1.52f,u)+.11f*ray),
                    AspectBranch.Aurora=>new Vector3(.397f+.239f*arch+.176f*Sin(3*a),
                        .37f*Sin(3*a)+.109f*wave,Lerp(leading+.56f,2.25f,u)),
                    AspectBranch.Eclipse=>new Vector3(.87f+.32f*Sin(2*a)+.155f*wave,
                        -.29f-.562f*arch,Lerp(leading-.48f,1.34f,u)),
                    AspectBranch.Daybreak=>new Vector3(.46f+.76f*arch+.25f*ray,
                        .576f+.39f*arch,Lerp(leading-.11f,1.36f,u)),
                    // Copper silk fans out under a lifted leading ray,
                    // then falls back in one long scalloped train.
                    AspectBranch.Starfall=>new Vector3(.8f+.27f*Sin(a-.35f)-.085f*u+.046f*Cos(15*u)-.33f*lift*u*u,
                        .066f*Cos(2*a-.5f)-.31f*u-.27f*u*u*u*u-.071f+lift*(.112f-.25f*u*u*u),
                        Lerp(copperLead,1.77f,u)+lift*(.85f*Sin(a*.95f)-u*u*u*.71f)),
                    _=>shape
                };
                shape=Vector3.Lerp(shape,branch,path);
                // Billowing, compression and curl move the interior of a
                // panel as well as its edge. The tip is free to turn back.
                float hingeArc=Sin(PI*t);
                float tension=art.Family switch {
                    Aspect.Frost=>.14f, Aspect.Storm=>1.47f, Aspect.Bloom=>.64f,
                    Aspect.Moon=>1.38f,_=>1
                };
                float fold=art.Path switch {
                    AspectBranch.Glacier or AspectBranch.Caldera=>.086f,
                    AspectBranch.Tempest=>2.26f,
                    AspectBranch.Aurora=>1.98f,
                    AspectBranch.Eclipse=>1.49f,
                    _=>tension
                };
                float slack=Lerp(1,Lerp(tension,fold,path),mature);
                float billow=slack*hingeArc;
                shape.x+=billow*(.14f*Sin(2*a+3*t)-.079f*turn);
                shape.y+=billow*(.18f*turn-.189f*arch+.161f*Cos(2*a+4*t));
                shape.z+=billow*curve*(-turn+.43f*Sin(2*a+2*t));
                shape.y+=(.037f+.044f*age)*(.47f+.53f*t)*rim;
                if(art.Path==AspectBranch.Lightning)
                    shape.z+=path*.13f*(1-Abs(2*PingPong(4*t,1)-1));
                if(art.Path==AspectBranch.Briar || art.Path==AspectBranch.Eclipse)
                    shape.x+=path*(.29f*hingeArc-.18f*flare);
                if(art.Path==AspectBranch.Tempest || art.Path==AspectBranch.Aurora)
                    shape.y+=path*.34f*Sin(7*t+3*a)*hingeArc;

                if(art.Family==Aspect.Fire)
                {
                    float heat=mature*(1-path)*Ease(.14f,.88f,t);
                    float flick=9.7f*t+3.1f*u+.68f*Sin(8*u);
                    shape.x+=heat*.105f*Sin(flick);
                    shape.y+=heat*(.14f*Cos(flick)-.18f*hingeArc);
                    shape.z+=heat*(.19f*flare+.087f*Sin(flick-.8f));
                }
                float silk=art.Path==AspectBranch.Starfall?path:0;
                shape.y+=silk*hingeArc*(.24f*lift-.23f*Cos(8*u+.72f));
                shape.z+=silk*hingeArc*(.14f*turn-.13f*Sin(8*t+2*a));
                float free=Max(0,d-1);
                float bend=free/Max(.001f,Shank(u));
                float bank=tilt-.21f*u*t*age;
                float sweep=Lerp(leading,.67f,u);
                var local=shape*d;
                local.x+=free*(.28f-.8f*bend*bend);
                local.y-=free*(.39f+.97f*bend+silk*lift*bend);
                local.z+=free*(sweep-.56f*bend*bend+silk*(lift-.21f));
                float x=span*(local.x*Cos(bank)-local.y*Sin(bank));
                float y=span*(local.x*Sin(bank)+local.y*Cos(bank));
                float z=length*local.z;
                // Keep a little abduction even at a vertical setting.
                // Long fins on walkers carry their free edge above the feet.
                x=Max(.18f*d*span,x);
                if(winged)
                {
                    // A planing fin emerges outside the folded primaries
                    // before its trailing edge is allowed to fan out.
                    x=Max(x,.68f*span*t);
                    z-=.33f*d*length*(1-u);
                    y=Min(y,.38f*span*t*t-.11f*span*t);
                    if(land)y=Max(y,-.37f*Min(.87f,hinge.y)*t);
                }
                else if(land)y=Max(y,.11f*span*d);
                z+=.126f*(u-.5f)*(1-t);
                // The infused web and all of its ribs share a narrow seam
                // just beneath the skin instead of sitting on an oval cuff.
                if(art.Strength>0)x-=Min(.081f,.119f*span)*(1-Ease(0,.178f,t));
                return hinge+new Vector3(side*x,y,z);
            }

            public Color Rib(Palette coat,float t,float u)
            {
                var natural=Mix(coat.Ink,Mix(coat.Glow,coat.Base,.4f),t*t);
                var hue=art.Paint(.022f+.16f*t+.67f*Ease(.69f,1,t));
                if(art.Family==Aspect.Fire)
                {
                    var core=Mix(Hex(0xff700e),Hex(0xfff5aa),Ease(.09f,.39f,t));
                    core=Mix(core,Hex(0xff4921),Ease(.65f+.085f*Cos(17*u),1,t));
                    hue=Mix(core,hue,art.Power);
                }
                if(art.Path==AspectBranch.Starfall)
                {
                    var copper=Mix(Hex(0x151832),Hex(0x6f1e35),.13f+.42f*t);
                    hue=Mix(hue,Mix(copper,Hex(0xffbe73),Ease(.72f,1,t)),art.At(t));
                }
                if(art.Path==AspectBranch.Aurora)
                    hue=Mix(hue,art.Tip,art.Power*.44f);
                if(art.Path==AspectBranch.Lightning || art.Path==AspectBranch.Caldera)
                    hue=Mix(hue,art.Light,art.Power*(.7f+.19f*Cos(u*Tau)));
                return Mix(natural,hue,art.Grow(t));
            }

            public Color Silk(Palette coat,float u,float t)
            {
                float r=u*Bays;
                float flute=Abs(Sin(PI*r));
                float grain=.5f+.5f*Sin(13*r+1.2f*Cos(14*t)+t*4);
                float wave=.5f+.5f*Sin(5*t+9*r+.79f*Sin(21*t+6*r));
                float hem=Ease(.85f,1,t);
                float light=flute*(.41f+.35f*grain+.24f*wave);
                var plain=Mix(coat.Ink,coat.Accent,.44f*t+.26f*light+.2f*hem);
                plain=Mix(plain,coat.Belly,.61f*t*light+.18f*hem);
                float fire=Clamp01(.56f*t+.39f*light+.18f*hem-.143f*(1-t));
                float frost=.067f+.44f*t+.16f*flute+.21f*Round(3*grain)/3;
                float vein=.5f+.5f*Cos(26*t-4*flute);
                float gleam=.141f+.48f*t+.29f*light;
                float shade=art.Family switch {
                    Aspect.Frost=>frost,Aspect.Storm=>.49f*wave+.23f*grain+.177f*hem,
                    Aspect.Bloom=>.48f*t+.22f*vein+.17f*flute,Aspect.Sun=>.46f*t+.44f*light,
                    Aspect.Moon=>.41f*t+.37f*wave+.21f*hem,_=>fire
                };
                float mature=art.Path switch {
                    AspectBranch.Phoenix=>.56f*fire+.44f*grain+.11f*hem,
                    AspectBranch.Caldera=>.06f+.12f*grain+.63f*Ease(.48f,.1f,flute)+.21f*hem,
                    AspectBranch.Briar=>.08f+.24f*vein+.21f*hem,
                    AspectBranch.Tempest=>.33f+.46f*wave+.14f*flute,
                    AspectBranch.Lightning=>.23f*grain+.58f*Ease(.45f,.1f,flute),
                    AspectBranch.Glacier=>frost+.14f*hem,
                    AspectBranch.Snowfall=>.39f+.56f*gleam,
                    AspectBranch.Aurora=>.27f+.43f*wave+.21f*light,
                    AspectBranch.Eclipse=>.048f+.09f*wave+.54f*Ease(.45f,.1f,flute)+.42f*hem,
                    AspectBranch.Daybreak=>.31f+.61f*gleam,
                    _=>shade
                };
                var pigment=art.Paint(Lerp(shade,mature,art.At(t)));
                if(art.Family==Aspect.Fire)
                {
                    // A white heart forms on each rib. Its torn outline
                    // extends further into the red mantle as the flame grows.
                    float streak=.63f+.18f*wave+.09f*grain-.34f*flute;
                    float core=Ease(.12f,.34f,t)*Ease(streak+.13f,streak-.1f,t);
                    float heat=Clamp01(.13f+.32f*(1-flute)+.54f*core+.13f*wave-.19f*hem);
                    var ember=Mix(Hex(0x9c091a),Hex(0xff3a0d),Ease(0,.31f,heat));
                    ember=Mix(ember,Hex(0xff9913),Ease(.25f,.63f,heat));
                    ember=Mix(ember,Hex(0xfff298),Ease(.63f,.96f,heat));
                    pigment=Mix(ember,pigment,art.Power);
                }
                if(art.Path==AspectBranch.Starfall)
                {
                    var silk=fire<.43f?Mix(Hex(0x311832),Hex(0xc7362b),fire/.43f):
                        fire<.77f?Mix(Hex(0xc7362b),Hex(0xff903d),(fire-.43f)/.34f):
                        Mix(Hex(0xff903d),Hex(0xffde8d),(fire-.77f)/.23f);
                    silk=Mix(silk,art.Ink,.54f*Ease(.38f,.04f,t));
                    pigment=Mix(pigment,silk,art.At(t));
                }
                return Mix(plain,pigment,art.Grow(t));
            }
        }
    }
}
