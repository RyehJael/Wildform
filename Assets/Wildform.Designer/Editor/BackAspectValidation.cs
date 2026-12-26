using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Wildform.Trait;

namespace Wildform.EditorTools
{
    public static class BackAspectValidation
    {
        // The rorqual's small fitted sickle is a different construction
        // from the deep triangular dorsal, even though both edit the fin.
        internal static IEnumerable<(Trait part, Branch? variant)> Styles()
        {
            foreach(var group in Catalogue.Groups)
            foreach(var t in group)
            {
                if(Catalogue.Get(t).Slot!=Slot.Back || t==Shell)continue;
                yield return (t,null);
                foreach(var choice in Branches.For(t))yield return (t,choice.Id);
                if(t==DorsalFin)yield return (t,Branch.Rorqual);
            }
        }

        internal static Genome Basis(Trait part,Branch? variant)
        {
            var g=new Genome().With(Length,3).With(part,5);
            if(variant.HasValue)g=g.With(variant.Value,5);
            if(variant==Branch.Rorqual)g=g.With(Streamlined,5).With(Branch.Rorqual,5);
            if(part==Quills)g=g.With(PuffBody,5).With(FlushNeck,5);
            if(part==VeilFins)g=g.With(DiscBody,5);
            if(part==FlowMane)g=g.With(ArchNeck,5);
            if(part is Mane or FlowMane)g=g.With(Striders,4);
            return g;
        }

        internal static Quaternion View(Trait part,Branch? variant)=>part switch {
            Spines when variant.HasValue=>Quaternion.Euler(29,-49,0),
            Quills=>Quaternion.Euler(22,-54,0),
            Plates when variant==Branch.RidgeArmor=>Quaternion.Euler(38,-48,0),
            Plates when variant==Branch.FungalPlates=>Quaternion.Euler(19,-46,0),
            Plates=>Quaternion.Euler(24,-58,0),
            Sail or VeilFins or DorsalFin=>Quaternion.Euler(11,-67,0),
            Mane=>Quaternion.Euler(12,-31,0),
            _=>Quaternion.Euler(17,-57,0)
        };

        [MenuItem("Wildform/Check back aspects")]
        public static void Run()=>SurfaceValidation.Check(Slot.Back,false);
    }
}
