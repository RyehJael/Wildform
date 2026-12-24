using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using static Wildform.Tints;
using Object = UnityEngine.Object;

namespace Wildform
{
    public enum Command
    {
        None, Start, Help, Exit, Back, Undo, Redo, Tab, Select, Add, Subtract,
        Reset, Random, Journal, Store, Load, Pose, Center, Hide, Preview, Confirm, Cancel,
        Menu, Previous, Next, Replay, Template, Recipe, BrowseRecipe, FindPart, Paths, ClosePaths, PickPath, StageUp, StageDown,
        OpenAspects, AspectTargets, CycleTarget, FocusTarget, ClearAspect, EditPart, AutoRotate,
        ExportCode, ImportCode, SetProportion, Shrink, Extend, ResetProportion,
        Fit, PickSetting, Increase, Decrease, DefaultSetting, More, ResetShape, Remove, ChooseStyle, MatchStep,
        RecipeItem, RecipeSheet, RecipeStart, ClearAspectBranch
    }

    public readonly struct Hit
    {
        public readonly Rect Area;
        public readonly Command Command;
        public readonly int Id;
        public readonly string Tip;
        public Hit(Rect area, Command command, int id, string tip)
        { Area = area; Command = command; Id = id; Tip = tip; }
        public bool Is(Command command,int id=0) => Command==command && Id==id;
    }

    // Small retained uGUI pool. Layout is only repainted when state or hover changes.
    public abstract class CanvasKit : IDisposable
    {
        readonly Canvas canvas;
        readonly List<Graphic> items = new();
        readonly List<Hit> hits = new();
        readonly Texture2D[] atlases;
        readonly float[][] cuts = {
            new[]{0,.335f,.658f,1},
            new[]{0,.343f,.645f,1},
            new[]{0,.5f,1}
        };
        int index, screenWidth, screenHeight;
        protected readonly Ornaments Pen = new();
        protected readonly Texture2D Logo;
        protected readonly Texture2D Icons, Portraits, VariationPortraits, PathIcons, AspectIcons, AntlerIcons, ManeIcons, FlowManeIcons,
            FeatherIcons, MembraneIcons, LobeIcons;
        protected static readonly Color Ivory = Hex(0xfff4d6), Gold = Hex(0xffd680), Pale = Hex(0xd4e3ce),
            Mint = Hex(0x96edbb), Smoke = Hex(0x9ebcb3), Ink = Hex(0x092624), Edge = Hex(0x88774f);
        protected float W, H;
        protected const float Mid = 450;
        protected Hit Hot;
        public float Width => W;
        public float Height => H;

        protected CanvasKit(Transform parent)
        {
            var obj = new GameObject("Wildform • interface",typeof(RectTransform),typeof(Canvas));
            obj.transform.SetParent(parent,false);
            canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            canvas.sortingOrder = 10;
            Icons=Resources.Load<Texture2D>("Wildform/Parts");
            PathIcons=Resources.Load<Texture2D>("Wildform/Paths");
            AspectIcons=Resources.Load<Texture2D>("Wildform/AspectPaths");
            AntlerIcons=Resources.Load<Texture2D>("Wildform/AntlerPaths");
            ManeIcons=Resources.Load<Texture2D>("Wildform/ManePaths");
            FlowManeIcons=Resources.Load<Texture2D>("Wildform/FlowManePaths");
            FeatherIcons=Resources.Load<Texture2D>("Wildform/FeatherPaths");
            MembraneIcons=Resources.Load<Texture2D>("Wildform/MembranePaths");
            LobeIcons=Resources.Load<Texture2D>("Wildform/LobePaths");
            Portraits=Resources.Load<Texture2D>("Wildform/Portraits");
            VariationPortraits=Resources.Load<Texture2D>("Wildform/Variations");
            Logo = Resources.Load<Texture2D>("Wildform/Wildform");
            atlases = new Texture2D[]{null,
                Resources.Load<Texture2D>("Wildform/Mantle"),Resources.Load<Texture2D>("Wildform/Adaptations")};
            Resize();
        }

