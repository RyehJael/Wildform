using UnityEngine;

namespace Wildform
{
    // Kept together by anatomy so the preview, current rank, next step and
    // undo notices all describe the same change to the selected tail.
    static partial class TailHints
    {
        static int Material(Trait part)=>part switch {
            Trait.Tail or Trait.TaperTail or Trait.SpadeTail=>0,
            Trait.SpiritTails or Trait.PlumeTail or Trait.SilkenTail or Trait.TuftTail=>1,
            Trait.CrescentTail or Trait.FanTail=>2,
            _=>-1
        };

        public static string Stage(Genome g,Trait part,Aspect family,int rank)=>
            Lookup(g,part,(int)family-1,rank);

        public static string Stage(Genome g,Trait part,AspectBranch path,int rank)=>
            Lookup(g,part,Aspects.All.Length+(int)path-1,rank);

        static string Lookup(Genome g,Trait part,int row,int rank)
        {
            if(part==Trait.SpiritTails && row==Aspects.All.Length+(int)AspectBranch.Lightning-1 && rank<Catalogue.MaxRank)
                return rank switch {
                    1=>"The brushes narrow",2=>"Dark strands draw out",3=>"Copper seams form",4=>"The tips catch sparks",
                    _=>"Draw the tails into fine live wires."
                };
            if(part==Trait.ForkedTail && row>=0 && row<forkHints.Length)
                return forkHints[row][Mathf.Clamp(rank,0,Catalogue.MaxRank)];
            int group=Material(part);
            if(group<0 || row<0 || row>=entries[group].Length)return null;
            if(rank==Catalogue.MaxRank)
            {
                int type=part switch {
                    Trait.Tail=>0,Trait.TaperTail=>1,Trait.SpadeTail=>2,
                    Trait.SpiritTails=>3,Trait.PlumeTail=>4,Trait.SilkenTail=>5,
                    Trait.TuftTail=>6,Trait.CrescentTail=>g[Branch.FlukeTail]>0?9:7,
                    _=>8
                };
                int n=Aspects.All.Length;
                int index=row<n?3*row:3*((row-n)/2)+1+(row-n)%2;
                var labels=AspectHints.Variant(g,part) switch {
                    Branch.SpikedTail=>ArmedLabels[0],
                    Branch.ElongatedTail=>sailLabels[0],
                    Branch.ClubTail=>ArmedLabels[1],
                    Branch.SpearTail=>ArmedLabels[2],
                    Branch.PaddleTail=>sailLabels[1],
                    Branch.Stinger=>SentinelLabels[0],
                    Branch.Rattle=>SentinelLabels[1],
                    Branch.EyeFan=>eyeFanLabels,
                    _=>silhouettes[type]
                };
                return labels[index];
            }
            var text=entries[group][row];
            return text[Mathf.Clamp(rank,0,text.Length-1)];
        }

        // Rank zero previews the design. The two flexible lobes keep their
        // individual curl settings as the web changes profile and stiffness.
        static readonly string[][] forkHints={
            new[]{"Twin rising flames","Gold kindles at the fork","Heat ripples up the ribs",
                "The edges split into tongues","Scarlet tips curl over gold","Twin flames whip in the current"},
            new[]{"Chiselled flukes","The margins pale","The tips hold their angle",
                "Short planes catch the light","Ice sharpens the margins","Two ice blades cut a steady arc"},
            new[]{"Cupped leaves","A green blush","Fine veins cross each lobe",
                "The blades begin to cup","Leaf edges spread","Broad leaves open in a slow pulse"},
            new[]{"Rolling crests","Violet along the fork","The tips begin to sway",
                "A ripple crosses each lobe","Deep folds billow","Two wave crests roll out of step"},
            new[]{"Curves of silver light","The rims turn silver","The web thins",
                "Each tip arcs inward","The middle brightens","Two thin crescents sway in silence"},
            new[]{"Radiating gold","Gold gathers at the edges","The tips unfurl",
                "Fine rays fill the folds","The margins spread","Twin fans flare in golden pulses"},

            new[]{"Rising plumes","Crimson along the curl","The tips rise",
                "The web splits into tongues","Light races up each shaft","Tall plumes surge up in waves"},
            new[]{"Black volcanic glass","Dark seams form","The margins thicken",
                "Basalt crusts over the web","Molten channels pulse","A heavy cleft buckles with heat"},
            new[]{"Upright ice pillars","Blue deepens at the fork","The tips turn upward",
                "A cold ridge forms","Glass spurs lock in place","Tall prisms hold a rigid fork"},
            new[]{"Drifting scallops","Milk white tips","The edges soften",
                "Rounded lobes emerge","The two banks undulate","Pale scallops drift above the fork"},
            new[]{"A pair of petal fans","Rose tips open","Warm veins deepen",
                "The web rounds into petals","Each cup fills with light","Rosy petals turn outward together"},
            new[]{"A hooked thorn hedge","The ribs darken","Green fades into bark",
                "Thorns break the margins","The outer spurs bend back","Thorny branches snap inward"},
            new[]{"Rolling coils","A teal wash","The sails swell",
                "Tight curves gather","Each tip rolls inward","Two deep billows turn on the fork"},
            new[]{"Split bolts","Pale veins flash","The web narrows",
                "Corners crease the lobes","Bent points flare outward","Jagged forks lash in short bursts"},
            new[]{"Flowing ribbons","Luminous margins","A trail of dust",
                "Pale ribbons stream out","The web dissolves into light","A curtain of light drifts behind"},
            new[]{"Grasping hooks","Violet outlines the tips","The web darkens",
                "Long hooks curl inward","The inner edges draw close","Two dark claws close and release"},
            new[]{"Soft golden fans","Rose along the tips","Warm streaks gather",
                "The fans round out","The ribs lift slowly","Broad fans open into sunrise"},
            new[]{"Copper sails with fine tips","Copper warms the ribs","The fork lifts higher",
                "Bright threads cross the web","Luminous rims curl back","Starlight flows through twin sails"}
        };

