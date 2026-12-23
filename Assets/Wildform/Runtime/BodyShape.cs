using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Genome
    {
        internal const float RingPitch=2*PI/19.28f;

        // Keep the original physical length as the reference for old designs.
        // The shoulder gap and the small rounded cap are not part of a segment.
        internal float ShoulderRoom() => Equipped(Slot.Legs).HasValue || Equipped(Slot.Feet).HasValue ?
            Equipped(Slot.Neck).HasValue?.54f:Equipped(Slot.Head).HasValue?.30f:0 : 0;

        internal float FrameLength()
        {
            float length=Level(Trait.Length);
            float stretch=1.62f*(length*(.56f+.44f*length))+2.65f*Level(Trait.Sinuous)+
                .79f*Level(Trait.Streamlined)+.45f*Level(Trait.Lithe)+1.82f*Level(Trait.Mantled);
            stretch+=.773f*Level(Trait.Segmented);
            stretch+=.68f*(this[Branch.CatStride]/5f);
            stretch+=1.07f*(this[Branch.RunnerFrame]/5f)+.88f*(this[Branch.HumpedBack]/5f);
            stretch+=.39f*(this[Branch.TallStance]/5f)*(1-this[Branch.OctopusMantle]/5f);
            return stretch+2.62f*(this[Branch.Rorqual]/5f);
        }

        // Only the original trunk and optional long frame supply links.
        // Shoulders, the neck socket and space for limbs belong to the thorax.
        internal float SegmentRun()
        {
            float length=Level(Trait.Length);
            return 1.21f-2*RingPitch-.032f+1.62f*(length*(.56f+.44f*length))+.773f*Level(Trait.Segmented);
        }

        internal int NaturalSegments()=>Has(Trait.Segmented)?Max(2,RoundToInt(SegmentRun()/RingPitch)):0;
    }

    public sealed partial class Creature
    {
        float segmentRoot;
        bool shapedRings,customFrame;
        float ringPitch=Genome.RingPitch;

        float PlanLength(float mass,out float cap)
        {
            customFrame=genes.HasChanges(Modifier.Taper) || genes.HasChanges(Modifier.Posture) ||
                genes.HasChanges(Modifier.Waist) || genes.HasChanges(Modifier.Shoulders) ||
                genes.HasChanges(Modifier.FullnessPosition) || genes.HasChanges(Modifier.Flattening);
            float length=genes.FrameLength();
            float scale=genes.Scale(Modifier.BodyLength);
            cap=.94f+.18f*mass;
            shapedRings=Has(Trait.Segmented) && (genes.HasChanges(Modifier.Segments) ||
                genes.HasChanges(Modifier.BodyLength) || genes.HasChanges(Modifier.GrooveDepth));
            if(shapedRings)
            {
                // A count edit inserts a whole new link, and a length edit
                // changes the pitch of every link while leaving the head alone.
                float run=genes.SegmentRun();
                ringPitch=run/genes.NaturalSegments()*scale;
                segmentRoot=.27f+cap+length+genes.ShoulderRoom()-run-.032f;
                float end=segmentRoot+genes[Modifier.Segments]*ringPitch+.032f;
                cap=Min(cap,.43f*end);
                return Max(.04f,end-.27f-cap);
            }

            float room=genes.ShoulderRoom();
            if(scale==1 || Has(Trait.Length) && scale>1)
            {
                cap=-1;
                length*=scale;
                length+=room;
                return length;
            }
            // A disc, puffer or raised chest has no cylindrical midsection.
            // Include the rounded hindquarters when shortening a compact form.
            float span=length+room+cap;
            cap=Min(cap,span*scale);
            return Max(0,span*scale-cap);
        }

        float RingPhase(float z) => shapedRings?(z-segmentRoot)*(2*PI/ringPitch):19.28f*z;
        float SegmentGrooves(float z,float abdomen)
        {
            if(!shapedRings)return abdomen*(.031f*Cos(19.28f*z)+.014f*Cos(38.56f*z));
            float phase=RingPhase(z);
            float groove=.5f+.5f*Cos(phase);
            float envelope=Ease(segmentRoot-.067f,segmentRoot+.23f*ringPitch,z)*
                (1-Ease(rear-.62f*ringPitch,rear,z));
            return envelope*genes.Scale(Modifier.GrooveDepth)*(.077f*groove*groove-.024f);
        }

        // One continuous map is sampled by the skin, attachment sockets,
        // articulated pivots and the inverse map for surface patterns.
        void SculptFrame(float z,ref float sx,ref float sy,ref float rise)
        {
            float u=Clamp01(z/rear);
            float ends=Ease(-.38f,.22f,z)*(1-Ease(rear-.09f,rear+.69f,z));
            float taper=genes[Modifier.Taper]*.038f*ends*(.32f-1.32f*u);
            float flat=genes[Modifier.Flattening]*.038f*ends;
            float peak=genes[Modifier.FullnessPosition]/16f;
            float fullness=.64f*ends*(Rounded((u-(.43f+.35f*peak))/.294f)-Rounded((u-.43f)/.294f));
            float shoulder=genes[Modifier.Shoulders]==0?0:
                (genes.Scale(Modifier.Shoulders)-1)*ends*Rounded((u-.186f)/.204f);
            float waist=genes[Modifier.Waist]*.032f*ends*Rounded((u-.624f)/.193f);
            float radial=Max(.27f,1+taper+fullness-waist);
            sx*=radial*(1+.68f*flat)*(1+shoulder);
            sy*=radial*(1-flat)*(1+.22f*shoulder);
            float pose=genes[Modifier.Posture];
            float shift=pose*(.064f+.017f*Min(rump,2.3f));
            float raised=1-Ease(.04f,Max(.57f,rump),z);
            rise+=shift>0?shift*raised:shift*(Has(Trait.Upright)?.71f*raised:raised-1);
        }
    }
}
