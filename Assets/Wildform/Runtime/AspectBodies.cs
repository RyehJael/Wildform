using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        Trait bodyShape;
        Aspect bodyElement;
        float bodyStart,bodySpan,bodyStrength,bodyScale;
        int bodyStage;

        void PlanBodyAspect()
        {
            if(genes.AspectCount==0 || genes.Equipped(Slot.Build) is not Trait part)return;
            bodyShape=part;
            bodyElement=genes.AspectOf(part);
            bodyStage=genes.AspectRank(part);
            bodyStrength=Power(part);
            bodyScale=(.62f+.38f*L(part))*(.16f+.84f*bodyStrength);
            bodyStart=hasProfile?NeckBase:-.25f;
            bodySpan=TailJoin()-bodyStart;
        }

        static float Rounded(float d)=>Exp(-d*d);

        // Lift the tissue at a specific feature of the natural silhouette.
        // This is sampled by Surface, including the sockets of other upgrades.
        float BodyRelief(float u,float y)
        {
            float q=bodyStrength;
            float mask=Ease(0,.13f,u)*Ease(1,.88f,u)*Ease(-.52f,-.08f,y);
            float profile=bodyShape switch {
                Trait.Lithe=>Rounded((u-.475f-.12f*y)/.21f)*Rounded((y-.48f)/.41f),
                Trait.Upright=>Rounded((u-.21f+.12f*y)/.166f)*Rounded((y-.04f)/.66f),
                Trait.Sinuous=>Rounded((u-.227f)/(.081f+.092f*q))*Rounded((y-.327f)/.53f),
                Trait.Streamlined when rorqual>0=>Rounded((u-.42f)/.31f)*Rounded((y-.71f)/.32f),
                Trait.Streamlined=>Rounded((u-.312f-.073f*y)/.181f)*Rounded((y-.19f)/.417f),
                Trait.Mantled=>Rounded((u-.218f)/.097f)*(.88f+.12f*y),
                Trait.DiscBody=>Rounded((u-DiscBar(0,y))/.081f)+
                    (bodyStage>=2?Rounded((u-DiscBar(1,y))/.063f):0)+
                    (bodyStage>=4?Rounded((u-DiscBar(-1,y))/.063f):0),
                Trait.PuffBody=>Rounded((u-.49f)/.367f)*Rounded((y-(HasLegs?.395f:-.246f))/.44f),
                _=>Ease(.234f,.574f,u)*(.651f+.349f*y)*
                    (.52f-.48f*Cos(RingPhase(bodyStart+bodySpan*u)))
            };
            float cut=bodyElement switch {
                Aspect.Fire=>.92f+.23f*Sin(17*u+5*y),
                Aspect.Frost=>1.07f-.29f*Abs(y-.39f),
                Aspect.Bloom=>1.01f-.19f*Sin(8*y-3*u),
                Aspect.Storm=>.87f+.17f*Cos(11*y+7*u),
                Aspect.Moon=>1.05f-.21f*Sin(PI*(u+y)),
                _=>.97f+.17f*Sin(13*y-7*u)
            };
            return mask*profile*cut*q;
        }

        void SculptBody(float z,float angle,ref float x,ref float vertical)
        {
            float u=(z-bodyStart)/bodySpan;
            if(u<=0 || u>=1)return;
            float y=Sin(angle);
            float field=BodyRelief(u,y);
            float widthGain=bodyShape switch {
                Trait.Sinuous=>.87f, Trait.Segmented=>.28f, Trait.Mantled=>.177f,
                Trait.Upright=>.173f, Trait.Lithe=>.207f, _=>.133f
            };
            x*=1+field*widthGain;
            vertical+=height*field*(bodyShape==Trait.Upright?.17f:.097f)*Max(0,y);
        }

        Color BodyCoat(float z,float angle,Color coat)
        {
            if(bodyElement==Aspect.None)return coat;
            float u=(z-bodyStart)/bodySpan;
            if(u<=0 || u>=1)return coat;
            // A stationary shadow at the seam leaves the coat and markings
            // intact over the rest of the animal.
            float field=BodyRelief(u,Sin(angle));
            return Mix(coat,Deep(bodyElement),field*.48f);
        }

        float BodyZ(float u)=>bodyStart+u*bodySpan;
        Skin BodyBind(float u)=>Backbone(BodyZ(u));
        static Vector3 RadialNormal(int side,float elevation)=>
            new Vector3(side*Cos(elevation),Sin(elevation),0);
        Vector3 OnBody(int side,float u,float elevation,float offset=0)
        {
            var p=Reshape(Surface(BodyZ(u),side>0?elevation:PI-elevation));
            return p+RadialNormal(side,elevation)*offset;
        }

        void BodyAspectDesign(Trait part,float start,float end)
        {
            int first=mesh.Count;
            for(int s=-1;s<=1;s+=2)
                switch(part)
                {
                    case Trait.Lithe: HipBrush(s);break;
                    case Trait.Upright: BreastFan(s);break;
                    case Trait.Sinuous: SerpentHood(s);break;
                    case Trait.Streamlined when rorqual>0: WhaleMantle(s);break;
                    case Trait.Streamlined: GillCovers(s);break;
                    case Trait.Mantled: MantleCuff(s);break;
                    case Trait.Segmented: Abdomen(s);break;
                    case Trait.DiscBody: DiscBands(s);break;
                    case Trait.PuffBody: PuffRosettes(s);break;
                }
            Bud(part,first,Reshape(Surface(Lerp(start,end,.56f),PI*.5f)));
        }

        // Grow a linked edge from a gill, feather or scute. The flared tip
        // is free to curl, but the stem retains the underlying bone weights.
        void BodyBlade(Func<float,Vector3> path,Func<float,Skin> skin,Vector3 side,
            float w,float seed,bool main=false)
        {
            var a=bodyElement;
            float k=bodyStrength;
            if(a==Aspect.Fire)
            {
                Blaze(path,skin,side,w*.769f,k,seed,main?3:1,main && bodyStage>=4);
                return;
            }
            Vector3 Axis(float t)
            {
                float zig=t<.409f?t*1.31f:t<.576f?Lerp(.536f,-.51f,(t-.409f)/.167f):1.42f*t-1.328f;
                float profile=a switch {
                    Aspect.Storm=>1.06f*zig,
                    Aspect.Moon=>-1.42f*Sin(PI*t),
                    Aspect.Bloom=>.229f*Sin(2*PI*t+seed),
                    _=>0
                };
                return path(t)+side*w*k*profile*Ease(0,.22f,t);
            }
            if(a==Aspect.Storm)
            {
                float radius=w*(main?1.23f:.924f);
                var arc=path(.72f)-path(.11f);
                var rot=Quaternion.FromToRotation(Vector3.forward,arc.normalized);
                Cloud(path(.191f),new Vector3(radius,radius*.914f,.487f*arc.magnitude),skin(.191f),seed,k,rot);
                if(k>=.4f)
                    Cloud(path(.39f)+side*w*.357f,new Vector3(.808f*radius,.77f*radius,.414f*arc.magnitude),skin(.39f),seed+.59f,k,rot);
                Thread(Axis,skin,w*.237f,Light(a),Hex(0xc7b0ff),Detail.Bolt,24,.82f,seed);
                if(main && bodyStage>=4)
                {
                    Vector3 Flash(float t)=>Axis(.51f+.36f*t)+side*(.094f*Sin(t*5)*t+w*t);
                    Thread(Flash,t=>skin(.51f+.36f*t),w*.132f,Light(a),Light(a),Detail.Bolt,15,.94f,seed);
                }
                return;
            }
            float Cut(float t)
            {
                float tip=a==Aspect.Frost?2.46f+.55f*Sin(seed):1.91f;
                return Min(Ease(0,.12f,t)*(.394f+1.14f*t),(1-t)*tip);
            }
            Vane(a,Axis,skin,side,w*(a==Aspect.Sun?.71f:1),w*(a==Aspect.Frost?.56f:.22f),
                k,seed,0,a==Aspect.Moon,a is Aspect.Frost or Aspect.Sun?Cut:null,19,a==Aspect.Frost?8:14);
            if(a==Aspect.Moon || a==Aspect.Bloom || main)
                Thread(Axis,skin,w*.118f,Mid(a),Light(a),Detail.Inlay,20,.83f,seed);
        }

        void BodyVapour(int s,Vector3 p,Skin joint,float size)
        {
            if(bodyElement!=Aspect.Frost || bodyStage<4 || p.y<.36f)return;
            float r=size*(bodyStage==4?.58f:1);
            float fall=Min(.67f*r,p.y-.29f);
            int start=mesh.Count;
            mesh.Tube(t=>p+new Vector3(s*(.096f*t+.137f*Sin(4*t)*t)*r,-fall*t*t,
                    r*t*(.69f+.16f*Sin(PI*t))),t=>new Vector2(1,.72f)*(.196f*r*Sin(PI*t)),
                _=>Light(Aspect.Frost),_=>joint,Finish.Petal,23,12);
            DetailRange(start,Detail.Mist,s,.11f);
        }

        // Sweep around the waist onto the hip, then turn up along the
        // line of the pelvis. Leave the belly and thigh clear in stride.
        void HipBrush(int s)
        {
            float size=bodyScale*(HasSlot(Slot.Sides)?.83f:1);
            float elevation=HasLegs?.68f:.461f;
            var a=bodyElement;
            int count=1+(bodyStage/2)*2;
            for(int j=0;j<count;j++)
            {
                float lane=(j-(count-1)*.5f)/2;
                float phi=elevation+lane*.41f*size;
                var across=RadialNormal(s,phi+PI*.5f);
                float sweep=Min(.64f,1.327f/bodySpan)*size*(1-.238f*Abs(lane));
                float start=.446f-.171f*size+.037f*lane;
                float At(float t)=>start+sweep*t;
                float lift=a switch {
                    Aspect.Fire=>.692f, Aspect.Frost=>.367f, Aspect.Storm=>.359f,
                    Aspect.Moon=>.41f, Aspect.Bloom=>.198f, _=>.483f
                };
                Vector3 Whisk(float t)
                {
                    float arch=a==Aspect.Moon?.371f:a==Aspect.Bloom?.217f:.104f;
                    float bend=phi+size*(.182f*t-.288f*Sin(PI*t));
                    float lip=.093f*Sin(PI*t)+.186f*t*t;
                    float flick=t*t*t;
                    return OnBody(s,At(t),bend,size*lip-.043f*(1-t))+
                        Vector3.up*size*(lift*flick+arch*Sin(PI*t)*t)+
                        Vector3.forward*(.128f*size*flick);
                }
                Skin Bind(float t)=>BodyBind(At(t));
                BodyBlade(Whisk,Bind,across,size*(.19f-.057f*Abs(lane)),j+2,lane==0);
                if(lane!=0)continue;
                if(a==Aspect.Bloom && bodyStage>=3)
                    Daisy(Whisk(.566f)+RadialNormal(s,phi)*.126f*size,
                        RadialNormal(s,phi)+Vector3.back*.61f,size*.178f,Bind(.566f),s);
                BodyVapour(s,Whisk(.793f),Bind(.793f),size);
            }
        }

        // The raised chest has a sloped breastbone. The fan follows its
        // slope around both shoulders, with its largest feather at the breast.
        void BreastFan(int s)
        {
            float size=bodyScale*(HasSlot(Slot.Sides)?.77f:1);
            float anchor=.122f;
            float h=HasLegs?.01f:bodyElement==Aspect.Moon?-.121f:-.236f;
            int count=bodyStage+2;
            for(int j=0;j<count;j++)
            {
                float q=j/(count-1f);
                float wide=1-.21f*q;
                float angle=h+q*size*1.081f;
                float U(float t)=>anchor+size*(.115f*q+.40f*t*wide);
                Vector3 Feather(float t)
                {
                    float phi=angle-size*t*(.253f+.223f*Sin(PI*q));
                    float loft=.178f*Sin(PI*t)+t*t*(.177f+.149f*q);
                    if(bodyElement==Aspect.Fire)phi+=.46f*size*t*t;
                    return OnBody(s,U(t),phi,size*loft-.041f*(1-t));
                }
                BodyBlade(Feather,t=>BodyBind(U(t)),RadialNormal(s,angle+PI*.5f),
                    size*(.171f-.041f*q),j*.82f,j==count/2);
                if(j==0)BodyVapour(s,Feather(.932f),BodyBind(U(.932f)),size*.66f);
            }
            var face=RadialNormal(s,h+.52f*size);
            var seal=OnBody(s,anchor+.109f*size,h+.52f*size,.153f*size);
            if(bodyElement==Aspect.Bloom && bodyStage>=2)
                Daisy(seal,face+Vector3.back*.34f,.251f*size,BodyBind(anchor),.61f,7);
            if(bodyElement==Aspect.Sun || bodyElement==Aspect.Moon)
                Jewel(seal,new Vector3(.103f,.193f,.164f)*size,BodyBind(anchor),bodyElement);
        }

        // The hood widens the first bend of a snake's body. Sample both
        // margins at each station to preserve clearance throughout the wave.
        void SerpentHood(int s)
        {
            float size=bodyScale*(HasSlot(Slot.Sides)?.573f:1);
            int rays=3+bodyStage;
            var element=bodyElement;
            float Station(float u)=>.203f+(u-.5f)*(.086f+.214f*bodyStrength);
            float Sweep(float u,float v)=>Station(u)+.055f*v*u*size;
            Vector3 Hood(float u,float v)
            {
                float edge=Abs(Sin(rays*u*PI));
                float fan=Pow(Max(.001f,Sin(PI*u)),.637f);
                float margin=element switch {
                    Aspect.Fire=>.164f*Sin(19*u)+.11f*edge,
                    Aspect.Frost=>.264f*edge,
                    Aspect.Bloom=>.09f*edge*edge,
                    Aspect.Storm=>.19f*Sin(31*u),
                    Aspect.Moon=>.39f*Sin(PI*u),_=>.37f*edge
                };
                float width=fan*size*(1-margin*v*v);
                return OnBody(s,Sweep(u,v),.416f,-.066f+.071f*v)
                    +new Vector3(s*.673f,.244f+.113f*Cos(PI*u),0)*(width*v);
            }
            Skin At(float u,float v)=>BodyBind(Sweep(u,v));
            int first=mesh.Count;
            Sheet(Hood,(u,v)=>Mix(Deep(element),Mid(element),.233f+.714f*v),At,
                8*rays,13,Finish.Petal,true);
            DetailRange(first,element==Aspect.Moon?Detail.Veil:element==Aspect.Fire?Detail.Gilt:
                element==Aspect.Storm?Detail.Blossom:SurfaceOf(element));
            Thread(t=>Hood(t,1),t=>At(t,1),size*.023f,Mid(element),Light(element),Detail.Inlay,rays*8,.13f);
            for(int j=1;j<rays;j++)
            {
                float u=j/(float)rays;
                Vector3 Rib(float t)=>Hood(u,t)+Vector3.up*size*t*t*(j%2==0?.115f:.041f);
                BodyBlade(Rib,t=>At(u,t),Vector3.forward,.094f*size,j,j==rays/2);
            }
            if(element==Aspect.Bloom && bodyStage>=3)
                Daisy(Hood(.51f,.73f)+Vector3.up*.053f,Vector3.up+Vector3.back,size*.156f,At(.51f,.73f),s,6);
            BodyVapour(s,Hood(.49f,.96f),At(.49f,.96f),size*.77f);
        }

        // Overlapping gill covers grow backward from the cheek.
        // Their open edges are undercut where water leaves the gill.
        void GillCovers(int s)
        {
            float size=bodyScale;
            // A shark's slits are already fitted to its jaw. Follow those
            // stations exactly, starting with the last opening, and leave
            // the dark vent exposed along the leading edge of each cover.
            bool fitted=HasMawVents;
            int count=fitted?Min(GillCount,2*bodyStage-1):Min(3,bodyStage);
            float angle=HasSlot(Slot.Sides)?.746f:.245f;
            float blade=size*(fitted?.59f:1);
            for(int j=0;j<count;j++)
            {
                float offset=.184f+j*.104f;
                int index=GillCount-count+j;
                float Opening(float t)=>1-(.41f+.59f*size)*t;
                float Station(float t)=>fitted?(SlitZ(index,Opening(t))+.031f-bodyStart)/bodySpan:
                    offset+size*(.053f*Sin(PI*t)+.036f*t);
                float Phi(float t)=>fitted?SlitAngle(index,Opening(t)):angle+size*(.593f-t*1.079f);
                Vector3 Vent(float t)
                {
                    float panel=Sin(t*PI)*blade;
                    return OnBody(s,Station(t),Phi(t),panel*.134f-.014f);
                }
                Skin At(float t)=>BodyBind(Station(t));
                if(!fitted)Thread(t=>OnBody(s,Station(t)-.047f*size,Phi(t),.011f),At,
                    .039f*size,Deep(bodyElement),Mid(bodyElement),Detail.Blossom,22,.672f);
                if(bodyElement==Aspect.Fire)BodyBlade(t=>Vent(1-t),t=>At(1-t),Vector3.forward,.142f*blade,j,j==count-1);
                else BodyBlade(Vent,At,Vector3.forward,.178f*blade,j,j==count-1);
                if(bodyStage<3 || (fitted && j%2!=(count-1)%2))continue;
                float u=.249f+.104f*j;
                var p=Vent(u);
                var d=RadialNormal(s,Phi(u));
                Vector3 Tip(float t)=>p+blade*(t*d*.237f+t*t*Vector3.forward*.328f+
                    Vector3.up*(bodyElement==Aspect.Fire?.371f:.132f)*Sin(2*t));
                BodyBlade(Tip,_=>At(u),Vector3.up,.112f*blade,j+.357f);
                if(j==count-1)BodyVapour(s,Tip(.572f),At(u),size*.85f);
            }
        }

        // The leading fold of a squid mantle opens like an umbrella.
        // Each ray shares an edge with both neighboring scallops. Keep the
        // posterior cone intact for jetting and for a pair of mantle fins.
        void MantleCuff(int s)
        {
            var a=bodyElement;
            bool crowded=HasSlot(Slot.Sides);
            float size=bodyScale*(crowded?.81f:1);
            float seam=InverseLerp(bodyStart,bodyStart+bodySpan,.21f);
            float upper=HasSlot(Slot.Back)?1.082f:PI*.5f;
            float lower=crowded?.409f:HasLegs?-.096f:-.534f;
            int flutes=3+bodyStage;
            float Phi(float u)=>Lerp(lower,upper,u);
            float Notch(float u)
            {
                float scallop=Abs(Sin(PI*u*flutes));
                float tip=Abs(Repeat(u*flutes,1)-.5f)*2;
                return a switch {
                    Aspect.Fire=>.786f+.138f*Cos(6*PI*u)-.119f*scallop,
                    Aspect.Frost=>.57f+.43f*tip, Aspect.Bloom=>.92f-.174f*scallop*scallop,
                    Aspect.Storm=>.811f+.093f*Sin(31*u)-.14f*scallop,
                    Aspect.Moon=>.98f-.47f*Sin(PI*u),
                    _=>.51f+.489f*tip
                };
            }
            float U(float u,float t)=>seam+Min(.45f,.962f/bodySpan)*t*size*
                (.798f+.202f*Notch(u))*(.73f+.34f*Sin(PI*u));
            Vector3 Bell(float u,float t)
            {
                float curve=a==Aspect.Bloom?.167f*Sin(PI*t):a==Aspect.Moon?-.031f*Sin(4*t):0;
                float rim=size*t*(.067f+.321f*Notch(u)*t+curve);
                if(crowded)rim*=.71f;
                return OnBody(s,U(u,t),Phi(u),rim-.051f*(1-t));
            }
            Skin At(float u,float t)=>BodyBind(U(u,t));
            var mid=Mid(a);
            var edge=Light(a);
            var deep=Mix(Colors.Base,Deep(a),.86f);
            int first=mesh.Count;
            Color Silk(float u,float t)=>Mix(Mix(deep,mid,.76f*t),edge,
                .67f*Ease(.81f,1,t)+.17f*Cos(2*PI*u*flutes));
            Sheet(Bell,Silk,At,8*flutes,18,Finish.Petal,true);
            DetailRange(first,a==Aspect.Moon?Detail.Veil:a==Aspect.Fire?Detail.Gilt:
                a==Aspect.Storm?Detail.Blossom:SurfaceOf(a));
            Thread(u=>Bell(u,1),u=>At(u,1),.026f*size,mid,edge,Detail.Inlay,8*flutes,.13f);
            for(int i=0;i<=flutes;i++)
            {
                if(i==flutes && s<0 && upper>1.55f)continue;
                float u=i/(float)flutes;
                float phi=Phi(u);
                var side=RadialNormal(s,phi+PI*.5f);
                var normal=RadialNormal(s,phi);
                Vector3 Lip(float t)
                {
                    float fold=a==Aspect.Bloom?.193f:a==Aspect.Sun?.371f:.113f;
                    var end=normal*fold+Vector3.forward*(.139f+.136f*Sin(u*PI));
                    if(a==Aspect.Fire)end+=Vector3.up*.292f;
                    return Bell(u,t)+end*(size*t*t*t);
                }
                BodyBlade(Lip,t=>At(u,t),side,.101f*size,i,i==flutes/2);
                if(i==flutes/2)
                {
                    BodyVapour(s,Lip(.77f),At(u,.77f),size*.75f);
                    if(a==Aspect.Bloom && bodyStage>=3)
                        Daisy(Lip(.391f)+normal*.05f,normal,.177f*size,At(u,.391f),.17f);
                }
            }
        }

        // Upright bands follow the same curved meridians as the raised bars
        // on the flank. The tips lift clear of the narrow dorsal midline.
        static float DiscBar(int lane,float y)=>.515f+.249f*lane-.063f*y+.066f*y*y;
        void DiscBands(int s)
        {
            var a=bodyElement;
            int count=bodyStage<2?1:bodyStage<4?2:3;
            for(int j=0;j<count;j++)
            {
                int lane=j==2?-1:j;
                float scale=bodyScale*(lane==0?1:.73f);
                float lower=HasLegs?.18f:-.61f;
                if(lane<0 && HasSlot(Slot.Sides))lower=.49f;
                float top=HasSlot(Slot.Back)?1.029f:1.31f;
                float Phi(float t)=>Lerp(lower,top,.5f+(t-.5f)*(.38f+.62f*scale));
                float Station(float t)=>DiscBar(lane,Sin(Phi(t)));
                Skin Bind(float t)=>BodyBind(Station(t));
                Vector3 Bar(float t)
                {
                    float tip=t*t*t*scale;
                    float bow=Sin(PI*t)*scale;
                    var p=OnBody(s,Station(t),Phi(t),.069f*bow-.027f*(1-t));
                    float height=a==Aspect.Fire?.45f:a==Aspect.Frost?.298f:.197f;
                    return p+new Vector3(s*.117f,height,.151f)*tip;
                }
                float w=Min(.157f,.145f*bodySpan)*scale;
                BodyBlade(Bar,Bind,Vector3.forward,w,2.73f*j,lane==0);
                if(bodyStage<3 || lane!=0)continue;
                // Pin the extra rays to the skin beneath the central bar so
                // even a crescent bending away from its edge stays joined.
                for(int i=0;i<bodyStage-2;i++)
                {
                    float u=.325f+.197f*i;
                    var p=OnBody(s,Station(u),Phi(u),-.012f);
                    var n=RadialNormal(s,Phi(u));
                    Vector3 Ray(float t)=>p+scale*t*(n*.162f+Vector3.forward*.195f+
                        Vector3.up*(.113f+.142f*t));
                    BodyBlade(Ray,_=>Bind(u),Vector3.forward,.082f*scale,i+.573f);
                    if(i==0 && a==Aspect.Bloom)
                        Daisy(p+n*.054f*scale,n,.131f*scale,Bind(u),s);
                }
                BodyVapour(s,Bar(.731f),Bind(.731f),scale*.74f);
            }
        }

        // Each luminous spot has a recessed rim and a central pearl. Fit its
        // fan to the local tangent plane as the belly rounds out beneath it.
        void PuffRosettes(int s)
        {
            var a=bodyElement;
            for(int j=0;j<1+bodyStage/2;j++)
            {
                bool main=j==0;
                float u=main?.47f:j==1?.784f:.155f;
                float phi=HasLegs?.416f:main?-.336f:j==1?.034f:-.128f;
                float size=bodyScale*(main?1:.561f);
                float radius=Min(.181f,.196f*bodySpan)*size;
                var p=OnBody(s,u,phi);
                var across=(OnBody(s,u+.01f,phi)-OnBody(s,u-.01f,phi)).normalized;
                var rise=OnBody(s,u,phi+.01f)-OnBody(s,u,phi-.01f);
                var n=s*Vector3.Cross(rise,across).normalized;
                var up=s*Vector3.Cross(across,n);
                var bind=BodyBind(u);
                Vector3 Out(float angle)=>up*Cos(angle)+across*Sin(angle);
                Vector3 Rim(float t)=>p+radius*(Out(t*2*PI)*.8f+n*.082f);
                Thread(Rim,_=>bind,radius*.186f,Deep(a),Mid(a),Detail.Inlay,28,0);
                int rays=main?bodyStage+2:3;
                for(int i=0;i<rays;i++)
                {
                    float angle=2*PI*i/rays;
                    var d=Out(angle);
                    var seat=p+n*.031f+radius*.58f*d;
                    var sweep=radius*(n*(main?1.51f:1.21f)+d*1.17f);
                    if(seat.y+sweep.y<.241f)sweep.y=.241f-seat.y;
                    PlumeEdge(a,bodyStrength,seat,n,sweep,Out(angle+PI*.5f),
                        radius*.523f,bind,angle+j,main && i==0);
                }
                Jewel(p+n*(.283f*radius),new Vector3(.714f,.714f,.638f)*radius,
                    bind,a,Quaternion.LookRotation(n,up),j);
            }
        }

        // The chitin shell breaks at the existing grooves of the abdomen.
        // Older rings are nearer the thorax. Reveal the tail ring first.
        void Abdomen(int s)
        {
            float size=bodyScale;
            float spacing=ringPitch;
            float rearRing=shapedRings?segmentRoot+(genes[Modifier.Segments]-.5f)*spacing:
                (Floor(BodyZ(.95f)/spacing-.5f)+.5f)*spacing;
            if(shapedRings)
            {
                while(rearRing>BodyZ(.99f))rearRing-=spacing;
                size*=Min(1,spacing/Genome.RingPitch);
            }
            int count=Min(bodyStage,1+Max(0,FloorToInt((rearRing-BodyZ(.31f))/spacing)));
            for(int i=0;i<count;i++)
            {
                float u=(rearRing-i*spacing-bodyStart)/bodySpan;
                float Angle(float t)=>Lerp(1.53f,HasLegs?.061f:-.322f,t);
                float Z(float t)=>u+.058f*size*Sin(PI*t)/bodySpan;
                Vector3 Shell(float t)
                {
                    float lift=.086f*size*Sin(PI*t);
                    return OnBody(s,Z(t),Angle(t),lift+.009f);
                }
                Skin At(float t)=>BodyBind(Z(t));
                if(bodyElement==Aspect.Fire)BodyBlade(t=>Shell(1-t),t=>At(1-t),Vector3.forward,.134f*size,i);
                else BodyBlade(Shell,At,Vector3.forward,.133f*size,i);
                if(i>0)continue;
                float at=Z(.32f);
                var tip=Shell(.32f);
                Vector3 Spur(float t)=>tip+size*new Vector3(s*.225f*t,.19f*Sin(2.7f*t),.471f*t);
                BodyBlade(Spur,_=>BodyBind(at),Vector3.up,.113f*size,i+.76f,true);
                if(bodyElement==Aspect.Bloom && bodyStage>=3)
                    Daisy(tip,RadialNormal(s,.72f),.146f*size,BodyBind(at),s);
                BodyVapour(s,Spur(.74f),BodyBind(at),size*.62f);
            }
        }
    }
}
