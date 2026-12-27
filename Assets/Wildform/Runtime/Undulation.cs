using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Each sample stores lateral displacement, resting offset, fore/aft
        // compensation and cross-section tilt. Two guard samples support cubic
        // interpolation of the same field from either pass of Porcelain.shader.
        const int BendSamples = 96;
        static readonly int BendDataId = Shader.PropertyToID("_BendData");
        static readonly int BendRangeId = Shader.PropertyToID("_BendRange");
        static readonly int BendLiftId = Shader.PropertyToID("_BendLift");
        Vector4[] bend, bendLift;
        Vector3[] restSpine;
        bool spatial;
        float bendMin, bendDensity;
        bool bending;
        float groundSolve;

        // Shared with the generated torso. Use its actual rest arc even on
        // the shallow curve of a creature with legs.
        // Widen the bends with the animal. The same scale applies to the
        // resting and travelling arcs so the spine retains its material length.
        float BendScale => Sqrt(1+.24f*(genes.Scale(Proportion.BodyLength)-1)
            +.72f*(genes.Scale(Proportion.BodyThickness)-1)+.12f*(genes.Scale(Proportion.TailLength)-1));

        float RestBend(float z,float rank)
        {
            rank*=1+.047f*genes[Modifier.Curvature];
            if(HasLegs)return rank*.17f*Sin(z*2.04f)*Ease(-.51f,.98f,z);
            float scale=BendScale;
            return rank*.813f*scale*Sin(z*1.53f/scale-.259f)*Ease(.046f,1.204f*scale,z);
        }

        // Share a station across a whole articulated part. Only the joint
        // where it meets the flexible spine needs a partial influence.
        (int joint,float weight) WaveAnchor(int i)
        {
            var w=mesh.WeightAt(i);
            int a=waveRoots[w.boneIndex0], b=waveRoots[w.boneIndex1];
            if(a<0)return (b,w.weight1);
            return (a,b<0?w.weight0:1);
        }

        // Use the same resting section for a part, its joints and growth
        // origins. Keep the contours of the face ahead of the head pivot.
        Vector3 FitToSpine(Vector3 p,int joint,float weight)
        {
            if(joint<0 || !Has(Trait.Sinuous))return Reshape(p);
            // Profiled heads already use Skull. On walking forms the sides
            // and back are fitted to the much shallower standing curve.
            if(joint==head?hasProfile:HasLegs)return Reshape(p);
            float station=pivots[joint].z;
            if(joint==head)station=Min(p.z,station);
            var fitted=BodyMap(new Vector3(p.x,p.y,station));
            float depth=joint==head?1:SinuousWidth(station,L(Trait.Sinuous));
            fitted.z+=(p.z-station)*depth;
            return weight>=1?fitted:Vector3.Lerp(Reshape(p),fitted,weight);
        }

        // Project a ground-shadow sample back onto the bent centerline.
        public float UndulationX(float z)
        {
            float k=L(Trait.Sinuous);
            if (!bending) return RestBend(z,k);
            float station=z-BendAt(z).z;
            station=z-BendAt(station).z;
            return RestBend(station,k)+BendAt(station).x;
        }

        // Vertical displacement at the same projected station as UndulationX.
        public float UndulationY(float z)
        {
            if(!spatial)return 0;
            float station=z-BendAt(z).z;
            return BendAt(z-BendAt(station).z,bendLift).x;
        }

        Vector4 BendAt(float z,Vector4[] field=null)
        {
            field??=bend;
            float sample = Clamp((z-bendMin)*bendDensity,0,BendSamples-3);
            int i = Min(FloorToInt(sample),BendSamples-4);
            float t=sample-i;
            var a=field[i];
            var b=field[i+1];
            var c=field[i+2];
            var d=field[i+3];
            var v=.5f*(c-a);
            var q=a-2.5f*b+2*c-.5f*d;
            var r=.5f*(d-a)+1.5f*(b-c);
            return b+t*(v+t*(q+t*r));
        }

        // As the feet lift off, hand the whole limb back to the flight
        // deformation. Match the horizontal part of Porcelain's BendSkin
        // at the shoulder before solving toward the planted ankle.
        const float BendRadius=.75f;
        Vector3 BentSocket(Vector3 p,float station)
        {
            var curve=BendAt(station);
            float x=p.x-curve.y;
            float arm=x/BendRadius;
            float u=x/Sqrt(1+arm*arm);
            float cosine=Sqrt(Max(.04f,1-curve.w*curve.w));
            p.x+=groundSolve*(curve.x+(cosine-1)*u);
            p.z+=groundSolve*(curve.z-curve.w*u);
            return p;
        }

        float WaterHeight()
        {
            if(!Aquatic)return 0;
            float drift=.184f+.046f*Sin(1.113f*age-.472f);
            float glide=Has(Trait.Mantled)?
                .396f+.104f*run+.081f*Sin(Tau*motion.fin-.28f)+.148f*run*JetPressure:
                .356f+.143f*run+.067f*Sin(age*1.456f)-.019f*Sin(Tau*motion.wave);
            float buoyancy=L(Trait.Sinuous)*(.27f+.17f*swim+.059f*Sin(Tau*motion.wave));
            buoyancy+=flukeStroke*swim*(.22f+.13f*run);
            return (1-air)*(Lerp(drift,glide,swim)+veilLift+buoyancy);
        }

        BodyPose WaterAndBellyBody()
        {
            float wave=Tau*motion.wave;
            if(Has(Trait.Mantled))
            {
                float fin=Tau*motion.fin;
                // A brief ejection propels the tapered end forward (+Z).
                // Refill over a longer interval with the arms streaming behind.
                float impulse=Pulse(motion.wave-.093f)-.47f;
                return new BodyPose
                {
                    drive=Lerp(.077f*Cos(fin),.703f*impulse,run),
                    pitch=Lerp(3.671f+1.54f*Sin(fin),-3.73f-4.86f*impulse,run),
                    roll=Sin(fin-.39f)*2.33f,
                    yaw=Sin(age*1.517f)*1.65f,
                    nod=1.38f*Sin(wave-.35f),
                    stretch=.029f*run*JetPressure
                };
            }
            // The spine supplies the entire slither. A second nod or roll
            // here would rock the skull even with its section held steady.
            if(Has(Trait.Sinuous))return default;
            if(Aquatic)
            {
                return new BodyPose
                {
                    pitch=Lerp(.949f*Sin(age*1.456f-.739f),-.92f*Sin(wave-.69f),flukeStroke),
                    roll=(2.47f+1.07f*run)*Sin(wave-.83f)*(1-.51f*flukeStroke),
                    look=-.938f*Cos(wave)*(1-.86f*flukeStroke)
                };
            }
            // The starter and other limbless bodies pull the rear forward
            // behind an advancing head, transferring the wave along the belly.
            return new BodyPose
            {
                side=.071f*Sin(gait),
                yaw=3.87f*Sin(gait),
                pitch=-1.74f*Cos(gait),
                hips=-6.73f*Sin(gait-1.264f),
                drive=-.118f*Cos(gait-.583f),
                stretch=(.086f+.06f*run)*Cos(gait),
                pressure=-(.093f+.062f*run)*Cos(gait-.443f),
                neck=3*Sin(gait-1.196f)
            };
        }

        void SetBendRange(Vector4 range)
        {
            material.SetVector(BendRangeId,range);
            if(veil!=null)veil.SetVector(BendRangeId,range);
        }

        void Undulate(float kick,float cuePhase)
        {
            float serpent=L(Trait.Sinuous);
            float swimmer=Aquatic && !Has(Trait.Mantled)?Max(.581f,L(Trait.Streamlined)):0;
            bool inFlight=serpent>0 && air>0;
            bool vertical=inFlight || flukeStroke>0;
            bool stepping=HasLegs && serpent>0 && walk>0;
            if(spatial && !vertical)
            {
                System.Array.Clear(bendLift,0,bendLift.Length);
                material.SetVectorArray(BendLiftId,bendLift);
                if(veil!=null)veil.SetVectorArray(BendLiftId,bendLift);
            }
            spatial=vertical;
            bool active=HasLegs ? stepping || inFlight : serpent>0 || swimmer>0;
            if(!active)
            {
                if(bending)SetBendRange(Vector4.zero);
                bending=false;
                return;
            }
            bending=true;
            groundSolve=HasLegs?1-Ease(.2f,.45f,motion.launch):0;
            bend??=new Vector4[BendSamples];
            bendMin=Min(-1.12f,Bounds.min.z);
            float end=Bounds.max.z;
            float spacing=(end-bendMin)/(BendSamples-3);
            bendDensity=1/spacing;
            float phase=motion.wave*Tau;
            bool divided=Has(Trait.ForkedTail) && Aquatic;
            float fork=divided?pivots[foilRays[0]].z:
                Has(Trait.CrescentTail)?TailJoin()+CrescentLength*genes.Scale(Proportion.TailLength):
                Has(Trait.FanTail)?pivots[tail[^1]].z:end;
            float scale=BendScale;
            float waveNumber=Clamp(5.872f/(fork+1.05f),.904f/scale,1.7f);
            float amplitude=Lerp(.219f,Lerp(.564f,.846f,run),walk);
            float flexibility=Sqrt(genes.Scale(Modifier.Flexibility));
            // Preserve a change at each flexibility step while limiting how
            // far a travelling crest can outrun the available spine length.
            float Flex(float gain)=>flexibility<1?flexibility:1+gain*(flexibility-1);
            float curve=1+.025f*genes[Modifier.Curvature];
            float wavelength=Lerp(1.285f,1.493f,run*walk)*curve;

            // Send one bend aft per stride. The lead shoulder leans over
            // its supporting foot at midstance. The hip on that side takes
            // the load on the next hind contact. Long trunks can fit more
            // than one crest, but short ones should never kink.
            float fore=0,span=1,stepPhase=0,stepFrequency=0,swing=0;
            if(stepping)
            {
                fore=pairCount>1?limbs[0].root.z:0;
                span=Max(.6f,pairCount>1?limbs[2*pairCount-2].root.z-fore:rump);
                float support=Touchdown(0,0)+.5f*SupportTime(false,run);
                float hind=Touchdown(1,0)+.5f*SupportTime(true,run);
                float lag=Radial || BirdStance?.69f:1+hind-support;
                stepPhase=gait-Tau*support;
                stepFrequency=Clamp(Tau*lag/span,.94f/scale,1.68f/scale);
                swing=serpent*Min(scale,1.6f)*Lerp(.118f,.244f,Ease(.86f,4,span));
                swing*=flexibility*curve;
                swing*=Gallop?1-.51f*run:1-.16f*run;
                if(Radial || Has(Trait.Pillars))swing*=.74f;
            }
            float StepBend(float z,float rest)
            {
                float along=z-fore;
                float waist=Sin(PI*Clamp01(along/span));
                float free=Ease(span,span+1.64f*scale,along);
                float flex=.41f+.59f*waist*waist+.82f*free;
                float offset=-swing*flex*Cos(stepPhase-stepFrequency*along);
                return Lerp(rest,offset*Ease(-.57f,.51f,z),walk);
            }

            // Leave a straight section through the skull, including its
            // tangent. Short trunks have less room to turn behind the head.
            // Measure the trunk alone so adding a tail cannot widen the gait.
            float breadth=serpent*Lerp(.42f,1,Ease(1.5f,3.86f,rear/scale));
            float rampEnd=Clamp(.65f*rear,.8f*scale,1.76f*scale);
            float Slither(float s,float z)
            {
                float crest=Lerp(.691f,.608f,run*walk)*Flex(.39f);
                float taper=1-.396f*Ease(Max(.684f,end-1.47f),end,z);
                return scale*crest*taper*Sin(wavelength*s/scale-.243f-phase);
            }

            float Swim(float z)
            {
                // A stiff head and trunk, then a growing oscillation at the
                // peduncle. The lobes of the caudal fin turn together.
                float station=Min(z,fork);
                float t=Clamp01((station-.034f)/(fork-.034f));
                float angle=station*waveNumber-phase;
                float sway=(.062f+.938f*SmoothStep(0,1,t*t))*Sin(angle);
                float blade=Max(z-fork,0)*waveNumber*.824f*Cos(angle);
                float headX=-.062f*Sin(phase)+.037f*z*Cos(phase);
                return swimmer*amplitude*(1-.946f*flukeStroke)*Lerp(headX,sway+blade,Ease(-.11f,.58f,station));
            }

            // A crest builds behind the rib cage. At the fork its envelope
            // levels off, so the blade pitches with the last vertebra and
            // trails the upstroke and downstroke as a single hydrofoil.
            float spanZ=Max(.6f,fork*.91f);
            const float travel=3.63f;
            float heave=flukeStroke*Min(.15f*spanZ,Lerp(.213f,Lerp(.916f,1.176f,run),walk));
            heave*=Sqrt(genes.Scale(Modifier.TailFlex));
            // The Power stroke cue takes over the same curve for one beat.
            float thrust=kick*Min(.15f*spanZ,.88f);
            float drive=Tau*cuePhase+travel;
            float bladePitch=-travel/spanZ*((1-kick)*heave*Cos(phase-travel)+thrust*Cos(drive-travel));
            float Fluke(float z)
            {
                float t=Clamp01(1+(z-fork)/spanZ);
                float envelope=t*t*t*(4-3*t);
                float rise=(1-kick)*heave*Sin(phase-travel*t);
                if(kick>0)rise+=thrust*Sin(drive-travel*t);
                return envelope*rise+Max(z-fork,0)*bladePitch;
            }

            // Keep the wavelength stable on long forked swimmers. Changing
            // frequency already accelerates the stroke. Also shortening the
            // wavelength can reverse the wave at the far end during a burst.
            float waterK=(divided?.87f:Lerp(.87f,1.117f,run*swim))*curve/scale;
            float Serpent(float s,float z)
            {
                float envelope=breadth*Ease(.08f*scale,rampEnd,z);
                if(!Aquatic)return envelope*Slither(s,z);
                // In water the caudal end pushes a larger wave.
                float k=waterK;
                float power=(Lerp(.68f,.87f,swim)+.046f*run)*Flex(.28f);
                float drive=power*Lerp(.83f,1.06f,Ease(.21f*fork,fork,z));
                float angle=k*s-phase-.42f;
                float wave=drive*Sin(angle)/k;
                float blade=Max(0,z-fork);
                if(blade>0)wave=drive*(Sin(angle-k*blade)/k+blade*Cos(angle-k*blade));
                return envelope*wave;
            }

            // Use distance along the body for the phase. Hold the skull and
            // shoulder nearly steady, let the belly droop, then carry each
            // crest aft. Short or heavy bodies bend through a smaller arc.
            float shoulder=inFlight && genes.CanFly?pivots[wings[0]].z:.32f;
            float train=Max(.65f,rear-shoulder);
            float ramp=Clamp(.59f*train,.72f,2.85f);
            float waveScale=serpent*(.52f+.48f*Ease(1,4.3f,train))*(1-.19f*L(Trait.Bulk));
            float frequency=Tau/(4.23f+.49f*train);
            float skyPhase=Tau*motion.skyWave;
            float strength=waveScale*(1-.264f*soaring)*flexibility;
            float pulse=Min(1,1.74f/Max(1,wingHz))*(1-soaring);
            Matrix4x4 spine=default;
            if(vertical)
            {
                if(restSpine==null)
                {
                    restSpine=new Vector3[BendSamples];
                    bendLift=new Vector4[BendSamples];
                    for(int i=0;i<BendSamples;i++)
                    {
                        float at=bendMin+(i-1)*spacing;
                        restSpine[i]=BodyMap(new Vector3(0,AxisY(at),at));
                    }
                }
                spine=root.worldToLocalMatrix*bones[body].localToWorldMatrix*Matrix4x4.Translate(-pivots[body]);
            }

            // Sample the propulsive phase at the common hinge, in the same
            // arc length coordinates used to displace the trunk below.
            int hinge=divided?CeilToInt((fork-bendMin)*bendDensity)+1:-1;
            float along=bendMin-spacing;
            float correction=0;
            float still=RestBend(along,serpent);
            float previous=HasLegs?still:serpent>0?Serpent(along,along):Swim(along);
            float previousLift=0;
            for(int i=0;i<BendSamples;i++)
            {
                float z=bendMin+(i-1)*spacing;
                float rest=RestBend(z,serpent);
                float segment=Sqrt(spacing*spacing+(rest-still)*(rest-still));
                along+=segment;
                if(i==hinge)
                {
                    float station=along-(z-fork)*bendDensity*segment;
                    forkBeat=serpent>0?phase+.42f-waterK*station:phase-waveNumber*fork;
                }
                float x=stepping?StepBend(z,rest):HasLegs?rest:serpent>0?Serpent(along,z):Swim(z);
                float y=0;
                if(inFlight)
                {
                    float aft=Max(0,along-shoulder);
                    float free=Ease(0,ramp,aft);
                    float trail=Ease(0,train+.6f,aft);
                    float blend=Ease(.20f+.176f*trail,.946f,motion.launch);
                    float wave=frequency*aft-skyPhase;
                    float drift=.062f*Sin(age*1.27f-aft*.37f);
                    float side=strength*(.057f+.261f*free)*Cos(wave)+serpent*drift;
                    x=Lerp(x,side,blend);
                    float follow=.075f*pulse*Sin(wingAngle-aft*1.63f-.32f);
                    float arc=(.51f+.17f*trail)*Sin(wave)+follow;
                    float droop=.246f+.139f*trail+.19f*(1-air);
                    y=blend*free*(strength*arc-waveScale*droop);
                }
                else if(flukeStroke>0)y=Fluke(z);
                if(vertical)bendLift[i]=new Vector4(y,spine.MultiplyPoint3x4(restSpine[i]).y,0,groundSolve);
                // Solve the longitudinal component of each segment. This
                // prevents the tail stretching on the way into a tight bend.
                float dx=x-previous;
                float dy=y-previousLift;
                float advance=Sqrt(Max(segment*segment*.086f,segment*segment-dx*dx-dy*dy));
                correction+=(advance-spacing)*Ease(-.391f,.287f,z);
                // On land the stride solver fixes the separation of the
                // girdles. Uncoil longitudinally only as the legs lift.
                bend[i]=new Vector4(x-rest,rest,HasLegs?correction*air:correction,0);
                still=rest;
                previous=x;
                previousLift=y;
            }
            // Ease out of the unrotated rest pose as each section turns.
            float yawWeight=HasLegs?Lerp(.84f*walk,.976f,Ease(0,.42f,air)):serpent>0?.976f:.681f;
            for(int i=1;i<BendSamples-1;i++)
            {
                var a=bend[i-1];
                var b=bend[i+1];
                float dx=b.x+b.y-a.x-a.y;
                float dz=2*spacing+b.z-a.z;
                float dy=vertical?bendLift[i+1].x-bendLift[i-1].x:0;
                bend[i].w=yawWeight*dx/Sqrt(dx*dx+dz*dz+dy*dy);
                if(vertical)bendLift[i].z=.976f*dy/Sqrt(dy*dy+dz*dz);
            }
            bend[0]=2*bend[1]-bend[2];
            bend[^1]=2*bend[^2]-bend[^3];
            if(vertical)
            {
                bendLift[0]=2*bendLift[1]-bendLift[2];
                bendLift[^1]=2*bendLift[^2]-bendLift[^3];
                material.SetVectorArray(BendLiftId,bendLift);
                if(veil!=null)veil.SetVectorArray(BendLiftId,bendLift);
            }
            material.SetVectorArray(BendDataId,bend);
            if(veil!=null)veil.SetVectorArray(BendDataId,bend);
            SetBendRange(new Vector4(bendMin,bendDensity,vertical?2:1,serpent>0?BendRadius:.49f));
        }
    }
}
