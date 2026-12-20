using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Wildform.EditorTools
{
    // BakeMesh stops at skinning. Inspect the same centerline samples sent to
    // both shader passes so wingbeats and whole-body bobbing cannot pass as bend.
    public static class SerpentineFlightValidation
    {
        const int Rate=30, Frames=4*Rate;
        const float Dt=1f/Rate;

        [MenuItem("Wildform/Check serpentine flight",true)]
        static bool Available()=>!EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Wildform/Check serpentine flight")]
        public static void Run()
        {
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            if(!shader)throw new InvalidOperationException("Missing Wildform/Porcelain shader.");
            var scene=EditorSceneManager.NewPreviewScene();
            var root=new GameObject("Serpentine flight check");
            SceneManager.MoveGameObjectToScene(root,scene);
            int designs=0;
            try
            {
                void Test(Trait wing,int wingRank,int serpent,int length,Trait? legs=null)
                {
                    var g=new Genome().With(Trait.Sinuous,serpent).With(Trait.Length,length).With(wing,wingRank);
                    if(legs.HasValue)g=g.With(legs.Value,3);
                    if(length==5)g=g.With(Trait.TaperTail,4);
                    string label=$"{wing} {wingRank}, Sinuous {serpent}, Length {length}, {legs?.ToString()??"no legs"}";
                    using var c=new Creature(root.transform,g,shader);
                    Check(c,label,g.Level(Trait.Sinuous));
                    designs++;
                }
                Test(Trait.Wings,1,1,0);
                Test(Trait.Wings,5,5,5);
                Test(Trait.Wings,5,5,5,Trait.Haunches);
                Test(Trait.BatWings,5,5,5);
                Test(Trait.BatWings,3,3,3,Trait.Striders);
                Test(Trait.MothWings,3,4,2);
                Test(Trait.MothWings,5,5,5,Trait.Pillars);
                Debug.Log($"Serpentine flight passed for {designs} designs and {designs*Frames} airborne poses.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static void Check(Creature creature,string label,float rank)
        {
            var material=creature.Root.GetComponent<SkinnedMeshRenderer>().sharedMaterial;
            void Require(bool condition,string reason)
            {
                if(!condition)throw new InvalidOperationException($"{label}, {reason}");
            }
            void Advance(MotionSpeed mode,int steps)
            {
                for(int i=0;i<steps;i++)creature.Animate(Dt,mode,null,1,1);
            }

            Advance(MotionSpeed.Slow,Rate);
            Advance(MotionSpeed.Fast,Rate+Rate/2);
            var front=new Vector2[Frames];
            var back=new Vector2[Frames];
            float worst=0,sum=0;
            int sections=0;
            for(int frame=0;frame<Frames;frame++)
            {
                Advance(MotionSpeed.Fast,1);
                var range=material.GetVector("_BendRange");
                var data=material.GetVectorArray("_BendData");
                var lift=material.GetVectorArray("_BendLift");
                Require(creature.FloatHeight>.25f && range.z==2 && range.y>0,
                    $"no airborne spatial bend at frame {frame}");
                Require(data!=null && lift!=null && data.Length>=8 && data.Length==lift.Length,
                    "incomplete bend buffers");

                // Sample the trunk only. Exclude cubic guard points, the rigid
                // head, and any long tail or wing tips that extend the bounds.
                int Station(float z)=>Clamp(1+RoundToInt((z-range.x)*range.y),1,data.Length-2);
                int first=Station(.32f), last=Station(creature.Length-1.32f);
                Require(last-first>=4,"insufficient centerline samples on the trunk");
                Vector2 Position(int j)=>new(data[j].x+data[j].y,lift[j].x);
                // Short designs have little span behind the shoulder. On
                // long ones, keep both probes within half a wavelength.
                int rear=first+(last-first)*4/5;
                int separation=Clamp(RoundToInt(1.08f*range.y),1,(last-first)/3);
                front[frame]=Position(rear-separation);
                back[frame]=Position(rear);
                float spacing=1/range.y;
                for(int i=first;i<=last;i++)
                {
                    if(!float.IsFinite(data[i].sqrMagnitude+lift[i].sqrMagnitude))
                        throw new InvalidOperationException($"{label}, nonfinite sample {i} at frame {frame}");
                    if(i==first)continue;
                    // A curved rest pose already has more arc length than
                    // its Z projection. Compare each displaced chord to that.
                    var d=data[i]-data[i-1];
                    float rest=Sqrt(spacing*spacing+d.y*d.y);
                    var step=new Vector3(d.x+d.y,lift[i].x-lift[i-1].x,spacing+d.z);
                    float error=Abs(step.magnitude/rest-1);
                    worst=Max(worst,error);
                    sum+=error;
                    sections++;
                }
            }

            Vector2 lo=back[0],hi=back[0],minOffset=back[0]-front[0],maxOffset=minOffset;
            for(int i=1;i<Frames;i++)
            {
                lo=Vector2.Min(lo,back[i]);
                hi=Vector2.Max(hi,back[i]);
                minOffset=Vector2.Min(minOffset,back[i]-front[i]);
                maxOffset=Vector2.Max(maxOffset,back[i]-front[i]);
            }
            var travel=hi-lo;
            var relative=maxOffset-minOffset;
            float delayX=Delay(front,back,0), delayY=Delay(front,back,1);
            Advance(MotionSpeed.Idle,2*Rate);
            // Inspect the stored displacements too, so a disabled shader path
            // cannot conceal stale lift or pitch carried into the next launch.
            float residual=0;
            var landed=material.GetVectorArray("_BendLift");
            Require(landed!=null && landed.Length>0,"missing bend buffer after landing");
            foreach(var sample in landed)
                residual=Max(residual,Max(Abs(sample.x),Abs(sample.z)));
            Debug.Log($"Serpentine flight {label}, excursion X/Y {travel.x:F3}/{travel.y:F3}, "+
                $"lag X/Y {delayX:F3}/{delayY:F3} s, section error mean/peak {sum/sections:P2}/{worst:P2}, "+
                $"landing residual {residual:F6}");
            float minimum=.065f*rank*Lerp(.16f,1,InverseLerp(2.5f,5.3f,creature.Length));
            Require(travel.x>minimum && travel.y>minimum,"insufficient two-axis motion");
            Require(relative.x>minimum*.2f && relative.y>minimum*.2f,"rigid centerline translation");
            Require(Max(delayX,delayY)>.01f,"no measurable head-to-tail delay");
            Require(sum/sections<.025f && worst<.09f,"excessive local length change");
            Require(Abs(creature.FloatHeight)<.001f && residual<.0001f,"vertical bend remained after landing");
        }

        // Compare the phases at the strongest frequency shared by the two
        // stations. Windowing and mean removal reject rest curvature and
        // allow a fractional number of cycles in the observation interval.
        static float Delay(Vector2[] front,Vector2[] back,int axis)
        {
            Vector2 mean=Vector2.zero;
            for(int i=0;i<Frames;i++)mean+=new Vector2(front[i][axis],back[i][axis]);
            mean/=Frames;
            float best=0,delay=0;
            for(int k=1;k<=Frames/3;k++)
            {
                Vector2 a=Vector2.zero,b=Vector2.zero;
                float omega=2*PI*k/Frames;
                for(int i=0;i<Frames;i++)
                {
                    float window=.5f-.5f*Cos(2*PI*i/(Frames-1));
                    var basis=new Vector2(Cos(omega*i),Sin(omega*i))*window;
                    a+=basis*(front[i][axis]-mean.x);
                    b+=basis*(back[i][axis]-mean.y);
                }
                float power=a.sqrMagnitude*b.sqrMagnitude;
                if(power<=best)continue;
                best=power;
                delay=Atan2(a.x*b.y-a.y*b.x,Vector2.Dot(a,b))/(omega*Rate);
            }
            return delay;
        }
    }
}
