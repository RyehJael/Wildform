using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class DesignerHud
    {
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
                string tip=g.Conflict(part) is Trait old?"Replaces "+Catalogue.Get(old).Name:null;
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
            else if(g.Conflict(selected) is Trait other)
                summary="Replaces "+Catalogue.Get(other).Name;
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
            string caption=style==null?"Base form":style.Upgrade.Name+"  ·  "+g[style.Id];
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
                else AspectIcon(a,icon,306,30);
                Centered(Center(r.center.x+17,306,half-39,40),a==Aspect.None?game.Pad?"Aspects   RT+A":"Aspects   V":
                    a+"  "+g.AspectRank(part),16,tint);
            }
            if(!aspects && !game.CanSpecialize)
                TextAt(Box(left,284,width,44),g.Ability(part).Description,16,Pale,TextAnchor.MiddleCenter,fit:true);

            bool modified=false;
            for(int i=0;i<settings.Count;i++)
                if(g.HasChanges(settings[i].Id))modified=true;
            if(settings.Count>0)
            {
                bool more=settings.Count>game.SettingsPerPage;
                string title=game.FirstSetting>0?"Details":game.Page>=Catalogue.PageOf(Trait.Fur)?"Appearance":"Shape";
                TextAt(Box(left+4,341,176,37),title,21,Gold,TextAnchor.MiddleLeft,true);
                if(more)Button(Box(left+width-111,341,111,36),Command.More,game.FirstSetting==0?"More":"Basic",15);
                int n=Min(game.SettingsPerPage,settings.Count-game.FirstSetting);
                float spacing=Min(82,258f/n);
                float start=387+(258-n*spacing)*.5f;
                for(int i=0;i<n;i++)
                    SettingRow(Box(left,start+i*spacing,width,Min(62,spacing-6)),game.FirstSetting+i);
            }
            else
            {
                Paint(Center(cx,477,302,247),Pen.Aura,Alpha(Gold,.18f));
                Illustration(part,cx,465,179);
                TextAt(Center(cx,600,width,45),g.Ability(part).Skill,23,Ivory,TextAnchor.MiddleCenter,true,fit:true);
            }

            Line(left+4,654,width-8,Hex(0x587059));
            SettingRow(Box(left,666,width,55),settings.Count);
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
            string range=stage?"Base appearance   ·   1 to 5":info.Format(min)+" to "+info.Format(max);
            if(!stage && info.Hint(part) is string hint)range=hint+"   ·   "+range;
            if(!available) { text="2+ pairs";range="Add another pair to adjust spacing"; }
            bool over=Target(r,Command.PickSetting,index,range);
            Frame(r,focus?Hex(0x204c41):over?Hex(0x1d463d):Hex(0x113632),
                focus?Gold:over?Edge:Hex(0x315448),10,focus?1.55f:1);
            float y=r.center.y,edge=r.xMax;
            if(focus)Glyph(Mark.Diamond,r.x,y,11,Gold);
            TextAt(Box(r.x+15,y-19,r.width-251,38),label,17,focus?Ivory:Pale,fit:true);
            Tool(Center(edge-208,y,40,40),Command.Decrease,Mark.Minus,null,available && value>min,false,index);
            TextAt(Center(edge-145,y,79,37),text,18,!available?Smoke:changed?Mint:Ivory,TextAnchor.MiddleCenter,fit:true);
            Tool(Center(edge-82,y,40,40),Command.Increase,Mark.Plus,null,available && value<max,false,index);
            Tool(Center(edge-30,y,34,34),Command.DefaultSetting,Mark.Reset,
                "Reset to "+(stage?normal.ToString():info.Format(normal)),changed,false,index);
        }
    }
}
