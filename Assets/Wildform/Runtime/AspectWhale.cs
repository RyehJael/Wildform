using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Follow the rib cage from the shoulder to just ahead of the dorsal.
        // The anatomy is already fitted here. Sample the same stations for
        // position and weights so a long ornament can bend with the swimmer.
        void WhaleMantle(int s)
        {
            float size=(.23f+.77f*bodyStrength)*(.76f+.24f*rorqual);
            if(HasSlot(Slot.Back) && !Has(Trait.DorsalFin))size*=.72f;
            switch(bodyElement)
            {
                case Aspect.Fire: WhaleVents(s,size);break;
                case Aspect.Frost: WhaleGlacier(s,size);break;
                case Aspect.Bloom: WhaleGarden(s,size);break;
                case Aspect.Storm: WhaleThunderhead(s,size);break;
                case Aspect.Moon: WhaleTides(s,size);break;
                case Aspect.Sun: WhaleCorona(s,size);break;
            }
        }

        // Each broad seam of basalt breaks open into a curling line of fire.
        void WhaleVents(int s,float size)
        {
            int count=1+bodyStage;
            for(int i=0;i<count;i++)
            {
                float u=.185f+i*.091f;
                float arch=1-.12f*Abs(i-1.38f);
                float phi=1.14f-.27f*(i%2);
                float span=.239f*size*arch;
                float At(float t)=>u+span*t;
                Vector3 Flow(float t)
                {
                    float bend=phi-.37f*Sin(PI*t)+.26f*t;
                    float rise=.84f*t+.159f*Sin(PI*2*t);
                    return OnBody(s,At(t),bend,size*(arch*rise-.048f))+
                        Vector3.up*(size*arch*t*t*.28f);
                }
                Skin Bind(float t)=>BodyBind(At(t));
                var across=RadialNormal(s,phi+PI*.5f);
                float w=size*.19f*arch;
                Blaze(Flow,Bind,across,w,bodyStrength,1.71f*i,2,i%2==0 && bodyStage>=3);
                for(int j=-1;j<=1;j+=2)
                {
                    Vector3 Rim(float t)=>OnBody(s,At(t*.71f),phi+j*.136f*size-.24f*Sin(PI*t),
                        size*(.059f*Sin(PI*t)-.041f));
                    Thread(Rim,t=>Bind(t*.71f),.038f*size,Mid(Aspect.Fire),Light(Aspect.Fire));
                }
            }
        }

        // Heavy prismatic keels are set in alternating ranks. The thin
        // outside plates extend down the side like the lip of a glacier.
        void WhaleGlacier(int s,float size)
        {
            int count=2+bodyStage;
            for(int i=0;i<count;i++)
            {
                float u=.163f+i*.084f;
                float scale=size*(.66f+.46f*Rounded((i-2.4f)*.56f));
                for(int layer=0;layer<(bodyStage>=3?2:1);layer++)
                {
                    float phi=layer==0?1.33f-.072f*(i%2):.68f+.12f*Cos(i*1.62f);
                    float length=scale*(layer==0?1.11f:.55f);
                    float rake=.128f*size*(layer==0?1:1.32f);
                    float At(float t)=>u+t*rake;
                    var root=OnBody(s,u,phi,-.083f*size);
                    var point=OnBody(s,At(1),phi,length);
                    Vector3 Prism(float t)=>Vector3.Lerp(root,point,t);
                    Vane(Aspect.Frost,Prism,t=>BodyBind(At(t)),Vector3.forward,
                        .313f*scale,.17f*scale,bodyStrength,i,0,false,
                        t=>Min(.65f+.48f*t,(1-t)*2.3f),6,8);
                    if(layer>0 && i%2==1)BodyVapour(s,Prism(.45f),BodyBind(At(.45f)),size);
                }
            }
        }

        // A coral vine follows the flank. Long blades stream backwards
        // while round flowers open at successive nodes along the vine.
        void WhaleGarden(int s,float size)
        {
            int count=1+bodyStage;
            float Tilt(float u)=>.808f+.268f*Sin(13*u-.45f);
            float Stem(float t)=>.132f+t*(.062f+count*.091f);
            Thread(t=>OnBody(s,Stem(t),Tilt(Stem(t)),size*(.058f*Sin(PI*t)-.031f)),
                t=>BodyBind(Stem(t)),.061f*size,Deep(Aspect.Bloom),Mid(Aspect.Bloom));
            for(int i=0;i<count;i++)
            {
                float u=.172f+.091f*i;
                float phi=Tilt(u);
                for(int j=0;j<3;j++)
                {
                    float angle=phi+.39f*(j-1);
                    float span=size*(.093f+.048f*j);
                    float At(float t)=>u+t*span;
                    Vector3 Leaf(float t)
                    {
                        float curl=.18f*t*Sin(Tau*t+1.31f*i);
                        float bend=phi+(angle-phi)*Sin(2.15f*t)+curl;
                        float lift=(.254f+.14f*j)*Sin(PI*t*.69f)+.067f*t;
                        return OnBody(s,At(t),bend,size*(lift-.03f));
                    }
                    Vane(Aspect.Bloom,Leaf,t=>BodyBind(At(t)),RadialNormal(s,angle+PI*.5f),
                        size*(.14f+.023f*j),.044f*size,bodyStrength,i+j,.087f*size,false,null,18,12);
                }
                if(i%2==0 || bodyStage==5)
                {
                    float blossom=phi+(i%2==0?.051f:-.234f);
                    var normal=RadialNormal(s,blossom);
                    var anchor=BodyBind(u);
                    var seat=OnBody(s,u,blossom,.182f*size);
                    Jewel(seat-normal*(.124f*size),size*new Vector3(.151f,.144f,.174f),anchor,Aspect.Bloom);
                    Daisy(seat,normal+Vector3.back*.38f,size*(i%2==0?.3f:.186f),anchor,i*1.68f,7);
                }
            }
        }

        // Each successive cloud bank lifts an arc higher off the back.
        void WhaleThunderhead(int s,float size)
        {
            int count=bodyStage+2;
            for(int i=0;i<count;i++)
            {
                float u=.156f+.091f*i;
                float phi=1.126f+.19f*Sin(i*1.57f);
                float width=size*(.326f+.079f*Cos(4*i));
                Cloud(OnBody(s,u,phi,.049f*size),new Vector3(.95f,1,1.51f)*width,BodyBind(u),i,bodyStrength);
                Cloud(OnBody(s,u,phi-.321f,.029f*size),new Vector3(.71f,.78f,1.1f)*width,BodyBind(u),i+.9f,bodyStrength);
                if(i%2!=0 || i+2>=count)continue;
                float At(float t)=>u+.182f*t;
                Vector3 Arc(float t)
                {
                    float slope=t<.375f?1.94f*t:t<.5f?Lerp(.728f,.436f,(t-.375f)*8):.436f+1.32f*(t-.5f);
                    float elevation=phi+.15f*Sin(i*3.7f)+.053f*Sin(PI*t);
                    return OnBody(s,At(t),elevation,size*(.087f+slope*(1+.17f*Cos(i))));
                }
                Thread(Arc,t=>BodyBind(At(t)),size*.062f,Light(Aspect.Storm),Mid(Aspect.Storm),Detail.Bolt,24,.976f,i);
                if(bodyStage<3)continue;
                Vector3 Fork(float t)
                {
                    float angle=phi+.15f*Sin(i*3.7f)+.053f;
                    float height=.087f+.436f*(1+.17f*Cos(i));
                    float zig=PingPong(t*5,1)*.126f;
                    return OnBody(s,At(.5f+.44f*t),Lerp(angle,.203f,t),size*height*(1-t))+
                        Vector3.forward*(size*zig);
                }
                Thread(Fork,t=>BodyBind(At(.5f+.44f*t)),size*.026f,Light(Aspect.Storm),Mid(Aspect.Storm),Detail.Bolt,18,.82f,i);
            }
        }

        // Long nacreous ribbons curve around suspended pearls. One edge
        // is a solid crescent, the other a thin translucent membrane.
        void WhaleTides(int s,float size)
        {
            int count=1+bodyStage/2;
            for(int i=0;i<count;i++)
            {
                float u=.116f+.16f*i;
                float phi=1.27f-.37f*i;
                float span=(.429f-.043f*i)*size;
                float At(float t)=>u+t*span;
                Vector3 Sail(float t)
                {
                    float arch=Sin(PI*t);
                    float curl=.483f*arch+.44f*t;
                    float radius=(1.18f-.142f*i)*arch+.088f*t;
                    return OnBody(s,At(t),phi-.32f*curl,size*(radius-.043f));
                }
                Skin Bind(float t)=>BodyBind(At(t));
                Vane(Aspect.Moon,Sail,Bind,RadialNormal(s,phi),.172f*size,.074f*size,bodyStrength,i);
                if(bodyStage>=3)
                {
                    Vector3 Film(float t)=>Sail(t)-RadialNormal(s,phi)*(.291f*size*Sin(PI*t));
                    Vane(Aspect.Moon,Film,Bind,RadialNormal(s,phi),.332f*size,.034f*size,
                        bodyStrength,i,.076f*size,true);
                }
                for(int j=0;j<bodyStage;j++)
                {
                    float t=.26f+.13f*j;
                    var p=OnBody(s,At(t),phi-.373f,size*(.038f+.093f*Sin(PI*t)));
                    Jewel(p,Vector3.one*(.106f*size*(1-.149f*Abs(j-2))),Bind(t),Aspect.Moon);
                }
            }
        }

        // Fluted rays open from a gold collar wrapped around the shoulders.
        void WhaleCorona(int s,float size)
        {
            int count=3+bodyStage;
            float At(float t)=>.267f+.133f*t*t;
            Vector3 Collar(float t)=>OnBody(s,At(t),Lerp(1.571f,.046f,t),.057f*size);
            Thread(Collar,t=>BodyBind(At(t)),.088f*size,Mid(Aspect.Sun),Light(Aspect.Sun),Detail.Gilt,28,.36f);
            for(int i=0;i<count;i++)
            {
                float f=(i+.5f)/count;
                float phi=Lerp(1.571f,.096f,f);
                float length=size*(i%2==0?1.29f:.841f)*(1-.373f*f);
                float U(float t)=>At(f)+.203f*t*length;
                Vector3 Ray(float t)=>OnBody(s,U(t),phi-.184f*t,length*(t+.16f*Sin(PI*t))-.033f);
                Vane(Aspect.Sun,Ray,t=>BodyBind(U(t)),RadialNormal(s,phi+PI*.5f),
                    .168f*size,.062f*size,bodyStrength,i,0,false,
                    t=>Min(.44f+1.13f*t,(1-t)*2),14,10);
                if(i%2==0)
                    Jewel(Collar(f),new Vector3(.103f,.132f,.146f)*size,BodyBind(At(f)),Aspect.Sun);
            }
        }
    }
}
