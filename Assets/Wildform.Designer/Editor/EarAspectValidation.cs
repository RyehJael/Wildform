using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Wildform.Trait;

namespace Wildform.EditorTools
{
    public static class EarAspectValidation
    {
        internal static IEnumerable<EarProfile> Styles()
        {
            foreach(EarProfile profile in System.Enum.GetValues(typeof(EarProfile)))
                if(profile!=EarProfile.None)yield return profile;
        }

        internal static Trait Part(EarProfile profile)=>profile switch {
            EarProfile.Round=>RoundEars, EarProfile.Fan=>FanEars, EarProfile.Long=>LongEars,
            EarProfile.Frilled=>FrilledEars, EarProfile.Tufted=>TuftEars,_=>Ears
        };

        internal static Genome Basis(EarProfile profile)
        {
            var g=new Genome().With(Length,3).With(Part(profile),5).With(Fur,2);
            return profile switch {
                EarProfile.Leaf=>g.With(Branch.LeafEars,5),
                EarProfile.Split=>g.With(Branch.SplitEars,5),
                EarProfile.Lateral=>g.With(EquineHead,5).With(Snout,5).With(Branch.BluntMuzzle,5),
                EarProfile.Fan=>g.With(DomedHead,4).With(HeavyNeck,4),
                _=>g
            };
        }
        internal static Quaternion View(EarProfile profile)=>Quaternion.Euler(7,
            profile is EarProfile.Fan or EarProfile.Frilled?19:profile==EarProfile.Lateral?8:11,0);

        [MenuItem("Wildform/Check ear aspects")]
        public static void Run()=>SurfaceValidation.Check(Slot.Ears,false);
    }
}
