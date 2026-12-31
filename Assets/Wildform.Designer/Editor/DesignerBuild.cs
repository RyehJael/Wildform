using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;

namespace Wildform.EditorTools
{
    public static class DesignerBuild
    {
        const string StandaloneRoot = "Assets/Wildform.Designer";
        static PackageInfo DesignerPackage => PackageInfo.FindForAssembly(typeof(DesignerBuild).Assembly);

        // A local or embedded UPM package is editable. Leave package cache files untouched.
        internal static string EditableResources
        {
            get
            {
                var package = DesignerPackage;
                if (package != null && package.source != PackageSource.Local && package.source != PackageSource.Embedded)
                    return null;
                return Path.Combine(package?.resolvedPath ?? StandaloneRoot, "Resources", "Wildform");
            }
        }

        // A shared code and an ordered edit stream must lead to exactly the
        // recipe in the UI. Also exercise these edits in a runtime-only host.
        static void CheckExamples()
        {
            int count=0;
            bool files=Directory.Exists("Documentation/Examples") && Standalone();
            for(int i=0;i<Variations.All.Length;i++)
            {
                var form=Variations.All[i];
                var expected=form.Genome;
                int index=Form.All.Length+i;
                if(Form.RecipeAt(index)!=form || Form.RecipeIndexOf(expected)!=index ||
                    expected.ModifierCount==0 || !CreatureCode.TryDecode(CreatureCode.Encode(expected),out var copy) ||
                    !copy.Matches(expected))
                    throw new InvalidOperationException("Variation "+form.Name);
                var start=form.Basis?.Genome??new Genome();
                var tokens=start.StepsTo(expected).Select(step=>step.Encode()).ToArray();
                if(files)
                {
                    string name=form.Name;
                    if(!CreatureCode.TryDecode(File.ReadAllText(Path.Combine("Documentation/Examples",name+".wildform")),out var saved) ||
                        !expected.Matches(saved) || !tokens.SequenceEqual(File.ReadAllLines(Path.Combine("Documentation/Examples/Steps",name+".txt"))))
                        throw new InvalidOperationException("Update the shared example for "+name);
                }
                var current=start;
                foreach(string token in tokens)
                {
                    if(!DesignStep.TryDecode(token,out var command))
                        throw new InvalidOperationException("Invalid example step "+token);
                    var next=command.Apply(current);
                    if(next==current)throw new InvalidOperationException("Stalled recipe "+form.Name);
                    current=next;
                    count++;
                }
                if(!current.Matches(expected))throw new InvalidOperationException("Incomplete example "+form.Name);
            }
            Debug.Log($"Wildform variations passed. {Variations.All.Length} recipes, {count} replayed edits.");
        }

