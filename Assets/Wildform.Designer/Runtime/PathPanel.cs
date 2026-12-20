using UnityEngine;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class DesignerHud
    {
        void PathPanel(float x,float w)
        {
            var g=game.Displayed;
            var parent=game.Selected;
            var group=game.Options;
            var active=g.Path(parent);
            var focus=group[game.PathRow];
            float cx=x+w*.5f, left=x+24;
            Tool(Center(x+46,242,40,40),Command.ClosePaths,Mark.Back,"Back to "+Catalogue.Pages[game.Page]);
            Centered(Center(cx,232,w-139,36),Catalogue.Get(parent).Name,24,Ivory,true);
            Centered(Center(cx,263,w-52,27),group.Length==1?"Rank 5    ·    Specialization":"Rank 5    ·    Choose one path",15,Mint);
            Line(x+44,283,w-88,Hex(0x416354));
            int count=group.Length;
            bool compact=count>3, solo=count==1;
            float step=count==1?246:count==2?143:340f/count;
            float start=count==1?345:count==2?316:293;
            for(int i=0;i<count;i++)
            {
                var path=group[i];
                var stage=g[path.Id];
                var card=Box(x+22,start+i*step,w-44,step-8);
                bool hover=Target(card,Command.PickPath,i);
                bool selected=focus==path;
                bool goal=game.RecipePart==parent && game.Recipe.Genome.Path(parent)==path;
                Frame(card,hover || selected?Hex(0x245346):stage>0?Hex(0x163f38):Hex(0x113330),
                    selected?Gold:stage>0?Mint:Hex(0x36574c),12,1.5f);
                if(selected)Glyph(Mark.Diamond,card.x,card.center.y,11,Gold);
                float y=card.center.y+(solo?75:0);
                float size=solo?134:compact?57:count==2?103:88;
                float thumb=solo?cx+91:card.x+(compact?39:54);
                float imageY=solo?card.y+79:y;
                if(solo)
                {
                    Illustration(parent,cx-91,imageY,105);
                    Glyph(Mark.Right,cx,imageY,21,Gold);
                    Line(card.x+23,card.y+152,card.width-46,Hex(0x51715b));
                }
                Paint(Center(thumb,imageY,size*1.25f,size*1.21f),Pen.Aura,Alpha(Gold,.174f));
                if(PathIcons)
                {
                    int n=(int)path.Id, cols=Branches.Columns,rows=Branches.Rows;
                    Paint(Center(thumb,imageY,size,size),PathIcons,Color.white,
                        new Rect(n%cols/(float)cols,1-(n/cols+1f)/rows,1f/cols,1f/rows));
                }
                else Illustration(parent,thumb,imageY,size*.8f);
                float text=card.x+(solo?24:compact?77:106);
                TextAt(Box(text,compact?y-28:y-38,card.width-(compact?190:116),32),path.Upgrade.Name,PanelWidth<=465?18:20,selected?Ivory:stage>0?Mint:Pale);
                if(stage>0 && !compact)Glyph(Mark.Check,card.xMax-24,y-23,18,Mint);
                for(int j=0;j<5;j++)
                {
                    float at=text+6+20*j;
                    Glyph(Mark.Diamond,at,y+9,13,stage>j?Gold:Hex(0x789585));
                    if(j>=stage)Glyph(Mark.Diamond,at,y+9,8,Ink);
                }
                string rank=stage==0?"Available":"Rank "+stage+" of 5";
                if(goal)rank="Goal   "+game.Recipe.Genome[path.Id]+" / 5";
                if(compact)rank=goal?"Goal "+game.Recipe.Genome[path.Id]:stage>0?stage+" / 5":"";
                TextAt(compact?Box(text+102,y-3,82,24):Box(text,y+17,147,24),rank,14,goal || stage>0?Mint:Smoke);
                for(int op=0;op<2;op++)
                {
                    bool possible=op==0?stage>0:stage<Catalogue.MaxRank;
                    var r=Center(card.xMax-(op==0?81:32),compact?y:y+15,40,40);
                    var cmd=op==0?Command.StageDown:Command.StageUp;
                    bool over=possible && Target(Inset(r,-4),cmd,i);
                    var fill=!possible?Hex(0x173631):op==0?Ink:over?Ivory:Gold;
                    Frame(r,fill,possible?Gold:Hex(0x31524b),20,1.55f);
                    Glyph(op==0?Mark.Minus:Mark.Plus,r.center.x,r.center.y,21,!possible?Hex(0x547164):op==0?Gold:Ink);
                }
            }
            Line(x+26,644,w-52,Hex(0x637456));
            Glyph(Mark.Diamond,cx,644,11,Gold);
            var item=focus.Upgrade;
            float width=w-56;
            TextAt(Box(left+4,655,width,43),item.Skill,24,Ivory,TextAnchor.MiddleLeft,true);
            TextAt(Box(left+4,655,width,43),"+"+item.Gain+" "+item.Attribute+" / rank",15,Mint,TextAnchor.MiddleRight);
            TextAt(Box(left+4,698,width,31),item.Description,PanelWidth<=460?15:16,Pale);
            string detail=active==focus?"Rank "+g[focus.Id]+" of 5    ·    +"+(item.Gain*g[focus.Id])+" "+item.Attribute+" total":
                active==null?"Choose a path to gain its ability.":"Replaces "+active.Upgrade.Name+"  ·  Rank "+g[active.Id];
            TextAt(Box(left+4,730,width,32),detail,15,active==focus?Mint:Smoke);
            Button(Box(left,774,126,54),Command.ClosePaths,game.Pad?"B    Back":"Back",17);
            Button(Box(left+136,774,w-184,54),active==focus?Command.Preview:Command.StageUp,
                (game.Pad?"A    ":"")+(active==focus?"Preview ability":active==null?"Grow path":"Switch path"),18,true,game.PathRow);
            Centered(Center(cx,847,w-40,30),game.Pad?"D-pad    Select / change rank":"W / S    Select      ·      A / D    Change rank",14,Smoke);
        }
    }
}
