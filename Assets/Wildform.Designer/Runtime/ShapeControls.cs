using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class WildformGame
    {
        // Public values retained for hosts that read the designer cursor.
        // The base stage and the entire detail list always share one view.
        public int SettingsPerPage=>Modifiers.MaxDetails;
        public bool InShape { get; private set; }
        public int Setting { get; private set; }
        public int FirstSetting=>0;
        public IReadOnlyList<ModifierInfo> Settings => Modifiers.For(Selected);

        // The two optional frame additions follow the eight body plans in the
        // palette. Keep catalogue indices stable for integrations and old tools.
        public int PaletteRow(int index) => Page==0?Wrap(index+2,Catalogue.Groups[0].Length):index;
        int FirstRow(Genome design)
        {
            for(int i=0;i<Catalogue.Groups[Page].Length;i++)
            {
                int row=PaletteRow(i);
                if(design.Has(Catalogue.Groups[Page][row]))return row;
            }
            return PaletteRow(0);
        }

        int AdjacentPart(Vector2Int direction)
        {
            int total=Catalogue.Groups[Page].Length;
            int index=Page==0?Wrap(Row-2,total):Row;
            if(direction.y==0)return PaletteRow(Wrap(index+direction.x,total));
            int line=index/2;
            do
            {
                line=Wrap(line+direction.y,(total+1)/2);
            } while(2*line+index%2>=total);
            return PaletteRow(2*line+index%2);
        }

        void FocusSetting(int index)
        {
            Setting=Clamp(index,0,Settings.Count);
        }

        void EditShape(Modifier? focus=null)
        {
            InPaths=false;
            InShape=!OnForms && !OnAspects && Displayed.Has(Selected);
            // The final address wraps straight to detail zero on Down.
            FocusSetting(Settings.Count);
            if(focus.HasValue)
                for(int i=0;i<Settings.Count;i++)
                    if(Settings[i].Id==focus.Value) { FocusSetting(i);break; }
            repeatAt=float.PositiveInfinity;
        }

        void Fit(int row)
        {
            if(OnForms || OnAspects || row<0 || row>=Catalogue.Groups[Page].Length)return;
            Row=row;
            if(RecipePart!=Selected)RecipePart=null;
            var current=History.Current;
            var replace=current.Conflict(Selected);
            Change(current.Equip(Selected));
            EditShape();
            glade?.Reveal(Selected);
            if(replace.HasValue)Tell(Catalogue.Get(replace.Value).Name+" replaced");
        }

        void Tune(int index,Command command)
        {
            if(!InShape || InPaths || index<0 || index>Settings.Count)return;
            FocusSetting(index);
            var current=History.Current;
            int by=command==Command.Increase?1:-1;
            bool reset=command==Command.DefaultSetting;
            Genome next;
            if(index==Settings.Count)
            {
                // Keep removal separate from the lowest visual stage.
                int value=reset?Genome.BaseStage(Selected):Max(1,current[Selected]+by);
                next=current.With(Selected,value);
            }
            else
            {
                var id=Settings[index].Id;
                next=reset?current.Reset(id):new DesignStep(Selected,id,by).Apply(current);
            }
            Change(next,true);
        }

        void ShapeKeys(Keyboard k,Gamepad p,Vector2Int nav,bool confirm)
        {
            if(Press(p?.buttonNorth) && Held(p?.leftTrigger)) Act(Command.Remove);
            else if(Press(k?.tKey) || Press(p?.buttonNorth))
            {
                if(CanSpecialize)Act(Command.Paths,Row);
            }
            else if(Press(k?.pKey) || confirm)Act(Command.Preview,Row);
            else if(Press(k?.backspaceKey) || Press(p?.rightStickButton))Act(Command.DefaultSetting,Setting);
            else if(nav.y!=0) Act(Command.PickSetting,Wrap(Setting+nav.y,Settings.Count+1));
            else if(nav.x>0 || Press(k?.equalsKey) || Press(k?.numpadPlusKey)) Act(Command.Increase,Setting);
            else if(nav.x<0 || Press(k?.minusKey) || Press(k?.numpadMinusKey)) Act(Command.Decrease,Setting);
        }

        void Guide(Trait part,EditKind? requested=null,Modifier setting=default)
        {
            InTargets=false;
            RecipePart=part;
            Page=Catalogue.PageOf(part);
            Row=Catalogue.RowOf(part);
            Open(Dialog.None);
            var g=History.Current;
            var target=Recipe.Genome;
            var step=g.NextStep(target,part);
            var kind=g.Has(part)?requested??step?.Kind:EditKind.Part;
            Modifier? focus=kind==EditKind.Shape?requested.HasValue?setting:step?.Modifier:null;
            EditShape(focus);
            glade?.Reveal(part);
            if(kind==EditKind.Style)ShowPaths(Row);
            if(kind is EditKind.Aspect or EditKind.AspectBranch)
            {
                FocusAspect(part);
                var a=target.AspectOf(part);
                Row=AspectRow(a==Aspect.None?g.AspectOf(part):a);
                if(kind==EditKind.AspectBranch && PathsOpen && (a==Aspect.None || a==g.AspectOf(part)))
                    Row=EffectRow(target.AspectBranchRank(part)>0?target:g,part);
            }
            if(kind==EditKind.Part && InShape)FocusSetting(Settings.Count);
            if(focus.HasValue)
            {
                var info=Modifiers.Get(focus.Value);
                Tell(Recipe.Name+"   ·   "+info.LabelFor(part)+"  "+info.Format(target[focus.Value]));
            }
            else Tell(step.HasValue?Recipe.Name+"   ·   "+StepHint(step.Value):"Part matched");
        }

        public string StepHint(DesignStep step)
        {
            var target=Recipe.Genome;
            var part=step.Part;
            string prefix=Window==Dialog.Recipe && step.Kind!=EditKind.Part?Catalogue.Get(part).Name+"   ·   ":"";
            switch(step.Kind)
            {
                case EditKind.Style:
                    string name=Branches.Get(step.Style).Upgrade.Name;
                    return prefix+(target[step.Style]==0?"Remove "+name:name+"  "+target[step.Style]);
                case EditKind.Aspect:
                    return prefix+(target.AspectRank(part)==0?"Remove "+step.Aspect:step.Aspect+"  "+target.AspectRank(part));
                case EditKind.AspectBranch:
                    var path=AspectBranches.Get(step.Path);
                    return prefix+(target.AspectBranchRank(part)==0?"Remove "+path.Name:path.Name+"  "+target.AspectBranchRank(part));
                case EditKind.Shape:
                    var info=Modifiers.Get(step.Modifier);
                    return prefix+(target.HasChanges(info.Id)?"":"Reset ")+info.LabelFor(part)+"  "+info.Format(target[info.Id]);
                default:
                    return target.Has(part)?Catalogue.Get(part).Name+"  ·  Stage "+target[part]:"Remove "+Catalogue.Get(part).Name;
            }
        }
    }
}
