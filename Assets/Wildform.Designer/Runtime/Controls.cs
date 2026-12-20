using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class WildformGame
    {
        bool dragging;
        bool aspectTrigger;
        Vector2Int held;
        float repeatAt;

        static bool Press(ButtonControl button) => button != null && button.wasPressedThisFrame;
        static bool Held(ButtonControl button) => button != null && button.isPressed;
        static int Axis(bool minus,bool plus) => (plus?1:0)-(minus?1:0);
        static int Wrap(int i,int count) => (i+count)%count;

        Vector2Int Navigation(Keyboard k,Gamepad p)
        {
            Vector2 axis = p?.dpad.ReadValue() ?? Vector2.zero;
            if (p!=null && axis.sqrMagnitude<.1f) axis=p.leftStick.ReadValue();
            bool menu = Title || Window!=Dialog.None;
            int x=Axis(axis.x<-.55f || Held(k?.aKey) || (menu&&Held(k?.leftArrowKey)),
                       axis.x>.55f || Held(k?.dKey) || (menu&&Held(k?.rightArrowKey)));
            int y=Axis(axis.y>.55f || Held(k?.wKey) || (menu&&Held(k?.upArrowKey)),
                       axis.y<-.55f || Held(k?.sKey) || (menu&&Held(k?.downArrowKey)));
            // Ignore the weaker axis on a diagonal, so navigating never also purchases a rank.
            if (x!=0 && y!=0) { if (Abs(axis.x)>Abs(axis.y)) y=0; else x=0; }
            var direction=new Vector2Int(x,y);
            if (direction==Vector2Int.zero) { held=default;return default; }
            if (direction==held && Time.unscaledTime<repeatAt) return default;
            repeatAt = Time.unscaledTime+(direction==held?.137f:.38f);
            held=direction;
            return direction;
        }

        void ReadControls(float dt)
        {
            var p=Gamepad.current;
            var k=Keyboard.current;
            var m=Mouse.current;
            var mouseMotion=m?.delta.ReadValue()??Vector2.zero;
            bool click=Press(m?.leftButton);
            float scroll=m?.scroll.ReadValue().y??0;
            var orbit=p?.rightStick.ReadValue()??Vector2.zero;
            float zoom=(p?.rightTrigger.ReadValue()??0)-(p?.leftTrigger.ReadValue()??0);
            bool shortcut=Held(p?.rightTrigger) && Press(p?.buttonSouth) && !Title && !Photo &&
                Window==Dialog.None && !OnAspects;
            if(!Held(p?.rightTrigger))aspectTrigger=false;
            if(shortcut)aspectTrigger=true;
            if(aspectTrigger)zoom=0;
            bool usingPad=p!=null && (p.wasUpdatedThisFrame &&
                (p.dpad.IsPressed() || p.leftStick.IsPressed() || orbit.sqrMagnitude>.02f || Abs(zoom)>.04f ||
                 Press(p.buttonSouth)||Press(p.buttonEast)||Press(p.buttonWest)||Press(p.buttonNorth)||
                 Press(p.leftShoulder)||Press(p.rightShoulder)||Press(p.startButton)||Press(p.selectButton)||
                 Press(p.leftStickButton)||Press(p.rightStickButton)));
            bool pointer=click||mouseMotion.sqrMagnitude>.1f||Abs(scroll)>.01f;
            bool useKeys=Press(k?.anyKey);
            if (usingPad || pointer || useKeys)
            {
                bool next=usingPad && !click;
                if (next!=Pad) { Pad=next; dirty=true; }
                Hit hit=pointer && !Pad && !dragging ? hud.Pick(hud.MousePosition(m.position.ReadValue())) : default;
                if (!hover.Is(hit.Command,hit.Id) || hover.Area!=hit.Area)
                {
                    hover=hit;
                    dirty=true;
                    if (Title && Window==Dialog.None && hit.Command!=Command.None)
                        MenuIndex=hit.Command==Command.Help?1:hit.Command==Command.Exit?2:0;
                }
            }
            if (click && hover.Command!=Command.None && !dragging)
            {
                Act(hover.Command,hover.Id);
                return;
            }
            bool cancel=Press(k?.escapeKey)||Press(p?.buttonEast);
            bool confirm=Press(k?.enterKey)||Press(k?.numpadEnterKey)||Press(p?.buttonSouth);
            bool options=Press(k?.mKey)||Press(p?.startButton);
            if (cancel || (options && Window!=Dialog.None)) { Act(Window!=Dialog.None?Command.Cancel:Command.Back);return; }
            if (Press(k?.f1Key)) { Act(Window==Dialog.Guide?Command.Cancel:Command.Help);return; }
            var nav=Navigation(k,p);
            if(Window==Dialog.Recipe)
            {
                if(Press(k?.iKey))Act(Command.Cancel);
                else if(nav!=Vector2Int.zero)Act(Command.BrowseRecipe,nav.y+nav.x);
                else if(Press(p?.leftShoulder))Act(Command.BrowseRecipe,-1);
                else if(Press(p?.rightShoulder))Act(Command.BrowseRecipe,1);
                else if(confirm)
                {
                    var next=Recipe.NextPart(History.Current);
                    if(next.HasValue)Act(Command.FindPart,(int)next.Value);
                    else Act(Command.Cancel);
                }
                return;
            }
            if (Window!=Dialog.None || Title)
            {
                if(nav!=Vector2Int.zero)
                {
                    int n=nav.y+nav.x;
                    MenuIndex=Window switch {
                        Dialog.Journal => Wrap(MenuIndex+2*nav.y,6)^(nav.x==0?0:1),
                        Dialog.Options => Wrap(MenuIndex+n,Tools.Length),
                        Dialog.Guide => 0,
                        Dialog.None => Wrap(MenuIndex+n,3),
                        _=> Wrap(MenuIndex+n,2)
                    };
                    dirty=true;
                }
                if(confirm||Press(k?.spaceKey)||options)
                {
                    switch(Window)
                    {
                        case Dialog.Journal: Act(MenuIndex%2==0?Command.Store:Command.Load,MenuIndex/2);break;
                        case Dialog.Guide: Act(Command.Cancel);break;
                        case Dialog.Options: Act(Tools[MenuIndex].Item1);break;
                        case Dialog.None: Act(MenuIndex==0?Command.Start:MenuIndex==1?Command.Help:Command.Exit);break;
                        default: Act(MenuIndex==0?Command.Cancel:Command.Confirm);break;
                    }
                }
                return;
            }

            if (Press(k?.tabKey)||Press(p?.leftStickButton)||(Photo && (confirm||options||Press(m?.rightButton))))
            { Act(Command.Hide);return; }
            if (Press(k?.spaceKey)||Press(p?.buttonWest)) Act(Command.Pose,((int)Speed+1)%3);
            else if(Press(k?.digit1Key)||Press(k?.numpad1Key)) Act(Command.Pose,0);
            else if(Press(k?.digit2Key)||Press(k?.numpad2Key)) Act(Command.Pose,1);
            else if(Press(k?.digit3Key)||Press(k?.numpad3Key)) Act(Command.Pose,2);
            if (Press(k?.cKey)||Press(p?.rightStickButton)||Press(m?.middleButton)) Act(Command.Center);
            else if (Press(k?.oKey)) Act(Command.AutoRotate);
            orbit.x+=Axis(Held(k?.leftArrowKey),Held(k?.rightArrowKey));
            orbit.y+=Axis(Held(k?.downArrowKey),Held(k?.upArrowKey));
            var delta=new Vector2(orbit.x*119,orbit.y*87)*dt;
            if (m!=null)
            {
                var pos=hud.MousePosition(m.position.ReadValue());
                bool stage=Photo||pos.x<hud.PanelX;
                if ((click||Press(m.rightButton)) && stage) dragging=true;
                if(!m.leftButton.isPressed && !m.rightButton.isPressed) dragging=false;
                if(dragging && !click) delta-=mouseMotion*(294f/Max(Screen.height,1));
                if(stage && scroll!=0) glade.Magnify(Clamp(scroll,-1,1)*.102f);
            }
            if(delta.sqrMagnitude>=.000001f)
            {
                if(AutoRotate) Act(Command.AutoRotate);
                glade.Orbit(delta);
            }
            zoom+=Axis(Held(k?.pageDownKey),Held(k?.pageUpKey));
            if(Abs(zoom)>.018f) glade.Magnify(zoom*dt*1.17f);
            if(Photo)return;

            bool aspectKey=Press(k?.vKey) || shortcut || (OnAspects && Press(p?.buttonNorth));
            if (options) Act(Command.Menu);
            else if (Press(k?.fKey)) Act(Command.Tab,FormsPage);
            else if(aspectKey)
            {
                if(OnAspects) Act(Command.AspectTargets);
                else Act(Command.OpenAspects,OnForms?-1:(int)Selected);
            }
            else if (Press(k?.iKey)) Act(Command.Recipe);
            else if (Press(k?.gKey)) Act(Command.Replay);
            else if (Press(k?.jKey)||Press(p?.selectButton)) Act(Command.Journal);
            else if (Press(k?.qKey)||Press(p?.leftShoulder)) Act(Command.Previous);
            else if (Press(k?.eKey)||Press(p?.rightShoulder)) Act(Command.Next);
            else if (Press(k?.rKey)||Press(p?.buttonNorth)) Act(Command.Random);
            else if (Press(k?.zKey)) Act(Held(k?.shiftKey)?Command.Redo:Command.Undo);
            else if (Press(k?.yKey)) Act(Command.Redo);
            else if (Press(k?.deleteKey)) Act(Command.Reset);
            else if(OnAspects)AspectControls(k,nav,confirm);
            else if(InPaths)
            {
                if(nav.y!=0) Act(Command.PickPath,Wrap(PathRow+nav.y,Options.Length));
                else if(nav.x>0||Press(k?.equalsKey)||Press(k?.numpadPlusKey))Act(Command.StageUp,PathRow);
                else if(nav.x<0||Press(k?.minusKey)||Press(k?.numpadMinusKey))Act(Command.StageDown,PathRow);
                else if(confirm)Act(History.Current[Options[PathRow].Id]>0?Command.Preview:Command.StageUp,PathRow);
            }
            else if (OnForms && nav!=Vector2Int.zero)
            {
                int next=Wrap(Row+nav.x,Form.All.Length);
                if(nav.y!=0)
                {
                    int line=Row/Form.Columns;
                    do
                    {
                        line=Wrap(line+nav.y,Form.Rows);
                        next=line*Form.Columns+Row%Form.Columns;
                    }while(next>=Form.All.Length);
                }
                Act(Command.Select,next);
            }
            else if (OnForms && confirm)
            {
                if (History.Current.Matches(Form.All[Row].Genome)) Act(Command.Tab,0);
                else Act(Command.Template,Row);
            }
            else if (nav.y!=0) Act(Command.Select,Wrap(Row+nav.y,Catalogue.Groups[Page].Length));
            else if (nav.x>0||Press(k?.equalsKey)||Press(k?.numpadPlusKey)) Act(Command.Add,Row);
            else if (nav.x<0||Press(k?.minusKey)||Press(k?.numpadMinusKey)) Act(Command.Subtract,Row);
            else if (confirm) Act(CanSpecialize?Command.Paths:History.Current.Has(Selected)?Command.Preview:Command.Add,Row);
        }
    }
}