        static readonly string[][] sailLabels={
            // Elongated
            new[]{
                "Heat races up a rising whip","Three long flames surge upward","Heavy crust rolls over a low arch",
                "Frost stiffens the narrow spine","Blue plates brace a rising lance","Soft banks drift over a slow fold",
                "A frond curls back on itself","Blossoms bow under their weight","Thorns tighten around the bend",
                "A double wave whips the air","A twisting crest rolls outwards","A fine zigzag lashes sideways",
                "A silver arc floats up and over","A pale wake follows a loose weave","A long hook coils inward slowly",
                "A gold sail rises from the curve","A high arch banks in the light","Lower rays stream into a dive"
            },
            // Paddle
            new[]{
                "A hot keel flicks upward","Two crests lift the cutting edge","A broad slab swings from the hip",
                "The deep ice blade turns as one","Rigid chevrons tilt on the stroke","Twin drifts rock in a slow wave",
                "A curved leaf turns on its side","Rounded petals cup the stroke","Three spurs catch on the return",
                "Offset fins send a wave aft","A cupped blade rolls and scoops","Staggered points snap sideways",
                "A deep silver belly glides low","Light flows over two soft bends","A hooked blade draws inward",
                "A high scalloped sail tilts open","A round blade turns to the light","Lower fins dip on the return"
            }
        };

