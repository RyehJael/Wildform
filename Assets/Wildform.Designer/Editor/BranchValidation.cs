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
            Check(Branches.All.Length==Enum.GetValues(typeof(Branch)).Length,"Missing branch definition");
            var oldSave=new Genome().With(Trait.Tail,5).With(Branch.SpikedTail,4);
            var oldFields=oldSave.Encode().Split('~');
            foreach(int paths in new[]{50,65})
                Check(Genome.TryDecode(oldFields[0].Substring(0,105)+"~"+oldFields[1].Substring(0,paths),out var migrated)
                    && oldSave.Matches(migrated),"Legacy path save "+paths);
            Check(Genome.TryDecode(oldFields[0].Substring(0,105),out var baseSave)
                && baseSave[Trait.Tail]==5,"Legacy base save");
            // The previous last path must survive both pre-aspect journals
            // and journals containing a local effect.
            var hooves=new Genome().With(Trait.Hooves,5).With(Branch.VoltHooves,3);
            var enchanted=hooves.WithAspect(Trait.Hooves,Aspect.Storm,2);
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
            var marked=cat.WithAspect(Trait.Haunches,Aspect.Sun,3).With(Trait.Dusting,2);
            var previous=marked.Encode().Split('~');
            string beforeReef=previous[0].Substring(0,119)+"~"+previous[1].Substring(0,80)+"~";
            Check(Genome.TryDecode(beforeReef+previous[2].Substring(0,119),out var migratedCat) &&
                migratedCat.Matches(marked),"119-part journal with feline paths and aspects");
            Check(!Genome.TryDecode(beforeReef+previous[2],out _),"Mismatched aspect catalogue");
            Check(Genome.SaveIndex(Trait.DiscBody)==119 && Genome.SaveIndex(Branch.RunnerFrame)==80,"Reef journal indices");
            foreach(var info in Branches.All)
            {
                var id=info.Id;
                var parent=info.Parent;
                string label=id.ToString();
                Check(Branches.Get(id)==info,label+" ID");
                var bare=new Genome().With(parent,4);
                Check(bare.With(id,1)==bare,label+" locked");
                var ready=bare.With(parent,5);
                Check(Genome.TryDecode(ready.Encode().Split('~')[0],out var legacy) && legacy.Matches(ready),"Basic save");
                var route=ready;
                for(int i=1;i<=Catalogue.MaxRank;i++)
                {
                    var before=route;
                    route=route.With(id,i);
                    Check(route.Path(parent)==info && route[parent]==5 && route[id]==i,label+" stage "+i);
                    Check(route.Stat(info.Upgrade.Attribute)==before.Stat(info.Upgrade.Attribute)+info.Upgrade.Gain,label+" stat");
                    Check(Genome.TryDecode(route.Encode(),out var loaded) && loaded.Matches(route),label+" save");
                    Check(route.With(id,i-1).Matches(before),label+" decrease");
                }
                Check(route.With(id,0).Matches(ready) && route.With(parent,4).Matches(bare),label+" removal");
                Check(route.With(parent,0).Empty,label+" orphan");
                Check(!Genome.TryDecode(bare.Encode().Split('~')[0]+"~"+route.Encode().Split('~')[1],out _),"Orphaned path save");
                foreach(var sibling in Branches.For(parent))
                {
                    if(info==sibling)continue;
                    var swap=route.With(sibling.Id,1);
                    Check(swap[id]==0 && swap[sibling.Id]==1 && swap.Growth==6,label+" swap");
                    var data=swap.Encode().ToCharArray();
                    data[Genome.SavedParts+1+Genome.SaveIndex(id)]='2';
                    Check(!Genome.TryDecode(new string(data),out _),label+" duplicate");
                }
                foreach(var other in Catalogue.Items.Select((m,i)=>(Trait)i))
                    if(route.Conflict(other)==parent)
                        Check(route.With(other,1)[id]==0,label+" slot conflict");
                foreach(var other in Branches.All)
                {
                    if(other.Parent==parent)continue;
                    var combined=route.With(other.Parent,5).With(other.Id,3);
                    if(Catalogue.Get(parent).Slot==Catalogue.Get(other.Parent).Slot &&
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
                Check(history.Current.Matches(bare),label+" redo");
            }
            Debug.Log($"Wildform branching passed. {Branches.All.Length} paths, all ranks, dependencies, conflicts and saves.");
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
                    // An animation phase or a stat increase cannot count as a visual change.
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
