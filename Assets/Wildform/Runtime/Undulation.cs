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

        // Shared with the generated torso. Use its actual rest arc even on
        // the shallow curve of a creature with legs.
        float RestBend(float z,float rank) => HasLegs ?
            rank*.17f*Sin(z*2.04f)*Ease(-.51f,.98f,z) :
            rank*.813f*Sin(z*1.53f-.259f)*Ease(.046f,1.204f,z);

        // Project a ground-shadow sample back onto the bent centerline.
        public float UndulationX(float z)
        {
            if (HasLegs) return 0;
            float k=L(Trait.Sinuous);
            if (!bending) return RestBend(z,k);
            float station=z-BendAt(z).z;
            station=z-BendAt(station).z;
            return RestBend(station,k)+BendAt(station).x;
        }

        Vector4 BendAt(float z)
        {
            float sample = Clamp((z-bendMin)*bendDensity,0,BendSamples-3);
            int i = Min(FloorToInt(sample),BendSamples-4);
            float t=sample-i;
            var a=bend[i];
            var b=bend[i+1];
            var c=bend[i+2];
            var d=bend[i+3];
            var v=.5f*(c-a);
            var q=a-2.5f*b+2*c-.5f*d;
            var r=.5f*(d-a)+1.5f*(b-c);
            return b+t*(v+t*(q+t*r));
        }

        float WaterHeight()
        {
            if(!Aquatic)return 0;
            float drift=.184f+.046f*Sin(1.113f*age-.472f);
            float glide=Has(Trait.Mantled)?
                .396f+.104f*run+.081f*Sin(Tau*motion.fin-.28f)+.148f*run*JetPressure:
                .356f+.143f*run+.067f*Sin(age*1.456f)-.019f*Sin(Tau*motion.wave);
            return (1-air)*(Lerp(drift,glide,swim)+veilLift);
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
            if(Aquatic)
            {
                return new BodyPose
                {
                    pitch=.949f*Sin(age*1.456f-.739f),
                    roll=(2.47f+1.07f*run)*Sin(wave-.83f),
                    look=-.938f*Cos(wave)
                };
            }
            if(Has(Trait.Sinuous))return new BodyPose { nod=1.349f*Sin(wave-.772f) };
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

        void Undulate()
        {
            float serpent=L(Trait.Sinuous);
            float swimmer=Aquatic && !Has(Trait.Mantled)?Max(.581f,L(Trait.Streamlined)):0;
            bool inFlight=serpent>0 && air>0;
            if(spatial && !inFlight)
            {
                System.Array.Clear(bendLift,0,bendLift.Length);
                material.SetVectorArray(BendLiftId,bendLift);
                if(veil!=null)veil.SetVectorArray(BendLiftId,bendLift);
                if(HasLegs)SetBendRange(Vector4.zero);
                bending=false;
            }
            spatial=inFlight;
            if((HasLegs && !inFlight) || (serpent==0 && swimmer==0))return;
            bending=true;
            bend??=new Vector4[BendSamples];
            bendMin=Min(-1.12f,Bounds.min.z);
            float end=Bounds.max.z;
            float spacing=(end-bendMin)/(BendSamples-3);
            bendDensity=1/spacing;
            float phase=motion.wave*Tau;
            float fork=Has(Trait.CrescentTail)?TailJoin()+.76f+1.03f*L(Trait.CrescentTail):
                Has(Trait.FanTail)?pivots[tail[^1]].z:end;
            float waveNumber=Clamp(5.872f/(fork+1.05f),.904f,1.7f);
            float amplitude=Lerp(.219f,Lerp(.564f,.846f,run),walk);
            float wavelength=Lerp(1.285f,1.493f,run*walk);

            float Slither(float s,float z)
            {
                // Use arc length in the rest pose as the material coordinate.
                // Successive vertebrae pass through the same travelling curve.
                float headX=.295f*Sin(-.648f-phase)+(.092f*z)*Cos(-.648f-phase);
                float crest=Lerp(.691f,.608f,run*walk);
                float taper=1-.396f*Ease(Max(.684f,end-1.47f),end,z);
                float wave=crest*Sin(wavelength*s-.243f-phase);
                float glance=(1-walk)*.086f*Sin(age*1.67f-z*.727f);
                return serpent*taper*Lerp(headX+glance,wave,Ease(-.74f,1.13f,z));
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
                return swimmer*amplitude*Lerp(headX,sway+blade,Ease(-.11f,.58f,station));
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
            float strength=waveScale*(1-.264f*soaring);
            float pulse=Min(1,1.74f/Max(1,wingHz))*(1-soaring);
            Matrix4x4 spine=default;
            if(inFlight)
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

            float along=bendMin-spacing;
            float correction=0;
            float still=RestBend(along,serpent);
            float previous=HasLegs?still:serpent>0?Slither(along,along):Swim(along);
            float previousLift=0;
            for(int i=0;i<BendSamples;i++)
            {
                float z=bendMin+(i-1)*spacing;
                float rest=RestBend(z,serpent);
                float segment=Sqrt(spacing*spacing+(rest-still)*(rest-still));
                along+=segment;
                float x=HasLegs?rest:serpent>0?Slither(along,z):Swim(z);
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
                    bendLift[i]=new Vector4(y,spine.MultiplyPoint3x4(restSpine[i]).y,0,0);
                }
                // Solve the longitudinal component of each segment. This
                // prevents the tail stretching on the way into a tight bend.
                float dx=x-previous;
                float dy=y-previousLift;
                float advance=Sqrt(Max(segment*segment*.086f,segment*segment-dx*dx-dy*dy));
                correction+=(advance-spacing)*Ease(-.391f,.287f,z);
                bend[i]=new Vector4(x-rest,rest,correction,0);
                still=rest;
                previous=x;
                previousLift=y;
            }
            // Walking rigs use no shader rotation. Ease the cross sections
            // into their airborne orientation as the feet leave the ground.
            float yawWeight=(serpent>0?.976f:.681f)*(HasLegs?Ease(0,.42f,air):1);
            for(int i=1;i<BendSamples-1;i++)
            {
                var a=bend[i-1];
                var b=bend[i+1];
                float dx=b.x+b.y-a.x-a.y;
                float dz=2*spacing+b.z-a.z;
                float dy=inFlight?bendLift[i+1].x-bendLift[i-1].x:0;
                bend[i].w=yawWeight*dx/Sqrt(dx*dx+dz*dz+dy*dy);
                if(inFlight)bendLift[i].z=.976f*dy/Sqrt(dy*dy+dz*dz);
            }
            bend[0]=2*bend[1]-bend[2];
            bend[^1]=2*bend[^2]-bend[^3];
            if(inFlight)
            {
                bendLift[0]=2*bendLift[1]-bendLift[2];
                bendLift[^1]=2*bendLift[^2]-bendLift[^3];
                material.SetVectorArray(BendLiftId,bendLift);
                if(veil!=null)veil.SetVectorArray(BendLiftId,bendLift);
            }
            material.SetVectorArray(BendDataId,bend);
            if(veil!=null)veil.SetVectorArray(BendDataId,bend);
            SetBendRange(new Vector4(bendMin,bendDensity,inFlight?2:1,serpent>0?.75f:.49f));
        }
    }
}
