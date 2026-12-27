using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The low rosette wraps the ribs. Its tender center can open into
        // a flower or harden into woody runners.
        void ShellGarden(ShellForm f)
        {
            float bloom=f.K;
            float flower=f.Path==AspectBranch.Orchard?f.P:0;
            float wood=f.Path==AspectBranch.Briar?f.P:0;
            float spike=f.Thorn, plate=f.Plate;
            float swell=Ease(.17f,1,bloom);
            float high=f.H*.87f;
            float width=f.W*(f.Crowded?.78f:1);
            float depth=f.D;
            float unit=Min(high,Min(width*1.38f,depth*1.71f));
            float lean=f.Sea?.29f:0;
            float pale=f.Sea?.72f:0;
            var root=f.Center;
            var up=Vector3.up;
            var jade=Mix(Mix(Hex(0x22853e),Hex(0x009389),pale),Hex(0x00633f),flower);
            var lime=Mix(Mix(Hex(0xc6ed46),Hex(0xa1ff9c),pale),Hex(0x7ec958),flower);
            var pine=Mix(Hex(0x074c36),Hex(0x043c42),pale);
            var heartwood=Hex(0x421631);
            var rose=Hex(0xbc1a47);
            var honey=Hex(0xffb81b);

            // Slip a second row of smaller leaves between the long ones.
            // Set their tips at different heights so the silhouette breaks
            // into clusters even when looking straight across the back.
            int pairs=4+RoundToInt(spike+2*plate);
            float unfurl=Ease(.2f,.87f,bloom);
            if(unfurl>0)
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<pairs;j++)
            {
                float u=(j+1f)/(pairs+1);
                float phase=3.82f*j+.74f*s;
                float tilt=Sin(phase);
                float outer=.79f+.08f*tilt-.12f*spike;
                var side=Vector3.left*s;
                var bud=f.At(u,.23f*s)-up*.055f*unit;
                var bend=f.At(u,.49f*s)+up*(.35f+.24f*spike)*unit;
                var elbow=f.At(u,.67f*s)+(.37f*side+up*(.29f+.14f*tilt))*unit;
                var tip=f.At(u+.045f*tilt,outer*s)+unit*(side*(.28f+.12f*tilt)+up*(.08f+.27f*spike));
                var tint=Mix(Mix(jade,lime,.26f+.16f*tilt),Hex(0x922b44),wood);
                var edge=Mix(lime,Hex(0xfa7a54),wood);
                var skin=Backbone(bud.z);
                float breadth=Min(unit*.32f,depth*1.17f/pairs)*(1-.29f*spike+.14f*plate);
                GardenBlade(bud,Vector3.Lerp(bud,bend,unfurl),Vector3.Lerp(bud,elbow,unfurl),
                    Vector3.Lerp(bud,tip,unfurl),Vector3.forward*s,breadth*unfurl,phase,
                    Mix(pine,heartwood,wood),tint,edge,spike,plate,false,_=>skin,.044f*unfurl*unit);
            }

            // Offsetting alternate leaves exposes the ribs beneath. Sharp
            // shells lengthen the spear, while plated shells stack wide fans.
            void Whorl(int row,int count,float age)
            {
                if(age<=0)return;
                bool skirt=row==0;
                for(int i=0;i<count;i++)
                {
                    float phase=(i+.393f*row+.224f)*2*PI/count;
                    float x=Cos(phase),z=Sin(phase);
                    float a=(skirt?.47f:.26f/row)*x;
                    float u=.5f+(skirt?.25f:.124f/row)*z;
                    var start=f.At(u,-a);
                    var skin=Backbone(start.z);
                    var axis=RadialBlade(phase);
                    float twist=.12f+.15f*Sin(i*4.13f+row);
                    var side=Vector3.Cross(up,axis);
                    float stagger=1+.087f*Cos(phase*3.19f+row);
                    float spread=skirt?1.24f:row==1?1.15f:row==2?.78f:.38f;
                    spread*=stagger*(1-.16f*spike+.13f*plate);
                    float rise=skirt?-.43f:row==1?.12f:row==2?.69f:1.113f;
                    rise+=(skirt?.49f:.71f)*spike-.19f*plate-.16f*wood;
                    float arch=(skirt?.21f:row==1?.58f:.73f)*high;
                    var outer=root+new Vector3(x*spread*width,high*rise*stagger,
                        depth*(z*Min(.94f,.84f*spread)+lean*(1-z*z)*.62f));
                    var p0=start-.065f*up*unit;
                    var p1=start+up*(arch+.17f*high)+axis*.09f*unit;
                    var p2=Vector3.Lerp(root,outer,.67f)+up*arch+side*(twist*unit);
                    var p3=outer+up*(.14f*high*Sin(i*1.69f))+side*(.61f*twist*unit);
                    if(!skirt)
                    {
                        // The young center stands in a furled bud. Older leaves
                        // roll outwards and down to cradle the ripening heart.
                        float roll=(1-age)*(1-Max(flower,wood));
                        p3=Vector3.Lerp(p3,root+up*high*(1+.24f*row)+axis*unit*.24f,roll);
                        p3-=up*high*(flower*(.18f+.054f*row)+wood*.24f);
                    }
                    Vector3 Grow(Vector3 target)=>Vector3.Lerp(p0,target,age);
                    float size=skirt?.446f:row==1?.51f:row==2?.394f:.28f;
                    size*=age*(1-.43f*spike+.23f*plate)*(.88f+.12f*stagger);
                    var baseColor=Mix(pine,heartwood,wood);
                    var shade=Mix(jade,lime,.11f*row+.093f*Sin(i*2.4f));
                    shade=Mix(shade,Hex(0x762947),wood*.85f);
                    var edge=Mix(lime,Hex(0xe8704b),wood);
                    GardenBlade(p0,Grow(p1),Grow(p2),Grow(p3),side,size*unit,phase+row,
                        baseColor,shade,edge,spike,plate,false,_=>skin,.071f*age*unit);
                }
            }
            Whorl(0,10+RoundToInt(4*spike+2*plate),.51f+.49f*swell);
            Whorl(1,8+RoundToInt(3*spike),Ease(.21f,.80f,bloom));
            Whorl(2,6+RoundToInt(3*spike),Ease(.46f,1,bloom)*(1-.35f*flower-.53f*wood));
            Whorl(3,4+RoundToInt(2*spike),Ease(.76f,1,bloom)*(1-Max(flower,wood)));

            if(flower>0)
            {
                int start=mesh.Count;
                Flower();
                // Keep overhanging tepals on the broad part of the carapace.
                // A tip that reaches a narrow neck would be squeezed into
                // the throat by the subsequent fit to the creature's spine.
                float front=Min(depth,Max(.12f,root.z-NeckBase));
                for(int i=start;i<mesh.Count;i++)
                {
                    var point=mesh.Position(i);
                    float z=point.z-root.z;
                    float span=z<0?front:depth;
                    float excess=Abs(z)-.64f*span;
                    if(excess<=0)continue;
                    float margin=.31f*span;
                    point.z=root.z+Sign(z)*(.64f*span+margin*excess/(margin+excess));
                    mesh.SetPosition(i,point);
                }
            }
            if(wood>0)Tangle();

            void Flower()
            {
                var anchor=Backbone(root.z);
                int parent=anchor.T<.5f?anchor.A:anchor.B;
                flowerStem=Joint("Flower stem",root,parent,waveRoot:true);
                float open=Ease(.22f,1,flower);
                float scale=.31f+.69f*flower;
                float size=unit*scale;
                var core=root+up*(high*(.30f+.34f*flower+.29f*spike+.064f*plate));
                Skin Stem(float t)=>t<.36f?new Skin(anchor.A,anchor.B,Lerp(anchor.T,parent==anchor.A?0:1,t/.36f)):
                    new Skin(parent,flowerStem,Ease(.36f,.88f,t));
                int first=mesh.Count;
                mesh.Tube(t=>Vector3.Lerp(root-up*unit*.13f,core,t),
                    t=>Vector2.one*size*(.19f+.13f*t*t+.019f*Sin(9*t)),
                    t=>Mix(pine,jade,t),Stem,Finish.Satin,16,20,Vector3.right,.047f);
                ShellMark(first);

                // The short calyx rises from the inner leaves. A slight
                // forward tilt shows the heart from the creature's eye level.
                float pitch=.33f-.17f*spike+.087f*plate-.11f*lean;
                var normal=new Vector3(0,Cos(pitch),-Sin(pitch));
                var amber=Mix(Hex(0xff5937),Hex(0xffa42d),spike);
                var cherry=Mix(rose,Hex(0x970f5d),plate);
                var pink=Mix(Hex(0xfb194f),Hex(0xff5e18),spike);
                var cream=Hex(0xffe9ac);
                const int groups=12;
                corolla=new int[groups];
                for(int j=0;j<groups;j++)corolla[j]=Joint("Petals "+j,core,flowerStem);
                int layers=1+RoundToInt(flower*(2+plate));
                for(int layer=0;layer<layers;layer++)
                {
                    float inner=layer/(float)Max(1,layers-1);
                    int count=RoundToInt(8+plate*2-spike*2-inner*2);
                    for(int i=0;i<count;i++)
                    {
                        float phase=(i+.47f*layer+.15f)*2*PI/count;
                        float x=Cos(phase),z=Sin(phase);
                        float shift=1+.061f*Cos(phase*3.24f+layer);
                        var axis=new Vector3(x*width,z*Sin(pitch)*depth,z*Cos(pitch)*depth*.86f);
                        axis+=Vector3.forward*(lean*depth*.42f*x*x);
                        var side=Vector3.Cross(normal,axis).normalized;
                        var bud=core+normal*(size*(.092f+.037f*plate)*layer)+axis*(.073f*scale);
                        float reach=Lerp(.043f,1.05f+.18f*spike-.43f*inner,open)*shift;
                        float lift=Lerp(1.36f,.009f+.47f*inner+.41f*spike+.19f*plate,open);
                        float curl=.46f*inner+.49f*spike;
                        var p1=bud+axis*(.51f*scale)+normal*(size*(.25f+.22f*inner));
                        var p2=bud+axis*(scale*(.39f+.39f*open))+
                            normal*(size*Lerp(.95f,.09f+.31f*inner+curl,open));
                        var p3=bud+axis*(scale*reach)+normal*(size*lift*shift);
                        float breadth=(.34f+.16f*open)*(1-.30f*inner-.19f*spike-.094f*plate);
                        int joint=corolla[RoundToInt(phase*groups/(2*PI))%groups];
                        Skin Petal(float t)=>new Skin(flowerStem,joint,Ease(.06f,.94f,t));
                        var center=Mix(pink,amber,.67f*inner+.19f*Sin(phase*3));
                        var rim=Mix(Hex(0xff979b),cream,.67f*inner+.33f*spike);
                        GardenBlade(bud,p1,p2,p3,side,breadth*size,phase+layer,
                            cherry,center,rim,spike,plate,true,Petal,.038f*size);
                    }
                }
                if(flower<.4f)return;

                // A cushion of gold carries a spiral of bent filaments of
                // unequal lengths. The pollen is attached to the same stalk.
                first=mesh.Count;
                var cushion=core+normal*size*(.28f+.13f*plate);
                mesh.Oval(cushion,new Vector3(.306f,.24f,.30f)*size,honey,flowerStem,
                    Finish.Petal,Quaternion.Euler(-pitch*Rad2Deg,0,0),23,14,Hex(0xad2838));
                ShellMark(first,0,0,.23f);
                int anthers=8+RoundToInt(21*open);
                for(int i=0;i<anthers;i++)
                {
                    float u=Sqrt((i+.5f)/anthers);
                    float phase=i*2.399963f;
                    var ray=RadialBlade(phase);
                    var start=cushion+size*.193f*u*ray;
                    var tip=start+size*(.138f*u*ray+normal*(.46f+.14f*Cos(i*4.89f)+.23f*spike-.13f*u));
                    first=mesh.Count;
                    mesh.Stem(start,Vector3.Lerp(start,tip,.53f)-ray*(.057f*size),tip,
                        .022f*size,.012f*size,honey,cream,flowerStem,Finish.Petal,8,6);
                    mesh.Oval(tip,new Vector3(.042f,.059f,.042f)*size,cream,flowerStem,
                        Finish.Petal,Quaternion.LookRotation(ray,normal),8,5,honey);
                    ShellMark(first,phase,0,.51f);
                }
            }

            void Tangle()
            {
                int count=RoundToInt(5+4*spike+3*plate);
                float mature=Ease(.14f,1,wood);
                float size=unit*(.46f+.54f*mature);
                var bark=Hex(0x703123);
                var sap=Hex(0xc75437);
                var ivory=Hex(0xffb97b);

                // Shoots lift out of the outer rosette. On a dome they
                // spiral around a hollow heart. Thorn shoots retain long
                // hooked spears. Scutes pull each pair into a transverse rib.
                for(int i=0;i<count;i++)
                {
                    int side=i%2==0?1:-1;
                    float v=(i/2+.64f)/Ceil(count*.5f);
                    float phase=2*PI*(i+.314f)/count;
                    float offset=Cos(phase),along=Sin(phase);
                    var outward=RadialBlade(phase);
                    var start=f.At(.5f+.33f*along,-.716f*offset);
                    var socket=f.At(.165f+.664f*v,.77f*side);
                    var foot=Vector3.Lerp(start,socket,plate)-up*.067f*unit;
                    var inward=Vector3.Lerp(outward,Vector3.left*side,plate);
                    float lift=high*(1.34f-.22f*spike+.178f*Sin(i*2.816f));
                    Vector3 Runner(float t)
                    {
                        float arch=Sin(t*PI);
                        float tilt=phase+t*(1.98f+.63f*lean);
                        float curl=.83f-.46f*t+.27f*Sin(t*PI*2);
                        var helix=new Vector3(width*Cos(tilt)*curl,lift*(1.26f+.25f*arch),
                            depth*(Sin(tilt)*curl+lean*.48f));
                        var lance=new Vector3(width*offset*(1+.38f*arch-.76f*t*t),
                            1.93f*lift-.23f*high*Ease(.83f,1,t),
                            depth*(along*.74f+.18f*t));
                        var span=new Vector3(side*width*(.24f-.37f*arch),
                            lift*(.72f+.95f*Sin(PI*t)),depth*(1.42f*v-.71f+.26f*arch));
                        var target=root+Vector3.Lerp(Vector3.Lerp(helix,lance,spike),span,plate);
                        target+=up*high*.34f*(1-t);
                        var p=Vector3.Lerp(foot,target,t);
                        p+=inward*size*(.049f*Sin(t*11+phase)*arch);
                        return Vector3.Lerp(foot,p,.19f+.81f*wood);
                    }
                    float Thick(float t)=>size*(.197f+.056f*plate+.059f*spike)*Pow(1-t,.65f)*(1+.087f*Sin(29*t));
                    int first=mesh.Count;
                    mesh.Tube(Runner,t=>new Vector2(1,.87f)*Thick(t),
                        t=>Mix(heartwood,sap,t),t=>Backbone(Runner(t).z),
                        Finish.Leaf,34,12,Vector3.right,.169f,
                        (t,a)=>Mix(Mix(heartwood,bark,.51f+.31f*Cos(3*a-13*t)),sap,
                            .23f*Ease(.03f,.92f,Sin(6*a-12*t))+.73f*t*t*t));
                    ShellMark(first,phase,.018f*size);

                    // The growth line of the stem determines where the hooked
                    // thorns emerge. The flare at each base merges into bark.
                    int hooks=2+RoundToInt((5+spike)*wood);
                    for(int j=0;j<hooks;j++)
                    {
                        float t=.21f+.688f*j/(hooks-1);
                        var basePoint=Runner(t);
                        var tangent=(Runner(t+.025f)-Runner(t-.025f)).normalized;
                        var turn=Vector3.Cross(tangent,inward).normalized;
                        var ray=(inward+.72f*(j%2==0?turn:-turn)+up*(.70f*plate)).normalized;
                        float reach=size*(.54f+.28f*spike)*(.83f+.22f*Cos(11*t+phase));
                        var elbow=basePoint+reach*(.61f*ray+.13f*tangent);
                        var point=basePoint+reach*(.85f*ray-.42f*tangent);
                        float h=Thick(t)*(1+.26f*t);
                        var skin=Backbone(basePoint.z);
                        first=mesh.Count;
                        mesh.Tube(r=>Curve(basePoint,elbow,point,r),
                            r=>new Vector2(1,.71f)*h*1.25f*Pow(1-r,1.53f),
                            r=>Mix(Mix(bark,rose,Ease(.09f,.45f,r)),ivory,Ease(.52f,.94f,r)),
                            _=>skin,Finish.Enamel,10,8,tangent,.072f);
                        ShellMark(first,phase,0,.06f);
                    }

                    if(wood<.6f || i%2==0)continue;
                    // Rose hips ripen by the older nodes inside the thorn cage.
                    float node=.65f+.14f*Sin(phase*3);
                    var from=Runner(node);
                    var joint=Backbone(from.z);
                    first=mesh.Count;
                    var fruit=from+size*.14f*inward;
                    mesh.Stem(from,from+up*size*.092f,fruit,.062f*size,.039f*size,
                        bark,rose,joint,Finish.Leaf,6,7);
                    mesh.Oval(fruit,new Vector3(.091f,.14f,.091f)*size,Hex(0xff6852),joint,
                        Finish.Enamel,Quaternion.Euler(0,0,side*17),12,8,rose);
                    ShellMark(first,phase,0,.14f);
                }
            }
        }

        // An elliptical section closes each blade on both faces. The petal
        // broadens and folds at the lip, the leaf pinches into a pointed tip.
        // Variable relief runs right to the silhouette on both outer edges.
        void GardenBlade(Vector3 root,Vector3 bend,Vector3 elbow,Vector3 end,
            Vector3 across,float w,float seed,Color baseColor,Color body,Color rim,
            float spike,float plate,bool petal,Func<float,Skin> skin,float sway)
        {
            int first=mesh.Count;
            const int rings=20,sides=20;
            float twist=(petal?.20f:.32f)*Sin(seed*3.57f);
            float ridge=petal?.131f:.163f;
            var side=across;
            for(int k=0;k<=rings;k++)
            {
                float t=k/(float)rings;
                float arch=Max(0,Sin(PI*t));
                var center=Curve(root,bend,elbow,end,t);
                var tangent=Curve(bend-root,elbow-bend,end-elbow,t).normalized;
                side=Vector3.ProjectOnPlane(side,tangent).normalized;
                var face=Vector3.Cross(tangent,side).normalized;
                float flute=Sin(seed+6*t);
                float width=petal
                    ? Pow(arch,.53f+.39f*spike-.14f*plate)*(.54f+.99f*t)
                    : Pow(arch,.69f+.30f*spike-.32f*plate)*(1.23f-.46f*t+plate*(1.42f*t-.53f));
                float ribbed=.45f+.55f*Cos(PI*k*.5f);
                float rimCurl=(petal?.41f:-.33f)+plate*.16f;
                float pleat=petal?.04f:.093f+plate*.043f;
                var color=Mix(baseColor,body,Ease(.04f,.62f,t));
                int row=mesh.Count;
                var weight=skin(t);
                for(int j=0;j<sides;j++)
                {
                    float a=j*PI*2/sides,x=Cos(a),y=Sin(a);
                    float v=Abs(x);
                    float mid=Pow(1-v,9);
                    float lip=Ease(.82f,1,v);
                    float vein=Cos((8+3*plate)*v-2*t+seed*.39f);
                    float point=petal?.095f:spike*.18f;
                    float edge=lip*point*ribbed;
                    float roll=x*(twist*t+.098f*flute);
                    float fold=rimCurl*x*x+pleat*vein+ridge*mid+roll;
                    float thickness=(petal?.088f:.113f)*y;
                    float notch=(petal?.11f:.48f)*plate*mid*Ease(.55f,.94f,t);
                    var delta=side*x*(1+edge)+face*(fold+thickness)-tangent*(.19f*x*x+notch+edge);
                    var p=center+delta*(w*Max(.0005f,width));
                    float veins=petal?.12f*vein+.27f*mid:.18f*vein+.39f*mid;
                    // A raised vein on each side of the midrib forks
                    // toward the margin. The fluted petal keeps a soft blush.
                    float line=.5f+.5f*Cos(30*t-6*v+2*v*v);
                    float fork=Pow(line,4)*arch*(1-mid)*(1-lip);
                    p+=face*(w*width*.048f*fork*(petal?.28f:1));
                    float gloss=.59f*lip+.62f*Ease(.58f,1,t)+veins+fork*(petal?.068f:.38f);
                    Color tint=Mix(color,rim,gloss);
                    tint=Shade(tint,.98f+.109f*y+.059f*x+.05f*vein);
                    // A broad ear sweeps across the forward leaves. Turn
                    // their outer margins back before the neck narrows.
                    if(Has(Trait.FanEars) && p.z<.31f)
                        p.z=.31f-.22f*(1-Exp((p.z-.31f)/.22f));
                    mesh.Point(p,tint,weight,Finish.Petal,x,y,t);
                }
                if(k>0)mesh.Band(row-sides,sides);
                if(k==0 || k==rings)mesh.Pole(row,sides,k==0?-tangent:tangent);
            }
            ShellMark(first,seed,sway,petal?.36f:.052f);
        }
    }
}
