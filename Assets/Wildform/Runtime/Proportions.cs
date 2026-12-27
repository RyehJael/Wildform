using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly float LegRank, FootRank;
        public readonly bool HasLegs;
        bool HasSlot(Slot slot) => genes.Equipped(slot).HasValue;

        // Sensory whiskers fit around the host's existing lips and eye sockets.
        bool HasMouthpiece => genes.AtSocket(Slot.Mouth).HasValue;
        float SlotRank(Slot slot) => genes.Equipped(slot) is Trait trait ? L(trait) : 0;

        // Stagger the growth of supporting tissue and the adult silhouette.
        // Each curve is strictly increasing and both meet at the final rank.
        static float EarlyGrowth(float rank) => rank*(1.44f-.44f*rank);
        static float LateGrowth(float rank) => rank*(.56f+.44f*rank);

        float SinuousWidth(float z,float rank) =>
            1-EarlyGrowth(rank)*(.693f-.188f*(1-Ease(-.45f,.075f,z)))+(HasLegs?.107f*rank:0);

        // Sculpt in one reference space, then fit every vertex and bone through the
        // same cross sections. This keeps even mixed sockets on the new surface.
        struct Section
        {
            public float z,depth,width,rise,bendX,spineWidth,barrel;
        }
        float cachedZ=float.NaN;
        Section cachedSection;
        Vector3 BodyMap(Vector3 p)
        {
            // Vertebrae, rim vertices and their sockets all read the same
            // section. Preserve the order of operations on legacy silhouettes.
            if(p.z!=cachedZ)
            {
                cachedZ=p.z;
                cachedSection=SectionAt(p.z);
            }
            ref var s=ref cachedSection;
            p.z=s.z;
            if(s.spineWidth>0)p.x=p.x*s.spineWidth+s.bendX;
            if(customFrame)p.x=(p.x-s.bendX)*s.width+s.bendX;
            else p.x*=s.width;
            p.y=floor+(p.y-floor)*s.depth+s.rise;
            if(genes[Proportion.BodyThickness]!=0)
            {
                float extra=genes.Scale(Proportion.BodyThickness)-1;
                p.x+=(p.x-s.bendX)*extra*s.barrel;
                p.y+=extra*Lerp(height*s.depth,p.y-floor-s.rise,s.barrel);
            }
            return p;
        }

        Section SectionAt(float z)
        {
            var section=new Section { z=z };
            float neck=Ease(-.36f,.36f,z);
            float back=Ease(rump-.33f,rear,z);
            float extremity=Ease(rear-.12f,rear+.68f,z);
            float sx=1, sy=1, rise=0, bendX=0;
            if (Has(Trait.Lithe))
            {
                float k=L(Trait.Lithe);
                float liftChest=EarlyGrowth(k)*(1-.38f*extremity);
                float narrow=LateGrowth(k)*(1-.38f*extremity);
                sx-=narrow*(.316f+.15f*neck-.094f*back);
                sy-=narrow*(.235f+.125f*neck-.061f*back);
                rise=liftChest*(.297f*(1-neck)+.06f*back);
                // Behind the last rib the underside draws up into the pelvis.
                float waist=Rounded((z/Max(.86f,rump)-.71f)/.24f);
                float tuck=k*k*waist;
                sx*=1-.093f*tuck;
                sy*=1-.084f*tuck;
                rise+=height*.11f*tuck;
                if(Has(Branch.RunnerFrame))
                {
                    float run=L(Branch.RunnerFrame);
                    float ribs=Rounded((z/Max(.86f,rump)-.27f)/.31f);
                    float flank=LateGrowth(run)*waist;
                    sx*=1-.23f*flank+.097f*run*ribs;
                    sy*=1+.37f*EarlyGrowth(run)*ribs-.29f*flank;
                    rise+=height*.369f*flank;
                }
            }
            if (Has(Trait.Upright))
            {
                float k=L(Trait.Upright);
                float head=1-Ease(-.46f,.26f,z);
                sx-=EarlyGrowth(k)*(.24f+.27f*head+.132f*back)*(1-extremity);
                sy-=LateGrowth(k)*(.13f+.32f*head+.21f*back)*(1-extremity);
                rise=k*(.935f*head+.017f*back+.065f*extremity);
                // The sternum fills forward under the rising throat.
                float breast=k*k*Rounded((z-.22f)/.41f);
                sx*=1+.079f*breast;
                sy*=1+.121f*breast;
                if(Has(Branch.HumpedBack))
                {
                    // Broaden the withers first. Keep the underside level
                    // while the upper outline grows into a single high dome.
                    float hump=L(Branch.HumpedBack);
                    float top=Rounded((z-.43f*rump)/(.36f+.18f*rump));
                    sx*=1+.276f*EarlyGrowth(hump)*top;
                    sy*=1+.649f*LateGrowth(hump)*top;
                }
                if(stance>0)RaiseChest(z,ref sx,ref sy,ref rise);
            }
            if(Has(Trait.Segmented))
            {
                float k=L(Trait.Segmented);
                float neckPinch=Exp(-Pow((z-.024f)/.125f,2));
                float thorax=Exp(-Pow((z-.392f)/.417f,2));
                float abdomen=Ease(.625f,1.124f,z);
                float tip=Ease(.66f*rear,rear+.18f,z);
                float rings=SegmentGrooves(z,abdomen);
                float span=.303f+.117f*thorax-.109f*neckPinch-.07f*abdomen-.085f*tip;
                span+=.192f*(1-Ease(-.35f,-.04f,z));
                sx=Lerp(1,span,EarlyGrowth(k))-k*k*rings;
                sy=Lerp(1,span+.048f,k)-k*k*rings;
                rise=LateGrowth(k)*(.118f*abdomen+.078f*tip+.061f*neckPinch+.044f);
                if(shapedRings)rise+=height*k*k*rings;
            }
            if(Has(Trait.Mantled))
            {
                float k=L(Trait.Mantled);
                float end=Ease(.238f*rear,rear+.11f,z)*(HasLegs?.73f:1);
                float fold=Exp(-Pow((z-.21f)/.107f,2));
                float taper=EarlyGrowth(k)*end;
                sx-=k*.20f+.545f*taper-.04f*k*k*fold;
                sy-=k*.14f+.55f*taper-.034f*k*k*fold;
                rise=LateGrowth(k)*.453f*end;
            }
            if (Has(Trait.Streamlined))
            {
                float k=L(Trait.Streamlined);
                float taper=Ease(0,rear+.35f,z);
                sx-=(k*.297f+EarlyGrowth(k)*.361f*taper)*(1-.41f*Ease(rear+.57f,rear+1.63f,z));
                sy-=(k*.166f+EarlyGrowth(k)*.30f*taper+LateGrowth(k)*.413f*Ease(-.2f,-1.14f,z))*(1-.76f*Ease(rear+.57f,rear+1.63f,z));
                if (HasLegs) sx+=k*.115f*taper;
                // Keep the tapered belly just grazing the stage.
                rise=k*.27f*taper;
                if(Has(Trait.CrescentTail)) rise-=k*.087f*Ease(rear+.16f,rear+1.48f,z);
                // Rorquals carry their full volume in the sculpted rings.
                sx=Lerp(sx,1,rorqual);
                sy=Lerp(sy,1,rorqual);
                rise*=1-rorqual;
                section.z += k*.54f*Min(z+.14f,0);
                if(Has(Branch.RayBody))
                {
                    // Sweep out to a pair of pointed shoulders, then taper
                    // over a long trailing edge towards a slender tail stock.
                    float ray=L(Branch.RayBody);
                    float u=z/rear, a=u-.236f;
                    float disk=Ease(-.42f,.09f,u)*Ease(.88f,.287f,u);
                    float span=Max(0,1-Sqrt(.001f+a*a)*(a<0?3.59f:1.63f));
                    sx*=1+ray*(.59f*disk+1.68f*span*span);
                    sy*=1-.619f*EarlyGrowth(ray)*Ease(.94f,.41f,u);
                }
            }
            if (Has(Trait.Sinuous))
            {
                float k=L(Trait.Sinuous);
                float head=1-Ease(-.45f,.075f,z);
                sx=SinuousWidth(z,k);
                sy-=k*(.669f-.079f*head);
                rise=LateGrowth(k)*(HasLegs?.31f:.336f)*(1-Ease(.089f,1.51f,z));
                if (HasLegs) sy+=k*.062f;
                bendX=RestBend(z,k);
                section.spineWidth=sx;
                sx=1;
            }
            if(Has(Trait.DiscBody) || Has(Trait.PuffBody)) ReefProfile(z,ref sx,ref sy,ref rise);
            if(HasLegs && z>-.2f && !Has(Trait.Tentacles) && !Has(Trait.Crawler))
            {
                // Forechest, last rib, paralumbar hollow and pelvic crest. Vary
                // the *ventral* outline more than the topline as the waist tucks.
                float station=z/Max(.85f,rump);
                float shoulder=Exp(-Pow((z-.29f)/.48f,2));
                float loin=Exp(-Pow((station-.72f)/.21f,2));
                float hipMass=Exp(-Pow((z-rump-.02f)/.45f,2));
                float amount=Ease(-.2f,.24f,z)*(1-Ease(rear-.46f,rear+.03f,z));
                float light=Has(Trait.Pillars)?.24f:Has(Trait.Hooves)?.55f:1;
                float tuck=amount*loin*light;
                if(Has(Branch.CatStride))
                {
                    // Deep narrow chest, light waist and a long, level back.
                    float cat=L(Branch.CatStride)*amount;
                    float chest=Exp(-Pow((station-.31f)/.36f,2));
                    sx*=1-cat*(.266f+.048f*loin);
                    sy*=1+cat*(.126f*chest-.041f*hipMass);
                    rise+=height*cat*(.087f*chest+.061f*loin);
                }
                if(Has(Trait.Hooves))
                {
                    // The equine barrel hangs below the spine between the
                    // scapula and pelvic crest. A little hollow ahead of the hip.
                    float ribs=Sin(PI*Clamp01(station));
                    float weight=L(Trait.Hooves);
                    float withers=Exp(-Pow((z-.37f)/.376f,2))*amount;
                    sx*=1+.065f*weight*ribs;
                    sy*=1+(.164f*ribs+.11f*withers)*weight;
                    rise+=(.092f*withers-.164f*ribs)*weight;
                }
                float crest=amount*(.049f*shoulder+.079f*hipMass)*light;
                sx*=1+crest-.103f*tuck;
                sy*=1+.68f*crest-.126f*tuck;
                rise+=height*(.172f*tuck-.024f*shoulder*amount+.039f*hipMass*amount*light);
                if(Has(Trait.Pillars))
                {
                    // A large barrel is deepest at the ribcage and fills the flank.
                    sx*=1-.081f*amount;
                    float belly=Exp(-Pow((station-.536f)/.404f,2));
                    sy*=1+(.081f+.073f*belly)*amount;
                    rise-=(.092f+.074f*belly)*amount;
                }
            }
            if(Has(Branch.LongStride) || Has(Branch.StoutStride))
            {
                float slope=Ease(.27f,rump,z);
                rise+=.30f*L(Branch.LongStride)*(1-slope)+.26f*L(Branch.StoutStride)*slope;
            }
            if(Has(Branch.BluntMuzzle))
            {
                float hump=Exp(-Pow((z-.39f)/.59f,2))*L(Branch.BluntMuzzle);
                rise+=.164f*hump;
                sy+=.081f*hump;
            }
            // Long hand-wings on a light frame carry the mass at the chest.
            // Taper behind the hip, blending back out into any fitted tail.
            if(Has(Branch.SailWings) && Has(Trait.Lithe))
            {
                float taper=L(Branch.SailWings)*L(Trait.Lithe)*Ease(.49f,rear+.02f,z)*
                    (1-Ease(rear,rear+.97f,z));
                sx*=1-.566f*taper;
                sy*=1-.543f*taper;
                rise+=.458f*taper;
            }
            if(Has(Branch.Sprawl))
            {
                float flatten=L(Branch.Sprawl)*(1-Ease(rear-.25f,rear+1.17f,z));
                sy*=1-.35f*flatten;
                sx*=1-.068f*flatten;
            }
            if(customFrame)
            {
                float depth=sy;
                SculptFrame(z,ref sx,ref sy,ref rise);
                if(!HasLegs)rise+=height*(depth-sy);
            }
            section.width=sx;
            section.depth=sy;
            section.rise=rise;
            section.bendX=bendX;
            if(genes[Proportion.BodyThickness]!=0)
            {
                // Carry the head and tail above a thicker barrel without
                // widening either tip. Leave extra clearance for pillars.
                float extra=genes.Scale(Proportion.BodyThickness)-1;
                float shoulder=Min(.52f*rump,.81f+.53f*extra);
                float haunch=Min(.38f*rump,.59f+.39f*extra);
                section.barrel=Ease(-.49f,shoulder,z)*(1-Ease(rump-haunch,rear+.31f,z));
                if(Has(Trait.Pillars))
                    section.barrel*=1-.38f*Pow(Clamp(2*z/Max(.28f,rump)-1,-1,1),2);
            }
            return section;
        }

        // Invert the fitted cross section when sampling skin color. Keep the
        // transforms for adjacent vertices on the same slice in a small cache.
        Vector4[] sections;
        Vector3 LimbPigment(Vector3 p)
        {
            const float samples=64;
            float z=p.z;
            if(hasProfile && z<NeckBase)
            {
                // A monotone longitudinal map lets an ankle sample the same
                // undeformed pigmentation field as its shoulder.
                float lo=-3, hi=NeckBase;
                for(int step=0;step<11;step++)
                {
                    float at=(lo+hi)*.5f;
                    if(SpineZ(at)<z) lo=at;
                    else hi=at;
                }
                z=(lo+hi)*.5f;
            }
            else if(z<-.14f) z=(z+.14f)/(1+.54f*L(Trait.Streamlined))-.14f;
            if(sections==null)
            {
                sections=new Vector4[CeilToInt((rear+5)*samples)+2];
                for(int j=0;j<sections.Length;j++)
                {
                    float at=j/samples-3;
                    var origin=Reshape(new Vector3(0,0,at));
                    var span=Reshape(new Vector3(1,1,at))-origin;
                    sections[j]=new Vector4(origin.x,origin.y,span.x,span.y);
                }
            }
            float f=Clamp((z+3)*samples,0,sections.Length-1.01f);
            int i=(int)f;
            var section=Vector4.Lerp(sections[i],sections[i+1],f-i);
            return new Vector3((p.x-section.x)/section.z,(p.y-section.y)/section.w,z);
        }

        void FitSkeleton()
        {
            for (int i=0;i<pivots.Count;i++)
                pivots[i]=mountedJoints!=null && mountedJoints.TryGetValue(i,out var frame) ?
                    frame.MultiplyPoint3x4(pivots[i]) : hasProfile && waveRoots[i]==head ? Skull(pivots[i]) : FitToSpine(pivots[i],waveRoots[i],1);
            for(int i=0;i<buds.Count;i++)
            {
                var b=buds[i];
                buds[i]=(b.part,b.first,b.last,WarpSkin(b.first,b.socket));
            }
        }
    }
}
