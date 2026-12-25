using UnityEngine;

namespace Wildform
{
    // Kept together by anatomy so the preview, current rank, next step and
    // undo notices all describe the same change to the selected tail.
    static class TailHints
    {
        static int Material(Trait part)=>part switch {
            Trait.Tail or Trait.TaperTail or Trait.SpadeTail=>0,
            Trait.SpiritTails or Trait.PlumeTail or Trait.SilkenTail or Trait.TuftTail=>1,
            Trait.CrescentTail or Trait.FanTail=>2,
            _=>-1
        };

        public static string Stage(Trait part,Aspect family,int rank)=>
            Lookup(part,(int)family-1,rank);

        public static string Stage(Trait part,AspectBranch path,int rank)=>
            Lookup(part,Aspects.All.Length+(int)path-1,rank);

        static string Lookup(Trait part,int row,int rank)
        {
            int group=Material(part);
            if(group<0 || row<0 || row>=entries[group].Length)return null;
            var text=entries[group][row];
            return text[Mathf.Clamp(rank,0,text.Length-1)];
        }

        // The six parents and twelve paths follow their permanent save IDs.
        static readonly string[][][] entries={
            // Ridges and blades
            new[]{
                // Fire
                new[]{"Swept ridges of flame","Heat along the tip","A warm edge rises",
                    "Ridges bend back","Ember lines deepen","Fire rolls down the spine"},
                // Frost
                new[]{"Fluted ice along the tail","A pale rim","Cold bands spread",
                    "The folds stiffen","Prisms take shape","Ice covers the ridges"},
                // Bloom
                new[]{"Green ridges like new leaves","A green flush","Veins form",
                    "Leaf edges open","The crests unfurl","The whole spine flowers"},
                // Storm
                new[]{"Wind carved into the spine","A cool tint","The ridges lean",
                    "A deeper twist","Gusts travel down the folds","Wind sweeps the tail"},
                // Moon
                new[]{"Silver folds in a slow ripple","A lilac sheen","Soft ridges rise",
                    "A silver edge","Long curves gather","Moonlight rolls over them"},
                // Sun
                new[]{"Gold along a broad crest","A warm edge","Amber bands",
                    "A golden ridge","The crest broadens","Light follows the curve"},
                // Phoenix
                new[]{"Scarlet flame crests","Gold sharpens","Red spreads inward",
                    "The peaks lean back","Hot channels open","A scarlet wave rises"},
                // Caldera
                new[]{"Molten seams in dark stone","The folds cool","Dark plates form",
                    "Seams deepen","Lava shows through","Heat pulses in black glass"},
                // Glacier
                new[]{"Sculpted blue prisms","The ice deepens","The ridges flatten",
                    "Facets sharpen","Heavy flutes form","Blue ice catches the light"},
                // Snowfall
                new[]{"Soft banks of snow","A pearl edge","Frost turns lilac",
                    "The banks swell","The ridges round over","Snow rolls in soft folds"},
                // Orchard
                new[]{"Cupped rose petals","Cream edges","A pink blush",
                    "Cupped folds","Petal ridges open","A crest of deep rose"},
                // Briar
                new[]{"Twisted bark and thorns","Olive edges","Branches darken",
                    "Knotted grain","Barbs rise along the back","The spine twists like wood"},
                // Tempest
                new[]{"A curling wave in teal","Cool blue bands","A teal ripple",
                    "Deep channels","The ridges roll","A twisting gale"},
                // Lightning
                new[]{"Violet ridges carrying a charge","Lilac highlights","A sharp bend",
                    "Violet channels form","Silver forks appear","A pulse races down the spine"},
                // Aurora
                new[]{"A ribbon of shifting color","A cool sheen","A turquoise edge",
                    "Waves of violet","Bright bands overlap","Color flows over the curves"},
                // Eclipse
                new[]{"A sinuous violet edge","Ink gathers","The spine narrows",
                    "Dark folds twist","Violet traces the edges","Shadow coils inward"},
                // Daybreak
                new[]{"Warm folds of rose gold","A peach edge","Rose bands",
                    "A broader crest","Golden seams","Warm light sweeps the ridge"},
                // Starfall
                new[]{"Molten gold in dark grooves","Amber deepens","The folds dip",
                    "Dark channels","Glints run along the grain","Gold pours down the curves"},
            },
            // Hair and feathers
            new[]{
                // Fire
                new[]{"Ember streaks in swept locks","Warm ends","Copper streaks",
                    "The strands lift","Bright folds flicker","A sweep of fire"},
                // Frost
                new[]{"Locks set in pale ice","Pale tips","Cool streaks",
                    "Locks draw together","Ribbed ice","A glassy fall of blue"},
                // Bloom
                new[]{"Soft vanes like living leaves","A green edge","Veins spread",
                    "Curled leaves","Layers unfurl","A cascade of green"},
                // Storm
                new[]{"Strands swept by the wind","Cool streaks","Locks twist",
                    "The waves deepen","Gusts lift the edges","A windswept cascade"},
                // Moon
                new[]{"A silver tide through the strands","Lilac tips","Silver edges",
                    "Long ripples","Silken layers","A flowing pearly sheen"},
                // Sun
                new[]{"A fan of golden strands","Warm tips","Honey streaks",
                    "Golden layers","Broad bright edges","A fan of amber light"},
                // Phoenix
                new[]{"Swept pinions of living fire","Scarlet streaks","Red spreads",
                    "The locks lift","Gold follows the ridges","A rising scarlet plume"},
                // Caldera
                new[]{"Dark locks with hot seams","Embers cool","Dark folds",
                    "Lava streaks","Black glass spreads","Molten lines pulse"},
                // Glacier
                new[]{"Fused locks of ice","Cooler blue","Facets form",
                    "Locks stiffen","Prismatic layers","A sculpted ice mantle"},
                // Snowfall
                new[]{"Soft drifts of down","A pearly tint","Lilac shadows",
                    "Soft flowing edges","A milky sheen","Snow gathers in the folds"},
                // Orchard
                new[]{"Layers of pink petals","Cream streaks","Pink tips",
                    "Petal cups","A deepening blush","Rose petals unfold"},
                // Briar
                new[]{"Winding strands of bark","Olive streaks","The grain darkens",
                    "Woody strands","Knotted edges","A twist of living wood"},
                // Tempest
                new[]{"Tumbling teal currents","Sea blue streaks","The locks lean",
                    "Strong ripples","Deep teal waves","A rolling gust"},
                // Lightning
                new[]{"White arcs inside violet folds","Violet streaks","Strands kink",
                    "Silver lines fork","A racing spark","A flash through the locks"},
                // Aurora
                new[]{"Undulating silk of polar light","Blue highlights","A turquoise sheen",
                    "Lilac bands","Rolling curtains","Living color sweeps the tail"},
                // Eclipse
                new[]{"Grasping strands of shadow","A darker root","Plum spreads",
                    "The strands curl","Violet outlines","Shadow reaches and releases"},
                // Daybreak
                new[]{"Broad strands of rose gold","Peach highlights","Rose streaks",
                    "Golden edges","The folds open","Dawn washes through the locks"},
                // Starfall
                new[]{"Liquid gold in dark strands","Honey darkens","The strands bow",
                    "Amber channels","Golden streaks","Light runs through the folds"},
            },
            // Caudal fins and flukes
            new[]{
                // Fire
                new[]{"Fire rippling through the fin","Copper along the rim","Warm streaks",
                    "The rim curves","Bright seams","A fan of liquid flame"},
                // Frost
                new[]{"Prismatic ribs in blue ice","Pale edges","Icy streaks",
                    "Ribs stand out","A glassy surface","The fin catches cold light"},
                // Bloom
                new[]{"Leaf veins within the fin","Green edges","A network of veins",
                    "Gentle lobes","Scallops open","A fan of green leaves"},
                // Storm
                new[]{"Currents carved into the fin","A violet tint","Shallow furrows",
                    "The rim rolls","Blue folds deepen","Wind ripples through the fin"},
                // Moon
                new[]{"A film of silver light","A pearly rim","Lavender bands",
                    "Curves lengthen","Silvery folds","Moonlight flows to the rim"},
                // Sun
                new[]{"A broad fan of gold","A honey tint","Amber veins",
                    "The edge opens","Golden rays","Sunlight fills the fin"},
                // Phoenix
                new[]{"A burning edge swept aft","A red fringe","Curved points",
                    "Scarlet folds","Hot gold seams","A crest of flame"},
                // Caldera
                new[]{"Lava under volcanic glass","Smoke darkens","A broken rim",
                    "Deep channels","Molten fissures","Heat beneath dark plates"},
                // Glacier
                new[]{"Connected ice facets","Blue veins","The folds sharpen",
                    "A fluted rim","Glassy ribs","A sculpted ice fan"},
                // Snowfall
                new[]{"A pale silken sweep","A silver edge","Lilac shadows",
                    "Soft folds","An opal sheen","A pearly white fan"},
                // Orchard
                new[]{"A fin of blushing petals","Cream edges","Rose spreads",
                    "Petal lobes","A deeper blush","Pink petals fan out"},
                // Briar
                new[]{"A thorny edge in dark wood","Olive veins","Woody ribs",
                    "Thorn points","A jagged edge","Bark follows each ridge"},
                // Tempest
                new[]{"Strong teal currents","A blue wave","Curled folds",
                    "A sweeping rim","Deeper channels","The fin rolls like a wave"},
                // Lightning
                new[]{"Forking light through violet fins","Lilac streaks","Sharp folds",
                    "A zigzag rim","Bright veins","Charge runs through the fin"},
                // Aurora
                new[]{"Rolling sheets of polar light","A cool glint","Turquoise veins",
                    "Flowing curves","Bands of color","A wave of violet and jade"},
                // Eclipse
                new[]{"Violet seams in a dark sail","Purple veins","The rim narrows",
                    "Dark hooks","Violet outlines","Shadow curls along the edge"},
                // Daybreak
                new[]{"Rose gold across the fin","Peach highlights","Pink veins",
                    "A broader edge","Golden folds","A wash of dawn"},
                // Starfall
                new[]{"Gold coursing through amber","Warm amber","Deep channels",
                    "A weighted curve","Falling glints","Gold streams through the ribs"},
            },
        };
    }
}
