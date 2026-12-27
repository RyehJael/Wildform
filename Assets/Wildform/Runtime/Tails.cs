using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int TailRings=56;
        TailArt tailArt;
        float tailScale,tailExtension,tailReach;
        readonly List<(int[] joints, float offset)> tailFan = new();
        float BrushCoverage=>genes[Modifier.TuftSize]==-10?0:genes[Modifier.BrushLength]/20f;
        float BrushLength => 1.23f+1.69f*L(Trait.SpiritTails);
        float CrescentLength => .76f+1.03f*L(Trait.CrescentTail)+1.07f*L(Branch.FlukeTail);

        float TailJoin()
        {
            var kind = genes.Equipped(Slot.Tail);
            if (!kind.HasValue) return rear;
            // Reserve the hind limb's full range of motion on stocky builds.
            float reserve = HasLegs ? .103f : 0;
            if(kind==Trait.FanTail)reserve+=.12f*L(Trait.Haunches);
            // Turn a swimmer's broad, rounded rump into a gradually tapering
            // peduncle before its meridians begin to close into a ball.
            if(kind==Trait.ForkedTail && !HasLegs)
                return rear-Lerp(.246f,.72f*(rear-rump),L(Trait.ForkedTail));
            // The hind columns sweep back alongside a carried tail. Give
            // them the same clearance as raised haunches, even at full stride.
            float carried=kind==Trait.TaperTail && Has(Trait.Pillars)
                ? Ease(1,2,genes.Scale(Proportion.TailLength)) : 0;
            reserve+=.096f*Max(L(Branch.StoutStride),carried);
            if(kind==Trait.TuftTail)reserve+=.151f*L(Branch.CatStride)*L(kind.Value);
            if (Has(Trait.Tentacles) && kind==Trait.SpadeTail) reserve+=.048f;
            return rear - .23f - .135f*L(kind.Value) + reserve;
        }

        void ShapeTail(float join)
        {
            if(Has(Trait.ForkedTail))return;
            float shorten=Min(1,tailScale);
            float bend=genes[Modifier.TailCurve]*.058f;
            float spread=genes.Scale(Modifier.TailSpread);
            float plane=(genes[Modifier.TailPlane]-genes.Default(Modifier.TailPlane))*5;
            if(shorten==1 && bend==0 && plane==0 && spread==1)return;
            bool fluke=Has(Branch.FlukeTail);
            bool fish=Has(Trait.CrescentTail) || Has(Trait.FanTail);
            var seat=new Vector3(0,AxisY(join),join);
            float span=Max(.24f,tailReach);
            Vector3 Map(Vector3 point)
            {
                var v=point-seat;
                if(v.z<=0)return point;
                float u=v.z/span;
                if(fish)
                {
                    // The tail plane is relative to the native foil. Twist the
                    // peduncle gradually so the blade and all its trim turn as one.
                    float fan=Lerp(1,spread,Ease(.25f,.68f,u));
                    if(fluke)v.x*=fan;
                    else v.y*=fan;
                    if(plane!=0)v=Quaternion.AngleAxis(plane*Ease(.074f,.55f,u),Vector3.forward)*v;
                }
                else v.x*=Lerp(1,spread,Ease(0,.39f,u));
                float t=Clamp01(u);
                v.z*=shorten;
                if(bend!=0)
                {
                    // Integrate a circular centerline and track its terminal
                    // tangent with the blade, plume tips and secondary bones.
                    float angle=bend*t;
                    float radius=span*shorten/bend;
                    float extra=Max(0,v.z-span*shorten);
                    float y=v.y;
                    v.y=radius*(1-Cos(angle))+y*Cos(angle)+extra*Sin(angle);
                    v.z=radius*Sin(angle)-y*Sin(angle)+extra*Cos(angle);
                }
                return seat+v;
            }
            ShapeRange(tailStart,mesh.Count,Map);
        }

        // The tail silhouettes all inherit the same pelvis ring, normals, pigment
        // field and bone chain. Secondary plumes branch from inside this collar.
        void TailLoft(float join, int sides)
        {
            Trait kind = genes.Equipped(Slot.Tail).Value;
            float rank = L(kind);
            float spikes=L(Branch.SpikedTail), stretched=L(Branch.ElongatedTail), club=L(Branch.ClubTail);
            float spear=L(Branch.SpearTail), paddle=L(Branch.PaddleTail);
            float sprawl=L(Branch.Sprawl);
            var aspect=genes.AspectOf(kind);
            var art=tailArt=new TailArt(genes,kind);
            if(kind==Trait.ForkedTail) { BuildForkedTail(join,sides); return; }
            float power=art.Strength;
            bool hair=kind is Trait.PlumeTail or Trait.SpiritTails;
            bool foil=kind is Trait.CrescentTail or Trait.FanTail;
            float mature=Ease(.2f,1,rank);
            float plume=spikes+stretched+club+spear+paddle==0 ? mature*(1-.77f*power) : 0;
            bool magic=Has(Branch.FlameTail) || Has(Branch.FrostTail);
            bool lowTuft=kind==Trait.TuftTail && Has(Branch.LongStride) && !magic;
            float sting=L(Branch.Stinger), rattle=L(Branch.Rattle);
            float fan=L(Branch.EyeFan), flame=L(Branch.FlameTrain);
            bool hanging = kind==Trait.TaperTail && Has(Trait.Pillars) && !Has(Trait.Sinuous) && sting+rattle==0;
            tailScale=genes.Scale(Proportion.TailLength);
            // A short switch hangs between the hocks. A long counterweight
            // grows a muscular base and is carried clear of the ground.
            float carry=hanging?Ease(1,2,tailScale):0;
            bool raised = kind==Trait.SpadeTail && Has(Trait.Tentacles);
            Vector3 seat = new(0,AxisY(join),join);
            float girth = (.42f+.175f*rank)*width*(1-.157f*carry);
            float length = kind switch
            {
                Trait.TaperTail => hanging ? Lerp(.72f+.34f*rank,1.1f+2.42f*rank,carry) : 1.1f+2.42f*rank,
                Trait.CrescentTail => CrescentLength,
                Trait.FanTail => .434f+.28f*rank,
                Trait.SpiritTails => BrushLength,
                Trait.SilkenTail => .65f+1.094f*rank,
                Trait.TuftTail when lowTuft => 1.19f+.41f*rank,
                Trait.TuftTail => .79f+1.743f*rank,
                Trait.PlumeTail when fan>0 => 2.016f+1.788f*fan,
                Trait.PlumeTail => 1.036f+1.234f*rank+2.483f*flame,
                Trait.SpadeTail => 1.02f+2.85f*rank,
                _ => .52f+1.62f*rank+4.482f*stretched+.476f*spikes+.682f*club+1.967f*spear+2.48f*paddle
            };
            // Contract the completed rig for shorter tails. A negative
            // extension would invert the collar and strand the terminal foil.
            tailExtension=length*Max(0,tailScale-1);
            tailReach=length+tailExtension;
            TailRings=56+RoundToInt(4*tailExtension);
            if(power>0 && kind is Trait.SpadeTail or Trait.TaperTail or Trait.Tail)
                TailRings+=kind==Trait.SpadeTail || stretched+paddle>0?76:28;
            if(Has(Branch.FlukeTail))
            {
                WhaleTail(seat,sides,length+tailExtension,L(Branch.FlukeTail),aspect,power);
                return;
            }
            // The dock emerges near the sacrum and carries the weight of
            // the fall. A hairless, tufted tail instead flexes up at its tip.
            float fall=Min(2.46f,seat.y-.21f)*(.47f+.452f*rank);
            float pendant=Max(.37f,seat.y-.838f)*(.161f+.839f*Pow(rank,1.21f));
            float cat=L(Branch.CatStride);
            float tipCurl=genes[Modifier.TipCurl]*.112f;
            float tuftSize=(10+genes[Modifier.TuftSize])*.1f;
            float brush=BrushCoverage;
            Vector3 Tufted(float t)
            {
                var high=new Vector3(.46f*Sin(t*PI*1.86f)*t,
                    -.372f*t-.323f*Sin(PI*t*1.713f)+.416f*t*t,length*(t+.097f*Sin(PI*t)));
                // The tail hangs behind the hocks with a small upswept brush.
                float drop=Max(0,seat.y-.745f)*(.46f+.54f*rank);
                var low=Curve(Vector3.zero,new Vector3(0,-.083f,.459f*length),
                    new Vector3(-.19f,-1.49f*drop,.261f*length),
                    new Vector3(.36f,-.875f*drop,.763f*length),t);
                return seat+Vector3.Lerp(high,low,cat);
            }
            Vector3 Shaft(float t)
            {
                float bow = Sin(PI*t);
                // Let an undulating body rest its taper against the ground.
                float drop = (seat.y-floor-.058f-.89f*girth*(1-.92f*t))*Ease(.08f,.63f,t);
                Vector3 p=kind switch
                {
                    Trait.TaperTail when hanging => seat + Vector3.Lerp(
                        new Vector3(.09f*Sin(PI*t*1.5f),-(seat.y-.16f)*(.53f+.44f*rank)*t*t,length*(t+.106f*bow)),
                        new Vector3(.39f*t*Sin(PI*t*1.72f),-.38f*(seat.y-floor)*Ease(.12f,.97f,t),length*t),carry),
                    Trait.TaperTail when sting>0 => StingerArc(seat,t,sting),
                    Trait.TaperTail when rattle>0 => seat+new Vector3(.342f*Sin(4.87f*t)*t,
                        (.42f+1.113f*rattle)*t*t*t-.49f*L(Trait.Sinuous)*drop*(1-t),length*(t-.164f*t*t*t)),
                    // Concentrate curvature in the thin end. Bending the thick
                    // base too sharply folds the inner rings into one another.
                    Trait.TaperTail => seat + new Vector3((.06f+.37f*rank)*Sin(t*PI*2.14f-.27f)*t*t,
                        .034f*bow-L(Trait.Sinuous)*drop+mature*.163f*Sin(PI*2.33f*t)*t*(1-L(Trait.Sinuous)), length*t),
                    Trait.CrescentTail or Trait.FanTail => seat + Vector3.forward*(length*t),
                    Trait.SilkenTail => seat+new Vector3(.14f*Sin(t*PI*1.64f)*t,
                        .48f*Sin(PI*t)-fall*Ease(.18f,1.12f,t),length*(t+.086f*Sin(2*PI*t))),
                    Trait.TuftTail when lowTuft => seat+Curve(Vector3.zero,
                        new Vector3(0,.018f,.366f+.187f*rank),
                        new Vector3(-.055f,-pendant*.584f,.424f+.253f*rank),
                        new Vector3(.067f*rank,-pendant,.466f+.32f*rank),t),
                    Trait.TuftTail => Tufted(t),
                    Trait.SpiritTails => BrushCurve(seat,length,0,t),
                    Trait.PlumeTail when fan>0 => DisplayCurve(seat,length,0,t,false),
                    Trait.PlumeTail => StreamerCurve(seat,length,0,t,flame),
                    Trait.SpadeTail => seat + new Vector3(-.351f*rank*Sin(PI*1.716f*t)*t,
                        (raised?.114f:-.43f)*bow+.113f*length*t*t,length*t),
                    Trait.Tail when spear>0 => seat+new Vector3(
                        -.245f*spear*Sin(4.7f*t)*t,
                        Min(.69f,.38f*seat.y)*(-.64f*Ease(.08f,.68f,t)+.414f*t*t*t),length*t),
                    Trait.Tail when paddle>0 => seat+new Vector3(
                        (.209f+.463f*paddle)*Sin(4.69f*t)*t*t,
                        -(seat.y-.172f)*((.556f-.352f*sprawl)*Ease(.059f,.731f,t)+
                            .352f*sprawl*Ease(.017f,.417f,t)+.444f*t),length*t),
                    Trait.Tail when stretched>0 => seat+new Vector3(
                        (-.231f+stretched*1.069f*Sin(PI*t*2-.491f))*t*t,
                        (1.352f+.39f*stretched)*t*t-.174f*bow+.398f*stretched*Sin(t*PI*2.436f)*t,
                        length*(t+.017f*bow)),
                    Trait.Tail when spikes+club>0 => seat+new Vector3(-.158f*t*t,
                        (.61f-.232f*Max(spikes,club))*t-.119f*bow,length*t),
                    _ => seat + new Vector3(-.18f*rank*t*t,
                        length*t*t*(.38f+.29f*rank)-.09f*bow+.117f*plume*Sin(PI*2.5f*t)*t,
                        length*(t+.10f*bow-.13f*t*t*t-.071f*t*t*plume))
                };
                if(power>0 && !foil && !hair)
                {
                    if(kind is Trait.SilkenTail or Trait.TuftTail)
                        p=FallPosture(kind,art,p,seat,length,t);
                    else if(spikes+spear+club>0)p=ArmoredArc(art,p,seat,length,t);
                    else if(sting+rattle>0)p=SentinelArc(art,p,seat,length,t);
                    else if(stretched+paddle>0)p=SailArc(art,p,seat,length,t,paddle>0);
                    else
                        p=SpineGesture(kind,art,p,seat,length,t,hanging);
                }
                p.z+=tailExtension*(kind==Trait.FanTail?Min(1,t/.76f):t);
                if(hair && power>0)p=TrainCenter(kind,art,seat,length,t,p);
                return p;
            }
            // At extreme curls a displacement along Z folds the cross
            // sections back on one another. Continue the shaft's tangent
            // along a circle instead. Preserve the original mild settings.
            float tight=Ease(16,25,Abs(genes[Modifier.TipCurl]));
            var turn=tight>0?Shaft(.55f):Vector3.zero;
            var tangent=tight>0?Shaft(.551f)-turn:Vector3.forward;
            float entry=Atan2(tangent.y,tangent.z);
            Vector3 Path(float t)
            {
                var p=Shaft(t);
                if(tipCurl==0 || t<=.55f)return p;
                float angle=tipCurl*(t-.55f)/.45f;
                float radius=(length+tailExtension)*.45f/tipCurl;
                p.y+=radius*(1-Cos(angle));
                p.z+=radius*(Sin(angle)-angle);
                if(tight==0)return p;
                // Use a little more of the arc for the tightest curl. The
                // brush still needs clearance on the inside of the bend.
                radius*=1+.13f*Ease(22,36,Abs(genes[Modifier.TipCurl]));
                float y=turn.y+radius*(Cos(entry)-Cos(angle+entry));
                float z=turn.z+radius*(Sin(angle+entry)-Sin(entry));
                return Vector3.Lerp(p,new Vector3(p.x,y,z),tight);
            }
            Vector2 Size(float t)
            {
                var radii=RawSize(t);
                if(brush>0)
                {
                    // Move the start of the brush toward the dock. Preserve
                    // the soft taper even when the tuft covers the whole tail.
                    float start=.84f-.82f*brush;
                    float plump=Ease(start-.024f,start+.148f,t);
                    float r=.093f*(1-.26f*t)+.103f*tuftSize*plump*(.68f+.34f*t);
                    radii=Vector2.Lerp(radii,Vector2.one*(r*Sqrt(Max(0,1-Pow(t,16)))),Ease(0,.6f,brush));
                }
                if(power>0)
                {
                    float growth=Ease(.04f,.62f,t);
                    float widthChange=art.Width(t)-1;
                    if(spikes+spear+club>0){radii=ArmoredSize(art,radii,t);growth*=.15f;}
                    else if(sting+rattle>0){radii=SentinelSize(art,radii,t);growth*=.15f;}
                    else if(stretched+paddle>0){radii=SailSize(art,radii,t,paddle>0);growth*=.12f;}
                    else if(kind is Trait.Tail or Trait.TaperTail)
                        radii=Vector2.Scale(radii,SpineGirth(kind,art,t));
                    if(kind==Trait.SpadeTail)widthChange*=.31f;
                    radii.x*=1+growth*widthChange;
                    radii.y*=1+growth*(.64f*widthChange+.058f*art.Wave(t));
                }
                return radii*genes.Scale(Modifier.TailThickness);
            }
            Vector2 RawSize(float t)
            {
                float taper = Sqrt(Max(.000001f,1-Pow(t,3)));
                switch (kind)
                {
                    case Trait.TaperTail when hanging:
                        float tuft = Ease(.686f,.841f,t)*(1-Ease(.843f,1,t));
                        return Vector2.Lerp(Vector2.one*(.036f+.051f*tuft)*(1-Ease(.912f,1,t)),
                            new Vector2(1,.91f)*(girth*(1-.91f*t)*Sqrt(1-Pow(t,6))),carry);
                    case Trait.TaperTail when sting>0:
                        return StingerSize(t,sting,girth);
                    case Trait.TaperTail when rattle>0:
                        return new Vector2(1,.92f)*(girth*(1-.89f*t)*Sqrt(1-Pow(t,8))*
                            (1-.43f*Ease(.56f,.78f,t)));
                    case Trait.TaperTail:
                        return new Vector2(1,.89f)*(girth*(1-.9f*t)*Sqrt(1-Pow(t,6)))*
                            (1+mature*(.145f*Rounded((t-.264f)/.161f)-.213f*Rounded((t-.731f)/.141f)));
                    case Trait.CrescentTail:
                        // The body narrows towards the peduncle while the fin
                        // recovers its full vertical span beyond the rump.
                        float tapering=.163f+.476f*Pow(1-t,1.86f);
                        return new Vector2(.78f,1)*(tapering*width*Sqrt(1-Pow(t,12)));
                    case Trait.FanTail:
                        float stalk=.104f+.06f*rank+.179f*(1-t)*(1-t);
                        return new Vector2(.57f,1)*(stalk*width*Sqrt(1-Pow(t,10)));
                    case Trait.SilkenTail:
                        return new Vector2(.14f,.135f)*(1+.263f*Sin(PI*t))*Sqrt(1-Pow(t,6))
                            *(1-.965f*power*Ease(.24f,.68f,t));
                    case Trait.TuftTail when lowTuft:
                        return Vector2.one*((.132f-.058f*rank)*(1-.373f*t)+.047f*tuftSize*Ease(.734f,.922f,t))*Sqrt(1-Pow(t,23));
                    case Trait.TuftTail:
                        return new Vector2(.102f,.099f)*(1-.381f*t+.754f*tuftSize*Exp(-Pow((t-.916f)/.061f,2)))*Sqrt(1-Pow(t,28));
                    case Trait.SpiritTails when aspect!=Aspect.None:
                    case Trait.PlumeTail when aspect!=Aspect.None:
                        return Vector2.one*(.16f*(1-t)*Sqrt(1-t*t));
                    case Trait.SpiritTails:
                        return BrushSize(length,t);
                    case Trait.PlumeTail when fan>0:
                        return DisplayProfile(t,fan,false);
                    case Trait.PlumeTail:
                        return new Vector2(.185f+.062f*flame,.071f)*(.71f+.35f*rank)*PlumeWidth(t);
                    case Trait.SpadeTail when aspect!=Aspect.None:
                        return CarvedSpade(t,rank,raised,art);
                    case Trait.SpadeTail:
                        float point = Min(1,(1-t)/.218f);
                        float core = (.087f+.397f*Pow(1-t,1.59f))*point;
                        float flare = Ease(.756f,.835f,t)*Pow(Clamp01((1-t)/.166f),1.31f);
                        return new Vector2(core+.052f*flare*mature,core+(.124f+.213f*rank)*flare)*(raised ? .82f+.18f*t : 1);
                    case Trait.Tail when club>0:
                        return ClubSize(t,club);
                    case Trait.Tail when spear>0:
                        float pad=.041f*Exp(-Pow((t-.837f)/.102f,2));
                        return new Vector2(1,.94f)*((.12f+(.304f+.168f*spear)*width*Pow(1-t,1.31f)+pad)*Sqrt(1-Pow(t,22)));
                    case Trait.Tail when paddle>0:
                        // The powerful caudal muscles narrow laterally first.
                        // A deep vertical edge at the tip pushes against water.
                        return new Vector2(width*(.455f+.21f*paddle)*Pow(1-t,1.69f)+.022f,
                            height*(.53f+.124f*paddle)*Pow(1-t,.933f)+.037f)*Sqrt(1-Pow(t,16));
                    case Trait.Tail when spikes>0:
                        float boss=Ease(.417f,.727f,t)*Sqrt(1-Pow(t,14));
                        return new Vector2(1,.904f)*((.329f-.18f*t)*taper+(.161f+.119f*spikes)*boss);
                    default:
                        return new Vector2(1,1.07f)*((.20f+.189f*rank)*(1-.329f*t+.28f*Sin(PI*t))*taper)*
                            (1+plume*(.387f*Rounded((t-.687f)/.213f)-.171f*Rounded((t-.32f)/.154f)));
                }
            }

            tail[0] = hip;
            for (int i = 1; i < tail.Length; i++)
                tail[i] = Joint("Tail "+i,Path((i-.7f)/tail.Length),tail[i-1]);
            tailStart = mesh.Count;

            // A cubic joins each meridian to the rump at matching position and
            // tangent. Keep its length in model units even on a short tail.
            float blend = Clamp(.54f/length,stretched+spear+paddle>0?.094f:.204f,.63f);
            blend=Max(2f/TailRings,blend/Max(1,tailScale));
            float speed = (Path(.001f).z-join)*1000;
            var origin = new Vector3[sides];
            var first = new Vector3[sides];
            var last = new Vector3[sides];
            var end = new Vector3[sides];
            var direction = new Vector2[sides];
            var edge = new TailSection(Path,Size(blend),blend);
            var next = new TailSection(Path,Size(blend+.004f),blend+.004f);
            for (int j=0;j<sides;j++)
            {
                float a = 2*PI*j/sides;
                var d = direction[j] = new Vector2(Cos(a),Sin(a));
                origin[j] = mesh.Position(tailStart-sides+j);
                // On muscular tails shorten the control lever along the same
                // tangent to avoid a hollow between the hips and the dock.
                float lever=spear+paddle>0?.512f:kind==Trait.TuftTail?1-.34f*cat:1;
                lever*=1-.66f*carry;
                first[j] = origin[j]+(origin[j]-Surface(join-.004f,a))*(speed*blend/.012f)*lever;
                end[j] = edge.Point(d);
                last[j] = end[j]-(next.Point(d)-end[j])*(blend/.012f);
            }

            for (int i=1;i<=TailRings;i++)
            {
                float t=i/(float)TailRings;
                var profile=Size(t);
                float rootDye=art.RootDye(t);
                var axisPoint=power>0?Path(t):Vector3.zero;
                float upper=0,lower=0;
                if(power>0 && kind==Trait.SpadeTail && t>.58f)
                {
                    float scale=(.124f+.213f*rank)*genes.Scale(Modifier.TailThickness);
                    upper=BladeRelief(art,t,1)*scale;
                    lower=BladeRelief(art,t,-1)*scale;
                }
                else if(power>0 && stretched+paddle>0 && t>blend)
                {
                    float scale=Ease(blend,blend+.16f,t)*genes.Scale(Modifier.TailThickness);
                    upper=SailEdge(art,t,1,paddle>0)*scale;
                    lower=SailEdge(art,t,-1,paddle>0)*scale;
                }
                var section = new TailSection(Path,profile,t);
                Skin skin = Chain(tail,Ease(0,.29f,t)*t);
                int ring = mesh.Count;
                for (int j=0;j<sides;j++)
                {
                    var d = direction[j];
                    Vector3 p = t<blend ? Curve(origin[j],first[j],last[j],end[j],t/blend) : section.Point(d);
                    if(upper!=0 || lower!=0)
                    {
                        var plane=Vector3.Cross(section.Axis,Vector3.right).normalized;
                        float outside=d.y>0?upper:lower;
                        // A vertical paddle can be much deeper than its
                        // local bend radius. Keep the exposed lip from
                        // rolling back through the preceding ring.
                        if(paddle>0)plane=Vector3.Lerp(plane,Vector3.up,.86f*power);
                        p+=plane*(d.y*outside);
                    }
                    Color coat = Colors.Base;
                    switch(kind)
                    {
                        case Trait.TuftTail when magic:
                            coat=Mix(Colors.Base,Has(Branch.FlameTail)?Hex(0xff6c14):Hex(0x67e4ff),Ease(.553f,.977f,t));
                            break;
                        case Trait.Tail when spear+paddle>0:
                            float bar=t*(42+11*paddle)+1.8f*d.y+.22f*Sin(13*d.y);
                            float patch=Ease(.22f,.86f,Sin(bar))*Ease(.036f,.38f,t);
                            coat=Mix(coat,Colors.Ink,patch*(.237f+.302f*paddle));
                            coat=Mix(coat,Colors.Belly,.58f*Ease(-.435f,-.809f,d.y));
                            break;
                        case Trait.Tail when spikes+club>0:
                            coat=Mix(coat,Colors.Ink,Ease(.309f,.702f,t)*.7f);
                            coat=Mix(coat,Colors.Accent,.31f*Ease(.679f,.836f,t));
                            break;
                        case Trait.Tail:
                            coat = Mix(coat,Colors.Accent,Ease(.21f,.78f,t)*.64f);
                            float band=t+.041f*stretched*d.y+plume*.047f*Cos(6*PI*j/sides+9*t);
                            coat=Mix(coat,Colors.Ink,plume*.536f*Ease(.61f,.904f,Cos(band*30))*Ease(.138f,.463f,t));
                            coat=Mix(coat,Colors.Ink,.432f*stretched*Ease(.11f,.81f,Sin(47*band))*Ease(.185f,.49f,t));
                            coat = Mix(coat,Colors.Belly,Ease(.75f,.82f,band));
                            break;
                        case Trait.TuftTail when lowTuft:
                            coat=Mix(Colors.Base,Hex(0x351f18),Min(1,tuftSize)*Ease(.705f,.838f,t));
                            break;
                        case Trait.TuftTail:
                            coat=Mix(coat,Colors.Ink,Min(1,tuftSize)*Ease(.806f,.883f,t));
                            break;
                        case Trait.SilkenTail:
                            coat=HairTone(t,.5f);
                            break;
                        case Trait.SpiritTails:
                            coat = BrushColor(t,j*2*PI/sides);
                            break;
                        case Trait.TaperTail when hanging:
                            coat = Mix(Colors.Base,Colors.Ink,(1-carry)*Ease(.70f,.8f,t));
                            break;
                        case Trait.TaperTail when sting>0:
                            coat=StingerPigment(t,sting);
                            break;
                        case Trait.TaperTail when rattle>0:
                            coat=Mix(coat,Colors.Ink,Ease(.322f,.692f,t)*(.71f+.251f*Cos(t*61+1.6f*d.y)));
                            break;
                        case Trait.PlumeTail when fan>0:
                            coat=DisplayPigment(t,d.x,0);
                            break;
                        case Trait.PlumeTail:
                            coat = StreamerColor(t,d.x,flame);
                            break;
                        case Trait.SpadeTail:
                            coat = Mix(coat,Colors.Ink,Ease(.57f,.78f,t));
                            coat = Mix(coat,Colors.Ink,Ease(.745f,.846f,t)*.756f);
                            coat = Mix(coat,Colors.Glow,Ease(.816f,.99f,t)*(.59f+.41f*Abs(d.y)));
                            break;
                    }
                    if(power>0)
                    {
                        // Follow the same meridian down the whole tail. The
                        // keel, streaks and colour front move with the skin.
                        float a=2*PI*j/sides;
                        float flute=art.Flute(t,a);
                        if(t>blend)
                            p+=(p-axisPoint)*(flute*.093f*power*Ease(blend,blend+.19f,t));
                        var stop=.31f+.37f*t+.146f*d.y+.109f*flute;
                        float coverage=Ease(0,.27f,t)*(.22f+.78f*power)*
                            (.35f+.65f*Ease(.68f-.71f*power,1.08f-.82f*power,t));
                        coat=Mix(coat,art.Paint(stop),Max(rootDye,coverage));
                    }
                    // This central loft shares its first band with the body.
                    // Keep a single surface ID across those triangles, so the
                    // material cannot interpolate through the eye shader.
                    bool highlight = kind==Trait.SpiritTails || kind==Trait.SpadeTail || kind==Trait.PlumeTail || (lowTuft && brush==0) || sting>0;
                    mesh.Point(p,coat,skin,Finish.Coat,d.x,d.y,highlight ? -t : t);
                }
                mesh.Band(ring-sides,sides);
                if (i==TailRings) mesh.Pole(ring,sides,section.Axis);
            }

            void GuardHairs()
            {
                int firstHair=mesh.Count;
                // Short overlapping guard hairs broaden into a fox brush.
                for(int j=0;j<27*(genes[kind]-1);j++)
                {
                    float theta=j*2.39996f;
                    float t=.394f+.466f*Repeat(.3712f*j,1);
                    var slope=(Path(t+.006f)-Path(t-.006f)).normalized;
                    var axis=Vector3.Cross(slope,Vector3.right).normalized;
                    var normal=axis*Sin(theta)+Vector3.Cross(axis,slope)*Cos(theta);
                    var center=Path(t);
                    float w=Size(t).x;
                    var root=center+normal*(w*.836f);
                    var mid=center+normal*(w*(1.188f+.179f*plume))+slope*(w*.426f);
                    var tip=center+normal*w*(1.094f+.136f*plume-.336f*t)+slope*(w*(.714f+.324f*plume));
                    var across=Vector3.Cross(slope,normal);
                    var warm=Mix(Colors.Accent,Colors.Belly,Ease(.482f,.86f,t));
                    // As the ridges spread, the tuft sinks into the skin
                    // tip first. Keep each guard on its original joint.
                    if(power>0)
                    {
                        float absorb=Ease(.13f,.93f,power)*(.55f+.49f*t);
                        mid=Vector3.Lerp(mid,center+slope*.31f*w,absorb*.61f);
                        tip=Vector3.Lerp(tip,center+slope*.58f*w,absorb*.47f);
                        warm=Mix(warm,art.Paint(.57f+.26f*t),Ease(.07f,.7f,power));
                    }
                    mesh.Tube(u=>Curve(root,mid,tip,u),u=>new Vector2(.266f,.125f)*w*Pow(1-u,.716f),
                        u=>Mix(Colors.Base,warm,u),_=>Chain(tail,t),Finish.Down,8,6,across);
                }
                if(power>0 && mesh.Count>firstHair)
                {
                    DetailRange(firstHair,Detail.TailFiber,.24f,0,.39f,.93f);
                    Bud(kind,firstHair,Path(.54f));
                }
            }

            if(power>0)
            {
                bool bridge=foil || kind==Trait.TuftTail;
                DetailRange(tailStart,Detail.TailDock,bridge && art.Path==AspectBranch.Aurora?.5f:0);
                if(art.Path==AspectBranch.Aurora && !hair && !foil && kind!=Trait.SilkenTail)
                {
                    int lanes=kind==Trait.TuftTail?2:5;
                    for(int j=0;j<lanes;j++)
                        PolarLine(tailStart+7*sides+j*sides/lanes,TailRings-8,sides,j*2.4f,
                            (kind==Trait.Tail?.147f:kind==Trait.TuftTail?.048f:.088f)*rank);
                }
                if(foil)
                {
                    if(kind==Trait.FanTail)CaudalFan(Path(.76f),rank);
                    else AspectCrescent(Path(1),rank,art);
                }
                else if(hair || kind is Trait.SilkenTail or Trait.TuftTail)
                    TailLocks(kind,art,Path,Size,seat,length,rank);
                else
                {
                    TailRidges(kind,Path,Size,blend,sides,length+tailExtension);
                    if(kind==Trait.Tail && plume>0 && power<1 && !Has(Branch.KitePlates) && !Has(Branch.RidgeArmor))
                        GuardHairs();
                }
                return;
            }
            if(brush>0 && tuftSize>0)
                TailBrush(Path,Size,brush,tuftSize,blend);
            if(kind==Trait.FanTail)
            {
                CaudalFan(Path(.76f),rank);
                return;
            }
            if(kind==Trait.Tail)
            {
                // The branch owns the silhouette. A paddle keeps its tapered
                // caudal muscles and changes the scutes that ride on them.
                TailArmor(length+tailExtension);
                if(spear>0) Thagomizer(Path,Size,spear,true);
                else if(spikes>0) Thagomizer(Path,Size,spikes);
                else if(club>0) Osteoderms(Path,Size,club);
                else if(plume>0 && !Has(Branch.KitePlates) && !Has(Branch.RidgeArmor))
                {
                    GuardHairs();
                }
                return;
            }
            if(sting>0) VenomSpur(Path,Size,sting);
            else if(rattle>0) KeratinRattle(Path,rattle);
            else if(fan>0) DisplayFan(seat,length,fan);
            else if (kind==Trait.SpiritTails || kind==Trait.PlumeTail)
                TailBranches(kind,seat,length,rank);
            else if(magic) MagicTuft(Path);
            else if(kind==Trait.SilkenTail || kind==Trait.TuftTail && brush<.32f)
                TailHair(kind,Path,rank);
            else if (kind==Trait.CrescentTail)
                Crescent(Path(1),rank);
            else if(kind==Trait.TaperTail && !hanging && genes[kind]>=2)
            {
                // A flexible midline keel fades into the whip and bends at
                // the same stations as the shaft, including while slithering.
                int scutes=2*(genes[kind]-1);
                for(int j=0;j<scutes;j++)
                {
                    float u=(j+.5f)/scutes;
                    float t=.314f+.471f*u;
                    float h=Size(t).y;
                    var originPoint=Path(t)+Vector3.up*(h*.729f);
                    var point=originPoint+new Vector3(0,h*(.491f+.719f*mature),h*.792f);
                    mesh.Tube(v=>Curve(originPoint,originPoint+Vector3.up*h*.623f,point,v),
                        v=>new Vector2(.247f,.449f)*h*Pow(1-v,.813f),
                        v=>Mix(Colors.Base,Colors.Ink,.457f*v),_=>Chain(tail,t),Finish.Enamel,13,9);
                }
            }
            else if (kind==Trait.SpadeTail)
            {
                int count = 2+genes[kind];
                for(int i=0;i<count;i++)
                {
                    float t = Lerp(.31f,.68f,i/(float)(count-1));
                    Vector3 at = Path(t)+Vector3.up*(Size(t).y*.73f);
                    float h = (.119f+.134f*rank)*(1-.51f*i/count);
                    int start = mesh.Count;
                    mesh.Stem(at,at+Vector3.up*h*.83f,at+new Vector3(0,h,h*.65f),
                        .052f,0,Colors.Ink,Colors.Glow,Chain(tail,t),Finish.Enamel,8,8);
                    Bud(kind,start,at);
                }
            }
        }

        // The fan grows in pairs around a single central brush. Each branch
        // has its own rig; the stems begin inside the smooth shared tail root.
        static Vector3 BrushCurve(Vector3 seat,float length,float angle,float t)
        {
            float f=Sin(angle), h=Cos(angle);
            float stagger=Cos(angle*7.968f);
            float arc=length*(.941f+.106f*stagger);
            float curl=Sin(PI*t);
            float sideways=arc*f*(t+.163f*curl-.043f*Sin(PI*2*t));
            float rise=arc*(h*t+.156f*curl-.13f*Sin(PI*2*t))+.37f*t*t;
            float sweep=arc*(t+.081f*Sin(PI*t*2.06f))-.883f*h*t*t+.29f*f*t;
            // The broad, soft brushes close over each other near the base;
            // alternating backs and swept tips break the evenly spaced fan.
            return seat+new Vector3(sideways+.169f*Sin(t*PI*2.2f+angle)*t,
                rise+.31f*stagger*curl*t+.21f*t*t*t,
                sweep+.487f*Sin(PI*t)*h+.197f*Sin(angle*7.35f)*t);
        }

        static Vector2 BrushSize(float length,float t)
        {
            float swelling=.049f+.074f*Sin(PI*t)+.031f*Sin(PI*t*1.72f-.74f);
            float radius=length*swelling*(1-Ease(.631f,1,t))+.061f*Sin(PI*t);
            return new Vector2(radius,radius*1.154f);
        }

        Color BrushColor(float t,float a)
        {
            var copper=Mix(Hex(0xc3421f),Colors.Accent,.35f);
            var coat=Mix(Colors.Base,copper,.822f*Ease(.027f,.498f,t));
            var cream=Mix(Colors.Belly,Colors.Glow,.083f);
            float point=t+.021f*Cos(a*5+1.7f*t)+.007f*Sin(a*13);
            coat=Mix(coat,Colors.Ink,.403f*Ease(.474f,.619f,point));
            return Mix(coat,cream,Ease(.686f,.788f,point));
        }

        static float PlumeWidth(float t)
        {
            float eye=Ease(.456f,.732f,t)*(1-Ease(.723f,.951f,t));
            return Pow(Max(.00001f,Sin(PI*t)),.61f)*(.95f+.352f*eye-.214f*Sin(PI*t*2));
        }

        Vector3 StreamerCurve(Vector3 seat,float length,float spread,float t,float flame)
        {
            float edge=Abs(spread);
            float curl=Sin(PI*t*2.376f+.951f*edge);
            float y=.075f*t+.126f*curl*t+.171f*t*t-edge*t*.197f;
            // Leave a little air between the upper train and the paired vanes.
            // Unraised hips send the vanes up instead of curling under the belly.
            y-=(.041f+.073f*edge)*Sin(PI*t);
            float lowHips=1-Ease(.045f,.544f*LimbScale,floor);
            y+=lowHips*(.124f*t+.028f*Sin(PI*t));
            float basic=(.107f+.106f*lowHips)*t+.105f*t*t-.13f*edge*t;
            if(Has(Branch.HoverWings))basic-=.434f*L(Branch.HoverWings)*t;
            y=Lerp(basic,y,flame);
            return seat+new Vector3(length*spread*t*(.462f+.074f*curl),
                length*y,length*t*(1-.298f*edge*edge));
        }

        Color StreamerColor(float t,float side,float flame)
        {
            float line=t-.089f*Abs(side);
            var pigment=Mix(Colors.Base,Colors.Accent,Ease(0,.45f,t));
            if(flame==0)
            {
                var edge=Mix(pigment,Colors.Ink,.416f*Ease(.53f,.961f,Abs(side)));
                return Mix(edge,Colors.Belly,.829f*Ease(.653f,.911f,line));
            }
            var fire=Mix(Hex(0xff4011),Colors.Accent,.17f);
            pigment=Mix(pigment,fire,Ease(.136f,.594f,t));
            line+=.056f*Sin(side*5.56f+3.71f*t)*flame;
            pigment=Mix(pigment,Mix(Hex(0xc51b13),Colors.Ink,.162f),.63f*Ease(.45f,.57f,line));
            pigment=Mix(pigment,Gold,Ease(.57f,.68f,line));
            float ember=side*side+Pow((t-.776f)/.103f,2);
            pigment=Mix(pigment,fire,1-Ease(.26f,.54f,ember));
            return Mix(pigment,Mix(Colors.Glow,Hex(0xfff8a3),.43f),Ease(.748f,.96f,line));
        }

        void TailBranches(Trait kind,Vector3 seat,float length,float rank)
        {
            bool brush=kind==Trait.SpiritTails;
            float flame=L(Branch.FlameTrain);
            int count=brush ? genes[Modifier.TailPairs] : flame>0 ? 3+genes[Branch.FlameTrain]/2 : 1+genes[kind]/2;
            for(int j=-count;j<=count;j++)
            {
                if(j==0 && !brush) continue;
                float spread=j/(float)Max(1,count);
                float angle=count>4?spread*1.552f:.388f*j;
                if(brush && count>4)angle+=.031f*Sin(4.48f*j);
                Vector3 Path(float t) => (brush ? BrushCurve(seat,length,angle,t) : StreamerCurve(seat,length,spread,t,flame))
                    +Vector3.forward*(tailExtension*t);
                Vector3 across=brush ? new Vector3(Cos(angle),-Sin(angle),0) :
                    new Vector3(1,spread*1.03f,spread*.25f);
                int start=mesh.Count;
                var chain=tail;
                if(j!=0)
                {
                    chain=new int[tail.Length];
                    chain[0]=hip;
                    for(int k=1;k<chain.Length;k++)
                        chain[k]=Joint((brush ? "Brush " : "Streamer ")+j+"."+k,Path((k-.7f)/chain.Length),chain[k-1]);
                    tailFan.Add((chain,spread));
                }
                Skin SkinAt(float t) => Chain(chain,Ease(0,.29f,t)*t);
                if(brush)
                {
                    if(j!=0)
                        mesh.Tube(Path,t=>BrushSize(length,t)*genes.Scale(Modifier.TailThickness),t=>BrushColor(t,0),SkinAt,
                            Finish.Satin,52,18,across,.024f,BrushColor);
                    // Swept locks sit on the broad faces, away from the next brush.
                    for(int k=0;k<64;k++)
                    {
                        float t=.193f+.497f*k/64f;
                        float a=k*2.396f+.278f*Sin(k*2.66f+j);
                        var axis=(Path(t+.015f)-Path(t)).normalized;
                        var n=(across*Cos(a)+Vector3.Cross(axis,across)*Sin(a)).normalized;
                        var at=Path(t);
                        // Measure the radius in the local direction so that the tips of
                        // the locks just graze the outer brush, even as it narrows.
                        var section=BrushSize(length,t)*genes.Scale(Modifier.TailThickness);
                        float w=Lerp(section.x,section.y,Sin(a)*Sin(a));
                        int first=mesh.Count;
                        mesh.Tube(f=>Curve(at+n*w*.54f,at+n*(w+.021f)+axis*.058f,
                                at+n*(w-.136f)+axis*.144f,f),
                            f=>new Vector2(.072f,.036f)*(1-f*f),f=>BrushColor(t+f*.08f,a),
                            f=>SkinAt(t+f*.08f),Finish.Satin,5,6,across);
                        mesh.Soften(first,n);
                    }
                }
                else
                {
                    float w=(.109f+.113f*rank+.055f*flame)*(1-.17f*Abs(spread));
                    mesh.Tube(Path,t=>new Vector2(w,.043f)*(PlumeWidth(t)*(.22f+.78f*Ease(.06f,.22f,t))),
                        t=>StreamerColor(t,0,flame),SkinAt,Finish.Feather,53,24,across,.015f,
                        (t,a)=>StreamerColor(t,Cos(a),flame));
                    if(flame>0) FlameBarbs(Path,SkinAt,across,spread,w,flame);
                }
                Bud(kind,start,seat);
            }
        }

        // A single lenticular fin with the shorter lobe on the underside.
        // Leading and trailing edges are independent curves, forming a notch
        // in the upper lobe and a straight merge into the narrow peduncle.
        void Crescent(Vector3 fork,float rank)
        {
            const int sides=24;
            int first=mesh.Count;
            float scale=.57f+.43f*rank;
            float upper=.659f+.628f*rank;
            float sickle=Ease(.2f,1,rank);
            // Protect the lower tip throughout the tail beat. Short, legless
            // bodies need more allowance for the vertical arc of the hip.
            float allowance=HasLegs?.045f:.124f+.041f*L(Trait.Sinuous);
            float lower=Min(upper*.81f,fork.y-allowance);
            for(int i=-38;i<=38;i++)
            {
                float t=Abs(i)/38f;
                bool down=i<0;
                float h=down ? -lower : upper;
                float reach=(.56f+.349f*rank)*(down ? .64f : 1);
                float lead=reach*t*(.73f+.27f*t)-.364f*(1-t)*scale+
                    sickle*reach*(.427f*t*t*t-.204f*Sin(PI*t));
                float notch=down ? 0 : .052f*(1-Ease(0,.078f,Abs(t-.777f)));
                float fray=.092f*sickle*Abs(Sin(PI*(genes[Trait.CrescentTail]+1)*t));
                float chord=Max(.0001f,scale*(.158f+.54f*(1-t)-fray)*Sqrt(1-t*t)-notch);
                float thickness=Max(.0001f,(.089f-.061f*t)*Sqrt(1-t*t));
                int ring=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float angle=j*2*PI/sides;
                    float u=.5f-.5f*Sin(angle);
                    Vector3 p=fork+new Vector3(Cos(angle)*thickness,t*h,lead+u*chord);
                    Color fin=Mix(Colors.Base,Colors.Ink,.33f*t+.47f*Ease(.73f,.94f,t));
                    fin=Mix(fin,Colors.Belly,.59f*Ease(.75f,1,u));
                    fin=Mix(fin,Colors.Accent,sickle*Ease(.538f,.693f,u)*(1-Ease(.717f,.911f,u))*.891f);
                    mesh.Point(p,fin,tail[^1],Finish.Coat,Cos(angle),Sin(angle),t);
                }
                if(i>-38) mesh.Band(ring-sides,sides);
                if(Abs(i)==38) mesh.Pole(ring,sides,new Vector3(0,h,reach).normalized);
            }
            Bud(Trait.CrescentTail,first,fork-Vector3.forward*.14f);
        }

        Underside[] train;
        Matrix4x4[] trainPose;

        // Select the low edge of each section after fitting. Include the lower
        // caudal lobe, individual plumes and locks beyond the last tail joint.
        void MeasureTrain()
        {
            int span=Clamp((faceFirst-tailStart)/448,24,68);
            var samples=new List<Underside>();
            // The outer brushes can roll down several body heights from
            // a high arch. Include them even when the resting fan is upright.
            bool spread=(Has(Trait.SpiritTails) || Has(Branch.ElongatedTail)) && tailArt.Strength>0;
            bool trails=Has(Trait.ForkedTail) && Aquatic;
            if(spread)span=Min(span,32);
            void Sample(int from,int end)
            {
                int low=from;
                for(int i=from+1;i<end;i++)
                    if(mesh.Position(i).y<mesh.Position(low).y)low=i;
                var p=mesh.Position(low);
                if(!spread && !trails && p.y>1.53f+.24f*tailExtension)return;
                if(p.z<=pivots[tail[1]].z+.201f)return;
                var w=mesh.WeightAt(low);
                samples.Add(new Underside {p=p,skin=new Skin(w.boneIndex0,w.boneIndex1,w.weight1)});
            }
            for(int from=tailStart;from<faceFirst;from+=span)
                Sample(from,Min(from+span,faceFirst));
            // The light filaments are fitted after the physical mesh. Include
            // the lower edge of each ring as the fan rolls into a stride.
            if(tailArt.Path==AspectBranch.Aurora)
                foreach(var mount in effectRanges)
                    if(Catalogue.Get(mount.part).Slot==Slot.Tail)
                        Sample(mount.first,mount.end);
            train=samples.ToArray();
            if(train.Length>0) trainPose=new Matrix4x4[pivots.Count];
        }

        void ClearTrain()
        {
            if(train.Length==0 || air>.91f)return;
            var inverse=root.worldToLocalMatrix;
            void Capture(int[] chain)
            {
                foreach(int id in chain)
                    trainPose[id]=inverse*bones[id].localToWorldMatrix*Matrix4x4.Translate(-pivots[id]);
            }
            Capture(tail);
            if(armedHinges!=null)Capture(armedHinges);
            if(foilRays!=null)Capture(foilRays);
            if(flameJoints!=null)Capture(flameJoints);
            foreach(var branch in tailFan)Capture(branch.joints);
            float dock=Attached(hip,pivots[tail[1]]).z;
            bool spread=(Has(Trait.SpiritTails) || Has(Branch.ElongatedTail)) && tailArt.Strength>0;
            float clearance=spread?.168f:.059f;
            // Allow for the free end's remaining sway in the vertex shader.
            if(polarLines!=null)clearance+=tailArt.Power*(spread?.125f:.07f);
            float slope=0;
            foreach(var sample in train)
            {
                var skin=sample.skin;
                var p=trainPose[skin.A].MultiplyPoint3x4(sample.p);
                if(skin.T>0)p=Vector3.Lerp(p,trainPose[skin.B].MultiplyPoint3x4(sample.p),skin.T);
                if(p.y<clearance)
                    slope=Max(slope,(clearance-p.y)*Ease(clearance,clearance-.048f,p.y)/Max(.183f,p.z-dock));
            }
            if(slope<=0)return;
            // Correct the spread in the floor's frame. Local pitch alone
            // can lower the outside fan when the pelvis rolls into a turn.
            var axis=spread?bones[hip].InverseTransformDirection(root.right):Vector3.right;
            var correction=Quaternion.AngleAxis(-Atan(slope*1.12f)*Rad2Deg,axis);
            bones[tail[1]].localRotation=correction*bones[tail[1]].localRotation;
            foreach(var branch in tailFan)
            {
                var dockBone=bones[branch.joints[1]];
                dockBone.localRotation=correction*dockBone.localRotation;
            }
        }

        void AnimateTail(float time,float travel,float sweep,float shine=0)
        {
            if(tailStart==0)return;
            if(Has(Trait.ForkedTail)) { AnimateForkedTail(time,travel,sweep,shine); return; }
            bool brush=Has(Trait.SpiritTails), plume=Has(Trait.PlumeTail);
            bool silk=Has(Trait.SilkenTail), hanging=Has(Trait.TaperTail) && Has(Trait.Pillars)
                && !Has(Branch.Stinger) && !Has(Branch.Rattle);
            bool caudal=Has(Trait.FanTail);
            bool fish=Has(Trait.CrescentTail) || caudal;
            bool lowTuft=Has(Trait.TuftTail) && Has(Branch.LongStride) &&
                !Has(Branch.FlameTail) && !Has(Branch.FrostTail);
            bool longTail=Has(Branch.ElongatedTail), fan=Has(Branch.EyeFan);
            float hammer=L(Branch.ClubTail)+L(Branch.SpikedTail);
            float spear=L(Branch.SpearTail), paddle=L(Branch.PaddleTail);
            float rattle=L(Branch.Rattle), sting=L(Branch.Stinger);
            float runWeight=travel*run;
            float cat=Has(Trait.TuftTail)?L(Branch.CatStride):0;
            float haste=runWeight+air;
            float gather=Lerp(fanTuck,1,flying);
            float energy=(brush||plume?.455f:fish?.67f:silk?.593f:.92f);
            if(Axial)energy*=Has(Trait.Sinuous) || fish?.042f:.263f;
            if(fish)energy*=1-flukeStroke;
            // Give a longer train more time to follow each stride. Soften
            // the angular drive and absorb the pelvis's turn at the dock
            // before the extra leverage can fling the tip into the ground.
            float delay=Sqrt(tailScale/genes.Scale(Modifier.TailFlex));
            float response=1/delay;
            energy*=Min(1.85f,response);
            var pelvis=bones[body].localRotation*bones[hip].localRotation;
            var brace=Quaternion.Slerp(Quaternion.identity,Quaternion.Inverse(pelvis),1-1/tailScale);

            void Pose(int[] chain,float offset)
            {
                for(int i=1;i<chain.Length;i++)
                {
                    // Each link follows the previous one, so a pulse at the
                    // dock reaches a heavy brush or a feather tip much later.
                    float lag=i*(longTail?1.081f:.621f)*delay-.57f*offset;
                    float rest=time*(hanging?1.73f:2.36f)*response-lag;
                    float wave=gait-lag;
                    float wing=wingAngle-lag;
                    float wag=(1-.623f*haste)*Sin(rest)*4.72f+4.19f*travel*Sin(wave)+sweep*8.51f;
                    float pitch=(fish?.59f:2.41f)*Sin(rest+.93f)+travel*Sin(wave-.241f)*1.83f;
                    float roll=0;
                    if(brush || plume)
                    {
                        roll=offset*1.27f*Sin(rest+.59f)+2.37f*travel*Sin(wave);
                        float trail=Gallop?7.19f:3.31f;
                        // Starfall's long, descending tips already trail the
                        // dock. Lift them on push-off before they drag.
                        if(brush && tailArt.Path==AspectBranch.Starfall)
                            trail=Lerp(trail,-1.46f,tailArt.At(i/(float)(chain.Length-1)));
                        pitch+=brush?runWeight*(trail+3.83f*Sin(wave)):air*(7.071f+3.67f*Sin(wing));
                        wag+=haste*offset*1.46f*Sin(wave-.79f);
                    }
                    if(silk)
                    {
                        // Lift the dock at push-off. The weighted lengths stream
                        // out behind it, countering the pitch of the croup.
                        pitch-=travel*(4.67f+run*(12.37f+3.817f*Cos(wave)));
                        pitch-=air*12.42f;
                    }
                    if(hanging)pitch-=travel*(3.71f+3.82f*run)*(1-Ease(1,2,tailScale));
                    if(cat>0)
                    {
                        // Lift the dock out of the hind paws' reach when
                        // bounding. The brush trails behind the rising root.
                        float lift=travel*(.157f+.843f*run)*cat;
                        pitch-=lift*(i==1?21.4f:i==2?10.2f:-3.7f);
                        wag*=1-.61f*lift;
                    }
                    if(lowTuft)
                    {
                        // A hanging switch swings chiefly about the long axis
                        // of the rump, lifting just clear of the flying heels.
                        roll=1.738f*Sin(rest)+travel*2.63f*Sin(wave);
                        pitch=.371f*pitch-travel*(1.26f+3.22f*run);
                        wag*=.47f;
                    }
                    if(longTail)
                    {
                        wag+=2.82f*Sin(.743f*time-lag)+travel*2.53f*Sin(wave);
                        pitch*=.63f;
                    }
                    if(hammer>0)
                    {
                        float inertia=(1-.31f*hammer)*(i>3?.42f:1);
                        wag*=inertia;
                        pitch*=inertia;
                    }
                    if(spear+paddle>0)
                    {
                        // A laden tail sweeps from the hips. A paddle sends
                        // a second lateral wave down the flexible trailing edge.
                        pitch*=paddle>0?.104f:.351f;
                        wag*=.671f;
                        wag+=paddle*(1.82f+3.31f*travel)*Sin(time*2.43f-i*.967f);
                        wag+=spear*sweep*3.41f*Ease(4,1,i);
                    }
                    if(Has(Trait.TaperTail))pitch*=1-.90f*L(Trait.Sinuous);
                    if(!brush && !plume && !silk)
                    {
                        pitch+=air*(2.39f*Sin(wing)+1.74f);
                        wag+=air*2.42f*Sin(time*1.921f-lag);
                    }
                    if(tailArt.Strength>0)
                    {
                        float u=i/(float)(chain.Length-1);
                        if(fish)PoseFoil(time,travel,u,ref pitch,ref wag,ref roll);
                        else if(brush || plume)PoseTrain(time,travel,offset,u,ref pitch,ref wag,ref roll);
                        else if(silk || Has(Trait.TuftTail))PoseFall(time,travel,u,ref pitch,ref wag,ref roll);
                        else if(hammer+spear>0)PoseArmored(time,travel,u,ref pitch,ref wag,ref roll);
                        else if(sting+rattle>0)PoseSentinel(time,travel,u,sweep,ref pitch,ref wag,ref roll);
                        else if(longTail || paddle>0)PoseSail(time,travel,u,paddle>0,ref pitch,ref wag,ref roll);
                        else PoseSpine(time,travel,u,ref pitch,ref wag,ref roll);
                    }
                    float drive=energy;
                    if(Axial && sting+rattle>0 && tailArt.Strength>0)
                    {
                        // The dock follows the snake's spine. Free the raised
                        // wrist so its warning shake can play above the gait.
                        float wrist=Ease(.38f,.98f,i/(float)(chain.Length-1));
                        drive=Lerp(energy,.92f*Min(1.85f,response),wrist);
                        if(Has(Trait.Sinuous))pitch*=wrist;
                    }
                    else if(Has(Trait.Sinuous) && !HasLegs)pitch=0;
                    var rotation=Quaternion.Euler(drive*pitch*response,drive*wag,drive*roll);
                    if(caudal && i==chain.Length-1)
                    {
                        // The flexible rays lag the stalk through each turn.
                        // Tilt the fan independently during its sculling stroke.
                        float scull=Sin(Tau*motion.wave-1.13f)*(3+6*swim)+21*sweep;
                        rotation*=Quaternion.AngleAxis(scull,Vector3.up);
                    }
                    if(tailArt.Strength==0 && rattle>0 && i==chain.Length-1)
                    {
                        float pulse=.121f+.879f*Pow(.5f+.5f*Sin(3.47f*time),3);
                        float shake=(.521f+.479f*rattle)*(pulse+travel*.42f+1.138f*Abs(sweep));
                        rotation*=Quaternion.Euler(3.44f*Sin(51*time)*shake/tailScale,6.31f*Sin(67*time)*shake/tailScale,0);
                    }
                    if(tailArt.Strength==0 && sting>0 && i>=3)
                        rotation*=Quaternion.Euler((-1.83f*Sin(3.59f*time-lag)-7.6f*Abs(sweep))*response,0,0);
                    if(fan && shine>0)
                    {
                        // A shiver passes outwards from the central eye.
                        float shimmer=Sin(31*time-4.3f*Abs(offset)-.65f*i);
                        rotation*=Quaternion.Euler(-.58f*shine,.93f*shimmer*shine,-.73f*offset*shine);
                    }
                    if(fan && i==1)
                    {
                        // Fold a courting fan aft and inward on takeoff.
                        float a=offset*(.758f+.654f*L(Branch.EyeFan));
                        float tuck=Clamp01(air+.271f*runWeight);
                        var fold=Quaternion.Euler(27*Cos(a),-31*Sin(a),0);
                        rotation=Quaternion.Slerp(Quaternion.identity,fold,tuck/tailScale)*rotation;
                    }
                    if(brush && gather>0 && i==1)
                    {
                        // Bring the whole fan into the slipstream. Rotate the
                        // separate roots toward the centerline, keeping the
                        // outer brushes clear of the recovering wing tips.
                        float arc=.388f*offset*(genes[Trait.SpiritTails]-1);
                        var trail=Quaternion.Euler(22*Cos(arc),-24*Sin(arc),0);
                        rotation=Quaternion.Slerp(Quaternion.identity,trail,gather/tailScale)*rotation;
                    }
                    bones[chain[i]].localRotation=i==1 && tailScale>1 ? brace*rotation : rotation;
                }
            }
            Pose(tail,0);
            foreach(var branch in tailFan)Pose(branch.joints,branch.offset);
            ClearTrain();
        }

        readonly struct TailSection
        {
            public readonly Vector3 Axis;
            readonly Vector3 center, across, up;
            public TailSection(Func<float,Vector3> path,Vector2 size,float t)
            {
                center=path(t);
                Axis=(path(Min(1,t+.001f))-path(Max(0,t-.001f))).normalized;
                var vertical=Vector3.Cross(Axis,Vector3.right).normalized;
                up=vertical*Max(.0001f,size.y);
                across=Vector3.Cross(vertical,Axis)*Max(.0001f,size.x);
            }
            public Vector3 Point(Vector2 d) => center+across*d.x+up*d.y;
        }
    }
}
