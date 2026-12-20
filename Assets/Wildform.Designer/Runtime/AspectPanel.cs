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

        void AspectBadge(Genome g,Trait part,float x,float y)
        {
            var a=g.AspectOf(part);
            var circle=Center(x,y,24,24);
            bool over=Target(Inset(circle,-3),Command.OpenAspects,(int)part,
                a+"  ·  Rank "+g.AspectRank(part)+"  ·  Edit aspect");
            Frame(circle,Ink,over?Ivory:AspectColor(a),12,1.4f);
            AspectIcon(a,x,y,19);
        }

        void AspectPanel(float x,float w)
        {
            float cx=x+w*.5f;
            if(game.Targets.Count==0)
            {
                Centered(Center(cx,302,w,42),"One aspect per part",25,Ivory,true);
                for(int i=0;i<Aspects.All.Length;i++)
                    AspectIcon(Aspects.All[i],cx+(i-2.5f)*58,391,49);
                Centered(Center(cx,475,w-48,36),"Grow a body part to give it an aspect.",18,Pale);
                Centered(Center(cx,512,w-48,31),"Try fiery wings or a frosted tail.",16,Smoke);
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

            for(int i=0;i<Aspects.All.Length;i++)
            {
                var a=Aspects.All[i];
                int rank=active==a?g.AspectRank(part):0;
                var tint=AspectColor(a);
                var card=Box(x+22,290+i*58,w-44,53);
                bool focus=game.Row==i;
                bool hover=Target(card,Command.Select,i);
                Frame(card,focus?Hex(0x245346):hover?Hex(0x1d463d):rank>0?Hex(0x153c35):Hex(0x113330),
                    focus?Gold:rank>0?tint:hover?Edge:Hex(0x254e43),10,focus?1.75f:1.2f);
                float y=card.center.y;
                if(focus) Glyph(Mark.Diamond,card.x+1,y,12,Gold);
                AspectIcon(a,card.x+36,y,42);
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
                    bool enabled=op==0?rank>0:rank<Catalogue.MaxRank;
                    var r=Center(card.xMax-(op==0?81:32),y,39,39);
                    bool over=enabled && Target(Inset(r,-4),op==0?Command.Subtract:Command.Add,i);
                    var fill=!enabled?Hex(0x12302e):op==1?(over?Ivory:Gold):(over?Hex(0x316557):Ink);
                    Frame(r,fill,enabled?Gold:Hex(0x36584c),20,1.5f);
                    Glyph(op==0?Mark.Minus:Mark.Plus,r.center.x,y,21,!enabled?Hex(0x527266):op==1?Ink:Gold);
                }
            }

            float left=x+28,width=w-56;
            var choice=Aspects.All[game.Row];
            var item=Aspects.Get(choice);
            bool applied=choice==active;
            bool swap=active!=Aspect.None && !applied;
            Line(left,644,width,Hex(0x637456));
            Glyph(Mark.Diamond,cx,644,11,Gold);
            TextAt(Box(left,655,width,43),item.Skill,25,Ivory,TextAnchor.MiddleLeft,true);
            TextAt(Box(left,655,width,43),"+"+item.Gain+" "+item.Attribute+" / rank",15,Mint,TextAnchor.MiddleRight);
            string design=(part,choice) switch {
                (Trait.FanEars,Aspect.Bloom)=>"Unfurl two broad leaves with golden veins.",
                (Trait.LongEars,Aspect.Bloom)=>"Bend tall grass blades in the breeze.",
                (Trait.Shell,Aspect.Bloom)=>"Open a lotus from a tightly folded bud.",
                (Trait.Shell,Aspect.Moon)=>"Unfold the petals of a luminous night lily.",
                (Trait.TaperTail,Aspect.Bloom)=>"Curl a flowering sprig above the hips.",
                (Trait.SpadeTail,Aspect.Fire)=>"Ignite a torch at the end of the tail.",
                (Trait.SpiritTails,Aspect.Fire)=>"Turn each tail into a dancing flame.",
                (Trait.FlowMane,Aspect.Bloom)=>"Drape flowering vines down the neck.",
                (Trait.FlowMane,Aspect.Storm)=>"Roll thunderclouds over the shoulders.",
                (Trait.MothWings,Aspect.Moon)=>"Stretch starlit silk between silver veins.",
                _=>item.Description
            };
            TextAt(Box(left,698,width,31),design,PanelWidth<=460?15:16,Pale);
            string note=applied ? "Rank "+g.AspectRank(part)+" of 5     ·     +"+(item.Gain*g.AspectRank(part))+" "+item.Attribute+" total" :
                swap ? "Replaces "+active+" on this part only." : "Applies to this part only.";
            if(game.RecipePart==part && game.Recipe.Genome.AspectRank(part)>0)
                note=game.Recipe.Name+"   ·   "+(g.SameAspect(game.Recipe.Genome,part)?"Aspect matched":
                    "Target "+game.Recipe.Genome.AspectOf(part)+" "+game.Recipe.Genome.AspectRank(part));
            else if(game.RecipePart==part)
                note=game.Recipe.Name+"   ·   "+(active==Aspect.None?"Aspect removed":"Remove "+active+" to match");
            TextAt(Box(left,730,width,32),note,15,swap?Gold:applied?Mint:Smoke);
            Button(Box(left,774,126,54),applied?Command.ClearAspect:Command.EditPart,applied?"Remove":"Edit part",17);
            string action=applied?"Preview aspect":swap?"Switch to "+choice:"Apply "+choice;
            Button(Box(left+136,774,width-136,54),applied?Command.Preview:Command.Add,
                (game.Pad?"A    ":"")+action,18,true,game.Row);
            Centered(Center(cx,848,w-34,29),game.Pad?"Y   Choose part    ·    D-pad   Select / rank    ·    B   Back":
                "V   Choose part    ·    W / S   Select    ·    A / D   Rank",14,Smoke);
        }

        void TargetGrid(float x,float w)
        {
            var g=game.Displayed;
            float cx=x+w*.5f;
            int count=game.Targets.Count;
            Centered(Center(cx,234,w,36),"Choose a part",24,Ivory,true);
            Centered(Center(cx,265,w,27),"Each equipped part can have its own aspect.",15,Mint);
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
                    TextAt(Box(label+26,y+1,width-87,23),a+"   "+g.AspectRank(part)+"/5",13,AspectColor(a));
                }
            }
            Button(Box(x+24,774,126,54),Command.AspectTargets,game.Pad?"B   Back":"Back",17);
            Button(Box(x+160,774,w-184,54),Command.OpenAspects,(game.Pad?"A   ":"")+"Edit aspects",18,true,
                (int)game.Targets[game.TargetIndex]);
            Centered(Center(cx,848,w-40,28),game.Pad?"D-pad   Choose part":"W / A / S / D   Choose part    ·    Enter   Select",14,Smoke);
        }
    }
}
