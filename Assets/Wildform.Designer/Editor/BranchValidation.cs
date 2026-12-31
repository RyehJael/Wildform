using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class BranchValidation
    {
        static void Check(bool valid,string message)
        {
            if(!valid)throw new InvalidOperationException(message);
        }
        public static void CheckRules()
        {
            var icons=Resources.Load<Texture2D>("Wildform/Paths");
            Check(icons && icons.width*Branches.Rows==icons.height*Branches.Columns,
                "Expected a 2D specialization sheet with square tiles. Render the catalogue portraits.");
            Check(Branches.All.Length==84 && Branches.All.Length+4==Enum.GetValues(typeof(Branch)).Length,"Missing branch definition");
            CheckElementalStyles();
            CheckVeinedWings();
            CheckCrescentWings();
            CheckBladeCrests();
            var oldSave=new Genome().With(Trait.Tail,5).With(Branch.SpikedTail,4);
            var oldFields=oldSave.Encode().Split('~');
            foreach(int paths in new[]{50,65})
                Check(Genome.TryDecode(oldFields[0].Substring(0,105)+"~"+oldFields[1].Substring(0,paths),out var migrated)
                    && oldSave.Matches(migrated),"Legacy path save "+paths);
            Check(Genome.TryDecode(oldFields[0].Substring(0,105),out var baseSave)
                && baseSave[Trait.Tail]==5,"Legacy base save");
            // The previous last path must survive both pre-aspect journals
            // and journals containing a local effect.
            var hooves=new Genome().With(Trait.Hooves,5).WithAspect(Trait.Hooves,Aspect.Storm,3);
            var enchanted=hooves.WithAspect(Trait.Hooves,Aspect.Sun,2);
            var fields=enchanted.Encode().Split('~');
            string prior=fields[0].Substring(0,119)+"~"+new string('0',77)+"3";
            Check(Genome.TryDecode(prior,out var plain) && plain.Matches(hooves),"Legacy 78-path save");
            Check(Genome.TryDecode(prior+"~"+fields[2].Substring(0,119),out var restored) && restored.Matches(enchanted),
                "Legacy 78-path save with aspect");
            Check(Genome.SaveIndex(Branch.FelineMuzzle)==78,"Feline muzzle journal index");
            Check(Genome.SaveIndex(Branch.CatStride)==79,"Big cat stride journal index");
            var feline=new Genome().With(Trait.Snout,5).With(Branch.FelineMuzzle,4);
            var face=feline.Encode().Split('~');
            Check(!Genome.TryDecode(face[0]+"~"+face[1].Substring(0,79)+"~",out _),"Truncated feline path save");
            var cat=feline.With(Trait.Haunches,5).With(Branch.CatStride,5);
            Check(Genome.TryDecode(cat.Encode(),out var fullCat) && fullCat.Matches(cat),"Both feline paths");
            var marked=cat.WithAspect(Trait.Snout,Aspect.Sun,3).With(Trait.Dusting,2);
            var previous=marked.Encode().Split('~');
            string beforeReef=previous[0].Substring(0,119)+"~"+previous[1].Substring(0,80)+"~";
            Check(Genome.TryDecode(beforeReef+previous[2].Substring(0,119),out var migratedCat) &&
                migratedCat.Matches(marked),"119-part journal with feline paths and aspects");
            Check(!Genome.TryDecode(beforeReef+previous[2],out _),"Mismatched aspect catalogue");
            Check(Genome.SaveIndex(Trait.DiscBody)==119 && Genome.SaveIndex(Branch.RunnerFrame)==80,"Reef journal indices");
            Check(Genome.SaveIndex(Branch.BullNeck)==88 && Genome.SaveIndex(Branch.TallStance)==89 &&
                Genome.SaveIndex(Branch.KnuckleWalk)==93,"Extended journal indices");
            Check(Genome.SaveIndex(Branch.Rorqual)==94 && Genome.SaveIndex(Branch.BaleenHead)==95 &&
                Genome.SaveIndex(Branch.FlukeTail)==96,"Whale journal indices");
            var bull=new Genome().With(Trait.HeavyNeck,5).With(Branch.BullNeck,4);
            foreach(var design in new[]{bull,bull.With(Proportion.NeckLength,21),
                bull.With(Trait.Ears,3).WithAspect(Trait.Ears,Aspect.Storm,2).With(Proportion.NeckLength,21)})
            {
                string code=CreatureCode.Encode(design);
                Check(code.Split('~')[1]==new string('0',88)+"4" &&
                    CreatureCode.TryDecode(code,out var parsed) && parsed.Matches(design),"89-slot share code");
                var raised=design.With(Trait.Upright,5).With(Branch.TallStance,3);
                string expanded=CreatureCode.Encode(raised);
                Check(expanded.Split('~')[1]==new string('0',88)+"430000" &&
                    CreatureCode.TryDecode(expanded,out var taller) && taller.Matches(raised),"94-slot share code");
                Check(CreatureCode.Encode(raised.With(Trait.Upright,0))==code,"Restore previous share code");
                var journal=raised.Encode().Split('~');
                for(int width=90;width<94;width++)
                    Check(!Genome.TryDecode(journal[0]+"~"+journal[1].Substring(0,width)+"~",out _),"Incomplete path field");
                var flukes=raised.With(Trait.CrescentTail,5).With(Branch.FlukeTail,2);
                string mixed=CreatureCode.Encode(flukes);
                Check(mixed.Split('~')[1]==journal[1]+"002" &&
                    CreatureCode.TryDecode(mixed,out var swimmer) && swimmer.Matches(flukes),"97-slot share code");
                Check(CreatureCode.Encode(flukes.With(Trait.CrescentTail,0))==expanded,"Restore 94-slot share code");
                foreach(int width in new[]{95,96})
                    Check(!Genome.TryDecode(journal[0]+"~"+journal[1].PadRight(width,'0')+"~",out _),"Incomplete whale field");
            }
            foreach(var info in Branches.All)
            {
                var id=info.Id;
                var parent=info.Parent;
                string label=id.ToString();
                Check(Branches.Get(id)==info,label+" ID");
                var bare=new Genome().With(parent,4);
                var early=bare.With(id,1);
                Check(early[id]==1 && early[parent]==4 && early.With(id,0).Matches(bare),label+" early style");
                Check(Genome.TryDecode(early.Encode(),out var opened) && opened.Matches(early),label+" early style save");
                Check(new Genome().With(id,2).Empty,label+" missing parent");
                var ready=bare.With(parent,5);
                Check(Genome.TryDecode(ready.Encode().Split('~')[0],out var legacy) && legacy.Matches(ready),"Basic save");
                var route=ready;
                for(int i=1;i<=Catalogue.MaxRank;i++)
                {
                    var before=route;
                    route=route.With(id,i);
                    Check(route.Path(parent)==info && route[parent]==5 && route[id]==i,label+" stage "+i);
                    if(parent==Trait.Tentacles)
                        Check(route.TentaclePairs==(id==Branch.WebbedArms?4:5),label+" arm count");
                    Check(route.Growth==before.Growth+1 && route.Count==2,label+" path rank");
                    Check(Genome.TryDecode(route.Encode(),out var loaded) && loaded.Matches(route),label+" save");
                    Check(route.With(id,i-1).Matches(before),label+" decrease");
                }
                var smaller=route.With(parent,4);
                Check(route.With(id,0).Matches(ready) && smaller[id]==5 && smaller.With(id,0).Matches(bare),label+" independent stages");
                Check(route.With(parent,0).Empty,label+" orphan");
                Check(!Genome.TryDecode(bare.Encode().Split('~')[0]+"~"+route.Encode().Split('~')[1],out _),"Orphaned path save");
                foreach(var sibling in Branches.For(parent))
                {
                    if(info==sibling)continue;
                    var swap=route.With(sibling.Id,1);
                    Check(swap[id]==0 && swap[sibling.Id]==1 && swap.Growth==6,label+" swap");
                    // Use the longer field when testing siblings from different catalogues.
                    var data=(id>sibling.Id?route:swap).Encode().ToCharArray();
                    data[Array.IndexOf(data,'~')+1+Math.Min(Genome.SaveIndex(id),Genome.SaveIndex(sibling.Id))]='2';
                    Check(!Genome.TryDecode(new string(data),out _),label+" duplicate");
                }
                foreach(var other in Catalogue.Items.Select((m,i)=>(Trait)i))
                    if(route.Conflict(other)==parent)
                        Check(route.With(other,1)[id]==0,label+" slot conflict");
                foreach(var other in Branches.All)
                {
                    if(other.Parent==parent)continue;
                    var combined=route.With(other.Parent,5).With(other.Id,3);
                    if(Catalogue.SocketOf(parent)==Catalogue.SocketOf(other.Parent) &&
                        Catalogue.Get(parent).Slot!=Slot.Free)
                        Check(!combined.Has(parent) && combined[id]==0,label+" replaced by "+other.Id);
                    else
                    {
                        var reverse=new Genome().With(other.Parent,5).With(other.Id,3).With(parent,5).With(id,5);
                        Check(combined[id]==5 && combined[other.Id]==3 && combined.Matches(reverse),
                            label+" order with "+other.Id);
                        Check(combined.With(other.Parent,4)[id]==5,label+" independent of "+other.Id);
                    }
                }
                var history=new Lineage();
                history.Record(route);
                history.Record(route.With(parent,4));
                history.Undo();
                Check(history.Current.Matches(route),label+" undo");
                history.Redo();
                Check(history.Current.Matches(smaller),label+" redo");
            }
            Debug.Log($"Wildform branching passed. {Branches.All.Length} paths, all ranks, dependencies, conflicts and saves.");
        }

        static void CheckCrescentWings()
        {
            const Trait wings=Trait.BatWings;
            Check(Genome.SaveIndex(Branch.CrescentWings)==99,"Crescent wing style index");
            var plain=new Genome().With(wings,5);
            var crescent=plain.With(Branch.CrescentWings,5);
            var token=CreatureCode.Encode(crescent);
            Check(token.Split('~')[1]==new string('0',99)+"5" && CreatureCode.TryDecode(token,out var loaded)
                && loaded.Matches(crescent),"100-slot Crescent wings");
            var fingers=plain.WithAspect(wings,Aspect.Storm,5).WithAspectBranch(wings,AspectBranch.Lightning,5);
            Check(CreatureCode.TryDecode(CreatureCode.Encode(fingers),out var web) && web.Matches(fingers),
                "New Lightning membrane kept its fingers");
            var ray=Variations.All.Single(f=>f.Name=="Vaulith").Genome;
            var old=CreatureCode.Encode(ray).Split('~');
            old[1]=old[1].Substring(0,89);
            Check(CreatureCode.TryDecode(string.Join("~",old),out var migrated) && migrated.Matches(ray),
                "Original Vaulith kept its crescent membrane");
            var storm=ray.WithAspectBranch(wings,AspectBranch.Lightning,0);
            Check(storm.AspectOf(wings)==Aspect.Storm && storm[Branch.CrescentWings]==5 &&
                storm.WithAspect(wings,Aspect.None,0)[Branch.CrescentWings]==5,"Crescent outline survives discharge");
        }

        static void CheckBladeCrests()
        {
            const Trait blade=Trait.CranialBlade;
            var styles=new[]{Branch.HatchetCrest,Branch.TwinCrest};
            Check(Branches.For(blade).Select(p=>p.Id).SequenceEqual(styles),"Blade crest styles");
            Check(!DesignStep.TryDecode("+S67",out _) && !DesignStep.TryDecode("-S67",out _) &&
                !new DesignStep((Branch)67,1).IsValid,"Retired crest edits");
            var mature=new Genome().With(blade,5);
            var young=mature.With(blade,2);
            var tuned=young.With(Modifier.CrownLength,3).WithAspect(blade,Aspect.Storm,5)
                .WithAspectBranch(blade,AspectBranch.Tempest,4).With(Trait.CrescentTail,5).With(Branch.FlukeTail,2);
            foreach(var design in new[]{mature,young,tuned})
            {
                string record=RetiredStyle(design,67)+(design==young?"~MAA":"");
                Check(Genome.TryDecode(record,out var saved) && saved.Matches(design) &&
                    CreatureCode.TryDecode("WF1:"+record,out var shared) && shared.Encode()==design.Encode(),
                    "Retired crest style migration");
            }
            Check(!Genome.TryDecode(RetiredStyle(new Genome(),67),out _),"Orphaned retired crest style");
            for(int i=0;i<styles.Length;i++)
            {
                var style=styles[i];
                var design=tuned.With(style,3);
                Check(Genome.SaveIndex(style)==97+i && DesignStep.TryDecode("+S"+(97+i),out var step) &&
                    step.Style==style && step.Part==blade,"Crest edit token");
                string code=CreatureCode.Encode(design);
                Check(code.Split('~')[1]==tuned.Encode().Split('~')[1]+(i==0?"30":"03") &&
                    CreatureCode.TryDecode(code,out var shared) && shared.Matches(design) &&
                    design.With(style,0).Encode()==tuned.Encode(),"99-slot crest share code");
                var fields=design.Encode().Split('~');
                fields[1]=fields[1].Substring(0,98);
                Check(!Genome.TryDecode(string.Join("~",fields),out _) &&
                    !Genome.TryDecode(RetiredStyle(design,67),out _),"Partial or duplicate crest styles");
            }
        }

        static string RetiredStyle(Genome design,int index,int rank=4)
        {
            var fields=design.Encode().Split('~');
            var paths=fields[1].ToCharArray();
            paths[index]=(char)('0'+rank);
            fields[1]=new string(paths);
            return string.Join("~",fields);
        }

        static void CheckElementalStyles()
        {
            Check(Branches.For(Trait.TuftTail).Length==0,"Tufted tail styles");
            Check(Branches.For(Trait.Ears).Select(x=>x.Id).SequenceEqual(new[]{Branch.SplitEars}) &&
                Branches.For(Trait.Plates).Select(x=>x.Id).SequenceEqual(new[]{Branch.KitePlates,Branch.RidgeArmor}),
                "Ear and plate style menus");
            foreach(var (slot,part,element) in new[]{
                (19,Trait.PlumeTail,Aspect.Fire),(28,Trait.Ears,Aspect.Bloom),
                (31,Trait.Wings,Aspect.Sun),(70,Trait.Plates,Aspect.Bloom),
                (71,Trait.TuftTail,Aspect.Fire),(72,Trait.TuftTail,Aspect.Frost),
                (76,Trait.Talons,Aspect.Fire),(77,Trait.Hooves,Aspect.Storm)})
            {
                var id=(Branch)(slot<68?slot:slot-2);
                Check(Branches.Get(id)==null && !new DesignStep(id,1).IsValid &&
                    !DesignStep.TryDecode("+S"+slot,out _) && !DesignStep.TryDecode("-S"+slot,out _),
                    "Retired style offered "+slot);
                var mature=new Genome().With(part,5);
                var young=mature.With(part,2);
                var explicitPath=young.WithAspect(part,Aspect.Bloom,5).WithAspectBranch(part,AspectBranch.Orchard,3);
                var unrelated=young.WithAspect(part,Aspect.Moon,5).WithAspectBranch(part,AspectBranch.Aurora,2);
                for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                foreach(var original in new[]{mature,young,explicitPath,unrelated})
                {
                    string record=RetiredStyle(original,slot,rank)+(original==mature?"":"~MAA");
                    var target=original.AspectRank(part)>0?original:original.WithAspect(part,element,rank);
                    Check(Genome.TryDecode(record,out var saved) && saved.Matches(target) &&
                        CreatureCode.TryDecode("WF1:"+record,out var shared) && shared.Encode()==target.Encode() &&
                        shared.WithAspect(part,Aspect.None,0).Matches(new Genome().With(part,original[part])),
                        "Retired style import "+slot);
                }
                Check(!Genome.TryDecode(RetiredStyle(new Genome(),slot),out _),"Orphaned style "+slot);
                foreach(var style in Branches.For(part))
                    Check(!Genome.TryDecode(RetiredStyle(mature.With(style.Id,1),slot),out _),"Duplicate style "+slot);
            }
            // A former Phoenix may also have a styled wing and feet.
            var bird=Form.All.Single(f=>f.Name=="Phoenix").Genome.WithAspect(Trait.PlumeTail,Aspect.None,0);
            var mixed=bird.With(Trait.Talons,5).With(Modifier.TailLength,3);
            var old=mixed.Encode().ToCharArray();
            int start=Array.IndexOf(old,'~')+1;
            old[start+19]='5';
            old[start+31]='2';
            old[start+76]='3';
            Check(CreatureCode.TryDecode("WF1:"+new string(old),out var result) &&
                result.Matches(mixed.WithAspect(Trait.PlumeTail,Aspect.Fire,5)
                    .WithAspect(Trait.Wings,Aspect.Sun,2).WithAspect(Trait.Talons,Aspect.Fire,3)),
                "Combined elemental styles with a skin Aspect and tail edits");
            string tuft=RetiredStyle(new Genome().With(Trait.TuftTail,5),71);
            var both=tuft.ToCharArray();
            both[tuft.IndexOf('~')+1+72]='3';
            Check(!Genome.TryDecode(new string(both),out _),"Conflicting tuft styles");
        }

        static void CheckVeinedWings()
        {
            const Trait wings=Trait.MothWings;
            Check(Branches.For(wings).Select(p=>p.Id).SequenceEqual(new[]{
                Branch.EyedWings,Branch.RibbonWings,Branch.MosaicWings}),"Veined wing styles");
            Check(!DesignStep.TryDecode("+S75",out _) && !DesignStep.TryDecode("-S75",out _) &&
                !new DesignStep((Branch)73,1).IsValid,"Retired wing edits");
            Check(Genome.SaveIndex(Branch.SailWings)==74 && Genome.SaveIndex(Branch.FelineMuzzle)==78,
                "Style indices around retired wing slot");

            // A style on an immature wing used the shape marker even with no adjustments.
            var mature=new Genome().With(wings,5);
            var young=mature.With(wings,2);
            var tuned=young.With(Modifier.WingTaper,7).WithAspect(wings,Aspect.Frost,5)
                .WithAspectBranch(wings,AspectBranch.Glacier,3).With(Trait.Talons,5).With(Branch.PerchingFeet,2);
            foreach(var design in new[]{mature,young,tuned})
            {
                string record=RetiredStyle(design,75)+(design==young?"~MAA":"");
                Check(Genome.TryDecode(record,out var saved) && saved.Matches(design) &&
                    CreatureCode.TryDecode("WF1:"+record,out var shared) && shared.Encode()==design.Encode(),
                    "Retired wing style migration");
            }
            Check(!Genome.TryDecode(RetiredStyle(new Genome(),75),out _) &&
                !Genome.TryDecode(RetiredStyle(mature.With(Branch.MosaicWings,1),75),out _),"Invalid retired wing style");
        }

        [MenuItem("Wildform/Check specialization models")]
        public static void CheckModels()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh {indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            try
            {
                var root=new GameObject("Branch tests");
                SceneManager.MoveGameObjectToScene(root,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var vertices=new System.Collections.Generic.List<Vector3>(50000);
                int models=0;
                foreach(var path in Branches.All)
                {
                    var parent=new Genome().With(path.Parent,5);
                    // Compare the unposed surface, including pigment-only paths.
                    // Use the same animation phase when comparing visible changes.
                    Vector3[] previousShape=null;
                    Color32[] previousColors=null;
                    Vector4[] previousPattern=null;
                    for(int stage=0;stage<=Catalogue.MaxRank;stage++)
                    {
                        var g=parent.With(path.Id,stage);
                        using var creature=new Creature(root.transform,g,shader);
                        var renderer=creature.Root.GetComponent<SkinnedMeshRenderer>();
                        var material=renderer.sharedMaterial;
                        var shape=creature.Model.vertices;
                        var colors=creature.Model.colors32;
                        var pattern=new[]{material.GetVector("_Evolution"),material.GetVector("_Climates"),material.GetVector("_Dusk"),material.GetVector("_Wild")};
                        Check(stage==0 || !previousShape.SequenceEqual(shape) || !previousColors.SequenceEqual(colors)
                            || !previousPattern.SequenceEqual(pattern),$"No visual change at {path.Id} {stage}.");
                        previousShape=shape;
                        previousColors=colors;
                        previousPattern=pattern;
                        if(stage==0)continue;
                        creature.Animate(.11f,MotionSpeed.Slow,path.Parent,.33f,1);
                        renderer.BakeMesh(baked);
                        baked.GetVertices(vertices);
                        Check(vertices.Count>0,"Empty "+path.Id);
                        foreach(var v in vertices)
                            if(float.IsNaN(v.sqrMagnitude)||float.IsInfinity(v.sqrMagnitude))
                                throw new InvalidOperationException($"Invalid geometry on {path.Id} {stage}.");
                        models++;
                    }
                }
                Debug.Log($"Wildform specialization meshes passed. {models} animated models.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
