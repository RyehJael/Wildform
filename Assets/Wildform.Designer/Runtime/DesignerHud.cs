using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class DesignerHud : CanvasKit
    {
        readonly WildformGame game;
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
                float y=Hot.Area.center.y < 450 ? Hot.Area.yMax+24 : Hot.Area.y-24;
                float w=Max(96,Hot.Tip.Length*8.25f+25);
                float x=Clamp(Hot.Area.center.x,w*.5f+10,W-w*.5f-10);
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
#if UNITY_WEBGL && !UNITY_EDITOR
            string[] options = { "Controls" };
#else
            string[] options = { "Controls","Quit" };
#endif
            for(int j=0;j<options.Length;j++)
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
            Paint(Box(0,749,W,151+(H-900)*.5f),Pen.Fade,Alpha(Hex(0x031b1b),.975f),new Rect(0,1,1,-1));
            Tool(Center(51,53,46,46),Command.Back,Mark.Back,game.OnAspects || game.InPaths || game.InShape?"Back  ·  Esc":
                game.Embedded?"Apply and return  ·  Esc":"Title  ·  Esc");
            TextAt(Box(91,19,406,62),"Creature Designer",W>=1300?36:30,Ivory,TextAnchor.MiddleLeft,true,true);
            Glyph(Mark.Sprout,103,94,21,Mint);
            int edits=game.Replaying?game.ReplayStep:game.History.Cursor;
            TextAt(Box(122,77,193,34),g.PartCount+(g.PartCount==1?" part":" parts")+"    ·    "+edits+(edits==1?" edit":" edits"),16,Pale,
                TextAnchor.MiddleLeft,false,true);
            if (!game.History.Current.Empty)
            {
                var box=Box(321,79,103,32);
                var over=Target(box,Command.Replay,0,"Replay edits  ·  G");
                Frame(box,over?Hex(0x26594a):Ink,over?Ivory:Edge,15);
                Glyph(game.Replaying?Mark.Pause:Mark.Play,box.x+21,box.center.y,15,Gold);
                Centered(Center(box.x+61,box.center.y,60,32),game.Replaying?"Stop":"Replay",14,Ivory);
            }

            float x0=left-46;
            Tool(Center(x0,54,46,46),Command.Help,Mark.Help,"Controls  ·  F1");
            Tool(Center(x0-57,54,46,46),Command.Journal,Mark.Book,WildformGame.ClipboardEnabled?"Save / Share  ·  J":"Save / Load  ·  J");
            Tool(Center(x0-114,54,46,46),Command.Random,Mark.Dice,"Randomize  ·  R");
            Tool(Center(x0-171,54,46,46),Command.Reset,Mark.Reset,"Start over  ·  Del",!g.Empty);
            Tool(Center(x0-240,54,46,46),Command.Redo,Mark.Redo,"Redo  ·  Y",game.History.CanRedo);
            Tool(Center(x0-297,54,46,46),Command.Undo,Mark.Undo,"Undo  ·  Z",game.History.CanUndo);

            MotionBar(cx);
            string hint=game.Pad ? "RS   Orbit       LT / RT   Zoom       X   Cycle gait       Menu   Options" :
                "Drag to rotate      ·      Scroll to zoom      ·      Space to cycle gaits      ·      Tab to hide UI";
            Centered(Center(cx,874,left,31),hint,14,Smoke,false,true);
            TraitPanel();
        }

        void MotionBar(float cx)
        {
            const float y=816;
            Frame(Center(cx,y,334,46),Hex(0x0d302e),Edge,23);
            for(int i=0;i<3;i++)
            {
                var speed=(MotionSpeed)i;
                bool active=game.Speed==speed;
                var zone=Center(cx+(i-1)*108,y,108,38);
                string tip=i==0?"Idle  ·  1":i==1?"Slow movement  ·  2":"Fast movement  ·  3";
                bool on=Target(zone,Command.Pose,i,tip);
                if(active||on) Plate(zone,active?Gold:Hex(0x27574b),19);
                var tint=active?Ink:Ivory;
                if(i==2)
                {
                    Glyph(Mark.Play,zone.x+18,y,13,tint);
                    Glyph(Mark.Play,zone.x+27,y,13,tint);
                }
                else Glyph(i==1?Mark.Play:Mark.Pause,zone.x+23,y,16,tint);
                Centered(Center(zone.center.x+11,y,71,38),game.Displayed.MotionName(speed),16,tint);
            }
            var toggle=Center(cx-260,y,160,44);
            bool rotating=game.AutoRotate;
            bool over=Target(toggle,Command.AutoRotate,0,"Auto-rotate  ·  O");
            Frame(toggle,over?Hex(0x275445):Ink,over?Ivory:rotating?Gold:Edge,22);
            Plate(Center(toggle.x+31,y,34,20),rotating?Gold:Hex(0x43645e),10);
            Plate(Center(toggle.x+(rotating?38:24),y,14,14),rotating?Ink:Ivory,7);
            Centered(Center(toggle.x+102,y,92,38),"Auto-rotate",15,rotating?Gold:Ivory);
            Tool(Center(cx+211,y,44,44),Command.Center,Mark.Orbit,"Reset view  ·  C");
            Tool(Center(cx+271,y,44,44),Command.Hide,Mark.Eye,"Hide UI  ·  Tab");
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
            if(game.InShape) ShapePanel(x,w);
            else PartsPanel(x,w);
        }

        void Portrait(int index,Rect frame)
        {
            bool variation=index>=Form.All.Length;
            var portraits=variation?VariationPortraits:Portraits;
            if(!portraits)return;
            int cols=variation?WildformGame.VariationColumns:Form.Columns;
            int rows=variation?WildformGame.VariationRows:Form.Rows;
            if(variation)index-=Form.All.Length;
            Paint(frame,portraits,Color.white,
                new Rect(index%cols/(float)cols,1-(index/cols+1f)/rows,1f/cols,1f/rows));
        }

        void FormsPanel(float x,float w)
        {
            var cx=x+w*.5f;
            bool variants=game.OnVariations;
            float segment=(w-40)*.5f;
            string key=game.Pad?"   Y":"   F";
            Button(Box(x+16,208,segment,36),Command.Select,"Starting forms"+(variants?key:""),16,!variants,variants?0:game.Row);
            Button(Box(x+24+segment,208,segment,36),Command.Select,"Variations"+(variants?"":key),16,variants,variants?game.Row:Form.All.Length);
            int cols=variants?WildformGame.VariationColumns:Form.Columns;
            int offset=variants?Form.All.Length:0;
            var forms=variants?Variations.All:Form.All;
            const float margin=16,gap=5;
            float cardWidth=(w-2*margin-gap*(cols-1))/cols;
            float cell=509f/(variants?WildformGame.VariationRows:Form.Rows);
            for(int i=0;i<forms.Length;i++)
            {
                var form=forms[i];
                int row=i/cols,index=i+offset;
                int inRow=Min(cols,forms.Length-row*cols);
                float col=i%cols+.5f*(cols-inRow);
                // A lone variation uses the complete last row. Put the
                // portrait beside its name so the silhouette can be larger.
                bool wide=variants && inRow==1;
                Rect card=wide?Box(x+margin,251+row*cell,w-2*margin,cell-gap):
                    Box(x+margin+col*(cardWidth+gap),251+row*cell,cardWidth,cell-gap);
                bool hover=Target(card,Command.Template,index);
                bool selected=index==game.Row;
                Frame(card,hover||selected?Hex(0x234d41):Hex(0x143936),selected?Gold:hover?Ivory:Hex(0x456354),12);
                float portraitX=wide?card.center.x-card.width*.205f:card.center.x;
                float titleX=wide?card.center.x+card.width*.184f:card.center.x;
                float titleY=wide?card.center.y-12:card.yMax-(variants?39:14);
                float textWidth=wide?card.width*.49f:cardWidth;
                float h=wide?card.height-6:Min((cardWidth-4)*.8f,card.height-(variants?52:24));
                float centerY=wide?card.center.y:card.center.y-(variants?22:10);
                Paint(Center(portraitX,wide?centerY:card.center.y-9,wide?h*1.4f:cardWidth,card.height-10),
                    Pen.Aura,Alpha(Gold,.14f));
                Portrait(index,Center(portraitX,centerY,h*1.25f,h));
                TextAt(Center(titleX,titleY,textWidth-6,wide?31:24),form.Name,wide?22:variants?17:15,
                    selected?Gold:Ivory,TextAnchor.MiddleCenter,true,fit:true);
                if(variants)
                    TextAt(Center(titleX,wide?card.center.y+15:card.yMax-17,textWidth-8,22),
                        form.Basis==null?"From blank":"From "+form.Basis.Name,13,Mint,TextAnchor.MiddleCenter,fit:true);
                if (game.Displayed.Matches(form.Genome))
                    Glyph(Mark.Check,card.xMax-12,card.y+12,15,Mint);
            }
            var active=Form.RecipeAt(game.Row);
            bool current=game.Displayed.Matches(active.Genome);
            Button(Box(x+26,768,139,51),Command.Recipe,game.Pad?"Recipes":"Recipes   I",16);
            Button(Box(x+175,768,w-201,51),current?Command.Tab:Command.Template,
                (game.Pad?"A    ":"")+(current?"Edit body":"Use "+active.Name),active.Name.Length>13?15:18,true,current?0:game.Row);
            Centered(Center(cx,841,w,29),"One undo restores your previous design.",14,Smoke);
        }

    }
}
