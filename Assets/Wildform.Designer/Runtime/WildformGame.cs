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
        public Form Recipe => Form.RecipeAt(RecipeIndex);
        public const int VariationColumns=4;
        public const int AspectColumns=4;
        public static int VariationRows => (Variations.All.Length+VariationColumns-1)/VariationColumns;
        public Trait? RecipePart { get; private set; }
        public int Page { get; private set; }
        public int Row { get; private set; } = Catalogue.RowOf(Trait.Lithe);
        public bool InPaths { get; private set; }
        public int PathRow { get; private set; }
        public BranchInfo[] Options => Branches.For(Selected);
        public bool CanSpecialize => !OnForms && !OnAspects && Displayed.Has(Selected) && Options.Length>0;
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
        public Proportion? Adjustment => !OnForms && !OnAspects && !InPaths && Displayed.Has(Selected)
            && Proportions.For(Selected) is Proportion p && Displayed.CanAdjust(p) ? p : null;
        public string Notice { get; private set; }
        public static readonly (Command,string)[] Tools = {
            (Command.Journal,"Save / Load"), (Command.Replay,"Replay edits"), (Command.Undo,"Undo"), (Command.Redo,"Redo"),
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

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        static void OpenFullscreen()
        {
            // A remembered window size can override the player defaults.
            // Keep explicit launch options available for windowed captures.
            if (Application.isBatchMode) return;
            foreach (var arg in Environment.GetCommandLineArgs())
                if (arg is "-screen-fullscreen" or "-popupwindow" or "-screen-width" or "-screen-height") return;

            var display=Screen.mainWindowDisplayInfo;
            if (Screen.fullScreenMode!=FullScreenMode.FullScreenWindow ||
                Screen.width!=display.width || Screen.height!=display.height)
                Screen.SetResolution(display.width,display.height,FullScreenMode.FullScreenWindow);
        }
#endif

        void Start()
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (!Embedded) OpenFullscreen();
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = false;
            if (!Embedded) Application.targetFrameRate = -1;
#else
            if (!Embedded) Application.targetFrameRate = 120;
#endif
            glade = new Glade(Camera.main);
            skin = Resources.Load<Shader>("Wildform/Porcelain");
            hud = new DesignerHud(this);
            Pad = UnityEngine.InputSystem.Gamepad.current!=null && UnityEngine.InputSystem.Mouse.current==null;
            for (int i = 0; i < Slots.Length; i++)
                if (Genome.TryDecode(PlayerPrefs.GetString(Prefix+i),out var record)) Slots[i]=record;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!Embedded)
            {
                Title = false;
                Page = FormsPage;
                Row = RecipeIndex = StartingForm();
                History.Record(Form.RecipeAt(Row).Genome);
            }
            Show(History.Current, false);
#else
            Show(Embedded ? History.Current : Genome.Showcase,false);
#endif
            hud.UpdateView(default);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        static int StartingForm()
        {
            if (Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var url))
                foreach (var item in url.Query.TrimStart('?').Split('&'))
                    if (item.StartsWith("form=", StringComparison.OrdinalIgnoreCase))
                    {
                        string name = Uri.UnescapeDataString(item.Substring(5));
                        for(int index=0;index<Form.RecipeCount;index++)
                            if(Form.RecipeAt(index).Name.Equals(name,StringComparison.OrdinalIgnoreCase))return index;
                    }
            return 0;
        }
