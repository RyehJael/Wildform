using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Wildform.Trait;

namespace Wildform.EditorTools
{
    public static class SideAspectValidation
    {
        public static IEnumerable<FinProfile> Styles()
        {
            foreach(FinProfile profile in System.Enum.GetValues(typeof(FinProfile)))
                if(profile!=FinProfile.None)yield return profile;
        }

        internal static Trait Part(FinProfile profile)=>profile switch {
            FinProfile.Frill=>GillFrills,
            FinProfile.Veiled=>VeiledFins,
            FinProfile.Mantle=>MantleFins,
            FinProfile.Blade or FinProfile.Flipper or FinProfile.Paddle=>BladeFins,
            _=>Fins
        };

        internal static Genome Basis(FinProfile profile)
        {
            var g=new Genome().With(Length,3).With(Part(profile),5).With(Sleek,3);
            return profile switch {
                FinProfile.Flipper=>g.With(Streamlined,5).With(Branch.Rorqual,5),
                FinProfile.Blade=>g.With(Streamlined,5),
                FinProfile.Paddle=>g.With(Shell,5).With(Modifier.ShellProfile,1).With(Modifier.FinPairs,2),
                FinProfile.PufferFan=>g.With(PuffBody,5),
                FinProfile.DiscFan=>g.With(DiscBody,5),
                FinProfile.Mantle=>g.With(Mantled,5),
                _=>g
            };
        }

        internal static Quaternion View(FinProfile profile)=>profile switch {
            FinProfile.Frill=>Quaternion.Euler(14,58,0),
            FinProfile.Veiled=>Quaternion.Euler(56,37,0),
            FinProfile.Mantle=>Quaternion.Euler(75,47,0),
            FinProfile.Blade or FinProfile.Flipper or FinProfile.Paddle=>Quaternion.Euler(62,17,0),
            _=>Quaternion.Euler(16,65,0)
        };

        internal static Quaternion CrossView(FinProfile profile)=>profile switch {
            FinProfile.Veiled=>Quaternion.Euler(25,74,0),
            FinProfile.Frill or FinProfile.Fan or FinProfile.DiscFan or FinProfile.PufferFan=>Quaternion.Euler(35,29,0),
            _=>Quaternion.Euler(28,52,0)
        };

        [MenuItem("Wildform/Check side aspects")]
        public static void Run()=>SurfaceValidation.Check(Slot.Sides,false);
    }
}
