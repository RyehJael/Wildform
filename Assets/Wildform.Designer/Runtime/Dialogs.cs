using UnityEngine;
using static Wildform.Tints;

namespace Wildform
{
    public enum Dialog { None, Guide, Journal, Replace, Exit, Options, Recipe }

    public sealed partial class DesignerHud
    {
        void RecipePage(Rect box)
        {
            var form=game.Recipe;
            var target=form.Genome;
            var g=game.Displayed;
            var next=game.NextEdit;
            float cx=box.x+185, left=box.x+357;
            float width=box.xMax-left-36;
            bool variation=game.RecipeIndex>=Form.All.Length;
            TextAt(Center(cx,box.y+154,198,43),form.Name,29,Ivory,TextAnchor.MiddleCenter,true,fit:true);
            for(int side=-1;side<=1;side+=2)
            {
                var button=Center(cx+side*123,box.y+154,42,42);
                bool hover=Target(button,Command.BrowseRecipe,side);
                Frame(button,hover?Hex(0x245346):Ink,hover?Gold:Edge,20);
                Glyph(side<0?Mark.Left:Mark.Right,button.center.x,button.center.y,23,hover?Gold:Ivory);
            }
            float imageY=box.y+(variation?291:320);
            Paint(Center(cx,imageY,314,291),Pen.Aura,Alpha(Gold,.157f));
            Portrait(game.RecipeIndex,Center(cx,imageY,variation?260:308,variation?208:246));
            if(variation)
            {
                bool atStart=form.Basis==null?g.Empty:g.Matches(form.Basis.Genome);
                string basis=form.Basis?.Name??"blank";
                Button(Center(cx,box.y+427,278,40),Command.RecipeStart,
                    atStart?"At start   ·   "+basis:"Start from "+basis+(game.Pad?"   Y":"   R"),15,false,0,!atStart);
            }
            Centered(Center(cx,box.y+473,300,30),game.Pad?"LB / RB    Browse forms":"A / D    Browse forms",16,Smoke);
            TextAt(Box(left+13,box.y+109,119,33),"Category",16,Gold);
            TextAt(Box(left+153,box.y+109,192,33),"Part or detail",16,Gold);
            TextAt(Box(left+width-97,box.y+109,70,33),"Target",16,Gold,TextAnchor.MiddleRight);

            float step=Mathf.Min(42,501f/Mathf.Max(1,game.SheetEnd-game.SheetStart));
            for(int i=game.SheetStart;i<game.SheetEnd;i++)
            {
                var item=game.Checklist[i];
                var part=item.Part;
                bool selected=next.HasValue && item.Is(next.Value);
                float y=box.y+145+(i-game.SheetStart+.5f)*step;
                var r=Center(left+width*.5f,y,width,step-2);
                bool hover=Target(r,Command.RecipeItem,i);
                bool main=item.Kind==EditKind.Part;
                Plate(r,hover?Hex(0x245346):selected?Hex(0x244c3b):main?Hex(0x173d36):Hex(0x10322f),5);
                string category,label,value;
                float x=left+126;
                switch(item.Kind)
                {
                    case EditKind.Style:
                        category="Style";
                        var style=target.Path(part)??g.Path(part);
                        label=style.Upgrade.Name;
                        value=target[style.Id]>0?target[style.Id].ToString():"Remove";
                        Glyph(Mark.Sprout,x,y,18,Mint);
                        break;
                    case EditKind.Aspect:
                        category="Aspect";
                        var aspect=target.AspectOf(part);
                        if(aspect==Aspect.None)aspect=g.AspectOf(part);
                        label=aspect.ToString();
                        value=target.AspectRank(part)>0?target.AspectRank(part).ToString():"Remove";
                        AspectIcon(aspect,x,y,step*.74f);
                        break;
                    case EditKind.AspectBranch:
                        category="Path";
                        var path=AspectBranches.Get(target.AspectBranchOf(part))??AspectBranches.Get(g.AspectBranchOf(part));
                        label=path.Name;
                        value=target.AspectBranchRank(part)>0?target.AspectBranchRank(part).ToString():"Remove";
                        Glyph(Mark.Star,x,y,18,AspectColor(path.Parent));
                        break;
                    case EditKind.Shape:
                        category=target.HasChanges(item.Setting)?"Shape":"Reset";
                        var info=Modifiers.Get(item.Setting);
                        label=info.LabelFor(part);
                        value=info.Format(target[item.Setting]);
                        Glyph(Mark.Diamond,x,y,13,Mint);
                        break;
                    default:
                        category=Catalogue.Pages[Catalogue.PageOf(part)];
                        label=Catalogue.Get(part).Name;
                        value=target.Has(part)?target[part].ToString():"Remove";
                        Illustration(part,x,y,step*.82f);
                        break;
                }
                TextAt(Box(left+(main?13:25),y-14,89,28),category,main?16:15,selected?Gold:Smoke,fit:true);
                TextAt(Box(left+153,y-14,width-264,28),label,main?17:16,main||hover?Ivory:Pale,fit:true);
                TextAt(Box(left+width-106,y-14,76,28),value,17,item.Matched?Mint:Gold,TextAnchor.MiddleRight,fit:true);
                if(item.Matched)Glyph(Mark.Check,left+width-14,y,16,Mint);
                if(selected)Glyph(Mark.Right,left+width-14,y,15,Gold);
            }
            if(game.RecipeSheets>1)
            {
                float middle=left+width*.5f,y=box.y+678;
                Tool(Center(middle-129,y,40,40),Command.RecipeSheet,Mark.Up,"Previous page",true,false,-1);
                Tool(Center(middle+129,y,40,40),Command.RecipeSheet,Mark.Down,"Next page",true,false,1);
                string keys=game.Pad?"D-pad":"W / S";
                Centered(Center(middle,y,214,34),keys+"    ·    Page "+(game.RecipeSheet+1)+" of "+game.RecipeSheets,16,Pale);
            }

            string status=!next.HasValue?"Exact match":game.TargetsMet+" / "+game.Checklist.Count+" targets matched";
            Centered(Center(cx,box.y+514,315,40),status,20,Mint);
            string hint=next.HasValue?game.StepHint(next.Value):"Every part and setting matches.";
            TextAt(Center(cx,box.y+552,304,36),hint,16,Pale,TextAnchor.MiddleCenter,fit:true);
            string buttonText=(game.Pad?"A    ":"")+(next.HasValue?"Find next edit":"Back to designer");
            Button(Center(cx,box.y+606,265,48),next.HasValue?Command.FindPart:Command.Cancel,
                buttonText,18,true,next.HasValue?(int)next.Value.Part:0);
            if(next.HasValue)Button(Center(cx,box.y+664,265,43),Command.MatchStep,game.Pad?"X    Apply one step":"Apply one step    Space",16);
        }

