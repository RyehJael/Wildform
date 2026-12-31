using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The same bind-space boundaries used for growth also mark ownership
        // for fitted anatomy and its local materials.
        Trait?[] aspectOwners;
        float[] aspectCoverage;
        Vector4 aspectChange;
        float aspectChannels;
        static readonly int AspectCueId=Shader.PropertyToID("_AspectCue");
        static readonly int AspectChangeId=Shader.PropertyToID("_AspectChange");

        void MapAspects(int fittedCount,int coatStart,int coatEnd)
        {
            aspectOwners=new Trait?[mesh.Count];
            aspectCoverage=new float[mesh.Count];
            Trait? coat=genes.Equipped(Slot.Skin);
            Trait? trunk=genes.Equipped(Slot.Build);
            Trait? skull=genes.Equipped(Slot.Head);
            Trait? throat=genes.Equipped(Slot.Neck);
            Trait? rearPart=genes.Equipped(Slot.Tail);
            bool snout=longJaw && genes.AspectRank(Trait.Snout)>0;

            // The skull, throat, trunk and tail are one continuous loft. Use
            // the unwarped cross-section station so even a tall, bent neck has
            // a clean edge. A clear ring prevents adjacent elements mixing IDs.
            void Paint(int i,Trait? part,float strength=1)
            {
                if(!part.HasValue || strength<=0 || genes.AspectRank(part.Value)==0)
                {
                    aspectOwners[i]=null;
                    aspectCoverage[i]=0;
                    return;
                }
                aspectOwners[i]=part;
                aspectCoverage[i]=strength;
            }
            void CrossSectionOwner(int i,float z)
            {
                if(snout && z<=-.784f*nose)
                    Paint(i,Trait.Snout,Ease(.784f,.864f,-z/nose));
                else if(coat.HasValue && genes.AspectRank(coat.Value)>0)
                    Paint(i,coat,snout?Ease(.765f,.713f,-z/nose):1);
                else if(skull.HasValue && z<=Occiput)
                    Paint(i,skull,Ease(0,.085f,Occiput-z)*
                        (snout?Ease(.765f,.713f,-z/nose):1));
                else if(throat.HasValue && z<NeckBase)
                    Paint(i,throat,Ease(0,.071f,Min(z-Occiput,NeckBase-z)));
                else
                {
                    float strength=throat.HasValue?Ease(0,.112f,z-NeckBase):
                        skull.HasValue?Ease(0,.12f,z-Occiput):1;
                    Paint(i,trunk,strength*(snout?Ease(.765f,.713f,-z/nose):1));
                }
            }
            for(int i=browRing;i<(tailStart==0?faceFirst:tailStart);i++)
                CrossSectionOwner(i,mesh.Position(i).z);
            if(tailStart!=0)
                for(int i=stock.End;i<faceFirst;i++)Paint(i,rearPart);
            // Coat tufts and the separately fitted neck ruff should share
            // the pigment of the underlying surface. Later ranges win.
            for(int i=faceEnd;i<fittedCount;i++)
                CrossSectionOwner(i,mesh.Position(i).z);
            for(int i=coatStart;i<coatEnd;i++)Paint(i,coat??throat??skull??trunk);
            foreach(var b in buds)
                for(int i=b.first;i<b.last;i++)Paint(i,b.part);
            if(snout)SculptNoseRange(Trait.Snout,Surface(-nose,0),.255f,browRing,faceEnd);

            // On fitted legs, the foot's effect starts at the sole boundary.
            var leg=coat??genes.Equipped(Slot.Legs);
            var foot=genes.Equipped(Slot.Feet);
            for(int j=0;j<2*pairCount;j++)
            {
                var limb=limbs[j];
                for(int i=limb.first;i<limb.last;i++)
                    Paint(i,i<limb.soleFirst?leg:foot);
            }
            for(int i=skinFirst;i<skinEnd;i++)Paint(i,coat);
            if(tailStart>0)
            {
                MapStock(stock,coat);
                if(brushes!=null)foreach(var brush in brushes)MapStock(brush,coat);
            }
        }

        void BindAspects(Creature previous)
        {
            var channel=new Vector4[mesh.Count];
            Vector2[] paths=null;
            for(int i=0;i<aspectOwners.Length;i++)
            {
                if(aspectOwners[i] is not Trait part)continue;
                int rank=genes.AspectRank(part);
                var path=genes.AspectBranchOf(part);
                if(path!=AspectBranch.None)
                {
                    paths??=new Vector2[mesh.Count];
                    paths[i]=new Vector2((int)path,genes.AspectBranchRank(part)/(float)AspectBranches.MaxRank)*aspectCoverage[i];
                }
                // Premultiply to allow the mask to fade at a continuous seam.
                channel[i]=new Vector4((int)genes.AspectOf(part),rank/(float)Catalogue.MaxRank,
                    1+(int)part,1)*aspectCoverage[i];
            }
            // Aurora can be anchored to a skin-covered ring. Copy the
            // motion from the source, but the light belongs to the tail.
            foreach(var mount in effectRanges)
            {
                var effect=new Vector4((int)tailArt.Family,tailArt.Strength,1+(int)mount.part,1);
                var path=new Vector2((int)tailArt.Path,tailArt.Power);
                paths??=new Vector2[mesh.Count];
                for(int i=mount.first;i<mount.end;i++)
                {
                    channel[i]=effect;
                    paths[i]=path;
                }
            }
            model.SetUVs(4,channel);
            // The new structures keep their authored materials. Only the
            // underlying tissue receives the branch's growing inlay.
            if(orbits!=null)BindOrbits(paths??new Vector2[mesh.Count]);
            else if(paths!=null)model.SetUVs(6,paths);
            if(previous==null)return;
            for(int i=0;i<Catalogue.Items.Length;i++)
            {
                var part=(Trait)i;
                if(genes.AspectRank(part)==0)continue;
                if(genes.SameAspect(previous.genes,part))continue;
                aspectChange=new Vector4(i+1,(int)previous.genes.AspectOf(part),
                    previous.genes.AspectRank(part)/(float)Catalogue.MaxRank,0);
                break;
            }
        }

        void AnimateAspects(Trait? cue,float phase,float growth)
        {
            if(aspectOwners==null)return;
            aspectChange.w=Ease(0,.88f,growth);
            material.SetVector(AspectChangeId,aspectChange);
            float pulse=cue.HasValue?Sin(PI*Clamp01(phase)):0;
            var state=new Vector4(cue.HasValue?1+(int)cue.Value:0,pulse,age,aspectChannels);
            material.SetVector(AspectCueId,state);
            if(veil!=null)
            {
                veil.SetVector(AspectChangeId,aspectChange);
                veil.SetVector(AspectCueId,state);
            }
        }
    }
}
