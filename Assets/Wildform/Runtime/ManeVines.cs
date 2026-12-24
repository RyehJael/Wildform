using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Wind a runner around the original rings. Pick its exposed node on
        // a real vertex so a bud or hook inherits both bones and strand sway.
        void VineGrowth(ManeStyle style,int first,int rings,int facets,int edge,int index,
            Vector3 outward,float size,float phase,float sway)
        {
            bool collar=Has(Trait.Mane) && index<100;
            bool orchard=style.Path==AspectBranch.Orchard;
            bool briar=style.Path==AspectBranch.Briar;
            float order=Repeat(.55308f*index+.036f*phase,1);
            if(style.Stage<2 || order>.112f*style.Stage)return;
            if(collar && outward.y<-.48f && (index%2==0 || outward.y<-.84f))return;
            bool flower=orchard && order<.102f+.041f*style.Step;
            float roll=Sin(phase*3.41f);
            float sign=Cos(phase*4.23f)<0?-1:1;
            int node=RoundToInt(rings*(Has(Trait.FlowMane)?.574f+.297f*roll:.68f+.172f*roll));
            int ring=first+node*facets;
            float at=node/(float)rings;
            float span=size*(.94f+.18f*Sin(phase*1.4f))*(.48f+.52f*style.Power);
            if(collar)span*=1-.39f*Ease(-.06f,-.81f,outward.y);

            // The ruff faces out and forward, while the falling locks part
            // to opposite sides of the neck. Ease the bib out over the chin.
            var face=outward.normalized;
            if(collar)
                face=(face+Vector3.back*(.38f+.58f*Max(0,-face.y))).normalized;
            else face=(face+Vector3.back*.22f+Vector3.up*(.34f*roll)).normalized;
            int facet=edge;
            float most=Vector3.Dot(mesh.Position(ring+facet),face);
            for(int j=0;j<facets;j++)
            {
                float d=Vector3.Dot(mesh.Position(ring+j),face);
                if(d<=most)continue;
                most=d;
                facet=j;
            }
            int Vertex(int k)=>first+k*facets+facet;
            Skin Binding(int k)
            {
                var w=mesh.WeightAt(Vertex(k));
                return new Skin(w.boneIndex0,w.boneIndex1,w.weight1);
            }
            var basePoint=mesh.Position(Vertex(node));
            var joint=Binding(node);
            var tangent=(mesh.Position(Vertex(node+1))-mesh.Position(Vertex(node-1))).normalized;
            var across=Vector3.Cross(face,tangent);
            if(across.sqrMagnitude<.01f)
                across=Vector3.Cross(face,Abs(face.y)>.87f?Vector3.back:Vector3.up);
            across.Normalize();
            var along=Vector3.Cross(across,face);

            int lo=RoundToInt(rings*(.42f-.24f*style.Power));
            int hi=rings-1;
            Vector3 Runner(float t)
            {
                float row=Lerp(lo,hi,t);
                int k=(int)row;
                float turn=facet+sign*facets*(row-node)/rings*(1.14f+.21f*roll);
                float radius=Repeat(turn,facets);
                int a=(int)radius,b=(a+1)%facets;
                Vector3 Sample(int j)
                {
                    int p=first+j*facets;
                    return Vector3.Lerp(mesh.Position(p+a),mesh.Position(p+b),radius-a);
                }
                return Vector3.Lerp(Sample(k),Sample(k+1),row-k);
            }
            var bark=briar?Hex(0x472524):Hex(0x345229);
            var stem=briar?Hex(0x95603e):Hex(0x92aa48);
            int start=mesh.Count;
            mesh.Tube(Runner,t=>new Vector2(1,.91f)*(span*(briar?.192f:.126f)*
                (.84f+.16f*Sin(16*t+phase))*Ease(0,.14f,t)*Ease(1,.87f,t)),
                t=>Mix(bark,stem,.26f+.64f*t),t=>Binding(RoundToInt(Lerp(lo,hi,t))),
                Finish.Leaf,hi-lo,6,across,.048f);
            DetailRange(start,Detail.Vine,phase,sway,lo/(float)rings,hi/(float)rings);
            if(style.Stage<3)return;

            // Flowers, hooked spines and leaves share the same petiole.
            // Let an exposed petiole grow from within the bark of its vine.
            start=mesh.Count;
            float reach=collar?.95f:flower?.85f:.72f;
            var branch=(face+(.32f+.21f*Sin(phase))*sign*across+.37f*roll*along).normalized;
            var bud=basePoint+span*reach*branch;
            var elbow=basePoint+span*(face*.42f-across*.13f*sign);
            if(!briar)
            {
                mesh.Tube(t=>Curve(basePoint,elbow,bud,t),t=>Vector2.one*span*(.136f-.063f*t),
                    t=>Mix(bark,stem,t),t=>joint,Finish.Leaf,5,6,across);
                int leaves=style.Stage==3?1:style.Stage==4 || orchard?2:3;
                for(int j=0;j<leaves;j++)
                {
                    float s=j==1?-sign:sign;
                    float len=span*(j==0?1.29f:j==1?1.14f:.97f)*(flower?.85f:1);
                    float offset=flower?(j==0?.41f:.23f):j==0?1:j==1?.81f:.61f;
                    var p=Curve(basePoint,elbow,bud,offset);
                    // The paired leaves sit below the calyx. On bare stems
                    // the third blade unfurls between them in a small spray.
                    var spread=j==2?along:across*s+along*(.26f+.24f*roll);
                    var heading=Vector3.ProjectOnPlane(spread,branch).normalized;
                    heading=(heading+branch*(flower?.08f:j==2?.84f:.49f)).normalized;
                    var green=Mix(Hex(0x17613d),Hex(0x749437),.48f+.33f*Cos(phase+2*j));
                    var edgeTint=Mix(green,Hex(0xcbd96e),.46f+.16f*roll);
                    VineBlade(p,heading,branch,len,len*.273f,phase+j*2.28f,joint,
                        green,edgeTint,false);
                }
                if(flower)OrchardFlower(bud,branch,along,span,phase,style.Step,joint);
            }
            else
            {
                // A broad, fluted foot grows flush from the wood, then
                // abruptly sweeps back into a slender, recurved thorn.
                float power=style.Branch;
                int spurs=style.Step<3?1:style.Step==3?2:3;
                for(int j=0;j<spurs;j++)
                {
                    float len=span*(.79f+1.41f*power)*(j==0?1:j==1?.69f:.42f);
                    var side=across*(j==1?sign:-sign);
                    var point=(face+side*(j==0?.34f:.96f)+along*(j==2?.84f:-.15f)).normalized;
                    var root=basePoint-span*(j==0?.096f:.021f)*face;
                    var elbow1=root+len*(.59f*point+.18f*along);
                    var elbow2=root+len*(.87f*point-.29f*along);
                    var tip=root+len*(point-(.39f+.21f*power)*along+.13f*side);
                    var amber=Mix(Hex(0x9e362f),Hex(0x8a5933),.54f+.43f*roll);
                    mesh.Tube(t=>Curve(root,elbow1,elbow2,tip,t),
                        t=>new Vector2(1,.69f)*(len*.254f*Pow(1-t,1.49f)*(.88f+.12f*Cos(18*t))),
                        t=>Mix(Mix(bark,amber,Ease(0,.38f,t)),Hex(0xffd492),Ease(.54f,1,t)),
                        t=>joint,Finish.Leaf,7,6,side,.133f);
                }
            }
            DetailRange(start,Detail.Vine,phase,sway,at,at);
        }

        // One folded profile makes the leaves and corollas. The leaf
        // tapers off a raised midrib. A petal broadens near its lip and
        // cups the adjacent petals with an uneven doubled-over edge.
        void VineBlade(Vector3 root,Vector3 direction,Vector3 face,float length,float width,
            float seed,Skin joint,Color pigment,Color rim,bool petal)
        {
            var across=Vector3.Cross(face,direction).normalized;
            var normal=Vector3.Cross(direction,across);
            int rings=petal?8:7;
            int sides=petal?10:12;
            for(int k=0;k<=rings;k++)
            {
                float t=k/(float)rings;
                float arch=Clamp01(Sin(PI*t));
                float fan=petal?Pow(arch,.47f)*(.52f+.87f*t):Pow(arch,.78f)*(1.21f-.49f*t);
                float bend=petal?.18f*t*t-.089f*arch:.186f*arch-.14f*t*t;
                float twist=(.16f+.24f*t)*Sin(seed+3*t);
                var center=root+length*(direction*t+normal*bend+across*(.091f*arch*Sin(seed)));
                var baseColor=Mix(Shade(pigment,.55f),pigment,Ease(.01f,.51f,t));
                int row=mesh.Count;
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides;
                    float x=Cos(angle),y=Sin(angle);
                    float lip=petal?.34f*x*x+.064f*Cos(7*x+seed):-.43f*Abs(x);
                    float rise=lip+twist*x+y*(petal?.109f:.14f);
                    var point=center+width*Max(fan,.001f)*(across*x+normal*rise);
                    float blush=petal?Ease(.52f,.995f,t+.167f*x*x):.21f*t+.79f*Pow(1-Abs(x),6);
                    var color=Mix(baseColor,rim,blush);
                    float light=petal?.98f+.117f*x+.082f*y:.89f+.24f*x+.12f*y;
                    mesh.Point(point,Shade(color,light),joint,Finish.Leaf,x,y,t);
                }
                if(k>0)mesh.Band(row-sides,sides);
                if(k==0 || k==rings)mesh.Pole(row,sides,k==0?-direction:direction);
            }
        }

        void OrchardFlower(Vector3 bud,Vector3 axis,Vector3 hint,float size,float phase,int step,Skin joint)
        {
            var side=Vector3.Cross(axis,hint).normalized;
            var up=Vector3.Cross(side,axis);
            float age=Clamp01(.20f*step+.22f*Sin(phase)-.069f*Cos(phase*3));
            float open=Ease(.11f,.93f,age);
            float radius=size*(.59f+.42f*age)*(.91f+.16f*Cos(phase*1.73f));
            float tint=.5f+.5f*Cos(phase*3);
            var peach=Mix(Hex(0xeb607a),Hex(0xff9d99),tint);
            var rose=Mix(Hex(0xb42156),Hex(0xea456d),tint);
            var pearl=Mix(Hex(0xffc6d7),Hex(0xffebe0),tint);
            var root=bud-radius*.088f*axis;
            for(int j=0;j<(step<3?5:9);j++)
            {
                bool inner=j>=5;
                float turn=phase+(inner?(j-5)*PI*.5f+.59f:j*.4f*PI);
                var radial=side*Cos(turn)+up*Sin(turn);
                float sweep=(inner?.73f:1)*open;
                float roll=.14f+1.27f*sweep+.083f*Sin(phase+j*1.79f);
                var direction=Cos(roll)*axis+Sin(roll)*radial;
                var face=Sin(roll)*axis-Cos(roll)*radial;
                float length=radius*(inner?.79f:1.06f)*(.984f+.086f*Cos(turn*4.19f));
                float width=length*(.28f+.34f*open);
                var color=Mix(rose,peach,(inner?.14f:.56f)+.111f*Sin(turn*3.1f));
                VineBlade(root+radial*(inner?.053f:.138f)*radius,direction,face,length,width,
                    phase+j*1.34f,joint,color,pearl,true);
            }

            // Sepals hold a compact bud on a young runner. The exposed
            // anthers only appear after the first petals have parted.
            mesh.Oval(root,radius*new Vector3(.253f,.253f,.194f),Hex(0x66883c),joint,
                Finish.Leaf,Quaternion.LookRotation(axis,up),8,4,Hex(0x27563a));
            if(step<3)return;
            var throat=bud+radius*(.38f-.22f*open)*axis;
            mesh.Oval(throat,radius*Vector3.one*.208f,Hex(0xf69535),joint,Finish.Leaf,
                Quaternion.identity,8,5,Hex(0xb7322b));
            for(int i=0;i<6;i++)
            {
                float a=phase+i*PI/3;
                var point=throat+.164f*radius*(Cos(a)*side+Sin(a)*up+.631f*axis);
                mesh.Oval(point,radius*Vector3.one*.073f,Hex(0xffdf74),joint,
                    Finish.Leaf,Quaternion.identity,5,3);
            }
        }
    }
}
