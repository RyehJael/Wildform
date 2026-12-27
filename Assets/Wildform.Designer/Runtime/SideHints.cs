namespace Wildform
{
    static partial class SideHints
    {
        public static string Stage(Genome g,Trait part,Aspect family,AspectBranch path,int rank)
        {
            if(family==Aspect.None)return null;
            var profile=g.FittedFin(part);
            int row=3*((int)family-1)+(path==AspectBranch.None?0:1+((int)path-1)%2);
            rank=UnityEngine.Mathf.Clamp(rank,0,Catalogue.MaxRank);
            return profile switch {
                FinProfile.Fan or FinProfile.PufferFan or FinProfile.DiscFan=>Fans(row,rank,profile-FinProfile.Fan),
                FinProfile.Blade or FinProfile.Flipper or FinProfile.Paddle=>Blades(row,rank,profile-FinProfile.Blade),
                FinProfile.Frill=>Frills(row,rank),
                FinProfile.Mantle=>Mantle(row,rank),
                FinProfile.Veiled=>veiledGrowth[row][rank],
                _=>null
            };
        }
    }
}