        // One row per anatomy. Each triple is the parent and its two paths.
        static readonly string[][] silhouettes={
            // Tail
            new[]{
                "Flames rise through the brush","Tall split tongues flick upward","A heavy crust of overlapping embers",
                "Ice sweeps back in flat layers","Steep blue facets lock together","Rounded layers drift in a low bank",
                "Leaves wrap the arched brush","An open flower cups the bend","Thorns rake back over the wood",
                "Two currents peel apart","Rolling folds crest in a wave","A fork lashes out of the bend",
                "An open loop folds back on itself","Silk loops stream through each other","A dark hook closes in slowly",
                "Gold vanes radiate from the arch","Broad rays fan up together","Fine rays fall behind the brush"
            },
            // TaperTail
            new[]{
                "A hot whip flicks upright","Flames race up a high arc","Basalt settles into a low curve",
                "Close scales form an icy lance","Blue plates rise in steps","Soft banks weigh the point down",
                "A leafy fiddlehead coils inward","Petals turn out along the curve","Thorns catch on a tightening coil",
                "Two crests chase down the whip","A high rolling wave twists over","Sharp folds snap through the bend",
                "Twin threads trail a low wave","A ribbon splits on the upswing","Dark tips reach and curl inward",
                "One golden sail follows the arch","The sail rises in a broad arc","A low crest falls into a long point"
            },
            // SpadeTail
            new[]{
                "A forked blade flares upward","A tall barbed edge sweeps up","Basalt forms a blunt cleaver",
                "A cold diamond holds steady","A deep chisel banks slowly","Soft lobes round off the point",
                "The blade opens into a leaf","Paired petals turn as one","Hooked barbs line the edge",
                "Offset teeth strike in a quick roll","Two curved lobes bank across a gap","A double edge snaps sideways",
                "One long edge curves into a sickle","A waving edge rides the bend","A deep hook draws inward",
                "Scalloped edges flare together","A broad rosette lifts in an arc","The blade falls into a long curve"
            },
            // SpiritTails
            new[]{
                "Flame brushes curl upright","Two long arcs sweep skyward","Heavy curls bunch shoulder to shoulder",
                "An open spray of rigid points","Facets lock into a high crown","Soft tips hang in a low canopy",
                "Leaves cup around a hollow","Petals fall around an open center","Woody coils reach to either side",
                "The brushes sweep to one side","A rolling wave breaks overhead","Gold sparks trail on fine strands",
                "Outer tails cradle the open center","Ribbons rise and fall in waves","Tendrils reach down and curl",
                "Rays spread in a low starburst","A broad fan opens from the center","Golden tails tumble in long arcs"
            },
            // PlumeTail
            new[]{
                "Forked streamers flick apart","Long flames lift above the train","Dense curls hang in embers",
                "Thin ice points flare apart","Angled facets climb in steps","Soft white plumes droop together",
                "Broad leaves overlap in a train","Petals arch above falling layers","Thorny branches twist apart",
                "Swept tips turn with the gust","A wave curls under the train","Forked shafts snap apart",
                "Silver curves cradle a gap","Light weaves through open arches","Dark threads reach and curl",
                "Long gold points flare outward","Vanes lift into a broad fan","Slim arcs cascade behind the body"
            },
            // SilkenTail
            new[]{
                "Locks billow back like flame","A crest of fire curls upward","A dense coil hangs low",
                "Long ice needles fall straight","A single icy fold holds its point","Soft banks overlap and drift",
                "Leafy locks curl under","A cascade of petals opens","Woody strands braid together",
                "Split locks frame an open loop","Gusts roll through broad folds","The whole fall snaps into a zigzag",
                "A smooth sheet frays into silk","Two ribbons cross in a wave","Loose tendrils grasp at the tips",
                "A bright arch falls in layers","The fall spreads into a fan","Long gold streaks sweep down"
            },
            // TuftTail
            new[]{
                "A flare flicks from a low bend","A forked torch springs upright","A heavy knot swings low",
                "A pointed tuft of splintered ice","Facets fuse into one blade","A soft ball of layered snow",
                "A bud lifts on a curling stem","Petals open around a living center","A thorny knot hooks back",
                "A tight spiral turns at the tip","A wave rolls out of the tuft","The tuft lashes in sharp angles",
                "A soft tassel streams down","Long locks ripple past the bend","Tendrils wind into a grasping knot",
                "Broad rays open across the tip","A bright spray lifts together","Fine streaks trail behind the arc"
            },
            // CrescentTail
            new[]{
                "Barbed fins sweep apart","Thin lobes curl into flame","Stepped edges form a blunt fan",
                "Broad ice blades hold their angles","A deep fork splits the ice","A soft rim closes the gap",
                "Two leafy lobes cup the water","Broad petals fan across the gap","The fork cuts into thin barbs",
                "One lobe rides high above a hook","The upper lobe crests like a wave","Serrated lobes twist apart",
                "Two narrow sickles cradle a gap","Ribbons roll along an open fork","Jagged blades hook inward",
                "A broad golden arc fills the fork","Light spreads across a high sail","A slim ray cuts beyond the fan"
            },
            // FanTail
            new[]{
                "Deep cuts split a rolling flame","Long tongues ripple outward","A fringe of basalt plates opens",
                "Pleats rise to sharp corners","Ice splits into long facets","Round pleats drift together",
                "Three leaves cup the water","Petal folds flutter in a fan","Thorns split a woody web",
                "Two lobes twist out of line","A long lower wave curls away","Deep slashes split the rays",
                "Two silver points sweep apart","Soft waves roll to the tips","A dark fan reaches into hooks",
                "A round fan opens in scallops","Broad folds rise in a bright disc","A long outer ray streams behind"
            },
            // FlukeTail
            new[]{
                "Flames sweep back from both lobes","Paired flames rise on the stroke","Ember plates line the trailing edge",
                "Broad ice flukes beat together","Deep slots split the ice","Twin drifts ripple on each lobe",
                "Leaf lobes cup on the downstroke","Petals open along the back edge","Barbs rake the edge of each fluke",
                "Uneven crests follow the stroke","Waves roll out along the span","Ragged edges snap on the return",
                "Thin curved blades skim the water","Silk rolls across the trailing edge","The fork closes into hooks",
                "The whole span opens in scallops","Broad folds rise from the center","Inner points dive on the stroke"
            }
        };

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