        void DialogBox()
        {
            Block();
            Plate(Center(W*.5f,Mid,W,H),Alpha(Hex(0x041818),.76f),0);
            float cx=W*.5f;
            float height = game.Window switch {
                Dialog.Recipe => 728, Dialog.Guide => 790, Dialog.Journal => WildformGame.ClipboardEnabled?623:482, Dialog.Options => 713, _ => 265 };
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
                    {"Choose a part","W / A / S / D","D-pad"},
                    {"Fit or edit a part","Enter","A"},
                    {"Forms / switch group","F   /   F again","LB from Body / Y"},
                    {"Form recipes","I","Options menu"},
                    {"Switch category","Q / E","LB / RB"},
                    {"Select a setting","W / S","D-pad up / down"},
                    {"Adjust one step","A / D   or   − / +","D-pad left / right"},
                    {"Reset a setting","Backspace","Right stick click"},
                    {"Preview motion","Enter in part editor","A in part editor"},
                    {"Open styles","T","Y in part editor"},
                    {"Remove part","Remove button","LT + Y"},
                    {"Edit part aspects","V","RT + A"},
                    {"Choose aspect target","V   or   [ / ]","Y in Aspects"},
                    {"Rotate","Drag    or    arrow keys","Right stick"},
                    {"Auto-rotate","O","Options menu"},
                    {"Zoom","Scroll    or    PgUp / PgDn","RT / LT"},
                    {"Reset camera","C","RS outside part editor"},
                    {"Idle / slow / fast","Space   or   1 / 2 / 3","X"},
                    {"Randomize","R","Y in part browser"},
                    {"Replay edits","G","Options menu"},
                    {"Undo / redo","Z / Y","Options menu"},
                    {"Save / load","J","View button"},
                    {"Hide interface","Tab","Press left stick"},
                    {"Options / back","M / Esc","Menu / B"}
                };
                float spacing=588f/rows.GetLength(0);
                for(int i=0;i<rows.GetLength(0);i++)
                for(int j=0;j<3;j++)
                {
                    float x=box.x+51+(j==0?0:j==1?229:486);
                    TextAt(Box(x,top+110+i*spacing,245,spacing),rows[i,j],16,i==0?Gold:j==0?Ivory:Pale);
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
                    string label=saved==null?"Empty":saved.PartCount+(saved.PartCount==1?" part":" parts")+"   ·   "+saved.ModifierCount+(saved.ModifierCount==1?" setting":" settings");
                    TextAt(Box(row.x+16,y+2,170,27),label,14,Smoke,fit:true);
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
                if(WildformGame.ClipboardEnabled)
                {
                    Line(box.x+34,top+412,width-68,Edge);
                    Centered(Center(cx,top+441,width-70,32),"Share the current design",21,Ivory,true);
                    Button(Center(cx-150,top+491,284,48),Command.ExportCode,"Export to clipboard",17,game.MenuIndex==6);
                    Button(Center(cx+150,top+491,284,48),Command.ImportCode,"Import from clipboard",17,game.MenuIndex==7);
                    Centered(Center(cx,top+543,width-42,30),game.TransferNote ??
                        "Copy a Wildform code to share it, or paste one to edit it here.",16,game.TransferNote==null?Pale:Gold);
                }
                Centered(Center(cx,box.yMax-43,width-38,38),game.Pad?"D-pad   Choose       A   Select       B   Back":
                    WildformGame.ClipboardEnabled?"Imports and loads can be undone. Save to a slot to keep your changes.":"Saved in this browser. Loading can be undone.",15,Smoke);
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
