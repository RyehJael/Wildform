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

        // Legacy fins use the original side anchors. Only animals with
        // flight surfaces AND fins need a second pair of animated chains.
        int[] finRoots,finTips;
        int[] FinRoots=>finRoots??wings;
        int[] FinTips=>finTips??wingTips;
        string FinBone=>genes.CanFly?"Fin":"Wing";

        float ShoulderZ=>Shoulder(!genes.CanFly && Has(Trait.BladeFins));
        float Shoulder(bool blade)=>.131f+stretch*(blade?.082f:.26f)+(Has(Trait.FanEars)?.244f:0)+(Has(Trait.Mane) && !neckType.HasValue?.17f:0);

        bool TurtleFins=>genes.FittedFin(Trait.BladeFins)==FinProfile.Paddle;

        // Each design starts on the same lateral arc. The leading edge is kept
        // behind the widest sweep of the outer ears, including the folded pose.
        void Flanks(bool fitted=false,bool moth=false)
        {
            Trait? part=moth?Trait.MothWings:genes.Equipped(Slot.Fins);
            if(!part.HasValue)return;
            bool lower=!moth && genes.CanFly;
            if(lower)
            {
                finRoots=new int[2];
                finTips=new int[2];
            }
            if(part==Trait.VeiledFins) { BuildVeiledFins(); return; }
            float rank=part==Trait.MothWings?wingMaturity:L(part.Value);
            if(part==Trait.MantleFins)
            {
                for(int i=0;i<2;i++) MantleFin(i*2-1,rank,i,fitted);
                return;
            }
            float angle=Has(Trait.Shell) || Has(Trait.Mane) ? .168f :
                part==Trait.BladeFins && !HasLegs ? -.327f : part==Trait.GillFrills ? .124f : .306f;
            if(part==Trait.BladeFins && TurtleFins)angle=-.351f;
            if(part==Trait.Fins && !HasLegs)
                angle=Lerp(angle,-.142f,Max(L(Trait.PuffBody),L(Trait.DiscBody)));
            if(part==Trait.BladeFins && Has(Trait.Haunches) && !Has(Trait.Shell))
                angle=Max(angle,.522f);
            bool scaled=moth && Has(Branch.MosaicWings);
            float mount=moth && Has(Trait.Segmented)?.289f:Shoulder(part==Trait.BladeFins);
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
            // Folded primaries occupy the upper shoulder. On hybrids
            // the respiratory frill starts just ahead of that shoulder,
            // while paddle and fan roots ride low on the ribcage.
            if(lower)
            {
                angle=HasLegs?-.11f:-.356f;
                if(part==Trait.GillFrills)mount=Min(mount,.124f);
            }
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
                string name=moth?"Wing":FinBone;
                int joint=Joint(name+" root "+i,p,body,waveRoot:!moth);
                int tip=Joint(name+" tip "+i,p+new Vector3(s*.55f,.295f,.27f)*((.43f+.6f*rank)*size),joint);
                (moth?wings:FinRoots)[i]=joint;
                (moth?wingTips:FinTips)[i]=tip;
                switch(part.Value)
                {
                    case Trait.MothWings:
                        if(scaled) VeinedWings(p,s,joint,tip,size);
                        else PetalWings(p,s,rank,joint,tip,size);
                        ExtendWing(i,first);
                        break;
                    case Trait.Fins: FanFin(p,s,rank,joint,tip); break;
                    case Trait.BladeFins: BladeFin(p,s,rank,joint,tip); break;
                    case Trait.GillFrills: Frills(p,s,rank,joint,tip,mount,fitted); break;
                }
                // Returned blades and overlapping plates fit along their
                // individual arches, outside ShapeFin's single axis.
                if(part==Trait.GillFrills && (OrchardFrills || genes.AspectBranchOf(part.Value)==AspectBranch.Lightning))
                    RecordBud(part.Value,first,p);
                else Bud(part.Value,first,p);
                if(lower && part!=Trait.BladeFins)
                {
                    // Route the upper rays outboard before they turn up.
                    // Preserve the embedded cuff on the fitted flank.
                    ShapeRange(first,mesh.Count,point=>{
                        var delta=point-p;
                        float free=Ease(.071f,.37f,delta.magnitude);
                        float top=Max(0,delta.y)*free;
                        point.x+=s*.55f*top;
                        point.y-=.76f*top;
                        return point;
                    });
                }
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
                return point;
            }
            Skin At(float u,float t)=>new(joint,tip,Ease(.43f,.844f,t));
            if(genes.AspectRank(Trait.Fins)>0)
            {
                SculptFan(Ray,At,s,rays,length,reef);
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
            float Chord(float t)=>.303f*size*Pow(1-t,.642f)*(1+age*(.22f*Sin(2*PI*t)+.098f*Cos(31*t)));
            Color Coat(Vector3 point,float t,float u,float v)=>
                Mix(Mix(Colors.Base,Colors.Belly,Ease(-.15f,.29f,-v)),
                    Colors.Ink,Ease(.84f-.147f*age,.94f,t)+age*.648f*Ease(.79f,.977f,u));
            if(Power(Trait.BladeFins)>0)
            {
                CarveBlade(BladeKind.Keel,s,size,Blade,
                    t=>new Vector2(Chord(t),.059f*size*Pow(1-t,.642f)),
                    t=>new Skin(joint,tip,Ease(.32f,.85f,t)),coat:Coat);
                return;
            }
            mesh.Tube(Blade,t=>new Vector2(Chord(t),.059f*size*Pow(1-t,.642f)),
                _=>Colors.Base,t=>new Skin(joint,tip,Ease(.32f,.85f,t)),
                Finish.Enamel,49,26,Vector3.forward,0,
                (t,a)=>Coat(default,t,Cos(a),-s*Sin(a)));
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
            if(Power(Trait.BladeFins)>0)
            {
                CarveBlade(BladeKind.Paddle,side,size*(hind?.92f:1.76f),Path,Chord,bind,hind);
                return;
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
                else
                {
                    Vector3 Path(float t)=>at+new Vector3(s*(-.089f+.539f*t),-.157f*t,.313f*t*t);
                    Vector2 Chord(float t)=>new Vector2(.238f,.063f)*Pow(1-t,.653f)*rank;
                    if(Power(Trait.BladeFins)>0)
                        CarveBlade(Has(Branch.Rorqual)?BladeKind.Flipper:BladeKind.Keel,s,.526f*rank,Path,Chord,_=>Backbone(z),true,
                            (point,t,u,v)=>Mix(Colors.Belly,Colors.Ink,t*.463f));
                    else mesh.Tube(Path,Chord,t=>Mix(Colors.Belly,Colors.Ink,t*.463f),_=>Backbone(z),Finish.Enamel,20,14,Vector3.forward);
                }
                Bud(Trait.BladeFins,first,at);
            }
        }

        void Frills(Vector3 p,int s,float rank,int joint,int tip,float mount,bool fitted)
        {
            int rays=3+genes[Trait.GillFrills];
            float mature=Ease(.2f,1,rank);
            var art=new SurfaceArt(genes,Trait.GillFrills);
            if(art.Path==AspectBranch.Lightning)
            {
                GillPlates(art,s,rank,joint,tip,mount,fitted);
                return;
            }
            for(int j=0;j<rays;j++)
            {
                float f=j/(float)(rays-1);
                float arc=Lerp(Has(Trait.Mane)||Has(Trait.Shell)?.583f:.729f,.114f,f);
                if(art.Path==AspectBranch.Orchard && j==rays-1)
                    arc=Lerp(arc,Has(Trait.Shell)?.29f:.53f,art.Power);
                if(genes.CanFly)arc=Lerp(.103f,-.422f,f);
                float z=genes.CanFly?mount:Slide(ShoulderZ,Modifier.FinPosition);
                var start=Surface(z+j*.012f,s>0?arc:PI-arc);
                if(fitted)start=Reshape(start);
                start-=Vector3.right*(s*.061f);
                var end=p+new Vector3(s*(.232f+.326f*rank),.796f-.974f*f,.458f+.406f*rank)*(.62f+rank*.56f);
                end+=new Vector3(s*.118f,.266f*(1-2*f),.219f*(1-j%2))*mature;
                Vector3 Arch(float t)=>Curve(start,p+new Vector3(s*.26f,.438f-.464f*f,.32f),end,t);
                if(art.Strength>0)
                {
                    GillFrond(art,Arch,p,s,j,rank,f,joint,tip);
                    continue;
                }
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
                if(!HasSlot(Slot.Fins))return;
            }
            if(Has(Trait.VeiledFins)) { AnimateVeiledFins(glide); return; }
            if(Has(Trait.MantleFins)) { RippleFins(glide); return; }
            bool blade=Has(Trait.BladeFins);
            if(blade && Has(Branch.Rorqual)) { TrimFlippers(glide); PoseSideFins(glide); return; }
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
                bones[FinRoots[i]].localRotation=Quaternion.Euler(.29f*flap,s*Sin(age*1.211f)*1.91f,s*flap);
                bones[FinTips[i]].localRotation=Quaternion.Euler(.176f*lag,frill?s*lag:0,s*lag);
            }
            PoseSideFins(glide);
        }
    }
}
