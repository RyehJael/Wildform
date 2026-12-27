using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        float age;
        static readonly int SkinScaleId=Shader.PropertyToID("_SkinScale");
        static readonly int PulseId=Shader.PropertyToID("_Pulse");
        public float FloatHeight { get; private set; }

        struct BodyPose
        {
            public float side, rise, drive, pitch, yaw, roll;
            public float hips, back, flex, pressure, stretch;
            public float neck, nod, look, thrust;
        }

        // The withers and pelvis crest separately above the supporting legs.
        // Use the same touchdown times here and in the foot solver.
        BodyPose GroundBody()
        {
            float length=legLength/Sqrt(genes.Scale(Proportion.LegHeight));
            float phase=motion.ground;
            float stagger=Touchdown(0,0);
            float rear=Cos(2*Tau*(phase-.5f*Duty(true)));
            float fore=Cos(2*Tau*(phase-stagger-.5f*Duty(false)));
            bool pillar=Has(Trait.Pillars);
            float counter=Cos(gait-Tau*(stagger*.5f+.31f));
            float shift=-counter;
            float rate=1-.38f*run;
            BodyPose p=default;
            if(Radial)
            {
                bool soft=Has(Trait.Tentacles);
                float wave=Sin(gait-.65f);
                p.rise=Min(floor,.62f)*(soft?.025f:.042f)*fore;
                p.side=(soft?.021f:.034f)*shift;
                p.roll=(soft?.65f:1.52f)*wave;
                p.yaw=wave*(soft?1.7f:2.67f);
                p.hips=-p.yaw*1.38f;
                p.pressure=soft?.037f*Cos(gait):.01f*fore;
                p.nod=-1.16f*fore;
            }
            else if(Has(Branch.Sprawl))
            {
                float pivot=Sin(gait-.424f);
                p.rise=.023f*fore;
                p.side=-.053f*pivot;
                p.yaw=(4.24f+2.713f*run)*pivot;
                p.hips=-p.yaw*1.429f;
                p.roll=-2.49f*shift;
                p.neck=-.857f*fore;
                p.nod=.497f*fore;
            }
            else if(BirdStance || pairCount==1)
            {
                // Avian hold-and-thrust. The head lags above the support foot,
                // then reaches quickly forward as the opposite foot is placed.
                float head=2*gait-.23f;
                p.rise=length*(-.053f+Lerp(.034f,-.056f,run)*fore);
                p.side=shift*Lerp(.121f,.042f,run);
                p.pitch=1.88f*Sin(2*gait-.87f)-run*5;
                p.roll=-shift*3.27f*rate;
                p.yaw=Sin(gait-.588f)*3.7f*rate;
                p.hips=-p.yaw*1.67f;
                p.nod=-p.pitch*.72f+2*Cos(head);
                p.thrust=.07f*(Sin(head)+.362f*Sin(2*head));
                p.neck=3.69f*(Sin(head-.832f)+.23f*Sin(2*head-.98f));
                if(Perching)
                {
                    p.side*=.42f;
                    p.pitch*=.39f;
                    p.thrust*=.32f;
                    p.neck*=.26f;
                }
            }
            else
            {
                float slope=Min(1.24f,length/Max(.81f,limbs[2].root.z-limbs[0].root.z));
                float lean=Sin(gait-.58f);
                p.rise=length*((pillar?-.016f:-.018f)+.013f*(fore+rear));
                p.pitch=slope*(fore-rear)*(pillar?.799f:1.297f);
                p.side=shift*(pillar?.076f:.047f)*rate;
                p.yaw=lean*(pillar?1.7f:2.29f);
                p.roll=-shift*(pillar?1.87f:1.49f);
                p.hips=-3.67f*lean;
                p.back=.736f*(fore-rear);
                p.neck=(Equine?3.24f:1.72f)*Sin(2*gait-.48f)-.53f*p.pitch;
                p.nod=1.27f*Sin(2*gait-1.06f)-p.pitch*.297f;
                if(pillar)
                {
                    p.rise+=run*length*(.017f*Sin(2*gait-.704f)-.019f);
                    p.pitch+=run*.863f*Sin(2*gait-.94f);
                    p.nod+=run*1.513f;
                }
                else if(Gallop)
                {
                    // At speed, the hind pair collects under the body and
                    // launches the forequarters. On landing the back rounds,
                    // bringing the hind feet forward for the next contact.
                    float hindLoad=Cos(gait-Tau*(Equine?.262f:.199f));
                    float frontLoad=Cos(gait-Tau*(Equine?.571f:.686f));
                    float gather=Cos(gait-Tau*(Equine?.922f:.924f));
                    float reach=Cos(gait-Tau*(Equine?.379f:.403f));
                    float spring=Cos(2*(gait-Tau*(Equine?.392f:.435f)));
                    p.rise=Lerp(p.rise,length*(Equine?-.024f+.065f*gather+.018f*spring:
                        -.031f+.079f*spring+.014f*gather),run);
                    p.pitch=Lerp(p.pitch,(hindLoad-frontLoad)*(Equine?3.43f:4.93f)*slope,run);
                    p.side*=1-.62f*run;
                    p.yaw*=1-.53f*run;
                    p.roll*=1-.424f*run;
                    p.flex=run*(Equine?.033f:.107f)*reach;
                    p.hips*=1-.36f*run;
                    p.back=Lerp(p.back,(Equine?3.17f:8.91f)*gather,run);
                    p.neck=Lerp(p.neck,-p.pitch*.774f-(Equine?11.58f:8.76f)-1.93f*reach,run);
                    p.nod=Lerp(p.nod,-p.pitch*.417f+(Equine?5.42f:3.79f)+1.36f*frontLoad,run);
                }
                else
                {
                    p.rise+=run*length*.049f*Cos(2*gait-.287f);
                    p.pitch-=run*1.83f;
                }
            }
            return p;
        }

        BodyPose AirBody()
        {
            bool heavy=Has(Trait.BatWings);
            float bank=Sin(age*1.127f+.239f)+.34f*Sin(age*1.92f);
            float load=Sin(wingAngle-.339f)*(1-.916f*soaring);
            float sweep=Cos(wingAngle-.43f)*(1-.916f*soaring);
            float brake=4*Sin(PI*air);
            if(Has(Trait.Sinuous))
            {
                // The shoulder girdle carries the wing load. Avoid pitching
                // the entire body about its midpoint with every downstroke.
                float pulse=load*Min(1,1.8f/wingHz);
                return new BodyPose {
                    side=.104f*bank,drive=.032f*sweep,
                    pitch=.78f*brake+.59f+.57f*pulse,
                    yaw=1.65f*bank,roll=-(4.31f+1.63f*soaring)*bank,
                    neck=2.1f-1.33f*pulse,nod=-1.73f+.41f*pulse,look=-bank
                };
            }
            if(Has(Branch.HoverWings))
            {
                // A slow balancing drift remains independent of the rapid
                // wing cycle so the bird can hover with a steady gaze.
                float still=1-.543f*L(Branch.HoverWings);
                return new BodyPose
                {
                    side=.063f*bank*still,
                    drive=.054f*Sin(1.59f*age)*still,
                    pitch=brake+.613f*Sin(1.27f*age),
                    yaw=1.114f*bank, roll=-1.327f*bank,
                    nod=-.56f*Sin(1.27f*age), look=-.517f*bank
                };
            }
            return new BodyPose
            {
                side=.132f*bank,
                drive=.065f*sweep,
                pitch=brake+(heavy?-2.94f:-4.32f)+(heavy?2.74f:2.22f)*load,
                yaw=bank*2.86f,
                roll=-bank*((heavy?3.03f:4.597f)+soaring*2.29f),
                hips=-2*bank,
                back=-1.78f*Sin(wingAngle-.91f),
                pressure=-.013f*load,
                stretch=.026f,
                neck=(heavy?-6.7f:-4.3f)-1.54f*load,
                nod=(heavy?7.83f:5.86f)-.667f*load,
                look=-bank
            };
        }

        // Existing tools use the two-state call for their idle/walk checks.
        public void Animate(float dt,bool moving,Trait? cue,float phase,float growth)
            => Animate(dt,moving?MotionSpeed.Slow:MotionSpeed.Idle,cue,phase,growth);

        public void Animate(float dt,MotionSpeed speed,Trait? cue,float phase,float growth)
            => Sample(dt,speed,cue,phase,growth,MotionStyle.Walk,null,default);

        // displacement is the root's actual XZ travel since the last sample,
        // in unscaled model coordinates (forward is -Z). Turn is the change
        // in yaw around Midpoint. The host controls surface and dive depth.
        public void Animate(float dt,MotionTrack motionTrack,MotionStyle style,Vector2 displacement,
            Trait? cue,float phase,float growth,float turnDegrees=0,Vector3? instanceScale=null)
        {
            if(motionTrack==null)throw new System.ArgumentNullException(nameof(motionTrack));
            var speed=displacement.sqrMagnitude<1e-10f?MotionSpeed.Idle:
                style==MotionStyle.Run?MotionSpeed.Fast:MotionSpeed.Slow;
            counterTurn=Quaternion.Euler(0,-turnDegrees,0);
            Sample(dt,speed,cue,phase,growth,style,motionTrack,displacement,instanceScale);
        }

        void Sample(float dt,MotionSpeed speed,Trait? cue,float phase,float growth,
            MotionStyle style,MotionTrack motionTrack,Vector2 delta,Vector3? instanceScale=null)
        {
            // A pooled rig can drive several differently sized animals.
            // Copy the displayed scale with the pose on both skin layers.
            Vector3 scale=instanceScale ?? root.lossyScale;
            material.SetVector(SkinScaleId,scale);
            if(veil!=null)veil.SetVector(SkinScaleId,scale);
            track=motionTrack;
            displacement=delta;
            if(track!=null)
            {
                age=track.age;
                motion=track.state;
                if(motion.level<=0)motion.level=altitude;
            }
            age+=dt;
            if(morph)
            {
                renderer.SetBlendShapeWeight(0,100*(1-Ease(0,.87f,growth)));
                if(growth>=.87f)morph=false;
            }
            AdvanceMotion(dt,speed,style);
            if(track!=null)
            {
                track.age=age;
                track.state=motion;
            }
            float breath=Sin(age*(Has(Trait.Pillars)?1.61f:Has(Trait.Stilts)?2.84f:2.18f)+.156f*Sin(age*1.13f));
            float idle=(1-walk)*(1-flying);
            float watch=Pow(Clamp01(Cos(.836f*age-.738f)),6)-.72f*Pow(Clamp01(Cos(.836f*age-3.383f)),4);
            float alert=watch*idle;
            float weight=Sin(age*.976f)+.31f*Sin(age*1.751f);
            float stride=walk*Sin(gait)+air*Sin(wingAngle);
            if(Has(Branch.HoverWings))stride*=1-.921f*air;
            bool low=Axial;
            bool snake=Has(Trait.Sinuous) && !HasLegs;
            var ground=HasLegs?GroundBody():WaterAndBellyBody();
            if(HasLegs && Has(Trait.Sinuous))
            {
                // A flexible trunk transfers weight locally. A full turn of
                // the entire barrel would throw both ends across the stride.
                float bend=L(Trait.Sinuous);
                ground.yaw*=1-.84f*bend;
                ground.hips*=1-.72f*bend;
                ground.side*=1-.58f*bend;
            }
            if(HasLegs && motion.paddle>0)
            {
                float stroke=motion.fin*Tau;
                float blend=motion.paddle;
                ground.rise*=1-blend;
                ground.pitch=Lerp(ground.pitch,1.7f*Sin(stroke),blend);
                ground.roll=Lerp(ground.roll,2.9f*Cos(stroke),blend);
                ground.yaw=Lerp(ground.yaw,2.6f*Sin(stroke-.6f),blend);
            }
            var flight=AirBody();

            ActionType action=cue.HasValue?genes.Ability(cue.Value).Action:ActionType.Pulse;
            float power=cue.HasValue?.68f+.32f*L(cue.Value):0;
            float k=Sin(PI*Clamp01(phase))*power;
            float hit=Ease(.06f,.32f,phase)*(1-Ease(.34f,.89f,phase))*power;
            float leap=action==ActionType.Leap?k*.574f:0;
            float guard=action==ActionType.Guard?k:0;
            float strike=action==ActionType.Charge?hit:0;
            float bite=action==ActionType.Bite?hit:0;
            float sweep=action==ActionType.Lash?Sin(Tau*phase)*k:0;
            float kick=cue==Trait.CrescentTail?flukeStroke*k:0;
            if(cue==Trait.CrescentTail)sweep*=1-flukeStroke;
            float look=action==ActionType.Listen?k:0;
            float floatUp=action==ActionType.Glide?k:0;
            float shine=action==ActionType.Pulse?k:0;

            float wingHeave=Has(Trait.MothWings)?.052f:Has(Trait.BatWings)?.209f:.142f;
            if(Has(Branch.HoverWings))wingHeave=.037f-.029f*L(Branch.HoverWings);
            FloatHeight=leap+.48f*floatUp+(track==null?WaterHeight():0)+
                air*(motion.level-wingHeave*Cos(wingAngle-1.12f)*(1-.949f*soaring)-soaring*.133f);
            float press=.012f*breath-.119f*guard+walk*ground.pressure+air*flight.pressure;
            float grow=.036f*Sin(PI*growth);
            float rise=walk*ground.rise+press*height*.48f+grow*height;
            float side=walk*ground.side+air*flight.side;
            if(!low)side+=weight*idle*(Has(Trait.Pillars)?.041f:.026f);
            if(HasLegs)rise-=crouch*Min(.164f,.113f*legLength);
            float roll=(low?0:.659f*weight*idle)+walk*ground.roll+air*flight.roll;
            float pitch=(low?0:.614f*breath*idle)+walk*ground.pitch+air*flight.pitch;
            float yaw=(low?0:(1.03f*weight+1.282f*alert)*idle)+walk*ground.yaw+air*flight.yaw;
            if(Aquatic)
            {
                pitch+=idle*.942f*Sin(1.113f*age);
                roll+=idle*1.487f*Sin(.98f*age-.491f);
                yaw+=idle*1.157f*Sin(.984f*age);
            }
            float drive=walk*ground.drive+air*flight.drive;
            roll*=spineRoll;
            var spine=bones[body];
            float stretch=walk*(ground.flex+ground.stretch)+air*flight.stretch;
            // The puffer takes in water instead of crouching during Inflate.
            float inflate=cue==Trait.PuffBody?guard*L(Trait.PuffBody):0;
            spine.localScale=new Vector3(1+press*(Has(Trait.Mantled)?.913f:-.354f)+.013f*breath+grow,
                1+press+grow,1+(strike*.098f+grow+stretch)*spineTurn)+inflate*new Vector3(.152f,.295f,.052f);
            spine.localPosition=pivots[body]+new Vector3(side,FloatHeight+rise,drive-strike*.316f-bite*.118f);
            float attackPitch=low?0:(Has(Trait.SilkenTail)?.72f:4)*strike-bite*3;
            bool prowling=Has(Branch.Sprawl);
            if(prowling)attackPitch=0;
            spine.localRotation=Quaternion.Euler((pitch+attackPitch-1.34f*crouch)*spineTurn,(yaw+sweep*16)*spineTurn,roll);
            bones[hip].localRotation=Quaternion.Euler((walk*ground.back+air*flight.back)*spineTurn,
                ((low?0:-1.39f*idle*weight)+walk*ground.hips+air*flight.hips)*spineTurn,-.334f*roll);
            if(Has(Trait.Mantled) && !HasLegs)
            {
                // Only the mantle is a pump. Keep the eyes and arm crown rigid.
                float radius=1+.031f*breath+swim*(.032f-Lerp(.069f,.228f,run)*JetPressure);
                bones[hip].localScale=new Vector3(radius,radius,1);
            }

            float rest=low?(snake?.73f:.148f):1;
            if(cervical!=body)
            {
                float flexibility=1-.67f*L(Trait.HeavyNeck)-.77f*L(Trait.FlushNeck);
                bones[cervical].localRotation=Quaternion.Euler(
                    flexibility*(rest*(1.75f*breath+1.97f*Abs(alert))+walk*ground.neck+air*flight.neck+
                        look*5.66f-strike*(low||prowling?.684f:6.4f)),
                    flexibility*(rest*(1.74f*Sin(age*1.347f-.38f)*idle+3.43f*alert)+look*8.11f-.52f*yaw),
                    -.46f*roll);
            }
            bones[head].localPosition=pivots[head]-pivots[cervical]+Vector3.forward*(ground.thrust*walk);
            float nod=rest*(1.166f*breath+1.25f*Abs(alert))+ground.nod*walk+air*flight.nod;
            float gaze=rest*(1.95f*Sin(age*1.319f)*idle+6.643f*alert)
                +ground.look*walk+air*flight.look-.42f*yaw;
            // A long mandible opens with the skull rotating upwards. Keep a
            // low runner's muzzle level on a lunge and drive from the trunk.
            float lunge=prowling?.75f:low?2.24f:11;
            float gape=Has(Branch.SpearBeak)?-7.5f:Has(Trait.Coil)?-1.4f:Has(Branch.LongJaws)?-12.4f:prowling?-6:low?1.13f:10;
            // A resting glance follows the animal, independent of the viewer.
            // Recover a forward focus before a stride, strike or takeoff.
            gaze+=RestingTurn*(1-Clamp01(strike+bite));
            bones[head].localRotation=Quaternion.Euler(nod-lunge*strike-gape*bite+7*look+6*shine,
                gaze+13*sweep+look*19,rest*(1.39f*idle*weight+2.31f*alert)-.472f*roll+look*13);
            AnimateNeck();
            bones[jaw].localRotation=Quaternion.Euler(-13*bite-1.27f*breath,0,0);
            AnimateExpression(breath,alert,stride,bite,look,guard);
            AnimateBotany(age,walk,shine);
            AnimateAspects(cue,phase,growth);
            if(arms.Count>0) AnimateArms(walk,sweep);
            if(Has(Trait.Barbels)) AnimateBarbels(dt);
            if(Has(Trait.Mane)) AnimateMane(age,walk,guard);
            if(Has(Trait.FlowMane)) AnimateLocks();
            if(shadows.Count>0) AnimateShadows();
            if(Has(Trait.VeilFins)) DriftVeils(floatUp);
            if(!HasLegs)SettleBelly();
            Undulate(kick,phase);
            AnimateLimbs(dt,floatUp,strike,bite);
            if(hairSupports!=null)SettleHair();
            if(snake || ContinuousShadow)ProjectBellyShadow();
            if(HasSlot(Slot.Tail))AnimateTail(age,walk,sweep,shine);
            if(Has(Trait.Trunk))AnimateTrunk(breath,sweep,alert);
            float pulse=.33f*shine+.09f*hit+.17f*Sin(PI*growth);
            material.SetFloat(PulseId,pulse);
            if(veil!=null)veil.SetFloat(PulseId,pulse);
        }

        void AnimateExpression(float breath,float alert,float stride,float bite,float look,float guard)
        {
            float blink=1-Ease(.013f,.121f,Abs(Repeat(age+1.27f,4.365f)-2.18f));
            blink=Max(blink,1-Ease(.016f,.103f,Abs(Repeat(age+.16f,7.99f)-4)));
            if(Aquatic || Has(Trait.ForkedTongue))blink=0;
            for(int i=0;i<2;i++)
            {
                int s=2*i-1;
                bones[eyes[i]].localScale=new Vector3(1,Max(.066f,1-blink-.34f*guard),1);
                if(HasSlot(Slot.Ears))
                {
                    float flick=Pow(Clamp01(Cos(age*1.574f+i*1.496f)),22)*Sin(29*age)*11;
                    float press=(Equine?11:17)*walk*run+10*air;
                    float ear=Has(Trait.FrilledEars)?.5f:1;
                    var tilt=new Vector3(1.83f*breath+3.65f*stride+look*4+press,
                        s*(flick+2.23f*Sin(age*1.3f))+alert*6,s*(look*17+flick-2*breath));
                    if(Has(Trait.FanEars))
                    {
                        float fan=Pow(Clamp01(Cos(age*1.337f-.082f*i)),4);
                        tilt=new Vector3(1.34f*breath+1.75f*stride,
                            s*(1.84f*breath+6.33f*fan+3.26f*stride+look*4),s*(.56f*breath+fan*1.99f));
                    }
                    var earPose=tilt*ear;
                    if(earProfile!=EarProfile.None)earPose=Listen(earPose,s,breath,stride,look);
                    bones[ears[i]].localRotation=Quaternion.Euler(earPose);
                }
            }
            AnimateHead(breath,stride,bite,look);
            PoseCrown();
        }

        void AnimateTrunk(float breath,float sweep,float alert)
        {
            for(int i=0;i<trunk.Length;i++)
            {
                float along=i/(trunk.Length-1f);
                float swing=Sin(gait-.55f-i*.474f);
                float explore=Sin(age*1.713f-.67f*i);
                float curl=Pow(along,2)*(8*Abs(alert)+walk*(5+9*run));
                float pitch=2.8f*Sin(age*2.08f-i*.67f)+curl+walk*(.88f+(1+3.46f*along)*swing);
                float sides=(Has(Trait.Tusks)?3:12)*sweep;
                bones[trunk[i]].localRotation=Quaternion.Euler(pitch,2.52f*explore+along*2.3f*breath+sides,
                    2.39f*Sin(age*1.39f-i*.624f)+walk*(2.683f+along)*swing);
            }
        }
    }
}
