using UnityEngine;
using static Wildform.Tints;

namespace Wildform
{
    public enum Dialog { None, Guide, Journal, Replace, Exit, Options, Recipe }

    public sealed partial class DesignerHud
    {
        void RecipePage(Rect box)
        {
            // A recipe is a read-only view of ordinary editable ranks. Opening
            // the next difference selects a row without changing the design.
            var form=game.Recipe;
            var g=game.Displayed;
            var next=form.NextPart(g);
            int same=0;
            float cx=box.x+185, left=box.x+357, y=box.y+165;
            float width=box.xMax-left-36;
            Centered(Center(cx,box.y+159,216,42),form.Name,29,Ivory,true);
            for(int side=-1;side<=1;side+=2)
            {
                var button=Center(cx+side*123,box.y+159,42,42);
                bool hover=Target(button,Command.BrowseRecipe,side);
                Frame(button,hover?Hex(0x245346):Ink,hover?Gold:Edge,20);
                Glyph(side<0?Mark.Left:Mark.Right,button.center.x,button.center.y,23,hover?Gold:Ivory);
            }
            Paint(Center(cx,box.y+333,314,307),Pen.Aura,Alpha(Gold,.157f));
            Portrait(game.RecipeIndex,Center(cx,box.y+331,308,246));
            Centered(Center(cx,box.y+480,300,30),game.Pad?"LB / RB    Browse forms":"A / D    Browse forms",16,Smoke);
            TextAt(Box(left+13,box.y+113,115,33),"Category",16,Gold);
            TextAt(Box(left+160,box.y+113,191,33),"Upgrade",16,Gold);
            TextAt(Box(left+width-97,box.y+113,70,33),"Rank",16,Gold,TextAnchor.MiddleRight);
            float step=Mathf.Min(42,518f/form.Genome.Count);
            int row=0;
            for(int page=0;page<Catalogue.Groups.Length;page++)
            foreach(var part in Catalogue.Groups[page])
            {
                int target=form.Genome[part];
                if(target==0)continue;
                bool matched=g[part]==target && (form.Genome.AspectRank(part)>0 || g.AspectRank(part)==0);
                if(matched)same++;
                float at=y+row++*step;
                var r=Center(left+width*.5f,at,width,step-2);
                bool hover=Target(r,Command.FindPart,(int)part);
                if(hover || row%2==1)Plate(r,hover?Hex(0x245346):Hex(0x133932),5);
                TextAt(Box(left+13,at-15,116,30),Catalogue.Pages[page],16,matched?Mint:Smoke);
                Illustration(part,left+134,at,step*.79f);
                TextAt(Box(left+160,at-15,209,30),Catalogue.Get(part).Name,17,hover?Gold:Ivory);
                if(g.AspectRank(part)>0)AspectIcon(g.AspectOf(part),left+width-64,at,Mathf.Min(23,step*.83f));
                TextAt(Box(left+width-105,at-15,70,30),target.ToString(),17,matched?Mint:Gold,TextAnchor.MiddleRight);
                if(matched)Glyph(Mark.Check,left+width-17,at,17,Mint);
                var aspect=form.Genome.AspectOf(part);
                if(aspect!=Aspect.None)
                {
                    at=y+row++*step;
                    matched=g.SameAspect(form.Genome,part);
                    if(matched)same++;
                    var aspectRow=Center(left+width*.5f,at,width,step-2);
                    hover=Target(aspectRow,Command.FindPart,(int)part);
                    Plate(aspectRow,hover?Hex(0x245346):Hex(0x183b35),5);
                    TextAt(Box(left+24,at-15,97,30),"Aspect",15,Gold);
                    AspectIcon(aspect,left+134,at,step*.74f);
                    TextAt(Box(left+160,at-15,213,30),aspect.ToString(),16,hover?Gold:Ivory);
                    TextAt(Box(left+width-105,at-15,70,30),form.Genome.AspectRank(part).ToString(),17,matched?Mint:Gold,TextAnchor.MiddleRight);
                    if(matched)Glyph(Mark.Check,left+width-17,at,17,Mint);
                }
                var branch=form.Genome.Path(part);
                if(branch==null)continue;
                at=y+row++*step;
                matched=g[branch.Id]==form.Genome[branch.Id];
                if(matched)same++;
                var pathRow=Center(left+width*.5f,at,width,step-2);
                hover=Target(pathRow,Command.FindPart,(int)part);
                Plate(pathRow,hover?Hex(0x245346):Hex(0x183b35),5);
                TextAt(Box(left+24,at-15,97,30),"Path",15,Gold);
                Glyph(Mark.Sprout,left+134,at,18,Mint);
                TextAt(Box(left+160,at-15,213,30),branch.Upgrade.Name,16,hover?Gold:Ivory);
                TextAt(Box(left+width-105,at-15,70,30),form.Genome[branch.Id].ToString(),17,matched?Mint:Gold,TextAnchor.MiddleRight);
                if(matched)Glyph(Mark.Check,left+width-17,at,17,Mint);
            }
            string status=!next.HasValue?"Exact match":same+" / "+form.Genome.Count+" ranks matched";
            Centered(Center(cx,box.y+543,310,40),status,20,Mint);
            bool effect=next.HasValue && !g.SameAspect(form.Genome,next.Value) && g[next.Value]==form.Genome[next.Value];
            string hint=effect?(form.Genome.AspectRank(next.Value)>0?
                form.Genome.AspectOf(next.Value)+" "+form.Genome.AspectRank(next.Value)+" on "+Catalogue.Get(next.Value).Name:
                "Remove "+g.AspectOf(next.Value)+" on "+Catalogue.Get(next.Value).Name):"Leave unlisted parts at rank zero.";
            Centered(Center(cx,box.y+581,300,35),hint,15,effect?Gold:Pale);
            string buttonText=(game.Pad?"A    ":"")+(!next.HasValue?"Back to designer":effect?"Find aspect":"Find next part");
            Button(Center(cx,box.y+636,265,49),next.HasValue?Command.FindPart:Command.Cancel,
                buttonText,18,true,(int)next.GetValueOrDefault());
            Centered(Center(cx,box.y+686,317,31),game.Pad?"B    Close":"Select a row to inspect that part.",15,Smoke);
        }

