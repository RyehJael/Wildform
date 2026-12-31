namespace Wildform
{
    // Each family is followed by its two paths, in saved ID order.
    // Entry zero is the preview. Entries one to five describe each edit.
    static class SkinHints
    {
        public static string Stage(Trait part,Aspect family,AspectBranch path,int rank)
        {
            if(family==Aspect.None || Catalogue.Get(part).Slot!=Slot.Skin)return null;
            int row=3*((int)family-1)+(path==AspectBranch.None?0:1+((int)path-1)%2);
            var stages=part switch {
                Trait.Fur=>fur,
                Trait.Scales=>scales,
                Trait.Feathers=>feathers,
                Trait.Pebbled=>pebbled,
                Trait.Sleek=>sleek,
                Trait.Hide=>hide,
                Trait.Chromatophores=>chromatophores,
                Trait.CrystalSkin=>crystalSkin,
                _=>null
            };
            return stages?[row][UnityEngine.Mathf.Clamp(rank,0,Catalogue.MaxRank)];
        }

        static readonly string[][] fur={
            new[]{"Draw flames through the guard hairs.","Embers warm the tips","Bright locks gather","Tongues of fire curl up","The tips fork","Flame ripples through the fur"},
            new[]{"Comb the flames into scarlet crests.","Red overtakes orange","The nap sweeps back","Gold tips part","Fine ridges rise","Burning crests fan over the coat"},
            new[]{"Part dark locks along glowing seams.","The roots blacken","Embers sink low","Locks bunch into banks","Hot seams widen","Lava runs through charcoal fur"},

            new[]{"Crimp icy lines into the fur.","Silver tips appear","Frost climbs the hairs","Locks draw to points","Crossed ridges form","Rime bristles along the coat"},
            new[]{"Fuse the icy locks into ridges.","Blue fills the roots","Locks grow stiff","Facets catch the light","Broad ridges rise","Ice sweeps back over the fur"},
            new[]{"Soften the pelt into fernlike frost.","Tips fade to white","Fine hairs bend","Tufts swell outward","Icy fronds spread","Frost drapes the flanks"},

            new[]{"Grow moss over the undercoat.","Green tips appear","Soft tufts gather","The nap rounds out","Locks knit together","Moss cushions cover the coat"},
            new[]{"Open flowers among the moss.","Rose tips appear","Pink seams wind back","Buds swell","Fine rims glint","Blossoms follow the green folds"},
            new[]{"Twist the fur into thorny cords.","Shoots turn woody","Fibres twine","Cords draw tight","Thorns break through","Barbs rise along the braids"},

            new[]{"Crimp the hair into windswept fleece.","Violet touches the fur","Guard hairs lift","Fine locks crimp","Broad waves form","Gusts ripple through the coat"},
            new[]{"Roll the fleece into deep blue curls.","Blue roots darken","Hairs curl sideways","Locks thicken","Pale edges turn","Clouds of fleece roll together"},
            new[]{"Charge the coat with forking arcs.","Lilac fibres glint","Dark tufts bristle","Hairs kink sharply","Bright lines divide","Violet forks flash in the fur"},

            new[]{"Draw fur into long silver silk.","Pale tips glimmer","Fine threads show","Locks smooth out","Pearl bands widen","Silver sweeps through the nap"},
            new[]{"Wash silk with waves of mint light.","Green tips glint","Pale bands sway","Ripples join","Lilac edges gleam","Polar light flows down the coat"},
            new[]{"Curl dark tendrils through the silk.","The roots go black","Long locks dip","Violet rims form","Dark waves coil","Purple light traces every curl"},

            new[]{"Raise a ruff of golden guard hairs.","The tips warm","Bright hairs part","Locks arch up","Gold streaks spread","Rays fan through the fleece"},
            new[]{"Open the locks into rose-gold fans.","Rose shades the roots","Guards spread","Broad tips flare","Bright crests rise","Warm fans overlap the fleece"},
            new[]{"Stream copper through dark fur.","The undercoat dims","Hairs grow sleek","Gold lines appear","Fine trails extend","Copper streaks comb the pelt"},
        };

        static readonly string[][] scales={
            new[]{"Heat the seams of overlapping scales.","Ribs glow","The tips lift","Edges flicker","Warm ridges sharpen","Flame runs along the keels"},
            new[]{"Comb scarlet barbs into each scale.","Red tips glint","The edges ripple","Keels draw back","Fine barbs open","Gold ribs split the scarlet rows"},
            new[]{"Open lava channels in black scales.","Plate centres char","Sides broaden","Hot grooves deepen","Black rims rise","Lava glows between dark banks"},

            new[]{"Cut the scales into icy diamonds.","Edges pale","Ridges harden","Central blades rise","Tips sharpen","Icy diamonds tile the body"},
            new[]{"Raise ridges of turquoise ice.","Deep blue fills the folds","Scales thicken","The keels rise","Rims sink low","Ice ridges lock together"},
            new[]{"Scallop the plates with soft rime.","Tips go white","The scales flatten","Soft lobes open","Snow gathers at the rim","Rime fringes the wide edges"},

            new[]{"Turn overlapping scales into leaves.","Sap marks the ribs","The edges curl","Tips taper","Leaf veins show","Green leaves nest in rows"},
            new[]{"Fold the scales into petal cups.","Deep red fills the folds","Pink edges flare","The tips turn up","Petals part","Rose cups open along each row"},
            new[]{"Grow thorns from the scale ridges.","The bases turn brown","Ridges narrow","Amber points form","The centres rise","Thorns crest the jagged rows"},

            new[]{"Lift one edge of each scale in a gust.","Violet fills the folds","Windward rims rise","Tips lean aside","The margins part","Wind sweeps the plates sideways"},
            new[]{"Roll each plate into a breaking wave.","Blue darkens","The scales bunch","Tips curl over","Rims catch the light","Wave crests roll over the flanks"},
            new[]{"Charge the keels with forked light.","Violet seams form","The keels lift","Bright streaks split","Arcs catch the rim","Light forks across the plates"},

            new[]{"Polish the plates into pearl lenses.","Silver lines appear","The scales swell","The ends broaden","Tips divide","Nacre rims form twin points"},
            new[]{"Unroll ribbons of opal scales.","Edges shade to mint","The keels soften","The plates lengthen","Rims ripple","Light rolls along the ribbons"},
            new[]{"Draw violet points from dark scales.","The cups darken","Centres sink","Purple edges rise","Twin tips sharpen","Deep forks divide black scales"},

            new[]{"Flute the scales into golden shields.","Bronze edges appear","The plates broaden","Ridges lift","Each tip flares","Gold shields overlap"},
            new[]{"Fan the rims into rose-gold rays.","Rose fills the folds","Wide edges lift","The lips ripple","Ray tips spread","Golden fans crest each row"},
            new[]{"Draw gold trails through dark scales.","Bases grow dark","Bright keels lengthen","The plates narrow","Fine points emerge","Gold streaks cross dark scales"},
        };

        static readonly string[][] feathers={
            new[]{"Set the feather shafts alight.","Tips warm","Ribs glow","Barbs ripple","The shafts bend","Flame runs along every quill"},
            new[]{"Unfurl long plumes of living fire.","Quills flush red","Vanes sweep back","Scarlet bands stream","Gold edges flare","Fiery plumes flow in layers"},
            new[]{"Seal the vanes in volcanic glass.","Inner webs char","Tips widen","Edges stiffen","Hot shafts cut grooves","Lava threads the dark vanes"},

            new[]{"Sharpen the plumage into ice blades.","White ribs emerge","The vanes narrow","Icy shafts rise","The tips sharpen","Blue blades overlap"},
            new[]{"Fold each feather into a prism.","Clear blue fills the base","Quills thicken","Wide facets appear","The vanes taper","Facets glint along the quills"},
            new[]{"Grow a mantle of winter plumage.","Edges whiten","Vanes soften","Barbs catch frost","Slate shadows deepen","White plumes layer over blue down"},

            new[]{"Grow leaf veins along the shafts.","Quills turn green","Leaf tips broaden","Margins curl","Veins spread","Leaves overlap in rows"},
            new[]{"Turn leafy vanes into soft petals.","Pink dots the green","Rose tips open","Petals curl up","Outer rims brighten","Rosy folds lift among the leaves"},
            new[]{"Serrate the vanes with woody barbs.","Brown fills the ribs","Edges draw inward","The shafts stiffen","Sharp tips rise","Thorns line the feather edges"},

            new[]{"Sweep the vanes into a crosswind.","Blue shades the base","Outer vanes broaden","Tips lean aside","Wind parts the barbs","Gusts sweep the rows sideways"},
            new[]{"Roll broad feather edges into curls.","Slate blue spreads","Vanes bunch up","Quills bend","Pale margins fold","Cloudlike curls overlap"},
            new[]{"Trace arcs across charged quills.","Ribs shine violet","Shafts darken","Bright lines bend","Fine forks appear","Arcs leap from shaft to rim"},

            new[]{"Cup each vane around a silver hollow.","Pearl tips gleam","Vanes widen","Silver edges rise","Shallow cups form","Nacre rims catch the light"},
            new[]{"Fold pale vanes into polar curtains.","Silver turns mint","Shafts stretch","Edges ripple","Pale bands cross","Silken light folds in waves"},
            new[]{"Bend dark quills into raven hooks.","Black pools at the base","Vanes narrow","Violet outlines grow","Tips droop","Purple hooks curve over black"},

            new[]{"Spread fans of gilded plumage.","Shafts warm","Tips round over","Barbs fan out","Gold rims rise","Fluted fans layer the coat"},
            new[]{"Fold rose and gold into pleats.","Rose warms the base","Rims turn upward","Broad barbs part","Pleats open","Gilded edges flare over rose"},
            new[]{"Draw long trails through dark vanes.","Bronze fades to plum","Quills lengthen","Edges draw close","Fine gold streaks form","Bright flecks trail along quills"},
        };

        static readonly string[][] pebbled={
            new[]{"Heat the seams of a pebbled crust.","Red flecks appear","Knobs swell","The caps char","Heat splits the sides","Molten lines join the pebbles"},
            new[]{"Fan scarlet ridges over warm stone.","Scarlet glints","Caps tilt back","Folds draw long","Golden ribs split","Fire fans across the pebbles"},
            new[]{"Sink small craters into the crust.","The caps darken","The lips widen","Molten centres dip","Lava spills over","Low vents glow between ridges"},

            new[]{"Freeze the pebbles into hexagons.","Cold glints appear","Sides flatten","Rims narrow","The caps facet","Blue ice terraces rise"},
            new[]{"Lift the terraces into icy ledges.","Turquoise appears","Bases draw close","Caps broaden","The tips lean","Ice shelves interlock"},
            new[]{"Settle snow on the rounded stones.","The caps pale","Edges soften","Snow heaps up","Banks drift sideways","White drifts bury the seams"},

            new[]{"Frill the pebbled skin with lichen.","Green spots show","Rims start to flare","Soft lobes rise","Moss spreads sideways","Lichen cushions crowd together"},
            new[]{"Open rose cups among the lichen.","Rose dots the caps","Lobes thicken","Pink rims swell","Gold glints inside","Fruit cups nest in green moss"},
            new[]{"Draw sharp briars out of the moss.","The base turns woody","Caps stretch","Tips taper","Amber points gleam","Thorns crest the woody ridges"},

            new[]{"Roll the pebbles into storm banks.","The skin turns slate","Soft lobes form","Each cap turns","Ridges billow","Blue swells roll over the hide"},
            new[]{"Coil the lobes into rolling waves.","Blue shadows deepen","Banks widen","The rims twist","Centres dip","Pale curls trace stormy hollows"},
            new[]{"Draw bright arcs over pointed caps.","The caps glint","Violet lines kink","The tips narrow","Ridges catch sparks","Arcs flash between the points"},

            new[]{"Polish the knobs into silver drops.","White flecks glint","Caps round out","Pearl pools on top","Drops lean back","Nacre beads catch the light"},
            new[]{"Pull the pearls into opal trails.","Mint washes the beads","Drops stretch","The tips narrow","Pale edges ripple","Opal trails sweep sideways"},
            new[]{"Fold nacre into dark violet hooks.","The centres darken","Sides bulge","Violet rims stand out","Bright ridges bend","Hooks curl around dark hollows"},

            new[]{"Flute the pebbles with gold.","Bronze glints","The bases widen","A step forms","Golden ribs emerge","Amber flutes crest the skin"},
            new[]{"Open amber ridges into low fans.","Pink enters the gold","The rims spread","Caps lower","Wide lobes open","Rose-gold plates fan outward"},
            new[]{"Sweep gold into bright copper wakes.","The bases go dark","Caps lean back","Fine ridges shine","Copper trails extend","Sparks streak from the pebbles"},
        };

        static readonly string[][] sleek={
            new[]{"Run molten currents along the skin.","Amber gathers","Hot lines spread","The channels bend","Red waves lift","Liquid fire divides at each rib"},
            new[]{"Fan currents into scarlet crests.","Crimson fills the folds","The tips stretch","Bright ribbons rise","Edges ripple","Flares sweep back in red waves"},
            new[]{"Roll glass edges around hot pools.","The skin chars","Rims bend","Loops close","Molten centres show","Black glass rims the lava wells"},

            new[]{"Freeze ripples into thin ice ridges.","A cold sheen appears","Creases rise","Blue lines spread","Folds draw sharp","Icy crests skim the flanks"},
            new[]{"Build a glacial keel along each side.","Blue fills the creases","The crests thicken","Long edges rise","The ridges turn","Ice sweeps back in twin keels"},
            new[]{"Weave frost lace over smooth banks.","The folds pale","Ridges soften","Fine lines cross","White banks swell","Icy lace runs over snowdrifts"},

            new[]{"Trace branching vines in the skin.","Green lines appear","The lines curve","Sap brightens","Leaf margins lift","Vines wind along the body"},
            new[]{"Raise rosy blooms along the vines.","Pink fills the channels","Petals widen","Gold hearts glint","Rims curl up","Rosy folds part the green"},
            new[]{"Harden the runners into briars.","The vines turn woody","Stems rise","Amber points show","The tips curve","Thorns hook over winding stems"},

            new[]{"Push ripples sideways in a gust.","Slate lines appear","Edges lift","Currents bend","Ripples cross","Wave crests lean into the wind"},
            new[]{"Roll the crests into breakers.","Blue darkens","Waves curl up","The lips thicken","Tips turn over","Breaking waves sweep the skin"},
            new[]{"Run jagged sparks down the channels.","Charge brightens","Ridges narrow","The channels fork","Sharp bends appear","Gold arcs race through dark folds"},

            new[]{"Spread silver pools over the skin.","Pearl lines appear","Fine rims lift","Curves deepen","The pools join","Silver ripples over soft swells"},
            new[]{"Wash silver pools with green light.","Silver fades to mint","Long folds rise","Pale ribbons curve","Light fills the edges","Soft green ribbons cross the skin"},
            new[]{"Trace dark coils with violet silk.","The skin dims","Shadows draw out","Thin lines wind","Dark strands twist","Violet traces the curling folds"},

            new[]{"Stream molten gold down the flanks.","Copper glints","Bright lines rise","The ridges narrow","Light pools at the rim","Golden folds sweep back"},
            new[]{"Flare the crests into bright fans.","Rose lines appear","The crests widen","Tips turn up","Edges flare","Rose-gold waves fan outward"},
            new[]{"Stretch the gold into comet trails.","The skin dims","Gold lines sharpen","Fine crests rise","Bright beads gather","Gold flickers along copper wakes"},
        };

        static readonly string[][] hide={
            new[]{"Split the hide along molten folds.","Folds warm","Red creases spread","The hide buckles","Seams split open","Magma glows in deep cracks"},
            new[]{"Lift burning ridges from the folds.","The ridges redden","The seams draw thin","Folds sweep upward","Gold edges glint","Flames comb the heavy folds"},
            new[]{"Crack dark basalt over molten seams.","The hide chars","Slabs push up","Edges buckle","Lava wells up","Broken basalt glows from below"},

            new[]{"Freeze thick creases into blue ledges.","Frost lines appear","The hide stiffens","Blue ridges emerge","The folds harden","Icy steps wrap around the hide"},
            new[]{"Stack the ridges into ice cliffs.","Blue shadows deepen","Narrow ridges gather","Edges rise","Faces separate","Glacial walls armor the hide"},
            new[]{"Pile soft drifts on frozen folds.","White lines form","The folds broaden","Snow gathers","Banks slide sideways","Drifts soften the ridges"},

            new[]{"Wrap the hide in interwoven roots.","Bark traces the spine","Fine roots cross","Roots wind downward","Amber sap glints","Roots braid around the body"},
            new[]{"Grow flowers between the roots.","Rose buds appear","Four petals lift","Pink cups widen","Gold hearts show","Blossoms spread over the bark"},
            new[]{"Hook thorns around braided roots.","Twigs emerge","Twin thorns sprout","Hooks curve back","A third thorn rises","Bramble hooks guard the roots"},

            new[]{"Bend the heavy folds into gusts.","Violet edges show","The folds lift","Ridges lean","Deep creases twist","Wind rolls over the hide"},
            new[]{"Bank storm clouds along the folds.","Blue seams deepen","Banks thicken","Ridges swell","The rims roll inward","Broad curls roll over the hide"},
            new[]{"Fracture the folds with violet arcs.","Lines glimmer","The seams kink","Ridges darken","Edges split","Light forks along sharp seams"},

            new[]{"Round thick folds into silver bows.","The hide pales","Ridges round out","The sides draw back","Pearl fills each crease","Silver arches overlap"},
            new[]{"Draw broad veils over silver folds.","Edges turn mint","Bands lengthen","The folds swell","Pale lines ripple","Waves of light sweep the hide"},
            new[]{"Twist the folds into dark cords.","Ink fills the grooves","Dark edges lengthen","Folds turn","Violet seams weave","Heavy shadows coil together"},

            new[]{"Build golden armor from thick folds.","Copper lines appear","The ridges rise","The hide thickens","Gold fills the edges","Warm plates overlap"},
            new[]{"Fan the folds into rosy ridges.","Rose shades the base","The sides part","Wide folds open","Edges rise and glow","Rose-gold fans layer the hide"},
            new[]{"Draw long streaks over dark armor.","The folds darken","Amber seams appear","Ridges narrow","Bright tracks curve","Copper wakes flare in the folds"},
        };

        static readonly string[][] chromatophores={
            new[]{"Run heat through the pigment cells.","Amber dots flare","Cells stretch","Bright ribs lift","The channels split","Flame trails sweep over the skin"},
            new[]{"Fan scarlet through the currents.","Red fills the rims","The ridges narrow","Hot folds rise","New tongues part","Gold ripples over scarlet folds"},
            new[]{"Split hot cells along dark faults.","Cell centres char","Rims thicken","Cracks open","Lava runs through","Fiery seams divide dark cells"},

            new[]{"Freeze the cells in milky bands.","Pale bands form","Rims pucker","Cold ridges rise","Wedges separate","Ice stripes cross the pigment"},
            new[]{"Raise clear blue ledges.","Blue deepens","Cells draw thin","A sharp step forms","Ridges build up","Blue ledges fold over the skin"},
            new[]{"Trace icy lace across the pores.","White rims glint","Ripples begin","Fine lines fan out","The lips scallop","Frost lace joins the pale cells"},

            new[]{"Grow leaf veins beneath the skin.","Green pores glow","Cells widen","Leaf veins spread","The tips fold","Bright sap traces green leaves"},
            new[]{"Open living petals in pigment pools.","Cells flush pink","Broad lobes appear","Pink folds spread","Petals lift","Rosy blooms fill green channels"},
            new[]{"Raise teeth along the green canals.","Sap darkens","The pores narrow","Small teeth emerge","Rims grow jagged","Amber barbs crest the ridges"},

            new[]{"Twist the cells into violet eddies.","Violet pools form","The lips lift","Pigment swirls","The centres turn","Small eddies merge across skin"},
            new[]{"Widen the spirals of blue pigment.","Pools turn blue","The lips expand","Ridges curl in","The centres deepen","Pale crests spiral inward"},
            new[]{"Run branching arcs through the cells.","Corners glow","Ridges kink","The channels fork","A bright seam splits","Violet arcs light up the folds"},

            new[]{"Weave thin pearl bands into the skin.","Pearl pools form","Edges rise","Bright bands emerge","Rims fold outward","Pale ripples cross the skin"},
            new[]{"Draw soft veils of shifting colour.","Mint glints","Edges trail back","Thin folds lift","The crests sway","Mint washes through lilac veils"},
            new[]{"Roll dark pigment into violet whorls.","Ink spreads","Centres sink","Rims gather","Violet edges turn","Dark spirals tighten at the rim"},

            new[]{"Flute the cells into pools of gold.","Golden points appear","Rims stretch","Amber ribs emerge","Light fills the folds","Fluted cells gleam like amber"},
            new[]{"Open ripples of rose and gold.","Pink bands gather","Rims spread","Lobes lift","Bright lines ripple","Warm folds fan across the skin"},
            new[]{"Stream gold from the dark pores.","The cells dim","Gold lines emerge","Pores stretch back","Fine wakes part","Copper trails meet in the dark"},
        };

        static readonly string[][] crystalSkin={
            new[]{"Kindle molten cores inside geodes.","Red glints appear","Crystal walls rise","Hot cores swell","Seams catch fire","Molten veins cross the facets"},
            new[]{"Fan fiery facets through the stone.","Scarlet wells up","Faces tilt back","The seams widen","Ridges part","Gold fans flare in red crystal"},
            new[]{"Hollow basalt around molten centres.","A black shell forms","The middle sinks","Dark lips rise","Heat splits the rims","Lava spills between basins"},

            new[]{"Raise sharp peaks of frozen quartz.","Blue faces gleam","Crystal ridges grow","A fault cuts across","Ice tips sharpen","Icy peaks catch the light"},
            new[]{"Join the peaks into walls of ice.","Deep blue floods the rock","Spires broaden","Ice fills the gaps","Long ridges rise","Glacial shelves knit together"},
            new[]{"Trace pale frost across the faults.","The ice pales","Peaks flatten","White lines cross","Cold rims glint","Rime fills the split crystal"},

            new[]{"Wind green seams through quartz.","The clefts turn green","Stone ridges part","Veins wind through","Leaf facets lift","Green veins join crystal leaves"},
            new[]{"Open rose quartz into mineral blooms.","Pink fills the clefts","Petal faces widen","Rosy ridges lift","Pale hearts glow","Quartz rosettes open"},
            new[]{"Sharpen crystal leaves into thorns.","Dark seams spread","Points turn amber","Blades narrow","Thorns lift higher","Quartz thorns guard each cleft"},

            new[]{"Charge twin peaks of smoky quartz.","Purple enters the stone","Twin ridges form","Facets lean forward","Charge gathers","Split quartz glows with static"},
            new[]{"Roll the twin ridges into waves.","Deep blue fills the gaps","Facets turn","Crests broaden","Pale rims lift","A swell runs through the rock"},
            new[]{"Fork light through the crystal seams.","Violet lines flare","The tips divide","Bright cracks deepen","Rims meet in sparks","Charge crosses the crystal mesh"},

            new[]{"Line hollow geodes with milky opal.","Silver glows inside","Cups open","Twin ridges emerge","Pale rims glint","Opal rims encircle deep hollows"},
            new[]{"Align bands of light in the opal.","The stone turns mint","Rims stretch","Thin faces rise","Twin beams align","Mint light gleams in sheets"},
            new[]{"Carve paired fangs in dark geodes.","Opal dims","The hollow sinks","Purple edges show","Teeth turn inward","Crystal fangs crowd the rim"},

            new[]{"Tile the skin with honey gems.","Amber glints","Low faces widen","Crystal walls rise","Tops flatten","Amber facets lock together"},
            new[]{"Open rays through the sunstone.","Rose warms the gems","Rims separate","Crystals swell","Bright facets fan out","Rays cross the golden faces"},
            new[]{"Draw the gems into copper splinters.","The stone darkens","Faces sweep back","The tips sharpen","Copper streaks emerge","Gold shards glint in dark stone"},
        };
    }
}
