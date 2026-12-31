using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class AspectValidation
    {
        const int ExpectedTargets=65;

        static void Check(bool valid,string reason)
        {
            if(!valid)throw new InvalidOperationException("Part aspect: "+reason);
        }

        public static void Rules()
        {
            int targets=0, cases=0;
            var pages=new[]{"Ears","Mouth","Crown","Feet","Tails","Sides","Back","Skin"};
            var blank=new Genome();
            foreach(var part in Catalogue.Groups.SelectMany(g=>g))
            {
                Check(Aspects.Supports(part)==pages.Contains(Catalogue.Pages[Catalogue.PageOf(part)]),
                    "aspect availability on "+part);
                Check(blank.WithAspect(part,Aspect.Moon,1)==blank,"missing target "+part);
                var start=blank.With(part,1);
                if(!Aspects.Supports(part))
                {
                    Check(start.WithAspect(part,Aspect.Fire,1)==start,"unexpected target "+part);
                    continue;
                }
                targets++;
                foreach(var a in Aspects.All)
                for(int level=1;level<=Catalogue.MaxRank;level++)
                {
                    var g=blank.With(part,level);
                    for(int n=1;n<=Catalogue.MaxRank;n++)
                    {
                        var next=g.WithAspect(part,a,n);
                        Check(next.AspectOf(part)==a && next.AspectRank(part)==n && next[part]==level &&
                            next.Growth==level+n && next.Count==2 && next.AspectCount==1,"independent ranks "+part);
                        Check(next.WithAspect(part,a,n-1).Matches(g),"downgrade "+a);
                        Check(Genome.TryDecode(next.Encode(),out var loaded) && next.Matches(loaded),"journal "+part);
                        g=next;
                        cases++;
                    }
                    Check(g.With(part,0).Empty && g.With(part,1).AspectRank(part)==5,"remove "+part);
                }
            }
            var duo=blank.With(Trait.Tail,5).With(Branch.SpikedTail,3).With(Trait.Horn,1)
                .WithAspect(Trait.Tail,Aspect.Fire,2).WithAspect(Trait.Horn,Aspect.Frost,5);
            var swap=duo.WithAspect(Trait.Tail,Aspect.Bloom,1);
            Check(swap.AspectCount==2 && swap.AspectRank(Trait.Tail)==1 && swap[Branch.SpikedTail]==3,"swap");
            var shorter=swap.With(Trait.Tail,2);
            Check(shorter[Branch.SpikedTail]==3 && shorter.AspectOf(Trait.Tail)==Aspect.Bloom,"retain style and aspect at stage two");
            var replaced=swap.With(Trait.PlumeTail,4);
            Check(replaced.AspectCount==1 && replaced.AspectRank(Trait.Horn)==5 && replaced.AspectOf(Trait.Tail)==Aspect.None,"orphan");
            var history=new Lineage();
            history.Record(duo); history.Record(swap); history.Undo();
            Check(history.Current.Matches(duo),"undo");
            history.Redo();
            Check(history.Current.Matches(swap),"redo");
            var data=duo.Encode().Split('~');
            Check(!Genome.TryDecode(blank.Encode()+data[2],out _),"orphan in save");
            Check(!Genome.TryDecode(duo.Encode()+"A",out _),"long field");
            var old=blank.With(Trait.Tail,2).With(Trait.Stripes,3).Encode().Split('~');
            var expected=new[]{Aspect.Sun,Aspect.Storm,Aspect.Moon,Aspect.Frost};
            for(int i=0;i<expected.Length;i++)
            {
                var digits=old[0].Substring(0,119).ToCharArray();
                digits[115+i]='4';
                Check(Genome.TryDecode(new string(digits)+"~"+old[1].Substring(0,78),out var moved) &&
                    moved.Matches(blank.With(Trait.Tail,2).With(Trait.Stripes,3)
                    .WithAspect(Trait.Tail,expected[i],4)),"old effect "+i);
            }
            // Retired IDs are still valid in both old fields. An explicit
            // enchantment wins over an inferred Bloom during conversion.
            var retired=blank.Encode().Split('~');
            var legacyParts=retired[0].ToCharArray();
            var legacyPaths=retired[1].ToCharArray();
            legacyParts[109]='3'; legacyParts[111]='5'; legacyParts[112]='4';
            legacyParts[110]='2';
            legacyPaths[68]='5';
            string Legacy()=>new string(legacyParts)+"~"+new string(legacyPaths);
            Check(Genome.TryDecode(Legacy(),out var plant) &&
                plant.Matches(blank.With(Trait.FanEars,3).With(Trait.Shell,5).With(Trait.TaperTail,4)
                    .With(Trait.ButtonSnout,2).WithAspect(Trait.FanEars,Aspect.Bloom,3)
                    .WithAspect(Trait.Shell,Aspect.Bloom,5).WithAspect(Trait.TaperTail,Aspect.Bloom,4)),
                "legacy botanical recipe");
            Check(Genome.TryDecode(plant.Encode(),out var plantAgain) && plant.Matches(plantAgain),"plant round trip");
            legacyPaths[69]='2';
            Check(!Genome.TryDecode(Legacy(),out _),"two retired paths");
            legacyPaths[68]='0';
            var legacyEffects=new string('0',legacyParts.Length).ToCharArray();
            legacyEffects[112]='7';
            Check(Genome.TryDecode(Legacy()+"~"+new string(legacyEffects),out var lily) &&
                lily.AspectOf(Trait.Shell)==Aspect.Moon && lily.AspectRank(Trait.Shell)==2 &&
                lily.AspectOf(Trait.TaperTail)==Aspect.Frost && lily.AspectRank(Trait.TaperTail)==2,
                "legacy night lily and local override");
            legacyParts[(int)Trait.Ears]='1';
            Check(!Genome.TryDecode(Legacy(),out _),"conflicting retired ear");
            // Reconstruct a journal written by the previous game's Mossbell.
            var original=new string('0',legacyParts.Length).ToCharArray();
            original[7]='1'; original[86]='2'; original[92]='2'; original[109]='5';
            original[110]='4'; original[38]='2'; original[9]='3'; original[12]='2';
            original[112]='4'; original[111]='5';
            var lotus=retired[1].ToCharArray();
            lotus[68]='5';
            string Mossbell()=>new string(original)+"~"+new string(lotus)+"~";
            Check(Genome.TryDecode(Mossbell(),out var restored) && Form.IndexOf(restored)>=0 &&
                Form.All[Form.IndexOf(restored)].Name=="Mossbell","restore Mossbell coat");
            original[7]='2';
            Check(Genome.TryDecode(Mossbell(),out var custom) && !custom.Has(Trait.Amber),
                "preserve custom coat");
            Check(targets==ExpectedTargets,"catalogue target count");
            var white=new Palette(blank);
            foreach(var shape in new[]{Trait.Sinuous,Trait.Segmented})
            for(int rank=1;rank<=Catalogue.MaxRank;rank++)
            {
                var palette=new Palette(blank.With(shape,rank));
                Check(palette.Base==white.Base && palette.Ink==white.Ink && palette.Belly==white.Belly
                    && palette.Accent==white.Accent && palette.Iris==white.Iris,"base pigment "+shape);
            }
            foreach(var form in Form.All)
            {
                var g=form.Genome;
                foreach(var group in Catalogue.Groups)
                foreach(var t in group)
                    if(g.Has(t) && Aspects.Supports(t))g=g.WithAspect(t,Aspect.Storm,2);
                int count=0;
                while(form.NextPart(g) is Trait part)
                {
                    g=form.Step(g,part);
                    Check(++count<100,"recipe stalled "+form.Name);
                }
                Check(g.Matches(form.Genome),"recipe extras "+form.Name);
            }
            Debug.Log($"Wildform aspect rules passed. {targets} targets, {cases} independent rank combinations.");
        }

        // Ignore color, UVs, materials and animation when checking the
        // silhouette. A new coating on a byte-identical shape must fail.
        [MenuItem("Wildform/Check all aspect designs")]
        public static void Designs()=>CheckDesigns(null,null);

        [MenuItem("Wildform/Check whale aspects")]
        public static void Whale()=>CheckDesigns(_=>false,path=>path is Branch.Rorqual or Branch.FlukeTail);

        // A focused run can exercise the same shape, ownership and skinning
        // checks while iterating on a particular set of upgrades or paths.
        public static void CheckDesigns(Predicate<Trait> parts,Predicate<Branch> paths)
        {
            DesignerBuild.Validate();
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var vertices=new List<Vector3>();
            var ownership=new List<Vector4>();
            var failures=new List<string>();
            try
            {
                var parent=new GameObject("Aspect silhouettes");
                SceneManager.MoveGameObjectToScene(parent,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                int targets=0, models=0, variants=0, whaleModels=0;
                var details=new List<Vector4>();
                ulong Shape(Creature animal,Trait part)
                {
                    animal.Model.GetVertices(vertices);
                    ulong h=14695981039346656037UL;
                    foreach(var p in vertices)
                    {
                        if(!float.IsFinite(p.sqrMagnitude))throw new InvalidOperationException("Non-finite "+part);
                        unchecked
                        {
                            h=(h^(uint)Mathf.RoundToInt(p.x*10000))*1099511628211UL;
                            h=(h^(uint)Mathf.RoundToInt(p.y*10000))*1099511628211UL;
                            h=(h^(uint)Mathf.RoundToInt(p.z*10000))*1099511628211UL;
                        }
                    }
                    return h;
                }
                void Test(Genome g,Trait part,string label,bool specialized,bool whale=false)
                {
                    using var plain=new Creature(parent.transform,g,shader);
                    var seen=new Dictionary<ulong,string>{{Shape(plain,part),"plain"}};
                    foreach(var element in Aspects.All)
                    {
                        Creature previous=null;
                        try
                        {
                            for(int n=1;n<=Catalogue.MaxRank;n++)
                            {
                                var next=g.WithAspect(part,element,n);
                                var animal=new Creature(parent.transform,next,shader,previous??plain);
                                previous?.Dispose();
                                previous=animal;
                                string current=label+" "+element+" "+n;
                                ulong shape=Shape(animal,part);
                                if(seen.TryGetValue(shape,out string earlier))
                                    failures.Add(current+" matches "+earlier);
                                else seen.Add(shape,current);
                                animal.Model.GetUVs(4,ownership);
                                Check(ownership.Count==vertices.Count && ownership.Exists(x=>x.w>.5f),"empty "+current);
                                foreach(var v in ownership)
                                    if(v.w>.01f && (Mathf.Abs(v.x/v.w-(int)element)>.001f ||
                                        Mathf.Abs(v.y/v.w*Catalogue.MaxRank-n)>.001f ||
                                        Mathf.Abs(v.z/v.w-(1+(int)part))>.001f))
                                        throw new InvalidOperationException("Ownership "+current);
                                if(whale)
                                {
                                    animal.Model.GetUVs(5,details);
                                    Check(details.Exists(v=>v.x>.5f),"missing relief "+current);
                                    for(int i=0;i<details.Count;i++)
                                        // The integral tail stock blends its first rings into
                                        // the body. Raised relief still needs a full owner.
                                        if(details[i].x>.5f && ownership[i].w<=(details[i].x==53?0:.9f))
                                            throw new InvalidOperationException("Unbound relief "+current);
                                }
                                if(part==Trait.MothWings && element==Aspect.Moon)
                                    Check(animal.Model.subMeshCount==2,"missing translucent film");
                                for(int j=0;j<9;j++)animal.Animate(.033f,MotionSpeed.Fast,part,j/9f,j/8f);
                                animal.Root.GetComponent<SkinnedMeshRenderer>().BakeMesh(baked);
                                baked.GetVertices(vertices);
                                foreach(var p in vertices)
                                    if(!float.IsFinite(p.sqrMagnitude))
                                        throw new InvalidOperationException("Non-finite pose "+current);
                                if(whale)whaleModels++;
                                else if(specialized)variants++;else models++;
                            }
                        }
                        finally{previous?.Dispose();}
                    }
                }
                foreach(var page in Catalogue.Groups)
                foreach(var part in page)
                {
                    if(!Aspects.Supports(part))continue;
                    var g=new Genome().With(part,Catalogue.MaxRank);
                    if(parts==null || parts(part))
                    {
                        for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                            Test(g.With(part,rank),part,part+" at base rank "+rank,false);
                        targets++;
                        if(targets%10==0)Debug.Log("Aspect study checked "+targets+" targets.");
                    }
                    foreach(var branch in Branches.For(part))
                        if(paths==null || paths(branch.Id))
                            Test(g.With(branch.Id,Catalogue.MaxRank),part,branch.Id.ToString(),true);
                }
                // Exercise the flukes, hydrofoils and dorsal sickle together
                // with the whale's Rorqual build and baleen head.
                if(paths==null || paths(Branch.Rorqual))
                {
                    var whale=Form.All.Single(f=>f.Genome[Branch.Rorqual]>0).Genome;
                    var attachments=new[]{Trait.CrescentTail,Trait.BladeFins,Trait.DorsalFin};
                    foreach(var part in attachments)
                        Test(whale,part,"Blue Whale "+part,true,true);
                    Check(whaleModels==attachments.Length*Aspects.All.Length*Catalogue.MaxRank,"incomplete whale study");
                }
                if(failures.Count>0)throw new InvalidOperationException("Duplicate geometry ("+
                    failures.Count+"): "+string.Join(", ",failures));
                if(parts==null && paths==null)
                {
                    int eligible=Branches.All.Count(path=>Aspects.Supports(path.Parent));
                    int stages=Aspects.All.Length*Catalogue.MaxRank;
                    Check(targets==ExpectedTargets && models==targets*Catalogue.MaxRank*stages && variants==eligible*stages,
                        "incomplete design study");
                }
                Debug.Log($"Wildform aspect designs passed. {targets} targets, {models} ranked models, {variants} specialized models, {whaleModels} whale models.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        // Each existing row must stay on the moving paddle. The sculpted
        // meridians underneath it must keep evolving through all five ranks.
        static void CheckPaddle(Transform parent,Shader shader)
        {
            const int keel=59,scale=61; // UV5 in AspectDetails
            var material=new List<Vector4>();
            var g=new Genome().With(Trait.Tail,5).With(Branch.PaddleTail,5).With(Trait.Striders,3);
            var marks=new List<Vector4>();
            int sockets=0;
            using(var c=new Creature(parent,g,shader))
            {
                foreach(var b in c.AttachmentRanges())if(b.part==Trait.Tail)sockets++;
                sockets--; // the integral shaft
                Check(sockets>4,"missing paddle plates");
            }
            var shapes=new HashSet<ulong>();
            var points=new List<Vector3>();
            for(int stage=1;stage<=Catalogue.MaxRank;stage++)
            {
                using var c=new Creature(parent,g.WithAspect(Trait.Tail,Aspect.Frost,stage),shader);
                c.Model.GetUVs(5,marks);
                c.Model.GetUVs(0,material);
                c.Model.GetVertices(points);
                int rows=0,keels=0,shafts=0;
                ulong hash=14695981039346656037UL;
                foreach(var b in c.AttachmentRanges())
                {
                    if(b.part!=Trait.Tail)continue;
                    // The paddle core now wears the body coat all the way
                    // from the first cross section through to the end cap.
                    bool scute=false,flute=false;
                    bool shaft=b.end>b.first && material[b.first].w<.1f && material[b.end-1].w>.99f;
                    for(int i=b.first;i<b.end;i++)
                    {
                        int id=(int)marks[i].x;
                        scute|=id==scale;
                        flute|=id==keel;
                        shaft&=id==0 && material[i].z==(int)Finish.Coat;
                        if(id==scale || id==keel)
                            unchecked{hash=(hash^(uint)points[i].GetHashCode())*1099511628211UL;}
                    }
                    if(scute)rows++;
                    if(flute)keels++;
                    if(shaft)shafts++;
                }
                Check(rows==sockets && keels==3 && shafts==1,"paddle anatomy at Frost "+stage);
                Check(shapes.Add(hash) && c.Model.subMeshCount==1,"paddle relief at Frost "+stage);
            }
        }

        [MenuItem("Wildform/Check part aspects")]
        public static void Models()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            try
            {
                var root=new GameObject("Aspect checks");
                SceneManager.MoveGameObjectToScene(root,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                var field=new List<Vector4>();
                CheckPaddle(root.transform,shader);
                var tested=new HashSet<Trait>();
                int models=0, samples=0;
                void Sample(Genome g)
                {
                    using var c=new Creature(root.transform,g,shader);
                    c.Model.GetUVs(4,field);
                    // A form with no eligible parts can omit the channel entirely.
                    Check(field.Count==c.Model.vertexCount || g.AspectCount==0 && field.Count==0,
                        "missing or incomplete surface channel "+g.Encode());
                    var active=new HashSet<Trait>();
                    foreach(var v in field)
                    {
                        if(v.w<=.01f)continue;
                        var trait=(Trait)(Mathf.RoundToInt(v.z/v.w)-1);
                        Check(Mathf.Abs(v.x/v.w-(int)g.AspectOf(trait))<.001f &&
                            Mathf.Abs(5*v.y/v.w-g.AspectRank(trait))<.001f,"foreign pigment "+trait);
                        active.Add(trait);
                    }
                    Check(active.Count==g.AspectCount,"surface count "+g.Encode());
                    foreach(var group in Catalogue.Groups)
                    foreach(var part in group)
                        if(g.AspectRank(part)>0)
                        {
                            Check(active.Contains(part),"missing surface "+part+" in "+g.Encode());
                            tested.Add(part);
                        }
                    foreach(var speed in new[]{MotionSpeed.Idle,MotionSpeed.Slow,MotionSpeed.Fast})
                    {
                        for(int i=0;i<45;i++)c.Animate(1f/45,speed,null,1,1);
                        c.Root.GetComponent<SkinnedMeshRenderer>().BakeMesh(baked);
                        foreach(var v in baked.vertices)
                            Check(float.IsFinite(v.sqrMagnitude),"invalid animated point");
                        samples++;
                    }
                    models++;
                }
                // The smallest bases should still display the strongest effect.
                foreach(Trait t in Enum.GetValues(typeof(Trait)))
                    if(Aspects.Supports(t))
                        Sample(new Genome().With(t,1).WithAspect(t,Aspects.All[(int)t%Aspects.All.Length],5));
                foreach(var form in Form.All)
                {
                    var g=form.Genome;
                    foreach(var group in Catalogue.Groups)
                    foreach(var t in group)
                        if(g.Has(t) && Aspects.Supports(t))g=g.WithAspect(t,Aspects.All[g.AspectCount%Aspects.All.Length],4);
                    Sample(g);
                }
                Debug.Log($"Wildform aspect surfaces passed. {tested.Count} targets, {models} models, {samples} poses.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
