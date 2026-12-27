using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep the swimmer's hinge and skin weights, but carve both faces
        // of the foil from the first ring, including the steering fins.
        void CarveBlade(BladeKind kind,int side,float span,Func<float,Vector3> path,
            Func<float,Vector2> chord,Func<float,Skin> bind,bool small=false,
            Func<Vector3,float,float,float,Color> coat=null)
        {
            var art=new SurfaceArt(genes,Trait.BladeFins);
            bool whale=kind==BladeKind.Flipper && !small;
            bool turtle=kind==BladeKind.Paddle;
            bool polar=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            int rows=small?36:80, sides=small?16:32;
            int first=mesh.Count;
            float phase=whale?1.65f:turtle?2.34f:1.96f;
            float sway=span*(whale?.105f:turtle?.127f:.119f);
            Vector4 Wave(float u,float t)=>new(0,t,phase*u+(small?1.81f:0),sway);
            float Growth(float t)=>Lerp(art.Strength,art.Grow(t),.5f);
            Color Pigment(Vector3 point,float t,float u,float v,float relief)
            {
                float light=relief+((whale?.145f:.061f)*Max(0,-v));
                var hue=art.Paint(light);
                if(art.Strength>=1)return hue;
                var natural=coat!=null?coat(point,t,u,v):
                    Mix(Colors.Base,Colors.Belly,Ease(-.16f,.29f,-v)*.78f);
                return Mix(natural,hue,Sqrt(Growth(t)));
            }
            float shell=turtle?L(Trait.Shell)*genes.Scale(Modifier.BackWidth):0;
            for(int i=0;i<=rows;i++)
            {
                float t=i/(float)rows;
                var shape=kind switch {
                    BladeKind.Keel=>BladeProfile.Keel(art,t),
                    BladeKind.Flipper=>BladeProfile.Flipper(art,t),
                    _=>BladeProfile.Paddle(art,t)
                };
                float k=Growth(t);
                var shift=shape.Shift;
                shift.x*=side;
                var centre=path(t);
                // Only the sweep needs to ease away from the joint. The
                // section, veins and pigment run right through the socket.
                float sweep=Ease(0,whale?.29f:.211f,t), open=1, lift=1;
                if(turtle)
                {
                    // Carry the wrist past the lip of the shell before
                    // opening the web. On the steering paddles the aft
                    // edge points back in towards the narrow shell tip.
                    open=small?Ease(.36f,.74f,t):Ease(.244f,.513f,t);
                    lift=small?Ease(.53f,.86f,t):Ease(.39f,.643f,t);
                    centre.x+=side*span*k*shell*(small?.26f:.14f)*Sin(t*PI);
                    sweep*=open;
                    shift.y*=lift;
                }
                centre+=shift*(sweep*k*span*(small?.58f:1));
                // Use the tangent of the native foil. A sudden step in a
                // lightning blade must not flip its entire cross section.
                var forward=(path(Min(1,t+.004f))-path(Max(0,t-.004f))).normalized;
                var across=Vector3.Cross(forward,Vector3.up).normalized*side;
                if(whale)across=Quaternion.AngleAxis(side*Lerp(13,-8,t),forward)*across;
                var up=Vector3.Cross(across,forward)*side;
                var origin=chord(t);
                float taper=Pow(Clamp01((1-t)/(turtle?.232f:.357f)),turtle?.47f:.69f);
                float depth=Lerp(origin.y,span*shape.Thick*Sqrt(1-t),k);
                int start=mesh.Count;
                var skin=bind(t);
                for(int j=0;j<sides;j++)
                {
                    float u=Cos(j*Tau/sides),v=Sin(j*Tau/sides);
                    float blade=(u>0?shape.Aft:shape.Fore)*taper*span;
                    // Limit only excess width beneath the shell. Narrow
                    // stems and asymmetric margins still reshape the wrist.
                    if(turtle)blade=Lerp(Min(blade,origin.x),blade,open);
                    float breadth=Lerp(origin.x,blade,k);
                    float roll=k*taper*span*shape.Lip*Max(0,u)*Max(0,u)*lift;
                    var detail=BladeFinRelief(art,kind,t,u);
                    float camber=whale?v*(1-.57f*u)+.185f*v*v:v;
                    float height=depth*camber*(1+k*detail.y);
                    var point=centre+across*(u*breadth)+up*(height+roll);
                    var color=Pigment(point,t,u,v,detail.x);
                    mesh.Point(point,color,skin,Finish.Satin,u,v,t);
                }
                if(i>0)mesh.Band(start-sides,sides,side>0);
                if(i==rows)mesh.Pole(start,sides,forward);
            }
            if(whale)BlendLimb(first,first+rows/3*sides,.185f);
            else
            {
                // The trailing corner of a broad cuff may clear a narrow
                // flank. Close it with a flat face, as on the native foil.
                int cap=mesh.Count;
                var skin=bind(0);
                for(int j=0;j<sides;j++)
                {
                    var p=mesh.Position(first+j);
                    var uv=mesh.Parameters(first+j);
                    var hue=Pigment(p,0,uv.x,uv.y,BladeFinRelief(art,kind,0,uv.x).x);
                    mesh.Point(p,hue,skin,Finish.Satin,uv.x,uv.y);
                }
                int centre=mesh.Point(path(0),Pigment(path(0),0,0,0,.24f),skin,Finish.Satin);
                for(int j=0;j<sides;j++)
                {
                    int a=cap+j,b=cap+(j+1)%sides;
                    if(side>0)mesh.Tri(centre,a,b);
                    else mesh.Tri(centre,b,a);
                }
            }
            SurfaceRange(first,polar?Detail.SideFilm:Detail.Side,i=>{
                var uv=mesh.Parameters(i);
                return Wave(uv.x,uv.w);
            });

            // Run the raised seams through the exact vertices of the foil.
            // A seam shares both the bending wave and skin of its meridian.
            // Short steering fins only need the central fold.
            void Seam(int j,float width,float brightness,bool lit)
            {
                int start=mesh.Count;
                float u=Cos(j*Tau/sides);
                Vector3 Trace(float t)
                {
                    float row=rows*t;
                    int m=Min(rows-1,(int)row);
                    int a=first+m*sides+j;
                    return Vector3.Lerp(mesh.Position(a),mesh.Position(a+sides),row-m);
                }
                float Radius(float t)=>span*width*Growth(t)*Sin(PI*t)*(polar?.56f:1);
                mesh.Tube(Trace,t=>Vector2.one*Radius(t),
                    t=>Mix(Colors.Base,art.Paint(brightness+.13f*t),Sqrt(Growth(t))),
                    bind,Finish.Enamel,rows,6,Vector3.up);
                SurfaceRange(start,polar && j!=sides/4?Detail.SideFilm:lit?Detail.SideEdge:Detail.Side,
                    i=>Wave(u,mesh.Parameters(i).w));
            }
            bool dark=art.Path is AspectBranch.Briar or AspectBranch.Eclipse;
            bool lava=art.Path==AspectBranch.Caldera;
            bool leaf=art.Family==Aspect.Bloom;
            float rib=leaf?.72f:.49f;
            Seam(sides/4,leaf?.019f:.012f,Lerp(rib,dark?.39f:lava?.94f:rib,art.Power),lava && art.Power>=.6f);
            if(!small)
            {
                bool crust=lava && art.Power>=.6f;
                Seam(sides/2,whale?.011f:.009f,Lerp(.86f,lava?.31f:dark?.65f:.86f,art.Power),!crust);
                if(art.Strength>=.6f)
                    Seam(0,leaf?.009f:.007f,Lerp(.8f,lava?.29f:dark?.72f:.8f,art.Power),!crust && !leaf);
            }
        }

        // Each return value describes pigment and relief on BOTH faces.
        // Scales fan from the turtle's wrist, folds run lengthwise on the
        // flipper, and ribs sweep obliquely across the triangular keel.
        static Vector2 BladeFinRelief(SurfaceArt art,BladeKind kind,float t,float u)
        {
            float edge=Abs(u), rim=Ease(.8f,1,edge);
            float row=kind switch {
                BladeKind.Paddle=>5.1f*t-.82f*edge*(1.18f-t),
                BladeKind.Flipper=>3.1f*t-.97f*edge+.21f*u,
                _=>4.3f*t-.73f*edge+.08f*Sin(9*t)
            };
            float line=Pow(.5f+.5f*Cos(Tau*row),6);
            float fold=.5f+.5f*Cos(9*u-4*t+1.37f*Sin(9*t+u));
            float facet=PingPong(2*row,1);
            float vein=Pow(1-edge,6);
            float tip=Ease(.39f,1,t);
            var source=art.Family switch {
                Aspect.Fire=>new Vector2(.19f+.27f*tip+.32f*fold+.24f*line+.21f*rim,.29f*fold),
                Aspect.Frost=>new Vector2(.28f+.29f*facet+.26f*tip+.24f*rim,.48f*facet-.16f),
                Aspect.Bloom=>new Vector2(.21f+.25f*line+.24f*edge+.29f*vein+.16f*tip,.26f*line+.32f*vein),
                Aspect.Storm=>new Vector2(.18f+.33f*fold+.17f*tip+.19f*rim,.46f*fold-.12f),
                Aspect.Moon=>new Vector2(.24f+.19f*fold+.26f*tip+.33f*rim,.27f*vein),
                _=>new Vector2(.27f+.32f*edge+.21f*line+.21f*tip,.34f*line)
            };
            if(art.Path==AspectBranch.None)return source;
            float fissure=Pow(1-PingPong(2*row+.39f*PingPong(7*u+3*t,1),1),5);
            var path=art.Path switch {
                AspectBranch.Phoenix=>new Vector2(.28f+.46f*edge+.19f*line+.13f*tip,.36f*line),
                AspectBranch.Caldera=>new Vector2(.16f+.19f*facet+.64f*fissure+.47f*vein,.54f*facet-.54f*fissure),
                AspectBranch.Glacier=>new Vector2(.19f+.31f*facet+.38f*rim+.15f*tip,.59f*facet+.29f*vein),
                AspectBranch.Snowfall=>new Vector2(.238f+.324f*fold+.196f*rim+.088f*tip,.49f*fold),
                AspectBranch.Orchard=>new Vector2(.26f+.42f*edge+.23f*line+.14f*tip,.26f*line+.25f*fold),
                AspectBranch.Briar=>new Vector2(.17f+.34f*vein+.22f*line+.24f*rim,.62f*vein+.23f*line),
                AspectBranch.Tempest=>new Vector2(.21f+.29f*fold+.18f*edge+.13f*tip,.67f*fold),
                AspectBranch.Lightning=>new Vector2(.17f+.56f*fissure+.31f*rim+.47f*vein,.37f*fissure),
                AspectBranch.Aurora=>new Vector2(.52f+.21f*fold+.19f*rim+.08f*tip,.19f*fold),
                AspectBranch.Eclipse=>new Vector2(.054f+.12f*fold+.57f*rim,.37f*fold),
                AspectBranch.Daybreak=>new Vector2(.37f+.35f*edge+.21f*line+.11f*tip,.44f*line),
                _=>new Vector2(.13f+.23f*tip+.58f*vein+.39f*rim,.43f*vein)
            };
            return Vector2.Lerp(source,path,art.At(t));
        }
    }
}
