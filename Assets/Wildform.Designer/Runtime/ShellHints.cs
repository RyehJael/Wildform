namespace Wildform
{
    static class ShellHints
    {
        // The last three entries describe the mature plain, thorn and
        // plated anatomy. Ranks one through four share the same landmarks.
        static readonly string[][] growth={
            new[]{"Turn the shell into banks of living fire.",
                "The flanks glow like embers","Flames curl back","Each row splits into tongues","Ember tips dance in waves",
                "Flames roll from spine to flank","Tall fire spines flicker in rows","Glowing scales lap over one another"},
            new[]{"Sweep the flames back into two great fans.",
                "The banks lean back","Outer flames flare wide","The fans part along the spine","Gold traces the flowing edges",
                "Two high fans sweep back","Long flame spears stream behind","Gilt vanes open in overlapping ranks"},
            new[]{"Open a crater and spill lava down its slopes.",
                "A hot vent opens","A basalt rim rises","Lava divides into streams","The crater walls steepen",
                "Lava pours over a broken rim","Basalt teeth divide the lava","Lava cascades over rock shelves"},
            new[]{"Freeze the shields into banks of ice.",
                "The flanks turn to ice","Facets catch the light","The ice spreads sideways","A ridge rises above the mantle",
                "Blue ice spreads into fans","Rime climbs a spiny ridge","Beveled ice plates overlap"},
            new[]{"Heave the ice into a glacial peak.",
                "The ice fractures","Columns rise along the spine","Blue chasms deepen","Pale light climbs the cliffs",
                "A glacier breaks into crags","Narrow summits spear upward","Ice shelves stack into a massif"},
            new[]{"Fold snowdrifts over the frozen edges.",
                "Powder gathers","Drifts bank over the edges","Icicles form beneath","Wind lifts the rolling lips",
                "Snow curls above blue ice","Hanging ice fringes the points","Snow banks over each shelf"},
            new[]{"Turn the shell into a canopy of leaves.",
                "Leaves fold around the flanks","Veins brighten in the leaves","New whorls lift the center","The leafy skirt opens wide",
                "A lush rosette enfolds the back","Aloe spears rise around the center","Broad fans form a leafy canopy"},
            new[]{"Open a brilliant flower above the leaves.",
                "A bud lifts from the leaves","The first petals part","A second ring opens wide","Golden stamens emerge",
                "A great flower sways on the leaves","A lily flares above pointed leaves","A many-layered peony opens"},
            new[]{"Wind the leaves into a woody thorn cage.",
                "The stalks darken","Woody shoots twist upward","Thorn tips crook inward","Branches arch over the leaves",
                "Hooked briars cage the heart","Tall barbs form a thorn thicket","Ribs interlock above the leaves"},
            new[]{"Bend the shell into a windblown crest.",
                "Violet folds sweep back","The keels lean together","A gust fans out the vanes","Vanes rise into a wave",
                "A ridge bends into the gale","Long sickles strain in the wind","Violet fans overlap in waves"},
            new[]{"Turn the vanes into circling storm clouds.",
                "The vanes fold down","Low clouds gather along the rim","Cloud banks spiral inward","Light ripples around a calm eye",
                "Rounded clouds roll over the dome","Low peaks break through the clouds","Clouds roll in overlapping tiers"},
            new[]{"Split the vanes into jagged conductors.",
                "Pale seams flicker","The vanes split","Sharp elbows form","Charges jump along the edges",
                "Split fins flash in bursts","Branching spikes discharge","Serrated banks light in sequence"},
            new[]{"Roll the shields into pearly scrolls.",
                "Pearl folds around the flanks","The edges lift","Silver lips curl under","Coils build over the back",
                "Pearl rolls into open spirals","Fine hooked spires turn inward","Layered scrolls catch the light"},
            new[]{"Draw curtains of color from the curls.",
                "Nacre softens","Mint edges unfurl","Light pours through the folds","Pastel waves travel backward",
                "Silvery curtains billow","Veils ripple along high points","Translucent folds overlap"},
            new[]{"Uncoil grasping strands of darkness.",
                "The grooves go black","Purple tips unwind","Dark ribbons curve inward","Violet edges draw together",
                "Long tendrils grasp at the air","Dark claws curl into hooks","Heavy coils fold around the shell"},
            new[]{"Raise a fluted vault of burnished gold.",
                "The flanks turn to gold","Bronze ridges emerge","The keels sharpen","Light travels up the ribs",
                "Golden arches form a vault","Gilt spires stand over bronze","Bronze shields rise in rows"},
            new[]{"Fan the golden ribs into a blazing sunrise.",
                "The ribs begin to part","Warm light climbs the edges","Wide fans lift","Coral folds open to gold",
                "The vault opens into a fan","Bright lances sweep outward","Banks of golden fins flare wide"},
            new[]{"Draw the keels back into trails of amber.",
                "Amber pools in the ribs","Tips taper behind the shell","Quills stretch backward","Bright streaks race to the tips",
                "Amber streamers sweep astern","Fine gilt quills trail behind","Broad flights of warm gold"}
        };

        public static string Stage(Genome g,Trait part,Aspect family,AspectBranch path,int rank)
        {
            if(part!=Trait.Shell || family==Aspect.None)return null;
            int column=path==AspectBranch.None?0:1+((int)path-1)%2;
            var row=growth[3*((int)family-1)+column];
            int style=g[Branch.ThornShell]>0?1:g[Branch.ScuteShell]>0?2:0;
            return row[rank>=5?5+style:rank];
        }
    }
}
