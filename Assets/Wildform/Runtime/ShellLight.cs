using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Nacre grows by curling the old edge back over itself. The solar
        // armor instead pushes that edge outward into a succession of keels.
        void ShellLight(ShellForm f)
        {
            bool moon=f.Family==Aspect.Moon;
            float k=f.K, p=f.P;
            float thorn=f.Thorn, plate=f.Plate;
            float breadth=f.W, height=f.H;
            float depth=Min(f.D,height*(f.Sea?1.9f:1.41f));
            float scale=Min(height,Min(1.44f*breadth,1.65f*depth));
            float room=f.Crowded?.61f:1;
            float growth=Ease(0,1,k);
            float change=Ease(0,1,p);
            float old=1-change;
            float marine=f.Sea?1:0;
            float gild=Sqrt(old)*(.12f+.88f*k);
            var dark=Hex(moon?0x291962:0x54193a);
            var enamel=Hex(moon?0x8884e4:0xe36912);
            var nacre=Hex(moon?0x8eeaff:0xffce36);
            var shine=Hex(moon?0xe9fffe:0xffffbe);
            float Rise(float u)=>Pow(Max(0,Sin(PI*u)),.68f);

            // A transported bevel keeps its inlaid border all the way around
            // a volute, including where the terminal hook turns underneath.
            void Carve(Func<float,Vector3> spine,Vector3 across,Func<float,Vector2> shape,
                Func<float,float,float,Color> color,float phase,float motion,float light,
                float twist=0,float fold=0,int rings=28,int sides=16,bool fitted=false)
            {
                int first=mesh.Count;
                var axis=across;
                var origin=spine(0);
                for(int i=0;i<=rings;i++)
                {
                    float t=(float)i/rings;
                    var at=spine(t);
                    var tangent=(spine(Min(1,t+.003f))-spine(Max(0,t-.003f))).normalized;
                    if(tangent.sqrMagnitude<.01f)tangent=Vector3.up;
                    axis=Vector3.ProjectOnPlane(axis,tangent).normalized;
                    if(axis.sqrMagnitude<.01f)
                        axis=Vector3.Cross(tangent,Abs(tangent.y)>.86f?Vector3.right:Vector3.up).normalized;
                    var xAxis=Quaternion.AngleAxis(t*twist,tangent)*axis;
                    var yAxis=Vector3.Cross(tangent,xAxis);
                    var size=shape(t);
                    // Join the pole below the beveled seam. The exposed
                    // ring above it can then open to its full thickness.
                    if(!fitted)
                    {
                        float baseRing=Ease(0,.056f,t);
                        at.y-=Min(.09f,height*.13f)*(1-baseRing);
                        size*=baseRing;
                    }
                    int start=mesh.Count;
                    var weight=Backbone(fitted?at.z:Lerp(origin.z,at.z,.52f-.44f*t));
                    for(int j=0;j<sides;j++)
                    {
                        float phi=2*PI*j/sides;
                        float x=Cos(phi), y=Sin(phi);
                        float face=Lerp(y,Sign(y)*(1-Abs(x)),Abs(fold));
                        float ridge=face*Max(.0002f,size.y)+fold*.22f*x*x*size.x;
                        var point=at+xAxis*(x*Max(.0002f,size.x))+yAxis*ridge;
                        mesh.Point(point,color(t,x,y),weight,Finish.Enamel,x,y,t);
                    }
                    if(i>0)mesh.Band(start-sides,sides);
                    if(i==0 || i==rings)mesh.Pole(start,sides,i==0?-tangent:tangent);
                }
                ShellMark(first,phase,motion,light);
            }

            Color Lacquer(float t,float x,float y)
            {
                float seam=Pow(1-Abs(x),9);
                float edge=Ease(.78f,.99f,Abs(x));
                float inlay=Max(seam,edge);
                var body=Mix(dark,enamel,Clamp01(t*1.36f+.13f*y));
                body=Mix(body,nacre,.46f*t+.44f*inlay);
                return Mix(body,shine,.68f*inlay*Ease(0,.32f,t)+.6f*Ease(.78f,1,t));
            }

            // Retreat the old ridge into the vault as its edge unfolds
            // into sails, hooks or quills.
            if(old>0)
            {
                if(moon)Volutes();
                else SolarVault();
            }
            if(moon || p>0)Mantle();
            if(p==0)return;
            switch(f.Path)
            {
                case AspectBranch.Aurora: Drapes();break;
                case AspectBranch.Eclipse: Grasp();break;
                case AspectBranch.Daybreak: Sunrise();break;
                case AspectBranch.Starfall: Comets();break;
            }

            // The folds run all the way from an upper socket down to the
            // marginal plates. Their curled flanks brace the heavier whorls.
            void Mantle()
            {
                float age=k*(1-.75f*(f.Path==AspectBranch.Aurora?p:0));
                int count=2+RoundToInt((2+2*plate)*growth);
                for(int row=0;row<count;row++)
                {
                    float u=(row+.5f)/count;
                    float phase=5.8f*u;
                    float edge=age*(.71f+.29f*Rise(u));
                    bool shadow=f.Path==AspectBranch.Eclipse;
                    Vector3 Seam(float station)
                    {
                        float t=Abs(2*station-1), side=Sign(2*station-1);
                        float bulge=Rise(t);
                        float z=u+(.19f*bulge-.23f*t)/count;
                        float h=moon?(.17f+.16f*old)*(1-t):.093f*(1-t);
                        return f.At(z,side*t*.94f)+new Vector3(
                            -side*breadth*bulge*.091f,height*h,depth*bulge*.084f)*edge;
                    }
                    Vector2 Arc(float station)
                    {
                        float t=Abs(2*station-1);
                        float roll=Pow(1-t,.74f);
                        return new Vector2(f.D/count*1.26f,scale*(moon?.36f+.25f*old:.229f))*
                            (edge*roll*(.72f+.32f*Sin(PI*t)));
                    }
                    Color Inlay(float station,float a,float b)
                    {
                        float t=Abs(2*station-1);
                        float edgeLine=Ease(.75f,1,Abs(a));
                        float gleam=Pow(1-Abs(a),8);
                        var baseTone=Mix(dark,enamel,.54f-.41f*t);
                        if(shadow)baseTone=Mix(baseTone,Hex(0x1e073d),p);
                        var light=shadow?Mix(nacre,Hex(0xbd5cff),p):nacre;
                        float ripple=.5f+.5f*Cos(14*a+phase+5*t);
                        return Mix(baseTone,light,.69f*edgeLine+.72f*gleam+.18f*t*t+.18f*ripple);
                    }
                    Carve(Seam,Vector3.forward,Arc,Inlay,phase,.008f*edge,
                        shadow?.08f:.21f,fold:.49f,rings:44,fitted:true);
                }
            }

            void Volutes()
            {
                // Plain shells roll into a single large whorl. The plated
                // scroll is split across overlapping scalloped lips. Thorns
                // curl in mirrored pairs that rise clear of the older spines.
                int folds=1+RoundToInt(plate*(1+2*growth));
                float width=breadth*(.57f+.19f*plate-.29f*thorn);
                float yaw=marine*.27f;
                int pairs=1+RoundToInt(2*growth+thorn);
                for(int index=0;index<folds+2*pairs;index++)
                {
                    bool middle=index<folds;
                    float s=middle?0:((index-folds)%2==0?-1:1);
                    float u=middle?(index+.5f)/folds:((index-folds)/2+1f)/(pairs+1);
                    float rise=.54f+.46f*Rise(u);
                    float power=middle?1-.23f*plate-.46f*thorn:.64f+.26f*thorn;
                    float size=rise*power*gild;
                    float a=s*(.43f+.117f*Sin(PI*u));
                    var root=f.At(u,a);
                    float curl=(middle?6.45f:4.08f)+thorn*.7f-plate*1.68f;
                    float turn=Lerp(1.27f,curl,growth);
                    float phase=u*5.7f+s*.52f;
                    Vector3 Whorl(float t)
                    {
                        float w=turn*t;
                        float radius=1-(.13f+.71f*growth)*t;
                        float coil=Sin(w)*radius;
                        float y=(1-Cos(w)*radius)*(.686f-.077f*marine)+.21f*t;
                        float sweep=middle?coil*(.66f-.42f*plate)+yaw*t:
                            t*(.23f+.46f*marine)+.093f*coil;
                        float x=-s*room*(.24f*t+(.62f+.24f*thorn)*coil);
                        return root+size*new Vector3(x*breadth,y*height,sweep*depth);
                    }
                    Vector2 Cross(float t)
                    {
                        float ridge=1+.074f*Sin(16*PI*t+phase)*growth;
                        float section=Pow(1-t,.51f+.28f*thorn);
                        float w=middle?width*(.71f+.26f*Rise(t)):depth*.34f;
                        return new Vector2(w*ridge,scale*(.264f-.082f*plate)*ridge)*
                            (size*section*(.31f+.69f*Ease(0,.1f,t)));
                    }
                    Color Abalone(float t,float x,float y)
                    {
                        float stria=Cos(47*t-2*x*x+phase);
                        var coat=Lacquer(t,x,y);
                        float lip=Ease(.67f,1,Abs(x));
                        coat=Mix(coat,Hex(0xf3acce),lip*(.45f+.32f*stria));
                        return Mix(coat,shine,.24f*Ease(.53f,.98f,stria));
                    }
                    Carve(Whorl,middle?Vector3.right:Vector3.forward,Cross,Abalone,phase,
                        .031f*size,.26f,twist:middle?0:38*s,fold:.17f,
                        rings:middle?72:44,sides:middle?24:16);
                }
            }

            void SolarVault()
            {
                // Sequential, hammer-formed ogees. Their centerline carries
                // the high keel, with gaps under the outer lance tips.
                int rows=2+RoundToInt(growth*(2.2f+3*plate+1.82f*thorn));
                float step=1f/rows;
                float keel=gild*(1-plate)*(1-thorn);
                if(keel>0)
                {
                    // The plain dome retains a single high, swept keel
                    // where the oldest pair of embossed ribs meet.
                    Vector3 Cusp(float t)
                    {
                        var foot=f.At(.19f+.72f*t,0);
                        float scallop=.098f*Cos(4*PI*t);
                        return foot+keel*Rise(t)*new Vector3(0,
                            height*(.34f+growth*(.16f+.77f*t+scallop)),
                            depth*(.064f+.35f*t+.27f*marine));
                    }
                    Carve(Cusp,Vector3.right,
                        t=>new Vector2(.274f*breadth,.492f*scale)*(keel*Rise(t)),
                        (t,x,y)=>Lacquer(.36f+.38f*t,x,y),.82f,.017f*keel,.3f,
                        fold:.82f,rings:42,sides:20,fitted:true);
                }
                for(int row=0;row<rows;row++)
                {
                    float u=(row+.5f)*step;
                    float crest=(.42f+.58f*Rise(u))*gild;
                    float span=.54f+.36f*k;
                    float sweep=(.11f+.17f*marine)*k;
                    float rise=(.34f+.04f*plate-.12f*thorn)*crest*(.36f+.64f*growth);
                    // The plated vault has raised brows at the shoulders
                    // and a low channel running the length of the shell.
                    float Shoulder(float x)=>Pow(Max(0,1-x*x),1.6f)*
                        Lerp(1-.25f*growth*Sin(PI*Abs(x)*1.18f),
                            .34f+1.54f*Pow(Sin(PI*Abs(x)),3),plate*growth);
                    float phase=u*7.8f;
                    Vector3 Rail(float t)
                    {
                        float x=2*t-1;
                        float z=u+step*.38f*(.4f-Abs(x));
                        var foot=f.At(z,span*x);
                        float h=Shoulder(x);
                        return foot+new Vector3(0,height*rise*h,depth*sweep*crest*h);
                    }
                    Vector2 Ridge(float t)
                    {
                        float x=Abs(2*t-1);
                        float section=Pow(Clamp01(1-x*x),.44f);
                        return new Vector2(f.D*step*1.34f*(.79f+.29f*x),
                            Min(height,scale*1.4f)*(.136f+.38f*Shoulder(x)))*(section*gild);
                    }
                    Color Hammered(float t,float x,float y)
                    {
                        float hot=Pow(.5f+.5f*Cos(PI*12*t),4);
                        var metal=Lacquer(.23f+.47f*Rise(t)+.07f*y,x,y);
                        metal=Mix(metal,dark,.68f*Ease(.1f,.48f,Abs(x))*(1-Ease(.54f,.84f,Abs(x))));
                        return Mix(metal,shine,.34f*hot);
                    }
                    Carve(Rail,Vector3.forward,Ridge,Hammered,phase,
                        .013f*gild,.21f,fold:.73f,rings:38,sides:20,fitted:true);
                    for(int side=-1;side<=1;side+=2)
                    {
                        float at=.5f+side*(.17f+.079f*thorn);
                        var origin=Rail(at);
                        float size=crest*(.47f+1.1f*thorn-.27f*plate)*(.17f+.83f*growth);
                        var end=origin+size*new Vector3(-side*breadth*(.2f+.25f*thorn),
                            height*(.49f+.19f*thorn),depth*(.26f+.3f*marine));
                        var bend=origin+size*new Vector3(-side*breadth*.08f,height*.59f*growth,depth*.044f);
                        Carve(t=>Curve(origin,bend,end,t),Vector3.right,
                            t=>new Vector2(.196f,.136f)*(size*scale*(1-t*t)),Lacquer,
                            phase+side,.016f*size,.48f,fold:.84f,rings:18,sides:12);
                    }
                }
            }

            void Drapes()
            {
                // The bright seam stays in the vault. Only the vertical film
                // above it is translucent. Its fluting follows the breath of
                // the arch, so a wave of light travels all the way to the hem.
                int rows=plate>0?2+RoundToInt(plate*3):thorn>0?4:3;
                float high=(.24f+.76f*change)*p;
                for(int row=0;row<rows;row++)
                {
                    float lane=2f*row/(rows-1)-1;
                    float phase=1.86f*lane;
                    bool transverse=plate>0;
                    float size=high*(1-.43f*Abs(lane)+.17f*thorn);
                    float Span(float u)=>Pow(Clamp01(Sin(PI*u)),.58f);
                    Vector3 Pleat(float u,float t)
                    {
                        float traverse=.5f+.408f*lane;
                        float x=(2*u-1)*.89f;
                        float ripple=Sin(12*u+phase);
                        var foot=transverse?f.At(traverse+.045f*ripple,x):
                            f.At(.076f+.848f*u,lane*.56f+.084f*ripple);
                        float swell=Span(u);
                        float drift=Sin(6.9f*u+1.84f*t+phase);
                        float ruffle=Cos((25+7*thorn)*u-2.3f*t+phase);
                        float wing=transverse?x*.17f:lane*.36f;
                        float dx=wing+change*(.238f*drift+.053f*ruffle);
                        float peak=.73f+.21f*Sin(10.7f*u+phase)+change*.072f*ruffle;
                        if(thorn>0)peak+=thorn*change*.69f*Pow(.5f+.5f*Cos(24*u+phase),2.8f);
                        float flow=.31f+.43f*marine+.136f*Sin(8*u-1.46f*t);
                        if(transverse)flow*=.47f;
                        float dy=peak*(transverse?1.27f:1.58f)+.12f*Sin(PI*t);
                        return foot+swell*(t*size*new Vector3(-breadth*dx,height*dy,depth*flow)
                            +Vector3.up*(scale*(.09f*p-.13f*(1-t))));
                    }
                    Color Hue(float u,float t)
                    {
                        var indigo=Hex(0x715bb6);
                        var ice=Hex(0x9ce5f2);
                        var orchid=Hex(0xffc9ef);
                        var mint=Hex(0x86ebce);
                        float ribbons=.5f+.5f*Cos(27*u-4.77f*t+phase);
                        var shade=Mix(indigo,Mix(ice,mint,ribbons),Ease(0,.7f,t));
                        return Mix(shade,orchid,Ease(.51f,1,t)*(.46f+.54f*ribbons));
                    }
                    // Both faces need their own normals as the curtain folds
                    // over itself. The player culls back faces even on film.
                    int start=mesh.Count;
                    const int columns=59,levels=13;
                    var feet=new Skin[columns+1];
                    for(int i=0;i<=columns;i++)feet[i]=Backbone(Pleat((float)i/columns,0).z);
                    for(int face=0;face<2;face++)
                    for(int j=0;j<=levels;j++)
                    {
                        float t=(float)j/levels;
                        int strip=mesh.Count;
                        for(int i=0;i<=columns;i++)
                        {
                            float u=(float)i/columns;
                            var at=Pleat(u,t);
                            mesh.Point(at,Hue(u,t),feet[i],Finish.Iridescent,2*u-1,1,t);
                        }
                        if(j>0)mesh.Band(strip-columns-1,columns+1,face==1,false);
                    }
                    ShellMark(start,phase,size*.13f,.59f,true);
                    // Light wells up from the rim in combs. Between the
                    // tines the upper hem is completely free to flutter.
                    int ribs=thorn>0?7:transverse?5:8;
                    for(int i=0;i<ribs;i++)
                    {
                        float u=(i+.54f)/ribs;
                        float reach=thorn>0?1.02f:.56f+.19f*Cos(35*u);
                        int first=mesh.Count;
                        var root=Backbone(Pleat(u,0).z);
                        mesh.Tube(t=>Pleat(u,t*reach),
                            t=>new Vector2(.069f,.041f)*(scale*p*(1-t*t)),
                            t=>Hue(u,t),_=>root,Finish.Enamel,16,8);
                        ShellMark(first,phase,.13f*size*reach,.62f);
                    }
                    Carve(u=>Pleat(u,0)+Vector3.up*(.094f*scale*p),
                        transverse?Vector3.forward:Vector3.right,
                        u=>new Vector2(.147f,.126f)*(scale*p*Span(u)),
                        (u,x,y)=>Hue(u,.1f+.39f*Abs(x)),phase,.009f*p,.43f,rings:36,fitted:true);
                }
            }

            void Grasp()
            {
                // Violet ridgelines tighten into coils. A plated shell pivots
                // them forward like a closing hand. The thorns bend in over
                // the spine, while a plain mantle spills down the flanks.
                float size=p*(.66f+.34f*change);
                int rows=3+RoundToInt(change*(2+2*thorn+plate));
                for(int i=0;i<rows;i++)
                for(int side=-1;side<=1;side+=2)
                {
                    float u=(i+1f)/(rows+1);
                    float phase=6.18f*u+.69f*side;
                    float arch=.64f+.38f*Rise(u);
                    float grip=.87f+.15f*Sin(phase*3);
                    float at=Lerp(.098f,.67f,thorn)+.34f*plate;
                    var root=f.At(u,at*side);
                    Vector3 Hook(float t)
                    {
                        float cap=Sin(PI*t);
                        float coil=change*Ease(.52f,.96f,t);
                        float curl=Sin(PI*coil);
                        float reach=(t*.9f+cap*.41f-.37f*coil+.07f*curl)*grip;
                        float z=.19f*cap+.18f*Sin(2*PI*t+phase)*t+.17f*coil;
                        float y=.78f*cap-.19f*t+.21f*coil-.31f*curl;
                        float dx=room*(reach+.21f*cap);
                        // Pointed canopies have a central well of negative
                        // space. Leave the two inward cusps slightly offset.
                        dx=Lerp(dx,.29f*cap-.59f*t-.16f*curl+.27f*coil,thorn);
                        y=Lerp(y,1.01f*cap+.76f*t-.43f*coil+.071f*curl,thorn);
                        dx=Lerp(dx,-.34f*t-.28f*cap+.24f*coil,plate);
                        z=Lerp(z,.38f*t+.35f*cap-.24f*coil+.07f*curl,plate);
                        y=Lerp(y,.77f*t+.68f*cap-.39f*curl,plate);
                        y+=.16f*Sin(phase+t*7.2f)*t;
                        z+=marine*.32f*t;
                        return root+size*arch*new Vector3(-side*dx*breadth,
                            y*height,z*depth);
                    }
                    Color Ink(float t,float x,float y)
                    {
                        var hue=Mix(Hex(0x050216),Hex(0x251047),.5f+.4f*y);
                        float edge=Max(Ease(.79f,.998f,Abs(x)),Pow(1-Abs(x),12));
                        float gleam=.29f+.6f*Pow(.5f+.5f*Sin(17*t+phase),3);
                        hue=Mix(hue,Hex(0x7013bd),edge);
                        return Mix(hue,Hex(0xe992ff),edge*gleam+.62f*Ease(.84f,1,t));
                    }
                    Vector2 Tendril(float t)
                    {
                        float taper=Pow(1-t,.87f);
                        float muscular=1+.215f*Sin(3*PI*t)+change*.14f*Sin(10*PI*t+phase);
                        float w=scale*size*taper*muscular;
                        return new Vector2(.218f+.09f*plate,.18f-.045f*plate)*w;
                    }
                    Carve(Hook,plate>0?Vector3.right:Vector3.forward,Tendril,Ink,phase,
                        .149f*size,.178f,twist:side*103*change,fold:.36f,rings:36);
                }
            }

            void Sunrise()
            {
                // The face of each folded plate unfolds toward the light.
                // Gestures repeat across a single fan, a pair of lance racks
                // or a series of smaller, increasingly high louvers.
                float opening=.29f+.71f*change;
                float life=p*(.64f+.36f*change);
                int rows=2+RoundToInt(2*plate);
                for(int row=0;row<rows;row++)
                {
                    float q=row/(rows-1f);
                    float u=plate>0?.18f+.6f*q:.42f+.24f*q;
                    float tier=plate>0?.53f+.64f*q:row==0?1:.64f;
                    int pairs=2+RoundToInt(p*(3-1.89f*plate-.49f*thorn));
                    for(int i=-pairs;i<=pairs;i++)
                    {
                        float x=i/(float)pairs;
                        float phase=x*1.6f+3.6f*q;
                        float along=Abs(x);
                        float span=.52f+.26f*plate+.14f*thorn;
                        var socket=f.At(u+.085f*x*x,-x*span);
                        float shape=1-.24f*x*x+.045f*Cos(PI*i);
                        float size=life*tier*shape;
                        float fan=Lerp(1,.36f+1.23f*along,plate*opening);
                        float high=(1.51f+.27f*thorn)*size*fan;
                        float toward=.42f+.49f*marine+.19f*plate;
                        float spread=opening*(1.06f+.13f*plate)*room;
                        float flare=Cos(2.73f*along);
                        Vector3 Petal(float t)
                        {
                            float bend=Sin(PI*t);
                            float reach=t*x*spread*(1.03f+(.31f*plate-.33f)*bend);
                            float y=(1-.11f*Abs(x))*t+.082f*bend;
                            float z=t*(toward+.12f*flare)+(.21f*q-.26f)*bend;
                            return socket+new Vector3(reach*breadth*size,y*height*high,z*depth*size);
                        }
                        Vector2 Fold(float t)
                        {
                            float hem=Pow(Max(0,1-t*t*t),.45f+.63f*thorn+.35f*(1-change));
                            float keel=Pow(Max(0,Sin(PI*t)),.58f);
                            float blade=hem*(.51f+.86f*t)*(1-.16f*thorn);
                            return new Vector2(breadth*(1.08f-.38f*thorn)*blade/pairs,
                                scale*(.057f+.092f*keel)*hem)*(life*(.77f+.23f*tier));
                        }
                        Color Dawn(float t,float a,float b)
                        {
                            float edge=.84f*Ease(.54f,.99f,Abs(a));
                            float vein=Pow(1-Abs(a),9);
                            var c=Mix(Hex(0x6f234e),Hex(0xf65041),Ease(0,.54f,t));
                            c=Mix(c,Hex(0xffb250),Ease(.29f,.85f,t)+.33f*edge);
                            return Mix(c,Hex(0xfff6d8),.72f*vein*t+.38f*edge+.72f*Ease(.77f,1,t));
                        }
                        Carve(Petal,Vector3.right,Fold,Dawn,phase,.061f*size,
                            .36f,-x*(21+36*thorn),-.84f,rings:26);
                    }
                }
            }

            void Comets()
            {
                // Each descending streak is drawn out of a hot bevel.
                // Shoulders hang back in amber tears, while the raised
                // spine of a marine shell feeds a longer horizontal wake.
                int pairs=2+RoundToInt((2+thorn)*change);
                float sweep=p*(.52f+.48f*change);
                int rows=2+RoundToInt(plate*2);
                for(int row=0;row<rows;row++)
                for(int i=-pairs;i<=pairs;i++)
                {
                    float band=row/(rows-1f);
                    float x=i/(float)pairs;
                    float u=.17f+.38f*band+.06f*Abs(x);
                    float phase=4.38f*band+1.6f*x;
                    float variation=1+.13f*Cos(3.45f*i+4*band);
                    float w=(1-.44f*x*x)*variation*sweep;
                    float arch=.76f+.51f*thorn-.23f*plate;
                    float drift=room*(.17f+.26f*thorn-.09f*plate);
                    var root=f.At(u,-.83f*x);
                    float trail=(1.52f+.21f*band+.31f*marine)*w;
                    float rise=height*arch*w;
                    float fall=(.25f+.42f*band+.19f*plate)*w*change;
                    Vector3 Comet(float t)
                    {
                        float swell=Sin(PI*t);
                        float dx=x*t*(drift+.24f*swell+.047f*Sin(9*t));
                        float high=swell*(1.1f-.21f*t)+.29f*t;
                        float z=t*(1-.28f*swell*change);
                        return root+new Vector3(breadth*w*dx,
                            rise*high-height*fall*t*t,depth*trail*z);
                    }
                    Vector2 Arrow(float t)
                    {
                        float plume=Pow(1-t,.51f+(.45f-.51f*plate)*change);
                        float keel=.48f+.83f*Ease(0,.33f,t);
                        float glow=change*.24f*Ease(.52f,.75f,t);
                        float r=(keel-glow)*plume*sweep;
                        return new Vector2(breadth*(.214f+.081f*plate-.072f*thorn),
                            scale*(.156f+.061f*thorn))*r;
                    }
                    Color Amber(float t,float a,float b)
                    {
                        float line=Pow(1-Abs(a),9);
                        float edge=Ease(.81f,1,Abs(a));
                        var ochre=Mix(Hex(0x321131),Hex(0xd46727),Ease(.03f,.68f,t));
                        var streak=Mix(ochre,Hex(0xffbc41),.56f*edge+.83f*line+.41f*t);
                        return Mix(streak,Hex(0xfff5cc),.8f*line*t+Ease(.63f,.96f,t));
                    }
                    Carve(Comet,Vector3.right,Arrow,Amber,phase,.053f*sweep,.61f,
                        twist:37*x,fold:.63f,rings:29);
                }
            }
        }
    }
}
