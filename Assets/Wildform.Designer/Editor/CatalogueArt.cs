using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Wildform.EditorTools
{
    // Thumbnails are orthographic projections of the same editable models.
    // Use a preview scene to leave the scene and current selection untouched.
    public static class CatalogueArt
    {
        [MenuItem("Wildform/Render catalogue portraits",true)]
        static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode && DesignerBuild.EditableResources != null;

        [MenuItem("Wildform/Render catalogue portraits")]
        public static void Render()
        {
            var output = DesignerBuild.EditableResources;
            if (output == null)
                throw new System.InvalidOperationException("Render portraits in standalone Wildform or an editable local or embedded designer package.");
            var scene=EditorSceneManager.NewPreviewScene();
            var previous=RenderTexture.active;
            try
            {
                var root=new GameObject("Catalogue");
                SceneManager.MoveGameObjectToScene(root,scene);
                var camera=root.AddComponent<Camera>();
                camera.scene=scene;
                camera.enabled=false;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=Color.clear;
                camera.allowHDR=false;
                camera.orthographic=true;
                var parent=new GameObject("Poses");
                SceneManager.MoveGameObjectToScene(parent,scene);
                RenderSheet(camera,parent.transform,output,true);
                RenderSheet(camera,parent.transform,output,false);
                RenderSheet(camera,parent.transform,output,false,true);
            }
            finally
            {
                RenderTexture.active=previous;
                EditorSceneManager.ClosePreviewScene(scene);
            }
            AssetDatabase.Refresh();
        }

        static void RenderSheet(Camera camera,Transform parent,string output,bool forms,bool paths=false)
        {
            int count=paths?Branches.All.Length:forms?Form.All.Length:Catalogue.PartCount;
            int columns=paths?Branches.Columns:forms?Form.Columns:Catalogue.PartColumns;
            int rows=(count+columns-1)/columns;
            int w=forms?400:paths?200:164, h=forms?320:paths?200:164;
            var sheet=new Texture2D(columns*w,rows*h,TextureFormat.RGBA32,false);
            sheet.SetPixels32(new Color32[sheet.width*sheet.height]);
            var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
            var posed=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            camera.targetTexture=target;
            camera.aspect=w/(float)h;
            try
            {
                for(int i=0;i<count;i++)
                {
                    var part=paths?Branches.All[i].Parent:Catalogue.PartAt(i);
                    var g=forms?Form.All[i].Genome:new Genome().With(part,Catalogue.MaxRank);
                    if(paths)g=g.With(Branches.All[i].Id,Catalogue.MaxRank);
                    using var c=new Creature(parent,g,shader);
                    float angle=forms?Form.All[i].Angle:42;
                    float elevation=forms?Form.All[i].Elevation:13;
                    Vector3 center=Vector3.zero;
                    float size=0;
                    if(!forms)
                    {
                        switch(Catalogue.Get(part).Slot)
                        {
                            case Slot.Eyes: center=new Vector3(0,.92f,-.79f);size=.75f;angle=0;break;
                            case Slot.Ears: center=new Vector3(0,1.42f,-.28f);size=Max(c.Bounds.size.x*.54f,c.Bounds.max.y-1.25f);angle=3;break;
                            case Slot.Mouth:
                                angle=part==Trait.ArmCrown?54:24;
                                if(part!=Trait.ArmCrown){center=new Vector3(0,.68f,-1.15f);size=part==Trait.Trunk?1.02f:.77f;}
                                break;
                            case Slot.Crown:
                                if(part==Trait.Tusks){center=new Vector3(0,.61f,-1.22f);size=.89f;angle=15;break;}
                                if(part==Trait.Antlers){angle=18;break;}
                                center=new Vector3(0,1.74f,-.31f);size=1.12f;angle=19;break;
                            case Slot.Feet:
                                center=new Vector3(.55f,.25f,-.72f);size=.52f;angle=27;
                                if(part==Trait.RaptorFeet){center=new Vector3(.43f,.391f,0);size=1.137f;angle=68;}
                                break;
                            case Slot.Legs: center=new Vector3(0,.67f,-.22f);size=Max(.88f,c.Bounds.size.x*.57f);break;
                            case Slot.Tail: angle=part==Trait.SpiritTails?148:80;break;
                            case Slot.Sides: angle=part==Trait.MantleFins?46:16;elevation=part==Trait.MantleFins?48:13;break;
                            case Slot.Back: angle=74;break;
                            case Slot.Marking: case Slot.Skin: angle=58;break;
                            case Slot.Head: angle=51;break;
                            case Slot.Neck: angle=73;break;
                            case Slot.Build: angle=61;elevation=part==Trait.Sinuous?48:14;break;
                        }
                    }
                    if(paths)
                    {
                        if(part==Trait.Beak || part==Trait.Fangs || part==Trait.Tusks)
                        {
                            angle=56;size=part==Trait.Tusks?1.50f:1.32f;center=new Vector3(0,.74f,-1.37f);
                        }
                        if(part==Trait.Feelers||part==Trait.Horn)
                        {size=0;angle=18;}
                        if(Catalogue.Get(part).Slot==Slot.Legs || Catalogue.Get(part).Slot==Slot.Ears)
                        {size=0;angle=24;elevation=25;}
                        if(Catalogue.Get(part).Slot==Slot.Back) elevation=23;
                        if(part==Trait.Maw || part==Trait.Snout || part==Trait.Plates || part==Trait.HighNeck)
                        {size=0;angle=part==Trait.Plates?63:56;elevation=part==Trait.Plates?28:12;}
                        if(part==Trait.Talons){size=0;angle=38;elevation=12;}
                        if(part==Trait.PlumeTail){angle=Branches.All[i].Id==Branch.EyeFan?17:75;elevation=19;}
                        if(g[Branch.RayBody]>0){angle=37;elevation=55;}
                        if(g[Branch.CobraHood]>0){angle=25;elevation=14;}
                        if(g[Branch.ViperHead]>0){angle=51;elevation=39;}
                    }
                    if(!forms && (part==Trait.Coil || part==Trait.ButtonSnout || part==Trait.CranialBlade ||
                        part==Trait.Filaments ||
                        part==Trait.TuftTail))
                    {
                        size=0;
                        angle=part==Trait.TuftTail?64:part==Trait.Coil?48:27;
                    }
                    if(paths && Branches.All[i].Id==Branch.SpearBeak){size=0;angle=64;}
                    if(!forms && g.CanFly){angle=42;elevation=14;}
                    var rot=Quaternion.Euler(elevation,-angle,0);
                    if(size==0)
                    {
                        var inverse=Quaternion.Inverse(rot);
                        Vector3 low=Vector3.one*999,high=-low;
                        // Wing joints may already be folded into their carried
                        // pose. Measure the rendered silhouette of that pose.
                        var surface=c.Model;
                        if(g.CanFly)
                        {
                            c.Root.GetComponent<SkinnedMeshRenderer>().BakeMesh(posed);
                            surface=posed;
                        }
                        foreach(var point in surface.vertices)
                        {
                            var p=inverse*point;
                            low=Vector3.Min(low,p);
                            high=Vector3.Max(high,p);
                        }
                        center=rot*((low+high)*.5f);
                        size=Max((high.x-low.x)/camera.aspect,high.y-low.y)*(forms?.524f:.549f);
                        if(!forms && (part==Trait.Antlers || g.CanFly))
                        {
                            // Keep the outlying points inside the round tile's feathered edge.
                            foreach(var point in surface.vertices)
                            {
                                Vector2 offset=inverse*(point-center);
                                size=Max(size,offset.magnitude/.89f);
                            }
                        }
                    }
                    camera.transform.SetPositionAndRotation(center-rot*Vector3.forward*22,rot);
                    camera.orthographicSize=size;
                    camera.Render();
                    RenderTexture.active=target;
                    sheet.ReadPixels(new Rect(0,0,w,h),(i%columns)*w,(rows-1-i/columns)*h,false);
                }
                if(!forms)
                {
                    var data=sheet.GetPixels32();
                    for(int j=0;j<data.Length;j++)
                    {
                        float u=(j%w+.5f)/w-.5f;
                        float v=((j/sheet.width)%h+.5f)/h-.5f;
                        data[j].a=(byte)(data[j].a*(1-Tints.Ease(.451f,.488f,Sqrt(u*u+v*v))));
                    }
                    sheet.SetPixels32(data);
                }
                sheet.Apply();
                string filename=(forms?"Portraits":paths?"Paths":"Parts")+".png";
                File.WriteAllBytes(Path.Combine(output,filename),sheet.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=null;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(posed);
            }
        }
    }
}
