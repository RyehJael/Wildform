using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class CrownAspectValidation
    {
        // Read the frontal spread of a rack, the profile of a keel and
        // the negative space inside a tusk from their natural angles.
        internal static Vector3 View(Trait part,Branch? variant)=>variant switch {
            Branch.SpiralHorn=>new Vector3(12,-39),
            Branch.ForkedHorn=>new Vector3(12,-20),
            Branch.HornBuds=>new Vector3(14,-21),
            Branch.PalmateAntlers=>new Vector3(17,-14),
            Branch.SpikedAntlers=>new Vector3(9,-15),
            Branch.CurledTusks=>new Vector3(16,-18),
            Branch.BladeTusks=>new Vector3(20,-34),
            Branch.FanFeelers=>new Vector3(14,-15),
            Branch.BeaconFeelers=>new Vector3(16,-18),
            Branch.ClubFeelers=>new Vector3(16,-14),
            Branch.HatchetCrest=>new Vector3(10,-67),
            Branch.TwinCrest=>new Vector3(23,-38),
            _=>part switch {
                Trait.Horn=>new Vector3(10,-42),
                Trait.SweptHorns=>new Vector3(17,-31),
                Trait.Antlers=>new Vector3(8,-12),
                Trait.PlumeCrest=>new Vector3(11,-15),
                Trait.Tusks=>new Vector3(21,-29),
                Trait.Feelers=>new Vector3(16,-18),
                _=>new Vector3(9,-62)
            }
        };

        [MenuItem("Wildform/Check crown aspects")]
        public static void Run()=>RunChecks(false);
        public static void CheckBlades()=>RunChecks(true);

        static void RunChecks(bool bladesOnly)
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var group=new GameObject("Crown comparison");
                SceneManager.MoveGameObjectToScene(group,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                int count=0;
                var failures=new List<Exception>();
                foreach(var part in Catalogue.Groups.SelectMany(page=>page))
                {
                    if(Catalogue.Get(part).Slot!=Slot.Crown)continue;
                    if(bladesOnly && part!=Trait.CranialBlade)continue;
                    void Check(Branch? variant)
                    {
                        try { Study(part,variant,group.transform,shader,baked); }
                        catch(InvalidOperationException error)
                        {
                            Debug.LogError(error.Message);
                            failures.Add(error);
                        }
                        count++;
                    }
                    Check(null);
                    foreach(var variant in Branches.For(part))Check(variant.Id);
                }
                if(failures.Count>0)throw new AggregateException(failures);
                Debug.Log($"Wildform {count} crown shapes passed.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static void Study(Trait part,Branch? variant,Transform parent,Shader shader,Mesh baked)
        {
            var basis=new Genome().With(Trait.Striders,4).With(Trait.ArchNeck,3)
                .With(Trait.EquineHead,3).With(Trait.KeenEyes,3).With(part,5);
            if(variant.HasValue)basis=basis.With(variant.Value,5);
            var name=variant?.ToString()??part.ToString();
            var view=View(part,variant);
            var marks=new List<Vector4>();
            var owners=new List<Vector4>();
            var points=new List<Vector3>();
            var shapes=new HashSet<ulong>();
            var poses=new List<(string label,bool[] rest,bool[] travel,Quaternion[] motion)>();
            float closest=0;
            bool[] lastRest=null,lastTravel=null;
            float nearestStep=0;
            string nearestLabel="";
            string pair="";
            void CheckStep(Creature c,int rank)
            {
                var g=c.Genes;
                var path=g.AspectBranchOf(part);
                string label=path==AspectBranch.None?g.AspectOf(part).ToString():path.ToString();
                void Require(bool condition,string reason)
                {
                    if(!condition)throw new InvalidOperationException($"{name} {label} {rank} {reason}");
                }
                bool fixedPalm=variant==Branch.PalmateAntlers && path==AspectBranch.Starfall && rank==5;
                var model=c.Model;
                var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                model.GetUVs(4,owners);
                model.GetUVs(5,marks);
                model.GetVertices(points);
                Require(marks.Count==points.Count && owners.Count==points.Count,"missing surface data");
                Require(!model.HasVertexAttribute(VertexAttribute.TexCoord7),"unexpected orbit");
                Require(model.GetBlendShapeIndex("Growth")>=0,"missing growth");
                // Hash bind geometry without light pools, motes, pigments
                // or joint transforms. Each level must change the solid.
                ulong hash=14695981039346656037UL;
                int count=0;
                bool amber=false,rivulet=false;
                var indices=new List<int>();
                for(int i=0;i<points.Count;i++)
                {
                    var o=owners[i];
                    if(o.w<=.01f || Mathf.RoundToInt(o.z/o.w)!=(int)part+1)continue;
                    Require(float.IsFinite(points[i].sqrMagnitude+marks[i].sqrMagnitude),"invalid vertex");
                    amber|=marks[i].x==17;
                    rivulet|=marks[i].x==15;
                    if(marks[i].x!=14 && marks[i].x!=63)continue;
                    indices.Add(i);
                    unchecked{hash=(hash^(uint)points[i].GetHashCode())*1099511628211UL;}
                    count++;
                }
                Require(count>0 && shapes.Add(hash),"missing or repeated crown geometry");
                if(fixedPalm)Require(amber && rivulet,"lost Starfall glow or drips");
                var joints=skin.bones.Where(b=>b.name.StartsWith("Horn ") || b.name.StartsWith("Crest ") ||
                    b.name.StartsWith("Sensor ") || b.name.StartsWith("Sensory cap ") ||
                    b.name.StartsWith("Antenna ") || b.name.StartsWith("Rack ")).ToArray();
                Require(fixedPalm?joints.Length==0:joints.Length>0,"unexpected rig");
                var motion=new Quaternion[2*joints.Length];
                bool[] rest=null;
                for(int frame=0;frame<=28;frame++)
                {
                    c.Animate(.05f,frame<7?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,frame/4f));
                    if(frame!=2 && frame!=6 && frame!=28)continue;
                    skin.BakeMesh(baked);
                    baked.GetVertices(points);
                    foreach(int i in indices)
                        Require(float.IsFinite(points[i].sqrMagnitude),"invalid pose");
                    if(frame==2 || rank!=5 && part!=Trait.CranialBlade)continue;
                    var outline=TailOutline.Project(points,owners,model.triangles,part,
                        Quaternion.Euler(view-Vector3.up*(frame==6?0:24)));
                    Require(Array.IndexOf(outline,true)>=0,"empty outline");
                    for(int i=0;i<joints.Length;i++)
                    {
                        var q=joints[i].localRotation;
                        if(frame==6)motion[i]=Quaternion.Inverse(q);
                        else motion[joints.Length+i]=motion[i]*q;
                    }
                    if(frame==6){rest=outline;continue;}
                    if(part==Trait.CranialBlade)
                    {
                        // The first rank of a specialization must also
                        // visibly depart from the fully grown parent.
                        if(lastRest!=null)
                        {
                            float step=.5f*(TailOutline.Overlap(rest,lastRest)+TailOutline.Overlap(outline,lastTravel));
                            if(step>nearestStep){nearestStep=step;nearestLabel=label+" "+rank;}
                            Require(step<.92f,$"negligible silhouette change ({step:P1})");
                        }
                        lastRest=rest;
                        lastTravel=outline;
                        if(rank!=5)continue;
                    }
                    if(!fixedPalm)
                        Require(motion.Skip(joints.Length).Any(q=>Quaternion.Angle(q,Quaternion.identity)>.1f),
                            "no change in crown pose");
                    foreach(var previous in poses)
                    {
                        float score=.5f*(TailOutline.Overlap(rest,previous.rest)+TailOutline.Overlap(outline,previous.travel));
                        if(score>closest){closest=score;pair=previous.label+"/"+label;}
                        Require(score<.90f,$"same outline as {previous.label} ({score:P1})");
                        if(previous.motion.Length!=motion.Length)continue;
                        float delta=0;
                        for(int i=joints.Length;i<motion.Length;i++)
                            delta=Mathf.Max(delta,Quaternion.Angle(motion[i],previous.motion[i]));
                        Require(delta>.1f,"same joint motion as "+previous.label);
                    }
                    poses.Add((label,rest,outline,motion));
                }
            }
            void Grow(Genome start,Aspect family,AspectBranch path)
            {
                if(part==Trait.CranialBlade)
                {
                    var source=poses.Find(p=>p.label==family.ToString());
                    lastRest=source.rest;
                    lastTravel=source.travel;
                }
                Creature prev=new Creature(parent,start,shader);
                try
                {
                    for(int rank=1;rank<=5;rank++)
                    {
                        var g=path==AspectBranch.None?start.WithAspect(part,family,rank):
                            start.WithAspectBranch(part,path,rank);
                        var current=new Creature(parent,g,shader,prev);
                        prev.Dispose();
                        prev=current;
                        CheckStep(current,rank);
                    }
                }
                finally{prev.Dispose();}
            }
            foreach(var family in Aspects.All)
            {
                Grow(basis,family,AspectBranch.None);
                foreach(var path in AspectBranches.For(family))
                    Grow(basis.WithAspect(part,family,5),family,path.Id);
            }
            Debug.Log($"Wildform {name} crown passed. {shapes.Count} designs, {poses.Count} outlines. Closest {pair} {closest:P1}.");
            if(part==Trait.CranialBlade)Debug.Log($"Wildform {name} closest adjacent silhouettes at {nearestLabel}, {nearestStep:P1}.");
        }
    }
}
