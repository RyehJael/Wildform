using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wildform
{
    public sealed partial class WildformGame
    {
        // Store the target by trait, not by list index. Adding a different
        // part, loading a save or restoring an undo step can reorder the list.
        public Trait? AspectTarget { get; private set; }
        public bool InTargets { get; private set; }
        public int TargetIndex { get; private set; }
        public readonly List<Trait> Targets=new();
        Trait? replayTarget;
        static int AspectRow(Aspect aspect)=>Mathf.Max(0,System.Array.IndexOf(Aspects.All,aspect));

        void RefreshTargets(Genome g)
        {
            Targets.Clear();
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
                if(g.Has(part) && Aspects.Supports(part))Targets.Add(part);
            int index=AspectTarget.HasValue?Targets.IndexOf(AspectTarget.Value):-1;
            TargetIndex=Mathf.Max(0,index);
            if(index>=0)return;
            AspectTarget=Targets.Count==0?null:Targets[0];
            if(!OnAspects)return;
            InTargets=false;
            Row=AspectTarget.HasValue?AspectRow(g.AspectOf(Selected)):0;
        }

        void FocusAspect(Trait? part)
        {
            InShape=false;
            Page=AspectPage;
            int index=part.HasValue?Targets.IndexOf(part.Value):-1;
            InTargets=index<0 && Targets.Count>1;
            TargetIndex=Mathf.Max(0,index);
            AspectTarget=Targets.Count==0?null:Targets[TargetIndex];
            Row=AspectTarget.HasValue?AspectRow(Displayed.AspectOf(Selected)):0;
            if(AspectTarget.HasValue && !InTargets)glade?.Reveal(Selected);
            if(RecipePart!=AspectTarget)RecipePart=null;
            repeatAt=float.PositiveInfinity;
        }

        void EditAspectPart()
        {
            if(!OnAspects)return;
            InTargets=false;
            var part=AspectTarget;
            if(!part.HasValue)
            {
                // Offer a concrete first part without modifying the design.
                foreach(var group in Catalogue.Groups)
                {
                    foreach(var candidate in group)
                        if(Aspects.Supports(candidate)) { part=candidate;break; }
                    if(part.HasValue)break;
                }
            }
            Page=part.HasValue?Catalogue.PageOf(part.Value):0;
            Row=part.HasValue?Catalogue.RowOf(part.Value):0;
            EditShape();
            if(part.HasValue)glade?.Reveal(part.Value);
        }

        void RankAspect(int row,int delta)
        {
            if(!AspectTarget.HasValue || InTargets || row<0 || row>=Aspects.All.Length)return;
            Row=row;
            var g=History.Current;
            var part=Selected;
            var aspect=Aspects.All[row];
            var other=g.AspectOf(part);
            int rank=aspect==other?g.AspectRank(part):0;
            if(delta<0 && rank==0)return;
            var next=g.WithAspect(part,aspect,Mathf.Clamp(rank+delta,0,Catalogue.MaxRank));
            if(next==g)return;
            Change(next);
            glade?.Reveal(part);
            if(other!=Aspect.None && other!=aspect)Tell(other+" replaced on "+g.Ability(part).Name);
        }

        void ClearAspect()
        {
            var g=History.Current;
            var part=Selected;
            var aspect=g.AspectOf(part);
            if(aspect==Aspect.None)return;
            Change(g.WithAspect(part,aspect,0));
            glade?.Reveal(part);
            Tell(aspect+" removed from "+g.Ability(part).Name);
        }

        void AspectControls(Keyboard k,Vector2Int nav,bool confirm)
        {
            if(Targets.Count==0)
            {
                if(confirm)Act(Command.EditPart);
                return;
            }
            if(InTargets)
            {
                if(nav!=Vector2Int.zero)
                {
                    int next=Wrap(TargetIndex+nav.x,Targets.Count);
                    if(nav.y!=0)
                    {
                        int line=TargetIndex/2;
                        do
                        {
                            line=Wrap(line+nav.y,(Targets.Count+1)/2);
                            next=2*line+TargetIndex%2;
                        } while(next>=Targets.Count);
                    }
                    Act(Command.FocusTarget,next);
                }
                else if(confirm)Act(Command.OpenAspects,(int)Targets[TargetIndex]);
                return;
            }
            if(Press(k?.leftBracketKey))Act(Command.CycleTarget,-1);
            else if(Press(k?.rightBracketKey))Act(Command.CycleTarget,1);
            else if(nav.y!=0)Act(Command.Select,Wrap(Row+nav.y,Aspects.All.Length));
            else if(nav.x>0||Press(k?.equalsKey)||Press(k?.numpadPlusKey))Act(Command.Add,Row);
            else if(nav.x<0||Press(k?.minusKey)||Press(k?.numpadMinusKey))Act(Command.Subtract,Row);
            else if(confirm)Act(Displayed.AspectOf(Selected)==Aspects.All[Row]?Command.Preview:Command.Add,Row);
        }
    }
}
