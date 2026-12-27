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

        // BakeMesh stops before the body wave. Check the actual shader inputs
        // so a tine sweeping back over the ribs still turns with the skull.
        static void CheckMounts(Creature c,Transform[] bones,float station,string label)
        {
            var mounts=new List<Vector4>();
            c.Model.GetUVs(2,mounts);
            if(mounts.Count!=c.Model.vertexCount ||
                mounts.Any(m=>!float.IsFinite(m.sqrMagnitude) || m.y<-.00001f || m.y>1.00001f ||
                    m.w<-.00001f || m.w>1.00001f) ||
                mounts.Any(m=>m.y>.98f)!=c.Genes.CanFly || (!c.Genes.CanFly && mounts.Any(m=>m.y!=0)))
                throw new InvalidOperationException(label+" invalid anchors for body wave.");

            bool Skull(Vector4 m)=>Abs(m.x-station)<.0001f && m.w>.9999f;
            int spine=Array.FindIndex(bones,b=>b.name=="Spine");
            int pelvis=Array.FindIndex(bones,b=>b.name=="Pelvis");
            var weights=c.Model.boneWeights;
            int trunk=Array.FindIndex(weights,w=>w.boneIndex0==spine &&
                w.boneIndex1==pelvis && w.weight1>.1f);
            if(!Skull(mounts[0]) || !mounts.Any(m=>Abs(m.x-station)<.0001f && m.w>.1f && m.w<.9f) ||
                trunk<0 || mounts[trunk].w!=0)
                throw new InvalidOperationException(label+" invalid head to torso blend.");

            foreach(var (part,first,end) in c.AttachmentRanges())
            {
                if(Catalogue.Get(part).Slot is not (Slot.Crown or Slot.Ears or Slot.Eyes or Slot.Mouth))continue;
                for(int j=first;j<end;j++)
                    if(!Skull(mounts[j]))
                        throw new InvalidOperationException($"{label}, {part} vertex {j} bends independently of the skull.");
            }
            // Only the jointed pectoral fins share the shoulder. Pelvic
            // fins in the same attachment range must still ride the hips.
            for(int i=0;i<bones.Length;i++)
            {
                var root=bones[i];
                if(root.name!="Flower stem" && (c.Genes.CanFly || !root.name.StartsWith("Wing root ",StringComparison.Ordinal)))continue;
                float socket=c.Model.bindposes[i].inverse.m23;
                var carried=Array.ConvertAll(bones,b=>b.IsChildOf(root));
                for(int j=0;j<weights.Length;j++)
                {
                    var w=weights[j];
                    if(!carried[w.boneIndex0] || (w.weight1>0 && !carried[w.boneIndex1]))continue;
                    if(mounts[j].w<.9999f || Abs(mounts[j].x-socket)>.0001f)
                        throw new InvalidOperationException($"{label}, vertex {j} lost its anchor at {root.name}.");
                }
            }
        }

        static void CheckWalkingBend(Transform parent,Shader shader)
        {
            var snake=Form.All.Single(f=>f.Name=="Snake").Genome;
            foreach(var leg in new[]{Trait.Haunches,Trait.Crawler,Trait.Striders})
            {
                var g=snake.With(leg,5);
                if(leg==Trait.Haunches)g=g.With(Branch.Sprawl,5);
                if(leg==Trait.Striders)g=g.With(Trait.Wings,3);
                using var c=new Creature(parent,g,shader);
                var renderer=c.Root.GetComponent<SkinnedMeshRenderer>();
                var material=renderer.sharedMaterial;
                int head=Array.FindIndex(renderer.bones,b=>b.name=="Head");
                CheckMounts(c,renderer.bones,c.Model.bindposes[head].inverse.m23,"Walking snake / "+leg);
                var soles=Array.ConvertAll(renderer.bones,b=>b.name.StartsWith("Sole ",StringComparison.Ordinal));
                var mounts=new List<Vector4>();
                c.Model.GetUVs(2,mounts);
                var weights=c.Model.boneWeights;
                int pinned=0;
                for(int i=0;i<weights.Length;i++)
                {
                    var w=weights[i];
                    if(!(w.weight0==1 && soles[w.boneIndex0] || w.weight1==1 && soles[w.boneIndex1]))continue;
                    if(i>=mounts.Count || mounts[i].z!=-1 || mounts[i].y!=(g.CanFly?1:0))
                        throw new InvalidOperationException($"Walking snake / {leg} has an unpinned sole at vertex {i}.");
                    pinned++;
                }
                if(pinned==0)throw new InvalidOperationException($"Walking snake / {leg} has no sole samples.");

                const float dt=1/30f;
                float front=c.Midpoint-.34f,back=c.Midpoint+.34f;
                Vector2 Centerline()=>new(c.UndulationX(front),c.UndulationX(back));
                c.Animate(0,MotionSpeed.Idle,null,1,1);
                var rest=Centerline();
                Vector2 low=default,high=default,previous=default,first=default;
                float area=0;
                for(int i=-45;i<120;i++)
                {
                    c.Animate(dt,MotionSpeed.Slow,null,1,1);
                    if(i<0)continue;
                    var range=material.GetVector("_BendRange");
                    if(range.z!=1 || !(range.y>0))
                        throw new InvalidOperationException($"Walking snake / {leg} has no ground bend.");
                    var data=material.GetVectorArray("_BendData");
                    float X(float z)
                    {
                        var p=data[1+RoundToInt((z-range.x)*range.y)];
                        return p.x+p.y;
                    }
                    var now=new Vector2(X(front),X(back));
                    low=Vector2.Min(low,now);
                    high=Vector2.Max(high,now);
                    // The two probes trace a counterclockwise loop only when
                    // the front leads the back. Rigid sway traces a line.
                    if(i==0)first=now;
                    area+=(previous.x-first.x)*(now.y-first.y)-(previous.y-first.y)*(now.x-first.x);
                    previous=now;
                }
                if(!(Max(low.x,low.y)<-.01f && Min(high.x,high.y)>.01f && area>.1f*(high.x-low.x)*(high.y-low.y)))
                    throw new InvalidOperationException($"Walking snake / {leg} lacks a reversing tailward wave ({low} to {high}, area {area:F4}).");
                for(int i=0;i<60;i++)c.Animate(dt,MotionSpeed.Idle,null,1,1);
                if(material.GetVector("_BendRange").z!=0 || (Centerline()-rest).sqrMagnitude>1e-8f)
                    throw new InvalidOperationException($"Walking snake / {leg} retained a ground bend at rest.");
            }
        }

        // A raised fork can swivel in place even though the trunk is swimming.
        // Track the stock and the two free lobes independently. Their heights
        // should trace a loop as the tips follow the hinge through each turn.
        static void CheckForkStroke(Transform parent,Shader shader)
        {
            var form=Variations.All.Single(v=>v.Name=="Thaloryn").Genome;
            foreach(bool fire in new[]{false,true})
            {
                var g=fire?form.WithAspect(Trait.ForkedTail,Aspect.Fire,5):form;
                using var c=new Creature(parent,g,shader);
                var bones=c.Root.GetComponent<SkinnedMeshRenderer>().bones;
                Transform Joint(string name)=>bones.Single(b=>b.name==name);
                var baseJoint=Joint("Tail 1");
                var hinge=Joint("Fluke hinge");
                var port=Joint("Port fluke 6");
                var starboard=Joint("Starboard fluke 6");
                Vector3 Blade()=>.5f*(port.position+starboard.position)-hinge.position;
                const float dt=1/60f;
                c.Animate(dt,MotionSpeed.Idle,null,1,1);
                float length=Blade().magnitude;
                foreach(var speed in new[]{MotionSpeed.Slow,MotionSpeed.Fast})
                {
                    float area=0;
                    Vector2 last=default,first=default;
                    for(int i=-72;i<240;i++)
                    {
                        c.Animate(dt,speed,null,1,1);
                        if(i<0)continue;
                        var blade=Blade();
                        if(!(blade.z>.33f*length))
                            throw new InvalidOperationException($"Fork did not trail the swimmer at {speed} frame {i} ({blade}).");
                        var stroke=new Vector2(hinge.position.y-baseJoint.position.y,blade.y);
                        if(i==0)first=stroke;
                        var a=last-first;
                        var b=stroke-first;
                        area+=a.x*b.y-a.y*b.x;
                        last=stroke;
                    }
                    if(!(area>.1f*length*length))
                        throw new InvalidOperationException($"Missing fork follow-through at {speed} (area {area}).");
                }
                for(int i=0;i<100;i++)c.Animate(dt,MotionSpeed.Idle,null,1,1);
                if(Blade().y<.7f*length)
                    throw new InvalidOperationException("Fork failed to return to its resting curve.");
            }
        }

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
                    int head=Array.FindIndex(bones,b=>b.name=="Head");
                    var bindFrames=c.Model.bindposes;
                    var headBind=bindFrames[head];
                    var rack=c.AttachmentRanges().Where(b=>b.part is Trait.Antlers or Trait.SweptHorns).ToArray();
                    var original=rack.Length>0?c.Model.vertices:null;
                    // Keep the rigid skull check on every socket. Only
                    // infused shafts can also follow their own flexors.
                    var rackWeights=rack.Length>0?c.Model.boneWeights:null;
                    var rackPoses=new Dictionary<int,Matrix4x4>();
                    bool RackJoint(int id)=>id==head || bones[id].IsChildOf(bones[head]) &&
                        (g.AspectRank(Trait.SweptHorns)>0 && bones[id].name.StartsWith("Horn ") ||
                         g.AspectRank(Trait.Antlers)>0 && bones[id].name.StartsWith("Rack "));
                    if(g.Has(Trait.Antlers) || g.Has(Trait.SweptHorns))
                    {
                        // Fitting each tine to the resting S also pulls the
                        // paired beams off center before animation starts.
                        double offset=0;
                        int count=0;
                        foreach(var range in rack)
                        {
                            bool anchored=false;
                            for(int j=range.first;j<range.end;j++)
                            {
                                var w=rackWeights[j];
                                if(!RackJoint(w.boneIndex0) || w.weight1>0 && !RackJoint(w.boneIndex1) ||
                                    w.weight2>0 || w.weight3>0)
                                    throw new InvalidOperationException($"{label}, invalid crown binding at {j}.");
                                anchored|=w.boneIndex0==head && w.weight0>.9999f;
                                offset+=headBind.MultiplyPoint3x4(original[j]).x;
                                count++;
                            }
                            if(!anchored)throw new InvalidOperationException(label+" missing fixed crown root.");
                        }
                        if(rack.Length!=2 || count==0 || Math.Abs(offset/count)>.001)
                            throw new InvalidOperationException(label+" missing or off-center crown.");
                    }
                    bool water=g.Swims;
                    bool flukes=water && g[Branch.FlukeTail]==Catalogue.MaxRank && !g.Has(Trait.Sinuous) && !g.Has(Trait.Mantled);
                    if(g.Has(Trait.Sinuous) || (water && !g.Has(Trait.Mantled)))
                        CheckMounts(c,bones,headBind.inverse.m23,label);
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
                        int count=idle?34:flukes?270:146;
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
                                if(rack.Length>0)
                                {
                                    rackPoses.Clear();
                                    Matrix4x4 RackPose(int id)
                                    {
                                        if(!rackPoses.TryGetValue(id,out var pose))
                                            rackPoses[id]=pose=c.Root.worldToLocalMatrix*bones[id].localToWorldMatrix*bindFrames[id];
                                        return pose;
                                    }
                                    foreach(var range in rack)
                                    for(int j=range.first;j<range.end;j++)
                                    {
                                        var w=rackWeights[j];
                                        var expected=RackPose(w.boneIndex0).MultiplyPoint3x4(original[j]);
                                        if(w.weight1>0)
                                            expected=Vector3.Lerp(expected,RackPose(w.boneIndex1).MultiplyPoint3x4(original[j]),w.weight1);
                                        if((expected-points[j]).sqrMagnitude>.000004f)
                                            throw new InvalidOperationException($"{label}, {speed}, frame {i}, crown vertex {j} lost its attachment.");
                                    }
                                }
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
                                if(flukes)
                                {
                                    Require(Abs(c.UndulationX(c.Bounds.max.z-.86f))<.09f,"flukes swept sideways");
                                    Require(Abs(c.UndulationY(.2f))<.02f,"stroke shook the shoulders");
                                }
                                float wave=flukes?c.UndulationY(c.Bounds.max.z-.86f):
                                    g.Has(Trait.Sinuous) || (water && !g.Has(Trait.Mantled))?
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
                        else if(flukes)
                        {
                            Require(maxWave>.49f && minWave<-.49f,"flukes missed a half-stroke");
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
                Check(new Genome().With(Trait.Sinuous,5).With(Trait.Antlers,5),"Sinuous antlers",true);
                Check(new Genome().With(Trait.Sinuous,5).With(Trait.Antlers,5).With(Branch.SpikedAntlers,5)
                    .With(Trait.GillFrills,5).With(Trait.Shell,5).WithAspect(Trait.Shell,Aspect.Bloom,5),
                    "Spiked antlers, frills and blossom",true);
                Check(lowBody.With(Trait.Antlers,5).With(Branch.PalmateAntlers,5).With(Trait.LongEars,5)
                    .With(Trait.Wings,5),"Flying snake with palmate antlers",true);
                Check(new Genome().With(Trait.Streamlined,5).With(Trait.SweptHorns,5),"Swimming horns",true);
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
                CheckWalkingBend(parent.transform,shader);
                CheckForkStroke(parent.transform,shader);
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