#endif

        void Show(Genome genome, bool effect, bool resizing=false)
        {
            RefreshTargets(genome);
            if(InPaths && !CanSpecialize) InPaths=false;
            if(InShape && (OnForms || OnAspects || !genome.Has(Selected)))InShape=false;
            // A host can configure and edit a design before Start creates the scene.
            if(glade==null)return;
            var previous=creature;
            bool tuning=resizing || (InPaths || OnAspects) && previous!=null && SameFittings(previous.Genes,genome);
            if(previous==null || !resizing || !previous.TryUpdateSurface(genome))
            {
                creature = new Creature(transform,genome,skin,effect||resizing?previous:null,morphFromPrevious:effect);
                previous?.Dispose();
            }
            preview = null;
            elapsed = 1;
            growth = effect ? 0 : 1;
            // An adjustment can leave an exact recipe match. Keep the same
            // viewing angle so a single tick is easy to compare. The glade
            // still fits the changing silhouette and tracks the current gait.
            if(!Title && (!tuning || Replaying || Window==Dialog.Recipe))glade.Suggest(genome);
            if (effect) glade.Burst(creature,false);
            dirty = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!Replaying && !Title) ExportGenome();
#endif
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
#if UNITY_WEBGL && !UNITY_EDITOR
            if (portraitRequested && growth>=1) SendPortrait();
#endif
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
            recipeRepeatAt=float.PositiveInfinity;
            TransferNote=null;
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

        void Change(Genome next,bool shaping=false)
        {
            if(next==History.Current)return;
            History.Record(next);
            if (History.Current!=creature?.Genes) Show(History.Current,!shaping,shaping);
        }

        // Play the current branch without ever moving the undo cursor. A new
        // design starts at the last empty form, even after several resets.
        void StartReplay()
        {
            if(History.Current.Empty) { Tell("Fit a part to replay edits");return; }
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
            InPaths=InShape=false;
            for (int j=0;j<Catalogue.Items.Length;j++)
            {
                Trait part=(Trait)j;
                if(Displayed.SamePart(before,part))continue;
                if(Displayed[part]<before[part] && Displayed.Count>=before.Count)continue;
                if(Displayed.Has(part) && Displayed[part]==before[part] && Displayed.Path(part)==before.Path(part) &&
                   !Displayed.SameAspect(before,part))
                {
                    Page=AspectPage;
                    AspectTarget=part;
                    InPaths=false;
                    Row=Displayed.AspectRank(part)>0?EffectRow(Displayed,part):AspectRow(before.AspectOf(part));
                }
                else
                {
                    var path=Displayed.Path(part);
                    InPaths=Displayed.Has(part) && Displayed[part]==before[part] &&
                        (path!=before.Path(part) || path!=null && Displayed[path.Id]!=before[path.Id]);
                    if(InPaths)PickActivePath(part,Displayed);
                    Page=Catalogue.PageOf(part); Row=Catalogue.RowOf(part);
                    if(!InPaths && Displayed.Has(part))
                    {
                        var edit=before.NextStep(Displayed,part);
                        EditShape(edit?.Kind==EditKind.Shape?edit.Value.Modifier:null);
                        if(edit?.Kind==EditKind.Part)FocusSetting(Settings.Count);
                    }
                }
                glade?.Reveal(part);
                break;
            }
            bool adjusted=InShape && Setting<Settings.Count;
            Show(Displayed,!adjusted,adjusted);
            replayTimer=adjusted?.28f:1.04f;
        }

        void StopReplay()
        {
            ReplayStep=-1;
            InShape=InPaths=false;
            Page=replayPage;
            Row=replayRow;
            AspectTarget=replayTarget;
            if (creature?.Genes!=History.Current) Show(History.Current,false);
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
            if(OnForms || OnAspects || row<0 || row>=Catalogue.Groups[Page].Length)return;
            Row=row;
            if(!CanSpecialize)return;
            InPaths=true;
            PickActivePath(Selected,History.Current);
            if(RecipePart==Selected && Recipe.Genome.Path(Selected) is BranchInfo suggestion)
                PathRow=Array.IndexOf(Options,suggestion);
            glade?.Reveal(Selected);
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
            glade?.Reveal(Selected);
        }

        void Rank(int row,int delta)
        {
            if(row<0 || row>=Catalogue.Groups[Page].Length)return;
            Row=row;
            var current=History.Current;
            var part=Selected;
            var next=new DesignStep(part,delta).Apply(current);
            if(next==current)return;
            if(next.Has(part))glade?.Reveal(part);
            Change(next);
            if(current.Conflict(part) is Trait old)Tell(Catalogue.Get(old).Name+" replaced");
        }

        static bool SameFittings(Genome a,Genome b)
        {
            if(a.Count!=b.Count)return false;
            for(int i=0;i<Catalogue.Items.Length;i++)
                if(a.Has((Trait)i)!=b.Has((Trait)i))return false;
            return true;
        }

        void ChooseFirstTrait(Genome g)
        {
            int match=Form.RecipeIndexOf(g);
            if(match>=0)RecipeIndex=match;
            for(Page=0;Page<Catalogue.Groups.Length;Page++)
            {
                Row=FirstRow(g);
                if(g.Has(Selected))return;
            }
            Page=0;
            Row=PaletteRow(0);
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
                    or Command.Fit or Command.ChooseStyle or Command.PickSetting or Command.Increase or Command.Decrease
                    or Command.DefaultSetting or Command.Remove or Command.ResetShape or Command.MatchStep
                    or Command.SetProportion or Command.Shrink or Command.Extend or Command.ResetProportion
                    or Command.ClearAspect or Command.ClearAspectBranch or Command.FocusTarget or Command.CycleTarget or Command.AspectTargets) return;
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
            if(InShape && Window==Dialog.None && command==Command.Back && !Photo)
            {
                InShape=false;
                return;
            }
            if(command is Command.Tab or Command.Template or Command.Load or Command.Random or Command.Reset
                or Command.Replay or Command.FindPart or Command.OpenAspects or Command.Select)InShape=false;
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
                case Command.ExportCode: TransferClipboard(true);break;
                case Command.ImportCode: TransferClipboard(false);break;
                case Command.Recipe:
                    if(OnForms)RecipeIndex=Row;
                    Open(Dialog.Recipe);
                    ReadRecipe();
                    break;
                case Command.BrowseRecipe:
                    recipeRepeatAt=float.PositiveInfinity;
                    RecipeIndex=RecipeOrder[Wrap(Array.IndexOf(RecipeOrder,RecipeIndex)+id,RecipeOrder.Length)];
                    if(OnForms)Row=RecipeIndex;
                    ReadRecipe();
                    break;
                case Command.RecipeSheet:
                    if(Window==Dialog.Recipe && RecipeSheets>1)RecipeSheet=Wrap(RecipeSheet+Math.Sign(id),RecipeSheets);
                    break;
                case Command.RecipeItem:
                    if(Window==Dialog.Recipe)ReadTarget(id);
                    break;
                case Command.RecipeStart:
                    StartVariation();
                    break;
                case Command.FindPart:
                    Guide((Trait)id);
                    break;
                case Command.MatchStep:
                    if(History.Current.NextStep(Recipe.Genome) is DesignStep step)
                    {
                        Change(step.Apply(History.Current),step.Kind==EditKind.Shape);
                        ReadRecipe();
                    }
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
#if UNITY_WEBGL && !UNITY_EDITOR
                    else if(Title) Act(Command.Start);
