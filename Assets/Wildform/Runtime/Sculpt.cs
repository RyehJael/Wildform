using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Wildform
{
    // Corresponds to material regions in Wildform/Porcelain.
    public enum Finish { Satin, Coat, Iris, Enamel, Gold, Feather, Shell, Velvet, Stone, Leaf, Foot, InnerEar, Leg, Hair, Membrane, Iridescent, Flame, Luminous, Petal }

    public readonly struct Skin
    {
        public readonly int A, B;
        public readonly float T;
        public Skin(int a, int b = 0, float t = 0) { A = a; B = b; T = Clamp01(t); }
        public static implicit operator Skin(int joint) => new(joint);
        public BoneWeight Weight => new() { boneIndex0 = A, boneIndex1 = B, weight0 = 1 - T, weight1 = T };
    }

    public static class Tints
    {
        public static Color Hex(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
        public static Color Mix(Color a, Color b, float t) => Color.Lerp(a, b, t);
        public static Color Shade(Color c, float k) => new(c.r * k, c.g * k, c.b * k, 1);
        public static float Ease(float a, float b, float x) => SmoothStep(0, 1, InverseLerp(a, b, x));
        public static Vector3 Curve(Vector3 a, Vector3 b, Vector3 c, float t)
            => (1-t)*(1-t)*a + 2*t*(1-t)*b + t*t*c;
        public static Vector3 Curve(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
            => (1-t)*Curve(a,b,c,t) + t*Curve(b,c,d,t);
    }

    // A single continuous set of lofts, using a common bind space for all attachments.
    public sealed class Sculpt
    {
        // A rebuilt creature owns its Unity mesh. The construction lists
        // can be reused as soon as Unity has copied the last vertex channel.
        // Retain one ordinary-sized work buffer per thread, never an outlier.
        [ThreadStatic] static Sculpt available;
        internal static Sculpt BeginCreature()
        {
            var builder=available;
            available=null;
            return builder??new Sculpt();
        }

        internal void EndCreature()
        {
            if(positions.Capacity>288000 || triangles.Capacity>1536000)return;
            positions.Clear();
            parameters.Clear();
            colors.Clear();
            triangles.Clear();
            weights.Clear();
            normals.Clear();
            tips.Clear();
            locks.Clear();
            joins.Clear();
            available=this;
        }

        readonly List<Vector3> positions = new(18000);
        readonly List<Vector4> parameters = new(18000);
        readonly List<Color32> colors = new(18000);
        readonly List<int> triangles = new(96000);
        readonly List<BoneWeight> weights = new(18000);
        readonly List<Vector3> normals = new();
        readonly List<Vector3> original=new();
        readonly List<Vector4> coordinates=new();
        readonly List<(int first, int count, Vector3 n)> tips = new();
        readonly List<(int first, int last, Vector3 n)> locks = new();
        readonly List<(int vertex,Vector3 n,float weight)> joins = new();
        public void BlendNormal(int vertex,Vector3 n,float weight) => joins.Add((vertex,n,weight));
        public void Soften(int first, Vector3 outward) => locks.Add((first,Count,outward));

        public int Count => positions.Count;
        public IReadOnlyList<int> Triangles => triangles;
        public Finish FinishAt(int vertex) => (Finish)(int)parameters[vertex].z;
        public Vector4 Parameters(int vertex) => parameters[vertex];
        public Vector3 Position(int vertex) => positions[vertex];
        public void SetPosition(int vertex,Vector3 p) => positions[vertex]=p;
        public BoneWeight WeightAt(int vertex) => weights[vertex];
        public int Point(Vector3 p, Color color, Skin skin, Finish finish, float u = 0, float v = 0, float detail = 0)
        {
            int index = Count;
            positions.Add(p);
            colors.Add(color);
            weights.Add(skin.Weight);
            parameters.Add(new Vector4(u, v, (int)finish, detail));
            return index;
        }

        public void Tri(int a, int b, int c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        public void Band(int start, int sides, bool reverse = false, bool close = true)
            => Join(start,start+sides,sides,reverse,close);

        public void Join(int start,int next,int sides,bool reverse=false,bool close=true)
        {
            int gap=next-start;
            for (int i = 0; i < sides - (close ? 0 : 1); i++)
            {
                int a = start + i, b = start + (i+1)%sides;
                if (reverse) (a,b) = (b,a);
                Tri(a,b,a+gap);
                Tri(b,b+gap,a+gap);
            }
        }

        public void Pole(int start, int sides, Vector3 normal) => tips.Add((start,sides,normal));

        public void Oval(Vector3 center, Vector3 radii, Color color, Skin skin, Finish finish = Finish.Satin,
            Quaternion rotation = default, int sides = 18, int rings = 12, Color? bottom = null)
        {
            if (rotation == default) rotation = Quaternion.identity;
            Vector3 axis = rotation * Vector3.forward;
            for (int i = 0; i <= rings; i++)
            {
                float t = i / (float)rings;
                float phi = (t-.5f)*PI;
                float r = Max(.0002f, Cos(phi));
                int start = Count;
                for (int j = 0; j < sides; j++)
                {
                    float a = 2*PI*j/sides;
                    var n = new Vector3(Cos(a)*r,Sin(a)*r,Sin(phi));
                    var p = center + rotation * Vector3.Scale(n, radii);
                    var c = bottom.HasValue ? Color.Lerp(bottom.Value,color,n.y*.5f+.5f) : color;
                    Point(p,c,skin,finish,n.x,n.y,n.z);
                }
                if (i > 0) Band(start-sides,sides);
                if (i == 0 || i == rings) Pole(start,sides,i == 0 ? -axis : axis);
            }
        }

        // Parallel transport prevents sudden twists when a bend crosses a coordinate axis.
        public void Tube(Func<float,Vector3> path, Func<float,Vector2> profile, Func<float,Color> shade,
            Func<float,Skin> skin, Finish finish = Finish.Satin, int rings = 12, int sides = 12,
            Vector3 across = default, float spiral = 0, Func<float,float,Color> paint = null)
        {
            Vector3 x = across == default ? Vector3.right : across;
            int firstRing=Count;
            for (int i = 0; i <= rings; i++)
            {
                float t = i/(float)rings;
                var center = path(t);
                var tangent = (path(Min(1,t+.002f)) - path(Max(0,t-.002f))).normalized;
                if (tangent.sqrMagnitude < .1f) tangent = Vector3.forward;
                x = Vector3.ProjectOnPlane(x,tangent);
                if (x.sqrMagnitude < .0001f) x = Vector3.Cross(tangent,
                    Abs(tangent.y) > .8f ? Vector3.forward : Vector3.up);
                x.Normalize();
                var y = Vector3.Cross(tangent,x);
                var size = profile(t);
                var joint = skin(t);
                var c = shade(t);
                int start = Count;
                for (int j = 0; j < sides; j++)
                {
                    float a = 2*PI*j/sides;
                    float r = 1 + spiral * Sin(3*a - t*PI*7);
                    var p = center + (x*(Max(.0002f,size.x)*Cos(a)) + y*(Max(.0002f,size.y)*Sin(a)))*r;
                    Point(p, paint == null ? c : paint(t,a),joint,finish,Cos(a),Sin(a),t);
                }
                if (i > 0) Band(start-sides,sides);
                if (i == 0 || i == rings)
                {
                    Vector3 outward = i == 0 ? -tangent : tangent;
                    if (size.sqrMagnitude < .000001f) Pole(start,sides,outward);
                    else if (i==rings)
                    {
                        // Duplicate the rim to keep the end-cap normal independent.
                        int cap = Count;
                        for (int j = 0; j < sides; j++)
                            Point(positions[start+j], c, joint, finish);
                        int middle = Point(center, c, joint, finish);
                        for (int j = 0; j < sides; j++)
                        {
                            int a = cap+j, b = cap+(j+1)%sides;
                            if (i == 0) Tri(middle,b,a);
                            else Tri(middle,a,b);
                        }
                    }
                }
            }
            if(profile(0).sqrMagnitude>=.000001f)
            {
                int cap=Count;
                var joint=skin(0);
                var c=shade(0);
                for(int j=0;j<sides;j++) Point(positions[firstRing+j],c,joint,finish);
                int middle=Point(path(0),c,joint,finish);
                for(int j=0;j<sides;j++) Tri(middle,cap+(j+1)%sides,cap+j);
            }
        }

        public void Stem(Vector3 root, Vector3 bend, Vector3 end, float width, float tip, Color baseColor,
            Color tipColor, Skin joint, Finish finish = Finish.Satin, int rings = 9, int sides = 9)
        {
            Tube(t => Tints.Curve(root,bend,end,t),t=>Vector2.one*Lerp(width,tip,t),
                t=>Color.Lerp(baseColor,tipColor,t), _=>joint, finish, rings, sides);
        }

        public Mesh MakeMesh(string label, Matrix4x4[] bindposes = null, Func<int,Vector3,Vector3> warp=null,
            int torsoCount=0, Func<Vector3,Vector3> limbCoordinates=null, bool fitPigment=false)
        {
            var mesh = new Mesh { name = label };
            if (Count > ushort.MaxValue) mesh.indexFormat = IndexFormat.UInt32;
            var bindCoords=positions;
            if(warp!=null)
            {
                original.Clear();
                original.AddRange(positions);
                bindCoords=original;
                for(int i=0;i<torsoCount;i++) positions[i]=warp(i,positions[i]);
                if (limbCoordinates!=null)
                    for(int i=torsoCount;i<positions.Count;i++) bindCoords[i]=limbCoordinates(positions[i]);
            }
            mesh.SetVertices(positions);
            mesh.SetColors(colors);
            mesh.SetUVs(0,parameters);
            // Keep face landmarks in anatomical space, but measure repeated
            // markings in the fitted length of the skull and neck.
            coordinates.Clear();
            if(coordinates.Capacity<Count)coordinates.Capacity=positions.Capacity;
            for(int i=0;i<Count;i++)
            {
                Vector3 p=bindCoords[i];
                coordinates.Add(new Vector4(p.x,p.y,p.z,fitPigment?positions[i].z:p.z));
            }
            mesh.SetUVs(1,coordinates);
            mesh.SetTriangles(triangles,0,true);
            mesh.RecalculateNormals();
            mesh.GetNormals(normals);
            foreach (var (first,count,n) in tips)
                for (int j = 0; j < count; j++) normals[first+j] = n;
            foreach (var (first,last,n) in locks)
                for(int j=first;j<last;j++) normals[j]=Vector3.Lerp(normals[j],n,.83f).normalized;
            foreach (var (vertex,n,weight) in joins)
                normals[vertex]=Vector3.Lerp(normals[vertex],n,weight).normalized;
            mesh.SetNormals(normals);
            if (bindposes != null)
            {
                mesh.bindposes = bindposes;
                mesh.boneWeights = weights.ToArray();
            }
            return mesh;
        }
    }
}
