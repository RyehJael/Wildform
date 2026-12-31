using System;
using System.Linq;
using UnityEngine;

namespace Wildform.EditorTools
{
    public static class ProportionControlsValidation
    {
        static void Require(bool valid,string message)
        {
            if(!valid)throw new InvalidOperationException("Proportion controls failed for "+message);
        }

        public static void Check()
        {
            // Exercise the same commands as pointer and keyboard controls without
            // starting the scene, loading player slots or touching a real camera.
            var root=new GameObject("Proportion controls"){hideFlags=HideFlags.HideAndDontSave};
            root.SetActive(false);
            try
            {
                var game=root.AddComponent<WildformGame>();
                var parts=new[]{Trait.Length,Trait.Bulk,Trait.HighNeck,Trait.Pillars,Trait.TaperTail,Trait.Wings};
                var design=new Genome();
                foreach(var part in parts)design=design.With(part,4);
                game.Configure(design,_=>{});
                void Select(Trait part)
                {
                    game.Act(Command.Tab,Catalogue.PageOf(part));
                    game.Act(Command.Select,Catalogue.RowOf(part));
                }
                foreach(var part in parts)
                {
                    Select(part);
                    var size=Proportions.For(part).Value;
                    int max=Proportions.MaxSteps(size);
                    int before=game.History.Cursor;
                    game.Act(Command.SetProportion,max);
                    Require(game.Adjustment==size && game.History.Cursor==before+1 && game.Displayed[size]==max,part+" early adjustment");
                    game.Act(Command.Add,game.Row);
                    Require(game.Adjustment==size && game.Displayed[size]==max,part+" persists at five");
                    int growth=game.Displayed.Growth;
                    game.Act(Command.SetProportion,max+1);
                    game.Act(Command.Extend);
                    Require(game.History.Cursor==before+2 && game.Displayed[size]==max && game.Displayed.Growth==growth,part+" limit");
                    game.Act(Command.Shrink);
                    Require(game.Displayed[size]==max-1,part+" shrink");
                    game.Act(Command.Extend);
                    Require(game.Displayed[size]==max,part+" extend");
                    game.Act(Command.ResetProportion);
                    Require(game.Displayed[size]==0 && game.Displayed[part]==5,part+" reset");
                    game.Act(Command.Undo);
                    Require(game.Displayed[size]==max,part+" undo");
                    game.Act(Command.Redo);
                    Require(game.Displayed[size]==0,part+" redo");
                    game.Act(Command.Undo);
                }
                var all=game.Displayed;
                Require(CreatureCode.TryDecode(CreatureCode.Encode(all),out var copy) && copy.Matches(all),"all six in one code");
                game.Act(Command.Replay);
                Require(game.Replaying && game.History.Current==all && game.Displayed.Empty,"replay start");
                game.Act(Command.Replay);
                Require(!game.Replaying && game.Displayed==all,"replay stop");

                game.Act(Command.Tab,WildformGame.FormsPage);
                Require(game.Row==FormGrid.Realistic.Indices[0],"default form");
                game.Act(Command.Recipe);
                foreach(var grid in new[]{FormGrid.Realistic,FormGrid.Mythical})
                {
                    var ids=grid.Indices;
                    string[] names=grid==FormGrid.Realistic?
                        new[]{"Elephant","Snake","Shark","Squid","Stegosaurus","Moose","Hummingbird","Giraffe",
                            "Crocodile","Butterfly","Pterodactyl","Lion","Angelfish","Pufferfish","Sauropod",
                            "Octopus","Gorilla","Blue Whale","Tiger","Dolphin","Dragonfly","Ancient Tortoise","Sea Turtle"}:
                        new[]{"Kitsune","Dragon","Phoenix","Unicorn","Griffin","Mossbell","Water Dragon",
                            "River Drake","Aurelith","Thaloryn","Vespertine","Velisca","Nereth","Vaulith","Iskella"};
                    Require(ids.Select(i=>Form.RecipeAt(i).Name).SequenceEqual(names),"form categories");
                    for(int i=0;i<ids.Length;i++)
                    {
                        int index=ids[i],next=ids[(i+1)%ids.Length];
                        Require(game.Row==index && game.RecipeIndex==index,"recipe order "+names[i]);
                        Require(WildformGame.AdjacentForm(index,Vector2Int.right)==next &&
                            WildformGame.AdjacentForm(next,Vector2Int.left)==index,"horizontal navigation "+names[i]);
                        game.Act(Command.BrowseRecipe,1);
                    }
                    // A short final row must wrap to the top and back at the same horizontal position.
                    for(int i=(grid.Rows-1)*grid.Columns;i<ids.Length;i++)
                    {
                        int above=WildformGame.AdjacentForm(ids[i],Vector2Int.down);
                        int below=WildformGame.AdjacentForm(ids[i],Vector2Int.up);
                        Require(Array.IndexOf(ids,above)/grid.Columns==grid.Rows-2 &&
                            Array.IndexOf(ids,below)/grid.Columns==0 &&
                            WildformGame.AdjacentForm(above,Vector2Int.up)==ids[i] &&
                            WildformGame.AdjacentForm(below,Vector2Int.down)==ids[i],"vertical navigation "+names[i]);
                    }
                }
                Require(game.Row==FormGrid.Realistic.Indices[0],"recipe wrap");
                game.Act(Command.Cancel);
                int whaleIndex=Array.FindIndex(Form.All,f=>f.Name=="Blue Whale");
                game.Act(Command.Template,whaleIndex);
                var whale=game.Displayed;
                Require(game.OnForms && game.Row==whaleIndex && game.Recipe.Name=="Blue Whale" &&
                    whale.Matches(game.Recipe.Genome) && whale.Swims && whale[Branch.Rorqual]>0 &&
                    whale[Branch.BaleenHead]>0 && whale[Branch.FlukeTail]>0,"Blue Whale portrait and recipe");
                foreach(var (name,part) in new[]{("Water Dragon",Trait.Length),("Sauropod",Trait.HighNeck)})
                {
                    int index=Array.FindIndex(Form.All,f=>f.Name==name);
                    Require(index>=0,name+" recipe");
                    var form=Form.All[index];
                    game.Act(Command.Template,index);
                    Require(game.OnForms && game.Adjustment==null && game.Displayed.Matches(form.Genome),form.Name);
                    var size=Proportions.For(part).Value;
                    Select(part);
                    game.Act(Command.ResetProportion);
                    game.Act(Command.Recipe);
                    Require(game.Recipe.NextPart(game.Displayed)==part,form.Name+" missing proportion");
                    game.Act(Command.FindPart,(int)part);
                    Require(game.Window==Dialog.None && game.Selected==part && game.Adjustment==size,form.Name+" recipe link");
                    game.Act(Command.SetProportion,form.Genome[size]);
                    Require(!form.NextPart(game.Displayed).HasValue && game.Displayed.Matches(form.Genome),form.Name+" restored");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
    }
}
