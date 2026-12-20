using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    // A single dynamic draw for floating pollen, growth glints and ability previews.
    public sealed class Fireflies : System.IDisposable
    {
        const int Ambient = 85, Count = 174;
        readonly Mesh mesh;
        readonly GameObject obj;
        readonly Material mat;
        readonly Vector3[] pos = new Vector3[Count*4];
        readonly Color32[] tints = new Color32[Count*4];
        readonly Vector3[] start = new Vector3[Count];
        readonly Vector3[] speed = new Vector3[Count];
        readonly System.Random rng = new(817);
        float time, life;
        bool big;
        Color one, two;

        public Fireflies()
        {
            obj = new GameObject("Sun flecks");
            mesh = new Mesh { name = "Pollen" };
            mesh.MarkDynamic();
            mat = new Material(Resources.Load<Shader>("Wildform/Glint"));
            var uv = new Vector2[pos.Length];
            var tri = new int[Count*6];
            for (int i = 0; i < Count; i++)
            {
                int v = i*4, j = i*6;
                uv[v] = new Vector2(-1,-1); uv[v+1] = new Vector2(1,-1);
                uv[v+2] = new Vector2(1,1); uv[v+3] = new Vector2(-1,1);
                tri[j] = tri[j+3] = v; tri[j+1] = v+1; tri[j+2] = tri[j+4] = v+2; tri[j+5] = v+3;
                start[i] = new Vector3(Rand(),Rand(),Rand());
            }
            mesh.vertices = pos;
            mesh.uv = uv;
            mesh.triangles = tri;
            mesh.bounds = new Bounds(Vector3.zero,Vector3.one*200);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = obj.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }
        float Rand() => (float)rng.NextDouble();

        public void Burst(Creature creature, bool strong, Trait? trait)
        {
            life = 1;
            big = strong;
            one = creature.Colors.Glow;
            two = strong ? creature.Colors.Accent : Hex(0xffec8c);
            if (trait == Trait.Poison) two = Hex(0xbcff35);
            if (trait == Trait.Regrowth) two = Hex(0x97ff64);
            for (int i = Ambient; i < Count; i++)
            {
                float a = 2*PI*Rand();
                var dir = new Vector3(Cos(a),0,Sin(a));
                start[i] = new Vector3(0,.148f+Rand()*creature.Height*.72f,creature.Midpoint)+dir*(Rand()*.51f+.27f);
                speed[i] = dir*(.254f+Rand()*(big ? 1.81f : .668f))+Vector3.up*(Rand()*1.27f+.062f);
            }
        }

        public void Float(Camera camera, Creature creature, float dt)
        {
            time += dt;
            life = Max(0,life-dt*(big ? 1.1f : 1.63f));
            var right = camera.transform.right;
            var up = camera.transform.up;
            for (int i = 0; i < Count; i++)
            {
                Vector3 p;
                float size;
                Color c;
                float f = time*.29f+i*17.91f;
                if (i<Ambient)
                {
                    Vector3 seed = start[i];
                    float depth = Vector3.Distance(camera.transform.position,creature.Bounds.center)+2+seed.z*2;
                    p = camera.ViewportToWorldPoint(new Vector3(Repeat(seed.x+.041f*Sin(f),1),Repeat(seed.y+.017f*time+.023f*Sin(2*f),1),depth));
                    c = Mix(Hex(0xffc63e),Hex(0xfff2a1),seed.z);
                    size = depth*(.0016f+.00258f*seed.z);
                    c.a = .16f+.77f*Pow(Abs(Cos(4*f)),4);
                }
                else
                {
                    float age = 1-life;
                    p = start[i]+speed[i]*(1-life*life*.91f)-Vector3.up*(age*age*.37f);
                    size = (.042f+.064f*Abs(Sin(f)))*Sqrt(life);
                    c = i%2==0 ? one : two;
                    c.a = Min(1,life*2.5f);
                }
                int j = i*4;
                var x = right*size;
                var y = up*size*(i<Ambient?1:1.46f);
                pos[j] = p-x-y; pos[j+1] = p+x-y; pos[j+2] = p+x+y; pos[j+3] = p-x+y;
                tints[j] = tints[j+1] = tints[j+2] = tints[j+3] = c;
            }
            mesh.SetVertices(pos,0,pos.Length,MeshUpdateFlags.DontRecalculateBounds);
            mesh.colors32 = tints;
        }

        public void Dispose()
        {
            Object.Destroy(mesh);
            Object.Destroy(mat);
            Object.Destroy(obj);
        }
    }
}
