namespace Wildform
{
    public sealed partial class Genome
    {
        // The six identifiers and four style numbers stay reserved in WF1
        // journals. Only the skin now owns an elemental progression.
        internal static Aspect LegacyElement(Trait t)=>(Aspect)(1+(int)t-(int)Trait.Fire);
        internal static AspectBranch LegacyPath(Branch style)=>style switch {
            Branch.Magma=>AspectBranch.Caldera,Branch.Embers=>AspectBranch.Phoenix,
            Branch.Aurora=>AspectBranch.Aurora,Branch.Rime=>AspectBranch.Glacier,
            _=>AspectBranch.None
        };
        internal static Trait? LegacyParent(Branch style)=>style switch {
            Branch.Magma or Branch.Embers=>Trait.Fire,
            Branch.Aurora or Branch.Rime=>Trait.Frost,
            _=>(Trait?)null
        };

        public Aspect SkinAspect=>Equipped(Slot.Skin) is Trait skin?AspectOf(skin):Aspect.None;

        // Called after the original record, including positional shape
        // bytes, has been checked. Keep any skin, style and surface edits.
        void MigrateAffinity(Trait old)
        {
            var skin=Equipped(Slot.Skin)??Trait.Sleek;
            if(!Has(skin))ranks[(int)skin]=(byte)BaseStage(skin);
            int code=((int)LegacyElement(old)-1)*Catalogue.MaxRank+this[old];
            for(int i=(int)Branch.Magma;i<=(int)Branch.Rime;i++)
            {
                int rank=specializations[i];
                if(rank==0)continue;
                code=CoreEffects+((int)LegacyPath((Branch)i)-1)*AspectBranches.MaxRank+rank;
                specializations[i]=0;
            }
            if(aspects[(int)skin]==0)aspects[(int)skin]=(byte)code;
            ranks[(int)old]=0;
        }

        internal int LegacyRank(Trait old)
        {
            if(Equipped(Slot.Skin) is not Trait skin)return 0;
            return AspectOf(skin)==LegacyElement(old) || old==Trait.Frost && AspectBranchOf(skin)==AspectBranch.Aurora ?
                AspectRank(skin):0;
        }

        internal Genome WithLegacyPath(Branch style,int stage)
        {
            var path=LegacyPath(style);
            if(Equipped(Slot.Skin) is not Trait skin || LegacyParent(style) is not Trait old ||
               LegacyRank(old)==0 || stage<=0 && AspectBranchOf(skin)!=path)return this;
            var family=AspectBranches.Get(path).Parent;
            if(stage<=0)return WithAspect(skin,LegacyElement(old),5).WithAspectBranch(skin,path,0);
            return WithAspect(skin,family,5).WithAspectBranch(skin,path,stage);
        }
    }
}
