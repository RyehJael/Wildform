using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Wildform.EditorTools
{
    // Exercise the same public, time-stepped animation used by the designer.
    // Measure motion on the skinned mesh and the articulated bones, so a label
    // or a state variable changing on its own cannot pass these checks.
    public static class MotionValidation
    {
        [MenuItem("Wildform/Check movement",true)]
        static bool Available()=>!EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Wildform/Check movement")]
        public static void Run()
        {
            var scene=EditorSceneManager.NewPreviewScene();
            var parent=new GameObject("Motion test");
            SceneManager.MoveGameObjectToScene(parent,scene);
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            var baked=new Mesh { indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
            var points=new List<Vector3>();
            int designs=0, frames=0, meshes=0;
            try
            {
                (float carried,float open) Check(Genome g,string label,bool inspect,bool crowded=false)
                {
                    using var c=new Creature(parent.transform,g,shader);
                    var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                    var bones=renderer.bones;
                    var feet=bones.Where(b=>b.name.StartsWith("Sole ",StringComparison.Ordinal)).ToArray();
                    var rest=Array.ConvertAll(feet,b=>b.localPosition);
                    // A wide rear toe can touch a front heel even when both
                    // ankles follow good paths. Track the rigid vertices of
                    // each fitted shoe on short, crowded builds.
                    var soles=new List<int>[feet.Length];
                    if(crowded)
                    {
                        if(feet.Length!=4)throw new InvalidOperationException(label+" requires four feet.");
                        var slots=Array.ConvertAll(bones,b=>Array.IndexOf(feet,b));
                        for(int j=0;j<soles.Length;j++)soles[j]=new List<int>();
                        var weights=c.Model.boneWeights;
                        for(int j=0;j<weights.Length;j++)
                        {
                            int foot=slots[weights[j].boneIndex0];
                            if(foot>=0 && weights[j].weight0>.999f)soles[foot].Add(j);
                        }
                        if(soles.Any(s=>s.Count==0))throw new InvalidOperationException(label+" has no sole vertices.");
                    }
                    var last=new Vector3[feet.Length];
                    var moved=new bool[feet.Length];
                    var planted=new bool[feet.Length];
                    var pitch=new float[feet.Length];
                    var stance=new Vector3[feet.Length];
                    var slip=new float[feet.Length];
                    var wing=Array.Find(bones,b=>b.name=="Wing root 1");
                    var wings=c.AttachmentRanges().Where(b=>b.part is Trait.Wings or Trait.BatWings or Trait.MothWings).ToArray();
                    float carriedSpan=0,flightSpan=0;
                    var pelvis=Array.Find(bones,b=>b.name=="Pelvis");
                    var spine=Array.Find(bones,b=>b.name=="Spine");
                    bool water=g.Swims;
                    if(!c.HasLegs && (g.Has(Trait.Sinuous) || water && !g.Has(Trait.Mantled)))
                    {
                        var mounts=new List<Vector2>();
                        c.Model.GetUVs(2,mounts);
                        if(mounts.Count!=c.Model.vertexCount ||
                            mounts.Any(m=>m.y<-.00001f || m.y>1.00001f || !float.IsFinite(m.x+m.y)) ||
                            mounts.Any(m=>m.y>.98f)!=g.CanFly || (!g.CanFly && mounts.Any(m=>m.y!=0)))
                            throw new InvalidOperationException(label+" invalid wing anchors for body wave.");
                    }
                    bool grounded=g[Branch.Sprawl]>0||g.Has(Trait.Pillars)||g.Has(Trait.Crawler)||g.Has(Trait.Filaments)||g.Has(Trait.Tentacles);
                    float walkingSpeed=0;
                    const float dt=1/60f;
                    foreach(var speed in new[]{MotionSpeed.Idle,MotionSpeed.Slow,MotionSpeed.Fast,MotionSpeed.Idle})
                    {
                        void Require(bool ok,string message)
                        {
                            if(!ok)throw new InvalidOperationException($"{label}, {speed}: {message}");
                        }
                        bool idle=speed==MotionSpeed.Idle;
                        bool fast=speed==MotionSpeed.Fast;
                        bool fly=fast && g.CanFly;
                        bool floatFree=fly || water;
                        bool suspension=false;
                        float minWave=float.MaxValue,maxWave=float.MinValue;
                        float chestLow=float.MaxValue,chestHigh=float.MinValue;
                        bool carried=false,leading=false;
                        int liftoffs=0,strides=0;
                        float bottom=1, top=-1, velocity=0;
                        Array.Clear(moved,0,moved.Length);

                        // Include acceleration, launch, deceleration and landing.
                        const int settle=72;
                        int count=idle?34:146;
                        for(int i=-settle;i<count;i++)
                        {
                            c.Animate(dt,speed,null,1,1);
                            frames++;
                            // Include the first and last step, while the gait
                            // is still blending. Subtract the ankle's travel
                            // around the rolling point of contact.
                            for(int j=0;j<feet.Length;j++)
                            {
                                var ankle=feet[j].localPosition;
                                float angle=feet[j].localEulerAngles.x;
                                bool held=c.Tracks[j].w>.86199f;
                                if(held && planted[j])
                                {
                                    float roll=DeltaAngle(pitch[j],angle)*Deg2Rad*.5f*(ankle.y+stance[j].y);
                                    slip[j]=Max(0,slip[j]+roll-(ankle.z-stance[j].z));
                                    if(slip[j]>.035f)
                                        throw new InvalidOperationException($"{label}, {speed}, frame {i}, foot {j} slid forward by {slip[j]:F4}.");
                                }
                                else slip[j]=0;
                                stance[j]=ankle;
                                pitch[j]=angle;
                                planted[j]=held;
                            }
                            if(inspect && i%6==0)
                            {
                                renderer.BakeMesh(baked);
                                baked.GetVertices(points);
                                // Use the actual tips, including secondary feathers and
                                // hindwings. A rotated shoulder alone need not close a wing.
                                if(g.CanFly && i>=0)
                                {
                                    float left=float.PositiveInfinity,right=float.NegativeInfinity;
                                    foreach(var range in wings)
                                    for(int j=range.first;j<range.end;j++)
                                    {
                                        left=Min(left,points[j].x);
                                        right=Max(right,points[j].x);
                                    }
                                    if(fly)flightSpan=Max(flightSpan,right-left);
                                    else carriedSpan=Max(carriedSpan,right-left);
                                }
                                float floor=float.MaxValue;
                                for(int j=0;j<points.Count;j++)
                                {
                                    var p=points[j];
                                    if(!float.IsFinite(p.x+p.y+p.z) || p.y<-.002f)
                                        throw new InvalidOperationException($"{label}, {speed}, frame {i}, vertex {j} at {p}.");
                                    floor=Min(floor,p.y);
                                }
                                if(i>=0 && floatFree) Require(floor>.025f,"insufficient clearance");
                                if(crowded)
                                {
                                    for(int side=0;side<2;side++)
                                    {
                                        float heel=float.NegativeInfinity,toe=float.PositiveInfinity;
                                        foreach(int j in soles[side])heel=Max(heel,points[j].z);
                                        foreach(int j in soles[side+2])toe=Min(toe,points[j].z);
                                        Require(heel<toe,"opposing feet crossed");
                                    }
                                }
                                meshes++;
                            }
                            if(i<0)continue;
                            if(idle)
                            {
                                if(!water)Require(Abs(c.FloatHeight)<.001f,"failed to settle");
                                chestLow=Min(chestLow,spine.localScale.y);
                                chestHigh=Max(chestHigh,spine.localScale.y);
                            }
                            if(fly)
                            {
                                // Measure both extremes. The first observed
                                // frame can be halfway through a stroke.
                                float tilt=(wing.localRotation*Vector3.right).y;
                                bottom=Min(bottom,tilt);
                                top=Max(top,tilt);
                                Require(c.FloatHeight>.45f,"failed to take flight");
                            }
                            if(!c.HasLegs)
                            {
                                float wave=g.Has(Trait.Sinuous) || (water && !g.Has(Trait.Mantled))?
                                    c.UndulationX(c.Midpoint*2):g.Has(Trait.Mantled)?
                                    pelvis.localScale.x:spine.localScale.z;
                                minWave=Min(minWave,wave);
                                maxWave=Max(maxWave,wave);
                                continue;
                            }
                            bool contact=false;
                            for(int j=0;j<feet.Length;j++)
                            {
                                var delta=feet[j].localPosition-rest[j];
                                if(idle)Require(delta.sqrMagnitude<.000001f,"foot drifting at rest");
                                if(fly)Require(delta.y>.23f,"feet kept stepping during flight");
                                if(delta.y>.012f)moved[j]=true;
                                if(c.Tracks[j].w>.86199f)contact=true;
                                if(Abs(delta.y)<.000001f)
                                {
                                    if(!idle && i>0 && Abs(last[j].y)<.000001f)
                                    {
                                        float v=(delta.z-last[j].z)/dt;
                                        Require(v>0,"foot slipping forward under load");
                                        if(velocity>0)Require(Abs(velocity-v)<.01f,"unequal stance speeds");
                                        velocity=v;
                                    }
                                }
                                last[j]=delta;
                            }
                            if(!contact)suspension=true;
                            bool loaded=c.Tracks[0].w>.86199f;
                            if(leading && !loaded)strides++;
                            if(carried && !contact)liftoffs++;
                            leading=loaded;
                            carried=contact;
                            if(!fly && (!fast || grounded))Require(contact,"lost ground support");
                        }
                        if(idle)
                        {
                            Require(chestHigh-chestLow>.0004f,"no breathing at rest");
                            continue;
                        }
                        if(fly)Require(top-bottom>.69f,"insufficient power stroke");
                        else if(c.HasLegs)
                        {
                            Require(Array.TrueForAll(moved,x=>x),"a leg never left the ground");
                            if(!fast)walkingSpeed=velocity;
                            else
                            {
                                Require(velocity>walkingSpeed*1.18f,"no increase in forward speed");
                                if(g.Has(Trait.Striders)||(g.Has(Trait.Haunches)&&g[Branch.Sprawl]==0)||g.Has(Trait.Stilts))
                                    Require(suspension,"missing suspension");
                                if(g.Has(Trait.Striders))
                                {
                                    // A rotary gallop includes both extended
                                    // and collected flight. Allow a partial
                                    // stride at either end of the time window.
                                    int perStride=g.Has(Trait.Hooves)?1:2;
                                    Require(strides>=3 && Abs(liftoffs-perStride*strides)<=perStride,
                                        $"unexpected gallop timing, {liftoffs} suspensions over {strides} strides");
                                }
                            }
                        }
                        else Require(maxWave-minWave>.022f,"missing propulsion");
                    }
                    float spanLimit=g.Has(Trait.Wings)?.4f:.9f;
                    if(inspect && g.CanFly && !(carriedSpan<spanLimit*flightSpan))
                        throw new InvalidOperationException($"{label} failed to fold wings. Ground span {carriedSpan:F2}, flight span {flightSpan:F2}.");
                    designs++;
                    return (carriedSpan,flightSpan);
                }

                foreach(var form in Form.All) Check(form.Genome,form.Name,true);
                Check(new Genome(),"Starter",true);
                Check(new Genome().With(Trait.Paws,3),"Feet only",true);
                Check(new Genome().With(Trait.Length,1).With(Trait.Lithe,5).With(Trait.Pillars,4)
                    .With(Trait.Paws,3).With(Trait.BroadHead,5).With(Trait.NarrowNeck,5)
                    .With(Trait.TuftTail,4),"Pillars with paws",true,true);
                Check(new Genome().With(Trait.Length,1).With(Trait.Bulk,4).With(Trait.Streamlined,5)
                    .With(Trait.Striders,1).With(Trait.Hooves,4).With(Trait.SpadeTail,1)
                    .With(Trait.BroadHead,4).With(Trait.ArchNeck,4),"Short legs with hooves",true,true);
                foreach(Trait fin in new[]{Trait.Fins,Trait.BladeFins,Trait.MantleFins,Trait.CrescentTail,
                    Trait.VeilFins,Trait.FanTail,Trait.DiscBody,Trait.PuffBody})
                    Check(new Genome().With(fin,5),fin.ToString(),true);
                foreach(Trait leg in Catalogue.Groups[Catalogue.PageOf(Trait.Striders)])
                {
                    var g=new Genome().With(leg,4);
                    Check(g,leg.ToString(),false);
                    foreach(Trait wings in new[]{Trait.Wings,Trait.BatWings,Trait.MothWings})
                        Check(g.With(wings,3),leg+" / "+wings,false);
                }
                var lowBody=Form.All.First(f=>f.Genome.Has(Trait.Sinuous)).Genome;
                foreach(Trait wings in new[]{Trait.Wings,Trait.BatWings,Trait.MothWings})
                {
                    // Measure the actual moving tips on the same torso. The
                    // last two upgrades should gain much more span in flight
                    // than they add to the width of the resting animal.
                    float previous=0,adult=0;
                    for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                    {
                        string label=$"Legless / {wings} {rank}";
                        var span=Check(new Genome().With(wings,rank),label,true);
                        if(span.open<=previous*1.12f)
                            throw new InvalidOperationException($"{label} barely changed span from {previous:F2} to {span.open:F2}.");
                        if(rank==3)adult=span.carried;
                        if(rank>3 && span.carried>adult*1.18f)
                            throw new InvalidOperationException($"{label} spread too far at rest ({span.carried:F2} vs {adult:F2}).");
                        previous=span.open;
                    }
                    Check(lowBody.With(wings,5),"Low shoulders / "+wings,true);
                }
                Debug.Log($"Wildform motion checks passed. {designs} designs, {frames} animation frames and {meshes} mesh poses.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
