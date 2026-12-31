using System.Collections.Generic;

namespace Wildform
{
    public sealed partial class WildformGame
    {
        // Keep each part, its style and its settings together on one page.
        // A checklist row selects an editor. Only MatchStep modifies a design.
        internal readonly struct RecipeItem
        {
            public readonly Trait Part;
            public readonly EditKind Kind;
            public readonly Modifier Setting;
            public readonly bool Matched;

            public RecipeItem(Trait part,EditKind kind,bool matched,Modifier setting=default)
            { Part=part;Kind=kind;Matched=matched;Setting=setting; }

            public bool Is(DesignStep step) => Part==step.Part && Kind==step.Kind &&
                (Kind!=EditKind.Shape || Setting==step.Modifier);
        }

        internal readonly List<RecipeItem> Checklist=new();
        readonly List<int> sheetStarts=new();
        public int RecipeSheet { get; private set; }
        public int RecipeSheets => sheetStarts.Count;
        internal int SheetStart => sheetStarts[RecipeSheet];
        internal int SheetEnd => RecipeSheet+1<RecipeSheets?sheetStarts[RecipeSheet+1]:Checklist.Count;
        internal int TargetsMet { get; private set; }
        internal DesignStep? NextEdit { get; private set; }

        void ReadRecipe()
        {
            var g=History.Current;
            var target=Recipe.Genome;
            NextEdit=g.NextStep(target);
            Checklist.Clear();
            sheetStarts.Clear();
            sheetStarts.Add(0);
            RecipeSheet=TargetsMet=0;
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                int start=Checklist.Count;
                if(!target.Has(part))
                {
                    // A replacement already removes its old occupant.
                    if(!g.Has(part) || target.Conflict(part).HasValue)continue;
                    Checklist.Add(new RecipeItem(part,EditKind.Part,false));
                }
                else
                {
                    Checklist.Add(new RecipeItem(part,EditKind.Part,g[part]==target[part]));
                    var style=target.Path(part)??g.Path(part);
                    if(style!=null)Checklist.Add(new RecipeItem(part,EditKind.Style,g[style.Id]==target[style.Id]));
                    if(target.AspectRank(part)>0 || g.AspectRank(part)>0)
                        Checklist.Add(new RecipeItem(part,EditKind.Aspect,g.AspectOf(part)==target.AspectOf(part) &&
                            g.AspectRank(part)==target.AspectRank(part)));
                    if(target.AspectBranchRank(part)>0 || g.AspectBranchRank(part)>0)
                        Checklist.Add(new RecipeItem(part,EditKind.AspectBranch,g.SameAspect(target,part)));
                    foreach(var option in Modifiers.ReplayFor(part))
                    {
                        var id=option.Id;
                        if(target.Owner(id)!=part || !target.HasChanges(id) && !(g.Has(part) && g.HasChanges(id)))continue;
                        bool matched=g.Has(part) && g[id]==target[id] && g.HasChanges(id)==target.HasChanges(id);
                        Checklist.Add(new RecipeItem(part,EditKind.Shape,matched,id));
                    }
                }
                if(Checklist.Count-sheetStarts[RecipeSheets-1]>18)sheetStarts.Add(start);
                for(int i=start;i<Checklist.Count;i++)
                {
                    if(Checklist[i].Matched)TargetsMet++;
                    if(NextEdit is DesignStep pending && Checklist[i].Is(pending))RecipeSheet=RecipeSheets-1;
                }
            }
        }

        void ReadTarget(int index)
        {
            if((uint)index>=Checklist.Count)return;
            var row=Checklist[index];
            Guide(row.Part,row.Kind,row.Setting);
        }

        void StartVariation()
        {
            if(Window!=Dialog.Recipe || RecipeIndex<Form.All.Length)return;
            var start=Recipe.Basis?.Genome??new Genome();
            if(!History.Current.Matches(start))
            {
                glade?.Reset();
                Change(start);
            }
            ReadRecipe();
        }
    }
}
