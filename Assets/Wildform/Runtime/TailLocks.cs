using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep the same locks, rows and bone weights through all five stages
        // and both descendants. GrowTail can then follow each strand in place.
        void TailLocks(Trait kind,TailArt art,Func<float,Vector3> shaft,Func<float,Vector2> size,
            Vector3 seat,float length,float rank)
        {
            if(kind is Trait.SilkenTail or Trait.TuftTail)
            {
                TailTresses(kind,art,shaft,size,rank);
                return;
            }

            bool brush=kind==Trait.SpiritTails;
            float fan=L(Branch.EyeFan);
            int pairs=brush?genes[Modifier.TailPairs]:fan>0?3+genes[Branch.EyeFan]:1+genes[kind]/2;
            float arc=.758f+.654f*fan;
            float fullness=Sqrt(genes.Scale(Modifier.TailThickness));
            for(int j=-pairs;j<=pairs;j++)
            {
                float spread=j/(float)Max(1,pairs);
                float a=fan>0?spread*arc:pairs>4?spread*1.552f+.031f*Sin(4.48f*j):.388f*j;
                Vector3 Path(float t)
                {
                    if(j==0)return shaft(t);
                    var p=brush?BrushCurve(seat,length,a,t):fan>0?DisplayCurve(seat,length,a,t,false):
                        StreamerCurve(seat,length,spread,t);
                    var natural=p+Vector3.forward*(tailExtension*t);
                    return TrainLane(art,brush,seat,length,t,natural,spread,j,false);
                }
                var chain=tail;
                if(j!=0)
                {
                    chain=new int[tail.Length];
                    chain[0]=hip;
                    string label=brush?"Brush ":fan>0?"Display ":"Streamer ";
                    for(int k=1;k<chain.Length;k++)
                        chain[k]=Joint(label+j+"."+k,Path((k-.7f)/chain.Length),chain[k-1]);
                    tailFan.Add((chain,spread));
                }
                Skin Bind(float t)=>Chain(chain,Ease(0,.29f,t)*t);
                int first=mesh.Count;
                if(brush)
                {
                    // The fluted mantle and all its raised guard hairs share
                    // one transported frame, even at the outside of a tuck.
                    float breadth=.121f*length*fullness*Sqrt(Min(1,5f/Max(1,pairs)));
                    var across=new Vector3(Cos(a),-Sin(a),0);
                    Vector2 Profile(float t)=>BrushSize(length,t)*fullness;
                    TailRibbon(art,Detail.TailLock,Path,Profile,Bind,BrushColor,across,
                        breadth,spread,2.37f*j,44,20,0);
                }
                else if(fan>0)
                {
                    // Covert feathers sit between their longer neighbours.
                    // Keep the peacock's eyes inside the curving vanes.
                    void Display(bool covert)
                    {
                        float angle=covert?arc*(j-.5f*Sign(j))/(pairs-1):a;
                        var across=new Vector3(Cos(angle),-Sin(angle),-.081f*Sin(3*angle));
                        Vector3 Quill(float t)
                        {
                            if(!covert)return Path(t);
                            var natural=DisplayCurve(seat,length,angle,t,true)+Vector3.forward*(tailExtension*t*.756f);
                            return TrainLane(art,false,seat,length,t,natural,angle/arc,j-.5f*Sign(j),true);
                        }
                        Vector2 Profile(float t)=>DisplayProfile(t,fan,covert)*fullness;
                        Skin Binding(float t)=>Chain(chain,Ease(0,.29f,t)*t*(covert?.756f:1));
                        Color Pigment(float t,float x)=>DisplayPigment(t,x,.46f*j);
                        TailRibbon(art,Detail.TailPlume,Quill,Profile,Binding,Pigment,across,
                            .24f*fullness*(covert?.76f:1),spread,1.74f*j+(covert?.69f:0),48,20,1);
                    }
                    Display(false);
                    if(j!=0 && Abs(j)<pairs)Display(true);
                }
                else
                {
                    float width=(.109f+.113f*rank)*(1-.17f*Abs(spread))*fullness;
                    var across=new Vector3(1,spread*1.03f,spread*.25f);
                    Vector2 Profile(float t)=>new Vector2(width,.045f*fullness)*
                        (PlumeWidth(t)*(.24f+.76f*Ease(.06f,.22f,t)));
                    Color Pigment(float t,float x)=>StreamerColor(t,x);
                    TailRibbon(art,Detail.TailPlume,Path,Profile,Bind,Pigment,across,
                        width,spread,1.78f*j,56,24,0);
                }
                Bud(kind,first,seat);
            }
        }

        // The fall of a horse's tail is a curtain of overlapping curls.
        // A lion's tuft grows from the last few joints and travels with the
        // tangent at the tip. The brush control moves those roots up the tail.
        void TailTresses(Trait part,TailArt art,Func<float,Vector3> shaft,Func<float,Vector2> size,float rank)
        {
            bool tuft=part==Trait.TuftTail;
            bool low=tuft && Has(Branch.LongStride);
            float brush=tuft?BrushCoverage:0;
            float volume=tuft?(10+genes[Modifier.TuftSize])*.1f:1;
            if(volume<=0)return;
            int count=tuft?10+2*genes[part]+RoundToInt(12*brush):14+4*genes[part];
            int first=mesh.Count;
            float full=Sqrt(volume*genes.Scale(Modifier.TailThickness));
            float start=tuft?.88f-.134f*rank-.663f*brush:.048f;
            float floorLine=(tuft?.131f:.284f)+.2f*L(Trait.Haunches);
            float scale=tuft?.047f+.026f*rank:.085f+.063f*rank;
            float flex=art.At(.81f);
            float gather=art.Path==AspectBranch.Glacier?flex:0;
            float strength=art.Strength;
            float lengthScale=tuft?(.53f+.65f*rank)*Sqrt(volume):.61f+.92f*rank;
            float mass=Clamp(Pow(full,.57f),.47f,1.76f);
            int rings=tuft?32:46;
            var strokes=new Vector4[rings+1];
            float curl=genes[Modifier.TipCurl]*.112f;
            var leaving=(shaft(1)-shaft(.972f)).normalized;
            for(int j=0;j<count;j++)
            {
                float angle=j*2.39996f;
                float phase=Sin(7.14f*j);
                float layer=Sqrt((j+.5f)/count);
                float from=start+(tuft?.058f:.188f)*(.5f+.5f*phase);
                float flow=.5f+.5f*Sin(j*1.577f);
                float to=tuft?1:1-.129f*flow*(1-gather);
                float width=full*scale*(.89f+.16f*phase+.29f*gather);
                for(int i=0;i<=rings;i++)
                {
                    float v=i/(float)rings;
                    strokes[i]=tuft?TuftStroke(art,v,j,angle,phase):SilkStroke(art,v,j,angle,phase);
                }
                float Influence(float t)=>strength*(.22f+.78f*Ease(.73f-.71f*strength,1.14f-.78f*strength,t));
                float U(float t)=>Lerp(from,to,t);
                Skin Binding(float t)
                {
                    float u=U(t);
                    return Chain(tail,Ease(0,.29f,u)*u);
                }
                Vector3 Path(float t)
                {
                    float u=U(t);
                    var p=shaft(u);
                    var heading=(shaft(Min(1,u+.004f))-shaft(Max(0,u-.004f))).normalized;
                    var top=Vector3.Cross(heading,Vector3.right).normalized;
                    var across=Vector3.Cross(top,heading);
                    float ripple=Sin(8.44f*t+angle)*(.37f+.63f*rank);
                    float spiral=art.Family==Aspect.Bloom?2.97f:art.Family==Aspect.Storm?3.61f:.83f;
                    float a=angle+(spiral*art.Strength*t+.51f*ripple)*(.96f-.91f*gather);
                    var outward=across*Cos(a)+top*Sin(a);
                    var radius=size(u);
                    float atRoot=Max(radius.x,radius.y);
                    float flare=tuft?.131f:.215f+.082f*Sin(PI*t)+.102f*t;
                    float amount=Ease(0,.32f,t);
                    float sweep=flare*layer*full*(.43f+.76f*rank)*amount;
                    // Even the outer locks start below the dock's skin.
                    float emerge=Ease(0,.173f,t);
                    sweep+=atRoot*(.64f+.27f*layer)*Lerp(.51f,1,emerge)*Lerp(1,.26f,amount*(1-brush));
                    float reach=tuft?(.145f+.29f*rank)*Sqrt(volume):.26f+1.146f*rank;
                    var wind=new Vector3(.095f*Sin(9*t+angle),.161f*ripple,.083f*ripple);
                    var curve=leaving;
                    if(!tuft)curve=new Vector3(.094f*Sin(angle+PI*t),-.156f+.184f*phase,1);
                    if(low)curve=new Vector3(.046f*Sin(angle),-.75f,.245f);
                    var natural=outward*sweep+wind*t*(tuft?.21f:1.37f)*(1-gather)
                        +curve*(reach*(.697f+.303f*phase*(1-gather))*t*t);
                    var stroke=strokes[RoundToInt(t*rings)];
                    var shape=new Vector3(stroke.x*mass,stroke.y,stroke.z)*lengthScale;
                    // Even the widest lock emerges underneath the original
                    // skin. The edited terminal curl turns the whole tuft.
                    shape+=outward*(atRoot*(.42f+.33f*layer)*Lerp(1,.22f,amount));
                    if(curl!=0)shape=Quaternion.AngleAxis(-curl*Rad2Deg*Ease(.55f,1,u),Vector3.right)*shape;
                    float reveal=Influence(t)*Ease(0,.19f,t);
                    p+=Vector3.Lerp(natural,shape,reveal);
                    // Settle the hanging hair along a shallow outward arc.
                    // Leave the root on the dock even on very short bodies.
                    const float bend=.181f;
                    if(p.y<floorLine+bend)
                    {
                        float lift=(floorLine+bend*Exp((p.y-floorLine)/bend-1)-p.y)*amount;
                        p+=new Vector3(0,lift,lift*.73f);
                    }
                    return p;
                }
                Vector2 Section(float t)
                {
                    float taper=Pow(1-t,tuft?.546f:.42f);
                    float swell=(.59f+.78f*Sin(PI*t))*Ease(0,.14f,t);
                    float end=art.Family switch {
                        Aspect.Frost=>Min(1,(1-t)*2.94f),
                        Aspect.Bloom=>Pow(1-t,.37f),
                        Aspect.Sun=>Pow(1-t,.418f),
                        _=>Pow(1-t,.64f)
                    };
                    float close=art.Path switch {
                        AspectBranch.Snowfall or AspectBranch.Orchard=>Sqrt(Max(0,1-t*t*t)),
                        AspectBranch.Glacier=>Min(1,(1-t)*2.12f),
                        AspectBranch.Caldera=>Min(1,(1-t)*5.1f),
                        AspectBranch.Eclipse or AspectBranch.Briar=>Pow(1-t,.51f),
                        AspectBranch.Lightning or AspectBranch.Tempest=>Pow(1-t,.53f),
                        _=>end
                    };
                    float amount=Influence(t);
                    taper=Lerp(taper,Lerp(end,close,art.At(t)),amount);
                    float form=strokes[RoundToInt(t*rings)].w;
                    float breadth=Lerp(1,form*(tuft?1.33f:1.14f),amount);
                    return new Vector2(1,.555f+.116f*amount)*(width*taper*swell*breadth);
                }
                Color Pigment(float t,float x)
                {
                    return tuft?Mix(Colors.Ink,Colors.Base,.22f+.19f*phase):HairTone(t,.5f+.5f*phase);
                }
                if(j%4==0)PolarLine(mesh.Count,rings,10,angle,tuft?.069f:.091f);
                TailRibbon(art,Detail.TailFiber,Path,Section,Binding,Pigment,Vector3.right,
                    width*(1-.76f*strength),phase,angle,rings,10,0,from,to);
            }
            Bud(part,first,shaft(start));
        }

        // Sweep and camber act on the spine of a whole brush or quill.
        // Torsion and breadth act on every cross section around that spine.
        // A moving front keeps the mature parent near the dock a little
        // longer than at the fine ends as the new silhouette takes hold.
        readonly struct TailFold
        {
            public readonly float Bend,Lift,Turn,Breadth,Stretch,Amount,Path;
            public TailFold(TailArt art,float t,float side,float phase,bool paired)
            {
                // Wind bends and rolls opposite brushes in opposite directions.
                // Lift and extension stay equal across a pair.
                float hand=paired?side:1;
                if(paired)side=Abs(side);
                float p=art.Strength;
                Amount=p*(.212f+.788f*Ease(.746f-.78f*p,1.113f-.687f*p,t));
                Path=art.At(t);
                float bow=Sin(PI*t);
                float pulse=Sin(9*t+phase);
                float crest=Sin(7*t+side*3);
                float beat=Cos(phase);
                float edge=Abs(side);
                float arc=Asin(Sin(16*t+.52f*phase));
                float swirl=Sin(5.31f*t+side*2.46f);
                float shell=Sin(22*t+phase);
                float depth=Ease(.48f,.84f,t);
                // Parent contours run the full length. Keep the gusts on
                // adjacent feathers in phase while flickering locks alternate.
                var origin=art.Family switch {
                    Aspect.Fire => (.61f*pulse,.68f+.34f*crest,.78f*pulse,1+.18f*pulse,.82f+.47f*beat),
                    Aspect.Frost => (.31f*side,.31f+.25f*beat,.29f*side,1.12f-.31f*depth,.71f+.87f*beat),
                    Aspect.Bloom => (.55f*crest,.87f*bow,.92f*swirl,1.06f+.37f*bow,.53f-.36f*edge),
                    Aspect.Storm => (.87f*swirl,.39f*crest,1.37f*crest,1+.22f*crest,1.1f-.61f*side),
                    Aspect.Moon => (.82f*side*bow,.86f*crest,.83f*crest,1.15f-.38f*depth,1.39f+.43f*edge),
                    _ => (.58f*side,.47f+.22f*beat,.34f*crest,1+.18f*depth,.52f+.96f*beat)
                };
                var final=art.Path switch {
                    AspectBranch.Phoenix => (1.15f*pulse,1.59f+.63f*crest,1.12f*pulse,1.1f+.37f*pulse,1.5f+.72f*beat),
                    AspectBranch.Caldera => (.24f*arc,.26f+.18f*shell,.27f*arc,1.29f+.16f*shell,.084f+.33f*beat),
                    AspectBranch.Glacier => (.63f*side,.68f+.36f*beat,.19f*side,1.47f-.43f*depth,1.23f+1.11f*beat),
                    AspectBranch.Snowfall => (.53f*crest,.94f*bow-.47f*t,.43f*swirl,1.53f+.19f*bow,.18f-.26f*edge),
                    AspectBranch.Orchard => (.83f*side*bow,1.29f*bow-.34f*t,.81f*side,1.07f+.84f*depth,.89f-.81f*edge),
                    AspectBranch.Briar => (.87f*Sin(7*t+phase),.44f*arc,.73f*arc,.91f+.16f*Cos(31*t+phase),1.26f+.52f*beat),
                    AspectBranch.Tempest => (1.42f*swirl,.93f*crest,2.08f*swirl,1.26f+.36f*crest,1.62f-1.07f*side),
                    AspectBranch.Lightning => (.58f*arc,.48f*arc+.67f*t,.78f*arc,.81f+.19f*arc,1.31f+.83f*beat),
                    AspectBranch.Aurora => (1.21f*swirl,1.56f*crest,1.8f*crest,1.37f+.24f*swirl,1.92f+.67f*edge),
                    AspectBranch.Eclipse => (1.38f*pulse,.62f*crest-1.16f*t,1.24f*Sin(6*t+phase),1.19f-.69f*depth,1.79f+1.1f*beat),
                    AspectBranch.Daybreak => (1.26f*side*bow,1.12f*bow+.39f*t,.71f*crest,1.36f+.23f*depth,1.13f+.42f*beat),
                    AspectBranch.Starfall => (.43f*crest,.44f*bow-1.16f*t,.57f*swirl,.87f+.26f*depth,1.67f+1.44f*beat),
                    _=>origin
                };
                float turn=t*(.36f+.64f*t+.42f*bow)*Amount;
                Bend=hand*Lerp(origin.Item1,final.Item1,Path)*turn;
                Lift=Lerp(origin.Item2,final.Item2,Path)*turn;
                Turn=hand*Lerp(origin.Item3,final.Item3,Path)*Amount;
                Breadth=Lerp(1,Lerp(origin.Item4,final.Item4,Path),Amount);
                Stretch=Lerp(origin.Item5,final.Item5,Path)*t*t*Amount;
            }
        }

        // Follow the displaced spine first, then roll and cup the material
        // in its transported local frame. No scatter or terminal ornaments.
        void TailRibbon(TailArt art,Detail detail,Func<float,Vector3> path,Func<float,Vector2> profile,
            Func<float,Skin> binding,Func<float,float,Color> pigment,Vector3 across,
            float width,float side,float phase,int rings,int sides,int display,float from=0,float to=1)
        {
            bool plume=detail==Detail.TailPlume;
            bool brush=detail==Detail.TailLock;
            bool conductor=brush && art.Path==AspectBranch.Lightning;
            bool snow=plume && display==0 && art.Path==AspectBranch.Snowfall;
            bool paired=brush && art.Family==Aspect.Storm && !conductor;
            if(paired)phase=Abs(phase);
            var finish=plume?Finish.Feather:brush?Finish.Coat:Finish.Hair;
            int first=mesh.Count;
            float polish=art.At(.78f);
            float progress=art.Strength;
            float grain=Repeat(.5f+.372f*side+.093f*Sin(phase),1);
            var advance=(path(1)-path(.926f)).normalized;
            var lateral=across.normalized;
            var wide=lateral;
            var centers=brush || snow?new Vector3[rings+1]:null;
            var frames=brush?new TailFold[rings+1]:null;
            float sway=art.Family switch {
                Aspect.Fire=>.036f,Aspect.Frost=>.01f,Aspect.Bloom=>.015f,
                Aspect.Storm=>.041f,Aspect.Moon=>.032f,_=>.015f
            };
            float branchSway=art.Path switch {
                // The thread is finer than the brush's shader flutter.
                // Its skin stock and spark share one articulated chain.
                AspectBranch.Lightning when brush=>0,
                AspectBranch.Phoenix or AspectBranch.Tempest=>.048f,
                AspectBranch.Aurora or AspectBranch.Eclipse=>.044f,
                AspectBranch.Caldera or AspectBranch.Glacier or AspectBranch.Briar=>.002f,
                AspectBranch.Snowfall or AspectBranch.Orchard=>.024f,
                _=>sway
            };
            sway=Lerp(sway,branchSway,polish)*progress;
            float wave=.5f+.5f*Sin(phase);
            float scale=width*(brush?.84f:plume?1:1.39f);
            (Vector3 center,TailFold fold) Station(int i)
            {
                float t=i/(float)rings;
                var fold=new TailFold(art,t,side,phase,paired);
                var p=path(t);
                var displacement=scale*(lateral*fold.Bend+Vector3.up*fold.Lift+advance*fold.Stretch);
                // In a train the joints already follow the sculpted curve.
                // Only a little flutter remains between the quill and spine.
                if(brush || plume)displacement*=.13f;
                if(conductor)displacement*=1-fold.Path;
                // The locks already follow the tail's tangent. Keep late
                // strokes on hanging tails from forcing the brush underfoot.
                float available=Max(0,p.y-.091f);
                if(displacement.y<0)
                {
                    float limit=-displacement.y*available/(available-displacement.y);
                    displacement.z+=(-displacement.y-limit)*.56f;
                    displacement.y=-limit;
                }
                return (p+displacement,fold);
            }
            var current=Station(0);
            var last=current.center;
            for(int i=0;i<=rings;i++)
            {
                var next=i==rings?current:Station(i+1);
                var (center,fold)=current;
                float t=i/(float)rings;
                if(brush || snow)centers[i]=center;
                if(brush)frames[i]=fold;
                var tangent=(next.center-last).normalized;
                last=center;
                current=next;
                if(tangent.sqrMagnitude<.1f)tangent=Vector3.forward;
                wide=Vector3.ProjectOnPlane(wide,tangent);
                if(wide.sqrMagnitude<.0001f)
                    wide=Vector3.Cross(tangent,Abs(tangent.y)>.8f?Vector3.forward:Vector3.up);
                wide.Normalize();
                float f=fold.Turn*(brush?.36f:plume?.34f:.94f);
                var axis=wide*Cos(f)+Vector3.Cross(tangent,wide)*Sin(f);
                var normal=Vector3.Cross(tangent,axis);
                var radius=profile(t);
                if(brush || plume)
                    radius=TrainSection(art,brush,display!=0,t,side,phase,width,radius);
                var skin=binding(t);
                float fan=fold.Amount,change=fold.Path;
                float scallop=Sin(11*t+phase);
                float zig=Asin(Sin(18*t+.52f*phase));
                float leaf=Sin(7*t+3*side);
                float wash=Sin(9*t-5*side);
                float thickness=art.Path switch {
                    AspectBranch.Glacier=>1.57f,AspectBranch.Snowfall=>1.34f,
                    AspectBranch.Caldera=>1.29f,AspectBranch.Aurora=>.56f,
                    AspectBranch.Orchard=>.71f,AspectBranch.Briar=>1.12f,_=>1
                };
                float age=.184f+.467f*t+.079f*wave;
                float cover=Max(art.RootDye(Lerp(from,to,t)),Ease(.026f,.253f,t)*(.181f*progress+.819f*fan));
                int row=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*2*PI/sides;
                    float x=Cos(a),y=Sin(a),edge=Abs(x);
                    float rim=Ease(.69f,.99f,edge);
                    float keel=1-Ease(.02f,.29f,edge);
                    float ridge=Sign(y)*(1-edge);
                    float split=Sin(13*t+phase-1.4f*edge);
                    float curl=Cos(3*a-9*t+phase);
                    float facet=Abs(Cos(a*3));
                    float peak=.5f+.5f*Cos(31*t+phase-3*x);
                    float cup=0,flare=1,shape=y;
                    float value;
                    switch(art.Family)
                    {
                        case Aspect.Fire:
                            flare=1+.23f*split*x;
                            cup=.31f*scallop;
                            value=age+.18f*split+.26f*keel-.11f*rim;
                            break;
                        case Aspect.Frost:
                            shape=.58f*y+.74f*ridge;
                            flare=.922f+.155f*facet;
                            value=age+.239f*facet+.18f*rim-.096f*Sin(t*22+x);
                            break;
                        case Aspect.Bloom:
                            flare=1+.149f*curl;
                            cup=.51f*Sin(PI*t);
                            value=age+.15f*leaf+.222f*keel+.134f*rim;
                            break;
                        case Aspect.Storm:
                            flare=1+.177f*curl;
                            cup=.366f*leaf;
                            value=age+.194f*curl+.153f*Sin(t*12+3*x+phase);
                            break;
                        case Aspect.Moon:
                            cup=.41f*wash;
                            flare=1-.164f*scallop*x;
                            value=age+.236f*rim+.198f*Cos(x*3+wash);
                            break;
                        default:
                            cup=.29f;
                            flare=1+.124f*facet;
                            value=age+.19f*keel+.23f*rim+.096f*scallop;
                            break;
                    }
                    if(change>0)
                    {
                        float pigmentStop,lip=0,contour=1,section=y;
                        switch(art.Path)
                        {
                            case AspectBranch.Phoenix:
                                contour=1+.377f*split*x;
                                lip=.46f*scallop;
                                pigmentStop=.11f+.53f*t+.167f*split+.361f*(1-Ease(.06f,.49f,Abs(x+.34f*scallop)));
                                break;
                            case AspectBranch.Caldera:
                                section=.38f*y+1.35f*ridge;
                                contour=.93f+.16f*facet;
                                lip=-.46f;
                                float fault=1-Ease(.05f,.28f,Abs(x-.25f*zig));
                                pigmentStop=.079f+.111f*t+.062f*facet+.72f*Max(fault,Pow(peak,7));
                                break;
                            case AspectBranch.Glacier:
                                section=.13f*y+1.34f*ridge;
                                lip=-.51f;
                                contour=.904f+.13f*facet-.224f*x*Ease(.58f,1,t);
                                pigmentStop=.12f+.361f*t+.149f*x+.193f*facet+.227f*rim+.213f*Ease(.43f,.56f,t+.18f*x);
                                break;
                            case AspectBranch.Snowfall:
                                contour=1+.074f*Cos(28*t+phase);
                                lip=.25f*split;
                                pigmentStop=snow?.56f+.15f*t+.12f*rim+.069f*wave:
                                    .256f+.568f*Ease(.19f,.836f,t-.16f*curl)+.146f*rim+.083f*wave;
                                break;
                            case AspectBranch.Orchard:
                                lip=1.08f*Sin(PI*t);
                                contour=1-.24f*leaf*x;
                                pigmentStop=.22f+.51f*Ease(.32f,.841f,t-.18f*edge)+.286f*rim+.084f*leaf;
                                break;
                            case AspectBranch.Briar:
                                // The barb is a peaked fold of the woody edge.
                                float thorn=Pow(peak,6)*rim;
                                contour=.916f+.147f*curl+.84f*thorn;
                                section=.37f*y+.98f*ridge;
                                lip=.336f*zig;
                                pigmentStop=.167f+.237f*t+.138f*curl+.54f*thorn+.189f*keel;
                                break;
                            case AspectBranch.Tempest:
                                contour=1+.32f*leaf*x;
                                section=y*(1+.36f*curl);
                                lip=.81f*wash;
                                pigmentStop=.191f+.35f*t+.209f*curl+.26f*Sin(9*t+phase+3*x)+.132f*rim;
                                break;
                            case AspectBranch.Lightning when brush:
                                // A narrow copper seam in the dark sheath
                                // turns white-hot as it reaches the tip.
                                float seam=Pow(Max(0,Cos(2*a-3*t+.35f*zig)),9);
                                pigmentStop=.12f+.21f*t+.34f*seam+.68f*Ease(.83f,.974f,t);
                                break;
                            case AspectBranch.Lightning:
                                contour=1-.26f*x*zig;
                                section=.38f*y+.91f*ridge;
                                lip=.52f*zig;
                                pigmentStop=.143f+.211f*t+.679f*(1-Ease(.09f,.412f,Abs(x-.43f*zig)))+.26f*rim;
                                break;
                            case AspectBranch.Aurora:
                                contour=1+.229f*x*wash;
                                lip=.991f*leaf;
                                pigmentStop=.348f+.216f*t+.26f*Sin(8*t-6*side+2*x)+.248f*rim;
                                break;
                            case AspectBranch.Eclipse:
                                contour=.9f+.15f*curl;
                                lip=-.39f*scallop;
                                pigmentStop=.063f+.077f*curl+.082f*t+.571f*rim+.123f*keel;
                                break;
                            case AspectBranch.Daybreak:
                                lip=.617f*Sin(PI*t);
                                contour=1+.139f*x*leaf;
                                pigmentStop=.167f+.46f*t+.243f*keel+.27f*Ease(.52f,.79f,t-.24f*edge)+.108f*wash;
                                break;
                            default: // Starfall
                                lip=-.29f;
                                contour=.935f+.109f*facet;
                                float light=1-Ease(.051f,.413f,Abs(x-.2f*leaf));
                                pigmentStop=.167f+.253f*t+.451f*light+.334f*Ease(.81f,.969f,t)+.084f*wave;
                                break;
                        }
                        value=Lerp(value,pigmentStop,change);
                        cup=Lerp(cup,lip,change);
                        shape=Lerp(shape,section,change);
                        flare=Lerp(flare,contour,change);
                    }
                    float stretch=Lerp(1,flare,fan);
                    if(plume)
                    {
                        float comb=Pow(.5f+.5f*Cos(t*69+phase+Sign(x)),5);
                        stretch*=1-rim*comb*(.071f+.137f*fan)*(1-.73f*display);
                        value+=.125f*keel;
                    }
                    if(brush)stretch*=1+(.058f+.046f*fan)*Cos(6*a+t*8+phase);
                    float acrossWidth=x*(brush || plume?Lerp(1,fold.Breadth,.31f):fold.Breadth)*radius.x*stretch;
                    float depth=Lerp(y,shape,fan)*radius.y*Lerp(1,thickness,change)*stretch;
                    depth+=fan*cup*x*x*radius.x*(brush?.38f:.51f);
                    var point=center+axis*acrossWidth+normal*depth;
                    var natural=pigment(t,brush?a:x);
                    if(display!=0)
                    {
                        // The eye grows in the vane. Its dark heart stays
                        // legible across the light families and the outer
                        // ring fades into the barbs as they turn edge-on.
                        float eye=Sqrt(1.54f*x*x+Pow((t-.766f)/.094f,2));
                        float iris=.05f+.9f*Ease(.24f,.52f,eye)*(1-Ease(.58f,.83f,eye));
                        value=Lerp(value,iris,1-Ease(.8f,1.11f,eye));
                    }
                    var color=Mix(natural,art.Paint(Clamp01(value)),cover);
                    mesh.Point(point,color,skin,finish,x,y,t);
                }
                if(i>0)mesh.Band(row-sides,sides);
                if(i==0 && radius.sqrMagnitude<.000001f)mesh.Pole(row,sides,-tangent);
                if(i==rings)mesh.Pole(row,sides,tangent);
            }
            DetailRange(first,detail,grain,sway,from,to);
            if((brush || plume) && art.Path==AspectBranch.Aurora)
            {
                PolarLine(first,rings,sides,phase,brush?.154f:.098f);
                if(display==0)PolarLine(first+sides/2,rings,sides,phase+2.1f,brush?.093f:.078f);
            }
            if(brush)BrushStock(first,rings,sides);
            if(brush)BrushGuards(art,first,rings,sides,centers,frames,binding,width,grain,sway);
            if(snow)SnowBarbs(art,first,rings,sides,centers,binding,width,grain,sway);
        }

        // Grow fine barbs from both edges of the feather. Each one follows
        // the parent quill's own centerline, joints and surface clock.
        void SnowBarbs(TailArt art,int first,int rings,int sides,Vector3[] centers,
            Func<float,Skin> bind,float width,float grain,float sway)
        {
            for(int flank=0;flank<2;flank++)
            for(int j=0;j<24;j++)
            {
                int start=mesh.Count;
                int from=4+j*2+flank;
                int to=Min(rings,from+8+(j*7+flank)%9);
                float phase=4.71f*grain+2.39996f*j+3.7f*flank;
                float growth=art.At(from/(float)rings);
                float length=width*growth*(.57f+.82f*Repeat(j*.618f+grain,1));
                int edge=first+flank*(sides/2);
                Vector3 Path(float f)
                {
                    float station=Lerp(from,to,f);
                    int k=Min(rings-1,(int)station);
                    var axis=Vector3.Lerp(centers[k],centers[k+1],station-k);
                    var rim=Vector3.Lerp(mesh.Position(edge+k*sides),mesh.Position(edge+(k+1)*sides),station-k);
                    // The last ring closes to a pole. Carry its preceding
                    // edge direction through the tip instead of flipping.
                    var outwards=(k==rings-1?mesh.Position(edge+k*sides)-centers[k]:rim-axis).normalized;
                    var tangent=(centers[k+1]-centers[k]).normalized;
                    var bend=Vector3.Cross(tangent,outwards);
                    float wave=Sin(f*PI*.86f);
                    return Vector3.Lerp(axis,rim,.59f+.29f*growth)+length*(outwards*(wave+.48f*f)
                        +bend*(f*.49f*Cos(phase)+wave*.31f*Sin(phase+f*4)));
                }
                mesh.Tube(Path,f=>new Vector2(1,.53f)*(width*growth*(.063f+.021f*Cos(phase))*
                        Pow(1-f,.84f)),f=>art.Paint(.61f+.29f*f+.082f*Sin(phase)),
                    f=>bind(Lerp(from,to,f)/rings),Finish.Feather,9,5);
                DetailRange(start,Detail.TailPlume,grain,sway,from/(float)rings,to/(float)rings);
            }
        }

        // Each guard grows out of the brush's own surface. Trace a meridian
        // through its actual deformed vertices, sharing the same bones and
        // shader clock as the fur. Roots are buried beneath the coat.
        void BrushGuards(TailArt art,int first,int rings,int sides,Vector3[] centers,TailFold[] frames,
            Func<float,Skin> binding,float width,float grain,float sway)
        {
            const int facets=6;
            for(int j=0;j<12;j++)
            {
                int sector=(j*7+FloorToInt(grain*5))%sides;
                int from=6+j*2;
                int to=Min(rings-1,from+16+j%4);
                float varied=Sin(j*7.13f+grain*PI);
                int start=mesh.Count;
                for(int i=from;i<=to;i++)
                {
                    float t=i/(float)rings;
                    float f=(i-from)/(float)(to-from);
                    float curl=Sin(PI*f);
                    var core=centers[i];
                    var rim=mesh.Position(first+i*sides+sector);
                    var radial=(rim-core).normalized;
                    var tangent=(centers[i+1]-centers[i-1]).normalized;
                    var across=Vector3.Cross(tangent,radial).normalized;
                    float amount=frames[i].Amount;
                    float dye=Max(art.RootDye(t),amount);
                    float change=frames[i].Path;
                    var (raise,comb)=art.Path switch {
                        AspectBranch.Phoenix=>(.47f,.44f*Sin(6*t+varied)),
                        AspectBranch.Caldera=>(.19f,.11f),
                        AspectBranch.Glacier=>(.36f,.24f*varied),
                        AspectBranch.Snowfall=>(.22f,.13f*varied),
                        AspectBranch.Orchard=>(.37f,.21f*varied),
                        AspectBranch.Briar=>(.59f,-.22f),
                        AspectBranch.Tempest=>(.26f,.55f),
                        AspectBranch.Lightning=>(.39f,.36f*Asin(Sin(13*t+grain))),
                        AspectBranch.Aurora=>(.29f,.51f*Sin(6*t-4*grain)),
                        AspectBranch.Eclipse=>(.39f,.64f*Sin(8*t+varied)),
                        AspectBranch.Daybreak=>(.3f,.22f*varied),
                        _=>(.25f,.11f)
                    };
                    float relief=Lerp(.153f+.191f*amount,raise,change);
                    float height=relief*(.3f*curl+f*f)-.32f*(1-f);
                    float sweep=Lerp(.18f*varied,comb,change)*f;
                    float tuft=Min(width,Vector3.Distance(core,rim)*1.15f);
                    var center=rim+tuft*(radial*height+across*sweep);
                    float radius=tuft*.26f*Pow(1-f,.62f)*(.67f+.71f*curl);
                    var skin=binding(t);
                    int row=mesh.Count;
                    for(int k=0;k<facets;k++)
                    {
                        float a=2*PI*k/facets;
                        float x=Cos(a),y=Sin(a);
                        var point=center+radius*(across*x-radial*(.62f*y));
                        float stop=.26f+.47f*t+.17f*f+.1f*varied-.17f*y;
                        if(art.Path is AspectBranch.Eclipse or AspectBranch.Caldera)
                            stop=Lerp(stop,.12f+.59f*Pow(f,4)+.21f*x*x,change);
                        if(art.Path==AspectBranch.Lightning)
                            stop=Lerp(stop,.12f+.29f*t+.18f*f,change);
                        var tint=Mix(BrushColor(t,sector*PI*2/sides),art.Paint(Clamp01(stop)),dye);
                        int id=mesh.Point(point,tint,skin,Finish.Hair,x,y,f);
                        mesh.BlendNormal(id,radial,.31f);
                    }
                    if(i>from)mesh.Band(row-facets,facets);
                    if(i==to)mesh.Pole(row,facets,tangent);
                }
                DetailRange(start,Detail.TailFiber,grain,sway,from/(float)rings,to/(float)rings);
            }
        }
    }
}
