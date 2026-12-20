using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    [DisallowMultipleComponent]
    public sealed partial class WildformGame : MonoBehaviour
    {
        public readonly Lineage History = new();
        public readonly Genome[] Slots = new Genome[3];
        public bool Title { get; private set; } = true;
        public bool Photo { get; private set; }
        public bool AutoRotate { get; private set; }
        public MotionSpeed Speed { get; private set; }
        public bool Moving => Speed!=MotionSpeed.Idle;
        public bool Pad { get; private set; }
        public Dialog Window { get; private set; }
        public int MenuIndex { get; private set; }
        public int PendingSlot { get; private set; }
        public int RecipeIndex { get; private set; }
        public Form Recipe => Form.All[RecipeIndex];
        public Trait? RecipePart { get; private set; }
        public int Page { get; private set; }
        public int Row { get; private set; }
        public bool InPaths { get; private set; }
        public int PathRow { get; private set; }
        public BranchInfo[] Options => Branches.For(Selected);
        public bool CanSpecialize => !OnForms && !OnAspects && Displayed[Selected]==Catalogue.MaxRank && Options.Length>0;
        public int ReplayStep { get; private set; } = -1;
        public bool Replaying => ReplayStep>=0;
        public Genome Displayed => Replaying ? History.At(ReplayStep) : History.Current;
        int replayPage, replayRow;
        float replayTimer;
        public static int AspectPage => Catalogue.Pages.Length;
        public static int FormsPage => AspectPage+1;
        public bool OnForms => Page==FormsPage;
        public bool OnAspects => Page==AspectPage;
        public Trait Selected => OnForms ? Trait.Length : OnAspects ? AspectTarget??Trait.Length : Catalogue.Groups[Page][Row];
        public string Notice { get; private set; }
        public static readonly (Command,string)[] Tools = {
            (Command.Journal,"Save / Load"), (Command.Replay,"Replay growth"), (Command.Undo,"Undo"), (Command.Redo,"Redo"),
            (Command.Reset,"Start over"), (Command.Center,"Reset view"), (Command.AutoRotate,"Auto-rotate"), (Command.Hide,"Hide interface"),
            (Command.Recipe,"Form recipes"), (Command.Help,"Controls"), (Command.Back,"Title screen")
        };

        const string Prefix = "Wildform.Lineage.v1.";
        const float OrbitDegreesPerSecond = 12;
        readonly System.Random random = new();
        DesignerHud hud;
        Glade glade;
        Creature creature;
        Shader skin;
        bool dirty = true;
        float growth, elapsed, messageTime;
        Trait? preview;
        Hit hover;

        Action<Genome> onApply;
        public bool Embedded => onApply != null;

        /// <summary>Call from the host scene's Awake, before the designer starts.
        /// Back from the top level returns the edited genome to the host.</summary>
        public void Configure(Genome initial, Action<Genome> apply)
        {
            if (hud != null || Embedded) throw new InvalidOperationException("Configure the designer once before Start.");
            onApply = apply ?? throw new ArgumentNullException(nameof(apply));
            History.Record(initial);
            ChooseFirstTrait(History.Current);
            Title = false;
        }

        void Start()
        {
            if (!Embedded) Application.targetFrameRate = 120;
            glade = new Glade(Camera.main);
            skin = Resources.Load<Shader>("Wildform/Porcelain");
            hud = new DesignerHud(this);
            Pad = UnityEngine.InputSystem.Gamepad.current!=null && UnityEngine.InputSystem.Mouse.current==null;
            for (int i = 0; i < Slots.Length; i++)
                if (Genome.TryDecode(PlayerPrefs.GetString(Prefix+i),out var record)) Slots[i]=record;
            Show(Embedded ? History.Current : Genome.Showcase,false);
            hud.UpdateView(default);
        }

        void Show(Genome genome, bool effect)
        {
            var previous=creature;
            creature = new Creature(transform,genome,skin,effect?previous:null);
            previous?.Dispose();
            preview = null;
            elapsed = 1;
            growth = effect ? 0 : 1;
            if(!Title)glade.Suggest(genome);
            RefreshTargets(genome);
            if(InPaths && !CanSpecialize) InPaths=false;
            if (effect) glade.Burst(creature,false);
            dirty = true;
        }

        void Update()
        {
            // Keep offline captures on the engine's fixed playback clock.
            float dt=Min(Time.captureDeltaTime>0?Time.captureDeltaTime:Time.unscaledDeltaTime,.0625f);
            if (hud.Resize()) dirty = true;
            ReadControls(dt);
            if (Replaying && (replayTimer-=dt)<=0) AdvanceReplay();
            if (messageTime>0 && (messageTime-=dt)<=0) { Notice=null;dirty=true; }
            elapsed = Min(1,elapsed+dt/1.15f);
            if (elapsed>=1) preview=null;
            growth = Min(1,growth+dt/.47f);
            creature.Animate(dt,Title?MotionSpeed.Idle:Speed,preview,elapsed,growth);
            if (AutoRotate && !Title && Window==Dialog.None)
                glade.Orbit(new Vector2(OrbitDegreesPerSecond*dt,0));
            glade.Frame(creature,dt,hud.Focus,Title,Photo,preview.HasValue ? elapsed : growth);
            if (dirty)
            {
                hud.UpdateView(hover);
                dirty=false;
            }
        }

        void Tell(string message)
        {
            Notice=message;
            messageTime=1.65f;
            dirty=true;
        }

        void Open(Dialog window)
        {
            Window=window;
            MenuIndex=0;
            hover=default;
            dirty=true;
            dragging=false;
            Notice=null;
            messageTime=0;
        }

        void Save(int slot)
        {
            var g=History.Current;
            PlayerPrefs.SetString(Prefix+slot,g.Encode());
            PlayerPrefs.Save();
            Slots[slot]=g;
            Open(Dialog.None);
            Tell("Saved to slot "+(slot+1));
        }

        void Change(Genome next)
        {
            History.Record(next);
            if (History.Current!=creature.Genes) Show(History.Current,true);
        }

        // Play the current branch without ever moving the undo cursor. A new
        // design starts at the last empty form, even after several resets.
        void StartReplay()
        {
            if(History.Current.Empty) { Tell("Add a trait to replay growth");return; }
            replayPage=Page;
            replayRow=Row;
            replayTarget=AspectTarget;
            InTargets=false;
            ReplayStep=History.Cursor-1;
            while(ReplayStep>0 && !History.At(ReplayStep).Empty)ReplayStep--;
            replayTimer=.85f;
            Show(Displayed,false);
        }

        void AdvanceReplay()
        {
            if(ReplayStep==History.Cursor) { StopReplay();return; }
            Genome before=Displayed;
            ReplayStep++;
            for (int j=0;j<Catalogue.Items.Length;j++)
            {
                Trait part=(Trait)j;
                if(Displayed.SamePart(before,part))continue;
                if(Displayed[part]<before[part] && Displayed.Count>=before.Count)continue;
                if(Displayed.Has(part) && Displayed[part]==before[part] && Displayed.Path(part)==before.Path(part) &&
                   (Displayed.AspectOf(part)!=before.AspectOf(part) || Displayed.AspectRank(part)!=before.AspectRank(part)))
                {
                    Page=AspectPage;
                    AspectTarget=part;
                    InPaths=false;
                    Row=AspectRow(Displayed.AspectRank(part)>0 ? Displayed.AspectOf(part) : before.AspectOf(part));
                }
                else
                {
                    InPaths=Displayed[part]==before[part] && Displayed[part]==Catalogue.MaxRank;
                    if(InPaths)PickActivePath(part,Displayed);
                    Page=Catalogue.PageOf(part); Row=Catalogue.RowOf(part);
                }
                glade.Reveal(part);
                break;
            }
            Show(Displayed,true);
            replayTimer=1.04f;
        }

        void StopReplay()
        {
            ReplayStep=-1;
            InPaths=false;
            Page=replayPage;
            Row=replayRow;
            AspectTarget=replayTarget;
            if (creature.Genes!=History.Current) Show(History.Current,false);
            else RefreshTargets(History.Current);
            dirty=true;
        }

        void PickActivePath(Trait parent,Genome genes)
        {
            var selected=genes.Path(parent);
            PathRow=Max(0,Array.IndexOf(Branches.For(parent),selected));
        }

        void ShowPaths(int row)
        {
            if(OnForms || OnAspects)return;
            Row=row;
            if(!CanSpecialize)return;
            InPaths=true;
            PickActivePath(Selected,History.Current);
            if(RecipePart==Selected && Recipe.Genome.Path(Selected) is BranchInfo suggestion)
                PathRow=Array.IndexOf(Options,suggestion);
            glade.Reveal(Selected);
            // Holding Right to reach rank five should stop at the choice.
            repeatAt=float.PositiveInfinity;
        }

        void Stage(int row,int delta)
        {
            if(!InPaths || !CanSpecialize || row<0 || row>=Options.Length)return;
            PathRow=row;
            var path=Options[row];
            var g=History.Current;
            var next=g.With(path.Id,g[path.Id]+delta);
            if(next==g)return;
            Change(next);
            glade.Reveal(Selected);
        }

        void Rank(int row, int delta)
        {
            Row=row;
            var current=History.Current;
            var t=Selected;
            Trait? replaced=current.Conflict(t);
            int target=Clamp(current[t]+delta,0,Catalogue.MaxRank);
            if (target==current[t])
            {
                if(delta>0 && CanSpecialize)ShowPaths(row);
                return;
            }
            if (target>0) glade.Reveal(t);
            Change(current.With(t,target));
            if (replaced.HasValue) Tell(Catalogue.Get(replaced.Value).Name+" replaced");
            if(target==Catalogue.MaxRank && CanSpecialize)Tell(Options.Length==1?"Specialization unlocked":Options.Length+" paths unlocked");
            else if(current.Path(t) is BranchInfo old)Tell(old.Upgrade.Name+" removed");
        }

        void ChooseFirstTrait(Genome g)
        {
            for (int i=0;i<Catalogue.Items.Length;i++)
                if(g.Has((Trait)i)) { Page=Catalogue.PageOf((Trait)i);Row=Catalogue.RowOf((Trait)i);return; }
            Row=Page=0;
        }

        public void Act(Command command,int id=0)
        {
            dirty=true;
            Notice=null;
            if (Replaying && command is not (Command.Pose or Command.Center or Command.AutoRotate or Command.Hide))
            {
                StopReplay();
                if(command is Command.Replay or Command.Back or Command.Preview or Command.Add or Command.Subtract
                    or Command.Select or Command.Paths or Command.PickPath or Command.StageUp or Command.StageDown
                    or Command.ClearAspect or Command.FocusTarget or Command.CycleTarget or Command.AspectTargets) return;
            }
            if(OnAspects && Window==Dialog.None && command==Command.Back && !Photo)
            {
                if(InTargets)InTargets=false;
                else EditAspectPart();
                return;
            }
            if(InPaths && Window==Dialog.None && command==Command.Back && !Photo)
            {
                InPaths=false;
                return;
            }
            if(command is Command.Tab or Command.Template or Command.Load or Command.Random or Command.Reset
                or Command.Replay or Command.FindPart or Command.ClosePaths or Command.Select or Command.OpenAspects) InPaths=false;
            if(command is Command.Tab or Command.Template or Command.Load or Command.Random or Command.Reset
                or Command.Replay or Command.FindPart or Command.OpenAspects or Command.EditPart) InTargets=false;
            if(command is Command.Tab or Command.Template or Command.Reset or Command.Load or Command.Random
                or Command.Recipe or Command.Back or Command.Replay or Command.Select)
                RecipePart=null;
            if (Window==Dialog.Options) Open(Dialog.None);
            if (OnForms && (command==Command.Add || command==Command.Preview)) command=Command.Template;
            if (OnForms && command==Command.Subtract) return;
            switch (command)
            {
                case Command.Start:
                    Title=false;
                    Open(Dialog.None);
                    glade.Reset(true);
                    Show(History.Current,false);
                    break;
                case Command.Exit: Open(Dialog.Exit);break;
                case Command.Menu: Open(Dialog.Options);break;
                case Command.Replay: StartReplay();break;
                case Command.Help: Open(Dialog.Guide);break;
                case Command.Journal: Open(Dialog.Journal);break;
                case Command.Recipe:
                    if(OnForms)RecipeIndex=Row;
                    Open(Dialog.Recipe);
                    break;
                case Command.BrowseRecipe:
                    RecipeIndex=Wrap(RecipeIndex+id,Form.All.Length);
                    if(OnForms)Row=RecipeIndex;
                    break;
                case Command.FindPart:
                    var part=(Trait)id;
                    RecipePart=part;
                    Page=Catalogue.PageOf(part);
                    Row=Catalogue.RowOf(part);
                    Open(Dialog.None);
                    if(!History.Current.SameAspect(Recipe.Genome,part) && History.Current[part]==Recipe.Genome[part])
                    {
                        FocusAspect(part);
                        var desired=Recipe.Genome.AspectOf(part);
                        if(desired!=Aspect.None)Row=AspectRow(desired);
                        Tell(Recipe.Name+"  ·  "+(desired==Aspect.None?"Remove "+History.Current.AspectOf(part):
                            desired+"  ·  Rank "+Recipe.Genome.AspectRank(part)));
                        break;
                    }
                    if(CanSpecialize && History.Current[part]==Recipe.Genome[part] &&
                        (Recipe.Genome.Path(part)!=null || History.Current.Path(part)!=null))
                    {
                        ShowPaths(Row);
                        var goal=Recipe.Genome.Path(part);
                        Tell(goal==null?"Remove the active path":goal.Upgrade.Name+"  ·  Rank "+Recipe.Genome[goal.Id]);
                        break;
                    }
                    string step=Recipe.Genome.Has(part)?Catalogue.Get(part).Name+"  ·  Rank "+Recipe.Genome[part]:
                        "Remove "+Catalogue.Get(part).Name;
                    Tell(Recipe.Name+"  ·  "+step);
                    break;
                case Command.Cancel: Open(Dialog.None);break;
                case Command.Confirm:
                    if(Window==Dialog.Replace) Save(PendingSlot);
                    else if(Window==Dialog.Exit)
                    {
#if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying=false;
#else
                        Application.Quit();
#endif
                    }
                    break;
                case Command.Back:
                    if (Photo) Photo=false;
                    else if (Window!=Dialog.None) Open(Dialog.None);
                    else if (Embedded) onApply(History.Current);
                    else if(Title) Open(Dialog.Exit);
                    else
                    {
                        Title=true;
                        AutoRotate=false;
                        Open(Dialog.None);
                        Show(History.Current.Empty?Genome.Showcase:History.Current,false);
                        glade.Reset(true);
                    }
                    break;
                case Command.Store:
                    if(Slots[id]!=null) { PendingSlot=id;Open(Dialog.Replace); }
                    else Save(id);
                    break;
                case Command.Load:
                    if (Slots[id]!=null)
                    {
                        Open(Dialog.None);
                        glade.Reset();
                        Change(Slots[id]);
                        ChooseFirstTrait(Slots[id]);
                        glade.Suggest(Slots[id]);
                        Tell("Loaded slot "+(id+1));
                    }
                    else Tell("This slot is empty");
                    break;
                case Command.Undo:
                case Command.Redo:
                    bool undo=command==Command.Undo;
                    if(undo ? History.CanUndo : History.CanRedo)
                    {
                        if(undo)History.Undo();
                        else History.Redo();
                        Show(History.Current,true);
                        if(OnAspects && AspectTarget.HasValue && History.Current.AspectRank(Selected)>0)
                            Row=AspectRow(History.Current.AspectOf(Selected));
                    }
                    else Tell(undo?"No edits to undo":"No edits to redo");
                    break;
                case Command.Random:
                    glade.Reset();
                    Change(Genome.Surprise(random));
                    ChooseFirstTrait(History.Current);
                    break;
                case Command.Reset:
                    Change(new Genome());
                    Page=Row=0;
                    glade.Reset();
                    break;
                case Command.Next: Act(Command.Tab,Wrap(Page+1,FormsPage+1));break;
                case Command.Previous: Act(Command.Tab,Wrap(Page-1,FormsPage+1));break;
                case Command.Template:
                    Page=FormsPage;
                    RecipeIndex=Row=id;
                    var form=Form.All[id];
                    Change(form.Genome);
                    glade.SetAngle(form.Angle,form.Elevation);
                    break;
                case Command.Tab:
                    if(id<0 || id>FormsPage)return;
                    if(id==AspectPage)
                    {
                        FocusAspect(!OnForms && !OnAspects && Targets.Contains(Selected)?Selected:AspectTarget);
                        break;
                    }
                    Page=id;
                    Row=0;
                    if (OnForms)
                    {
                        int match=Form.IndexOf(History.Current);
                        Row=Max(0,match);
                    }
                    if (!OnForms)
                    {
                        int equipped=Array.FindIndex(Catalogue.Groups[Page],History.Current.Has);
                        if (equipped>=0) Row=equipped;
                    }
                    break;
                case Command.OpenAspects: FocusAspect((Trait)id);break;
                case Command.AspectTargets:
                    if(OnAspects && Targets.Count>0)
                    {
                        InTargets=!InTargets;
                        TargetIndex=Targets.IndexOf(Selected);
                    }
                    break;
                case Command.CycleTarget:
                    if(OnAspects && Targets.Count>0)
                        FocusAspect(Targets[Wrap(Targets.IndexOf(Selected)+id,Targets.Count)]);
                    break;
                case Command.FocusTarget:
                    if(InTargets && id>=0 && id<Targets.Count)TargetIndex=id;
                    break;
                case Command.ClearAspect:
                    if(OnAspects && AspectTarget.HasValue)ClearAspect();
                    break;
                case Command.EditPart: EditAspectPart();break;
                case Command.Select:
                    if(OnAspects && (id<0 || id>=Aspects.All.Length))return;
                    Row=id;break;
                case Command.Paths: ShowPaths(id);break;
                case Command.ClosePaths: break;
                case Command.PickPath: if(InPaths)PathRow=id;break;
                case Command.StageUp: Stage(id,1);break;
                case Command.StageDown: Stage(id,-1);break;
                case Command.Add:
                case Command.Subtract:
                    int delta=command==Command.Add?1:-1;
                    if(OnAspects) RankAspect(id,delta);
                    else Rank(id,delta);
                    break;
                case Command.Preview:
                    if(OnAspects && !AspectTarget.HasValue)break;
                    if(History.Current.Has(Selected))
                    {
                        if(OnAspects && History.Current.AspectOf(Selected)!=Aspects.All[Row])break;
                        preview=Selected;
                        elapsed=0;
                        glade.Burst(creature,true,Selected);
                        Tell(OnAspects?Aspects.Get(Aspects.All[Row]).Skill:History.Current.Ability(Selected).Skill);
                    }
                    break;
                case Command.Pose: Speed=(MotionSpeed)Clamp(id,0,(int)MotionSpeed.Fast);break;
                case Command.AutoRotate: AutoRotate=!AutoRotate;break;
                case Command.Center: AutoRotate=false;glade.Reset();glade.Suggest(Displayed);break;
                case Command.Hide: Photo=!Photo;hover=default;break;
            }
        }

        void OnDestroy()
        {
            creature?.Dispose();
            hud?.Dispose();
            glade?.Dispose();
        }
    }
}
