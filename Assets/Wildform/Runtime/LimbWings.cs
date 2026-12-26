using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly int[] wingTips=new int[2];
        readonly int[] hindwingTips=new int[2];

        float ShoulderZ => .131f+stretch*(Has(Trait.BladeFins)?.082f:.26f)+(Has(Trait.FanEars)?.244f:0)+(Has(Trait.Mane) && !neckType.HasValue?.17f:0);

        bool TurtleFins=>genes[Modifier.ShellProfile]==1 && !HasLegs && !Has(Branch.Rorqual) &&
            genes.AspectRank(Trait.BladeFins)==0;

        // Each design starts on the same lateral arc. The leading edge is kept
        // behind the widest sweep of the outer ears, including the folded pose.
        void Flanks(bool fitted=false)
        {
            var part=genes.Equipped(Slot.Sides);
            if(!part.HasValue)return;
            float rank=part==Trait.MothWings?wingMaturity:L(part.Value);
            if(part==Trait.MantleFins)
            {
                for(int i=0;i<2;i++) MantleFin(i*2-1,rank,i,fitted);
                return;
            }
            float angle=Has(Trait.Shell) || Has(Trait.Mane) ? .168f :
                Has(Trait.BladeFins) && !HasLegs ? -.327f : Has(Trait.GillFrills) ? .124f : .306f;
            if(part==Trait.BladeFins && TurtleFins)angle=-.351f;
            if(part==Trait.Fins && !HasLegs)
                angle=Lerp(angle,-.142f,Max(L(Trait.PuffBody),L(Trait.DiscBody)));
            if(Has(Trait.BladeFins) && Has(Trait.Haunches) && !Has(Trait.Shell))
                angle=Max(angle,.522f);
            bool scaled=Has(Branch.MosaicWings);
            float mount=part==Trait.MothWings && Has(Trait.Segmented)?.289f:ShoulderZ;
            if(scaled)angle=Has(Trait.Shell)?.377f:.596f;
            // Carry the roots behind a knuckle walker's deltoids and above
            // the first sweep of the arm web. Lobes unfold in local space.
            if(Has(Branch.KnuckleWalk))
            {
                float ape=L(Branch.KnuckleWalk);
                mount=Lerp(mount,Max(mount,Min(rump-.058f,1.046f)),ape);
                angle=Lerp(angle,1.023f,ape);
            }
            if(part==Trait.MothWings)
                angle=Lerp(angle,.825f,stance*mantleRank);
            if(part==Trait.BladeFins && Has(Branch.Rorqual))
            {
                float whale=L(Branch.Rorqual);
                mount=Max(mount,Lerp(mount,Clamp(.16f*rear,.46f,1.38f),whale));
                if(!HasLegs && !Has(Trait.Shell))angle=Lerp(angle,-.363f,whale);
                mount=Slide(mount,Modifier.FinPosition);
                for(int i=0;i<2;i++)
                {
                    WhaleFlipper(i,mount,angle,rank,whale);
                    Finlets(i*2-1,rank,mount,true);
                }
                return;
            }
            mount=Slide(mount,part==Trait.MothWings?Modifier.WingPosition:Modifier.FinPosition);
            for(int i=0;i<2;i++)
            {
                int s=i==0?-1:1;
                var p=Surface(mount,s>0?angle:PI-angle);
                // On a curved spine only the socket follows the resting bend.
                // Warping an entire lower lobe could put its tip across the
                // centerline and roll it into the floor during takeoff.
                if(fitted)p=Reshape(p);
                float size=fitted?1-.293f*L(Trait.Sinuous):1;
                int first=mesh.Count;
                int joint=wings[i]=Joint("Wing root "+i,p,body,waveRoot:part!=Trait.MothWings);
                int tip=wingTips[i]=Joint("Wing tip "+i,p+new Vector3(s*.55f,.295f,.27f)*((.43f+.6f*rank)*size),joint);
                switch(part.Value)
                {
                    case Trait.MothWings:
                        if(scaled) VeinedWings(p,s,joint,tip,size);
                        else PetalWings(p,s,rank,joint,tip,size);
                        ExtendWing(i,first);
                        break;
                    case Trait.Fins: FanFin(p,s,rank,joint,tip); break;
                    case Trait.BladeFins: BladeFin(p,s,rank,joint,tip); break;
                    case Trait.GillFrills: Frills(p,s,rank,joint,tip); break;
                }
                Bud(part.Value,first,p);
                if(part==Trait.BladeFins)Finlets(s,rank,mount,fitted);
            }
        }

        // Sheet patches are generated on both faces so the underside has its
        // own lighting. Ribs run along the side seams and curved outer edges.
        void Sheet(Func<float,float,Vector3> profile,Func<float,float,Color> color,Func<float,float,Skin> skin,
            int across,int outward,Finish finish=Finish.Satin,bool design=false)
        {
            for(int side=0;side<2;side++)
            for(int j=0;j<=across;j++)
            {
                float u=j/(float)across;
                int first=mesh.Count;
                for(int k=0;k<=outward;k++)
                {
                    float t=k/(float)outward;
                    mesh.Point(profile(u,t),color(u,t),skin(u,t),finish,u,t,design?t:0);
                }
                if(j>0)mesh.Band(first-outward-1,outward+1,side==1,false);
            }
        }

        void PetalWings(Vector3 p,int s,float rank,int joint,int foretip,float size)
        {
            float span=(.48f+.682f*rank)*size;
            float mature=wingDisplay;
            float eyes=L(Branch.EyedWings);
            Color edge=Mix(Colors.Ink,Hex(0x211635),.276f);
            Color pearl=Mix(Colors.Glow,Hex(0xfff9ee),.65f);
            // Each lobe folds independently at rest. Identical pivots let
            // them beat as one surface when the animal takes flight.
            int i=s<0?0:1;
            int hindtip=hindwingTips[i]=Joint("Hindwing tip "+i,pivots[foretip],joint);
            for(int k=0;k<2;k++)
            {
                bool low=k==1;
                int tip=low?hindtip:foretip;
                Vector3 Lobe(float u,float t)
                {
                    float a=(u-.5f)*PI;
                    float radius=(.941f+.064f*Cos(PI*8*u))*t;
                    float x=low?.829f+.613f*Cos(a):.958f+.74f*Cos(a);
                    // Lift the lower lobes clear of the lateral sweep of multiple limbs.
                    float bottom=HasLegs?.154f+.406f*Sin(a):Max(-.148f+.657f*Sin(a),-.689f*p.y/span+.147f*Sin(a));
                    float y=low?bottom:1.064f+.902f*Sin(a);
                    float z=low?.943f-.244f*Sin(a):.438f+.216f*Sin(a);
                    // Draw one long petal out of the forewing. Only the outer
                    // fan opens up, leaving the hinge and rear edge in place.
                    float crest=Exp(-Pow((u-(low?.5f:.75f))/(low?.17f:.108f),2));
                    float flare=mature*t*t*(crest*(low?.062f:.163f)-.042f*Sin(4*PI*u)*Sin(4*PI*u));
                    x*=1+flare;
                    y+=low?.086f*mature*t*t:y*flare;
                    var v=new Vector3(s*(-.064f+radius*x),radius*y,radius*z+.11f*Sin(PI*t)+(low?.073f:0));
                    return p+LobeProfile(v,s,low,u,t,false)*span;
                }
                Color Marking(float u,float t)
                {
                    float eye=new Vector2((u-(low?.62f:.72f))*1.49f,(t-.667f)*1.35f).magnitude;
                    Color field=Mix(Colors.Accent,Colors.Glow,.24f+.426f*Sin(4*t-2*u));
                    eye=eyes>0?eye/(.4f+.68f*eyes):2;
                    // Each cell carries a pale crescent under a dark border.
                    // Keep the central eyespots clear of the extra markings.
                    float cell=Abs(Sin(8*PI*u));
                    float arc=.756f+.083f*cell+.033f*Sin(PI*3*u);
                    float band=1-Ease(.016f,.061f,Abs(t-arc));
                    field=Mix(field,pearl,mature*band*cell*Ease(.18f,.247f,eye));
                    field=Mix(field,edge,1-Ease(.172f,.198f,eye));
                    field=Mix(field,Colors.Glow,1-Ease(.112f,.143f,eye));
                    field=Mix(field,edge,1-Ease(.049f,.076f,eye));
                    field=Mix(field,Colors.Iris,eyes*(1-Ease(.009f,.029f,Abs(eye-.145f))));
                    float vein=Pow(Abs(Cos(PI*8*u)),59);
                    field=Mix(field,edge,vein*.48f*(.269f+.731f*(Ease(.08f,.19f,eye))));
                    float trim=mature*(.09f-.054f*cell);
                    field=Mix(field,edge,Ease(.896f-trim,.947f-trim,t));
                    float inset=Ease(.65f,1,cell)*(1-Ease(.008f,.034f,Abs(t-.943f)));
                    return Mix(field,pearl,mature*mature*inset);
                }
                if(genes.AspectRank(Trait.MothWings)>0)
                {
                    AspectLobe(Lobe,Marking,t=>t<.283f?new Skin(body,joint,Ease(.017f,.283f,t)):
                        new Skin(joint,tip,Ease(.283f,.661f,t)),low?6:8,span,low,false,s);
                    continue;
                }
                Sheet(Lobe,Marking,(u,t)=>t<.283f?new Skin(body,joint,Ease(.017f,.283f,t)):
                    new Skin(joint,tip,Ease(.283f,.661f,t)),64,43);
                mesh.Tube(t=>Lobe(t,1),t=>Vector2.one*.016f,_=>edge,_=>tip,Finish.Enamel,64,8);
                if(low && Has(Branch.RibbonWings))
                {
                    float stage=L(Branch.RibbonWings);
                    for(int band=0;band<2;band++)
                    {
                        float strip=band;
                        var a=Lobe(.349f+.17f*strip,.962f);
                        var b=a+new Vector3(s*.49f,.004f,.64f)*span;
                        var c=b+new Vector3(s*.39f,.239f+.26f*stage,.153f)*span;
                        var d=a+new Vector3(s*(.237f+.473f*strip),.079f+.196f*strip,1.469f-.314f*strip)*span*(.528f+.85f*stage);
                        mesh.Tube(t=>Curve(a,b,c,d,t),t=>new Vector2(.138f,.027f)*span*
                            (.4f+.6f*Cos(PI*t)*Cos(PI*t))*(1-Ease(.76f,1,t)),
                            t=>Mix(Mix(edge,Colors.Accent,Sin(PI*t)),pearl,stage*Ease(.67f,.97f,t)),
                            _=>tip,Finish.Iridescent,35,12,Vector3.up);
                    }
                }
            }
        }

        void FanFin(Vector3 p,int s,float rank,int joint,int tip)
        {
            float length=.443f+.769f*rank;
            float reef=Max(L(Trait.DiscBody),L(Trait.PuffBody));
            var aspect=genes.AspectOf(Trait.Fins);
            float power=Power(Trait.Fins);
            int rays=3+genes[Trait.Fins];
            float mature=Ease(.2f,1,rank);
            Vector3 Ray(float u,float t)
            {
                float k=t*(1-(.074f+.093f*mature-.062f*reef)*Abs(Sin(PI*rays*u))*Pow(t,3));
                k*=1+mature*(.184f*Cos(2*PI*u)-.126f*Sin(PI*u))*t*t;
                var point=p+new Vector3(s*(-.096f+k*(.772f-.32f*u)*length),
                    k*(.734f-1.066f*u+.13f*Sin(PI*t))*length,
                    .185f*u+k*(.446f+.49f*u)*length);
                // Keep the pelvic and caudal silhouettes clear. On a short
                // body the pectoral fan rounds off before it reaches the tail.
                if(reef>0)
                {
                    float arc=Sin(PI*u);
                    point.x+=s*reef*k*(.184f*arc+.059f);
                    point.y-=reef*k*(.084f+.048f*arc);
                    point.z+=reef*(.138f*arc-.209f*u*u)*k;
                }
                if(aspect==Aspect.None)return point;
                // Roll the near edge away from the body as each fin opens.
                // Preserve the original strip where it meets the flank.
                float f=Sin(PI*u);
                var spread=aspect switch {
                    Aspect.Fire=>new Vector3(.31f+.12f*Sin(14*u),.29f+.22f*t,.14f*f),
                    Aspect.Frost=>new Vector3(.17f+.19f*Abs(Cos(3*PI*u)),.21f*(1-u),.26f*u),
                    Aspect.Bloom=>new Vector3(.51f*f,.28f*(1-u),.29f*f),
                    Aspect.Storm=>new Vector3(.37f-.17f*Sin(7*PI*u),.19f*Sin(12*u),.18f),
                    Aspect.Moon=>new Vector3(.47f-.41f*f,.43f*(1-u),.73f*u*u),
                    _=>new Vector3(.43f+.21f*Cos(6*PI*u),.33f*(1-u),.36f*u)
                };
                spread.x*=s;
                return point+spread*(length*power*t*t);
            }
            Skin At(float u,float t)=>new(joint,tip,Ease(.43f,.844f,t));
            if(genes.AspectRank(Trait.Fins)>0)
            {
                AspectSail(Trait.Fins,Ray,At,rays,length);
                return;
            }
            Sheet(Ray,(u,t)=>Mix(Mix(Colors.Accent,Colors.Glow,Ease(.38f,1,t)),Colors.Ink,
                mature*.629f*Rounded((t-.612f+.037f*Cos(4*PI*u))/.053f)),At,rays*10,21);
            for(int j=0;j<=rays;j++)
            {
                float u=j/(float)rays;
                mesh.Tube(t=>Ray(u,t),t=>Vector2.one*((.044f-.021f*reef)*(1-t)+.007f),
                    t=>Mix(Colors.Base,Gold,t),t=>At(u,t),Finish.Enamel,14,10);
            }
        }

        void BladeFin(Vector3 p,int s,float rank,int joint,int tip)
        {
            if(TurtleFins)
            {
                TurtlePaddle(p,s,rank,false,t=>new Skin(joint,tip,Ease(.32f,.85f,t)));
                return;
            }
            float size=.79f+1.114f*rank;
            int stage=genes[Trait.BladeFins];
            float age=Ease(.2f,1,rank);
            // Leave room below the hydrofoil for the bank on a downstroke.
            float dihedral=Has(Trait.Haunches)?.211f:HasLegs?.339f:.218f;
            Vector3 Blade(float t) => p+new Vector3(s*(-.148f+t*1.237f),-dihedral*t+.052f*Sin(t*PI)+
                age*.133f*Pow(t,5),.175f+.163f*t+t*t*.441f+
                age*(.219f*t*t*t-.176f*Sin(t*PI)))*size;
            var a=genes.AspectOf(Trait.BladeFins);
            if(a!=Aspect.None)
            {
                float power=Power(Trait.BladeFins);
                Skin Bind(float t)=>new Skin(joint,tip,Ease(.32f,.85f,t));
                int lobes=a==Aspect.Frost?3:a==Aspect.Sun?5:a==Aspect.Storm?2:1;
                for(int n=0;n<lobes;n++)
                {
                    float f=n/(float)lobes;
                    Vector3 Fin(float t)
                    {
                        float curve=a switch {
                            Aspect.Moon=>-.34f*Sin(PI*t),Aspect.Fire=>.09f*Sin(7*t),
                            Aspect.Storm=>.127f*Sin(9*t),Aspect.Bloom=>-.19f*Sin(PI*t),_=>0
                        };
                        float span=1-.54f*f+.21f*power*(1-f);
                        // The broad flame turns upward from the hydrofoil
                        // before the moving tongues separate near the tip.
                        float lift=a==Aspect.Fire?t*(.193f+.312f*power):0;
                        return Blade(t*span)+new Vector3(0,lift,t*(.24f+.43f*power)*f+power*curve)*size;
                    }
                    float w=size*(lobes==1?.323f:.181f)*(.67f+.41f*power);
                    if(a==Aspect.Fire)Blaze(Fin,Bind,Vector3.forward,w*.58f,power,s,3,false);
                    else Vane(a,Fin,Bind,Vector3.forward,w,.073f*size,power,n,0,a==Aspect.Moon);
                    Thread(Fin,Bind,.034f*size,Deep(a),Light(a),a==Aspect.Storm?Detail.Bolt:Detail.Inlay);
                }
                return;
            }
            float Chord(float t)=>.303f*size*Pow(1-t,.642f)*(1+age*(.22f*Sin(2*PI*t)+.098f*Cos(31*t)));
            mesh.Tube(Blade,t=>new Vector2(Chord(t),.059f*size*Pow(1-t,.642f)),
                _=>Colors.Base,t=>new Skin(joint,tip,Ease(.32f,.85f,t)),
                Finish.Enamel,49,26,Vector3.forward,0,
                (t,a)=>Mix(Mix(Colors.Base,Colors.Belly,Ease(-.15f,.29f,s*Sin(a))),
                    Colors.Ink,Ease(.84f-.147f*age,.94f,t)+age*.648f*Ease(.79f,.977f,Cos(a))));
            // Trailing lobes bend with the foil, sharing its tip weights.
            for(int j=0;j<stage-2;j++)
            {
                float t=.376f+j*.141f;
                var start=Blade(t);
                var far=start+new Vector3(s*.198f,.048f,.259f+.093f*age)*size;
                var point=far+Vector3.forward*(Chord(t)*.76f);
                mesh.Tube(u=>Curve(start,far-Vector3.right*(s*.115f),point,u),
                    u=>new Vector2(.114f,.027f)*size*Pow(1-u,.621f),
                    u=>Mix(Colors.Base,Colors.Ink,u*u),_=>new Skin(joint,tip,Ease(.32f,.85f,t)),
                    Finish.Enamel,16,10,Vector3.right);
            }
        }

        // The front flipper sweeps from a thick wrist into a long, curved
        // blade. The much shorter steering paddle points back past the rim.
        void TurtlePaddle(Vector3 seat,int side,float rank,bool hind,Func<float,Skin> bind)
        {
            float size=.48f+.52f*rank;
            Vector3 Path(float t)=>seat+size*(hind?
                new Vector3(side*(-.117f+.676f*t),-.064f*t,.951f*t*t):
                new Vector3(side*(-.167f+2.34f*t-.48f*t*t),-.174f*Sin(PI*t),1.24f*t*t-.27f*t));
            Vector2 Chord(float t)
            {
                float fan=.61f+.53f*Sin(PI*t);
                float round=Pow(Clamp01(1-t*t),.43f);
                return size*round*new Vector2((hind?.319f:.424f)*fan,.038f+.097f*(1-t));
            }
            mesh.Tube(Path,Chord,_=>Colors.Base,bind,Finish.Foot,42,22,Vector3.forward,0,
                (t,a)=>Mix(Colors.Base,Colors.Belly,.78f*Ease(-.16f,.27f,side*Sin(a))));
        }

        // Each auxiliary foil has its own socket. A long trailing edge on the
        // primary fin must never pull the pelvic pair off the back of the fish.
        void Finlets(int s,float rank,float mount,bool fitted)
        {
            int count=genes[Modifier.FinPairs]-1;
            for(int i=0;i<count;i++)
            {
                float z=Lerp(mount,TurtleFins?rear*.823f:rump+.119f,(i+1f)/count);
                float angle=TurtleFins?-.41f:-.674f;
                var at=Surface(z,s>0?angle:PI-angle);
                if(fitted)at=Reshape(at);
                int first=mesh.Count;
                if(TurtleFins)TurtlePaddle(at,s,rank,true,_=>Backbone(z));
                else mesh.Tube(t=>at+new Vector3(s*(-.089f+.539f*t),-.157f*t,.313f*t*t),
                    t=>new Vector2(.238f,.063f)*Pow(1-t,.653f)*rank,
                    t=>Mix(Colors.Belly,Colors.Ink,t*.463f),_=>Backbone(z),Finish.Enamel,20,14,Vector3.forward);
                Bud(Trait.BladeFins,first,at);
            }
        }

        void Frills(Vector3 p,int s,float rank,int joint,int tip)
        {
            int rays=3+genes[Trait.GillFrills];
            float mature=Ease(.2f,1,rank);
            for(int j=0;j<rays;j++)
            {
                float f=j/(float)(rays-1);
                float arc=Lerp(Has(Trait.Mane)||Has(Trait.Shell)?.583f:.729f,.114f,f);
                var start=Surface(Slide(ShoulderZ,Modifier.FinPosition)+j*.012f,s>0?arc:PI-arc);
                if(FittedFins)start=Reshape(start);
                start-=Vector3.right*(s*.061f);
                var end=p+new Vector3(s*(.232f+.326f*rank),.796f-.974f*f,.458f+.406f*rank)*(.62f+rank*.56f);
                end+=new Vector3(s*.118f,.266f*(1-2*f),.219f*(1-j%2))*mature;
                var a=genes.AspectOf(Trait.GillFrills);
                if(a!=Aspect.None)
                {
                    float k=Power(Trait.GillFrills);
                    Skin Bind(float t)=>new Skin(joint,tip,Ease(.45f,.92f,t));
                    var node=p+new Vector3(s*.26f,.438f-.464f*f,.32f);
                    Vector3 Frond(float t)=>Curve(start,node,end,t)+k*new Vector3(s*.136f*t*t,
                        a==Aspect.Moon?.224f*Sin(PI*t):.072f*Sin(6*t+f)*t,
                        (a==Aspect.Sun?j%2*.41f:a==Aspect.Storm?.157f*Sin(11*t):.23f*f)*t);
                    if(a==Aspect.Fire)Blaze(Frond,Bind,Vector3.up,.102f,k,j,1,false);
                    else Vane(a,Frond,Bind,Vector3.up,.153f,.044f,k,j,.049f*k,a==Aspect.Moon);
                    if(a==Aspect.Storm)Thread(Frond,Bind,.036f,Mid(a),Light(a),Detail.Bolt);
                    if(a==Aspect.Bloom && j%2==0)Daisy(Frond(.88f),new Vector3(s,.3f,-1),.1f*k,tip,j);
                    continue;
                }
                Vector3 Arch(float t)=>Curve(start,p+new Vector3(s*.26f,.438f-.464f*f,.32f),end,t);
                mesh.Tube(Arch,t=>new Vector2(.116f,.057f)*Pow(Max(0,Sin(PI*t)),.73f),
                    t=>Mix(Colors.Base,Mix(Colors.Accent,Colors.Glow,t*t),Ease(0,.37f,t)),
                    t=>new Skin(joint,tip,Ease(.45f,.92f,t)),Finish.Satin,21,12,Vector3.up);
                for(int k=0;k<genes[Trait.GillFrills]-1;k++)
                {
                    float u=.417f+.129f*k;
                    var bud=Arch(u);
                    var endBud=Arch(u+.136f)+new Vector3(s*.131f,.164f*(1-2*f),.066f)*(.61f+.74f*mature);
                    mesh.Tube(t=>Curve(bud,bud+Vector3.right*(s*.154f),endBud,t),
                        t=>new Vector2(.037f,.024f)*Sqrt(1-t*t),t=>Mix(Colors.Accent,Colors.Glow,t),
                        _=>new Skin(joint,tip,Ease(.45f,.92f,u)),Finish.Satin,9,7,Vector3.up);
                }
            }
        }

        void AnimateWings(float glide)
        {
            if(genes.CanFly)
            {
                wingPreview=glide;
                FlightStroke(wingAngle,flying,air,glide);
                return;
            }
            if(Has(Trait.MantleFins)) { RippleFins(glide); return; }
            bool blade=Has(Trait.BladeFins);
            if(blade && Has(Branch.Rorqual)) { TrimFlippers(glide); return; }
            bool frill=Has(Trait.GillFrills);
            float stroke=Tau*motion.fin;
            float amplitude=Lerp(frill?2.84f:4.07f,frill?6:13,Max(walk,glide));
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                float flap=amplitude*Sin(stroke);
                float lag=amplitude*.51f*Sin(stroke-.816f);
                if(blade && !TurtleFins)
                {
                    // Pectoral hydrofoils steer and trim while the tail drives.
                    float bank=Sin(age*1.456f+s*.723f);
                    float trim=swim*(1.682f*bank-1.279f*Sin(Tau*motion.wave));
                    flap=1.74f*bank+trim+glide*4;
                    lag=.719f*flap;
                }
                bones[wings[i]].localRotation=Quaternion.Euler(.29f*flap,s*Sin(age*1.211f)*1.91f,s*flap);
                bones[wingTips[i]].localRotation=Quaternion.Euler(.176f*lag,frill?s*lag:0,s*lag);
            }
        }
    }
}