        void DialogBox()
        {
            Block();
            Plate(Center(W*.5f,Mid,W,H),Alpha(Hex(0x041818),.76f),0);
            float cx=W*.5f;
            float height = game.Window switch {
                Dialog.Recipe => 728, Dialog.Guide => 790, Dialog.Journal => 482, Dialog.Options => 713, _ => 265 };
            float width = game.Window==Dialog.Recipe?842:game.Window == Dialog.Guide ? 768 : game.Window == Dialog.Journal ? 682 : 496;
            var box = Center(cx,Mid,width,height);
            Frame(box,Ink,Gold,18,1.6f);
            Frame(Inset(box,6),Hex(0x0b2a27),Edge,15,1);
            float top=box.y;
            Tool(Center(box.xMax-41,top+42,36,36),Command.Cancel,Mark.Close,"Back");
            string title=game.Window switch {
                Dialog.Guide => "Controls", Dialog.Journal => "Saved creatures", Dialog.Recipe => "Form recipes",
                Dialog.Options => "Options", Dialog.Replace => "Replace this creature?", _ => "Leave Wildform?" };
            Centered(Center(cx,top+54,width,60),title,31,Ivory,true);
            Line(box.x+34,top+99,width-68,Edge);
            Glyph(Mark.Diamond,cx,top+99,12,Gold);

            if(game.Window==Dialog.Recipe) RecipePage(box);
            else if (game.Window == Dialog.Guide)
            {
                string[,] rows={
                    {"Designer","Keyboard & mouse","Controller"},
                    {"Select a trait","W / S","D-pad up / down"},
                    {"Example forms","F","LB from Body"},
                    {"Form recipes","I","Options menu"},
                    {"Switch category","Q / E","LB / RB"},
                    {"Add or remove rank","D / A     or     + / −","D-pad right / left"},
                    {"Add or preview ability","Enter","A"},
                    {"Open rank 5 paths","Enter or sprout","A"},
                    {"Edit part aspects","V","RT + A"},
                    {"Choose aspect target","V   or   [ / ]","Y in Aspects"},
                    {"Rotate","Drag    or    arrow keys","Right stick"},
                    {"Auto-rotate","O","Options menu"},
                    {"Zoom","Scroll    or    PgUp / PgDn","RT / LT"},
                    {"Reset camera","C","Press right stick"},
                    {"Idle / slow / fast","Space   or   1 / 2 / 3","X"},
                    {"Randomize","R","Y"},
                    {"Replay growth","G","Options menu"},
                    {"Undo / redo","Z / Y","Options menu"},
                    {"Save / load","J","View button"},
                    {"Hide interface","Tab","Press left stick"},
                    {"Options / back","M / Esc","Menu / B"}
                };
                for(int i=0;i<rows.GetLength(0);i++)
                for(int j=0;j<3;j++)
                {
                    float x=box.x+51+(j==0?0:j==1?229:486);
                    TextAt(Box(x,top+110+i*28,245,28),rows[i,j],16,i==0?Gold:j==0?Ivory:Pale);
                }
                Button(Center(cx,box.yMax-54,204,46),Command.Cancel,game.Pad?"B   Back":"Back",17,true);
            }
            else if(game.Window==Dialog.Journal)
            {
                for(int i=0;i<3;i++)
                {
                    var saved=game.Slots[i];
                    float y=top+161+i*93;
                    var row=Center(cx,y,width-64,83);
                    Frame(row,Hex(0x143b33),Hex(0x35584c));
                    TextAt(Box(row.x+16,y-32,262,36),"Slot "+(i+1),21,Ivory,TextAnchor.MiddleLeft,true);
                    string label=saved==null?"Empty":saved.Count+(saved.Count==1?" trait":" traits")+"   ·   Growth "+saved.Growth;
                    TextAt(Box(row.x+16,y+2,196,27),label,14,Smoke);
                    if(saved!=null)
                    {
                        int count=0;
                        if(saved.AspectCount>0)
                        {
                            TextAt(Box(row.x+94,y-31,112,34),saved.AspectCount+(saved.AspectCount==1?" aspect":" aspects"),14,Mint);
                            foreach(var group in Catalogue.Groups)
                            foreach(var part in group)
                            {
                                var a=saved.AspectOf(part);
                                if(a==Aspect.None || count==3)continue;
                                float at=row.x+212+count++*50;
                                Illustration(part,at,y,45);
                                Frame(Center(at+15,y+16,23,23),Ink,AspectColor(a),11);
                                AspectIcon(a,at+15,y+16,19);
                            }
                        }
                        for(int j=Catalogue.Items.Length-1;j>=0 && count<3;j--)
                            if(saved.Has((Trait)j) && saved.AspectRank((Trait)j)==0) Illustration((Trait)j,row.x+212+count++*50,y,45);
                    }
                    Button(Center(row.xMax-177,y,104,43),Command.Store,"Save",17,game.MenuIndex==2*i,i);
                    Button(Center(row.xMax-63,y,104,43),Command.Load,"Load",17,game.MenuIndex==2*i+1,i,saved!=null);
                }
                Centered(Center(cx,box.yMax-48,width-38,38),game.Pad?"D-pad   Choose       A   Select       B   Back":"Saved on this device. Loading can be undone.",15,Smoke);
            }
            else if (game.Window==Dialog.Options)
            {
                for(int i=0;i<WildformGame.Tools.Length;i++)
                {
                    var op=WildformGame.Tools[i];
                    string label=op.Item1==Command.AutoRotate ? (game.AutoRotate?"Stop auto-rotate":"Start auto-rotate") : op.Item2;
                    if(op.Item1==Command.Back && game.Embedded) label="Apply and return";
                    Button(Center(cx,top+143+i*52,339,44),op.Item1,label,17,game.MenuIndex==i);
                }
            }
            else
            {
                bool save=game.Window==Dialog.Replace;
                Centered(Center(cx,top+137,width-60,53),save ?
                    "This overwrites the design in slot "+(game.PendingSlot+1)+"." : "Any unsaved edits will be lost.",17,Pale);
                Button(Center(cx-96,top+203,174,48),Command.Cancel,"Cancel",18,game.MenuIndex==0);
                Button(Center(cx+96,top+203,174,48),Command.Confirm,save?"Replace":"Quit",18,game.MenuIndex==1);
            }
        }
    }
}