        [MenuItem("Wildform/Validate growth system")]
        public static void Validate()
        {
            void Check(bool ok, string message)
            {
                if (!ok) throw new InvalidOperationException(message);
            }
            var ids = (Trait[])Enum.GetValues(typeof(Trait));
            var traits=ids.Where(t=>Catalogue.Get(t).Slot!=Slot.Affinity).ToArray();
            Check(ids.Length == Catalogue.Items.Length && Catalogue.Groups.Length==Catalogue.Pages.Length && Catalogue.Groups.Sum(g=>g.Length)==traits.Length, "Missing trait data");
            Check(Catalogue.Groups.SelectMany(group=>group).Distinct().Count()==traits.Length,"Incomplete category layout");
            Check(Genome.TryDecode("101000000100000000000000000000",out var legacy) && legacy.Has(Trait.Ears),"Legacy save");
            Check(Genome.TryDecode(new string('0',83)+"5",out var earlier) && earlier[Trait.Countershade]==5,"84 trait save");
            Check(Genome.TryDecode(new string('0',95)+"3",out var prior) && prior[Trait.FlushNeck]==3,"96 trait save");
            Check(Form.All.Concat(Variations.All).Select(f=>f.Name).Distinct().Count()==Form.RecipeCount,"Unique form names");
            var portraits=Resources.Load<Texture2D>("Wildform/Portraits");
            Check(portraits && portraits.width*Form.Rows*4==portraits.height*Form.Columns*5,
                "Portrait grid size changed. Render the catalogue portraits.");
            for(int tile=0;tile<Catalogue.PartCount;tile++)
                Check(Catalogue.TileFor(Catalogue.PartAt(tile))==tile,"Illustration "+tile);
            foreach (var example in Form.All)
            {
                Check(example.Genome.Equipped(Slot.Head).HasValue && example.Genome.Equipped(Slot.Neck).HasValue,example.Name+" anatomy");
                if(example.Genome[Branch.HoverWings]>0)
                    Check(example.Genome.MotionName(MotionSpeed.Fast)=="Hover","Hovering flight label");
                if(example.Genome[Branch.Sprawl]>0)
                    Check(example.Genome.MotionName(MotionSpeed.Fast)=="Rush","Sprawling gait label");
                Check(Genome.TryDecode(example.Genome.Encode(),out var record) && record.Matches(example.Genome),example.Name);
                // Follow the same links as the in-game guide, including any
                // extras or conflicting slots left by a previous design.
                foreach(var start in Form.All.Select(f=>f.Genome).Append(new Genome()))
                {
                    var current=start;
                    int steps=0;
                    while(example.NextPart(current) is Trait part)
                    {
                        current=example.Step(current,part);
                        Check(++steps<=Catalogue.MaxRank*traits.Length,"Recipe stalled at "+part);
                    }
                    Check(current.Matches(example.Genome),example.Name+" recipe");
                }
            }
            foreach (Trait a in traits)
            {
                Check(Catalogue.Groups[Catalogue.PageOf(a)][Catalogue.RowOf(a)]==a,"Unreachable menu option: "+a);
                var g = new Genome();
                for (int i=1; i<=Catalogue.MaxRank; i++)
                {
                    var before = g;
                    g = g.With(a,i);
                    Check(g[a]==i && g.Growth==i && g.Count==1,"Rank "+a);
                    Check(g.With(a,i-1).Encode()==before.Encode(),"Downgrade "+a);
                }
                Check(g.With(a,0).Empty && g.With(a,99)==g,"Bounds "+a);
                foreach (Trait b in traits)
                {
                    if (a==b) continue;
                    var both = g.With(b,2);
                    var slot = Catalogue.SocketOf(a);
                    bool conflict = slot != Slot.Free && slot == Catalogue.SocketOf(b);
                    Check(both[b]==2 && both.Has(a)!=conflict, $"Conflict: {a} {b}");
                    Check(Genome.TryDecode(both.Encode(),out var parsed) && parsed.Encode() == both.Encode(), "Save mismatch");
                    if (!conflict) Check(both.Encode() == new Genome().With(b,2).With(a,5).Encode(),"Order");
                }
            }
            var pathArt=Resources.Load<Texture2D>("Wildform/AspectPaths");
            int pathRows=(AspectBranches.All.Length+WildformGame.AspectColumns-1)/WildformGame.AspectColumns;
            Check(pathArt && pathArt.width*pathRows==pathArt.height*WildformGame.AspectColumns,
                "Aspect branch thumbnails need to be rendered.");
            void CheckPathArt(string sheet)
            {
                var art=Resources.Load<Texture2D>("Wildform/"+sheet);
                Check(art && art.width==pathArt.width && art.height==pathArt.height,
                    sheet+" branch thumbnails need to be rendered.");
            }
            foreach(var part in Catalogue.Groups.SelectMany(group=>group))
            {
                if(Catalogue.Get(part).Slot==Slot.Skin)CheckPathArt(part+"Paths");
                if(part!=Trait.CranialBlade && Catalogue.Get(part).Slot is not (Slot.Mouth or Slot.Feet))continue;
                CheckPathArt(part+"Paths");
                foreach(var option in Branches.For(part))CheckPathArt(option.Id+"Paths");
            }
            foreach(var sheet in new[]{"AntlerPaths","ManePaths","FlowManePaths","CrescentWingsPaths",
                "PointedEarPaths","SplitEarPaths","LateralEarPaths","RoundEarPaths",
                "FanEarPaths","LongEarPaths","FrilledEarPaths","TuftedEarPaths",
                "FanFinPaths","PufferFanFinPaths","DiscFanFinPaths","BladeFinPaths",
                "FlipperFinPaths","PaddleFinPaths","FrillFinPaths","MantleFinPaths",
                "VeiledFinPaths","ForkedTailPaths",
                "SpinesPaths","CrystalSpinesPaths","QuillRowsPaths","QuillsPaths","DorsalFinPaths","WhaleDorsalPaths",
                "PlatesPaths","KitePlatesPaths","RidgeArmorPaths","SailPaths","VeilFinsPaths",
                "ShellPaths","ThornShellPaths","ScuteShellPaths","SeaShellPaths","SeaThornShellPaths","SeaScuteShellPaths",
                "TailPaths","TaperTailPaths","SpadeTailPaths","SpiritTailsPaths","PlumeTailPaths",
                "SilkenTailPaths","TuftTailPaths","CrescentTailPaths","FanTailPaths","FlukeTailPaths"})
                CheckPathArt(sheet);
            var variations=Resources.Load<Texture2D>("Wildform/Variations");
            Check(variations && variations.width*WildformGame.VariationRows*4==variations.height*WildformGame.VariationColumns*5,
                "Variation portraits need to be rendered.");
            CheckExamples();
            SkinAspectValidation.CheckSaves();
            BranchValidation.CheckRules();
            AspectValidation.Rules();
            AspectBranchValidation.Rules();
            TransferValidation.CheckCodes();
            ProportionControlsValidation.Check();
            ShapeValidation.Rules();
            AttachmentSlotValidation.Run();
            var path = new Lineage();
            foreach (var trait in new[]{Trait.Horn,Trait.Tail,Trait.Horn,Trait.Hide,Trait.Length,Trait.Fangs})
                path.Record(path.Current.With(trait,path.Current[trait]+1));
            Check(path.Current[Trait.Horn]==2 && path.Current.Growth==6,"Example path");
            path.Record(path.Current.With(Trait.Trunk,1));
            Check(!path.Current.Has(Trait.Fangs),"Mouth conflict");
            path.Undo();
            Check(path.Current.Has(Trait.Fangs) && !path.Current.Has(Trait.Trunk),"Undo swap");
            path.Redo();
            path.Undo();
            path.Record(path.Current.With(Trait.Poison,4));
            Check(!path.CanRedo, "History branch");
            Check(!Genome.TryDecode("?!",out _) && !Genome.TryDecode(new string('1',traits.Length),out _),"Invalid data must be rejected");
            var random = new System.Random(211);
            for (int i=0; i<1024; i++)
            {
                var g = Genome.Surprise(random);
                Check(Genome.TryDecode(g.Encode(),out _),"Randomization");
                var custom=Genome.Surprise(random,true);
                Check(Genome.TryDecode(custom.Encode(),out var copy) && copy.Matches(custom) &&
                    custom.Equipped(Slot.Build).HasValue,"Modular randomization");
            }
            Debug.Log($"Wildform validation passed. {traits.Length} traits, all ranks, all ordered pairs, history and 2,048 random forms.");
        }

