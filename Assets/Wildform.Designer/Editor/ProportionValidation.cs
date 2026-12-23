using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Wildform.Trait;
using static Wildform.Proportion;

namespace Wildform.EditorTools
{
    public static class ProportionValidation
    {
        static void Require(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException("Proportions: "+message);
        }

        public static void Rules()
        {
            var plain=new Genome();
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                if(Proportions.For(part) is not Proportion p)continue;
                var parent=plain.With(part,Catalogue.MaxRank);
                var sized=parent.With(p,999);
                Require(sized[p]==Proportions.MaxSteps(p) && !sized.SamePart(parent,part)
                    && sized.Count==parent.Count && sized.Growth==parent.Growth,part+" maximum");
                Require(sized.With(p,0).Encode()==parent.Encode() && parent.Encode().Split('~').Length==3,part+" reset");
                var tiny=sized.With(p,-999);
                Require(tiny[p]==Modifiers.Get((Modifier)p).Min && tiny.Scale(p)>0 && tiny.Scale(p)<1,part+" shrink");
                Require(Genome.TryDecode(tiny.Encode(),out var mini) && tiny.Matches(mini),part+" smaller save");
                Require(sized.With(part,4).CanAdjust(p) && sized.With(part,4)[p]==sized[p],part+" downgrade");
                Require(!sized.With(part,0).CanAdjust(p) && sized.With(part,0)[p]==0,part+" removal");
                Require(Genome.TryDecode(sized.Encode(),out var copy) && sized.Matches(copy),part+" round trip");
                foreach(var other in group)
                    if(!sized.Has(other) && sized.Conflict(other)==part)
                        Require(sized.With(other,5)[p]==0,part+" replaced by "+other);
            }
            string legacy=plain.With(Length,5).Encode();
            foreach(string suffix in new[]{"","90000000000","000000000000","000000000001","910000000000","0a0000000000","100000000000~"})
                Require(!Genome.TryDecode(legacy+"~"+suffix,out _),"accepted bad dimensions "+suffix);
            var serpent=plain.With(Sinuous,5);
            Require(!serpent.Swims && serpent.MotionName(MotionSpeed.Slow)=="Slither","land serpent");
            foreach(var part in new[]{Fins,BladeFins,GillFrills,MantleFins,VeilFins,CrescentTail,FanTail,Amphibious})
            {
                var swimmer=serpent.With(part,1);
                Require(swimmer.Swims && swimmer.MotionName(MotionSpeed.Slow)=="Swim"
                    && swimmer.MotionName(MotionSpeed.Fast)=="Burst" && !swimmer.With(Paws,1).Swims
                    && !swimmer.With(Striders,1).Swims,part+" swimming");
            }
        }

        [MenuItem("Wildform/Check extended proportions")]
        public static void Run()
        {
            Rules();
            var scene=EditorSceneManager.NewPreviewScene();
            var parent=new GameObject("Proportions");
            SceneManager.MoveGameObjectToScene(parent,scene);
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            var baked=new Mesh {indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var points=new List<Vector3>();
            var failures=new List<string>();
            int checkedPoses=0,designs=0;
            try
            {
                void Check(Genome normal,Proportion p,string name,bool cycle=false)
                {
                    using var original=new Creature(parent.transform,normal,shader);
                    var g=normal.With(p,Proportions.MaxSteps(p));
                    using var c=new Creature(parent.transform,g,shader,original);
                    var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                    var weights=c.Model.boneWeights;
                    var bones=renderer.bones;
                    designs++;
                    Require(c.Bounds.size.sqrMagnitude>original.Bounds.size.sqrMagnitude*1.01f,name+" did not grow");
                    float lowest=0;
                    string pose=null;
                    void Sample(MotionSpeed mode,int frame)
                    {
                        checkedPoses++;
                        renderer.BakeMesh(baked);
                        baked.GetVertices(points);
                        for(int j=0;j<points.Count;j++)
                        {
                            var point=points[j];
                            if(!float.IsFinite(point.sqrMagnitude))throw new InvalidOperationException(name+" invalid vertex "+j);
                            if(point.y>=lowest)continue;
                            lowest=point.y;
                            pose=$"{mode} frame {frame}, vertex {j} at {point}, {bones[weights[j].boneIndex0].name}";
                        }
                    }
                    c.Animate(0,MotionSpeed.Idle,null,1,1);
                    Sample(MotionSpeed.Idle,0);
                    foreach(var speed in new[]{MotionSpeed.Slow,MotionSpeed.Fast,MotionSpeed.Idle})
                    {
                        for(int i=1;i<=90;i++)
                        {
                            c.Animate(1/30f,speed,null,1,1);
                            if(i%(cycle?5:90)==0)Sample(speed,i);
                        }
                        if(speed==MotionSpeed.Fast && g.CanFly)Require(c.FlightBlend>.99f,name+" failed to fly");
                        if(g.Swims && !g.CanFly)Require(c.FloatHeight>.1f,name+" lost buoyancy");
                    }
                    if(lowest<-.002f)failures.Add($"{name} clipped the floor, {pose}");
                    Require(c.FlightBlend==0,name+" failed to land");
                    if(g.Has(Sinuous) && !c.HasLegs)
                    {
                        int crossings=0;
                        float last=c.UndulationX(1);
                        for(float z=1.2f;z<c.Length-1;z+=.2f)
                        {
                            float x=c.UndulationX(z);
                            if(x*last<0)crossings++;
                            last=x;
                        }
                        Require(crossings>=4,name+" lost the travelling bends");
                    }
                }

                var body=new Genome().With(Length,5);
                Check(body.With(Bulk,5),BodyThickness,"Barrel");
                Check(body.With(Sinuous,5).With(Antlers,5),BodyLength,"Land serpent",true);
                Check(Array.Find(Form.All,f=>f.Name=="Water Dragon").Genome.With(TailLength,50),BodyLength,"Long swimmer",true);
                var giant=Array.Find(Form.All,f=>f.Name=="Sauropod").Genome;
                foreach(Proportion size in Enum.GetValues(typeof(Proportion)))
                    if(size!=NeckLength)giant=giant.With(size,Proportions.MaxSteps(size));
                Check(giant,NeckLength,"Giant sauropod",true);
                foreach(var part in Catalogue.Groups[Catalogue.PageOf(Pillars)])
                    Check(body.With(part,5),LegHeight,part.ToString());
                foreach(var part in Catalogue.Groups[Catalogue.PageOf(HighNeck)])
                    Check(body.With(part,5).With(FineHead,3),NeckLength,part.ToString());
                foreach(var part in Catalogue.Groups[Catalogue.PageOf(Tail)])
                    Check(body.With(part,5).With(Pillars,4),TailLength,part.ToString());
                foreach(var part in new[]{Wings,BatWings,MothWings})
                    Check(new Genome().With(part,5),Wingspan,part.ToString(),true);
                Check(giant.With(NeckLength,70).With(Wings,5),Wingspan,"All six",true);
                Require(failures.Count==0,string.Join("\n",failures));
                Debug.Log($"Wildform extended proportions passed. {designs} designs, {checkedPoses} skinned poses.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                UnityEngine.Object.DestroyImmediate(parent);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