        public bool Resize()
        {
            if (screenWidth==Screen.width && screenHeight==Screen.height) return false;
            screenWidth=Screen.width;
            screenHeight=Screen.height;
            float scale = Max(.1f,Min(screenHeight/900f,screenWidth/1180f));
            canvas.scaleFactor = scale;
            W = screenWidth/scale;
            H = screenHeight/scale;
            return true;
        }

        public Vector2 MousePosition(Vector2 pixel) =>
            new(pixel.x/canvas.scaleFactor, (screenHeight-pixel.y)/canvas.scaleFactor-(H-900)*.5f);

        public Hit Pick(Vector2 at)
        {
            for (int i=hits.Count-1; i>=0; i--)
                if (hits[i].Area.Contains(at)) return hits[i];
            return default;
        }

        protected void Begin(Hit hover)
        {
            Hot = hover;
            index = 0;
            hits.Clear();
        }

        protected void Finish()
        {
            for(int i=index;i<items.Count;i++)
                if(items[i].gameObject.activeSelf) items[i].gameObject.SetActive(false);
        }

        protected void Block() => hits.Clear();

        protected bool Target(Rect box,Command cmd,int id=0,string tip=null)
        {
            hits.Add(new Hit(box,cmd,id,tip));
            return Hot.Is(cmd,id);
        }

