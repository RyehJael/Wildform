using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class DesignerHud
    {
        static Color AspectColor(Aspect a) => Hex(a switch {
            Aspect.Fire=>0xff9d75, Aspect.Frost=>0x92defe, Aspect.Bloom=>0xa6e68d,
            Aspect.Storm=>0xc6acff, Aspect.Moon=>0xf0c1fc, _=>0xffdb79
        });

        void AspectIcon(Aspect a,float x,float y,float size)
        {
            Paint(Center(x,y,size*1.42f,size*1.42f),Pen.Aura,Alpha(AspectColor(a),.27f));
            Illustration((Trait)((int)Trait.Fire+(int)a-1),x,y,size);
        }

        readonly System.Collections.Generic.Dictionary<Trait,Texture2D> anatomyIcons=new();
        readonly System.Collections.Generic.Dictionary<Branch,Texture2D> variantIcons=new();
        readonly System.Collections.Generic.Dictionary<FinProfile,Texture2D> finIcons=new();
        readonly System.Collections.Generic.Dictionary<EarProfile,Texture2D> earIcons=new();
        readonly Texture2D[,] shellIcons=new Texture2D[2,3];
        Texture2D whaleDorsalIcons;
        Texture2D ShellIcon()
        {
            var g=game.Displayed;
            int profile=g[Modifier.ShellProfile];
            int style=g[Branch.ThornShell]>0?1:g[Branch.ScuteShell]>0?2:0;
            string name=style==0?"Shell":style==1?"ThornShell":"ScuteShell";
            return shellIcons[profile,style]??=Resources.Load<Texture2D>("Wildform/"+(profile==1?"Sea":"")+name+"Paths");
        }

        Texture2D FinIcon(Trait part)
        {
            var profile=game.Displayed.FittedFin(part);
            if(!finIcons.TryGetValue(profile,out var sheet))
                finIcons.Add(profile,sheet=Resources.Load<Texture2D>("Wildform/"+profile+"FinPaths"));
            return sheet;
        }

        Texture2D EarIcon(Trait part)
        {
            var profile=game.Displayed.FittedEar(part);
            if(!earIcons.TryGetValue(profile,out var sheet))
                earIcons.Add(profile,sheet=Resources.Load<Texture2D>("Wildform/"+profile+"EarPaths"));
            return sheet;
        }

        Texture2D AnatomyIcon(Trait part)
        {
            Branch? selected=Catalogue.Get(part).Slot==Slot.Skin?null:AspectHints.Variant(game.Displayed,part);
            if(part==Trait.Antlers && game.Displayed[Modifier.Palmation]>0)selected=Branch.PalmateAntlers;
            if(selected is Branch variant)
            {
                if(!variantIcons.TryGetValue(variant,out var icons))
                    variantIcons.Add(variant,icons=Resources.Load<Texture2D>("Wildform/"+variant+"Paths"));
                if(icons!=null)return icons;
            }
            if(part==Trait.Antlers)return AntlerIcons;
            if(part==Trait.Horn)return AspectIcons;
            if(!anatomyIcons.TryGetValue(part,out var sheet))
                anatomyIcons.Add(part,sheet=Resources.Load<Texture2D>("Wildform/"+part+"Paths"));
            return sheet;
        }

        void PathIcon(Trait part,AspectBranchInfo path,float x,float y,float size)
        {
            var sheet=part switch {
                Trait.Shell=>ShellIcon(),
                Trait.Mane=>ManeIcons,
                Trait.FlowMane=>FlowManeIcons,
                Trait.Wings=>FeatherIcons,
                Trait.BatWings when game.Displayed[Branch.CrescentWings]>0=>AnatomyIcon(part),
                Trait.BatWings=>MembraneIcons,
                Trait.MothWings=>LobeIcons,
                Trait.Fins or Trait.BladeFins or Trait.GillFrills or Trait.MantleFins or Trait.VeiledFins=>FinIcon(part),
                _ when Catalogue.Get(part).Slot==Slot.Ears=>EarIcon(part),
                Trait.DorsalFin when game.Displayed[Branch.Rorqual]>0=>
                    whaleDorsalIcons??=Resources.Load<Texture2D>("Wildform/WhaleDorsalPaths"),
                _ when Catalogue.Get(part).Slot is Slot.Mouth or Slot.Feet or Slot.Crown or Slot.Tail or Slot.Back or Slot.Skin=>AnatomyIcon(part),
                _=>AspectIcons
            };
            if(!sheet){AspectIcon(path.Parent,x,y,size);return;}
            const int columns=WildformGame.AspectColumns;
            int rows=(AspectBranches.All.Length+columns-1)/columns;
            int index=(int)path.Id-1;
            var uv=new Rect(index%columns/(float)columns,1-(index/columns+1f)/rows,1f/columns,1f/rows);
            Paint(Center(x,y,size*1.33f,size*1.33f),Pen.Aura,Alpha(AspectColor(path.Parent),.224f));
            Paint(Center(x,y,size,size),sheet,Color.white,uv);
        }

        static string AspectLabel(Genome g,Trait part)
        {
            var path=AspectBranches.Get(g.AspectBranchOf(part));
            return path==null?g.AspectOf(part)+"  "+g.AspectRank(part):path.Name+"  "+g.AspectBranchRank(part);
        }

        void AspectBadge(Genome g,Trait part,float x,float y)
        {
            var a=g.AspectOf(part);
            var circle=Center(x,y,24,24);
            bool over=Target(Inset(circle,-3),Command.OpenAspects,(int)part,
                AspectLabel(g,part)+"  ·  Edit aspect");
            Frame(circle,Ink,over?Ivory:AspectColor(a),12,1.4f);
            var path=AspectBranches.Get(g.AspectBranchOf(part));
            if(path==null)AspectIcon(a,x,y,19);
            else PathIcon(part,path,x,y,22);
        }

        void AspectPanel(float x,float w)
        {
            float cx=x+w*.5f;
            if(game.Targets.Count==0)
            {
                Centered(Center(cx,302,w,42),"One aspect per part",25,Ivory,true);
                for(int i=0;i<Aspects.All.Length;i++)
                    AspectIcon(Aspects.All[i],cx+(i-2.5f)*58,391,49);
                Centered(Center(cx,475,w-48,36),"Fit a part from Ears, Mouth, Crown,",18,Pale);
                Centered(Center(cx,512,w-48,31),"Feet, Tails, Sides, Back or Skin.",18,Pale);
                Button(Center(cx,620,241,54),Command.EditPart,(game.Pad?"A    ":"")+"Browse parts",18,true);
                return;
            }
            if(game.InTargets) { TargetGrid(x,w);return; }

            var g=game.Displayed;
            var part=game.Selected;
            var active=g.AspectOf(part);
            var selector=Box(x+22,211,w-44,69);
            bool pick=Target(selector,Command.AspectTargets,0,"Choose an equipped part  ·  V");
            Frame(selector,pick?Hex(0x27574b):Hex(0x163e37),pick?Gold:Hex(0x538470),12);
            for(int dir=-1;dir<=1;dir+=2)
            {
                bool enabled=game.Targets.Count>1;
                var arrow=Center(selector.center.x+dir*(selector.width*.5f-24),selector.center.y,37,51);
                bool over=enabled && Target(arrow,Command.CycleTarget,dir,dir<0?"Previous part  ·  [":"Next part  ·  ]");
                if(over) Plate(arrow,Hex(0x326653),8);
                Glyph(dir<0?Mark.Left:Mark.Right,arrow.center.x,arrow.center.y,22,!enabled?Edge:over?Ivory:Gold);
            }
            float label=selector.x+110;
            Illustration(part,selector.x+75,selector.center.y,52);
            string title=g.Ability(part).Name;
            TextAt(Box(label,214,w-207,34),title,title.Length>17?17:20,Ivory);
            string category=Catalogue.Pages[Catalogue.PageOf(part)];
            TextAt(Box(label,247,w-214,25),category+"    ·    Part "+(game.TargetIndex+1)+" of "+game.Targets.Count,14,Mint);
            Glyph(Mark.Down,selector.xMax-67,selector.center.y,16,pick?Gold:Mint);

            bool paths=game.PathsOpen;
            bool skin=Catalogue.Get(part).Slot==Slot.Skin;
            bool showStage=part==Trait.Barbels || g.FittedFin(part)!=FinProfile.None || Catalogue.Get(part).Slot is Slot.Ears or Slot.Tail or Slot.Skin ||
                part is Trait.Shell or Trait.Mane or Trait.FlowMane or Trait.Wings or Trait.BatWings or Trait.MothWings;
            for(int i=0;i<Aspects.All.Length;i++)
            {
                var a=Aspects.All[i];
                int rank=active==a?g.AspectRank(part):0;
                var tint=AspectColor(a);
                var card=Box(x+22,paths?286+i*49:290+i*58,w-44,paths?45:53);
                bool focus=game.Row==i;
                bool hover=Target(card,Command.Select,i,showStage?AspectHints.Stage(g,part,a,rank):null);
                Frame(card,focus?Hex(0x245346):hover?Hex(0x1d463d):rank>0?Hex(0x153c35):Hex(0x113330),
                    focus?Gold:rank>0?tint:hover?Edge:Hex(0x254e43),10,focus?1.75f:1.2f);
                float y=card.center.y;
                if(focus) Glyph(Mark.Diamond,card.x+1,y,12,Gold);
                AspectIcon(a,card.x+36,y,paths?36:42);
                TextAt(Box(card.x+73,y-23,88,27),Aspects.Get(a).Name,18,rank>0?tint:focus?Ivory:Pale);
                for(int j=0;j<Catalogue.MaxRank;j++)
                {
                    float at=card.x+80+j*19;
                    Glyph(Mark.Diamond,at,y+12,13,j<rank?tint:Hex(0x7a968b));
                    if(j>=rank)Glyph(Mark.Diamond,at,y+12,8,Ink);
                }
                if(rank>0)
                {
                    var tag=Center(card.xMax-172,y,91,29);
                    Plate(tag,Alpha(tint,.105f),14);
                    Glyph(Mark.Check,tag.x+17,y,17,tint);
                    Centered(Center(tag.center.x+9,y,55,24),rank+" / 5",14,tint);
                }
                for(int op=0;op<2;op++)
                {
                    bool open=op==1 && rank==AspectBranches.UnlockRank;
                    bool enabled=op!=0 || rank>0;
                    float diameter=paths?35:39;
                    var r=Center(card.xMax-(op==0?81:32),y,diameter,diameter);
                    bool over=enabled && Target(Inset(r,-4),op==0?Command.Subtract:Command.Add,i,
                        open?"Choose a path":op==1?AspectHints.Stage(g,part,a,rank+1):rank==1?"Remove "+a:
                        g.AspectBranchRank(part)>0?"Return to stage 4 and clear the path":"Reduce stage");
                    var fill=!enabled?Hex(0x12302e):op==1?(over?Ivory:Gold):(over?Hex(0x316557):Ink);
                    Frame(r,fill,enabled?Gold:Hex(0x36584c),20,1.5f);
                    Glyph(open?Mark.Sprout:op==0?Mark.Minus:Mark.Plus,r.center.x,y,21,!enabled?Hex(0x527266):op==1?Ink:Gold);
                }
            }

            float left=x+28,width=w-56;
            var choice=game.FocusedAspect;
            var item=Aspects.Get(choice);
            bool applied=choice==active;
            bool swap=active!=Aspect.None && !applied;
            var path=game.OnAspectPath?game.AspectPaths[game.Row-Aspects.All.Length]:null;
            if(paths)
            {
                DrawAspectPaths(x,w,g,part,active);
                bool other=path!=null && g.AspectBranchOf(part)!=path.Id;
                string actionText=other?(g.AspectBranchRank(part)>0?"Switch to ":"Choose ")+path.Name:
                    applied?"Preview": "Switch to "+choice;
                bool fitted=applied && !other;
                var remove=path==null?Command.ClearAspect:Command.ClearAspectBranch;
                Button(Box(left,774,126,54),fitted?remove:Command.EditPart,
                    !fitted?"Edit part":path!=null?"Clear path":"Remove",17);
                Button(Box(left+136,774,width-136,54),other || !applied?Command.Add:Command.Preview,
                    (game.Pad?"A   ":"")+actionText,17,true,game.Row);
                Centered(Center(cx,848,w-34,29),game.Pad?"Y   Choose part    ·    D-pad   Select / stage    ·    B   Back":
                    "V   Choose part    ·    W / S   Select    ·    A / D   Stage",14,Smoke);
                return;
            }
            Line(left,644,width,Hex(0x637456));
            Glyph(Mark.Diamond,cx,644,11,Gold);
            TextAt(Box(left,655,width,43),item.Skill,25,Ivory,TextAnchor.MiddleLeft,true);
            string design=part==Trait.MothWings && choice==Aspect.Moon?
                "Stretch starlit silk between silver veins.":AspectHints.Stage(g,part,choice,0);
            if(applied)design="Next   ·   "+AspectHints.Stage(g,part,choice,g.AspectRank(part)+1);
            TextAt(Box(left,698,width,31),design,PanelWidth<=460?15:16,Pale,fit:true);
            string note=applied ? "Stage "+g.AspectRank(part)+" of 5    ·    Two paths at stage 5" :
                swap ? "Replaces "+active+" on this part only." :
                skin ? "Covers the body, neck, head and legs." : "Applies to this part only.";
            if(game.RecipePart==part && game.Recipe.Genome.AspectRank(part)>0)
                note=game.Recipe.Name+"   ·   "+(g.SameAspect(game.Recipe.Genome,part)?"Aspect matched":
                    "Target "+AspectLabel(game.Recipe.Genome,part));
            else if(game.RecipePart==part)
                note=game.Recipe.Name+"   ·   "+(active==Aspect.None?"Aspect removed":"Remove "+active+" to match");
            TextAt(Box(left,730,width,32),note,15,swap?Gold:applied?Mint:Smoke);
            Button(Box(left,774,126,54),applied?Command.ClearAspect:Command.EditPart,applied?"Remove":"Edit part",17);
            string action=applied?"Preview aspect":swap?"Switch to "+choice:"Apply "+choice;
            Button(Box(left+136,774,width-136,54),applied?Command.Preview:Command.Add,
                (game.Pad?"A    ":"")+action,18,true,game.Row);
            Centered(Center(cx,848,w-34,29),game.Pad?"Y   Choose part    ·    D-pad   Select / stage    ·    B   Back":
                "V   Choose part    ·    W / S   Select    ·    A / D   Stage",14,Smoke);
        }

        void DrawAspectPaths(float x,float w,Genome g,Trait part,Aspect active)
        {
            var tint=AspectColor(active);
            var choices=game.AspectPaths;
            var current=g.AspectBranchOf(part);
            float left=x+25,width=w-50;
            var target=game.RecipePart==part?game.Recipe.Genome:null;
            string heading=active+" paths";
            string note=current==AspectBranch.None?"Choose one":AspectLabel(g,part)+" / 5";
            if(target!=null && !g.SameAspect(target,part))
                note=target.AspectRank(part)>0?"Target   ·   "+AspectLabel(target,part):"Remove "+active;
            TextAt(Box(left,581,157,32),heading,18,tint,TextAnchor.MiddleLeft,true);
            TextAt(Box(left+157,581,width-158,32),note,14,Gold,TextAnchor.MiddleRight,fit:true);
            for(int j=0;j<choices.Length;j++)
            {
                var branch=choices[j];
                int rank=current==branch.Id?g.AspectBranchRank(part):0;
                int id=Aspects.All.Length+j;
                var card=Box(x+22,615+74*j,w-44,68);
                bool focus=game.Row==id;
                bool hover=Target(card,Command.Select,id,AspectHints.Stage(g,part,branch,0));
                Frame(card,focus?Hex(0x245346):hover?Hex(0x204b40):rank>0?Hex(0x183f37):Hex(0x113330),
                    focus?Gold:rank>0?tint:hover?Edge:Hex(0x35594e),10,focus?1.8f:1.2f);
                float y=card.center.y;
                if(focus)Glyph(Mark.Diamond,card.x+1,y,12,Gold);
                PathIcon(part,branch,card.x+34,y,58);
                float tx=card.x+68;
                TextAt(Box(tx,y-28,100,27),branch.Name,18,rank>0?tint:Ivory,TextAnchor.MiddleLeft,true);
                for(int n=0;n<AspectBranches.MaxRank;n++)
                {
                    float at=tx+107+n*15;
                    Glyph(Mark.Diamond,at,y-13,11,n<rank?tint:Hex(0x7a968b));
                    if(n>=rank)Glyph(Mark.Diamond,at,y-13,7,Ink);
                }
                TextAt(Box(tx,y-1,card.width-174,28),AspectHints.Stage(g,part,branch,rank),14,Pale,fit:true);
                for(int op=0;op<2;op++)
                {
                    bool enabled=op==0?rank>0:rank<AspectBranches.MaxRank;
                    var r=Center(card.xMax-(op==0?81:32),y,38,38);
                    string tip=op==0?(rank==1?"Clear path":"Reduce stage"):rank==0 && current!=AspectBranch.None?
                        "Replace "+AspectBranches.Get(current).Name:AspectHints.Stage(g,part,branch,rank+1);
                    bool over=enabled && Target(Inset(r,-4),op==0?Command.Subtract:Command.Add,id,tip);
                    var fill=!enabled?Hex(0x12302e):op==1?(over?Ivory:tint):(over?Hex(0x316557):Ink);
                    Frame(r,fill,enabled?tint:Hex(0x36584c),19,1.5f);
                    Glyph(op==0?Mark.Minus:Mark.Plus,r.center.x,y,21,!enabled?Hex(0x527266):op==1?Ink:tint);
                }
            }
        }

        void TargetGrid(float x,float w)
        {
            var g=game.Displayed;
            float cx=x+w*.5f;
            int count=game.Targets.Count;
            Centered(Center(cx,234,w,36),"Choose a part",24,Ivory,true);
            Centered(Center(cx,265,w,27),"Choose one aspect for each part listed here.",15,Mint);
            float step=Min(89,458f/((count+1)/2)),width=(w-52)*.5f;
            for(int i=0;i<count;i++)
            {
                var part=game.Targets[i];
                var a=g.AspectOf(part);
                bool focus=game.TargetIndex==i;
                bool only=count==1;
                var card=Box(only?cx-width*.5f:x+22+i%2*(width+8),291+i/2*step,width,step-7);
                float y=card.center.y;
                bool hover=Target(card,Command.OpenAspects,(int)part);
                Frame(card,focus||hover?Hex(0x245346):Hex(0x12362f),focus?Gold:hover?Edge:
                    a==Aspect.None?Hex(0x315249):AspectColor(a),10,focus?1.75f:1.15f);
                if(focus)Glyph(Mark.Diamond,card.x+1,y,11,Gold);
                Illustration(part,card.x+30,y,43);
                string name=g.Ability(part).Name;
                float label=card.x+57;
                TextAt(Box(label,y-25,width-63,27),name,name.Length>15?13:15,Ivory);
                if(a==Aspect.None)TextAt(Box(label,y+1,width-64,23),"No aspect",13,Smoke);
                else
                {
                    AspectIcon(a,label+10,y+13,20);
                    TextAt(Box(label+26,y+1,width-87,23),AspectLabel(g,part)+"/5",13,AspectColor(a),fit:true);
                }
            }
            Button(Box(x+24,774,126,54),Command.AspectTargets,game.Pad?"B   Back":"Back",17);
            Button(Box(x+160,774,w-184,54),Command.OpenAspects,(game.Pad?"A   ":"")+"Edit aspects",18,true,
                (int)game.Targets[game.TargetIndex]);
            Centered(Center(cx,848,w-40,28),game.Pad?"D-pad   Choose part":"W / A / S / D   Choose part    ·    Enter   Select",14,Smoke);
        }
    }
}
