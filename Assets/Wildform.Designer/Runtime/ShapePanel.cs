using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class DesignerHud
    {
        static string FitHint(Genome g,Trait part,Trait[] group)
        {
            if(g.Has(part))return null;
            if(g.Conflict(part) is Trait old)return "Replaces "+Catalogue.Get(old).Name;
            var page=Catalogue.Get(part).Slot;
            if(page is Slot.Crown or Slot.Sides or Slot.Back or Slot.Mouth)
                foreach(var other in group)
                    if(g.Has(other))return "Fits alongside "+Catalogue.Get(other).Name;
            return null;
        }

        void PartsPanel(float x,float w)
        {
            var g=game.Displayed;
            var group=Catalogue.Groups[game.Page];
            int lines=(group.Length+1)/2;
            float cx=x+w*.5f,width=(w-52)/2,step=473f/lines;
            for(int i=0;i<group.Length;i++)
            {
                int row=game.PaletteRow(i);
                var part=group[row];
                bool fitted=g.Has(part),focus=game.Row==row;
                float col=i%2;
                if(i==group.Length-1 && i%2==0)col=.5f;
                var card=Box(x+22+col*(width+8),214+step*(i/2),width,step-7);
                string name=Catalogue.Get(part).Name;
                string tip=FitHint(g,part,group);
                bool over=Target(card,Command.Fit,row,tip);
                var color=focus?Gold:over?Ivory:fitted?Mint:Hex(0x385d50);
                Frame(card,focus?Hex(0x245346):over?Hex(0x1d473e):fitted?Hex(0x18443c):Hex(0x123633),
                    color,11,focus?1.8f:1.1f);
                float y=card.center.y-11,size=Min(card.height-31,103);
                Paint(Center(card.center.x,y,size*1.7f,size*1.2f),Pen.Aura,Alpha(fitted?Mint:Gold,.18f));
                Illustration(part,card.center.x,y,size);
                if(fitted)Glyph(Mark.Check,card.xMax-17,card.y+16,17,Mint);
                if(g.AspectOf(part)!=Aspect.None)AspectBadge(g,part,card.x+19,card.y+18);
                if(game.Page==0 && part is Trait.Length or Trait.Bulk)
                    TextAt(Box(card.x+9,card.y+4,62,23),"Add-on",12,Smoke);
                TextAt(Box(card.x+8,card.yMax-31,width-16,28),g.Path(part)?.Upgrade.Name??name,lines==5?16:18,
                    focus?Gold:fitted?Mint:Ivory,TextAnchor.MiddleCenter,fit:true);
            }

            bool browsing=Hot.Command==Command.Fit && Hot.Area.yMax<690 && (uint)Hot.Id<group.Length;
            var selected=browsing?group[Hot.Id]:game.Selected;
            string label=Catalogue.Get(selected).Name;
            string summary;
            if(game.RecipePart==selected)
            {
                var next=g.NextStep(game.Recipe.Genome,selected);
                summary=game.Recipe.Name+"   ·   "+(next.HasValue?game.StepHint(next.Value):"Part matched");
            }
            else if(FitHint(g,selected,group) is string hint)
                summary=hint;
            else if(selected is Trait.Length or Trait.Bulk)
                summary="Use alone or combine with a body plan";
            else
            {
                int n=Modifiers.For(selected).Count,styles=Branches.For(selected).Length;
                summary=n>0?n+(n==1?" adjustment":" adjustments"):"Visual stage";
                if(styles>0)summary+="    ·    "+styles+(styles==1?" style":" styles");
                if(Aspects.Supports(selected))summary+="    ·    Aspects";
            }
            TextAt(Box(x+24,690,w-48,40),label,24,Ivory,TextAnchor.MiddleCenter,true,fit:true);
            TextAt(Box(x+24,727,w-48,27),summary,16,game.RecipePart==selected?Mint:Pale,TextAnchor.MiddleCenter,fit:true);
            Button(Box(x+25,767,123,52),Command.Recipe,game.Pad?"Recipes":"Recipes   I",16);
            Button(Box(x+157,767,w-182,52),Command.Fit,(game.Pad?"A    ":"")+
                (g.Has(selected)?"Edit part":g.Conflict(selected).HasValue?"Replace part":"Fit part"),19,true,game.Row);
            Centered(Center(cx,843,w-40,30),game.Pad?"D-pad    Choose part     ·     A    Fit or edit":
                "W A S D    Choose part     ·     Enter    Fit or edit",14,Smoke);
        }

        void ShapePanel(float x,float w)
        {
            var g=game.Displayed;
            var part=game.Selected;
            var settings=game.Settings;
            float left=x+22,width=w-44,cx=x+w*.5f;
            Tool(Center(left+21,243,42,42),Command.Back,Mark.Back,"All "+Catalogue.Pages[game.Page]+" parts");
            Paint(Center(left+89,243,91,74),Pen.Aura,Alpha(Gold,.22f));
            Illustration(part,left+89,243,64);
            var style=g.Path(part);
            TextAt(Box(left+134,210,width-141,39),Catalogue.Get(part).Name,25,Ivory,TextAnchor.MiddleLeft,true,fit:true);
            string caption=style==null?StageHint(part):style.Upgrade.Name+"  ·  "+g[style.Id];
            TextAt(Box(left+135,244,width-142,27),caption,15,Mint,fit:true);

            bool aspects=Aspects.Supports(part);
            float half=aspects && game.CanSpecialize?(width-8)*.5f:width;
            if(game.CanSpecialize)
            {
                string key=game.Pad?"Y":"T";
                Button(Box(left,284,half,44),Command.Paths,"Styles   "+key,16,false,game.Row);
            }
            if(aspects)
            {
                var a=g.AspectOf(part);
                var r=Box(left+width-half,284,half,44);
                bool hover=Target(r,Command.OpenAspects,(int)part,"Edit this part’s aspect");
                var tint=a==Aspect.None?Mint:AspectColor(a);
                Frame(r,hover?Hex(0x285548):Hex(0x153d36),hover?Ivory:tint);
                float icon=r.center.x-(game.Pad?60:50);
                if(a==Aspect.None)Glyph(Mark.Star,icon,306,21,tint);
                else if(AspectBranches.Get(g.AspectBranchOf(part)) is AspectBranchInfo path)
                    PathIcon(part,path,icon,306,38);
                else AspectIcon(a,icon,306,30);
                Centered(Center(r.center.x+17,306,half-39,40),a==Aspect.None?game.Pad?"Aspects   RT+A":"Aspects   V":
                    AspectLabel(g,part),16,tint);
            }
            if(!aspects && !game.CanSpecialize)
                TextAt(Box(left,284,width,44),g.Ability(part).Description,16,Pale,TextAnchor.MiddleCenter,fit:true);

            SettingRow(Box(left,343,width,71),settings.Count);
            bool modified=false;
            for(int i=0;i<settings.Count;i++)
                if(g.HasChanges(settings[i].Id))modified=true;
            if(settings.Count>0)
            {
                TextAt(Box(left+4,420,131,38),"Details",19,Gold,TextAnchor.MiddleLeft,true);
                Line(left+92,441,width-96,Hex(0x587059));
                int n=settings.Count;
                float spacing=Min(84,265f/n);
                for(int i=0;i<n;i++)
                    SettingRow(Box(left,461+i*spacing,width,Min(66,spacing-6)),i);
            }
            else
            {
                Paint(Center(cx,554,302,221),Pen.Aura,Alpha(Gold,.18f));
                Illustration(part,cx,547,168);
                TextAt(Center(cx,666,width,45),g.Ability(part).Skill,23,Ivory,TextAnchor.MiddleCenter,true,fit:true);
            }

            string guide=game.Pad?"D-pad   Choose / adjust     ·     RS click   Reset":
                "W / S   Choose     ·     A / D   Adjust     ·     Hold to repeat";
            if(game.RecipePart==part)
            {
                var next=g.NextStep(game.Recipe.Genome,part);
                guide=game.Recipe.Name+"   ·   "+(next.HasValue?game.StepHint(next.Value):"Part matched");
            }
            TextAt(Box(left,727,width,36),guide,14,game.RecipePart==part?Mint:Smoke,TextAnchor.MiddleCenter,fit:true);
            float third=(width-16)/3;
            Button(Box(left,773,third-13,50),Command.Remove,"Remove",16);
            Button(Box(left+third-5,773,third+6,50),Command.ResetShape,
                game.Page>=Catalogue.PageOf(Trait.Fur)?"Reset look":"Reset shape",16,false,0,modified);
            Button(Box(left+2*third+9,773,third+7,50),Command.Preview,game.Pad?"A   Preview":"Preview",17,true,game.Row);
            Centered(Center(cx,844,w-48,29),game.Pad?"B   All parts     ·     LT + Y   Remove":
                "Esc   All parts     ·     Backspace   Reset one",14,Smoke);
        }

        // Keep the effect of the main stage visible while a player is
        // comparing details. This also works without pointer hover.
        string StageHint(Trait part)=>part switch {
            Trait.Length=>"Define the ribcage, waist and hips",
            Trait.Bulk=>"Build up the chest and shoulders",
            Trait.Lithe=>"Tuck the waist and fill out the hips",
            Trait.Upright=>"Lift and broaden the shoulders",
            Trait.Segmented=>"Shape each joint and body segment",
            Trait.Sinuous=>"Deepen the curves along the spine",
            Trait.Streamlined or Trait.Mantled=>"Taper the body behind the shoulders",
            Trait.DiscBody or Trait.PuffBody=>"Round out the flanks and belly",
            Trait.WedgeHead=>"Flare the cheeks and narrow the nose",
            Trait.DomedHead=>"Raise the dome above the eyes",
            Trait.RidgedHead=>"Define the ridges above the brow",
            Trait.FineHead=>"Sculpt a finer bridge and jaw",
            Trait.BroadHead=>"Widen the cheeks and deepen the jaw",
            Trait.DiamondHead=>"Widen the temples and flatten the brow",
            Trait.ArchNeck=>"Raise the crest along the neck",
            Trait.HeavyNeck=>"Build up the throat and nape",
            Trait.ManyEyes=>"Grow more pairs around the face",
            Trait.FacetEyes=>"Develop the facets of each eye",
            Trait.RoundEars or Trait.FanEars=>"Sculpt lobes and shade the rims",
            Trait.Snout or Trait.ButtonSnout=>"Shape the nose and grow whiskers",
            Trait.ForkedTongue=>"Extend the fork and curl the tips",
            Trait.Maw=>"Open a deeper, wider mouth",
            Trait.Tentacles or Trait.ArmCrown=>"Unfurl more arms and shape the tips",
            Trait.Antlers=>"Thicken the beams and branch the tines",
            Trait.SweptHorns=>"Bow the horns and add growth rings",
            Trait.PlumeCrest=>"Fan out more pairs of plumes",
            Trait.Haunches=>"Build thigh muscle and bend the hocks",
            Trait.Crawler or Trait.Filaments=>"Spread more legs along the body",
            Trait.Barbels=>"Grow cheek fans and fine chin threads",
            Trait.VeiledFins=>"Unfurl the web between curling rays",
            Trait.ForkedTail=>"Lift the stalk and split the flukes",
            Trait.SpiritTails=>"Open a wider fan of tails",
            Trait.TuftTail=>"Sweep the tail and fill out its brush",
            Trait.SilkenTail=>"Grow longer, windblown locks",
            Trait.Mane or Trait.FlowMane=>"Add length, fullness, curl and flow",
            Trait.Wings=>"Layer coverts and flight feathers",
            Trait.BatWings=>"Shape the fingers and membranes",
            Trait.MothWings=>"Fan out the lobes and wing veins",

            Trait.Shell when game.Displayed.Equipped(Slot.Sides).HasValue &&
                (game.Displayed.Equipped(Slot.Legs).HasValue || game.Displayed.Equipped(Slot.Feet).HasValue)=>
                "Raise the dome above the limb sockets",
            Trait.Shell=>game.Displayed[part] switch {
                1=>"A small shield covers the back",
                2=>"Ridged plates spread along the spine",
                3=>"Marginal scutes border the dome",
                4=>"Side bridges wrap around the flanks",
                _=>"A belly shield completes the shell"
            },
            Trait.Sail=>"Raise the crest and sweep its ribs back",
            Trait.Spines or Trait.Quills=>"Thicken the rows and sharpen the tips",
            Trait.Fur=>"Thicken the coat and chest ruff",
            Trait.Scales=>"Define rows of overlapping scales",
            Trait.Feathers=>"Build up layers of body feathers",
            Trait.Pebbled=>"Raise the pebbles and deepen the gaps",
            Trait.Sleek=>"Deepen the color and sheen",
            Trait.Hide=>"Deepen the folds in the hide",
            Trait.Chromatophores=>"Bring out patches of shifting color",
            Trait.CrystalSkin=>"Trace bright seams between facets",
            Trait.Stripes=>"Split and taper the stripes",
            Trait.Spots=>"Add rings and smaller spots",
            Trait.Rosettes=>"Break the rings into clusters of spots",
            Trait.Bands=>"Add narrow bands and bright centers",
            Trait.Mask=>"Sweep color back from the eyes",
            Trait.Countershade=>"Trace the edge of the pale underside",
            Trait.Runic=>"Join the glyphs into bands of light",
            Trait.Dusting=>"Turn fine specks into tiny rings",
            Trait.Fire=>"Trace glowing edges around the flames",
            Trait.Frost=>"Grow a web of icy fractures",
            Trait.Bloom=>"Spread leaf veins across the coat",
            Trait.Storm=>"Fork bright streaks along the flanks",
            Trait.Moon=>"Dapple the back with stars",
            Trait.Sun=>"Fan out rays across the coat",
            Trait.Insulation=>"Layer pale swirls along the back",
            Trait.Poison=>"Bring out bright warning rings",
            Trait.Nocturnal=>"Fill a dark coat with stars",
            Trait.Heatproof=>"Open fine seams of molten color",
            Trait.Regrowth=>"Trace new veins across the body",
            Trait.Amphibious=>"Layer ripples of reflected light",
            Trait.Verdant=>"Deepen the leaf-green mottling",
            Trait.Melanism=>"Darken the coat in patches",
            Trait.Amber=>"Warm the coat to a rich gold",
            _=>Catalogue.Get(part).Slot switch {
                Slot.Ears=>"Sculpt the folds, rims and tips",
                Slot.Eyes=>"Shape the eyes and define the rims",
                Slot.Head=>"Shape the brow, cheeks and jaw",
                Slot.Neck=>"Sculpt the crest and throat",
                Slot.Legs=>"Shape the joints and lower legs",
                Slot.Feet=>"Define the toes and their tips",
                Slot.Mouth or Slot.Crown=>"Shape the curves and tips",
                Slot.Tail=>"Extend the sweep and shape the tip",
                Slot.Sides or Slot.Back=>"Shape the silhouette and edges",
                _=>"Develop the shape of this part"
            }
        };

        void SettingRow(Rect r,int index)
        {
            var g=game.Displayed;
            bool stage=index==game.Settings.Count;
            var info=stage?default:game.Settings[index];
            var part=game.Selected;
            int value=stage?g[part]:g[info.Id];
            int min=stage?1:info.Min,max=stage?Catalogue.MaxRank:info.Max;
            int normal=stage?Genome.BaseStage(part):g.Default(info.Id);
            bool available=stage || g.CanAdjust(info.Id);
            bool changed=value!=normal;
            bool focus=game.Setting==index;
            string label=stage?"Base stage":info.LabelFor(part);
            string text=stage?value+" / "+Catalogue.MaxRank:info.Format(value);
            string range=stage?StageHint(part):info.Format(min)+" to "+info.Format(max);
            if(!stage && info.Hint(part) is string hint)range=hint+"   ·   "+range;

            if(!available) { text="2+ pairs";range="Add another pair to adjust spacing"; }
            bool over=Target(r,Command.PickSetting,index,range);
            Frame(r,focus?Hex(0x204c41):over?Hex(0x1d463d):Hex(0x113632),
                focus?Gold:over?Edge:Hex(0x315448),10,focus?1.55f:1);
            float y=r.center.y,edge=r.xMax;
            if(focus)Glyph(Mark.Diamond,r.x,y,11,Gold);
            if(stage)
            {
                TextAt(Box(r.x+15,y-29,r.width-251,34),label,20,Gold,TextAnchor.MiddleLeft,true,fit:true);
                for(int j=0;j<max;j++)
                {
                    float at=r.x+23+j*20;
                    Glyph(Mark.Diamond,at,y+16,14,j<value?Gold:Smoke);
                    if(j>=value)Glyph(Mark.Diamond,at,y+16,9,Ink);
                }
            }
            else TextAt(Box(r.x+15,y-19,r.width-251,38),label,17,focus?Ivory:Pale,fit:true);
            Tool(Center(edge-208,y,40,40),Command.Decrease,Mark.Minus,null,available && value>min,false,index);
            TextAt(Center(edge-145,y,79,37),text,18,!available?Smoke:changed?Mint:Ivory,TextAnchor.MiddleCenter,fit:true);
            Tool(Center(edge-82,y,40,40),Command.Increase,Mark.Plus,null,available && value<max,false,index);
            Tool(Center(edge-30,y,34,34),Command.DefaultSetting,Mark.Reset,
                "Reset to "+(stage?normal.ToString():info.Format(normal)),changed,false,index);
        }
    }
}