        T Draw<T>(Rect r, Color color) where T:Graphic
        {
            if (index>=items.Count || !(items[index] is T))
            {
                int match=items.FindIndex(index,g=>g is T);
                if (match<0)
                {
                    var obj = new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T));
                    obj.transform.SetParent(canvas.transform,false);
                    var gfx = obj.GetComponent<T>();
                    gfx.raycastTarget=false;
                    var rt=gfx.rectTransform;
                    rt.anchorMin=rt.anchorMax=new Vector2(0,1);
                    rt.pivot=Vector2.one*.5f;
                    items.Insert(index,gfx);
                }
                else
                {
                    var gfx = items[match];
                    items.RemoveAt(match);
                    items.Insert(index,gfx);
                }
                items[index].transform.SetSiblingIndex(index);
            }
            var result = (T)items[index++];
            if(!result.gameObject.activeSelf) result.gameObject.SetActive(true);
            result.color=color;
            var rect=result.rectTransform;
            rect.sizeDelta=r.size;
            rect.anchoredPosition=new Vector2(r.center.x,-r.center.y-(H-900)*.5f);
            rect.localRotation=Quaternion.identity;
            return result;
        }

        protected static Rect Box(float x,float y,float w,float h) => new(x,y,w,h);
        protected static Rect Center(float x,float y,float w,float h) => new(x-w*.5f,y-h*.5f,w,h);
        protected static Rect Inset(Rect r,float amount) => new(r.x+amount,r.y+amount,r.width-2*amount,r.height-2*amount);
        protected static Color Alpha(Color c, float a) { c.a=a;return c; }

        protected void TextAt(Rect r,string content,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool serif=false,bool shadow=false,bool fit=false)
        {
            if (shadow) TextAt(new Rect(r.x+1,r.y+2,r.width,r.height),content,size,Alpha(Ink,.8f),align,serif,fit:fit);
            var label = Draw<Text>(r,color);
            label.font = serif ? Pen.Serif : Pen.Body;
            label.fontSize=size;
            label.alignment=align;
            label.horizontalOverflow=HorizontalWrapMode.Overflow;
            label.verticalOverflow=VerticalWrapMode.Overflow;
            label.supportRichText=false;
            label.text=content;
            if(fit)
            {
                float width=label.preferredWidth;
                if(width>r.width)label.fontSize=Max(10,FloorToInt(size*r.width/width));
            }
        }
        protected void Centered(Rect r,string content,int size,Color color,bool serif=false,bool shadow=false)
            => TextAt(r,content,size,color,TextAnchor.MiddleCenter,serif,shadow);

        protected RawImage Paint(Rect r, Texture texture, Color tint, Rect? uv=null)
        {
            var img=Draw<RawImage>(r,tint);
            img.texture=texture;
            img.uvRect=uv??new Rect(0,0,1,1);
            return img;
        }

        protected void Plate(Rect r,Color c,int radius=8)
        {
            if(radius==0) { Paint(r,Texture2D.whiteTexture,c);return; }
            var img=Draw<Image>(r,c);
            img.sprite=Pen.Rounded(radius);
            img.type=Image.Type.Sliced;
        }
        protected void Frame(Rect r, Color fill,Color stroke,int radius=9,float border=1.45f)
        {
            Plate(r,stroke,radius);
            Plate(Inset(r,border),fill,Max(1,radius-1));
        }
        protected void Line(float x,float y,float width,Color c,float height=1) => Plate(Box(x,y,width,height),c,0);
        protected void Glyph(Mark symbol,float x,float y,float size,Color color,float angle=0)
        {
            var im = Paint(Center(x,y,size,size),Pen.Symbol(symbol),color);
            if(angle!=0) im.rectTransform.localRotation=Quaternion.Euler(0,0,angle);
        }

        protected void Illustration(Trait trait,float x,float y,float size)
        {
            int index=Catalogue.TileFor(trait);
            if(index>=0)
            {
                const int columns=Catalogue.PartColumns;
                int rows=Catalogue.PartRows;
                if (Icons) Paint(Center(x,y,size*1.11f,size*1.11f),Icons,Color.white,
                    new Rect(index%columns/(float)columns,1-(index/columns+1f)/rows,1f/columns,1f/rows));
                else Glyph(Mark.Sprout,x,y,size*.68f,Mint);
                return;
            }
            int sheet = (int)trait / 12;
            int cols = sheet == 2 ? 3 : 4;
            int id = (int)trait%12;
            int row = id/cols;
            float u = (id%cols)/(float)cols;
            float y0=cuts[sheet][row], y1=cuts[sheet][row+1];
            float margin=.002f;
            Rect uv = new(u+margin,1-y1+margin,1f/cols-2*margin,y1-y0-2*margin);
            var r = Center(x,y,size,size);
            Paint(new Rect(r.x+1,r.y+3,size,size),atlases[sheet],Alpha(Color.black,.43f),uv);
            Paint(r,atlases[sheet],Color.white,uv);
        }

        protected void Button(Rect r, Command cmd, string title,int size=17,bool lit=false,int id=0,bool enabled=true)
        {
            bool hover=enabled && Target(r,cmd,id);
            var border = !enabled ? Hex(0x42605b) : hover ? Ivory : lit ? Hex(0xffe7a5) : Edge;
            var fill = !enabled ? Hex(0x173933) : lit ? hover ? Hex(0xffe69f) : Hex(0xefbf63) :
                hover? Hex(0x27574b) : Hex(0x103831);
            Frame(r,fill,border,9,1.65f);
            if (lit && enabled)
            {
                Paint(Inset(r,4),Pen.Fade,Alpha(Ivory,.28f));
                Glyph(Mark.Diamond,r.x+18,r.center.y,8,Hex(0xab752e));
                Glyph(Mark.Diamond,r.xMax-18,r.center.y,8,Hex(0xab752e));
            }
            Centered(r,title,size,!enabled? Smoke : lit ? Hex(0x223125) : Ivory,size>=24);
        }

        protected void Tool(Rect r,Command cmd,Mark symbol,string tip,bool enabled=true,bool lit=false,int id=0)
        {
            bool hover = enabled && Target(r,cmd,id,tip);
            var fill = lit ? Hex(0x265e50) : hover ? Hex(0x275445) : Hex(0x102e2c);
            var outline = !enabled? Hex(0x3a5650) : hover ? Ivory : lit ? Gold : Edge;
            Frame(r,fill,outline,RoundToInt(r.width*.49f));
            Glyph(symbol,r.center.x,r.center.y,r.height*.52f,enabled? (hover?Ivory:Gold) : Hex(0x6e8679));
        }

        public void Dispose()
        {
            if (canvas) Object.Destroy(canvas.gameObject);
            Pen.Dispose();
        }
    }
}
