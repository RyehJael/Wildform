using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public enum Mark
    {
        Back, Undo, Redo, Dice, Reset, Save, Help, Home, Close, Up, Down, Left, Right, Play, Pause,
        Eye, Star, Heart, Sword, Shield, Feather, Leaf, Plus, Minus, Diamond, Ring, Check, Book, Orbit, Zoom, Sprout
    }

    // Vector-like ornament masks for the HUD only. These have no relationship to anatomy.
    public sealed class Ornaments : IDisposable
    {
        readonly Dictionary<Mark,Texture2D> marks = new();
        readonly Dictionary<int,Sprite> boxes = new();
        readonly List<UnityEngine.Object> owned = new();
        public readonly Texture2D Fade, Ribbon, Aura;
        public readonly Font Serif, Body;

        Texture2D Mask(int w,int h,Func<float,float,float> opacity)
        {
            var tex = new Texture2D(w,h,TextureFormat.RGBA32,true) {wrapMode=TextureWrapMode.Clamp, name="HUD mask"};
            var pixels = new Color32[w*h];
            for (int y=0; y<h; y++)
            for (int x=0; x<w; x++)
                pixels[y*w+x] = new Color(1,1,1,Clamp01(opacity((x+.5f)/w,(y+.5f)/h)));
            tex.SetPixels32(pixels);
            tex.Apply(true,true);
            owned.Add(tex);
            return tex;
        }

        public Ornaments()
        {
            Body = Resources.Load<Font>("Wildform/Inter-SemiBold");
            Serif = Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Palatino Linotype","Times New Roman","Noto Serif","DejaVu Serif"},48);
            if (!Serif) Serif = Body;
            else owned.Add(Serif);
            Fade = Mask(4,128,(_,y)=>y*y*(3-2*y));
            Ribbon = Mask(128,4,(x,_)=>1-SmoothStep(0,1,x));
            Aura = Mask(112,112,(x,y)=>Pow(Clamp01(1-4*((x-.5f)*(x-.5f)+(y-.5f)*(y-.5f))),2));
        }

        public Sprite Rounded(int radius)
        {
            if (boxes.TryGetValue(radius,out var sprite)) return sprite;
            int size = radius*4+12;
            float half = size*.5f;
            var tex = Mask(size,size,(x,y)=>{
                float dx = Max(0,Abs(x-.5f)*size-half+radius*2+1);
                float dy = Max(0,Abs(y-.5f)*size-half+radius*2+1);
                return .5f+(radius*2-Sqrt(dx*dx+dy*dy))*.59f;
            });
            sprite = Sprite.Create(tex,new Rect(0,0,size,size),new Vector2(.5f,.5f),200,0,SpriteMeshType.FullRect,Vector4.one*(half-1));
            owned.Add(sprite);
            boxes.Add(radius,sprite);
            return sprite;
        }

        public Texture2D Symbol(Mark mark)
        {
            if (marks.TryGetValue(mark,out var tex)) return tex;
            // Strokes are tessellated only once, then cached at 4x resolution.
            var strokes = new List<(Vector2 a,Vector2 b,float r)>();
            var dots = new List<(Vector2 center,float radius,float thickness)>();
            var fills = new List<Vector2[]>();
            void Stroke(float radius,params float[] xy)
            {
                for (int i=2;i<xy.Length;i+=2)
                    strokes.Add((new Vector2(xy[i-2],xy[i-1]),new Vector2(xy[i],xy[i+1]),radius));
            }
            void Line(params float[] xy) => Stroke(.91f,xy);
            void Circle(float x,float y,float r,float thickness=.925f) => dots.Add((new Vector2(x,y),r,thickness));
            void Dot(float x,float y,float r=1.4f) => Circle(x,y,0,r);
            void Fill(params float[] xy)
            {
                var verts = new Vector2[xy.Length/2];
                for(int i=0;i<verts.Length;i++) verts[i]=new Vector2(xy[i*2],xy[i*2+1]);
                fills.Add(verts);
            }
            switch (mark)
            {
                case Mark.Back: Line(21,12,3,12,11,4); Line(3,12,11,20); break;
                case Mark.Close: Line(5,5,19,19); Line(19,5,5,19); break;
                case Mark.Left: Line(15,5,8,12,15,19); break;
                case Mark.Right: Line(9,5,16,12,9,19); break;
                case Mark.Up: Line(5,15,12,8,19,15); break;
                case Mark.Down: Line(5,9,12,16,19,9); break;
                case Mark.Plus: Line(4,12,20,12); Line(12,4,12,20); break;
                case Mark.Minus: Line(4,12,20,12); break;
                case Mark.Play: Fill(6,3,21,12,6,21);break;
                case Mark.Pause: Stroke(1.9f,8,5,8,19);Stroke(1.9f,16,5,16,19);break;
                case Mark.Diamond: Fill(12,0,22,12,12,24,2,12);break;
                case Mark.Ring: Circle(12,12,10.5f,.72f);break;
                case Mark.Help: Circle(12,12,9.8f); Line(9,9,9.4f,7.5f,11,6.5f,13,6.5f,15,7.6f,15.3f,9,15,10.5f,12,13,12,14);Dot(12,17,1.1f); break;
                case Mark.Check: Line(3,12,9,18,21,5);break;
                case Mark.Undo: case Mark.Redo:
                    float X(float x)=> mark==Mark.Undo?x:24-x;
                    Line(X(9),3,X(3),9,X(9),15);
                    Line(X(3),9,X(14),9,X(17),9.5f,X(19.5f),11.5f,X(20.5f),14,X(20.5f),16.5f,X(19),20);
                    break;
                case Mark.Dice:
                    Line(4,4,20,4,21,5,21,19,20,20,4,20,3,19,3,5,4,4);
                    Dot(7.5f,8);Dot(16.5f,8);Dot(12,12);Dot(7.5f,16);Dot(16.5f,16);break;
                case Mark.Reset:
                    Line(4,9,6,6,10,3.8f,14,3.8f,18,6,20,10,20,14,18,18,14,20,10,20,6,18,4,15);
                    Line(3.5f,3,3.5f,10,10,10); break;
                case Mark.Save:
                    Line(4,3,16,3,21,8,21,21,3,21,3,3);Line(8,3,8,9,15,9,15,3);Line(8,21,8,14,16,14,16,21);break;
                case Mark.Book:
                    Line(12,6,8,4,2,4,2,18,8,18,12,20,16,18,22,18,22,4,16,4,12,6,12,20);break;
                case Mark.Eye:
                    Line(2,12,5,8,9,6,12,5.5f,15,6,19,8,22,12,19,16,15,18,12,18.5f,9,18,5,16,2,12);
                    Circle(12,12,3.3f);break;
                case Mark.Home:
                    Line(2,11,12,3,22,11);Line(5,9,5,21,19,21,19,9);break;
                case Mark.Star:
                    Fill(12,0,15,8,23,12,15,15,12,24,9,15,1,12,9,8);Dot(19.7f,4.5f,1.35f);break;
                case Mark.Heart:
                    Fill(12,22,3,13,1.6f,9.5f,2,6,4,4,7,3,10,4,12,6,14,4,17,3,20,4,22,6,22.4f,9.5f,21,13);break;
                case Mark.Sword:
                    Fill(7,13,16,3,22,2,21,8,11,17);
                    Stroke(1.32f,5,11,13,19); Stroke(1.4f,3,21,8,16);break;
                case Mark.Shield:
                    Fill(12,1,21,5,20,14,17,19,12,23,7,19,4,14,3,5);break;
                case Mark.Feather:
                    Fill(4,18,6,9,10,5,16,2,22,2,21,8,17,13,12,14,14,15,8,18);
                    Stroke(1.14f,3,21,12,12);break;
                case Mark.Leaf:
                    Fill(1,12,6,8,15,8,23,12,15,16,6,16);break;
                case Mark.Orbit:
                    Line(8,7,4,8,2,10,2,13,5,15,11,16,17,15,22,12,22,10,19,8,15,7);
                    Line(7,12,11,16,7,20);break;
                case Mark.Zoom:
                    Circle(10,10,6.7f);Line(15,15,21,21);Line(7,10,13,10);Line(10,7,10,13);break;
                case Mark.Sprout:
                    Fill(12,15,12,9,15,5,22,3,21,10,17,14);
                    Fill(11,18,6,17,2,13,1,8,7,9,11,13);
                    Line(12,22,12,13);break;
            }
            tex = Mask(80,80,(x,y)=>{
                var p = new Vector2(x*24,(1-y)*24);
                float d = 20;
                foreach (var (a,b,r) in strokes)
                {
                    Vector2 v = b-a;
                    d=Min(d,(p-a-v*Clamp01(Vector2.Dot(p-a,v)/Max(.001f,v.sqrMagnitude))).magnitude-r);
                }
                foreach (var (center,r,t) in dots) d=Min(d,Abs((p-center).magnitude-r)-t);
                foreach (var poly in fills)
                {
                    bool inside=false;
                    for(int i=0,j=poly.Length-1;i<poly.Length;j=i++)
                    {
                        var a=poly[i];var b=poly[j];
                        if((a.y>p.y)!=(b.y>p.y) && p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x) inside=!inside;
                    }
                    if (inside) return 1;
                }
                return .5f-d*3.4f;
            });
            marks[mark]=tex;
            return tex;
        }

        public void Dispose()
        {
            foreach (var obj in owned) UnityEngine.Object.Destroy(obj);
        }
    }
}
