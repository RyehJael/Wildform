using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public enum MotionStyle { Walk, Run, Fly, Swim, Dive }

    public sealed partial class Creature
    {
        // Phase is measured in strides, never time multiplied by a changing
        // frequency. Preserve these integrators when a trait changes the rig.
        internal struct MotionState
        {
            public float travel, pace, ground, launch, wing, wave, skyWave, fin, cruise, level, starting;
            public float paddle, dive, strideSpeed, flow, forkStream;
            public Vector2 direction;
        }

        internal struct Contact
        {
            public bool posed, planted;
            public float flexion;
            public Vector2 position, correction;
        }

        // A host can sample one rig for several animals. The stride, takeoff,
        // breathing, knee damping and contact history belong to each animal.
        public sealed class MotionTrack
        {
            internal MotionState state;
            internal float age;
            internal readonly Contact[] feet=new Contact[2*Modifiers.MaxPairs];

            public void Reset()
            {
                state=default;
                age=0;
                System.Array.Clear(feet,0,feet.Length);
            }
        }

        const float Tau=2*PI;
        MotionState motion;
        MotionTrack track;
        Vector2 displacement;
        Quaternion counterTurn;
        float stepReach, supportScale=1;
        float walk, run, air, tucked, flying, crouch, swim, soaring;
        float slowHz, fastHz, wingHz, altitude;
        float strideTime, launchTime, spineTurn, spineRoll;
        float jointResponse;
        float slowStep, fastStep, legLength, footGap, girdleSpan, strideRoom=1;
        float gait => motion.ground*Tau;
        float GroundBlend => 1-Ease(.2f,.469f,motion.launch);
        public float FlightBlend => air;
        float wingAngle => motion.wing*Tau;
        bool Aquatic { get; set; }
        float flukeStroke;
        bool Axial => !HasLegs && (Has(Trait.Sinuous) || Aquatic);
        bool Radial => InsectLegs || Has(Trait.Tentacles);
        bool InsectLegs => Has(Trait.Crawler) || Has(Trait.Filaments);
        bool Perching => Has(Branch.PerchingFeet) && !HasSlot(Slot.Legs);
        bool BirdStance => Has(Trait.Stilts) || Perching;
        bool Bound => Has(Trait.Haunches) && !Has(Branch.Sprawl);
        bool Gallop => pairCount==2 && (Has(Trait.Striders) || Bound);
        bool Equine => Has(Trait.Striders) && Has(Trait.Hooves);
        float BeatRate => Lerp(slowHz,fastHz,run);

        // A side view reads the footfall order. A higher view reveals the
        // propulsive wave, and a three-quarter view separates both wings.
        public Vector2 MovementView(float angle)
        {
            float turn=HasLegs?Clamp((Radial?51:62)-angle,0,23)*walk:0;
            float tilt=HasLegs?0:Has(Trait.Sinuous)?13:Has(Trait.Mantled)?5:Aquatic?16:0;
            if(Has(Trait.Sinuous) && genes.CanFly)
            {
                // A lower three-quarter view reveals the airborne bend. Orbit
                // controls still take ownership of the camera on the first drag.
                float side=Clamp(59-angle,-18,17);
                return new Vector2(turn+side*air,tilt*walk-18*L(Trait.Sinuous)*air);
            }
            return new Vector2(turn+Clamp(37-angle,-29,9)*air,tilt*walk);
        }

        void FitMotion(int interval)
        {
            Aquatic=genes.Swims;
            if(Aquatic && (Has(Trait.VeiledFins) || Has(Trait.ForkedTail) || FittedFins || genes.HasChanges(Modifier.TailCurve) ||
                genes.HasChanges(Modifier.TailPlane) || genes.HasChanges(Modifier.BackHeight)))
            {
                // SettleBelly aligns the ventral strip with the waterline.
                // Measure the fitted drop from that strip, allowing for a
                // bank of the mobile flippers and the trailing anal rays.
                float belly=float.MaxValue;
                foreach(var sample in underside)belly=Min(belly,sample.p.y);
                float bank=Has(Trait.Fins)||Has(Trait.VeiledFins)||Has(Trait.BladeFins)?.118f*Bounds.extents.x:.061f;
                veilLift=Max(veilLift,belly-Bounds.min.y+bank);
            }
            flukeStroke=Axial && !Has(Trait.Sinuous) && !Has(Trait.Mantled)?
                genes.HasChanges(Modifier.SwimStroke) || genes.HasChanges(Modifier.TailPlane)?
                    genes[Modifier.SwimStroke]:Max(L(Branch.FlukeTail),.54f*rorqual):0;
            float size=1-.09f*L(Trait.Length)-.106f*L(Trait.Bulk)+.087f*Max(L(Trait.Lithe),L(Branch.CatStride));
            (slowHz,fastHz)=genes.Equipped(Slot.Legs) switch
            {
                Trait.Pillars => (.75f,1.57f),
                Trait.Stilts => (1.17f,2.17f),
                Trait.Crawler => (1.49f,2.93f),
                Trait.Filaments => (1.83f,3.37f),
                Trait.Tentacles => (.89f,1.67f),
                Trait.Haunches => (.91f,1.81f),
                Trait.Striders when Equine => (.905f,1.84f),
                Trait.Striders => (1.18f,2.16f),
                _ when HasLegs => (1.32f,2.47f),
                _ when Has(Trait.Sinuous) => Aquatic?(.46f,.926f):(.473f,1.12f),
                _ when Has(Trait.Mantled) => (.741f,1.262f),
                _ when Aquatic => (.697f,1.48f),
                _ => (.797f,1.58f)
            };
            if(Perching)(slowHz,fastHz)=(1.61f,2.73f);
            if(Has(Branch.Sprawl))(slowHz,fastHz)=(.721f,1.569f);
            slowHz=Lerp(slowHz,.314f,flukeStroke);
            fastHz=Lerp(fastHz,.514f,flukeStroke);
            float deliberate=1-.185f*L(Branch.LongStride)-.117f*L(Branch.StoutStride);
            size*=deliberate;
            float legs=genes.Scale(Proportion.LegHeight);
            float bulk=genes.Scale(Proportion.BodyThickness);
            float length=genes.Scale(Proportion.BodyLength);
            float neck=genes.Scale(Proportion.NeckLength);
            float tailScale=genes.Scale(Proportion.TailLength);
            float spanScale=genes.Scale(Proportion.Wingspan);
            // A longer supporting leg swings like a longer pendulum. A long
            // swimmer adds travelling crests instead of slowing every stroke.
            strideTime=Sqrt(Max(.43f,legs+.34f*(bulk-1)+.085f*(length-1)+.06f*(neck-1)));
            slowHz*=size/strideTime;
            fastHz*=size/strideTime;
            // Limit whole-rig rotation as the lever arm grows. Head, neck,
            // tail and wing articulation still have their own local motion.
            spineTurn=1/Max(.68f,1+.63f*(length-1)+.32f*(tailScale-1)+.19f*(neck-1));
            spineRoll=1/Sqrt(Max(.49f,legs+bulk-1+.26f*(neck-1)+.4f*(spanScale-1)));
            float wingRank=genes.CanFly?wingMaturity:SlotRank(Slot.Sides);
            wingHz=Has(Trait.MothWings)?4.61f:Has(Trait.BatWings)?1.163f:Has(Trait.Stilts)?2.08f:1.576f;
            wingHz*=size*(1+.395f*(1-wingRank));
            if(Has(Branch.MosaicWings))wingHz=2.87f;
            if(Has(Branch.SailWings))wingHz=.982f;
            if(Has(Branch.HoverWings))wingHz=3.664f+3.336f*L(Branch.HoverWings);
            wingHz/=Sqrt(spanScale);
            launchTime=(Has(Trait.BatWings)?.995f:Has(Trait.MothWings)?.585f:.792f)*Pow(spanScale,.35f);
            // Reserve room for the low point of the sweep, including on
            // legless bodies and with full-size wings on a very short stance.
            if(genes.CanFly)
            {
                float span=Bounds.extents.x-Abs(pivots[wings[1]].x);
                float down=Has(Trait.MothWings)?1.86f*wingRank*spanScale:span*.828f;
                down*=1+ExtraReach*wingDisplay;
                altitude=Max(1.22f+.85f*wingRank,down-pivots[wings[1]].y+.89f);
            }
            else altitude=1.84f;
            if(motion.launch<=0)motion.level=altitude;
            if(tailStart>0)MeasureTrain();
            // Supply an explicit mount channel on every mesh the shader can
            // bend. An absent UV set can alias other texture coordinates.
            if(Has(Trait.Sinuous) || (Axial && !Has(Trait.Mantled)))
            {
                // Feather stations depend on the folded mesh. All other
                // anchors can be calculated while the skeleton is fitted.
                if(waveVertices==null)FitWaveAnchors();
                model.SetUVs(2,waveVertices);
                waveVertices=null;
            }
            if(genes.CanFly)FitFlightView(interval);
        }

        // A stride is a *shared* distance. The front and rear legs inevitably
        // have different arcs but each carries the body at the same velocity.
        void MeasureStride(Trait? leg,bool radial)
        {
            legLength=limbs[0].reach;
            for(int i=1;i<pairCount*2;i++)legLength=Min(legLength,limbs[i].reach);
            if(radial)
            {
                slowStep=strideLimit*.96f;
                fastStep=strideLimit*1.15f;
                return;
            }
            bool tall=BirdStance, pillar=leg==Trait.Pillars;
            float gap=float.MaxValue;
            if(pairCount>1)
                for(int i=0;i<(pairCount-1)*2;i++)
                {
                    var fore=limbs[i];
                    var hind=limbs[i+2];
                    gap=Min(gap,hind.ankle.z-hind.toe-fore.ankle.z-fore.heelLength);
                    // The usable space between the elbows and stifles also
                    // depends on the thickness of the upper leg muscles.
                    girdleSpan=hind.root.z-fore.root.z;
                    float room=girdleSpan-fore.depth-hind.depth;
                    strideRoom=Min(strideRoom,Ease(.132f,.461f,room/legLength));
                }
            gap=Max(.126f*LimbScale,gap-.066f*LimbScale);
            footGap=gap;
            // At a walk the next foot lifts before a full pair of opposed
            // excursions can coincide. Only the inner sweep needs limiting.
            slowStep=Min((tall?.329f:pillar?.258f:leg==null?.204f:.308f)*legLength,gap*.553f);
            fastStep=Min((tall?.411f:pillar?.337f:leg==null?.262f:.327f)*legLength,gap*(Gallop?.509f:.583f));
            slowStep*=Lerp(.758f,1,strideRoom);
            fastStep*=Lerp(.733f,1,strideRoom);
            float reach=1-.277f*L(Branch.Sprawl)-.114f*L(Branch.StoutStride)-(Perching?.234f:0);
            slowStep*=reach;
            fastStep*=reach;
            strideLimit=Max(slowStep,fastStep);
            SupportRadius+=strideLimit;
        }

        // A supporting foot moves from -reach to +reach over one duty
        // interval. Inverting that slope converts actual travel to cycles.
        // Tiny feet can otherwise need dozens of cycles per second. Lengthen
        // the reach within the fitted stance, then shorten contact time so
        // even a quick step still travels at the speed of the ground.
        float TravelCycles(float dt)
        {
            float distance=displacement.magnitude;
            if(!HasLegs)return Min(dt*3.4f,distance/Max(.5f,Length));
            // Keep the last step in world space when the body turns. On a
            // reversal pass through a gathered stance instead of swapping
            // fore and aft feet in a single frame. FollowGround still uses
            // the actual, unfiltered displacement during support.
            var prior=counterTurn*new Vector3(motion.direction.x,0,motion.direction.y);
            motion.direction=new Vector2(prior.x,prior.z);
            if(distance>1e-6f)
                motion.direction=Vector2.Lerp(motion.direction,-displacement/distance,
                    motion.travel<=dt*8 || motion.direction.sqrMagnitude<.00001f ? 1 : 1-Exp(-dt*24));

            float stride=Max(.0001f,2*stepReach/SupportTime(false,run));
            float hz=distance/(Max(dt,.00001f)*stride);
            float normal=Lerp(2.55f,3.62f,run)*(InsectLegs?1.18f:1);
            float speed=Min(hz,normal*5);
            // Filter stride length and duty, never the distance travelled.
            // Short tentative steps at low stick deflection also reduce
            // shoulder heave. The first full step settles over ~100 ms.
            motion.strideSpeed=Lerp(motion.strideSpeed,speed,1-Exp(-dt*23));
            float small=Lerp(.22f,1,Ease(.04f,Min(1.16f,slowHz),motion.strideSpeed));
            walk*=small;
            float excess=Max(0,motion.strideSpeed-normal);
            float limit=normal+1.06f*excess/(1.06f+excess);
            float stretch=Max(1,motion.strideSpeed/limit);
            float extension=Min(Sqrt(stretch),Radial?1.51f:1.34f);
            stepReach*=extension;
            supportScale=extension/stretch;
            // An impulse or a leap can outrun the stride. Cap the beat
            // through the transient instead of skipping a recovery arc.
            return Min(dt*(normal+1.06f),distance/(stride*stretch*small));
        }

        void AdvanceMotion(float dt,MotionSpeed speed,MotionStyle style)
        {
            jointResponse=dt<=0?1:1-Exp(-dt*42);
            bool driven=track!=null;
            if(!driven)motion.paddle=motion.dive=0;
            bool fast=speed==MotionSpeed.Fast;
            bool takeoff=(driven?style==MotionStyle.Fly:fast) && genes.CanFly;
            bool water=driven && style is MotionStyle.Swim or MotionStyle.Dive;
            bool traveling=speed!=MotionSpeed.Idle && !takeoff;
            float before=motion.launch;
            float takeoffSeconds=launchTime;
            motion.launch=MoveTowards(before,takeoff?1:0,dt/takeoffSeconds);
            air=Ease(.198f,.965f,motion.launch);
            tucked=Ease(.288f,.78f,motion.launch);
            flying=Ease(.028f,.435f,motion.launch);
            crouch=Ease(0,.18f,motion.launch)*(1-Ease(.18f,.332f,motion.launch));
            // Make the first and last steps last one support interval. A
            // long-legged animal needs longer to set its last foot down.
            // Keep walking into a launch until the feet actually leave the floor.
            float ramp=traveling?1:0;
            float timing=1+.254f*(1-motion.travel);
            float cadence=Max(.843f/Sqrt(strideTime),slowHz);
            if(driven)
            {
                motion.travel=MoveTowards(motion.travel,ramp,dt*8);
                motion.paddle=MoveTowards(motion.paddle,water?1:0,dt*5);
                motion.dive=MoveTowards(motion.dive,style==MotionStyle.Dive?1:0,dt*4);
            }
            else if(!HasLegs || motion.launch>=.469f)
                motion.travel=MoveTowards(motion.travel,ramp,dt*(takeoff?4.8f:2.84f));
            else if(!takeoff)
            {
                // Leave rest at the beginning of a support, not a frame
                // before the foot would have touched down at full stride.
                if(traveling && motion.travel==0 && motion.launch==0)
                    motion.ground=motion.ground<.5f?0:.5f;
                motion.starting=motion.travel is 0 or 1?ramp:MoveTowards(motion.starting,ramp,dt*5.47f);
                if(traveling || motion.pace<.389f)
                    motion.travel=MoveTowards(motion.travel,ramp,dt*cadence*timing/SupportTime(false,0));
            }
            bool accelerate=fast && !takeoff && (!HasLegs || motion.travel>=.419f);
            float decelerating=Ease(0,1,motion.pace);
            motion.pace=MoveTowards(motion.pace,accelerate?1:0,dt/(Gallop?.724f:.416f));
            walk=Ease(0,1,motion.travel)*GroundBlend;
            run=Ease(0,1,motion.pace);
            decelerating=Max(0,decelerating-run);
            swim=driven?motion.paddle*walk:Aquatic?walk:0;
            // The raised fork takes longer to trail out and recover than the
            // torso takes to start moving. Keep that transition on the track.
            if(Has(Trait.ForkedTail))
                motion.forkStream=MoveTowards(motion.forkStream,swim,
                    dt*(swim>motion.forkStream?1.43f:1.08f)/Max(.8f,Sqrt(tailScale)));
            stepReach=Lerp(slowStep,fastStep,run);
            supportScale=1;
            float phaseSpeed=HasLegs && motion.travel>0?
                Lerp(Lerp(cadence,slowHz,Ease(.804f,1,motion.travel))*timing,fastHz,run):
                BeatRate*(.692f+.308f*walk);
            // As the four beats spread apart after a gallop the leading
            // hind foot has farther to go before its next recovery.
            float follow=Gallop?.213f*decelerating*walk:0;
            float cycles=driven && !water && !takeoff?TravelCycles(dt):dt*phaseSpeed+follow;
            motion.ground=Repeat(motion.ground+cycles,1);
            if(genes.CanFly)motion.level=Lerp(motion.level,altitude,1-Exp(-dt*4));
            // Large wings can coast briefly between bouts of beating. Small
            // wings and moths need continuous power to stay aloft.
            if(motion.launch==0)motion.cruise=0;
            else if(takeoff)motion.cruise=Repeat(motion.cruise+dt,7.316f);
            float glide=Ease(3.384f,4.294f,motion.cruise)*(1-Ease(4.731f,5.467f,motion.cruise));
            soaring=Has(Trait.MothWings)||Has(Branch.HoverWings)?0:
                glide*Ease(.49f,.974f,wingMaturity)*Ease(.531f,1,air);
            // The wings open during anticipation. From the high point the first
            // power stroke drives the launch. Keep beating through the flare.
            if(motion.launch<=0)motion.wing=0;
            else if(!takeoff || motion.launch>.323f)
            {
                float active=takeoff?Min(dt,(motion.launch-.323f)*takeoffSeconds):dt;
                float effort=1+.043f*Sin(2.613f*motion.cruise)-.43f*soaring;
                motion.wing=Repeat(motion.wing+active*wingHz*effort,1);
            }
            float stream=Has(Trait.Sinuous)?(Aquatic?.123f:0):Has(Trait.Mantled)?.314f:.323f;
            if(driven)
            {
                float rate=Min(3.2f,displacement.magnitude/Max(.0001f,dt*Length));
                motion.flow=Lerp(motion.flow,rate,1-Exp(-dt*16));
            }
            float stroke=driven?Clamp(motion.flow,.65f,2.5f):BeatRate;
            if(flukeStroke>0)
            {
                stream=Lerp(stream,.079f,flukeStroke);
                if(driven)
                {
                    stroke=Lerp(stroke,Clamp(motion.flow*1.52f,slowHz*.84f,fastHz*1.14f),flukeStroke);
                }
            }
            motion.wave=Repeat(motion.wave+dt*Lerp(stream,stroke,walk),1);
            if(Has(Trait.Sinuous) && motion.launch>0)
            {
                // Carry a separate phase through wingbeats, glides and speed
                // reversals. The trunk trails the shoulders at a lower frequency.
                float cycle=(.52f+.126f*Min(2,wingHz))*(1-.135f*L(Trait.Length));
                motion.skyWave=Repeat(motion.skyWave+dt*cycle*(1-.246f*soaring),1);
            }
            float fins=Has(Trait.Mantled)?Lerp(1.134f,1.73f,run):BeatRate;
            if(water)fins=stroke+.31f;
            motion.fin=Repeat(motion.fin+dt*Lerp(.538f,fins,walk),1);
        }

        // Touchdowns, as fractions of one stride. Side zero steps first in a
        // walk. The foot of the same side follows its hind foot one beat later.
        float Touchdown(int row,int side)
        {
            if(Has(Trait.Tentacles))return side*.5f-row*Min(.333f,1/(pairCount+.35f));
            if(Has(Trait.Filaments))return (side+row)*.5f;
            if(Has(Trait.Crawler))return side*.5f+row*Lerp(.386f,.5f,run);
            if(pairCount>2)return side*.5f-row*Lerp(.293f,.431f,run);
            if(BirdStance || pairCount==1)return side*.5f;
            bool front=row==0;
            if(Has(Branch.Sprawl))return side*.5f+(front?Lerp(.358f,.479f,run):0);
            if(Has(Trait.Pillars))return side*.5f+(front?Lerp(.197f,.25f,run):0);
            float slow=side*.5f+(front?(Bound?.194f:.251f-.159f*L(Branch.LongStride)):0);
            // A single gathered suspension in a transverse gallop, two in a
            // rotary gallop. Spring legs push off together in a looser bound.
            float fast=Equine?(front?.362f:.059f)+.168f*side:
                Bound?(front?.548f:.056f)+side*.065f:
                front?.618f-.112f*side:.022f+.112f*side;
            return Lerp(slow,Gallop?fast:(side*.5f+(front?.5f:0)),run);
        }

        float Duty(bool hind)=>supportScale*SupportTime(hind,run);

        float SupportTime(bool hind,float pace)
        {
            if(Has(Trait.Pillars))return Lerp(hind?.666f:.696f,hind?.43f:.484f,pace);
            if(Perching)return Lerp(.663f,.524f,pace);
            if(BirdStance)return Lerp(.633f,.358f,pace);
            if(Has(Branch.Sprawl))return Lerp(.724f,.553f,pace);
            if(InsectLegs)return Lerp(.649f,.523f,pace);
            if(Has(Trait.Tentacles))return Lerp(.686f+.086f*LegRank,.553f,pace);
            if(!Gallop)return Lerp(.636f,.452f,pace);
            return Lerp(Bound?.663f:.631f,Equine?.238f:Bound?.224f:.211f,pace);
        }
    }
}
