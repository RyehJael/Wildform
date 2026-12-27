using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Wildform.Trait;

namespace Wildform.EditorTools
{
    public static class EarAspectValidation
    {
        internal static IEnumerable<EarProfile> Styles()
        {
            foreach(EarProfile profile in System.Enum.GetValues(typeof(EarProfile)))
                if(profile!=EarProfile.None)yield return profile;
        }

        internal static Trait Part(EarProfile profile)=>profile switch {
            EarProfile.Round=>RoundEars, EarProfile.Fan=>FanEars, EarProfile.Long=>LongEars,
            EarProfile.Frilled=>FrilledEars, EarProfile.Tufted=>TuftEars,_=>Ears
        };

        internal static Genome Basis(EarProfile profile)
        {
            var g=new Genome().With(Length,3).With(Part(profile),5).With(Fur,2);
            return profile switch {
                EarProfile.Leaf=>g.With(Branch.LeafEars,5),
                EarProfile.Split=>g.With(Branch.SplitEars,5),
                EarProfile.Lateral=>g.With(EquineHead,5).With(Snout,5).With(Branch.BluntMuzzle,5),
                EarProfile.Fan=>g.With(DomedHead,4).With(HeavyNeck,4),
                _=>g
            };
        }
        internal static Quaternion View(EarProfile profile)=>Quaternion.Euler(7,
            profile is EarProfile.Fan or EarProfile.Frilled?19:profile==EarProfile.Lateral?8:11,0);

        [MenuItem("Wildform/Check ear aspects")]
        public static void Run()=>SurfaceValidation.Check(Slot.Ears,false);

        // Exercise perspective interpolation separately from the headless mesh checks.
        [MenuItem("Wildform/Check fan ear shading")]
        public static void CheckFanShading()
        {
            const int size=192;
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            if(!shader || !shader.isSupported || SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)
                throw new System.InvalidOperationException("Fan ear shading requires graphics and the Porcelain shader.");
            var scene=EditorSceneManager.NewPreviewScene();
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(size,size,24,RenderTextureFormat.ARGB32);
            var readback=new Texture2D(size,size,TextureFormat.RGBA32,false);
            try
            {
                var root=new GameObject("Fan shading");
                SceneManager.MoveGameObjectToScene(root,scene);
                var camera=new GameObject("Perspective").AddComponent<Camera>();
                camera.transform.SetParent(root.transform,false);
                camera.scene=scene;
                camera.enabled=false;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.allowHDR=false;
                camera.targetTexture=target;
                camera.fieldOfView=20;
                var view=View(EarProfile.Fan);
                var basis=Basis(EarProfile.Fan);
                var detail=new List<Vector4>();
                var ids=new List<Vector2>();
                foreach(var path in AspectBranches.All)
                {
                    var g=basis.WithAspect(FanEars,path.Parent,AspectBranches.UnlockRank)
                        .WithAspectBranch(FanEars,path.Id,AspectBranches.MaxRank);
                    using var c=new Creature(root.transform,g,shader);
                    var mesh=c.Model;
                    var (_,start,end)=c.AttachmentRanges().First(b=>b.part==FanEars);
                    var points=mesh.vertices;
                    var bounds=new Bounds(points[start],Vector3.zero);
                    mesh.GetUVs(5,detail);
                    mesh.GetUVs(6,ids);
                    // Hold the ear still so only the fragment shader sees different IDs.
                    for(int i=start;i<end;i++)
                    {
                        bounds.Encapsulate(points[i]);
                        var d=detail[i];
                        d.w=0;
                        detail[i]=d;
                    }
                    mesh.SetUVs(5,detail);
                    var offset=view*Vector3.forward*(6*bounds.extents.magnitude);
                    camera.transform.SetPositionAndRotation(bounds.center-offset,view);
                    Color32[] Capture()
                    {
                        camera.Render();
                        RenderTexture.active=target;
                        readback.ReadPixels(new Rect(0,0,size,size),0,0,false);
                        return readback.GetPixels32();
                    }
                    int branch=(int)path.Id;
                    var original=Capture();
                    int Changed(float id)
                    {
                        for(int i=start;i<end;i++)ids[i]=new Vector2(id,ids[i].y);
                        mesh.SetUVs(6,ids);
                        var pixels=Capture();
                        int changed=0;
                        for(int i=0;i<pixels.Length;i++)
                        {
                            var a=original[i];
                            var b=pixels[i];
                            if(Mathf.Abs(a.r-b.r)>3 || Mathf.Abs(a.g-b.g)>3 || Mathf.Abs(a.b-b.b)>3)changed++;
                        }
                        return changed;
                    }
                    // A blank, stale or unsupported render must fail the control.
                    if(Changed(0)<32)throw new System.InvalidOperationException($"{path.Id} fan shading did not respond to a different branch.");
                    int flicker=Changed(branch-.0001f)+Changed(branch+.0001f);
                    if(flicker>8)throw new System.InvalidOperationException($"{path.Id} fan shading changed {flicker} pixels under branch ID jitter.");
                }
                Debug.Log($"Wildform fan ear shading passed. {AspectBranches.All.Length} paths.");
            }
            finally
            {
                RenderTexture.active=previous;
                EditorSceneManager.ClosePreviewScene(scene);
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(readback);
            }
        }
    }
}
