using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int trunkRings;
        struct Underside
        {
            public Vector3 p;
            public Skin skin;
        }
        Underside[] underside;
        (int start,int end) plastron;
        Matrix4x4[] ventralPose;
        const int Prints=12;
        readonly Vector4[] tracks=new Vector4[2*Modifiers.MaxPairs];
        public Vector4[] Tracks => tracks;
        public bool ContinuousShadow => Axial && (genes[Proportion.BodyLength]>0 ||
            genes[Proportion.BodyThickness]>0 || neckScale>1 || tailScale>1);

        void MeasureBelly()
        {
            const int span=9;
            // The adult belly plates, when present, sit below the skin. Let
            // their lowest point support the creature on land and in water.
            underside=new Underside[trunkRings*span+plastron.end-plastron.start];
            ventralPose=new Matrix4x4[pivots.Count];
            for(int ring=0;ring<trunkRings;ring++)
                for(int i=0;i<span;i++)
                {
                    var point=mesh.Position(ring*BodySides+(BodySides*3/4-span/2)+i);
                    underside[ring*span+i]=new Underside { p=Reshape(point),skin=Backbone(point.z) };
                }
            for(int i=plastron.start;i<plastron.end;i++)
            {
                var point=mesh.Position(i);
                underside[trunkRings*span+i-plastron.start]=new Underside { p=WarpSkin(i,point),skin=Backbone(point.z) };
            }
        }

        // Project the skinned ventral strip onto the floor without baking an
        // entire mesh each frame. A soft body can roll and compress in place.
        void SettleBelly()
        {
            var inverse=root.worldToLocalMatrix;
            Matrix4x4 SkinMatrix(int b)=>inverse*bones[b].localToWorldMatrix*Matrix4x4.Translate(-pivots[b]);
            // Each ventral sample uses the same pair of links as the skin,
            // including every segment of an extended cervical chain.
            ventralPose[hip]=SkinMatrix(hip);
            if(neckChain!=null)
            {
                foreach(int link in neckChain)ventralPose[link]=SkinMatrix(link);
            }
            else
            {
                ventralPose[body]=SkinMatrix(body);
                ventralPose[head]=SkinMatrix(head);
                if(cervical!=body)ventralPose[cervical]=SkinMatrix(cervical);
            }
            float low=float.MaxValue;
            foreach(var sample in underside)
            {
                var a=ventralPose[sample.skin.A];
                var b=ventralPose[sample.skin.B];
                float y=Lerp(a.MultiplyPoint3x4(sample.p).y,b.MultiplyPoint3x4(sample.p).y,sample.skin.T);
                low=Min(low,y);
            }
            bones[body].localPosition+=Vector3.up*(FloatHeight-low);
        }

        void ProjectBellyShadow()
        {
            bool continuous=ContinuousShadow;
            float start=-.1f;
            float end=Has(Trait.TaperTail) || (continuous && tailScale>1)?Bounds.max.z:rear;
            if(continuous && neckScale>1)
                start=Lerp(start,Min(start,pivots[head].z),1-Ease(.51f,1.3f,pivots[head].y-floor));
            float projected=continuous && bending?end+BendAt(end).z:end;
            // As the number of waves exceeds the twelve available samples,
            // soften the shadow rather than drawing a false lateral wave.
            float blur=continuous?Ease(.97f,2.16f,(projected-start)/(Prints-1)):0;
            float rank=L(Trait.Sinuous);
            for(int i=0;i<Prints;i++)
            {
                float t=i/(Prints-1f);
                float station=Lerp(start,end,t);
                float z=Lerp(start,projected,t);
                float taper=1-.79f*Ease(rump,Bounds.max.z,station);
                float r=width*(.74f-.381f*rank);
                if(continuous)
                {
                    float edge=BodyMap(new Vector3(width,lift,station)).x;
                    r=(edge-RestBend(station,rank))*(.74f+.43f*rank);
                }
                r=Max(.12f,r*taper);
                float soft=Sqrt(r*r+.42f*blur);
                float strength=.68f*taper*Ease(start-.14f,start+1.07f,station)*(1-air);
                tracks[i]=new Vector4((1-blur)*UndulationX(z),z,1/(soft*soft),strength*r/soft);
            }
        }

        Vector3 Attached(int b,Vector3 point)=>root.InverseTransformPoint(bones[b].TransformPoint(point-pivots[b]));

        // The relaxed bend plane is transported along the new root-to-effector
        // vector. Solve each hinge by the cosine rule with a soft extension limit.
        static Vector3 Hinge(Vector3 start,Vector3 stop,Vector3 a,Vector3 hinge,Vector3 b,float strength)
        {
            Vector3 rest=b-a, delta=stop-start;
            float radius=Max(.002f,rest.magnitude), distance=Max(.002f,delta.magnitude);
            float s=Vector3.Dot(hinge-a,rest)/(radius*radius);
            Vector3 offset=hinge-a-rest*s;
            var axis=Quaternion.FromToRotation(rest,delta);
            Vector3 guide=axis*offset;
            float upper=(hinge-a).sqrMagnitude;
            float lower=(b-hinge).sqrMagnitude;
            float t=(distance*distance+upper-lower)/(2*distance);
            float height=Sqrt(Max(0,upper-t*t));
            float flex=guide.magnitude;
            float bend=Clamp(height,flex*.51f,flex+radius*.197f);
            Vector3 simple=start+s*delta+guide;
            return Vector3.Lerp(simple,start+delta*(t/distance)+guide.normalized*bend,strength);
        }

        void LinkPose(int id,Vector3 from,Vector3 to,Vector3 end)
        {
            Transform link=bones[id];
            Vector3 rest=end-pivots[id], moved=to-from;
            var turn=Quaternion.FromToRotation(rest,moved);
            link.localRotation=turn;
            link.localPosition=from+(moved-turn*rest)*.5f;
        }

        // First choose the flexion of the cannon or metatarsus. The other
        // two segments now form a triangle in a stable sagittal plane. The
        // shoulder bends opposite the stifle, even as the foot passes under it.
        void ArticulatedPose(Limb l,ref Vector3 start,Vector3 foot,float fold,
            out Vector3 knee,out Vector3 hock)
        {
            bool bird=BirdStance, column=Has(Trait.Pillars);
            bool back=bird || l.hind;
            float sign=back?1:-1;
            float a=l.thigh, b=l.shin, c=l.cannon;
            float length=a+b+c;
            // A scapula slides with the reaching forefoot. Give the hip much
            // less excursion. The first rings remain anchored to the torso.
            float travel=foot.z-l.ankle.z-(start.z-l.root.z);
            float slide=column?.137f:back?.086f:.202f;
            float shift=Clamp(slide*travel,-.172f*l.spacing,.172f*l.spacing);
            start.z+=shift;
            var delta=foot-start;
            float d=Max(.001f,delta.magnitude);
            var axis=delta/d;
            // Round off the extension limit to avoid a knee pop at touchdown.
            // Small amounts of residual reach are shared by all three bones.
            float slack=length-d;
            float softness=length*(column?.007f:.014f+(Gallop && !back?.016f*run:0));
            float scale=(d+.5f*(slack+Sqrt(slack*slack+softness*softness)))/length;
            a*=scale;
            b*=scale;
            c*=scale;
            Vector3 pole=Vector3.ProjectOnPlane(new Vector3(-l.side*(column?.267f:.101f)/legSpread,0,sign),axis).normalized;
            float limit=Acos(Clamp((d*d+c*c-(a+b)*(a+b))/(2*d*c),-1,1));
            float fraction=column?Lerp(.465f,.734f,fold):
                bird?Lerp(.509f,.755f,fold):Lerp(.429f,.598f,fold);
            float angle=Min(limit*fraction,(column?36:64)*Deg2Rad);
            if(l.hind && Gallop)
            {
                // Past the push-off the metatarsus extends backward in line
                // with the tibia. Folding it here would drive the hock up into
                // the root of a long tail.
                float drive=Ease(.137f,.552f,travel/l.reach)*run;
                angle=Lerp(angle,Min(limit*.116f,.183f),drive);
            }
            if(!back)
            {
                // A weight-bearing carpus is nearly straight. Break it only
                // after unloading the paw, then open it ahead of touchdown.
                float straight=Acos(Clamp((d*d+(b+c)*(b+c)-a*a)/(2*d*(b+c)),-1,1));
                float locked=column?.226f*limit:-(Equine?.907f:.498f)*straight;
                float folded=Min(limit*(column?.53f:Equine?.942f:.891f),(column?29:101)*Deg2Rad);
                angle=Lerp(locked,folded,fold);
            }
            // In a short barrel, distribute the bend toward the outer joint
            // before the inner one can crowd the opposite thigh.
            float compact=1-strideRoom;
            angle=Lerp(angle,Max(angle,Min(limit*.791f,1.05f)),compact);
            // Keep the fetlock above the loaded foot. With a long forward
            // reach the available hock angle decreases before the knee locks.
            float up=Sqrt(axis.y*axis.y+pole.y*pole.y);
            float incline=Atan2(pole.y,-axis.y);
            float loaded=1-Ease(.025f,.156f,(foot.y-l.ankle.y-FloatHeight)/length);
            float verticalRise=.423f+(Has(Trait.Striders)?.224f:0)*loaded*strideRoom;
            float vertical=Max(0,incline+Acos(Clamp01(verticalRise/Max(.001f,up))));
            angle=Min(angle,vertical);
            var shoulder=start;
            Vector3 Solve(float tilt,out Vector3 heel)
            {
                heel=foot+c*(pole*Sin(tilt)-axis*Cos(tilt));
                Vector3 span=heel-shoulder;
                float distance=Max(.001f,span.magnitude);
                float along=(distance*distance+a*a-b*b)/(2*distance);
                float height=Sqrt(Max(.000001f,a*a-along*along));
                var plane=Vector3.ProjectOnPlane(-pole,span).normalized;
                if(compact>0)
                {
                    var side=Vector3.Cross(span,plane).normalized;
                    if(side.x*l.side<0)side=-side;
                    float outward=compact*.592f;
                    plane=plane*Cos(outward)+side*Sin(outward);
                }
                return shoulder+span*(along/distance)+plane*height;
            }
            if(!bird)
            {
                // Reserve the muscle envelope on each side of the midpoint.
                // A flexing spine shortens this space. Transfer only the excess
                // flexion to the carpus or hock and solve for the same foot.
                var bendAtRest=Solve(angle,out _);
                float available=.481f*girdleSpan*bones[body].localScale.z-.914f*l.depth;
                if(Has(Trait.Striders) && run>0)
                {
                    // As the other limb reaches away, its half of the space
                    // opens up. Allow the stifle to advance under the belly.
                    float other=Repeat(motion.ground-Touchdown(l.hind?0:1,l.side<0?0:1),1);
                    float duty=Duty(!l.hind);
                    float separation=-sign*StepPath(other,duty,Clamp01((other-duty)/(1-duty)));
                    available+=run*strideRoom*fastStep*.549f*Ease(.097f,1.082f,separation);
                }
                float excess=-(bendAtRest.z-start.z+shift)*sign-available;
                float maxAngle=Min(limit*.962f,Min(vertical,back?1.319f:1.628f));
                float approach=.104f*length;
                if(excess> -approach && angle<maxAngle)
                {
                    // Round the onset of this constraint. A hard switch here
                    // snaps a long hock during the gather and again on release.
                    if(excess<approach) excess=(excess+approach)*(excess+approach)/(4*approach);
                    var open=Solve(maxAngle,out _);
                    float interval=Max(length*.119f,(open.z-bendAtRest.z)*sign);
                    angle=Lerp(angle,maxAngle,Clamp01(excess*1.433f/interval));
                }
            }
            // Damp the distribution of bend, never the planted target. Work
            // in fractions of the current reach limit so bones retain length.
            float desired=angle/Max(.001f,limit);
            l.flexion=l.posed?Lerp(l.flexion,desired,jointResponse):desired;
            l.posed=true;
            var bend=Solve(Min(vertical,l.flexion*limit),out var heel);
            // At rest retain the sculpted outward cant and relaxed angles.
            // Translate both ends independently through breathing and gestures.
            Vector3 rootShift=start-l.root, footShift=foot-l.ankle;
            float strength=Max(Ease(0,.641f,walk),Max(crouch,tucked));
            var relaxedKnee=l.knee+Vector3.Lerp(rootShift,footShift,back?.459f:.432f);
            var relaxedHock=l.hock+Vector3.Lerp(rootShift,footShift,.71f);
            knee=Vector3.Lerp(relaxedKnee,bend,strength);
            hock=Vector3.Lerp(relaxedHock,heel,strength);
        }

        void FoldForFlight(Limb l,Vector3 start,ref Vector3 knee,ref Vector3 hock,
            ref Vector3 foot,ref Quaternion sole)
        {
            if(tucked<=0)return;
            var baseTurn=bones[body].localRotation;
            float lag=Sin(wingAngle-.86f+.11f*l.side);
            bool bird=BirdStance, heavy=Has(Trait.BatWings);
            float ratio=Ease(.12f,.78f,l.spacing);
            float upper=bird?22:l.hind?16*ratio:heavy?-28:-19;
            float middle=bird?-35:l.hind?-24:heavy?38:49;
            float lower=bird?-97:l.hind?-66:heavy?-73:-92;
            float pitch=bird?-108:l.hind?-107:heavy?-57:-79;
            // Extended hind limbs trail aft. Fold the front pair closer
            // to the chest to keep their toes ahead of the rear knees.
            float longLeg=1-1/legSpread;
            upper-=longLeg*(bird || l.hind?58:23);
            middle-=longLeg*(bird || l.hind?69:-31);
            lower-=longLeg*(bird || l.hind?24:32);
            var a=Quaternion.Euler(upper+lag,0,0);
            var b=Quaternion.Euler(middle+lag*1.8f,0,0);
            var c=Quaternion.Euler(lower+lag*3.42f,0,0);
            if(Has(Trait.Tentacles))
            {
                // A long arm hangs a little below its own radial bearing.
                // A common forward pitch would drive the front tips into the floor.
                var axis=Vector3.Cross(l.outward,Vector3.up);
                a=Quaternion.AngleAxis(-5,axis);
                b=Quaternion.AngleAxis(-9+lag*2,axis);
                c=Quaternion.AngleAxis(-13+lag*3,axis);
                pitch=0;
            }
            else if(Radial)
            {
                a=Quaternion.Euler(-7,0,-l.side*17);
                b=Quaternion.Euler(-23,0,-l.side*23);
                c=Quaternion.Euler(-38,0,-l.side*48);
                pitch=-42;
            }
            // Interpolate directions, not joint positions, so the bones don't
            // shrink into the body halfway through tucking or landing.
            var v0=Vector3.Slerp(knee-start,baseTurn*a*(l.knee-l.root),tucked);
            var v1=Vector3.Slerp(hock-knee,baseTurn*b*(l.hock-l.knee),tucked);
            var v2=Vector3.Slerp(foot-hock,baseTurn*c*(l.ankle-l.hock),tucked);
            knee=start+v0;
            hock=knee+v1;
            foot=hock+v2;
            sole=Quaternion.Slerp(sole,baseTurn*Quaternion.Euler(pitch+lag*3.1f,l.side*7,0),tucked);
        }

        void Plant(Limb l,Vector3 destination,Quaternion rotation,float release,float fold,float phase)
        {
            var start=Vector3.Lerp(Attached(l.mount.A,l.root),Attached(l.mount.B,l.root),l.mount.T);
            if(bending && groundSolve>0)start=BentSocket(start,l.root.z);
            Vector3 knee,hock;
            if(Has(Trait.Tentacles))
            {
                // Transport the bend down each supporting arm.
                var normal=Vector3.Cross(l.outward,Vector3.up);
                float web=L(Branch.WebbedArms);
                float flow=(.027f+.047f*web+(.047f+.026f*run)*walk)*Min(1,l.reach);
                flow*=genes.Scale(Modifier.LimbFlex);
                float rise=(.018f+.018f*web)*Sqrt(genes.Scale(Modifier.LimbFlex));
                Vector3 upper=l.knee+(start-l.root)*.69f+(destination-l.ankle)*.31f;
                Vector3 lower=l.hock+(start-l.root)*.26f+(destination-l.ankle)*.74f;
                knee=upper+normal*(flow*Sin(phase))+Vector3.up*(rise*(.41f+Sin(phase))+.046f*release);
                hock=lower+normal*(flow*Sin(phase-1.61f))+Vector3.up*(rise*(1+Sin(phase-1.9f)));
            }
            else if(InsectLegs)
            {
                knee=Hinge(start,destination,l.root,l.knee,l.ankle,.91f);
                hock=Hinge(knee,destination,l.knee,l.hock,l.ankle,.55f);
            }
            else if(Has(Branch.Sprawl))
            {
                // Carry the elbow around the outside of the body. Let the
                // hock follow while the toe uncurls toward the next print.
                knee=Hinge(start,destination,l.root,l.knee,l.ankle,.663f);
                knee.x+=l.side*release*.072f*LimbScale;
                knee.y=Max(knee.y,destination.y+l.depth*.831f);
                hock=Hinge(knee,destination,l.knee,l.hock,l.ankle,.463f);
                hock.y=Max(hock.y,destination.y+l.footRadius*.893f);
            }
            else ArticulatedPose(l,ref start,destination,fold,out knee,out hock);

            FoldForFlight(l,start,ref knee,ref hock,ref destination,ref rotation);
            LinkPose(l.upper,start,knee,l.knee);
            if(l.web>0)LinkPose(l.web,start,hock,l.hock);
            LinkPose(l.lower,knee,hock,l.hock);
            LinkPose(l.heel,hock,destination,l.ankle);
            bones[l.sole].localPosition=destination;
            bones[l.sole].localRotation=rotation;
            if(l.tip>0)
            {
                bones[l.tip].localPosition=destination;
                var axis=Vector3.Cross(l.outward,Vector3.up);
                if(l.curl==null)
                    bones[l.tip].localRotation=rotation*Quaternion.AngleAxis(12*Sin(phase-2.7f)+13*release,axis);
                else
                {
                    // The contact patch stays planted as the wave rolls into
                    // the free end. Curl up from the floor before turning in.
                    for(int i=1;i<l.curl.Length;i++)
                    {
                        float wave=phase-2.76f-1.12f*(i-1);
                        float bend=i==1?5+4.8f*Sin(wave)+14*release:(6+1.3f*i)*Sin(wave)+3*release;
                        bend*=genes.Scale(Modifier.LimbFlex);
                        var sway=Quaternion.AngleAxis(l.side*6*Cos(wave),Vector3.up);
                        bones[l.curl[i]].localRotation=(i==1?rotation:Quaternion.identity)*Quaternion.AngleAxis(bend,axis)*sway;
                    }
                }
            }
        }

        // Hermite return with the same velocity as the support phase at both
        // ends. The limb continues behind on push-off and reaches past the next
        // print before touching down. Running adds extension during suspension.
        static float StepPath(float t,float duty,float swing)
        {
            if(t<duty)return 2*t/duty-1;
            float u=swing;
            // Bound the overshoot of a short contact's return arc.
            duty=Max(.2f,duty);
            return 1-2*u*u*(3-2*u)+2*(1-duty)/duty*u*(1-u)*(1-2*u);
        }

        // Simply scaling the stride makes a planted foot skate forward
        // when starting and drag back to neutral when stopping. Integrate
        // the shared support velocity instead. A foot which has not yet
        // lifted travels v². After its first swing it lands ahead of the
        // body and rejoins the same moving ground. Reverse this for braking.
        float StepReach(float at,float swing)
        {
            float v=motion.travel;
            if(track!=null || v<=0 || v>=1)return at*walk;
            if(swing>0)return GroundBlend*v*(at+(1-v)*(1-2*motion.starting));
            float start=v*v-Max(0,2*v-1-at);
            float stop=-v*v+Max(0,2*v-1+at);
            return Lerp(stop,start,motion.starting)*GroundBlend;
        }

        float StepBias(Limb l,float travel)
        {
            if(!Gallop)return 0;
            float stagger=Max(0,travel*(1+.159f*run)-footGap*.438f);
            return walk*run*(l.hind?1:-1)*stagger;
        }

        // During a gait change the spacing of the beats and the fraction of
        // each stride spent on the floor both change. A supporting leg can't
        // follow the new timing instantly. Advance the loaded feet together,
        // retaining the difference until each foot can recover in the air.
        void MatchSupports(float dt,float travel,float sharedDuty)
        {
            int mask=0,count=0;
            float sum=0,minimum=0,maximum=float.MaxValue;
            float slack=travel*walk*(Radial?.24f:.366f)*Lerp(.23f,1,strideRoom);
            System.Span<float> change=stackalloc float[limbs.Length];
            for(int i=0;i<pairCount*2;i++)
            {
                var l=limbs[i];
                float time=Repeat(motion.ground-Touchdown(i/2,i%2),1);
                float duty=Duty(l.hind);
                if(walk==0 || dt<=0)
                {
                    l.supporting=false;
                    l.shift=0;
                    continue;
                }
                if(time>=duty)
                {
                    l.supporting=false;
                    if(time>=Lerp(duty,1,.623f))l.shift=0;
                    continue;
                }
                float stride=travel*duty/sharedDuty;
                float center=StepBias(l,travel);
                float z=stride*StepReach(2*time/duty-1,0)+center;
                if(l.supporting && motion.launch<=.2f)
                {
                    float delta=z-l.print;
                    change[i]=delta;
                    sum+=delta;
                    count++;
                    mask|=1<<i;
                    float limit=Max(0,center+stride*1.046f-l.print-l.shift);
                    maximum=Min(maximum,Min(limit,delta+slack-l.shift));
                    minimum=Max(minimum,delta-slack-l.shift);
                }
                else if(!l.supporting)l.shift=0;
                l.print=z;
                l.supporting=true;
            }
            if(count==0)return;
            float step=Clamp(sum/count,minimum,Max(minimum,maximum));
            for(int i=0;i<pairCount*2;i++)
            {
                if((mask&(1<<i))==0)continue;
                var l=limbs[i];
                l.shift=Clamp(l.shift+step-change[i],-slack,slack);
            }
        }

        struct FootGoal
        {
            public Vector3 ankle;
            public Quaternion rotation;
            public float release, fold, phase, roll, gap;

            // Extent of the fitted sole along the direction of travel, after
            // rolling off the toes and turning out during the recovery.
            public float Reach(Limb leg,Vector3 direction)
            {
                var axis=Quaternion.Inverse(rotation)*direction;
                return Abs(axis.x)*leg.soleWidth + Max(axis.y*leg.soleTop,-axis.y*leg.ankle.y)
                    + Max(axis.z*leg.heelLength,-axis.z*leg.toe);
            }
        }

        // Carry the last footprint in model space through changes in speed,
        // heading and gait. Release its correction as the foot recovers.
        Vector2 FollowGround(int index,float excursion,float swing)
        {
            ref var foot=ref track.feet[index];
            var target=motion.direction*excursion;
            bool planted=swing<=0 && walk>0 && motion.paddle==0 && air==0;
            if(planted && foot.planted)
            {
                var ankle=limbs[index].ankle;
                var lever=new Vector3(ankle.x,0,ankle.z-Midpoint);
                var prior=counterTurn*(lever+new Vector3(foot.position.x,0,foot.position.y))-lever;
                foot.correction=Vector2.ClampMagnitude(new Vector2(prior.x,prior.z)-displacement-target,
                    stepReach*.42f*walk);
            }
            else if(planted || walk==0 || air>0 || motion.paddle>0)foot.correction=Vector2.zero;
            foot.planted=planted;
            foot.position=target+foot.correction*(1-Ease(0,.57f,swing));
            return foot.position;
        }

        // Alternate broad surface paddles with a narrower trailing kick when
        // submerged. Even while treading, the feet stay clear of the floor.
        void Paddle(Limb limb,float offset,ref FootGoal goal)
        {
            float dive=motion.dive;
            float stroke=Tau*(motion.fin-offset);
            float kick=Sin(stroke);
            float effort=.32f+.68f*walk;
            float sweep=effort*Cos(stroke);
            float reach=limb.reach;
            var ankle=limb.ankle+new Vector3(
                limb.side*(.07f+.055f*sweep)*(1-.7f*dive)*reach,
                FloatHeight+(.22f+.115f*effort*kick+.084f*dive)*reach,
                (.087f+.19f*dive+(.247f-.114f*dive)*sweep)*reach);
            var turn=Quaternion.Euler(-17-35*dive+23*effort*kick,limb.side*8,0);
            float k=motion.paddle;
            goal.ankle=Vector3.Lerp(goal.ankle,ankle,k);
            goal.rotation=Quaternion.Slerp(goal.rotation,turn,k);
            goal.fold=Lerp(goal.fold,.45f+.31f*kick,k);
            goal.release=Lerp(goal.release,.46f+.37f*kick,k);
            goal.gap=Lerp(goal.gap,ankle.y-limb.ankle.y,k);
        }

        // On a short body, a large advancing hind toe can meet the heel of
        // the same-side forefoot. Shorten only the inward part of the swing,
        // leaving a loaded foot alone whenever the other foot is in the air.
        void ClearFeet(int side,ref FootGoal front,ref FootGoal hind)
        {
            float distance=hind.ankle.z-front.ankle.z;
            float required=front.Reach(limbs[side],Vector3.forward)+hind.Reach(limbs[side+2],Vector3.back);
            float buffer=.046f*LimbScale;
            float overlap=required+buffer-distance;
            if(overlap<=-buffer)return;
            float push=overlap>buffer?overlap:(overlap+buffer)*(overlap+buffer)/(4*buffer);
            float share=(front.gap+.0001f)/(front.gap+hind.gap+.0002f);
            front.ankle.z-=share*push;
            hind.ankle.z+=(1-share)*push;
        }

        void AnimateLimbs(float dt,float glide,float strike,float bite)
        {
            if(HasSlot(Slot.Sides))AnimateWings(glide);
            if(!HasLegs)return;
            bool tall=BirdStance, column=Has(Trait.Pillars);
            bool soft=Has(Trait.Tentacles), insect=InsectLegs;
            float travel=stepReach;
            float sharedDuty=Duty(false);
            if(track==null)MatchSupports(dt,travel,sharedDuty);
            System.Span<FootGoal> goals=stackalloc FootGoal[pairCount*2];
            for(int i=0;i<pairCount*2;i++)
            {
                var l=limbs[i];
                float offset=Touchdown(i/2,i%2);
                float duty=Duty(l.hind);
                float time=Repeat(motion.ground-offset,1);
                float swing=Clamp01((time-duty)/(1-duty));
                float phase=time*Tau;
                float arch=Sin(PI*swing);
                float release=arch*arch*walk;
                float early=Sin(PI*Clamp01(swing/.773f));
                float fold=early*early*walk;
                float lead=Cos(PI*swing);
                float at=StepPath(time,duty,swing);
                float z=travel*StepReach(at,swing)*duty/sharedDuty;
                if(track==null)z+=l.shift*(1-Ease(0,.57f,swing))*GroundBlend;
                float extend=0;
                if(Gallop)
                {
                    // Hind legs drive back just after toe-off. The foreleg
                    // straightens forward later, at the end of the suspension.
                    float reach=l.hind?swing:1-swing;
                    float open=Sin(PI*Clamp01(reach/.529f));
                    float gather=Sin(PI*Clamp01((1-reach)/.394f));
                    extend=open*open;
                    float size=Min(fastStep,legLength*.316f);
                    float thrust=extend*(Equine?.627f:.918f)+gather*gather*.564f;
                    z+=(l.hind?1:-1)*size*walk*run*thrust;
                    z+=StepBias(l,travel);
                    if(!l.hind)
                    {
                        // Start breaking the carpus as weight leaves the heel.
                        // Waiting until the toe lifts throws the elbow back
                        // into the advancing stifle in a gathered stride.
                        float unload=Ease(.439f*duty,duty+.047f,time);
                        float carry=Lerp(.598f*unload,1,Ease(0,.309f,swing));
                        fold=Lerp(fold,walk*carry*(1-Ease(.482f,.788f,swing)),run);
                    }
                }
                float clearance=column?Lerp(.074f,.106f,run):
                    tall?Lerp(.206f,.282f,run):Lerp(.123f,Equine?.266f:.237f,run);
                if(Has(Branch.Sprawl))clearance=Lerp(.089f,.146f,run);
                float lift=legLength*clearance*release*(1+(l.hind?.34f:.195f)*lead);
                if(Gallop)
                {
                    float arc=Ease(0,l.hind?.269f:.319f,swing)*(1-Ease(.708f,1,swing));
                    float height=l.hind?.202f+.036f*lead:.269f+.092f*lead;
                    float step=arc*(height+.066f*arch*arch)+extend*(l.hind?.039f:Equine?.064f:.129f);
                    lift=Lerp(lift,legLength*walk*step,run);
                }
                if(insect || soft)
                {
                    float arc=soft?.064f+.047f*LegRank:.121f+.073f*LegRank;
                    lift=release*Min(arc*LimbScale*legSpread*(1+.249f*run),l.reach*.248f)*(1+.188f*lead);
                }
                if(motion.travel<1 && swing>0)
                {
                    // Clear the toes before taking the first short step.
                    // Keep them clear through the last placement as well.
                    float edge=motion.travel*(1-motion.travel)*(1-motion.travel);
                    float arc=Ease(0,.145f,swing)*Ease(1,.855f,swing);
                    lift+=legLength*(column?.21f:Radial?.11f:.341f)*edge*arc*GroundBlend;
                }
                lift*=Lerp(.771f,1,strideRoom);
                // A tall, short-backed animal takes short steps. Match the
                // recovery arc to the room left for the knee under the chest.
                if(!Radial && !tall)lift*=Lerp(1/legSpread,1,strideRoom);
                // A held step uses the same ankle targets and sole clearance
                // as the walking solver. Ease out as weight returns to the
                // ground, before flight or when a water stroke takes over.
                float pose=genes[Modifier.LeadStep]/16f;
                float carryPaw=0;
                if(pose!=0)
                {
                    bool leading=l.side*pose<0;
                    float tension=Abs(pose)*AtRest*(1-Clamp01(strike+bite));
                    float step=Min(l.reach,legLength*1.16f)*tension;
                    if(i<2)
                    {
                        z-=step*(leading?.747f:.636f);
                        if(leading)
                        {
                            carryPaw=tension;
                            lift+=step*.401f;
                            release=Max(release,.73f*tension);
                            fold=Max(fold,.42f*tension);
                        }
                    }
                    else if(i/2==pairCount-1)
                        z+=leading?-Min(.173f*step,.33f*footGap):.177f*step;
                }
                float pitch=0, roll=0, gap=lift;
                var ground=track==null?new Vector2(0,z):FollowGround(i,z,swing);
                z=ground.y;
                if(!Radial)
                {
                    // Roll through contact before the swing begins. Match the
                    // incoming heel angle at the end of the recovery arc.
                    float push=Ease(duty*(.808f-.164f*run),duty,time)*(1-Ease(0,.263f,swing));
                    float land=1-Ease(0,duty*(.133f+.115f*run),time)+Ease(.788f,1,swing);
                    roll=walk*((tall?2.68f:4.91f)*land-(column?7.22f:Equine?14.86f:11.47f)*push);
                    var contact=RolledContact(l,roll);
                    z+=contact.x;
                    float tip=column?13:tall?31:Equine?49:36;
                    float scoop=Sin(PI*Clamp01((swing-.542f)/.458f));
                    // The carpus can start folding before toe-off while the
                    // loaded hoof or pad still rolls about its actual sole.
                    float footCurl=fold*(Gallop && !l.hind?Ease(0,.183f,swing):1);
                    pitch=roll-tip*footCurl*(1+.446f*run)+(column?6:13)*scoop*scoop*walk-tip*carryPaw;
                    float delta=Sin(pitch*Deg2Rad)-Sin(roll*Deg2Rad);
                    float floorLift=(Cos(pitch*Deg2Rad)-Cos(roll*Deg2Rad))*l.ankle.y+
                        Max(l.heelLength*delta,-l.toe*delta);
                    lift=contact.y+Max(lift,floorLift+.036f*release);
                }
                float outward=Radial?(insect?.089f:.046f)*LimbScale:tall?.037f:column?.035f:.018f+.043f*run;
                if(Has(Branch.Sprawl))outward=.132f*LimbScale;
                var outstep=(Radial?l.outward:Vector3.right*l.side)*outward*release;
                var ankle=l.ankle+outstep+new Vector3(ground.x,FloatHeight+lift,z-strike*.316f-bite*.118f);
                float twist=Radial?(insect?11:7)*(Max(.14f,1-.088f*(pairCount-1))):3;
                var rotation=Quaternion.AngleAxis(l.side*release*twist,Vector3.up)*Quaternion.AngleAxis(pitch,Vector3.right);
                float curl=age*2.19f-Tau*offset+walk*Sin(phase);
                goals[i]=new FootGoal { ankle=ankle,rotation=rotation,release=release,fold=fold,
                    phase=curl,roll=roll,gap=gap };
                if(motion.paddle>0)Paddle(l,offset,ref goals[i]);
            }
            if(pairCount==2 && !Radial && walk>0)
                for(int i=0;i<2;i++)ClearFeet(i,ref goals[i],ref goals[i+2]);

            for(int i=0;i<goals.Length;i++)
            {
                var l=limbs[i];
                var target=goals[i];
                if(track!=null)
                {
                    l.posed=track.feet[i].posed;
                    l.flexion=track.feet[i].flexion;
                }
                Plant(l,target.ankle,target.rotation,target.release,target.fold,target.phase);
                if(track!=null)
                {
                    track.feet[i].posed=l.posed;
                    track.feet[i].flexion=l.flexion;
                }
                float roll=target.roll;
                float r=l.tip>0?l.radius*.74f:l.size*1.26f;
                float weight=r*.246f+Ease(0,12,-roll)*l.toe*.706f-Ease(0,5,roll)*l.heelLength*.62f;
                var center=target.ankle+l.outward*weight;
                tracks[i]=new Vector4(center.x,center.z,1/(r*r),.862f*(1-Ease(0,.257f,target.gap+FloatHeight)));
            }
        }
    }
}
