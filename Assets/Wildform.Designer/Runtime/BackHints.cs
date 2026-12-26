namespace Wildform
{
    static partial class BackHints
    {
        public static string Stage(Genome g,Trait part,Aspect family,AspectBranch path,int rank)
        {
            if(family==Aspect.None || Catalogue.Get(part).Slot!=Slot.Back)return null;
            int row=3*((int)family-1)+(path==AspectBranch.None?0:1+((int)path-1)%2);
            return part switch {
                Trait.Spines=>Spines(row,rank,g[Branch.CrystalSpines]>0?1:g[Branch.QuillRows]>0?2:0),
                Trait.Quills=>Spines(row,rank,3),
                Trait.Plates=>Plates(row,rank,g[Branch.KitePlates]>0?1:g[Branch.RidgeArmor]>0?2:g[Branch.FungalPlates]>0?3:0),
                Trait.DorsalFin=>Fins(row,rank,g[Branch.Rorqual]>0?1:0),
                Trait.Sail=>Fins(row,rank,2),
                Trait.VeilFins=>Fins(row,rank,3),
                _=>null
            };
        }
    }
}
