using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Both rings are part of the original torso loft. Every transition shares
        // its vertices and normals, even for a very long or narrow neck.
        const float Occiput=-.265f, NeckBase=.096f;
        readonly Trait? skullType,neckType;
        readonly int cervical;
        int[] neckChain;
        float neckScale,streamlinedNeck;
        int faceFirst,faceEnd;
        bool hasProfile,Shaped;
        float reach,headY,headX,skullWidth,skullHeight,skullDepth;
        float temple,brow,jawDrop,neckWaist,arch,nod,headRank,neckRank;
        Vector3 baseAxis;
        Vector2 baseRadii;
        // Attach rigid parts in the tangent frame of the fitted skull. Extending
        // the nose must never stretch an iris, kink a horn or skew a nostril.
        readonly System.Collections.Generic.List<(int first,int last,Matrix4x4 frame)> mounts=new();
        // Rigid skull mounts can contain articulated sections. Their
        // pivots need exactly the same frame as the surrounding enamel.
        System.Collections.Generic.Dictionary<int,Matrix4x4> mountedJoints;
        void Mount(int first,Vector3 seat,Quaternion turn,Vector3 size,int firstJoint=-1)
        {
            if(!hasProfile && !Has(Trait.Sinuous))return;
            var origin=hasProfile?Skull(seat):BodyMap(seat);
            var frame=Matrix4x4.TRS(origin,turn,size)*Matrix4x4.Translate(-seat);
            mounts.Add((first,mesh.Count,frame));
            if(firstJoint<0 || firstJoint>=pivots.Count)return;
            mountedJoints??=new();
            for(int i=firstJoint;i<pivots.Count;i++)mountedJoints.Add(i,frame);
        }

        Quaternion SurfaceTurn(Vector3 seat,Quaternion rotation)
        {
            var u=rotation*Vector3.right*.009f;
            var v=rotation*Vector3.up*.009f;
            var right=Skull(seat+u)-Skull(seat-u);
            var up=Skull(seat+v)-Skull(seat-v);
            var axis=Vector3.Cross(right,up).normalized;
            return Quaternion.LookRotation(axis,Vector3.up)*Quaternion.Inverse(rotation);
        }

        float bridgeLength,bridgeDrop,bridgeTaper,bridgeDepth;
        float towerRank,bluntRank,longBite,fineJaw,spearRank,felineRank;
        bool longJaw;

        void PlanCervicals()
        {
            neckScale=genes.Scale(Proportion.NeckLength);
            stance=L(Branch.TallStance);
            mantleRank=L(Branch.OctopusMantle);
            towerRank=L(Branch.TowerNeck);
            bluntRank=L(Branch.BluntMuzzle);
            felineRank=L(Branch.FelineMuzzle);
            longBite=L(Branch.LongJaws);
            fineJaw=L(Trait.FineHead)*L(Trait.NarrowNeck);
            spearRank=L(Branch.SpearBeak);
            longJaw=Has(Trait.Snout) || Has(Branch.ArmoredJaw) || longBite>0
                || Has(Trait.EquineHead) && !HasMouthpiece;
            hasProfile=skullType.HasValue || neckType.HasValue || longJaw || stance>0;
            Shaped=hasProfile || customFrame || HasSlot(Slot.Build) || HasLegs || genes[Proportion.BodyThickness]!=0;
            if(!hasProfile && !Has(Trait.Sinuous))return;
            // Sample the head and shoulders separately. A thin or tall body
            // should change the skull's scale without distorting a horn or ear.
            var pivot=BodyMap(new Vector3(0,lift,-.49f));
            var unit=BodyMap(new Vector3(1,lift+1,-.49f))-pivot;
            skullWidth=unit.x;
            skullHeight=unit.y;
            if(!hasProfile)return;
            headRank=SlotRank(Slot.Head);
            neckRank=SlotRank(Slot.Neck);
            baseAxis=BodyMap(new Vector3(0,lift,NeckBase));
            var span=BodyMap(new Vector3(1,lift+1,NeckBase))-baseAxis;
            baseRadii=new Vector2(span.x,span.y);
            headX=pivot.x;
            headY=pivot.y;
            skullDepth=1+.54f*L(Trait.Streamlined);
            float h=headRank;
            float early=EarlyGrowth(h),late=LateGrowth(h);
            switch(skullType)
            {
                case Trait.WedgeHead:
                    // The sides close in before the chin lifts.
                    skullWidth*=1-.349f*early; skullHeight*=1-.389f*late;
                    skullDepth*=1-.359f*h;
                    temple=-.204f*early; brow=.057f*late; jawDrop=.057f*h;
                    if(Has(Branch.JackalHead))
                    {
                        float jackal=L(Branch.JackalHead);
                        skullDepth*=1+.986f*LateGrowth(jackal);
                        temple-=.183f*LateGrowth(jackal);
                        skullHeight*=1-.164f*jackal;
                        brow+=.181f*jackal;
                    }
                    break;
                case Trait.RidgedHead:
                    skullWidth*=1-.364f*early; skullHeight*=1-.309f*late;
                    skullDepth*=1+.104f*late;
                    temple=-.042f*h; brow=-.07f*h; jawDrop=.034f*late;
                    break;
                case Trait.DomedHead:
                    skullWidth*=1-.428f*late; skullHeight*=1-.245f*early;
                    skullDepth*=1+.063f*h;
                    temple=-.221f*h; brow=.246f*late; jawDrop=.224f*early;
                    headY+=.156f*early;
                    skullWidth*=1+.32f*EarlyGrowth(L(Branch.RamDome));
                    break;
                case Trait.FineHead:
                    skullWidth*=1-.508f*h; skullHeight*=1-.401f*late;
                    skullDepth*=1-.438f*early;
                    temple=-.153f*early; brow=.057f*h;
                    break;
                case Trait.DiamondHead:
                    skullWidth*=1-.124f*h; skullHeight*=1-.343f*early;
                    skullDepth*=1+.051f*late+.194f*L(Branch.ViperHead);
                    temple=-.304f*h-.099f*L(Branch.ViperHead); brow=-.054f*h;
                    break;
                case Trait.BroadHead:
                    // Widen the rear of the jaw first, then flatten the
                    // bridge. Leave room for a sculpted feline muzzle.
                    float broad=1-.77f*felineRank;
                    skullWidth*=1+(.052f+.128f*broad)*early;
                    skullHeight*=1-(.129f+.087f*broad)*late;
                    skullDepth*=1+.061f*h;
                    temple=-.214f*h+.089f*broad*late; brow=.065f*h;
                    break;
                case Trait.EquineHead:
                    skullWidth*=1-.513f*early; skullHeight*=1-.288f*late;
                    skullDepth*=1-.274f*early;
                    temple=-.168f*h; brow=.078f*late; jawDrop=.022f*late;
                    break;
                case Trait.ReefHead: PlanReefHead(h); break;
            }
            if(longJaw)
            {
                // The nasal bones, maxilla and chin extend the original facial
                // loft, with the orbit left behind the stop of the muzzle.
                float snout=L(Trait.Snout), fangs=(Has(Branch.ArmoredJaw)?.49f+.51f*L(Branch.ArmoredJaw):0), horse=LateGrowth(L(Trait.EquineHead));
                bridgeLength=nose*(.131f+.157f*snout+.35f*fangs+.304f*horse);
                bridgeDrop=.186f+.056f*snout-.059f*fangs+1.037f*horse;
                bridgeTaper=.137f*snout-.064f*fangs-.309f*horse;
                bridgeDepth=.117f*snout+.034f*fangs-.231f*horse;
                if(felineRank>0)
                {
                    // Short, deep nasal bridge with a broad stop between the eyes.
                    bridgeLength*=1-.344f*felineRank;
                    bridgeTaper+=.096f*felineRank;
                    bridgeDrop+=.25f*felineRank;
                    skullWidth*=1-.338f*felineRank*L(Trait.BroadHead);
                    skullHeight*=1-.071f*felineRank*L(Trait.BroadHead);
                    skullDepth*=1-.137f*felineRank;
                }
                if(towerRank>0 && horse>0)
                {
                    bridgeDrop*=1-.585f*towerRank;
                    bridgeLength*=1+.278f*towerRank;
                    bridgeDepth+=.224f*towerRank;
                }
                if(bluntRank>0)
                {
                    bridgeLength=nose*(.42f+.279f*bluntRank);
                    bridgeDrop=.358f+.295f*bluntRank;
                    bridgeTaper=-.094f-.19f*bluntRank;
                    bridgeDepth=-.096f-.149f*bluntRank;
                }
                if(longBite>0)
                {
                    bridgeLength=nose*(.66f+1.126f*longBite);
                    skullHeight*=.811f-.185f*longBite;
                    skullWidth*=.849f-.14f*longBite;
                    temple*=.242f;
                }
            }
            float n=neckRank;
            float length=0,raise=0;
            float relief=.19f*headRank;
            // A neck reaching forward grows differently from one raising
            // the head. Stagger length, lift and throat definition.
            float extend=neckType.HasValue?.136f+.864f*EarlyGrowth(n):0;
            float elevate=neckType.HasValue?.182f+.818f*LateGrowth(n):0;
            switch(neckType)
            {
                case Trait.TaperNeck:
                    length=.659f; raise=.702f; relief=.321f;
                    break;
                case Trait.ArchNeck:
                    float swan=L(Branch.SwanNeck);
                    length=1.57f-.831f*L(Trait.EquineHead)+.36f*swan;
                    // Lift the head back over the breast as the S develops.
                    // Short necks still need room between the chin and chest.
                    length*=1-.50f*swan*elevate;
                    raise=1.46f+1.272f*swan;
                    relief=.338f-.148f*L(Trait.EquineHead)+.274f*EarlyGrowth(swan);
                    arch=.2f-.12f*swan;
                    nod=-.104f+.26f*swan;
                    break;
                case Trait.HeavyNeck:
                    float bull=L(Branch.BullNeck);
                    length=.479f+.569f*bull;
                    raise=.291f+.357f*bull;
                    relief=.154f-.176f*n;
                    arch=.071f+.269f*LateGrowth(bull);
                    break;
                case Trait.HighNeck:
                    length=.894f; raise=1.261f; relief=.41f;
                    arch=.109f; nod=.071f;
                    break;
                case Trait.NarrowNeck:
                    float hood=L(Branch.CobraHood);
                    length=.821f+.72f*hood;
                    raise=.186f-.187f*L(Trait.Sinuous)+1.52f*hood;
                    relief=.315f;
                    nod=.006f-.183f*hood;
                    break;
                case Trait.FlushNeck:
                    // Start with a visible throat. As the head draws back,
                    // fill the groove until it is flush with the trunk.
                    length=.55f-.31f*n;
                    raise=.205f*(1-n*n);
                    relief=.318f*(1-n)-.014f+.35f*L(Trait.Mantled);
                    // The streamlined shoulder fills the throat as the neck
                    // matures. Baleen heads shape their own throat pouch.
                    if(baleen==0)streamlinedNeck=L(Trait.Streamlined);
                    relief*=1-streamlinedNeck*Ease(.2f,.8f,n);
                    extend=elevate=1;
                    break;
            }
            if(Has(Trait.Segmented))
            {
                // Leave a short, distinct articulation between the thorax
                // and the round head, even with a nearly flush neck.
                float segment=L(Trait.Segmented);
                skullWidth*=1+.281f*segment;
                skullHeight*=1+.136f*segment;
                skullDepth*=1-.217f*segment;
                length*=1-.383f*segment;
                relief=Lerp(relief,Max(relief,.627f),segment);
            }
            if(towerRank>0)
            {
                length=1.028f+.609f*towerRank;
                raise=1.537f+1.919f*towerRank;
                arch=.062f;
                nod=.041f;
                relief=.358f;
                skullHeight*=1-.023f*towerRank;
                skullWidth*=1+.053f*towerRank;
                skullDepth*=1+.149f*towerRank;
            }
            if(fineJaw>0)
            {
                skullHeight*=1-.374f*fineJaw;
                skullWidth*=1-.207f*fineJaw;
                skullDepth*=1+.527f*fineJaw;
                length+=.417f*fineJaw;
                relief+=.253f*fineJaw;
                brow*=1-.571f*fineJaw;
                temple-=.197f*fineJaw;
            }
            reach=.195f*h+length*extend;
            // Lengthen the entire shoulder-to-poll span, including the short
            // portion inside the original loft. Keep the face at its own scale.
            reach+=(neckScale-1)*(NeckBase-Occiput+length*extend);
            reach+=.225f*felineRank*extend;
            headY+=.493f*felineRank*extend;
            if(bluntRank>0)reach+=.32f*bluntRank;
            headY+=raise*elevate*neckScale*(1-.368f*L(Trait.Sinuous));
            if(bluntRank>0)headY+=.32f*bluntRank;
            if(fineJaw>0)headY-=.126f*fineJaw;
            if(Has(Trait.Streamlined)) headY=Lerp(headY,baseAxis.y+.031f,L(Trait.Streamlined));
            if(Has(Trait.Mantled)) headY=Lerp(headY,baseAxis.y+.113f,L(Trait.Mantled));
            arch*=elevate; nod*=elevate;
            // Ease into a tall neck at the chest and flatten out again at
            // the poll. The curve is zero at both ends of the shared loft.
            nod-=.143f*(1-1/neckScale)*Max(0,headY-baseAxis.y);
            neckWaist=relief*(neckType.HasValue?.312f+.688f*LateGrowth(n):1);
            PlanPosture();
            // Prevent deep chins from lifting a legless body's true support.
            headY=Max(headY,floor+skullHeight*height*(1+.93f*L(Trait.EquineHead)+.16f*L(Trait.DomedHead))+.047f);
            if(baleen>0)
            {
                BaleenProfile();
                if(Has(Trait.FlushNeck))reach+=.47f*baleen*neckRank*(neckScale-1);
            }

            // Make these edits after styling. A flush neck, beaked skull or
            // broad rostrum must still respond to the same independent steps.
            if(longJaw)bridgeLength*=genes.Scale(Modifier.MuzzleLength);
            skullWidth*=genes.Scale(Modifier.HeadWidth);
            skullHeight*=genes.Scale(Modifier.HeadHeight);
            skullDepth*=genes.Scale(Modifier.HeadLength);
            brow+=genes[Modifier.Brow]*.021f;
            jawDrop+=genes[Modifier.Jaw]*.019f;
            arch+=.035f*genes[Modifier.NeckArch]*Sqrt(neckScale);
            float rise=.057f*genes[Modifier.NeckRise]*Sqrt(neckScale);
            if(genes.HasChanges(Modifier.NeckWidth))
                neckWaist=1-(1-neckWaist)*genes.Scale(Modifier.NeckWidth);
            if(genes.HasChanges(Modifier.HeadHeight) || genes.HasChanges(Modifier.NeckRise) ||
                genes.HasChanges(Modifier.Jaw))
            {
                float limit=floor+skullHeight*height*(.89f+Max(0,jawDrop)+.32f*L(Trait.EquineHead))+.02f;
                // As the chin nears the floor, continue the grazing motion
                // by extending the neck forward instead of burying the jaw.
                if(rise<0)reach+=.62f*Max(0,-rise-Max(0,headY-limit));
                headY=Max(headY+rise,limit);
            }
        }

        int BuildNeck()
        {
            if(!neckType.HasValue)return body;
            if(neckScale<=1)return Joint("Neck",new Vector3(0,lift,-.048f),body);
            // The head is the last link. FitSkeleton will carry these pivots
            // through exactly the same curve as the surrounding neck rings.
            int count=2+CeilToInt(neckScale-1);
            neckChain=new int[count+2];
            neckChain[0]=body;
            for(int i=1;i<=count;i++)
            {
                float z=Lerp(NeckBase,Occiput,(i-.5f)/count);
                neckChain[i]=Joint("Neck "+i,new Vector3(0,lift,z),neckChain[i-1]);
            }
            return neckChain[count];
        }

        Skin NeckSkin(float z)
        {
            if(neckChain!=null)return Chain(neckChain,InverseLerp(NeckBase,Occiput,z));
            if(cervical==body)return new Skin(head,body,Ease(Occiput,NeckBase,z));
            return z<-.083f ? new Skin(head,cervical,Ease(Occiput,-.083f,z))
                             : new Skin(cervical,body,Ease(-.083f,NeckBase,z));
        }

        void AnimateNeck()
        {
            if(neckChain==null)return;
            // Distribute the gait and gaze over the vertebrae. A long neck
            // absorbs more of the stride at its base to steady the head.
            int count=neckChain.Length-2;
            float steady=1-1/neckScale;
            var brace=Quaternion.Slerp(Quaternion.identity,Quaternion.Inverse(bones[body].localRotation),steady);
            var target=bones[cervical].localRotation;
            float response=1/Sqrt(neckScale);
            var previous=Quaternion.identity;
            for(int i=1;i<=count;i++)
            {
                float t=i/(float)count;
                float lag=t*(1.3f+neckScale*.41f);
                float sway=(1-walk)*(1-air)*Sin(age*1.27f-lag)+walk*Sin(gait-lag)+air*Sin(wingAngle-lag);
                float wave=3.7f*response*steady*Sin(PI*t);
                // Absolute bends die out at the poll so the skull retains
                // its independent nod and turn, even with many links.
                var bend=Quaternion.Slerp(Quaternion.identity,target,t*response)
                    *Quaternion.Euler(wave*.46f*Sin(age*1.74f-lag),wave*sway,-wave*.72f*sway);
                var turn=Quaternion.Inverse(previous)*bend;
                bones[neckChain[i]].localRotation=i==1 ? brace*turn : turn;
                previous=bend;
            }
        }

        float Bridge(float u)
        {
            if(longBite>0)
            {
                float k=Clamp01((u-.51f)/.49f);
                return k*k*(2.46f-1.46f*k);
            }
            if(genes.HasChanges(Modifier.SnoutStop))
            {
                float start=.58f+.012f*genes[Modifier.SnoutStop];
                float f=Clamp01((u-start)/(1-start));
                return f*f*(2-f);
            }
            float t=Clamp01((u-.58f)/.42f);
            return t*t*(2-t);
        }

        float SpineZ(float z)
        {
            if(z<=Occiput)return Occiput-reach+(z-Occiput)*skullDepth-bridgeLength*Bridge(-z/nose);
            float station=z-reach*Ease(NeckBase,Occiput,z);
            if(streamlinedNeck>0 && reach>0 && z<NeckBase)
            {
                // Match the stretched skull's slope at the join and fade to
                // zero slope correction at the shoulder. Limit the correction
                // so even long custom heads keep the rings in order.
                float t=(NeckBase-z)/(NeckBase-Occiput);
                station+=streamlinedNeck*Min(1,skullDepth-1)*(z-Occiput)*t*t;
            }
            return station;
        }

        // Convert a feather or scale's desired length to a local loft interval.
        float CoatSpan(float z,float length)
        {
            if(!hasProfile || z>=NeckBase || z+length<=Occiput)return length;
            float target=SpineZ(z)+length;
            float low=z, high=z+length;
            for(int j=0;j<8;j++)
            {
                float mid=.5f*(low+high);
                if(SpineZ(mid)>target) high=mid;
                else low=mid;
            }
            return .5f*(low+high)-z;
        }

        Vector3 Skull(Vector3 p) => Posture(p,Cranium(p));

        Vector3 Cranium(Vector3 p)
        {
            float front=Ease(.527f,1.009f,-p.z/nose);
            float lateral=skullWidth*(1+temple*front);
            float y=(p.y-lift)*skullHeight;
            float forehead=Ease(-.017f,.667f,(p.y-lift)/height);
            float f=1-Ease(.89f,1.17f,-p.z/nose);
            y+=skullHeight*height*(brow*f*forehead-jawDrop*front);
            float u=-p.z/nose;
            SkullContours(u,(p.y-lift)/height,ref lateral,ref y);
            if(skullType==Trait.ReefHead)
            {
                // Narrow the leading edge of a disc from both sides of
                // the mouth. A puffer retains its rounded lower cheeks.
                float taper=Ease(.352f,1,u)*headRank;
                y*=1-taper*(.087f+.272f*L(Trait.DiscBody)-.15f*L(Trait.PuffBody));
            }
            if(skullType==Trait.DiamondHead)
            {
                // Venom glands fill the corners behind the orbits. Let the
                // rear edge flare away from the narrowing nasal bridge.
                float flare=Rounded((u-.555f)/.162f);
                lateral*=1+.241f*LateGrowth(headRank)*flare;
                if(Has(Branch.ViperHead))
                {
                    float viper=L(Branch.ViperHead);
                    float gland=Rounded((u-.452f)/.173f);
                    float cheek=Rounded(((p.y-lift)/height-.064f)/.622f);
                    lateral*=1+LateGrowth(viper)*gland*(.278f+.621f*cheek);
                    y*=1+.23f*viper*gland-.238f*viper*front;
                }
            }
            if(Has(Branch.RamDome))
            {
                // A high rounded boss flows directly into the frontal bone.
                // Grow it only above the eyes, leaving the chin in place.
                float dome=L(Branch.RamDome);
                float cap=Rounded((u-.519f)/.285f)*Ease(.176f,.799f,(p.y-lift)/height);
                lateral*=1+.237f*EarlyGrowth(dome)*cap;
                y+=height*skullHeight*.987f*LateGrowth(dome)*cap;
            }
            if(Has(Trait.DomedHead) && Has(Trait.Trunk))
            {
                // Broaden the descending bridge where the forehead meets
                // the trunk and taper the chin behind the tusk sheaths.
                float bridge=Ease(.591f,.987f,u)*headRank;
                lateral*=1+.249f*bridge;
                y+=.117f*bridge*Ease(.318f,-.343f,y);
            }
            if(skullType==Trait.EquineHead)
            {
                // The masseter fills the rear of the cheek. A shallow hollow
                // beneath the eye follows the cheekbone toward the muzzle.
                float chin=Ease(.19f,-.66f,(p.y-lift)/height);
                float jowl=Exp(-Pow((u-.446f)/.183f,2))*LateGrowth(headRank)*chin;
                float nasal=Exp(-Pow((u-.79f)/.094f,2))*headRank;
                lateral*=1+.204f*jowl-.088f*nasal;
                y+=height*skullHeight*(.113f*nasal*chin-.161f*jowl);
            }
            float z=Occiput-reach+(p.z-Occiput)*skullDepth;
            if(spearRank>0)
            {
                float maxilla=spearRank*Ease(.639f,1.028f,u);
                lateral*=1-.164f*maxilla;
                y=y*(1-.231f*maxilla)-.069f*maxilla;
                z-=.109f*maxilla;
            }
            if(fineJaw>0)
            {
                float slope=fineJaw*Ease(.586f,.984f,u);
                y*=1-.361f*slope;
                y-=slope*skullHeight*.182f;
            }
            if(longBite>0)
            {
                float snout=Ease(.539f,.794f,u);
                float end=Ease(.79f,1.011f,u);
                float nosePad=Exp(-Pow((u-.963f)/.045f,2));
                lateral*=(1-.227f*snout)*(1+.952f*end+.192f*nosePad);
                y*= (1-.376f*snout)*(1+.851f*end+.216f*nosePad);
                y+=skullHeight*height*(.087f*nosePad-.19f*snout-.041f*Sin(19*u)*snout);
                float orbit=Exp(-Pow((u-.417f)/.157f,2)-Pow((Abs(p.x)/width-.65f)/.196f,2));
                y+=.249f*skullHeight*orbit*Ease(.013f,.493f,(p.y-lift)/height);
                z-=bridgeLength*Bridge(u);
            }
            else if(longJaw)
            {
                float stop=Ease(.61f,.91f,u);
                float end=Ease(.86f,1.018f,u);
                // Preserve width and depth near the incisors as the spherical
                // reference rings converge. A small rise shapes the nose leather.
                float terminal=1+end*(.338f+.588f*L(Trait.EquineHead)+.322f*(Has(Branch.ArmoredJaw)?.49f+.51f*L(Branch.ArmoredJaw):0));
                lateral*=(1-bridgeTaper*stop)*terminal;
                y*= (1-bridgeDepth*stop)*terminal;
                y-=skullHeight*height*(bridgeDrop*Bridge(u)+.094f*stop-.057f*end);
                z-=bridgeLength*Bridge(u);
                if(felineRank>0)
                {
                    // Prominent cheekbones, with the lower cheeks narrowing
                    // into the whisker pads and the short lower jaw.
                    float cheek=Ease(.38f,.784f,u)*(1-Ease(.864f,.993f,u));
                    float chin=Ease(.13f,-.58f,(p.y-lift)/height);
                    lateral*=1+felineRank*cheek*(.043f-.201f*chin);
                    y-=height*skullHeight*.111f*felineRank*chin*cheek;
                }
                if(bluntRank>0)
                {
                    float lip=Ease(.201f,-.052f,(p.y-lift)/height);
                    lateral*=1+bluntRank*(.31f*end-.16f*stop);
                    y+=skullHeight*height*bluntRank*(.104f*stop-.134f*end*lip);
                    z-=nose*bluntRank*end*(.139f-.074f*lip);
                }
                if(skullType==Trait.EquineHead)
                {
                    // The lower lip and chin turn back into the mandible.
                    float lower=Ease(-.027f,-.312f,(p.y-lift)/height);
                    z+=headRank*lower*.097f*end;
                    y+=headRank*lower*.073f*end;
                }
            }
            if(Has(Trait.Streamlined))
            {
                float point=Ease(.38f,1.04f,u)*L(Trait.Streamlined)*(1-baleen);
                y=y*(1-.32f*point)+.079f*point;
                z-=.18f*point;
            }
            if(longJaw)
            {
                float face=Ease(.52f,.96f,u);
                lateral*=1+face*(genes.Scale(Modifier.MuzzleWidth)-1);
                if(genes.HasChanges(Modifier.MuzzleDepth) || genes.HasChanges(Modifier.SnoutStop))
                {
                    float stop=genes[Modifier.SnoutStop]/16f;
                    float transition=Ease(.54f+.16f*stop,.96f-.153f*stop,u);
                    y=Lerp(y,(p.y-lift)*skullHeight*genes.Scale(Modifier.MuzzleDepth)-.184f*skullHeight,transition);
                    float dome=stop*Rounded((u-.544f)/.189f);
                    y+=dome*.311f*skullHeight*forehead;
                    lateral*=1-.32f*stop*transition;
                }
                y+=.021f*genes[Modifier.MuzzleCurve]*face*face;
            }
            if(Has(Branch.ApeMuzzle))y+=ApeDome(p);
            return new Vector3(headX+p.x*lateral,headY+y,z);
        }

        // A crest can sweep back past the throat. Map its whole length in
        // cranial space instead of accidentally binding the tip to the shoulders.
        Vector3 WarpSkin(int i,Vector3 p)
        {
            // Only the flukes are built in fitted space. The stalk keeps the
            // same pigment coordinates as the adjoining torso rings.
            if(i>=tailStart+TailRings*BodySides && i<faceFirst && Has(Trait.ForkedTail))return p;
            if(i>=faceFirst && i<faceEnd)
                foreach(var m in mounts)
                    if(i>=m.first && i<m.last)return m.frame.MultiplyPoint3x4(p);
            if(hasProfile && ((i>=faceFirst && i<faceEnd) || (i>=maneFirst && i<maneLast)))
                return Skull(p);
            if(i<faceFirst || !Has(Trait.Sinuous))return Reshape(p);
            var anchor=WaveAnchor(i);
            return FitToSpine(p,anchor.joint,anchor.weight);
        }

        Vector3 Reshape(Vector3 p) => Posture(p,FitTrunk(p));

        Vector3 FitTrunk(Vector3 p)
        {
            if(!hasProfile || p.z>=NeckBase) return BodyMap(p);
            if(p.z<=Occiput) return Cranium(p);
            float s=InverseLerp(NeckBase,Occiput,p.z);
            float t=s*s*(3-2*s);
            float bow=Sin(PI*s);
            float collar=bow*bow;
            float constrict=1-neckWaist*collar;
            float topUnit=Clamp((p.y-lift)/height,-1,1);
            float support=L(Trait.TaperNeck)+L(Trait.HighNeck)+L(Trait.ArchNeck);
            float muscle=support*collar;
            float ramp=Ease(.34f,1,s);
            // Shoulder mass flows into the sternum under the neck. The upper
            // border arches to the poll, with a narrower groove at the throat.
            float x=Lerp(baseAxis.x,headX,t);
            float axis=Lerp(baseAxis.y,headY,t)+collar*(arch+nod*Sin(2*PI*s));
            axis+=.011f*L(Trait.Sinuous)*collar;
            Vector3 top=Cranium(p);
            float horizontal=Lerp(p.x*baseRadii.x,top.x-headX,t)*(1-.128f*muscle);
            float vertical=Lerp((p.y-lift)*baseRadii.y,top.y-headY,t);
            ThroatContours(s,collar,topUnit,ref horizontal,ref vertical);
            if(neckType is Trait neck && Power(neck)>0)
            {
                // Reshape the continuous cross section under the ruff, with
                // zero displacement at the head, shoulder and underside.
                float fold=neck switch {
                    Trait.HeavyNeck=>.16f*Cos(7*PI*s),
                    Trait.NarrowNeck=>.29f*Ease(-.37f,.31f,topUnit),
                    Trait.FlushNeck=>.084f*Cos(6*PI*s+topUnit*2.11f),
                    Trait.TaperNeck=>.11f*Sin(PI*s-topUnit*3),
                    _=>-.083f*topUnit
                };
                float growth=Power(neck)*collar*Ease(-.67f,.01f,topUnit);
                horizontal*=1+growth*fold;
                if(neck is Trait.HighNeck or Trait.ArchNeck)
                    vertical+=growth*height*.174f*Ease(.43f,1,topUnit);
            }
            if(towerRank>0)
            {
                float rise=Ease(.273f,.906f,s);
                float taper=1-.261f*rise*collar;
                float depth=.291f*towerRank*collar;
                float center=SpineZ(p.z)+.093f*collar*(1-t);
                float back=topUnit*depth;
                return new Vector3(x+horizontal*constrict*taper,axis+vertical*(1-.194f*collar),
                    center+back);
            }
            vertical*=1+muscle*(.16f+.218f*L(Trait.EquineHead));
            axis+=muscle*(.177f*topUnit-.076f)*(1-ramp);
            if(neckType==Trait.HeavyNeck)
            {
                // A muscular yoke fans across the shoulders. Each fold
                // rises over the sides, fading underneath the throat.
                float bull=L(Branch.BullNeck);
                float yoke=collar*(1.36f-.821f*s);
                float fold=Cos(7*PI*s+topUnit*1.239f);
                horizontal*=1+yoke*(.127f*neckRank*neckRank+.559f*bull+
                    (.022f*neckRank+.039f*bull)*fold);
                vertical+=height*.319f*bull*yoke*Ease(-.4f,.829f,topUnit);
            }
            if(Has(Branch.CobraHood))
            {
                // The upper ribs flare out in a fan below the jaw. Preserve
                // a thin midline and a ribbed, rounded outer rim as it widens.
                float hood=L(Branch.CobraHood);
                float rim=collar*(.357f+1.58f*s);
                float rib=Cos(13*PI*s+2.37f*topUnit);
                horizontal*=1+LateGrowth(hood)*rim*(2.43f+.093f*rib-.241f*topUnit*topUnit);
                vertical*=1-.317f*hood*collar;
            }
            if(Has(Branch.SwanNeck))
            {
                // The lower throat extends forward, the nape curves back
                // and the poll turns forward again. Carry the back of the
                // collar around the bend so the upright tube keeps its depth.
                float swan=L(Branch.SwanNeck)*Ease(.1f,1,neckRank);
                float bend=swan*Min(1.6f,Max(0,headY-baseAxis.y)*.38f);
                float travel=-.66f*bend*Sin(2*PI*s)*(.64f+.36f*bow);
                float turn=swan*Ease(0,.32f,s)*Ease(1,.68f,s);
                // Tip the middle rings back with the returning throat.
                // Vertical sections would pinch the S at its steepest bend.
                float back=Ease(.2f,.5f,s)*Ease(.8f,.5f,s);
                horizontal*=1-.19f*swan*collar;
                vertical*=constrict*(1-.13f*swan*collar);
                return new Vector3(x+horizontal*constrict,axis+vertical*(1-(.71f+.81f*back)*turn),
                    SpineZ(p.z)+muscle*.198f*topUnit+travel+.94f*turn*vertical);
            }
            // A pair of shallow lateral neck tendons runs from the poll
            // to the point of the shoulder, with a hollow underneath each.
            float tendon=topUnit+.51f-.779f*s;
            float cord=.062f*Exp(-Pow(tendon/.211f,2))-.048f*Exp(-Pow((tendon+.261f)/.121f,2));
            horizontal*=1+muscle*cord;
            return new Vector3(x+horizontal*constrict,axis+vertical*constrict,SpineZ(p.z)+muscle*.198f*topUnit);
        }

        void SkullDetails()
        {
            if(towerRank>0 && Power(Trait.HighNeck)==0 && !Has(Trait.FlowMane) && !Has(Trait.Mane)) CroppedCrest();
            if(bluntRank>0) ThroatBell();
            if(skullType==Trait.WedgeHead && Has(Trait.Fur) && Power(Trait.WedgeHead)==0)
            {
                // Sweep the cheek fur away from the upper lip in overlapping tufts.
                float k=headRank*(.79f+.429f*L(Trait.Fur));
                for(int s=-1;s<=1;s+=2)
                for(int row=0;row<3;row++)
                {
                    var root=Cheek(s*(.732f-.039f*row),-.071f-.116f*row,-.054f);
                    var tip=root+new Vector3(s*(.467f-.052f*row),.087f-.094f*row,.334f)*k;
                    var mid=Vector3.Lerp(root,tip,.49f)+Vector3.down*.076f;
                    mesh.Tube(t=>Curve(root,mid,tip,t),
                        t=>new Vector2(.156f,.189f)*k*(1-t*t),
                        t=>Mix(Colors.Base,Colors.Belly,.41f+.39f*t),_=>head,Finish.Leg,16,12,Vector3.up);
                }
            }
            if(skullType==Trait.RidgedHead && Power(Trait.RidgedHead)==0)
            {
                // Small swept keels rise from the lateral plates of the skull.
                for(int s=-1;s<=1;s+=2)
                for(int j=0;j<genes[Trait.RidgedHead]-1;j++)
                {
                    float z=-.594f+.081f*j;
                    var root=Surface(z,s>0?.19f:PI-.19f);
                    root.x-=s*.051f;
                    float length=(.261f+.099f*j)*LateGrowth(headRank)*(HasSlot(Slot.Ears)?.474f:1);
                    var tip=root+new Vector3(s*length,(.268f-.104f*j)*headRank,length*(1.37f-.112f*j));
                    mesh.Tube(t=>Vector3.Lerp(root,tip,t),t=>new Vector2(.154f,.109f)*headRank*Pow(1-t,.758f),
                        t=>Mix(Colors.Base,Colors.Ink,t*.687f),_=>head,Finish.Enamel,16,12,Vector3.up);
                }
            }
        }
    }
}
