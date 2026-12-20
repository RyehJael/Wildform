using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class DesignerHud : CanvasKit
    {
        readonly WildformGame game;
        static readonly Mark[] Attributes = { Mark.Heart,Mark.Sword,Mark.Shield,Mark.Feather,Mark.Star };
        static readonly int[] AttributeColors = { 0xff9082,0xffc268,0x91ccf8,0x92eac8,0xeab0ff };
        public float PanelWidth => Clamp(.312f*W,444,508);
        public float PanelX => W-PanelWidth-24;
        public float Focus => game.Title ? Lerp(.733f,.699f,InverseLerp(1200,1600,W)) : game.Photo ? .5f : (PanelX-2)*.5f/W;

        public DesignerHud(WildformGame state) : base(state.transform) { game=state; }
        public void UpdateView(Hit hover)
        {
            Begin(hover);
            if (game.Title) TitleScreen();
            else if (!game.Photo) Designer();
            if (game.Window!=Dialog.None) DialogBox();
            else if (Hot.Tip!=null && !game.Photo && !game.Pad)
            {
                float x=Clamp(Hot.Area.center.x,100,W-100);
                float y=Hot.Area.center.y < 450 ? Hot.Area.yMax+24 : Hot.Area.y-24;
                float w=Max(96,Hot.Tip.Length*8.25f+25);
                var tip=Center(x,y,w,33);
                Frame(tip,Ink,Edge,6);
                Centered(tip,Hot.Tip,14,Ivory);
            }
            if (!string.IsNullOrEmpty(game.Notice) && !game.Photo)
            {
                var toast=Center(Focus*W,game.Title ? 745 : 144,Max(200,game.Notice.Length*9.2f+44),40);
                Frame(toast,Ink,Edge,18);
                Centered(toast,game.Notice,16,Ivory);
            }
            Finish();
        }

        void TitleScreen()
        {
            float x = W*.254f;
            float width = Min(W*.42f,786);
            Paint(Center(x,310,width,width/3),Logo,Color.white);
            var play=Center(x,510,359,68);
            bool selected=game.MenuIndex==0;
            Button(play,Command.Start,"Creature Designer",28,true);
            if(selected) FrameBrackets(play);
            string[] options = { "Controls","Quit" };
            for(int j=0;j<2;j++)
            {
                float y=593+j*50;
                Rect rect=Center(x,y,221,46);
                var cmd=j==0 ? Command.Help : Command.Exit;
                bool highlight=Target(rect,cmd) || game.MenuIndex==j+1;
                Centered(rect,options[j],22,highlight?Gold:Ivory,true,true);
                if(highlight) FrameBrackets(Center(x,y,121,44));
            }
            if (game.Pad) Centered(Center(x,780,540,38),"D-pad   Choose           A   Select",16,Ivory,false,true);
        }

        void FrameBrackets(Rect r)
        {
            for(int s=-1;s<=1;s+=2)
            {
                float x=r.center.x+s*(r.width*.5f+20);
                Glyph(Mark.Diamond,x,r.center.y,14,Gold);
                Glyph(Mark.Leaf,x+s*21,r.center.y,25,Gold);
            }
        }

        void Designer()
        {
            float left=PanelX;
            float cx=left*.5f;
            var g=game.Displayed;
            var shade=Alpha(Hex(0x041917),.89f);
            Paint(Box(0,-(H-900)*.5f,W,221+(H-900)*.5f),Pen.Fade,shade);
            Paint(Box(0,684,W,216+(H-900)*.5f),Pen.Fade,Alpha(Hex(0x031b1b),.975f),new Rect(0,1,1,-1));
            Tool(Center(51,53,46,46),Command.Back,Mark.Back,game.OnAspects || game.InPaths?"Back  ·  Esc":
                game.Embedded?"Apply and return  ·  Esc":"Title  ·  Esc");
            TextAt(Box(91,19,406,62),"Creature Designer",W>=1300?36:30,Ivory,TextAnchor.MiddleLeft,true,true);
            Glyph(Mark.Sprout,103,94,21,Mint);
            TextAt(Box(122,77,280,34),"Growth "+g.Growth+"    ·    "+g.Count+(g.Count==1?" trait":" traits"),16,Pale,
                TextAnchor.MiddleLeft,false,true);
            if (!game.History.Current.Empty)
            {
                var box=Box(321,79,103,32);
                var over=Target(box,Command.Replay,0,"Replay growth  ·  G");
                Frame(box,over?Hex(0x26594a):Ink,over?Ivory:Edge,15);
                Glyph(game.Replaying?Mark.Pause:Mark.Play,box.x+21,box.center.y,15,Gold);
                Centered(Center(box.x+61,box.center.y,60,32),game.Replaying?"Stop":"Replay",14,Ivory);
            }

            float x0=left-46;
            Tool(Center(x0,54,46,46),Command.Help,Mark.Help,"Controls  ·  F1");
            Tool(Center(x0-57,54,46,46),Command.Journal,Mark.Book,"Save / Load  ·  J");
            Tool(Center(x0-114,54,46,46),Command.Random,Mark.Dice,"Randomize  ·  R");
            Tool(Center(x0-171,54,46,46),Command.Reset,Mark.Reset,"Start over  ·  Del",!g.Empty);
            Tool(Center(x0-240,54,46,46),Command.Redo,Mark.Redo,"Redo  ·  Y",game.History.CanRedo);
            Tool(Center(x0-297,54,46,46),Command.Undo,Mark.Undo,"Undo  ·  Z",game.History.CanUndo);

            MotionBar(cx);
            float block=Min(156,(left-42)/5);
            float fy=815;
            for(int i=0;i<5;i++)
            {
                float x=cx+(i-2)*block;
                var stat=(Attribute)i;
                if(i>0) Line(x-block*.5f,fy-19,1,Alpha(Gold,.36f),45);
                Glyph(Attributes[i],x-20,fy-10,24,Hex(AttributeColors[i]));
                TextAt(Box(x,fy-33,76,45),g.Stat(stat).ToString(),26,Ivory,TextAnchor.MiddleLeft,true,true);
                Centered(Center(x,fy+20,block,28),stat.ToString(),15,Pale,false,true);
            }
            string hint=game.Pad ? "RS   Orbit       LT / RT   Zoom       X   Cycle gait       Menu   Options" :
                "Drag to rotate      ·      Scroll to zoom      ·      Space to cycle gaits      ·      Tab to hide UI";
            Centered(Center(cx,874,left,31),hint,14,Smoke,false,true);
            TraitPanel();
        }

        void MotionBar(float cx)
        {
            Frame(Center(cx,739,334,46),Hex(0x0d302e),Edge,23);
            for(int i=0;i<3;i++)
            {
                var speed=(MotionSpeed)i;
                bool active=game.Speed==speed;
                var zone=Center(cx+(i-1)*108,739,108,38);
                string tip=i==0?"Idle  ·  1":i==1?"Slow movement  ·  2":"Fast movement  ·  3";
                bool on=Target(zone,Command.Pose,i,tip);
                if(active||on) Plate(zone,active?Gold:Hex(0x27574b),19);
                var tint=active?Ink:Ivory;
                if(i==2)
                {
                    Glyph(Mark.Play,zone.x+18,739,13,tint);
                    Glyph(Mark.Play,zone.x+27,739,13,tint);
                }
                else Glyph(i==1?Mark.Play:Mark.Pause,zone.x+23,739,16,tint);
                Centered(Center(zone.center.x+11,739,71,38),game.Displayed.MotionName(speed),16,tint);
            }
            var toggle=Center(cx-260,739,160,44);
            bool rotating=game.AutoRotate;
            bool over=Target(toggle,Command.AutoRotate,0,"Auto-rotate  ·  O");
            Frame(toggle,over?Hex(0x275445):Ink,over?Ivory:rotating?Gold:Edge,22);
            Plate(Center(toggle.x+31,739,34,20),rotating?Gold:Hex(0x43645e),10);
            Plate(Center(toggle.x+(rotating?38:24),739,14,14),rotating?Ink:Ivory,7);
            Centered(Center(toggle.x+102,739,92,38),"Auto-rotate",15,rotating?Gold:Ivory);
            Tool(Center(cx+211,739,44,44),Command.Center,Mark.Orbit,"Reset view  ·  C");
            Tool(Center(cx+271,739,44,44),Command.Hide,Mark.Eye,"Hide UI  ·  Tab");
        }

        void TraitPanel()
        {
            float x=PanelX,w=PanelWidth,cx=x+w*.5f;
            var panel=Box(x,21,w,858);
            Plate(new Rect(x-5,27,w+10,862),Alpha(Color.black,.176f),27);
            Frame(panel,Hex(0x0a2424),Hex(0xc4a567),22,1.65f);
            Frame(Inset(panel,6),Hex(0x0c2b2a),Hex(0x615e41),17,1);
            Paint(Box(x+11,33,w-22,155),Pen.Fade,Alpha(Hex(0x276353),.39f));
            Centered(Center(cx,60,238,52),game.OnForms?"Forms":game.OnAspects?"Aspects":Catalogue.Pages[game.Page],31,Ivory,true);
            for(int s=-1;s<=1;s+=2)
            {
                Glyph(Mark.Diamond,cx+s*101,60,9,Gold);
                Glyph(Mark.Leaf,cx+s*121,60,24,Gold);
                Glyph(Mark.Leaf,cx+s*136,54,14,Gold,s*36);
                Glyph(Mark.Leaf,cx+s*147,60,16,Gold);
                var box=Center(cx+s*(w*.5f-47),60,39,32);
                bool hover=Target(box,s==-1?Command.Previous:Command.Next,0,s==-1?"Previous tab":"Next tab");
                Frame(box,hover?Hex(0x316557):Ink,hover?Gold:Hex(0x537367),8);
                Centered(box,game.Pad?(s==-1?"LB":"RB"):(s==-1?"Q":"E"),14,hover?Gold:Pale);
            }
            float tabWidth=(w-36)/6;
            for(int i=0;i<=WildformGame.FormsPage;i++)
            {
                bool forms=i==WildformGame.FormsPage, aspects=i==WildformGame.AspectPage;
                var tab=Box(x+18+i%6*tabWidth,91+(i/6)*34,tabWidth,32);
                bool selected=i==game.Page;
                bool hover=Target(tab,Command.Tab,i,forms?"Starting forms  ·  F":aspects?"Part aspects  ·  V":null);
                bool filled=aspects?game.Displayed.AspectCount>0:!forms && System.Array.Exists(Catalogue.Groups[i],game.Displayed.Has);
                if(selected || hover || forms || aspects)
                    Plate(Inset(tab,1),selected?Hex(0x376354):hover?Hex(0x275448):aspects?Hex(0x234a45):Hex(0x3b4532),6);
                if(selected) Line(tab.x+9,tab.yMax-1,tab.width-18,Gold,1.5f);
                if(filled) Glyph(Mark.Diamond,tab.center.x,tab.yMax-1,6,selected?Gold:Mint);
                Centered(tab,forms?"Forms":aspects?"Aspects":Catalogue.Pages[i],PanelWidth<=465?13:14,selected||forms?Gold:hover?Ivory:filled||aspects?Mint:Pale);
            }
            Line(x+22,200,w-44,Hex(0x416354));
            if(game.OnForms) { FormsPanel(x,w); return; }
            if(game.OnAspects) { AspectPanel(x,w); return; }
            if(game.InPaths && game.CanSpecialize) { PathPanel(x,w);return; }
            int count=Catalogue.Groups[game.Page].Length;
            float step=426f/count;
            for(int i=0;i<count;i++) Row(i,Box(x+22,211+i*step,w-44,step-(count>6?3:6)));
            Detail(Box(x+24,651,w-48,197));
        }

        void Portrait(int index,Rect frame)
        {
            if(!Portraits)return;
            const int cols=Form.Columns;
            int rows=Form.Rows;
            Paint(frame,Portraits,Color.white,
                new Rect(index%cols/(float)cols,1-(index/cols+1f)/rows,1f/cols,1f/rows));
        }

        void FormsPanel(float x,float w)
        {
            var cx=x+w*.5f;
            Centered(Center(cx,222,w,30),"Choose a starting form",20,Ivory,true);
            const int cols=Form.Columns;
            float cardWidth=(w-44-8*(cols-1))/cols;
            for(int i=0;i<Form.All.Length;i++)
            {
                Form form=Form.All[i];
                int row=i/cols;
                int inRow=Min(cols,Form.All.Length-row*cols);
                float col=i%cols+.5f*(cols-inRow);
                float cell=517f/Form.Rows;
                Rect card=Box(x+22+col*(cardWidth+8),243+row*cell,cardWidth,cell-6);
                bool hover=Target(card,Command.Template,i);
                bool selected=i==game.Row;
                Frame(card,hover||selected?Hex(0x234d41):Hex(0x143936),selected?Gold:hover?Ivory:Hex(0x456354),12);
                Paint(Center(card.center.x,card.center.y-9,cardWidth,card.height-10),Pen.Aura,Alpha(Gold,.14f));
                float h=Min((cardWidth-6)*.8f,card.height-20);
                Portrait(i,Center(card.center.x,card.y+h*.5f+1,h*1.25f,h));
                int labelSize=form.Name.Length>9?(cardWidth<104?13:15):cardWidth<104?15:17;
                Centered(Center(card.center.x,card.yMax-12,cardWidth,24),form.Name,labelSize,selected?Gold:Ivory,true);
                if (game.Displayed.Matches(form.Genome))
                    Glyph(Mark.Check,card.xMax-15,card.y+14,17,Mint);
            }
            bool current=game.Displayed.Matches(Form.All[game.Row].Genome);
            Button(Box(x+26,768,139,51),Command.Recipe,game.Pad?"Recipes":"Recipes   I",16);
            Button(Box(x+175,768,w-201,51),current?Command.Tab:Command.Template,
                (game.Pad?"A    ":"")+(current?"Edit body":"Use "+Form.All[game.Row].Name),18,true,current?0:game.Row);
            Centered(Center(cx,841,w,29),"One undo restores your previous design.",14,Smoke);
        }

        void Row(int row,Rect rect)
        {
            Trait trait=Catalogue.Groups[game.Page][row];
            var g=game.Displayed;
            int rank=g[trait];
            bool focus=game.Row==row;
            bool hover=Target(rect,Command.Select,row);
            bool hot=hover||Hot.Is(Command.Add,row)||Hot.Is(Command.Subtract,row);
            var active=Hex(0x245346);
            var normal=rank>0 ? Hex(0x153c35) : Hex(0x113330);
            Frame(rect,focus?active:hot?Hex(0x1b453c):normal,focus?Gold:hot?Edge:Hex(0x23473f),10,focus?1.7f:1);
            float x=rect.x,y=rect.center.y;
            if(focus) Glyph(Mark.Diamond,x+1,y,12,Gold);
            bool compact=rect.height<51;
            float buttonSize=Min(40,rect.height-3);
            Paint(Center(x+41,y,84,Min(70,rect.height+5)),Pen.Aura,Alpha(rank>0 ? Mint:Gold,.158f));
            Illustration(trait,x+41,y-1,Min(54,rect.height-4));
            if(g.AspectOf(trait)!=Aspect.None)AspectBadge(g,trait,x+61,y+(compact?7:13));
            var activePath=g.Path(trait);
            var options=Branches.For(trait);
            bool opens=options.Length>0 && rank==Catalogue.MaxRank;
            string name=activePath?.Upgrade.Name??Catalogue.Get(trait).Name;
            if(rank>0)
            {
                int total=trait switch {
                    Trait.Filaments => 2*(1+rank/2),
                    Trait.Tentacles or Trait.Crawler or Trait.ArmCrown => 2*rank,
                    Trait.ManyEyes => 2+rank*2,
                    Trait.SpiritTails or Trait.PlumeCrest => 2*rank-1,
                    _ => 0
                };
                if(total>0 && activePath==null)name+="  ×"+total;
            }
            TextAt(Box(x+82,y-(compact?25:28),204,34),name,compact?16:PanelWidth<466?18:19,focus?Ivory:rank>0?Mint:Pale);
            float pipY=y+(compact?10:15);
            float pip=x+89;
            int target=game.RecipePart==trait?game.Recipe.Genome[trait]:-1;
            for(int j=0;j<Catalogue.MaxRank;j++)
            {
                bool filled=j<rank;
                bool goal=j+1==target;
                Glyph(Mark.Diamond,pip+j*20,pipY,goal?17:13,goal?Mint:filled?Gold:Hex(0x789585));
                if(!filled) Glyph(Mark.Diamond,pip+j*20,pipY,8,Ink);
            }
            if(options.Length>0)
            {
                string tag=activePath!=null?"Path  "+g[activePath.Id]+"/5":opens?"PATHS":options.Length==1?"1 path":options.Length+" paths";
                TextAt(Box(pip+102,pipY-12,78,25),tag,13,opens?Mint:Smoke);
            }
            else if(rank>0) TextAt(Box(pip+103,pipY-12,68,25),rank==5?"MAX":rank+" / 5",13,Gold);
            for(int op=0;op<2;op++)
            {
                if(op==1 && opens)
                {
                    Tool(Center(rect.xMax-32,y,buttonSize,buttonSize),Command.Paths,Mark.Sprout,"View paths",true,true,row);
                    continue;
                }
                bool can=op==0 ? rank>0 : rank<Catalogue.MaxRank;
                var cmd=op==0 ? Command.Subtract : Command.Add;
                var r=Center(rect.xMax-(op==0?81:32),y,buttonSize,buttonSize);
                bool over=can && Target(Inset(r,compact?-2:-4),cmd,row);
                Color fg=!can ? Hex(0x4d7062) : op==1 ? Ink : over ? Ivory : Gold;
                Color bg= !can ? Hex(0x12302e) : op==1 ? (over?Ivory:Gold) : (over?Hex(0x427059):Ink);
                Frame(r,bg,!can ? Hex(0x35564b) : over ? Ivory : Gold,20,1.55f);
                Glyph(op==0?Mark.Minus:Mark.Plus,r.center.x,y,22,fg);
            }
        }

        void Detail(Rect r)
        {
            var g=game.Displayed;
            Trait selected=game.Selected;
            Mutation item=g.Ability(selected);
            int rank=g[selected];
            Trait? replaces=g.Conflict(selected);
            float x=r.x+6,w=r.width-12;
            Line(x,644,w,Hex(0x637456));
            Glyph(Mark.Diamond,r.center.x,644,11,Gold);
            TextAt(Box(x,657,w,41),item.Skill,26,Ivory,TextAnchor.MiddleLeft,true);
            TextAt(Box(x,657,w,41),"+"+item.Gain+" "+item.Attribute+" / rank",15,Mint,TextAnchor.MiddleRight);
            string description=g.Path(selected)!=null?item.Description:selected switch {
                Trait.Tentacles or Trait.Crawler => "Grow a pair each rank, up to 10 limbs.",
                Trait.ManyEyes => "Add two eyes each rank, up to 12 eyes.",
                Trait.ArmCrown when rank==5 => "Eight short arms and two long tentacles.",
                Trait.Mane when rank==5 => "A full mane wraps around the face.",
                _ => item.Description
            };
            TextAt(Box(x,698,w,31),description,PanelWidth<=460?15:16,Pale);
            string label = replaces.HasValue ? "Replaces "+Catalogue.Get(replaces.Value).Name+"  ·  Rank "+g[replaces.Value] :
                rank>0 ? "Rank "+rank+" of 5     ·     +"+(item.Gain*rank)+" "+item.Attribute+" total" : "Not acquired";
            var paths=Branches.For(selected);
            var active=g.Path(selected);
            if(paths.Length>0 && !replaces.HasValue)
            {
                if(active!=null)label=Catalogue.Get(selected).Name+" 5   /   "+item.Name+" "+g[active.Id];
                else if(rank==5)label=paths.Length==1?"Specialization available":paths.Length+" evolution paths available";
                else label=(rank==0?"Not acquired":"Rank "+rank+" of 5")+"   ·   "+(paths.Length==1?"1 path":paths.Length+" paths")+" at rank 5";
            }
            Color labelColor=replaces.HasValue?Gold:rank==5 && paths.Length>0?Mint:Smoke;
            if(game.RecipePart==selected && !replaces.HasValue)
            {
                int goal=game.Recipe.Genome[selected];
                string hint=g.SamePart(game.Recipe.Genome,selected)?"Rank matched":goal==0?"Remove this part":
                    rank!=goal?"Target rank "+goal:!g.SameAspect(game.Recipe.Genome,selected)?
                        game.Recipe.Genome.AspectRank(selected)==0?"Remove aspect":
                        game.Recipe.Genome.AspectOf(selected)+" "+game.Recipe.Genome.AspectRank(selected):
                    g.Path(selected)!=game.Recipe.Genome.Path(selected)?"Change path":"Adjust path rank";
                label=game.Recipe.Name+"   ·   "+hint+(game.Pad?"   ·   Menu for recipes":"   ·   I for recipes");
                labelColor=Mint;
            }
            TextAt(Box(x,730,w,32),label,15,labelColor);
            string action = rank>0 ? "Preview ability" : replaces.HasValue?"Swap for "+item.Name.ToLowerInvariant():"Add "+item.Name.ToLowerInvariant();
            bool eligible=rank>0 && Aspects.Supports(selected);
            if(eligible)
            {
                var aspect=g.AspectOf(selected);
                float span=game.CanSpecialize?122:151;
                var link=Box(x+w-span,774,span,54);
                bool hover=Target(link,Command.OpenAspects,(int)selected,"Part aspects  ·  V");
                var tint=aspect==Aspect.None?Mint:AspectColor(aspect);
                Frame(link,hover?Hex(0x285548):Hex(0x153d36),hover?Ivory:tint);
                if(aspect==Aspect.None)Glyph(Mark.Star,link.x+24,801,22,tint);
                else AspectIcon(aspect,link.x+24,801,31);
                Centered(Center(link.center.x+15,801,span-36,38),aspect==Aspect.None?"Aspects":aspect+" "+g.AspectRank(selected),16,tint);
                w-=span+9;
            }
            if(game.CanSpecialize)
            {
                float span=eligible?94:133;
                Button(Box(x,774,span,54),Command.Preview,"Preview",17,false,game.Row);
                Button(Box(x+span+9,774,w-span-9,54),Command.Paths,(game.Pad?"A   ":"")+(active==null?(eligible?"Paths":"Choose path"):"Edit path"),eligible?16:18,true,game.Row);
            }
            else Button(Box(x,774,w,54),rank>0?Command.Preview:Command.Add,(game.Pad?"A    ":"")+action,19,true,game.Row);
            string controls=eligible ? (game.Pad?"D-pad   Select / rank     ·     RT + A   Aspects":"W / S   Select    ·    A / D   Rank    ·    V   Aspects"):
                game.Pad?"D-pad    Select / change rank      ·      Y    Randomize":"W / S    Select      ·      A / D    Change rank";
            Centered(Center(r.center.x,848,r.width,31),controls,14,Smoke);
        }
    }
}
