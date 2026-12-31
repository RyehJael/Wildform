using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        bool FloweringRidge=>Has(Branch.RidgeArmor) && genes.AspectOf(Trait.Plates)==Aspect.Bloom &&
            genes.AspectRank(Trait.Plates)>=3 && genes.AspectBranchOf(Trait.Plates) is AspectBranch.None or AspectBranch.Orchard;

        // The two outer files of scutes turn down the ribs as leaf blades.
        // Build the flower on the fitted spine, keeping petals independent
        // of the stretch where a long neck meets the shoulder.
        void OrchardRidge(SurfaceArt art,float ridge)
        {
            // Stage determines how far the armor has grown down the spine.
            // Bloom opens the leaves, Orchard opens the flower buds.
            int stage=genes[Trait.Plates];
            float reachBack=L(Trait.Plates);
            float grow=Ease(.4f,1,art.Strength);
            float breadth=Sqrt(genes.Scale(Modifier.BackWidth));
            float rise=genes.Scale(Modifier.BackHeight);
            float root=Slide(.127f,Modifier.BackPosition);
            float end=Slide(TailJoin()-.132f,Modifier.BackPosition);
            float span=Max(.19f,end-root)*Lerp(.34f,1,reachBack);
            bool wings=HasSlot(Slot.Sides);
            float spread=(.74f+.26f*ridge)*(.69f+.31f*grow)*Lerp(.44f,1,reachBack);
            float size=Clamp(span*.327f,.47f,1.19f)*Lerp(.61f,1,reachBack);
            int count=Clamp(RoundToInt((span-stretch+DetailSpan)/.603f)+1,3,26);
            float pitch=span/(count+.34f);
            float arc=wings?.46f:1.84f;
            for(int row=0;row<count;row++)
            {
                float u=(row+.5f)/count;
                float z=root+pitch*(row+.14f);
                float envelope=.86f+.14f*Sin(PI*u);
                int first=mesh.Count;
                for(int side=-1;side<=1;side+=2)
                {
                    float phase=4.79f*row+side*1.89f;
                    float sweep=(.96f+.31f*grow)*pitch*(1+.31f*Sin(phase));
                    float widthLeaf=Min(.395f,pitch*.68f)*breadth*envelope*(1+.21f*Sin(2.8f*phase));
                    float tilt=arc*spread*envelope*(1+.135f*Cos(phase));
                    float baseZ=z+side*.081f*pitch;
                    if(HasLegs && !wings)
                    {
                        // The lower half of a broad blade crosses more than
                        // one station. Clear its full span over the flexing
                        // shoulder and the projecting front of each thigh.
                        float a=Reshape(Surface(baseZ+.38f*sweep,0)).z;
                        float b=Reshape(Surface(baseZ+sweep,0)).z;
                        for(int i=0;i<pairCount;i++)
                        {
                            var leg=limbs[2*i+(side>0?1:0)];
                            float bulge=leg.depth>0?Lerp(leg.root.z,leg.knee.z,.46f):leg.root.z;
                            float gap=Min(Abs(Clamp(bulge,a,b)-bulge),Abs(Clamp(leg.root.z,a,b)-leg.root.z));
                            float reach=.18f+Max(leg.radius*2.34f,leg.depth*1.18f);
                            float open=Ease(.92f*reach,1.44f*reach,gap);
                            tilt=Min(tilt,Lerp(leg.hind?.633f:.97f,arc,open));
                        }
                    }
                    // Outer leaves appear at the shoulder first, then
                    // overlap in alternating pairs toward the rump.
                    if(stage>=4 || stage==3 && (row+side+1)%3!=0 || stage==2 && row==0)
                        ScuteLeaf(baseZ,side,tilt*.27f,tilt,sweep,widthLeaf,.169f*rise*spread,phase,grow);
                    // The new growth covers the previous pair's stems.
                    ScuteLeaf(baseZ+.135f*pitch,side,.014f,.64f*tilt,sweep*.87f,
                        widthLeaf*.92f,.219f*rise*spread,phase+.7f,grow);
                }
                // The width and height controls were applied to each leaf
                // individually so that broadening a blade never lifts its root.
                RecordBud(Trait.Plates,first,Reshape(Surface(z,PI*.5f)));
            }

            float orchard=art.Power;
            float maturity=(.62f+.38f*ridge)*size;
            float step=.24f+.19f*grow+.57f*orchard;
            float extension=span*step*.876f;
            float tall=rise*maturity*(.19f+.167f*grow+.638f*orchard);
            float stalk=root+span*.069f;
            float Z(float t)=>stalk+extension*t*(.58f+.42f*t);
            var basePoint=Reshape(Surface(stalk,PI*.5f));
            var endPoint=Reshape(Surface(Z(1),PI*.5f));
            Vector3 Stem(float t)
            {
                float z=Z(t);
                float curl=Sin(t*PI*(1.46f+.23f*step));
                float crown=Pow(Clamp01(Sin(PI*(t+.22f*t*(1-t)))),.76f);
                float air=tall*(.192f*t+crown*(1.01f-.13f*t));
                var p=Reshape(Surface(z,PI*.5f));
                float line=Lerp(basePoint.y,endPoint.y,Ease(0,1,t));
                p.y=line+air-.056f*(1-t);
                p.x+=(.103f+.112f*step)*curl*size;
                return p;
            }

            int stem=mesh.Count;
            float thickness=(.031f+.039f*step)*breadth*maturity;
            mesh.Tube(Stem,t=>Vector2.one*thickness*(1-.794f*t),
                t=>Mix(Hex(0x4e3525),Hex(0x90a24e),t),t=>Backbone(Z(t)),Finish.Leaf,
                64,12,Vector3.right,.039f,(t,a)=>Mix(Hex(0x613726),Hex(0xafa056),
                  .38f+.14f*t+.265f*Cos(4*a-16*t)));
            DetailRange(stem,Detail.Back,0,OrchidSway);
            RecordBud(Trait.Plates,stem,Stem(0));

            // The flowering wave runs from the shoulder to the hip. New
            // nodes arrive as cradled buds before the petals unfold.
            int nodes=Min(stage+1,2+RoundToInt(4*step));
            for(int i=0;i<nodes;i++)
            {
                float u=i/(nodes-1f);
                float t=Lerp(.197f,.971f,u);
                float side=i%2==0?1:-1;
                float seed=2.39f*i;
                float radius=(.167f+.431f*orchard)*maturity*breadth*Pow(1-.79f*u,1.23f);
                if(side<0)radius*=.75f;
                var axis=new Vector3(side,.21f+.163f*Sin(seed),-.57f+.16f*Cos(seed)).normalized;
                var node=Stem(t);
                var skin=Backbone(Z(t));
                float opened=Ease(.09f+.59f*u,.5f+.49f*u,orchard);
                float drop=.29f+.49f*(1-opened);
                var tip=node+axis*(radius*.64f)+Vector3.down*(drop*radius*.47f);
                if(side<0)tip.z+=radius*.46f;
                int first=mesh.Count;
                OrchidSprig(node,tip,axis,skin,radius,opened,orchard,seed,t);
                if(stage>=4 && i==0 && orchard>.3f)
                    OrchidCrozier(node,skin,radius,t);
                if(stage>=3 && i>0 && orchard>.3f)
                {
                    float swing=.24f*Sin(4.1f*i);
                    bool tipBud=i==nodes-1;
                    var hanging=node+new Vector3(-side*.133f,tipBud?-.026f:-.115f-.044f*Cos(seed),.086f)*maturity;
                    var axisBud=new Vector3(swing,-1,.29f+.24f*Sin(seed)).normalized;
                    OrchidSprig(node,hanging,axisBud,skin,(.337f-.254f*u)*maturity*breadth,0,orchard,seed+1,t);
                }
                RecordBud(Trait.Plates,first,node);
            }
        }

        void ScuteLeaf(float z,int side,float from,float to,float sweep,float widthLeaf,float air,float phase,float grow)
        {
            const int rings=20,sides=24;
            int first=mesh.Count;
            Color low=Hex(0x082725);
            Color high=Mix(Hex(0x457a2c),Hex(0x1e9777),grow*(.78f+.22f*Sin(phase*2.43f)));
            Color rim=Hex(0xb6c453);
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float arch=Sin(PI*t);
                float span=widthLeaf*Pow(Clamp01(arch),.73f)*(1.45f-1.04f*t);
                float station=z+sweep*t*(.78f+.22f*t);
                float arc=Lerp(from,to,t*(1.15f-.15f*t))+.119f*arch*Sin(phase);
                float clearance=air*(.35f*t+.82f*arch)-.03f*(1-t);
                float lift=clearance+.024f*grow*Sin(phase+6*t)*arch;
                int strip=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=2*PI*j/sides;
                    float x=Cos(phi),h=Sin(phi),edge=Abs(x);
                    float d=Min(rear-.036f,station-.834f*span*x);
                    float a=arc+span*x*.67f;
                    float rib=Pow(1-edge,8);
                    float relief=h*(.009f+.009f*arch)*arch+.016f*rib*arch;
                    float fold=lift+relief-air*arch*(.36f*edge+.23f*x*Sin(phase+5*t));
                    var n=new Vector3(side*Sin(a),Cos(a),0);
                    var p=Reshape(Surface(d,PI*.5f-side*a))+n*fold;
                    float gloss=.19f+.47f*arch+.21f*h+.31f*x;
                    Color c=Mix(low,high,gloss);
                    c=Mix(c,rim,Max(.28f*rib,.52f*Pow(edge,28))*(.65f+.35f*t));
                    mesh.Point(p,c,Backbone(d),Finish.Leaf,x,h,t);
                }
                if(i>0)mesh.Band(strip-sides,sides,side<0);
            }
            DetailRange(first,Detail.Back,phase,.084f*grow);
            // Follow the actual upper skin of the folded blade. The midrib
            // and secondary veins inherit both its bend and its joints.
            Vector3 OnLeaf(float t,float offset)
            {
                float row=Clamp01(t)*rings;
                int j=Min(rings-1,FloorToInt(row));
                float lane=sides*.25f+offset;
                int k=FloorToInt(lane);
                Vector3 At(int r)
                {
                    int i=first+r*sides+k;
                    return Vector3.Lerp(mesh.Position(i),mesh.Position(i+1),lane-k);
                }
                return Vector3.Lerp(At(j),At(j+1),row-j);
            }
            int mid=mesh.Count;
            mesh.Tube(t=>OnLeaf(t,0),t=>Vector2.one*(.008f+.005f*grow)*Pow(1-t,.6f),
                t=>Mix(Hex(0xf7cd69),Hex(0x9cb957),t),t=>Backbone(z+sweep*t*(.78f+.22f*t)),
                Finish.Leaf,rings,6);
            DetailRange(mid,Detail.Back,phase,.084f*grow);
            if(grow<.62f)return;
            for(int i=0;i<3;i++)
            for(int sign=-1;sign<=1;sign+=2)
            {
                float start=.19f+i*.183f;
                float U(float t)=>start+.22f*t;
                float Lane(float t)=>sign*4.68f*t*(1.29f-.29f*t);
                int vein=mesh.Count;
                mesh.Tube(t=>OnLeaf(U(t),Lane(t)),t=>Vector2.one*.0059f*(1-.9f*t),
                    t=>Mix(Hex(0xe3b757),Hex(0x79b36d),t),t=>Backbone(OnLeaf(U(t),Lane(t)).z),
                    Finish.Leaf,7,4);
                DetailRange(vein,Detail.Back,phase,.084f*grow,start,U(1));
            }
        }

        const float OrchidSway=.24f;

        // A young frond reaches under the first orchid, hooks over the
        // shoulder and winds back into its own still-furled tip.
        void OrchidCrozier(Vector3 node,Skin skin,float size,float station)
        {
            var basePoint=node+size*new Vector3(.59f,-.82f,.82f);
            Vector3 Shoot(float t)
            {
                if(t<.48f)
                    return Curve(node,node+size*new Vector3(.27f,-.74f,.1f),
                        basePoint-size*new Vector3(0,.13f,.31f),basePoint,t/.48f);
                float u=(t-.48f)/.52f;
                float a=2.93f*PI*u;
                float r=.239f*(1-.93f*u);
                return basePoint+size*new Vector3(.164f*u,.239f-r*Cos(a),r*Sin(a));
            }
            int first=mesh.Count;
            mesh.Tube(Shoot,t=>Vector2.one*size*(.047f-.035f*t),
                t=>Mix(Hex(0x62832f),Hex(0xe2d554),t),_=>skin,Finish.Leaf,38,7);
            DetailRange(first,Detail.Back,0,OrchidSway,station,station+.17f);
        }

        // Six differently proportioned tepals. Two broad, pleated wings
        // overlap the three pointed sepals and frame a curled, spotted lip.
        void OrchidSprig(Vector3 node,Vector3 tip,Vector3 axis,Skin skin,float radius,float open,float orchard,float seed,float station)
        {
            var bend=Vector3.Lerp(node,tip,.54f)+Vector3.up*(radius*.16f);
            float stem=Min(.034f,radius*.19f);
            int branch=mesh.Count;
            mesh.Tube(t=>Curve(node,bend,tip,t),t=>Vector2.one*stem*(1.16f-.32f*t),
                t=>Mix(Hex(0x67733d),Hex(0xb7aa59),t),_=>skin,Finish.Leaf,8,7);
            // A branch starts at the same bend as the supporting stalk.
            // All petals emerge at its far end and flutter independently.
            float baseBend=station+.029f;
            DetailRange(branch,Detail.Back,0,OrchidSway,station,baseBend);
            int flower=mesh.Count;
            Color shade=Mix(Hex(0x25582f),Hex(0xaa293e),orchard);
            Color peach=Mix(Hex(0xb4ce4f),Hex(0xff8661),orchard);
            Color shell=Mix(Hex(0xe3eaa7),Hex(0xffd79d),orchard);
            var lateral=Vector3.Cross(axis,Vector3.up).normalized;
            if(lateral.sqrMagnitude<.01f)lateral=Vector3.right;
            var vertical=Vector3.Cross(lateral,axis);
            if(open<.032f)
            {
                mesh.Tube(t=>tip+axis*(1.52f*t*radius),t=>Vector2.one*radius*.554f*
                    Pow(Clamp01(Sin(t*PI)),.66f)*(.86f+.29f*t),
                    t=>Mix(shade,peach,t),_=>skin,Finish.Leaf,15,20,lateral,0,
                    (t,a)=>Mix(Mix(shade,peach,t),shell,.52f*Pow(.5f+.5f*Cos(5*a),3)),
                    (t,a)=>1+.071f*Cos(5*a));
                for(int i=0;i<5;i++)
                {
                    float angle=i*2*PI/5;
                    var direction=vertical*Cos(angle)+lateral*Sin(angle);
                    var transverse=lateral*Cos(angle)-vertical*Sin(angle);
                    mesh.Tube(t=>tip+radius*(direction*.726f*t+axis*(.39f*t+.139f*t*t-.082f)),
                        t=>radius*new Vector2(.235f,.065f)*Pow(Clamp01(Sin(PI*t)),.56f),
                        t=>Mix(Hex(0x376339),Hex(0xdaba45),t),_=>skin,Finish.Leaf,8,6,transverse);
                }
                DetailRange(flower,Detail.Back,0,OrchidSway,baseBend,baseBend+.068f);
                return;
            }

            const int steps=22,sides=32;
            for(int k=0;k<6;k++)
            {
                bool lip=k==5, sepal=k<3;
                float angle=(sepal?k*2*PI/3:lip?PI:k==3?1.19f:-1.19f)+.217f*Cos(seed);
                var direction=vertical*Cos(angle)+lateral*Sin(angle);
                var transverse=lateral*Cos(angle)-vertical*Sin(angle);
                float reach=lip?.81f:sepal?.92f:1;
                float half=lip?.39f:sepal?.313f:.435f;
                for(int i=0;i<=steps;i++)
                {
                    float t=i/(float)steps;
                    float arch=Clamp01(Sin(t*PI));
                    float breadth=half*Pow(arch,sepal?.49f:.45f)*(.37f+1.06f*t);
                    if(lip)breadth*=1.24f-.62f*Exp(-Pow((t-.63f)/.133f,2));
                    float depth=lip?.41f*arch+.34f*t+.082f*Sin(3*PI*t):
                        .24f*arch+(sepal?-.244f:.083f)*t+.166f*Sin(2*PI*t+seed)*t*t;
                    float lobe=reach*t*(1-.22f*(1-open));
                    int strip=mesh.Count;
                    for(int j=0;j<sides;j++)
                    {
                        float phi=2*PI*j/sides;
                        float x=Cos(phi),h=Sin(phi);
                        float ruffle=Sin(8*x+6*t+seed)*t+.39f*Sin(21*t+seed)*x*x;
                        float rib=Pow(.5f+.5f*Cos(15*x+1.73f*t),3);
                        float flute=.092f*ruffle+.016f*rib+.026f*h;
                        float flare=lip?.521f:.174f;
                        float cupping=(flare*x*x+flute)*arch;
                        float front=Lerp(.87f*t,depth,open)+cupping;
                        float length=Lerp(.34f*arch,lobe,open)+.063f*ruffle*t*arch;
                        var p=tip+radius*(direction*length+transverse*(x*breadth)+axis*front);
                        Color c=Mix(shade,peach,.81f*t+.264f*arch+.076f*Sin(seed));
                        c=Mix(c,shell,.681f*Pow(Abs(x),10)+.23f*rib+.59f*Ease(.864f,1,t));
                        if(lip)
                        {
                            var gold=Mix(Hex(0xff8c08),Hex(0xffec59),.29f+.71f*rib);
                            c=Mix(gold,c,Ease(.58f,.9f,t+.19f*Abs(x)));
                            float spots=Pow(Clamp01(Cos(16*x)*Sin(19*t)),2);
                            c=Mix(c,Hex(0x98243b),(.52f*spots+.39f*rib)*Ease(.33f,.84f,t));
                        }
                        mesh.Point(p,c,skin,Finish.Leaf,x,h,t);
                    }
                    if(i>0)mesh.Band(strip-sides,sides);
                }
            }

            var throat=tip+axis*(radius*.45f);
            mesh.Tube(t=>Curve(tip,throat+vertical*(radius*.26f),throat,t),
                t=>new Vector2(.13f,.093f)*radius*(.59f+.78f*Sin(t*PI)),
                t=>Mix(Hex(0xfd8417),Hex(0xffdf56),t),_=>skin,Finish.Leaf,10,10,lateral);
            for(int j=-1;j<=1;j++)
            {
                var end=throat+radius*(lateral*(j*.066f)+axis*.036f-vertical*(.14f-.072f*Abs(j)));
                mesh.Tube(t=>Curve(throat,throat+axis*(radius*.11f),end,t),
                    t=>Vector2.one*radius*(.021f+.015f*Sin(t*PI)),
                    t=>Mix(Hex(0xffe872),Hex(0xf3911b),t),_=>skin,Finish.Leaf,8,6);
            }
            DetailRange(flower,Detail.Back,0,OrchidSway,baseBend,baseBend+.117f);
        }
    }
}