#else
                    else if(Title) Open(Dialog.Exit);
#endif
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
                        glade?.Reset();
                        Change(Slots[id]);
                        ChooseFirstTrait(Slots[id]);
                        glade?.Suggest(Slots[id]);
                        Tell("Loaded slot "+(id+1));
                    }
                    else Tell("This slot is empty");
                    break;
                case Command.Undo:
                case Command.Redo:
                    bool undo=command==Command.Undo;
                    if(undo ? History.CanUndo : History.CanRedo)
                    {
                        var before=History.Current;
                        if(undo)History.Undo();
                        else History.Redo();
                        bool adjusting=(InShape || InPaths || OnAspects) && SameFittings(before,History.Current);
                        Show(History.Current,!adjusting,adjusting);
                        if(OnAspects && AspectTarget.HasValue && History.Current.AspectRank(Selected)>0)
                            Row=EffectRow(History.Current,Selected);
                    }
                    else Tell(undo?"No edits to undo":"No edits to redo");
                    break;
                case Command.Random:
                    glade?.Reset();
                    Change(Genome.Surprise(random,true));
                    ChooseFirstTrait(History.Current);
                    break;
                case Command.Reset:
                    Change(new Genome());
                    Page=0;
                    Row=PaletteRow(0);
                    glade?.Reset();
                    break;
                case Command.Next: Act(Command.Tab,Wrap(Page+1,FormsPage+1));break;
                case Command.Previous: Act(Command.Tab,Wrap(Page-1,FormsPage+1));break;
                case Command.Template:
                    if(id<0 || id>=Form.RecipeCount)return;
                    Page=FormsPage;
                    RecipeIndex=Row=id;
                    var form=Form.RecipeAt(id);
                    Change(form.Genome);
                    glade?.SetAngle(form.Angle,form.Elevation);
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
                        int match=Form.RecipeIndexOf(History.Current);
                        Row=match>=0?match:FormGrid.Realistic.Indices[0];
                    }
                    else Row=FirstRow(History.Current);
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
                case Command.ClearAspectBranch:
                    if(OnAspectPath && !InTargets)ClearAspectBranch();
                    break;
                case Command.ClearAspect:
                    if(OnAspects && AspectTarget.HasValue)ClearAspect();
                    break;
                case Command.EditPart: EditAspectPart();break;
                case Command.Select:
                    int count=OnAspects?AspectRows:OnForms?Form.RecipeCount:Catalogue.Groups[Page].Length;
                    if(id<0 || id>=count)return;
                    Row=id;break;
                case Command.Fit: Fit(id);break;
                case Command.Increase:
                case Command.Decrease:
                case Command.DefaultSetting:
                    Tune(id,command);
                    break;
                case Command.PickSetting: if(InShape)FocusSetting(id);break;
                case Command.ResetShape:
                    if(InShape)Change(History.Current.ResetShape(Selected),true);
                    break;
                case Command.Remove:
                    if(InShape)Change(History.Current.With(Selected,0));
                    break;
                case Command.Paths: ShowPaths(id);break;
                case Command.ChooseStyle:
                    if(InPaths && id>=0 && id<Options.Length)
                    {
                        PathRow=id;
                        var choice=Options[id].Id;
                        if(History.Current[choice]==0)Change(History.Current.With(choice,3));
                        glade?.Reveal(Selected);
                    }
                    break;
                case Command.ClosePaths: break;
                case Command.PickPath: if(InPaths)PathRow=id;break;
                case Command.StageUp: Stage(id,1);break;
                case Command.StageDown: Stage(id,-1);break;
                case Command.SetProportion:
                case Command.Shrink:
                case Command.Extend:
                case Command.ResetProportion:
                    if(Adjustment is Proportion dimension && !Title && !Photo && Window==Dialog.None)
                    {
                        int steps=command switch {
                            Command.ResetProportion => 0,
                            Command.Extend => History.Current[dimension]+1,
                            Command.Shrink => History.Current[dimension]-1,
                            _ => id
                        };
                        Change(History.Current.With(dimension,steps),true);
                    }
                    break;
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
                        if(OnAspects && History.Current.AspectOf(Selected)!=FocusedAspect)break;
                        preview=Selected;
                        elapsed=0;
                        glade?.Burst(creature,true,Selected);
                        Tell(OnAspects?AspectBranches.Get(History.Current.AspectBranchOf(Selected))?.Name??
                            Aspects.Get(FocusedAspect).Skill:History.Current.Ability(Selected).Skill);
                    }
                    break;
                case Command.Pose: Speed=(MotionSpeed)Clamp(id,0,(int)MotionSpeed.Fast);break;
                case Command.AutoRotate: AutoRotate=!AutoRotate;break;
                case Command.Center: AutoRotate=false;glade?.Reset();glade?.Suggest(Displayed);break;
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
