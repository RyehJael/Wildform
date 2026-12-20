using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class ContactValidation
    {
        // Check the rendered geometry, including skin weights and sole thickness.
        // The locomotion shader only changes X and Z, so CPU-skinned Y is final.
        [MenuItem("Wildform/Check ground contact",true)]
        static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Wildform/Check ground contact")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var parent=new GameObject("Contact test");
            SceneManager.MoveGameObjectToScene(parent,scene);
            var baked=new Mesh { indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
            var points=new List<Vector3>(65536);
            var supports=new List<int>();
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            int checks=0, designs=0, clearanceChecks=0;
            try
            {
                void Check(Genome genes,string label,bool inspectExtremities=false)
                {
                    using var c=new Creature(parent.transform,genes,shader);
                    var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                    var bones=renderer.bones;
                    var soles=Array.ConvertAll(bones,b=>b.name.StartsWith("Sole ",StringComparison.Ordinal));
                    var weights=c.Model.boneWeights;
                    var bind=c.Model.bindposes;
                    c.Model.GetVertices(points);
                    supports.Clear();
                    for(int i=0;i<weights.Length;i++)
                    {
                        var w=weights[i];
                        if(c.HasLegs)
                        {
                            if( (w.weight0>.99f && soles[w.boneIndex0]) ||
                                (w.weight1>.99f && soles[w.boneIndex1]) ) supports.Add(i);
                        }
                        else if(points[i].y<.095f && bones[w.boneIndex0].name is "Spine" or "Pelvis" or "Head")
                            supports.Add(i);
                    }
                    if(supports.Count==0) throw new InvalidOperationException(label+" has no supporting vertices.");
                    // A planted foot can be correct while a fin tip or a long
                    // tail passes below it. Include the entire visible mesh.
                    void CheckClearance(string pose,int frame)
                    {
                        for(int i=0;i<points.Count;i++)
                        {
                            var v=points[i];
                            if(!float.IsFinite(v.x+v.y+v.z) || v.y<-.002f)
                                throw new InvalidOperationException($"{label}, {pose}, frame {frame}, vertex {i} at {v} near {bones[weights[i].boneIndex0].name}.");
                        }
                        clearanceChecks++;
                    }
                    bool lifted=false;
                    for(int frame=0;frame<24;frame++)
                    {
                        c.Animate(.097f,frame>=2 && frame<20,null,1,1);
                        renderer.BakeMesh(baked);
                        baked.GetVertices(points);
                        if(inspectExtremities)CheckClearance("walk",frame);
                        float low=float.MaxValue;
                        foreach(int i in supports) low=Mathf.Min(low,points[i].y);
                        // Legless swimmers rise off the stage. Check the actual
                        // skinned belly against the waterline, including stops.
                        float target=genes.Swims?c.FloatHeight:0;
                        if(!float.IsFinite(low) || Mathf.Abs(low-target)>.002f)
                            throw new InvalidOperationException($"{label}, frame {frame}, contact error {low-target:F5}.");
                        if(c.HasLegs && frame>=6 && frame<20)
                        {
                            for(int j=0;j<soles.Length;j++)
                                if(soles[j] && bones[j].localPosition.y+bind[j].m13>.012f) lifted=true;
                        }
                        checks++;
                    }
                    if(c.HasLegs && !lifted) throw new InvalidOperationException(label+" did not take a step.");
                    if(inspectExtremities)
                    {
                        // Rehearse every equipped ability with its actual rank.
                        // Start at rest and blend into walking during the pose.
                        foreach(var group in Catalogue.Groups)
                        foreach(var part in group)
                        {
                            if(!genes.Has(part))continue;
                            const int samples=18;
                            for(int j=0;j<samples;j++)
                            {
                                c.Animate(.061f,j>=samples/3,part,j/(float)(samples-1),1);
                                renderer.BakeMesh(baked);
                                baked.GetVertices(points);
                                CheckClearance(Catalogue.Get(part).Skill,j);
                            }
                        }
                    }
                    designs++;
                }
                foreach(var form in Form.All) Check(form.Genome,form.Name,true);
                Check(new Genome(),"Starter");
                var legs=Catalogue.Groups[Catalogue.PageOf(Trait.Striders)];
                var feet=Catalogue.Groups[Catalogue.PageOf(Trait.Paws)];
                for(int row=0;row<legs.Length;row++)
                {
                    var leg=legs[row];
                    Check(new Genome().With(leg,4).With(Trait.Wings,4),leg+" with wings");
                    for(int column=0;column<feet.Length;column++)
                    {
                        var foot=feet[column];
                        var body=Catalogue.Groups[0][(row+column)%Catalogue.Groups[0].Length];
                        Check(new Genome().With(body,5).With(leg,1+(row+column)%5).With(foot,5)
                            .With(Trait.BladeFins,4),leg+" / "+foot+" / "+body);
                    }
                }
                Debug.Log($"Wildform ground contact passed. {designs} designs, {checks} idle, moving and stopping poses. {clearanceChecks} whole-mesh clearance checks including abilities.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
