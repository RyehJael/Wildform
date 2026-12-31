using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wildform
{
    // Index zero is the preview before a choice is made. The remaining
    // entries describe the same five steps in cards, tooltips and notices.
    static class AspectHints
    {
        internal static Branch? Variant(Genome g,Trait part)
        {
            foreach(var option in Branches.For(part))
                if(g[option.Id]>0)return option.Id;
            return null;
        }

        static readonly Dictionary<Aspect,string[]> antlers=new()
        {
            [Aspect.Fire]=new[]{"Kindle the grain of dark, rising tines.",
                "The tips glow warm","Embers trace the grain","Tines sweep upward",
                "The ridges char","White heat fills the cores"},
            [Aspect.Frost]=new[]{"Carve pale, sharp tines from deep blue ice.",
                "Silver coats the tips","Edges take on a bevel","Points grow long and fine",
                "Blue deepens beneath the ice","Rime gathers at the edges"},
            [Aspect.Bloom]=new[]{"Bend the beams into living boughs.",
                "Sap traces fine veins","Green shoots emerge","The beams bow gently",
                "The tips blush pink","New growth fringes the edges"},
            [Aspect.Storm]=new[]{"Sweep the tines back and charge their ridges.",
                "A charge lights the grain","Wind sweeps the tines back","Indigo grooves deepen",
                "Light streaks along the beams","Electric veins branch out"},
            [Aspect.Moon]=new[]{"Curl silver tines around pools of indigo.",
                "Tips turn pearly white","Tines curve inward","Silver ribs rise",
                "Indigo fills the hollows","Light traces the edges"},
            [Aspect.Sun]=new[]{"Draw liquid gold along the antler ridges.",
                "Ochre warms the beams","Gold coats the ribs","Light pools in the curves",
                "Golden tips reach higher","The ridges shimmer"}
        };

        static readonly Dictionary<AspectBranch,string[]> antlerPaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"Swept plumes of golden fire",
                "Tines flare upward","Edges sharpen into blades","Barbs curl back",
                "Fiery plumes split","Gold streaks through the fire"},
            [AspectBranch.Caldera]=new[]{"Molten seams in dark basalt",
                "Ridges grow heavy","Basalt plates form","Cracks open in the plates",
                "Crags branch from the beam","Lava fills the seams"},
            [AspectBranch.Glacier]=new[]{"Faceted blades of blue ice",
                "Ice facets widen","Tines form angular blades","Fractures cross the ice",
                "Facets split apart","Prism edges split the light"},
            [AspectBranch.Snowfall]=new[]{"Soft rims of frost lace",
                "Rims turn velvety","Tips bow downward","A fine comb of ice grows",
                "Frost weaves into lace","The frost mantle sparkles"},
            [AspectBranch.Orchard]=new[]{"Arches of leaf and petal",
                "Boughs arch outward","Leaf blades unfold","Tips turn rosy pink",
                "Petals open in layers","Ivory petals glow from within"},
            [AspectBranch.Briar]=new[]{"Hooked thorns with glowing sap",
                "Tips curl into hooks","Bark darkens","Side spurs emerge",
                "Thorns interlock","Sap glows lime green"},
            [AspectBranch.Tempest]=new[]{"Twisting, windswept hooks",
                "Hooks sweep back","Grooves twist along the beam","Tips coil into curls",
                "Parallel spurs rise","Teal ripples cross the ridges"},
            [AspectBranch.Lightning]=new[]{"Forked tines alive with charge",
                "Tines bend at sharp angles","Fine fractures appear","The ridges zigzag",
                "The tips fork","Charge races up the tines"},
            [AspectBranch.Aurora]=new[]{"Rippling bands of polar light",
                "A green sheen appears","The curves ripple","Fine threads trail behind",
                "Ribbons overlap","Teal shifts to violet"},
            [AspectBranch.Eclipse]=new[]{"Ivory arcs over dark hollows",
                "The hollows darken","Edges turn ivory","Tips hook inward",
                "Arcs curve toward each other","Thin ivory edges glow"},
            [AspectBranch.Daybreak]=new[]{"Tall fluted blades of gold",
                "Tines sweep skyward","Long and short tines alternate","Flutes sharpen",
                "Ridges split in two","Edges burn white gold"},
            [AspectBranch.Starfall]=new[]{"Cascades of liquid gold",
                "Gold runs down the beams","Fine strands draw together","Heavy drops gather",
                "Gold trickles from the tines","Gold falls in cascades"}
        };

        static readonly Dictionary<Aspect,string[]> manes=new()
        {
            [Aspect.Fire]=new[]{"Lift the mane in curling tongues of fire.",
                "Tips glow like embers","Heat traces each strand","Locks curl upward",
                "Flames split and flicker","Fire ripples from dark roots"},
            [Aspect.Frost]=new[]{"Cold air falls from silvered hair.",
                "Tips sharpen to silver","A chill gathers in the ends","Mist slips between the locks",
                "Vapor rolls off the edges","Cold air spills down in waves"},
            [Aspect.Bloom]=new[]{"Grow a mane of living green vines.",
                "Green tips curl open","Runners wrap around locks","Leaves open along the vines",
                "Fresh shoots wind together","Leafy vines weave through"},
            [Aspect.Storm]=new[]{"Sweep charged locks back in rolling waves.",
                "Indigo tips sweep back","Fine arcs trace the hair","Locks crest like waves",
                "Wisps ride the gusts","Charge surges through the mane"},
            [Aspect.Moon]=new[]{"Float the mane in folds of pearly silk.",
                "Pale tips lift","Silver threads glimmer","Locks swell into soft folds",
                "Thin veils drift apart","Silk shimmers like pearl"},
            [Aspect.Sun]=new[]{"Fan the mane into rays of burnished gold.",
                "Tips taper to amber","Gold lines each strand","Locks spread into rays",
                "Fine rays fill the gaps","Light sweeps across the gold"}
        };

        static readonly Dictionary<AspectBranch,string[]> manePaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"Weightless plumes of fire",
                "Tips sweep up in gold","Fine shafts glow","Locks open into plumes",
                "Barbs lift and flutter","Fiery pinions stream behind"},
            [AspectBranch.Caldera]=new[]{"Molten seams in black glass",
                "Locks shorten and darken","Hairline cracks glow","Heavy plates overlap",
                "Glass splits along the seams","Lava pulses under obsidian"},
            [AspectBranch.Glacier]=new[]{"A mantle of blue crystal",
                "An icy shell joins the locks","The frozen folds deepen","Edges catch the light",
                "Blue facets split the light","Long ridges form one crystal"},
            [AspectBranch.Snowfall]=new[]{"A fringe of powdered silk",
                "Tips soften to pearl","Frost dusts the strands","Locks turn to velvet",
                "Feathery fringes drift","Powder shimmers in the folds"},
            [AspectBranch.Orchard]=new[]{"Pink blossoms on living vines",
                "Tips blush pink","Buds swell along the vines","The first petals unfurl",
                "Blossoms open in layers","Pink blooms nest in the hair"},
            [AspectBranch.Briar]=new[]{"Wild thorns and knotted wood",
                "Stems harden into bark","Dark roots twist together","Thorns pierce the bark",
                "Sharp hooks spread outward","Barbed boughs intertwine"},
            [AspectBranch.Tempest]=new[]{"Open curls of rushing air",
                "Teal tips turn inward","Pale streams trace the wind","Locks roll into eddies",
                "Wisps twist through the curls","Teal spirals unfurl"},
            [AspectBranch.Lightning]=new[]{"Jagged forks of violet light",
                "Tips kink sharply","Blue filaments flash","Locks bend in zigzags",
                "Violet tips fork","Charge races down each fork"},
            [AspectBranch.Aurora]=new[]{"A rippling wake of polar light",
                "A single ribbon streams back","Three ribbons intertwine","Bright threads edge the waves",
                "Wisps weave through the folds","Glints drift in a violet wake"},
            [AspectBranch.Eclipse]=new[]{"Darkness with a violet edge",
                "Shadows hang in strands","Violet traces the edges","Dark tendrils reach down",
                "Tips curl inward slowly","Tendrils grasp and release"},
            [AspectBranch.Daybreak]=new[]{"Rose gold through fine hair",
                "Rose tips catch the light","Fine threads of gold appear","Warm bands cross the curls",
                "Bright strands drift free","Light ripples along the hair"},
            [AspectBranch.Starfall]=new[]{"Honeyed streams of gold",
                "Heavy tips bow down","Amber threads trickle","Locks flow into liquid gold",
                "Drops gather at the ends","Gold drips from the fringe"}
        };

        static readonly Dictionary<Aspect,string[]> wings=new()
        {
            [Aspect.Fire]=new[]{"Fire spreads from the wing tips",
                "Edges warm to red","Ember bands spread","Flames split the rim",
                "Heat climbs the wing","Fire ripples from the roots"},
            [Aspect.Frost]=new[]{"Rime along a sharpened edge",
                "Tips turn silver","Frost traces the edges","Ridges catch blue light",
                "The fringe grows teeth","Ice spreads to the shoulder"},
            [Aspect.Bloom]=new[]{"An unfurling canopy of leaves",
                "New green at the edge","Leaf veins spread","Tips curl into shoots",
                "Leafy folds overlap","A canopy opens in flight"},
            [Aspect.Storm]=new[]{"Violet currents along the span",
                "Tips bruise violet","Silver currents gather","The edge breaks into forks",
                "Charged ridges spread","Light surges across the wing"},
            [Aspect.Moon]=new[]{"Pearl sheen on a soft curve",
                "Pearl catches the edge","Pale bands spread","The outer curve lengthens",
                "Silvery folds shimmer","Light rolls over the span"},
            [Aspect.Sun]=new[]{"A fan of golden ridges",
                "Amber tips appear","Gold follows the grain","Long points emerge",
                "Golden bands widen","The tips fan into rays"}
        };

        static readonly Dictionary<AspectBranch,string[]> featherPaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"Scarlet pinions folded like flame",
                "The fan warms to red","Gold follows each shaft","The vanes roll upwards",
                "Flame crests sweep back","The whole fan flares"},
            [AspectBranch.Caldera]=new[]{"Molten seams between dark plates",
                "Feathers deepen to rust","Dark edges gather","Vanes harden into plates",
                "Fire glows between folds","Hot seams cross black glass"},
            [AspectBranch.Glacier]=new[]{"Broad overlapping prisms",
                "The barbs gather","Blue deepens at the shaft","Crystal planes overlap",
                "The bevels catch light","Ice plates cover the wing"},
            [AspectBranch.Snowfall]=new[]{"Branching flights of frost",
                "Frost traces each quill","Fine barbs emerge","The vanes narrow",
                "Crystal branches fork","A fan of frost lace opens"},
            [AspectBranch.Orchard]=new[]{"A fan of cupped petals",
                "Blush creeps over green","Cream rims the folds","Pink runs down each vane",
                "Shoulder petals open","Rose petals overlap"},
            [AspectBranch.Briar]=new[]{"Woody feathers with hooked edges",
                "The green darkens","Shafts harden","Sawtooth edges emerge",
                "The vanes curve into hooks","Barbed folds cover the fan"},
            [AspectBranch.Tempest]=new[]{"Long curved wind vanes",
                "The fringe sweeps back","Teal bands form","Creases deepen",
                "Primaries bend in waves","The wing curls into a gust"},
            [AspectBranch.Lightning]=new[]{"Forked shafts of violet light",
                "Tips sharpen","The grain brightens","A fork forms in each vane",
                "Angular folds spread","The shafts flash in sequence"},
            [AspectBranch.Aurora]=new[]{"Rolling curtains of color",
                "Pearl tips shift to blue","Silken vanes widen","Green crosses violet",
                "The folds ripple","Color washes over the fan"},
            [AspectBranch.Eclipse]=new[]{"Living wings of shadow",
                "Lavender dims","Dark folds taper","Violet rims each vane",
                "Shadow curls outward","The whole fan writhes"},
            [AspectBranch.Daybreak]=new[]{"Rising bands of rose gold",
                "Amber turns peach","Rose spreads at the root","Gold follows the curves",
                "Long vanes fan out","Warm bands cross the wing"},
            [AspectBranch.Starfall]=new[]{"Liquid gold in weighted vanes",
                "Amber deepens","Outer feathers bow","Gold pools in each vane",
                "The curves grow heavier","Golden streaks travel out"}
        };

        static readonly Dictionary<AspectBranch,string[]> membranePaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"Flame shaped between the fingers",
                "Scarlet fills the bays","Warm folds rise","The web draws to points",
                "Gold gathers in the folds","The wing opens like fire"},
            [AspectBranch.Caldera]=new[]{"Obsidian split by molten seams",
                "Dark patches form","The skin hardens","The folds turn to glass",
                "Seams burn through","Lava lines connect the bays"},
            [AspectBranch.Glacier]=new[]{"Fluted ice between the fingers",
                "Pale ridges form","The folds grow deeper","Sharp planes rise",
                "Blue ice gathers","A crystal sail unfolds"},
            [AspectBranch.Snowfall]=new[]{"Soft drifts of frosted silk",
                "Blue fades to lilac","Hard corners round off","The web gathers in folds",
                "White ripples spread","The sail falls in soft layers"},
            [AspectBranch.Orchard]=new[]{"Broad petals cupped by the ribs",
                "Leaf edges soften","Warm cream spreads","The bays turn pink",
                "Petal folds open","Rose cups meet at the wrist"},
            [AspectBranch.Briar]=new[]{"Thorny folds in woody skin",
                "Ribs darken","Wood grain emerges","The folds twist",
                "Hooked ridges rise","Bark follows every finger"},
            [AspectBranch.Tempest]=new[]{"Wind carved folds in deep teal",
                "A curve forms in the web","Blue green spreads","Ridges sweep back",
                "The fingers bend","Wind rolls through the sail"},
            [AspectBranch.Lightning]=new[]{"Charged seams across the skin",
                "Veins brighten","Violet pools in folds","New forks form",
                "The ridges turn jagged","Current crosses the bays"},
            [AspectBranch.Aurora]=new[]{"A curtain of polar light",
                "Blue follows the folds","Teal spreads through pearl","The skin ripples",
                "Violet bands bend","Light rolls across the web"},
            [AspectBranch.Eclipse]=new[]{"Violet edged shadow folds",
                "The web dims","Folds turn indigo","Dark fingers lengthen",
                "The ridges curl","Darkness ripples in the bays"},
            [AspectBranch.Daybreak]=new[]{"Warm rays within the skin",
                "Peach rims the edge","Ridges fan outward","Rose gathers at the wrist",
                "Gold streaks the web","Dawn spreads across the sail"},
            [AspectBranch.Starfall]=new[]{"Gold streams inside the wing",
                "Amber fills the skin","The bays lengthen","Deep channels open",
                "Gold lines the channels","Light flows down the folds"}
        };

        static readonly Dictionary<Aspect,string[]> crescentWings=new()
        {
            [Aspect.Fire]=new[]{"Swept tongues of flame",
                "The rim glows red","Flames lick the edge","Every other flame grows long",
                "The tips sweep back","Fire trails along the curve"},
            [Aspect.Frost]=new[]{"A saw edge of blue icicles",
                "Silver rims the web","Ice teeth appear","The teeth taper to points",
                "Blue deepens in the cuts","Icicles line the arc"},
            [Aspect.Bloom]=new[]{"Broad leaves with pointed tips",
                "Green spreads along the rim","Small lobes unfold","The leaves spread wide",
                "Leaf tips sharpen","A leafy canopy unfurls"},
            [Aspect.Storm]=new[]{"Two rolling waves of violet",
                "Violet washes the web","The rim begins to roll","Two crests rise",
                "The trough deepens","Silver rides both waves"},
            [Aspect.Moon]=new[]{"A long silver sickle",
                "Pearl lights the edge","The curve draws inward","A smooth hollow opens",
                "The hook lengthens","Silver traces the sickle"},
            [Aspect.Sun]=new[]{"A fan of golden spears",
                "Amber warms the web","Golden ridges rise","The ridges form points",
                "The points stretch out","Even rays span the arc"}
        };

        static readonly Dictionary<AspectBranch,string[]> crescentPaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"A fan of long fire pinions",
                "Scarlet streaks the rim","Flames spread into vanes","Cuts divide the vanes",
                "Each pinion tapers","Long gold tips fan out"},
            [AspectBranch.Caldera]=new[]{"Split ledges of black basalt",
                "Dark crust forms","The flames flatten","Broad ledges emerge",
                "Deep cracks split the rim","Lava glows between slabs"},
            [AspectBranch.Glacier]=new[]{"Three blue crystal spires",
                "Ice teeth grow together","Three spires take shape","Stepped shoulders rise",
                "One peak rises higher","Light catches the facets"},
            [AspectBranch.Snowfall]=new[]{"Drifts edged in snow lace",
                "Ice tips turn lilac","Sharp teeth soften","Rounded drifts gather",
                "Fine flutes line the rim","White lace trims the drifts"},
            [AspectBranch.Orchard]=new[]{"Paired cherry blossom petals",
                "Leaves blush pink","The lobes round out","Petals open in pairs",
                "Each petal tip splits","Pink scallops rim the arc"},
            [AspectBranch.Briar]=new[]{"Long thorns that curl back",
                "Leaf veins turn woody","Cuts narrow the lobes","Thorns stretch out",
                "Sharp tips hook back","Deep clefts divide the barbs"},
            [AspectBranch.Tempest]=new[]{"Wind curls the waves into breakers",
                "Teal gathers on the crests","Waves grow steeper","The crests sweep back",
                "Their lips curl over","Pale foam rims the breakers"},
            [AspectBranch.Lightning]=new[]{"Gold veins and a zigzag edge",
                "Current gathers on the ribs","The waves turn angular","The rim zigzags in steps",
                "The web turns plum","Forks of gold light the web"},
            [AspectBranch.Aurora]=new[]{"A rippling curtain of light",
                "Teal streaks the silver","The hollow ripples","Folds drape in waves",
                "Ribbons stretch down","Light flows along the folds"},
            [AspectBranch.Eclipse]=new[]{"A dark disk between two arcs",
                "The silver dims","Two hollows open","A round shadow rises",
                "The arcs cut deeper","Violet rims the dark disk"},
            [AspectBranch.Daybreak]=new[]{"A rising sun with a crown of rays",
                "The web turns peach","The long rays shorten","A round crest rises",
                "Short rays crown the crest","A golden half sun rises"},
            [AspectBranch.Starfall]=new[]{"Falling stars on long trails",
                "Amber pools at the tips","The rays trail back","Bright points lengthen",
                "Tips swell into diamonds","Gold stars trail the wing"}
        };

        static readonly Dictionary<AspectBranch,string[]> lobePaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"Fiery cells that fan outwards",
                "Scarlet enters the cells","Curves rise from the veins","Gold gathers in the folds",
                "Lobes sweep upwards","Fire spreads across the fan"},
            [AspectBranch.Caldera]=new[]{"Hot veins beneath volcanic glass",
                "Amber outlines form","Scales darken","Black cells take shape",
                "Hot seams branch","Fire traces the whole lobe"},
            [AspectBranch.Glacier]=new[]{"Chiseled panes of blue ice",
                "Rims sharpen","Blue gathers at the veins","Crystal planes appear",
                "The lobes narrow","Facets catch the light"},
            [AspectBranch.Snowfall]=new[]{"Pearl scales on rounded folds",
                "Lilac edges soften","The lobes round off","Pale ripples form",
                "Fine scales brighten","White folds drift together"},
            [AspectBranch.Orchard]=new[]{"Flowering scales on curved lobes",
                "A blush appears","Green cradles the pink","Petal cups deepen",
                "Warm centers brighten","Rosy cells bloom together"},
            [AspectBranch.Briar]=new[]{"Serrated lobes with woody veins",
                "Leaf edges toughen","The veins darken","Sharp folds emerge",
                "Hooks spread along the rim","The lobes bristle with thorns"},
            [AspectBranch.Tempest]=new[]{"A sweeping fan of wind",
                "Teal enters the scales","Veins bend with the wind","The folds arc back",
                "The lobes stretch","Wind sweeps through the fan"},
            [AspectBranch.Lightning]=new[]{"A branching electrical charge",
                "Pale seams brighten","Violet gathers","Veins divide into forks",
                "Cells turn angular","The vein network flashes"},
            [AspectBranch.Aurora]=new[]{"Silken lobes with polar color",
                "Pearl shifts to blue","The lobes flow together","Green shimmers in the folds",
                "Violet bands ripple","Waves of light cross the fan"},
            [AspectBranch.Eclipse]=new[]{"Living shadow between the veins",
                "Pearl darkens","The cells turn violet","Dark folds reach out",
                "Pale edges curl","Shadow winds through the fan"},
            [AspectBranch.Daybreak]=new[]{"Rose gold within every cell",
                "Amber edges lighten","Pink fills the cells","Warm lines radiate",
                "Gold follows the veins","Dawn crosses the scales"},
            [AspectBranch.Starfall]=new[]{"Falling light within amber cells",
                "Amber deepens","The lobes bow","Gold gathers in the cells",
                "Light streaks the curves","Gold flows between the veins"}
        };

        static string PartHint<T>(Trait part,T choice,int rank,Dictionary<T,string[]> tines,Dictionary<T,string[]> hair,Dictionary<T,string[]> flight)
        {
            var stages=part switch {
                Trait.Antlers=>tines,
                Trait.Mane or Trait.FlowMane=>hair,
                Trait.Wings or Trait.BatWings or Trait.MothWings=>flight,
                _=>null
            };
            return stages!=null && stages.TryGetValue(choice,out var hints)
                ? hints[Mathf.Clamp(rank,0,hints.Length-1)] : null;
        }

        // Mouths and feet share a carved surface. Their stage descriptions
        // follow that surface instead of promising separate floating props.
        static readonly Dictionary<Aspect,string[]> carved=new()
        {
            [Aspect.Fire]=new[]{"Curve the edges into tongues of fire.","Amber edges glow","Red fills the folds","Heat ripples form","Flames curl inward","Gold flares along the ridges"},
            [Aspect.Frost]=new[]{"Cut facets of blue ice.","Frost rims the edges","Blue gathers in the cuts","Planes flatten","Ridges sharpen","Icy facets catch the light"},
            [Aspect.Bloom]=new[]{"Fold the surface into overlapping leaves.","Green veins appear","The edges spread","Soft lobes form","Leaves cup inward","Lime tips frame deep green folds"},
            [Aspect.Storm]=new[]{"Carve ripples of charged air.","Violet edges form","Dark bands deepen","Ripples gather","Folds bend sharply","Pale crests cross the ridges"},
            [Aspect.Moon]=new[]{"Shape a silver crescent.","A lilac sheen forms","The edges narrow","Hollows deepen","The rim curves","Silver arcs frame the shadows"},
            [Aspect.Sun]=new[]{"Flute the surface into rays of gold.","Amber spreads","Golden ridges form","The edges flare","Fine channels deepen","Gold shines along every ridge"}
        };

        static readonly Dictionary<AspectBranch,string[]> carvedPaths=new()
        {
            [AspectBranch.Phoenix]=new[]{"Sweep scarlet folds into golden tips.","Scarlet spreads","Gold lines appear","The edges turn up","Ridges lengthen","Red and gold ripple together"},
            [AspectBranch.Caldera]=new[]{"Split volcanic glass with molten seams.","Deep red sets in","Black facets form","Fine cracks glow","The folds thicken","Lava traces the cuts"},
            [AspectBranch.Glacier]=new[]{"Sharpen deep blue ridges.","Blue darkens","Ice planes widen","Pale seams form","The edges taper","Turquoise facets meet at a point"},
            [AspectBranch.Snowfall]=new[]{"Round the ice into snowy folds.","Lilac gathers","White edges soften","The ridges round off","Fine stars glint","Pearl folds gleam in the light"},
            [AspectBranch.Orchard]=new[]{"Shape rosy petals around pale centers.","Pink spreads","The rims soften","Petals curve","Pale centers open","Blossoms pattern the folds"},
            [AspectBranch.Briar]=new[]{"Cut hooked ridges into dark wood.","Brown veins form","Green lines curl","The edges narrow","Barbs sharpen","Vines wind between the hooks"},
            [AspectBranch.Tempest]=new[]{"Sweep blue folds into rolling waves.","Teal pools in the folds","The edges roll","White bands appear","Ridges lean back","Pale currents sweep across blue"},
            [AspectBranch.Lightning]=new[]{"Set forked seams into violet ridges.","Purple deepens","The folds kink","Bright seams open","The edges sharpen","Current flashes through the seams"},
            [AspectBranch.Aurora]=new[]{"Ripple with bands of polar light.","Pearl spreads","The edges undulate","Green shimmers","Lilac bands roll","Polar colors flow together"},
            [AspectBranch.Eclipse]=new[]{"Carve violet arcs into shadow.","Violet gathers","Dark hollows form","The edges draw in","The rims turn black","Violet rings glow in shadow"},
            [AspectBranch.Daybreak]=new[]{"Fan rose and gold into sunlight.","Rose spreads","Amber fills the cuts","Warm ridges open","The edges lift","Dawn streaks the folds"},
            [AspectBranch.Starfall]=new[]{"Etch golden trails into dark folds.","The edges darken","Amber lines form","Points of light appear","Fine channels deepen","Stars glint between gold streaks"}
        };

        public static string Stage(Genome g,Trait part,Aspect aspect,int rank)=>
            SkinHints.Stage(part,aspect,AspectBranch.None,rank)??
            BarbelHints.Stage(g,part,aspect,AspectBranch.None,rank)??
            (Catalogue.Get(part).Slot is Slot.Mouth or Slot.Feet && carved.TryGetValue(aspect,out var cut)?cut[Mathf.Clamp(rank,0,5)]:null)??
            EarHints.Stage(g,part,aspect,AspectBranch.None,rank)??
            SideHints.Stage(g,part,aspect,AspectBranch.None,rank)??
            BackHints.Stage(g,part,aspect,AspectBranch.None,rank)??
            ShellHints.Stage(g,part,aspect,AspectBranch.None,rank)??CrownHints.Stage(g,part,aspect,AspectBranch.None,rank)??
            TailHints.Stage(g,part,aspect,rank)??
            PartHint(part,aspect,rank,antlers,manes,
                part==Trait.BatWings && g[Branch.CrescentWings]>0?crescentWings:wings)??Aspects.Stage(aspect,rank);

        public static string Stage(Genome g,Trait part,AspectBranchInfo path,int rank)=>
            SkinHints.Stage(part,path.Parent,path.Id,rank)??
            BarbelHints.Stage(g,part,path.Parent,path.Id,rank)??
            (Catalogue.Get(part).Slot is Slot.Mouth or Slot.Feet && carvedPaths.TryGetValue(path.Id,out var cut)?cut[Mathf.Clamp(rank,0,5)]:null)??
            EarHints.Stage(g,part,path.Parent,path.Id,rank)??
            SideHints.Stage(g,part,path.Parent,path.Id,rank)??
            BackHints.Stage(g,part,path.Parent,path.Id,rank)??
            ShellHints.Stage(g,part,path.Parent,path.Id,rank)??CrownHints.Stage(g,part,path.Parent,path.Id,rank)??
            TailHints.Stage(g,part,path.Id,rank)??
            PartHint(part,path.Id,rank,antlerPaths,manePaths,part switch {
                Trait.BatWings when g[Branch.CrescentWings]>0=>crescentPaths,
                Trait.BatWings=>membranePaths,Trait.MothWings=>lobePaths,_=>featherPaths
            })??path.Stage(rank);
    }

    public sealed partial class WildformGame
    {
        // Store the target by trait, not by list index. Adding a different
        // part, loading a save or restoring an undo step can reorder the list.
        public Trait? AspectTarget { get; private set; }
        public bool InTargets { get; private set; }
        public int TargetIndex { get; private set; }
        public readonly List<Trait> Targets=new();
        Trait? replayTarget;
        static int AspectRow(Aspect aspect)=>Mathf.Max(0,System.Array.IndexOf(Aspects.All,aspect));

        public bool PathsOpen=>OnAspects && AspectTarget.HasValue && Displayed.AspectRank(Selected)==AspectBranches.UnlockRank;
        public bool OnAspectPath=>PathsOpen && Row>=Aspects.All.Length;
        public Aspect FocusedAspect=>OnAspectPath?Displayed.AspectOf(Selected):Aspects.All[Row];
        public AspectBranchInfo[] AspectPaths=>AspectBranches.For(Displayed.AspectOf(Selected));
        public int AspectRows=>Aspects.All.Length+(PathsOpen?AspectPaths.Length:0);

        static int EffectRow(Genome g,Trait part)
        {
            var path=g.AspectBranchOf(part);
            if(path==AspectBranch.None)return AspectRow(g.AspectOf(part));
            return Aspects.All.Length+System.Array.IndexOf(AspectBranches.For(g.AspectOf(part)),AspectBranches.Get(path));
        }

        void RefreshTargets(Genome g)
        {
            Targets.Clear();
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
                if(g.Has(part) && Aspects.Supports(part))Targets.Add(part);
            int index=AspectTarget.HasValue?Targets.IndexOf(AspectTarget.Value):-1;
            TargetIndex=Mathf.Max(0,index);
            if(index>=0)
            {
                if(OnAspects && Row>=AspectRows)Row=EffectRow(g,Selected);
                return;
            }
            AspectTarget=Targets.Count==0?null:Targets[0];
            if(!OnAspects)return;
            InTargets=false;
            Row=AspectTarget.HasValue?EffectRow(g,Selected):0;
        }

        void FocusAspect(Trait? part)
        {
            InShape=false;
            Page=AspectPage;
            int index=part.HasValue?Targets.IndexOf(part.Value):-1;
            InTargets=index<0 && Targets.Count>1;
            TargetIndex=Mathf.Max(0,index);
            AspectTarget=Targets.Count==0?null:Targets[TargetIndex];
            Row=AspectTarget.HasValue?EffectRow(Displayed,Selected):0;
            if(AspectTarget.HasValue && !InTargets)glade?.Reveal(Selected);
            if(RecipePart!=AspectTarget)RecipePart=null;
            repeatAt=float.PositiveInfinity;
        }

        void EditAspectPart()
        {
            if(!OnAspects)return;
            InTargets=false;
            var part=AspectTarget;
            if(!part.HasValue)
            {
                // Offer a concrete first part without modifying the design.
                foreach(var group in Catalogue.Groups)
                {
                    foreach(var candidate in group)
                        if(Aspects.Supports(candidate)) { part=candidate;break; }
                    if(part.HasValue)break;
                }
            }
            Page=part.HasValue?Catalogue.PageOf(part.Value):0;
            Row=part.HasValue?Catalogue.RowOf(part.Value):0;
            EditShape();
            if(part.HasValue)glade?.Reveal(part.Value);
        }

        void RankAspect(int row,int delta)
        {
            if(!AspectTarget.HasValue || InTargets || row<0 || row>=AspectRows)return;
            Row=row;
            var g=History.Current;
            var part=Selected;
            if(OnAspectPath)
            {
                var option=AspectPaths[row-Aspects.All.Length];
                var edit=new DesignStep(part,option.Id,delta);
                if(!edit.CanApply(g))return;
                var updated=edit.Apply(g);
                Change(updated);
                glade?.Reveal(part);
                Tell(updated.AspectBranchRank(part)>0?option.Name+"   ·   "+AspectHints.Stage(updated,part,option,updated.AspectBranchRank(part)):
                    option.Parent+"   ·   Choose a path");
                return;
            }
            var aspect=Aspects.All[row];
            var other=g.AspectOf(part);
            int rank=aspect==other?g.AspectRank(part):0;
            if(delta<0 && rank==0)return;
            if(delta>0 && rank==AspectBranches.UnlockRank)
            {
                Row=Mathf.Max(Aspects.All.Length,EffectRow(g,part));
                return;
            }
            var next=g.WithAspect(part,aspect,Mathf.Clamp(rank+delta,0,Catalogue.MaxRank));
            if(next==g)return;
            Change(next);
            glade?.Reveal(part);
            if(delta>0 && (part==Trait.Barbels || g.FittedEar(part)!=EarProfile.None || g.FittedFin(part)!=FinProfile.None ||
                part is Trait.Antlers or Trait.Mane or Trait.FlowMane or Trait.Wings or Trait.BatWings or Trait.MothWings))
            {
                int stage=next.AspectRank(part);
                string change=other!=Aspect.None && other!=aspect?aspect+" replaces "+other:aspect.ToString();
                Tell(change+"   ·   "+AspectHints.Stage(next,part,aspect,stage)+
                    (stage==AspectBranches.UnlockRank?"   ·   Two paths unlocked":""));
            }
            else if(next.AspectRank(part)==AspectBranches.UnlockRank)Tell(aspect+"   ·   Two paths unlocked");
            else if(other!=Aspect.None && other!=aspect)Tell(other+" replaced on "+g.Ability(part).Name);
        }

        void ClearAspectBranch()
        {
            var g=History.Current;
            var part=Selected;
            var path=AspectPaths[Row-Aspects.All.Length];
            if(g.AspectBranchOf(part)!=path.Id)return;
            Change(g.WithAspectBranch(part,path.Id,0));
            glade?.Reveal(part);
            Tell(path.Name+" removed   ·   "+path.Parent+" stays at stage 5");
        }

        void ClearAspect()
        {
            var g=History.Current;
            var part=Selected;
            var aspect=g.AspectOf(part);
            if(aspect==Aspect.None)return;
            Row=AspectRow(aspect);
            Change(g.WithAspect(part,aspect,0));
            glade?.Reveal(part);
            Tell(aspect+" removed from "+g.Ability(part).Name);
        }

        void AspectControls(Keyboard k,Vector2Int nav,bool confirm)
        {
            if(Targets.Count==0)
            {
                if(confirm)Act(Command.EditPart);
                return;
            }
            if(InTargets)
            {
                if(nav!=Vector2Int.zero)
                {
                    int next=Wrap(TargetIndex+nav.x,Targets.Count);
                    if(nav.y!=0)
                    {
                        int line=TargetIndex/2;
                        do
                        {
                            line=Wrap(line+nav.y,(Targets.Count+1)/2);
                            next=2*line+TargetIndex%2;
                        } while(next>=Targets.Count);
                    }
                    Act(Command.FocusTarget,next);
                }
                else if(confirm)Act(Command.OpenAspects,(int)Targets[TargetIndex]);
                return;
            }
            if(Press(k?.leftBracketKey))Act(Command.CycleTarget,-1);
            else if(Press(k?.rightBracketKey))Act(Command.CycleTarget,1);
            else if(nav.y!=0)Act(Command.Select,Wrap(Row+nav.y,AspectRows));
            else if(nav.x>0||Press(k?.equalsKey)||Press(k?.numpadPlusKey))Act(Command.Add,Row);
            else if(nav.x<0||Press(k?.minusKey)||Press(k?.numpadMinusKey))Act(Command.Subtract,Row);
            else if(confirm)
            {
                bool active=OnAspectPath?Displayed.AspectBranchOf(Selected)==AspectPaths[Row-Aspects.All.Length].Id:
                    Displayed.AspectOf(Selected)==FocusedAspect;
                Act(active?Command.Preview:Command.Add,Row);
            }
        }
    }
}
