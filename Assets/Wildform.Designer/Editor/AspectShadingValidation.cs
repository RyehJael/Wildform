using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Wildform.EditorTools
{
    public static class AspectShadingValidation
    {
        // Each row uses a different Porcelain detail mode. Test both the
        // paired fin web and the forked tail web, which share TideFilm.
        static readonly (int mode,string name)[] Rows={
            (64,"Shell"),(65,"Shell film"),
            (69,"Back"),(70,"Back edge"),(71,"Back film"),
            (72,"Side"),(73,"Side edge"),(74,"Side film"),
            (75,"Pinna"),(76,"Helix"),(77,"Ear film"),
            (78,"Tail web"),(78,"Fin web")
        };

        [MenuItem("Wildform/Check aspect shading")]
        public static void Run()
        {
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            if(!shader || !shader.isSupported || SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)
                throw new System.InvalidOperationException("Aspect shading requires graphics and the Porcelain shader.");
            var columns=Aspects.All.Select(a=>(family:a,branch:AspectBranch.None))
                .Concat(AspectBranches.All.Select(p=>(family:p.Parent,branch:p.Id))).ToArray();
            const int cell=32;
            int width=cell*columns.Length,height=cell*Rows.Length;
            var scene=EditorSceneManager.NewPreviewScene();
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
            var readback=new Texture2D(width,height,TextureFormat.RGBA32,false);
            var mesh=new Mesh();
            var material=new Material(shader);
            try
            {
                var grid=new GameObject("Aspect shading");
                SceneManager.MoveGameObjectToScene(grid,scene);
                var camera=new GameObject("Perspective").AddComponent<Camera>();
                camera.transform.SetParent(grid.transform,false);
                camera.scene=scene;
                camera.enabled=false;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.allowHDR=camera.allowMSAA=false;
                camera.targetTexture=target;
                camera.aspect=width/(float)height;
                camera.fieldOfView=50;
                grid.AddComponent<MeshFilter>().sharedMesh=mesh;
                grid.AddComponent<MeshRenderer>().sharedMaterial=material;
                material.SetVector("_AspectCue",new Vector4(0,0,1.21f,3));
                material.SetVector("_EarStyle",new Vector4((int)EarProfile.Fan,0,0,0));
                // The fin web needs a positive sway flag. Zero span keeps
                // its vertices stationary while the branch ID changes.
                material.SetVector("_FinStyle",new Vector4(1,0,0,0));

                int count=Rows.Length*columns.Length*4;
                var points=new Vector3[count];
                var normals=new Vector3[count];
                var uv=new Vector4[count];
                var owners=new Vector4[count];
                var marks=new Vector4[count];
                var paths=new Vector2[count];
                var triangles=new int[count/4*6];
                for(int i=0;i<count;i++)
                {
                    int panel=i/4,row=panel/columns.Length,col=panel%columns.Length;
                    int x=i/2%2,y=i%2;
                    // Slope every panel in depth so a constant ID goes
                    // through perspective-correct interpolation on the GPU.
                    points[i]=camera.ViewportToWorldPoint(new Vector3((col+x)/(float)columns.Length,
                        (row+y)/(float)Rows.Length,2+.95f*x+.42f*y));
                    normals[i]=new Vector3(.7f*x-.58f,.72f*y,-1).normalized;
                    uv[i]=new Vector4(2*x-1,y,6,y);
                    if(i%4==0)
                    {
                        int j=6*panel;
                        triangles[j]=i;
                        triangles[j+1]=triangles[j+4]=i+1;
                        triangles[j+2]=triangles[j+3]=i+2;
                        triangles[j+5]=i+3;
                    }
                }
                mesh.vertices=points;
                mesh.normals=normals;
                mesh.colors=Enumerable.Repeat(new Color(.43f,.32f,.27f),count).ToArray();
                mesh.SetUVs(0,uv);
                mesh.SetUVs(1,points);
                mesh.triangles=triangles;

                Color32[] Capture(float jitter=0,bool neutral=false)
                {
                    for(int i=0;i<count;i++)
                    {
                        int panel=i/4,row=panel/columns.Length;
                        var (family,branch)=columns[panel%columns.Length];
                        int mode=Rows[row].mode;
                        owners[i]=new Vector4((int)family+jitter,1,1,1);
                        paths[i]=new Vector2(neutral?0:(int)branch+jitter,branch==AspectBranch.None?0:1);
                        // A packed shell phase of zero is the most sensitive
                        // case for wrapping just below the glow boundary.
                        float phase=mode<=65?19+.1f*jitter:mode==78?i/2%2:1.37f;
                        marks[i]=new Vector4(mode,i%2,phase,row==Rows.Length-1?.1f:0);
                    }
                    mesh.SetUVs(4,owners);
                    mesh.SetUVs(5,marks);
                    mesh.SetUVs(6,paths);
                    camera.Render();
                    RenderTexture.active=target;
                    readback.ReadPixels(new Rect(0,0,width,height),0,0,false);
                    return readback.GetPixels32();
                }
                var original=Capture();
                var control=Capture(neutral:true);
                var low=Capture(-.0001f);
                var high=Capture(.0001f);
                bool Changed(int i,Color32[] pixels)
                {
                    var a=original[i];
                    var b=pixels[i];
                    return Mathf.Abs(a.r-b.r)>3 || Mathf.Abs(a.g-b.g)>3 ||
                        Mathf.Abs(a.b-b.b)>3 || Mathf.Abs(a.a-b.a)>3;
                }
                for(int r=0;r<Rows.Length;r++)
                {
                    int response=0;
                    for(int col=0;col<columns.Length;col++)
                    {
                        int flicker=0;
                        for(int y=1;y<cell-1;y++)
                        for(int x=1;x<cell-1;x++)
                        {
                            int i=(r*cell+y)*width+col*cell+x;
                            if(Changed(i,control))response++;
                            if(Changed(i,low) || Changed(i,high))flicker++;
                        }
                        if(flicker>8)throw new System.InvalidOperationException(
                            $"{Rows[r].name} {columns[col]} changed {flicker} pixels under ID jitter.");
                    }
                    if(response<32)throw new System.InvalidOperationException(
                        $"{Rows[r].name} did not respond to removing branch IDs.");
                }
                Debug.Log($"Wildform aspect shading passed. {Rows.Length} surfaces, {columns.Length} styles.");
            }
            finally
            {
                RenderTexture.active=previous;
                EditorSceneManager.ClosePreviewScene(scene);
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(material);
                Object.DestroyImmediate(mesh);
                Object.DestroyImmediate(readback);
            }
        }
    }
}
