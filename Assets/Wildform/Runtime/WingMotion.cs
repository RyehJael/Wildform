using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        Vector3[] flightEnvelope;
        readonly float wingMaturity,wingDisplay;
        float previousDisplay;
        const float ExtraReach=.46f;
        float foldLimit=1;
        float fanTuck;
        float unfurl;
        static readonly int FoldId=Shader.PropertyToID("_FeatherFold");

        // Keep the wave anchors separate from the pigment coordinates.
        // X is the socket station, Y the flight blend and W the rigid frame.
        // Z holds the folded feather station or the negative IK weight.
        Vector4[] waveVertices;
        void FitWaveAnchors()
        {
            // Allow the resting S to uncoil in flight. Measure its spare
            // length once, so framing stays steady as successive crests pass.
            if(Has(Trait.Sinuous) && genes.CanFly)
            {
                float rank=L(Trait.Sinuous);
                float dz=Bounds.max.z/(BendSamples-3);
                float last=RestBend(0,rank);
                for(int i=1;i<=BendSamples-3;i++)
                {
                    float next=RestBend(i*dz,rank);
                    unfurl+=Sqrt(dz*dz+(next-last)*(next-last))-dz;
                    last=next;
                }
            }
            waveVertices=new Vector4[mesh.Count];
            for(int i=0;i<waveVertices.Length;i++)
            {
                var anchor=WaveAnchor(i);
                if(anchor.joint>=0)waveVertices[i]=new Vector4(pivots[anchor.joint].z,0,0,anchor.weight);
            }
            if(Has(Trait.ForkedTail) && genes.Swims)FitForkAnchors();
            foreach(var bud in buds)
            {
                if(bud.part is not (Trait.Wings or Trait.MothWings or Trait.BatWings))continue;
                for(int i=bud.first;i<bud.last;i++)
                {
                    var w=mesh.WeightAt(i);
                    float support=(w.boneIndex0==body?w.weight0:0)+(w.boneIndex1==body?w.weight1:0);
                    // The folded vane rests on the moving ribs. Use its
                    // own station until it spreads away from the torso.
                    float rib=bud.part==Trait.Wings?Max(0,mesh.Position(i).z+featherDelta[i].z):0;
                    waveVertices[i]=new Vector4(bud.socket.z,1-support,rib,0);
                }
            }
            // A tucked leg travels with its hip. On the ground the limb
            // solver already follows the bent socket, right down to the toes.
            for(int j=0;j<pairCount*2;j++)
            {
                var limb=limbs[j];
                for(int i=limb.first;i<limb.last;i++)
                {
                    var w=mesh.WeightAt(i);
                    var mount=limb.mount;
                    float support=(w.boneIndex0==mount.A||w.boneIndex0==mount.B?w.weight0:0)
                        +(w.boneIndex1==mount.A||w.boneIndex1==mount.B?w.weight1:0);
                    float solved=1-support;
                    waveVertices[i]=new Vector4(limb.root.z,genes.CanFly?solved:0,-solved,0);
                }
            }
            // The web spans two solved arm chains, outside either limb range.
            if(Has(Branch.WebbedArms))
                foreach(var bud in buds)
                    if(bud.part==Trait.Tentacles && bud.first>=limbs[2*pairCount-1].last)
                        for(int i=bud.first;i<bud.last;i++)waveVertices[i].z=-1;
            foreach(var mount in effectRanges)
                for(int i=mount.first;i<mount.end;i++)waveVertices[i]=waveVertices[mount.source];
        }

        // Sample the actual skinned sweep once per design. Framing the whole
        // wingbeat keeps the camera still while the tips cross the horizon.
        void FitFlightView(int interval)
        {
            // Fan ears or a mane can shift the socket aft. Measure the
            // available space from the actual shoulder to the tail base.
            // Carry the elbows farther out around a high, wide brush fan.
            if(Has(Trait.SpiritTails) && !Has(Trait.MothWings))
            {
                float room=pivots[tail[1]].z-pivots[wings[0]].z;
                float arm=(pivots[wingTips[0]]-pivots[wings[0]]).magnitude;
                float clear=Ease(.64f,1.29f,room/Max(arm,BrushLength*.95f));
                foldLimit=Lerp(.184f,.739f,clear);
                // A short wrist stops beside the brushes instead of reaching
                // around them. Start gathering the fan before takeoff.
                fanTuck=.457f*(1-Ease(.61f,.952f,room/BrushLength))*
                    (1-Ease(.73f,.96f,arm/BrushLength))*Ease(.42f,.81f,L(Trait.SpiritTails));
            }
            else if(Has(Trait.PlumeTail))foldLimit=.768f;
            const int poses=10;
            var matrices=new Matrix4x4[bones.Count];
            var inverse=root.worldToLocalMatrix;
            var points=new System.Collections.Generic.List<Vector3>();
            var sweep=renderer.localBounds;
            // A tall skull can clear even the raised wing tips. Include the
            // whole animal at altitude and the arc of an unfolding long wing.
            if(neckScale>1 || spanScale>1)sweep.Encapsulate(Bounds.max+Vector3.up*altitude);
            for(int frame=spanScale>1?-3:0;frame<=poses;frame++)
            {
                bool carry=frame==poses;
                float open=frame<0?-.25f*frame:carry?0:1;
                FlightStroke(Tau*frame/poses,open,frame<0?0:open,0,true);
                for(int i=0;i<bones.Count;i++)
                    matrices[i]=inverse*bones[i].localToWorldMatrix*Matrix4x4.Translate(-pivots[i]);
                for(int i=0;i<silhouette.Length;i+=carry?1:2)
                {
                    var w=mesh.WeightAt(i*interval);
                    var p=silhouette[i];
                    if(open<1 && featherDelta!=null)p+=featherDelta[i*interval]*(1-open);
                    var sample=Vector3.Lerp(matrices[w.boneIndex0].MultiplyPoint3x4(p),
                        matrices[w.boneIndex1].MultiplyPoint3x4(p),w.weight1);
                    if(carry)silhouette[i]=sample;
                    else if((sample-p).sqrMagnitude>.0001f)
                    {
                        points.Add(sample);
                        sweep.Encapsulate(sample);
                        sweep.Encapsulate(sample+Vector3.up*altitude);
                    }
                }
            }
            flightEnvelope=points.ToArray();
            sweep.Expand(1);
            renderer.localBounds=sweep;
        }

        Bounds MotionView(Quaternion basis,Bounds view)
        {
            bool hanging=Has(Trait.Pillars) && Has(Trait.TaperTail);
            bool tuft=Has(Trait.TuftTail) && (Has(Branch.CatStride) || Has(Branch.LongStride));
            bool ribbon=Has(Trait.Sinuous) && air>0;
            bool longBody=genes[Proportion.BodyLength]>0;
            if(longBody || tailScale>1 || neckScale>1 || ribbon || Axial || hanging || tuft || Has(Branch.PaddleTail) ||
                Has(Trait.SilkenTail) || Has(Trait.Trunk) || Has(Trait.SpiritTails))
            {
                // Frame both sides of the tail sweep. The bind pose has a
                // stationary S bend, straight fins or hair hanging downward.
                // A moving tip can appear on either side of that silhouette.
                var swept=view;
                void Include(float x,float y,float z)
                {
                    swept.Encapsulate(basis*(new Vector3(x,y,z)-Bounds.center));
                    swept.Encapsulate(basis*(new Vector3(-x,y,z)-Bounds.center));
                }
                // Keep the camera still over a whole stride. Account for
                // the long lever on either side of the torso at each end,
                // without fitting the empty corners of a large bounding box.
                if(longBody || neckScale>1)
                {
                    var skull=pivots[head];
                    float travel=Vector3.Distance(skull,pivots[body])*(.044f+.035f*walk+.047f*air);
                    Include(.39f+travel,skull.y+travel,Bounds.min.z);
                    Include(.39f+travel,skull.y-travel,Bounds.min.z);
                    view=swept;
                }
                if(longBody || tailScale>1)
                {
                    float lever=Abs(pivots[hip].z-pivots[body].z);
                    float reach=tailScale>1?(Bounds.max.z-pivots[tail[1]].z)/Sqrt(tailScale):0;
                    float swing=Axial?.91f:.47f+.077f*lever+.15f*reach;
                    float tip=tailScale>1?pivots[tail[^1]].y:pivots[hip].y;
                    float lift=Axial?.33f:.12f+.058f*lever+.084f*reach;
                    float z=Bounds.max.z;
                    if(Axial && Has(Trait.Sinuous))z+=.046f*z;
                    Include(swing,tip+lift,z);
                    Include(swing,tip-lift,z);
                    view=swept;
                }
                if(Axial)
                {
                    bool snake=Has(Trait.Sinuous);
                    float fore=snake?.536f:Has(Trait.Mantled)?.79f:.274f;
                    float aft=snake?.688f:Has(Trait.CrescentTail)?1.23f:.83f;
                    Include(fore,pivots[head].y,Bounds.min.z);
                    Include(aft,snake?.094f:pivots[hip].y,Bounds.max.z);
                    if(Has(Trait.ForkedTail) && motion.forkStream>0)
                    {
                        // Reserve the full trailing arc as the fork unrolls.
                        // Following the tip every beat would pump the camera.
                        var fork=pivots[foilRays[0]];
                        float reach=forkSize.y+.56f*Abs(fork.y-pivots[tail[1]].y);
                        var extended=swept;
                        Include(forkSize.x+.65f,pivots[tail[1]].y+reach*.31f,fork.z+reach);
                        float fade=Ease(0,.86f,motion.forkStream);
                        swept.SetMinMax(Vector3.Lerp(extended.min,swept.min,fade),
                            Vector3.Lerp(extended.max,swept.max,fade));
                    }
                    if(flukeStroke>0)
                    {
                        float sweep=flukeStroke*Lerp(.36f,1.55f,walk);
                        float edge=1.97f*L(Branch.FlukeTail);
                        Include(edge,pivots[hip].y+sweep,Bounds.max.z);
                        Include(edge,pivots[hip].y-sweep,Bounds.max.z);
                    }
                    view=swept;
                }
                if(ribbon)
                {
                    float z=Bounds.max.z+.84f*unfurl;
                    float rank=L(Trait.Sinuous);
                    Include(.61f,Bounds.min.y-1.16f*rank,z);
                    Include(.61f,floor+height+.33f*rank,z);
                    float follow=Ease(.04f,.76f,air);
                    view.SetMinMax(Vector3.Lerp(view.min,swept.min,follow),
                        Vector3.Lerp(view.max,swept.max,follow));
                }
                if(Has(Trait.Trunk))
                {
                    var tip=pivots[trunk[^1]];
                    Include(.526f,tip.y,Bounds.min.z-.136f);
                    view=swept;
                }
                if(hanging)
                {
                    var tip=pivots[tail[^1]];
                    Include(.568f,tip.y,Bounds.max.z+.453f*walk);
                    view=swept;
                }
                if(Has(Branch.PaddleTail))
                {
                    float length=Bounds.max.z-pivots[tail[1]].z;
                    Include(length*(.36f+.16f*walk),pivots[tail[^1]].y,Bounds.max.z);
                    view=swept;
                }
                if(tuft && walk>0)
                {
                    // A pendant brush lifts and trails behind the hips at speed.
                    var dock=pivots[tail[1]];
                    float tipY=Has(Branch.CatStride)?dock.y:pivots[tail[^1]].y;
                    Include(width,tipY,Bounds.max.z+.4f*(dock.y-Bounds.min.y));
                    float amount=walk*(.33f+.67f*run);
                    view.SetMinMax(Vector3.Lerp(view.min,swept.min,amount),
                        Vector3.Lerp(view.max,swept.max,amount));
                }
                if(Has(Trait.SilkenTail))
                {
                    var dock=pivots[tail[1]];
                    float length=Bounds.max.z-dock.z;
                    Include(length*.27f,dock.y+.395f*length,dock.z+1.553f*length);
                    var amount=Max(air,walk*(.35f+.65f*run));
                    view.SetMinMax(Vector3.Lerp(view.min,swept.min,amount),
                        Vector3.Lerp(view.max,swept.max,amount));
                }
                if(Has(Trait.SpiritTails))
                {
                    // In a bound, the trailing outer brushes are lower and
                    // closer to a rear-facing camera than at rest.
                    float fan=Sin(.388f*(genes[Trait.SpiritTails]-1));
                    float span=Min(Bounds.extents.x,.35f+fan*BrushLength);
                    Include(span,Max(.1f,pivots[hip].y-.99f),Bounds.max.z+.284f);
                    float stream=Max(walk*(.182f+.818f*run),air);
                    view.SetMinMax(Vector3.Lerp(view.min,swept.min,stream),
                        Vector3.Lerp(view.max,swept.max,stream));
                }
                if(swim>0 && Has(Trait.Mantled))
                {
                    // Cover both ends of the mantle-first jet. Following
                    // the actual pulse would cancel the visible acceleration.
                    Include(.61f,pivots[hip].y+.86f,Bounds.max.z+.463f);
                    Include(.61f,pivots[head].y-.69f,Bounds.min.z-.271f);
                    view.SetMinMax(Vector3.Lerp(view.min,swept.min,swim*run),
                        Vector3.Lerp(view.max,swept.max,swim*run));
                }
            }
            if(flightEnvelope!=null)
            {
                float framing=Max(Ease(0,.309f-.09f*longWing,motion.launch),wingPreview);
                if(framing>0)
                {
                    var min=view.min;
                    var max=view.max;
                    foreach(var point in flightEnvelope)
                    {
                        var q=basis*(point-Bounds.center);
                        min=Vector3.Min(min,q);
                        max=Vector3.Max(max,q);
                    }
                    view.SetMinMax(Vector3.Lerp(view.min,min,framing),Vector3.Lerp(view.max,max,framing));
                }
            }
            // Keep a glimpse of the ground during launch without tracking the
            // vertical oscillation on each stroke or every jet pulse.
            view.center+=basis*Vector3.up*(air*motion.level*(.911f+.079f*longWing)+swim*.407f+(1-air)*veilLift);
            view.Expand(.212f*air+.164f*swim+walk*run*.154f);
            return view;
        }

        float wingPreview;
        float longWing=>Max(0,1-1/spanScale);
        float shoulderHeight=>pivots[wings[0]].y/spanScale;

        static Quaternion WingFrame(int side,float rise,float sweep,Vector3 trailing)
        {
            // Express both skin types in a common span/chord basis. The sculpt
            // has a 42-degree dihedral at bind time.
            float yaw=sweep*Deg2Rad, tilt=rise*Deg2Rad;
            var span=new Vector3(side*Cos(tilt)*Cos(yaw),Sin(tilt),Cos(tilt)*Sin(yaw));
            var chord=Vector3.ProjectOnPlane(trailing,span).normalized;
            return Quaternion.LookRotation(chord,side*Vector3.Cross(chord,span))*
                Quaternion.AngleAxis(-side*42,Vector3.forward);
        }

        // Veined wings turn at the thorax. Broad butterfly wings close
        // above the back, while the steeper petal lobes overlap aft.
        void RestLobes(int i,int s,float rest,float twitch,float extend,float phase,float effort,float low,float display)
        {
            bool broad=Has(Branch.MosaicWings);
            float breath=rest+twitch;
            // On short backs the lower lobe reaches the tail base. Stack
            // the pair more vertically there, especially around a brush fan.
            float room=pivots[hip].z-pivots[wings[i]].z;
            float tuck=HasSlot(Slot.Tail)?Ease(1,2,room)*(1-L(Trait.SpiritTails)):1;
            var closed=broad?Quaternion.Euler(8*(1-low),0,s*(59+breath)):
                Quaternion.Euler(23-9*tuck,-s*(6+38*tuck),s*(16-20*tuck+29*longWing+.53f*breath));
            // Long, narrow wings settle in two low fans over the back.
            // Stack the pair more steeply when a long span needs clearance.
            float narrow=LobeTaper;
            if(narrow>0)
            {
                var fanRest=Quaternion.Euler(3-3*low,-s*(12+13*tuck),s*(7+breath+12*longWing));
                closed=Quaternion.Slerp(closed,fanRest,narrow);
            }
            float stroke=broad?Lerp(24,11+41*Cos(phase),effort):Lerp(22,-6+31*Cos(phase),effort);
            stroke+=7*longWing*effort*(1-Cos(phase));
            float fan=broad?5.6f*Sin(phase-.446f):11*Sin(phase-.47f);
            var flight=Quaternion.Euler(.227f*fan,s*fan,s*stroke);
            // Spread the forewing ahead of the hindwing. A wide crown
            // occupies that space, so pitch the pair farther aft instead.
            if(!broad)
            {
                float crown=Max(L(Trait.Antlers),L(Trait.SweptHorns));
                flight*=Quaternion.AngleAxis(-43*display*(1-crown)*(1-narrow),Vector3.right);
            }
            bones[wings[i]].localRotation=Quaternion.Slerp(closed,flight,extend);
            var tip=Quaternion.Euler(0,s*fan*.34f*extend,s*(.64f*rest+11*Sin(phase-.837f)*extend));
            bones[wingTips[i]].localRotation=tip;
            if(!broad)
            {
                // Tuck the hindwing behind the forewing, with room for
                // long ribbons to trail on either side of the spine.
                var rear=Quaternion.Euler(1+4*tuck,-s*(14+tuck*(15-8*L(Branch.RibbonWings))),s*(44-6*tuck+breath));
                bones[hindwingTips[i]].localRotation=Quaternion.Slerp(Quaternion.Inverse(closed)*rear,
                    Quaternion.identity,extend+(1-extend)*narrow)*tip;
            }
        }

        // Fold the upper arm aft and bring the wrist forward. The hand
        // doubles back over the forearm, parallel to the flank.
        void FoldWing(int s,float rest,float twitch,float low,
            out Quaternion shoulder,out Quaternion elbow,out Quaternion wrist)
        {
            if(!Has(Trait.BatWings))
            {
                // The closed flight feathers share a single mantle. Allow
                // it to breathe as a unit without prying the tips apart.
                shoulder=elbow=wrist=Quaternion.AngleAxis(-.45f*(rest+twitch),Vector3.right);
                return;
            }
            float fan=Max(1-foldLimit,L(Trait.Shell)*.85f);
            float sail=L(Branch.SailWings);
            shoulder=WingFrame(s,23+rest+7*low+13*longWing,80-32*fan,new Vector3(s*.15f,-1,.21f));
            elbow=WingFrame(s,42+rest+twitch+6*low-3*sail,-56+27*fan,
                new Vector3(s*(.1f-.35f*sail),-.23f+.28f*sail,1));
            wrist=WingFrame(s,-5+rest+twitch-11*sail+11*low+16*longWing,92+6*sail-29*fan,
                new Vector3(-s*(.1f+.22f*sail),-1,.14f));
        }

        void FlightStroke(float theta,float open,float height,float preview,bool fitting=false)
        {
            bool membrane=Has(Trait.BatWings);
            float test=preview*(1-open);
            float extend=Max(open,test);
            // Unfurl the extra span with the stroke. The feather mantle
            // already fits the ribs, so keep its shoulder at unit scale.
            float display=wingDisplay;
            if(!fitting && morph)display=Lerp(display,previousDisplay,.01f*renderer.GetBlendShapeWeight(0));
            if(featherFold>=0)
            {
                SetFeatherFold(1-extend);
                if(Axial || Has(Trait.Sinuous) || genes.AspectRank(Trait.Wings)>0)
                {
                    material.SetFloat(FoldId,1-extend);
                    if(veil!=null)veil.SetFloat(FoldId,1-extend);
                }
            }
            float phase=theta+test*(2.1f+1.342f*Sin(age*Tau*wingHz));
            float recovery=Max(0,-Sin(phase));
            float fold=recovery*recovery;
            float power=Max(0,Sin(phase));
            // Growth can increase the required altitude during flight.
            // Wait for actual clearance before allowing the full stroke.
            if(!fitting && spanScale>1)height*=Clamp01(motion.level/altitude);
            float effort=Ease(.073f,.79f,height);
            // A wing preview on a low body has no takeoff height to spare.
            float low=1-Ease(.682f,1.253f,shoulderHeight);
            float carried=membrane?.055f:Has(Trait.MothWings)?.11f:0;
            float reach=1+display*Lerp(carried*(1-low),ExtraReach,Ease(.03f,.95f,extend));
            // Raise the outer hand through a ground preview and the first
            // and last strokes. At cruising height the full downstroke fits.
            // Aspect vanes can project beyond the ordinary primary tips.
            float flare=11.7f+5.5f*Power(Trait.Wings);
            float groundLift=display*(1-Ease(.78f,1,height))*(2.6f*low+flare*extend);
            float down=Lerp(19-(14-11*low)*test,membrane?-24:-29,effort);
            float upper=Lerp(down+effort*21,membrane?57:62,.5f+.5f*Cos(phase));
            // A broad knuckle-walking shoulder limits the inner stroke.
            // The wrist and primaries still sweep through the full arc.
            if(Has(Trait.Wings))upper+=L(Branch.KnuckleWalk)*Max(0,16-upper);
            // A longer wing flexes later at each hinge. Hold the hand
            // higher on recovery, especially while clearing the ground.
            float middle=Lerp(down-8,56,.5f+.5f*Cos(phase-.247f-.13f*longWing))-fold*11;
            float hand=Lerp(down-14,52,.5f+.5f*Cos(phase-.58f-.31f*longWing))
                -fold*(membrane?17:29)*(1-.51f*longWing);
            upper=Lerp(upper,13,soaring);
            middle=Lerp(middle,5,soaring);
            hand=Lerp(hand,8+3*Sin(age*3.09f),soaring);
            power*=1-soaring;
            fold*=1-soaring;
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                float rest=.67f*Sin(age*1.97f-i*.12f)+.72f*walk*Sin(gait*2-.48f);
                float twitch=Pow(Clamp01(Cos(age*.93f+i*.87f)),16)*1.84f;
                if(fitting){rest=.74f;twitch=1.06f;}
                bones[wings[i]].localScale=Vector3.one*reach;
                if(Has(Trait.MothWings))
                {
                    RestLobes(i,s,rest,twitch,extend,phase,effort,low,display);
                    continue;
                }
                float clearance=1-Ease(.86f,1.82f,pivots[wings[i]].y/(spanScale*WingSize()));
                FoldWing(s,rest,twitch,clearance,out var shoulder,out var elbow,out var wrist);
                if(membrane)
                {
                    // Gather the web between the two arms as the elbow closes.
                    float panel=Lerp(.18f,1,extend);
                    bones[upperPanels[i]].localScale=new Vector3(1,1,Lerp(.44f,1,extend));
                    bones[forePanels[i]].localScale=new Vector3(panel,panel,Lerp(.10f,1,extend));
                    bones[forePanels[i]].localPosition=bones[wrists[i]].localPosition*(.36f*(1-panel));
                    bones[wrists[i]].localScale=Vector3.Lerp(new Vector3(1,.52f,.63f),Vector3.one,extend);
                }

                if(extend>0)
                {
                    // Lead with the humerus. During the power stroke spread
                    // the hand to push air down and back. During recovery the
                    // wrist falls behind, the span shortens and the tips twist.
                    var rootChord=new Vector3(s*.039f,-.063f-.107f*power,1);
                    var tipChord=new Vector3(s*.17f*fold,-.114f-.138f*power+.536f*fold,1);
                    float gather=effort*fold;
                    var a=WingFrame(s,upper,6+11*gather-6*power,rootChord);
                    var b=WingFrame(s,middle,-4-18*gather-3*power,rootChord);
                    var c=WingFrame(s,hand,7+29*gather-6*power,tipChord);
                    if(Has(Branch.SailWings))
                    {
                        // The long fourth digit stays extended on recovery.
                        b=WingFrame(s,middle*.846f,-4-8*gather,rootChord);
                        c=WingFrame(s,hand*.673f,8+12*gather,tipChord);
                    }
                    if(Has(Branch.HoverWings))
                    {
                        // The wrist sweeps through a shallow figure eight and
                        // reverses pitch for a powered return stroke.
                        float amplitude=L(Branch.HoverWings)*effort;
                        float arc=41+13*amplitude;
                        float lift=Lerp(42,13,effort)+arc*Cos(phase)*(.4f+.6f*effort);
                        float sweep=11+19*Sin(phase*2)*amplitude;
                        Vector3 chord=new Vector3(0,-.79f*Sin(phase)*effort,1);
                        a=WingFrame(s,lift,sweep,chord);
                        b=WingFrame(s,lift+4*Sin(phase),sweep+6,chord);
                        c=WingFrame(s,lift+8*Sin(phase),sweep+14,chord);
                    }
                    shoulder=Quaternion.Slerp(shoulder,a,extend);
                    elbow=Quaternion.Slerp(elbow,b,extend);
                    wrist=Quaternion.Slerp(wrist,c,extend);
                }
                // The three orientations are absolute in the shoulder frame.
                // Solve relative joint rotations only after blending poses.
                float tipLift=low*(1-Ease(.03f,.416f,height))*(membrane?1:extend);
                float rake=6.91f+5.3f*display*L(Branch.SailWings);
                bones[wings[i]].localRotation=Quaternion.AngleAxis(s*groundLift,Vector3.forward)*
                    Quaternion.AngleAxis(-rake*tipLift,Vector3.right)*shoulder;
                bones[elbows[i]].localRotation=Quaternion.Inverse(shoulder)*elbow;
                // Align the fan's long axis with the hand. Closing it stacks
                // feathers or digits without shortening them along the span.
                var axis=Quaternion.AngleAxis(s*42,Vector3.forward);
                bones[wrists[i]].localRotation=Quaternion.Inverse(elbow)*wrist*axis;
                bones[wingTips[i]].localRotation=Quaternion.Inverse(axis);
            }
        }
    }
}