        [MenuItem("Wildform/Build Windows player",true)]
        static bool Standalone() => DesignerPackage == null && File.Exists(StandaloneRoot + "/Editor/DesignerBuild.cs");

        [MenuItem("Wildform/Build Windows player")]
        public static void Windows()
        {
            if (!Standalone())
                throw new InvalidOperationException("Open the standalone Wildform project to build its Windows player.");
            Validate();
            ShapeValidation.Replay();
            ShapeValidation.Stages();
            SkinAspectValidation.Check();
            TailSkinValidation.Check();
            ShellValidation.Run();
            ShapeValidation.Models();
            BranchValidation.CheckModels();
            AspectValidation.Models();
            AspectBranchValidation.CheckModels(true);
            ContactValidation.Run();
            MotionValidation.Run();
            ProportionValidation.Run();
            SerpentineFlightValidation.Run();
            GrowthValidation.Run();
            AttachmentValidation.CheckForms();
            string output = Environment.GetEnvironmentVariable("WILDFORM_OUTPUT");
            if (string.IsNullOrEmpty(output)) output = "Builds/Windows/Wildform.exe";
            var options = new BuildPlayerOptions {
                scenes = EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                target = BuildTarget.StandaloneWindows64,
                locationPathName = output,
                options = BuildOptions.None
            };
            var result = BuildPipeline.BuildPlayer(options);
            if (result.summary.result != BuildResult.Succeeded)
                throw new Exception("Windows build failed. See Unity log.");
            var directory=Path.GetDirectoryName(Path.GetFullPath(output));
            File.Copy(Path.Combine(EditableResources,"Inter-LICENSE.txt"),
                Path.Combine(directory,"Inter-LICENSE.txt"),true);
            if(File.Exists("LICENSE"))File.Copy("LICENSE",Path.Combine(directory,"LICENSE"),true);
            const string guide="Documentation/Quick start.txt";
            if(File.Exists(guide))File.Copy(guide,Path.Combine(directory,"Quick start.txt"),true);
            const string examples="Documentation/Examples";
            if(Directory.Exists(examples))
            {
                string target=Path.Combine(directory,"Examples");
                Directory.CreateDirectory(Path.Combine(target,"Steps"));
                foreach(var form in Variations.All)
                {
                    string code=form.Name+".wildform",steps=Path.Combine("Steps",form.Name+".txt");
                    File.Copy(Path.Combine(examples,code),Path.Combine(target,code),true);
                    File.Copy(Path.Combine(examples,steps),Path.Combine(target,steps),true);
                }
                foreach(var aspect in Aspects.All)
                {
                    string stages=aspect+"-stages.jpg";
                    if(File.Exists(Path.Combine(examples,stages)))
                        File.Copy(Path.Combine(examples,stages),Path.Combine(target,stages),true);
                }
                foreach(string file in new[]{"Designs.txt","Gallery.jpg","Aurelith.jpg","Aspects.jpg","Crowns.jpg","Colors.jpg","Segments.jpg",
                    "Blade-Crest-Stages.jpg","Blade-Aspects.jpg","Hatchet-Aspects.jpg","Twin-Aspects.jpg",
                    "Blade-Growth.jpg","Hatchet-Growth.jpg","Twin-Growth.jpg","Crest-Garden.jpg",
                    "Puffer-Spines.jpg","Vespertine.jpg","Vespertine-Views.jpg","Vespertine-Stages.jpg","Vespertine-Layers.jpg",
                    "Velisca.jpg","Velisca-Views.jpg","Velisca-Stages.jpg",
                    "Nereth.jpg","Nereth-Views.jpg","Nereth-Stages.jpg","Nereth-Layers.jpg","Nereth-Detail.jpg",
                    "Vaulith.jpg","Vaulith-Views.jpg","Vaulith-Stages.jpg","Vaulith-Aspects.jpg","Vaulith-Ranks.jpg",
                    "Crescent-Wings.jpg","Vaulith-Wings.jpg",
                    "Iskella.jpg","Iskella-Views.jpg","Iskella-Stages.jpg","Iskella-Details.jpg",
                    "Tail-Skins.jpg","Tail-Styles.jpg","Bloom.jpg","Ears-Stages.jpg","Plates-Stages.jpg",
                    "Skin-Contours.jpg","Fur-skin.jpg","Scales-skin.jpg","Feathers-skin.jpg","Sleek-skin.jpg",
                    "Hide-skin.jpg","Chromatophores-skin.jpg","Pebbled-skin.jpg","CrystalSkin-skin.jpg",
                    "Thaloryn - Fire.wildform","Thaloryn-Comparison.jpg",
                    "ShellStages.png","ShellViews.png","ShellAspects.jpg","BackAspects.jpg","SideAspects.jpg","EarAspects.jpg","FanEarAspects.jpg",
                    "FeatheredRest.jpg","FeatheredFlight.jpg","MembraneRest.jpg","MembraneFlight.jpg","VeinedRest.jpg","VeinedFlight.jpg",
                    "Mane.jpg","Flowing-mane.jpg","Beam-reach.jpg","Stag-antlers.jpg","Palmate-antlers.jpg","Spiked-antlers.jpg","README.md"})
                    if(File.Exists(Path.Combine(examples,file)))File.Copy(Path.Combine(examples,file),Path.Combine(target,file),true);
            }
            Debug.Log("Wildform Windows build successful: "+Path.GetFullPath(output));
        }
    }
}
