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
    public static class WingAspectValidation
    {
        [MenuItem("Wildform/Check wing aspects")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var posed=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var group=new GameObject("Wing comparison");
                SceneManager.MoveGameObjectToScene(group,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                foreach(var part in new[]{Trait.Wings,Trait.BatWings,Trait.MothWings})
                    Check(part,group.transform,shader,posed);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(posed);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        // Compare the surfaces themselves. An increase in the number of
        // trailing filaments alone must never pass a change of rank.
        static void Check(Trait part,Transform parent,Shader shader,Mesh posed)
        {
            var designs=new Dictionary<ulong,string>();
            var regions=new List<Vector4>();
            var material=new List<Vector4>();
            var bands=new HashSet<(AspectBranch path,int side,int pose,int band,ulong shape)>();
            bool Surface(float id)=>part==Trait.Wings?id==47:part==Trait.BatWings?id==48:id==49 || id==50;
            var points=new List<Vector3>();
            var start=new Genome().With(part,5);
            using var plain=new Creature(parent,start,shader);

            void Inspect(Creature c)
            {
                var g=c.Genes;
                string label=$"{part} {g.AspectOf(part)} {g.AspectRank(part)} {g.AspectBranchOf(part)} {g.AspectBranchRank(part)}";
                void Require(bool ok,string reason)
                {
                    if(!ok)throw new InvalidOperationException($"{label} {reason}");
                }
                var wings=c.AttachmentRanges().Where(b=>b.part==part).ToArray();
                var model=c.Model;
                Require(wings.Length==2 && !model.HasVertexAttribute(VertexAttribute.TexCoord7),"detached wing effect");
                model.GetUVs(4,regions);
                model.GetUVs(5,material);
                Require(regions.Count==model.vertexCount && material.Count==model.vertexCount,"missing surface data");
                Require(regions.Count(v=>v.w>0)==wings.Sum(w=>w.end-w.first),"unattached surface");
                model.GetVertices(points);
                ulong hash=14695981039346656037UL;
                foreach(var wing in wings)
                {
                    bool found=false;
                    for(int j=wing.first;j<wing.end;j++)
                    {
                        var d=material[j];
                        // See Quill, Patagium, Lobe and LobeGlass in AspectDetails.
                        if(!Surface(d.x))continue;
                        found=true;
                        unchecked{hash=(hash^(uint)points[j].GetHashCode())*1099511628211UL;}
                    }
                    Require(found,"missing wing surface");
                }
                if(designs.TryGetValue(hash,out string other))
                    throw new InvalidOperationException($"{label} matches {other}");
                designs.Add(hash,label);
                Require(model.GetBlendShapeIndex("Growth")>=0,"missing growth");
                var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                float rest=0,spread=0;
                for(int tick=0;tick<=70;tick++)
                {
                    c.Animate(.04f,tick<9?MotionSpeed.Idle:MotionSpeed.Fast,null,1,Mathf.Min(1,tick/6f));
                    if(tick!=3 && tick!=8 && (tick<44 || tick%4!=0))continue;
                    skin.BakeMesh(posed);
                    posed.GetVertices(points);
                    float width=0;
                    foreach(var wing in wings)
                    for(int j=wing.first;j<wing.end;j++)
                    {
                        var p=points[j];
                        if(!float.IsFinite(p.sqrMagnitude))throw new InvalidOperationException("Invalid wing pose "+label);
                        width=Mathf.Max(width,Mathf.Abs(p.x));
                    }
                    // A rank cannot pass by changing the free ends alone.
                    // Check the inner third and middle of the same skin on
                    // both sides, ignoring filaments and changes in pigment.
                    if((tick==8 || tick==60) && g.AspectBranchOf(part)!=AspectBranch.None)
                    {
                        for(int side=0;side<wings.Length;side++)
                        for(int band=0;band<2;band++)
                        {
                            var wing=wings[side];
                            ulong shape=14695981039346656037UL;
                            int count=0;
                            for(int j=wing.first;j<wing.end;j++)
                            {
                                var d=material[j];
                                if(!Surface(d.x) || d.y<.1f || d.y>.74f || (d.y<.39f?0:1)!=band)continue;
                                var p=points[j];
                                var q=Vector3Int.RoundToInt(p*10000);
                                unchecked{shape=(shape^(uint)q.GetHashCode())*1099511628211UL;}
                                count++;
                            }
                            Require(count>0 && bands.Add((g.AspectBranchOf(part),side,tick,band,shape)),
                                $"unchanged surface on side {side}, pose {tick}, section {band}");
                        }
                    }
                    if(tick==8)rest=width;
                    if(tick>8)spread=Mathf.Max(width,spread);
                }
                Require(spread>rest,"wing failed to open");
            }

            foreach(var a in Aspects.All)
            {
                for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                {
                    using var parentStage=new Creature(parent,start.WithAspect(part,a,rank),shader,plain);
                    Inspect(parentStage);
                }
                var mature=start.WithAspect(part,a,AspectBranches.UnlockRank);
                using var ancestor=new Creature(parent,mature,shader);
                foreach(var path in AspectBranches.For(a))
                {
                    Creature previous=null;
                    try
                    {
                        for(int rank=1;rank<=AspectBranches.MaxRank;rank++)
                        {
                            var next=mature.WithAspectBranch(part,path.Id,rank);
                            var stage=new Creature(parent,next,shader,previous??ancestor);
                            previous?.Dispose();
                            previous=stage;
                            Inspect(stage);
                        }
                    }
                    finally{previous?.Dispose();}
                }
            }
            // The long fourth finger on a sail hangs low, unlike the
            // outer feathers that tuck along the ribs of a short body.
            // Check the full landing and settling stroke on both.
            void Landing(Genome basis,AspectBranch path)
            {
                var g=basis.WithAspect(part,AspectBranches.Get(path).Parent,AspectBranches.UnlockRank)
                    .WithAspectBranch(part,path,AspectBranches.MaxRank);
                using var c=new Creature(parent,g,shader);
                var ranges=c.AttachmentRanges().Where(b=>b.part==part).ToArray();
                var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                for(int frame=0;frame<=150;frame++)
                {
                    var speed=frame<5 || frame>=77?MotionSpeed.Idle:frame<20?MotionSpeed.Slow:MotionSpeed.Fast;
                    c.Animate(.04f,speed,null,1,1);
                    if(frame<77)continue;
                    skin.BakeMesh(posed);
                    posed.GetVertices(points);
                    var world=c.Root.localToWorldMatrix;
                    foreach(var b in ranges)
                    for(int j=b.first;j<b.end;j++)
                    {
                        float y=world.MultiplyPoint3x4(points[j]).y;
                        if(!float.IsFinite(y) || y<-.001f)
                            throw new InvalidOperationException($"{part} {path} at landing frame {frame} height {y}");
                    }
                }
            }
            if(part==Trait.Wings)Landing(start,AspectBranch.Eclipse);
            if(part==Trait.BatWings)
            {
                var sail=Form.All.First(f=>f.Name=="Pterodactyl").Genome;
                Landing(sail,AspectBranch.Phoenix);
                Landing(sail,AspectBranch.Aurora);
                Landing(sail,AspectBranch.Daybreak);
            }
            Debug.Log($"Wildform {part} aspect check passed. {designs.Count} distinct surfaces during growth, rest and flight.");
        }
    }
}
