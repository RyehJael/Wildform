using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The outer whorl opens like a ginkgo leaf. The smaller, pointed
        // inner leaves overlap its seams and turn down under the cheek.
        // Use the ruff's parting and its moving joints for both whorls.
        void LeafCollar(ManeStyle style,System.Func<float,float,float,Vector3> seat,
            float arc,float loft,float coverage,float hem)
        {
            int stage=style.Stage;
            int maturity=genes[Trait.Mane];
            float power=style.Power;
            float span=loft*(.72f+.28f*genes.Scale(Modifier.HairLength));
            float opening=Min(.92f*arc,1.58f+.29f*coverage);
            // A young ruff starts as a narrow crest. The collar gains its
            // temples, side shoots and pendant throat leaves as it matures.
            int pairs=Min(stage,Min(maturity+1,4));
            float spacing=opening/pairs;
            float extent=span*(.85f+.59f*power);
            float nape=HasSlot(Slot.Sides)?.37f:Lerp(.48f,1,Ease(.08f,.91f,reach));
            int JointFor(float a)
            {
                int count=maneJoints.Length;
                return maneJoints[(RoundToInt(a*count/(2*PI))+count)%count];
            }

            // Keep the lower tip above the moving shoulder. The blade
            // bows back into the fold instead of ending in a flat cut.
            Vector3 Hem(Vector3 p)
            {
                float low=hem+.17f;
                if(p.y<low)
                {
                    p.z+=Min(.19f,.36f*(low-p.y));
                    p.y=hem+.17f*Exp((p.y-low)/.17f);
                }
                return p;
            }

            void Blade(float angle,float seed,float length,float breadth,bool outer,bool temple=false)
            {
                var root=seat(angle,-.102f,temple?.013f:outer?.27f:.116f);
                int joint=JointFor(angle);
                float cheek=Ease(.18f,1.48f,Abs(angle));
                float lean=Sin(angle)*(.045f+.114f*cheek)+.053f*Cos(seed);
                if(temple)lean=.27f*Sign(angle);
                float axis=angle+lean;
                var radial=new Vector3(Sin(axis),Cos(axis),0);
                var across=new Vector3(Cos(axis),-Sin(axis),0);
                float twist=.24f*Sin(2.4f*seed)+.31f*Sin(angle);
                float pleat=outer?5:3;
                float fan=outer?Ease(.15f,.97f,power):0;
                float hue=.5f+.5f*Cos(seed*2.35f);
                var dark=outer?Hex(0x114c30):Hex(0x103f36);
                var green=outer?Mix(Hex(0x338438),Hex(0x84b72b),hue):
                    Mix(Hex(0x166245),Hex(0x4f9139),hue);
                var fresh=outer?Mix(Hex(0x93c746),Hex(0xe4e86b),hue):Hex(0x8ac35a);
                var rim=outer?Hex(0xffeb95):Hex(0xcddd84);
                if(temple)
                {
                    dark=Hex(0x23634a);
                    green=Hex(0x8fbc8a);
                    fresh=Hex(0xe2ecc9);
                    rim=Hex(0xffedab);
                }
                // The lobes share a continuous lip. Pleating and combs
                // of bright veins radiate from the base of each blade.
                int steps=outer?20:14;
                int cuts=outer?40:24;
                int sides=2*(cuts+1);
                int start=mesh.Count;
                for(int k=0;k<=steps;k++)
                {
                    float t=k/(float)steps;
                    float arch=Max(0,Sin(PI*t));
                    float tip=Ease(.55f,1,t);
                    float blade=Pow(arch,.79f)*(.79f+.37f*t);
                    float margin=Lerp(blade,t*(1.51f-.70f*t),fan)+.012f;
                    if(temple)margin*=1.28f-.84f*t;
                    float width=breadth*margin;
                    // Inner leaves curl forward while the outer fan reclines
                    // along the nape. Leave a shorter train on a low neck.
                    float sweep=(outer?.31f+nape*(.58f+.22f*cheek):.265f+.13f*nape)*t;
                    sweep+=.095f*arch+.19f*t*Sin(2.94f*t+seed);
                    if(outer)sweep+=nape*(.11f+.136f*Cos(2*seed))*t*t;
                    if(temple)sweep=.24f*t*t-.21f*arch;
                    float turn=lean*(arch+.4f*t);
                    var skin=new Skin(head,joint,Ease(.16f,.94f,t));
                    var leaf=Mix(Mix(dark,green,Ease(.0f,.58f,t)),fresh,.61f*t*t);
                    int row=mesh.Count;
                    for(int i=0;i<sides;i++)
                    {
                        bool front=i<=cuts;
                        int j=front?cuts-i:i-cuts-1;
                        float x=2f*j/cuts-1;
                        float edge=Abs(x);
                        float fold=pleat*PI*x+.28f*Sin(5*t+seed)*x;
                        float notch=Exp(-70*x*x);
                        float lip=.026f*Cos(fold)+.008f*Cos(2*fold+seed);
                        float end=t+fan*(tip*(lip-.098f*notch)-t*t*(.096f+.207f*x*x)*x*x);
                        float ripple=.053f*Cos(fold)+.018f*Cos(2*fold+seed);
                        float keel=Exp(-53*x*x);
                        // A single midrib bifurcates where the blade opens.
                        // Keep the forks on the surface as it rolls and sways.
                        float fork=outer?.53f*Ease(.25f,.96f,t):0;
                        float vein=Exp(-426*Pow(edge-fork,2));
                        float cup=.318f*x*x+twist*x-.092f*keel+ripple-.033f*vein;
                        float thickness=(front?-1:1)*(.006f+.012f*arch)*(1-.67f*edge);
                        var p=root+radial*(length*end)+across*(width*x-length*turn)
                            +Vector3.forward*(length*(sweep+thickness)+width*cup);
                        // The rim turns back toward the viewer as it opens.
                        p.y-=length*(.052f+.27f*cheek)*t*t;
                        p.z-=length*tip*(.14f+.18f*cheek+.069f*Sin(seed));
                        float stria=Pow(.5f+.5f*Cos(2*fold),7);
                        float gild=.19f*keel+.54f*vein+.16f*stria+.68f*Ease(.935f,1,edge)
                            +.71f*fan*Ease(.944f,1,t);
                        var dye=Mix(leaf,rim,gild*(.47f+.53f*t));
                        float light=(front?1:.85f)*(.95f+.135f*Cos(fold)+.083f*Sin(4*t+seed));
                        mesh.Point(Hem(p),Shade(dye,light),skin,Finish.Leaf,x,front?1:-1,t);
                    }
                    if(k>0)mesh.Band(row-sides,sides);
                    if(k!=0 && k!=steps)continue;
                    // Join the two skins across the exposed scalloped edge.
                    for(int i=0;i<cuts;i++)
                    {
                        int a=row+i,b=row+sides-1-i;
                        if(k==0){mesh.Tri(a,b,a+1);mesh.Tri(a+1,b,b-1);}
                        else {mesh.Tri(a,a+1,b);mesh.Tri(a+1,b-1,b);}
                    }
                }
                DetailRange(start,Detail.Vine,seed,outer?.077f:.052f);

                // Raised ribs follow the finished fold, including the curl
                // at its tip. Sample the same stations and sway as its skin.
                void Midrib(int branch,int from,int to)
                {
                    float low=from/(float)steps,high=to/(float)steps;
                    float H(float u)=>Lerp(low,high,u);
                    Vector3 Path(float u)
                    {
                        float h=H(u),row=h*steps;
                        float col=.5f*cuts*(1-branch*.53f*Ease(.25f,.96f,h));
                        int j=(int)row,i=(int)col;
                        int v=start+j*sides+i;
                        Vector3 Along(int n)=>Vector3.Lerp(mesh.Position(n),mesh.Position(n+1),col-i);
                        return Vector3.Lerp(Along(v),Along(v+sides),row-j);
                    }
                    int first=mesh.Count;
                    mesh.Tube(Path,t=>Vector2.one*length*(branch==0?.011f:.0073f)*(1-.58f*t),
                        t=>Mix(Hex(0xc3a249),Hex(0xffedab),H(t)),
                        t=>new Skin(head,joint,Ease(.16f,.94f,H(t))),Finish.Leaf,
                        to-from,6,Vector3.forward);
                    DetailRange(first,Detail.Vine,seed,outer?.077f:.052f,low,high);
                }
                if(outer && stage>=3)
                {
                    Midrib(0,1,5);
                    Midrib(-1,5,steps-1);
                    Midrib(1,5,steps-1);
                }
                else if(temple)Midrib(0,1,steps-1);
            }

            for(int i=-pairs;i<=pairs;i++)
            {
                float angle=i*spacing;
                float seed=1.69f+i*2.4f;
                float length=extent*(1+.116f*Abs(Sin(angle))+.069f*Sin(seed));
                float breadth=Min(.62f*length,(width+length)*spacing*.73f);
                Blade(angle,seed,length,breadth,true);
            }
            if(stage>=2)
                for(int side=-1;side<=1;side+=2)
                {
                    for(int i=0;i<pairs;i++)
                    {
                        float seed=side*2.31f+i*1.89f;
                        float angle=side*(i+.5f)*spacing;
                        float length=extent*(.627f+.061f*Cos(seed));
                        Blade(angle,seed,length,.374f*length,false);
                    }
                    // The newest two leaves emerge folded at the forehead,
                    // behind the brow and ahead of the larger whorls.
                    if(stage>=3 && maturity>=3)
                        Blade(side*.386f,side*2.4f,.66f*extent,.194f*extent,false,true);
                    if(stage>=4 && maturity>=3 && arc>1.8f)
                    {
                        Blade(side*1.81f,side*3.7f,.88f*extent,.279f*extent,false);
                        if(stage==5 && maturity==5 && arc>2.12f)
                            Blade(side*2.08f,side*1.9f,.73f*extent,.221f*extent,false);
                    }
                }

            // A coiled growing tip sweeps out of the cleft between blades.
            // The handle meets the first turn tangent to the spiral so it
            // stays a single continuous stalk at all stages of unfurling.
            void Fiddlehead(float angle,float seed,float length,float curl)
            {
                int joint=JointFor(angle);
                var root=seat(angle,-.086f,.151f);
                float lean=.46f+.12f*Sin(seed);
                var axis=new Vector3(Sin(angle),Cos(angle),lean*nape);
                var guide=new Vector3(Cos(angle),-Sin(angle),0)*Sign(angle);
                var cross=Vector3.ProjectOnPlane(guide+Vector3.forward*.49f,axis).normalized;
                float radius=length*(.098f+.031f*power);
                float turns=.78f+.79f*power;
                var heart=root+axis*length+cross*(.036f*length);
                var corner=heart+cross*radius;
                var elbow=root+length*(axis*.42f-cross*.24f+Vector3.back*.073f);
                Vector3 Stem(float t)
                {
                    const float split=.56f;
                    if(t<split)return Curve(root,elbow,corner-axis*(.392f*length),corner,t/split);
                    float u=(t-split)/(1-split);
                    float a=u*2*PI*turns*curl;
                    float r=radius*(1-.923f*u);
                    return heart+r*(cross*Cos(a)+axis.normalized*Sin(a))+Vector3.back*(.036f*length*u);
                }
                int start=mesh.Count;
                mesh.Tube(Stem,t=>Vector2.one*(length*.021f*(1.76f-.82f*t)*Ease(1,.973f,t)),
                    t=>Mix(Hex(0x28733c),Hex(0xc3cf51),Ease(.32f,1,t)),
                    t=>new Skin(head,joint,Ease(.09f,.59f,t)),Finish.Leaf,72,10,Vector3.forward,
                    paint:(t,a)=>Mix(Mix(Hex(0x225635),Hex(0xadca36),t),Hex(0xffda70),
                        .57f*Pow(.5f+.5f*Cos(3*a+t*3),6)));
                DetailRange(start,Detail.Vine,seed,.068f,0,.72f);
            }
            if(stage>=3 && maturity>=2)
                for(int side=-1;side<=1;side+=2)
                {
                    float angle=Min(opening*.5f,.48f+.11f*side);
                    Fiddlehead(side*angle,side*.77f,extent*(.72f+.42f*power),1);
                    if(stage>=4 && maturity>=4)
                        Fiddlehead(side*opening*.817f,side*3.15f,extent*(1.13f+.13f*power),.90f);
                }
        }
    }
}
