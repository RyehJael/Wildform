using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // These attachments are already in fitted space. Keep a separate
        // origin for each so a new upgrade can unfold on a moving limb.
        System.Collections.Generic.List<(Branch part,int rank,int first,int last,Vector3 mount)> limbDetails;

        void LimbDetail(Branch part,int start,Vector3 mount,int rank=1)
        {
            limbDetails??=new();
            limbDetails.Add((part,rank,start,mesh.Count,mount));
        }

        bool GrowLimbDetails(Creature previous,Vector3[] delta)
        {
            if(limbDetails==null)return false;
            bool added=false;
            foreach(var piece in limbDetails)
            {
                if(previous.genes[piece.part]>=piece.rank)continue;
                for(int i=piece.first;i<piece.last;i++)
                    delta[i]=(piece.mount-mesh.Position(i))*.963f;
                added=true;
            }
            return added;
        }

        // A short, dense undercoat above a broad pad, or a longer flowing
        // skirt behind a hoof. Every lock starts inside the fitted ankle.
        void FootFringe(Vector3 origin,Quaternion frame,float size,int joint,float ankle,float rank,bool snow)
        {
            Vector3 At(Vector3 p)=>origin+frame*p*size;
            float fullness=.34f+.66f*rank;
            for(int layer=0;layer<2;layer++)
            {
                int count=(snow?13:15)-4*layer;
                for(int j=0;j<count;j++)
                {
                    float angle=2*PI*(j+layer*.53f)/count;
                    var ray=new Vector3(Sin(angle),0,Cos(angle));
                    var tangent=new Vector3(ray.z,0,-ray.x);
                    float noise=Sin(j*7.61f+layer);
                    float brightness=.5f+.5f*Sin(j*4.18f+layer);
                    float rear=Clamp01(ray.z);
                    float outer=snow?1.219f+.237f*fullness:Max(.841f,Min(.987f,ankle))+.336f*fullness;
                    float sweep=(snow?.149f:.267f)*fullness;
                    float fall=snow?.571f+.194f*fullness:.624f+.432f*fullness;
                    float crown=snow?1.043f+.45f*Nap:1.173f+.164f*rank;
                    float parting=snow?.115f*layer:.201f*layer+.153f*brightness*rear;
                    var root=ray*(ankle*(snow?.58f:.663f))+Vector3.up*(crown-.119f+parting);
                    var tip=ray*(outer+.066f*noise-.096f*layer);
                    tip.z*=snow?.805f:1;
                    tip.z+=snow?-.086f:sweep*rear+.081f*fullness;
                    tip.z=Min(1.492f,tip.z);
                    tip.x+=ray.x*.058f*fullness;
                    tip.y=crown-fall+.091f*noise+layer*.285f;
                    // The front of a paw has room for a high crest behind the toes.
                    if(snow)
                    {
                        tip.y+=(.653f-.28f*Nap)*Max(0,-ray.z)-.413f*Nap;
                        root.y-=Nap*(.033f+.071f*layer);
                        tip.z-=Nap*.416f*Max(0,-ray.z);
                    }
                    var a=Vector3.Lerp(root,tip,.41f)+Vector3.up*(.163f+layer*.072f)+ray*.151f;
                    var b=Vector3.Lerp(root,tip,.766f)+tangent*(noise*.176f)+Vector3.up*.08f;
                    if(!snow)b.z+=.122f*Sin(angle*2+.73f)*rank;
                    tip+=tangent*(noise*.064f);
                    float width=(snow?.329f+.043f*Nap:.26f)*(.86f+.14f*fullness);
                    var pearl=Mix(Colors.Belly,Colors.Base,.167f);
                    int first=mesh.Count;
                    float undercoat=snow?Nap:0;
                    mesh.Tube(t=>At(Curve(root,a,b,tip,t)),
                        t=>new Vector2(1,snow?.643f-.26f*undercoat:.477f)*(width*size*Pow(1-t,.54f)*
                            (1+.35f*Sin(t*PI))*(1-undercoat*(1-Ease(0,.59f,t)))),
                        t=>Mix(Mix(HairTone(t,brightness),pearl,snow?.46f+.51f*t:.22f*brightness),
                            Colors.Base,undercoat*(.98f-.737f*t)),
                        _=>joint,snow && Nap>0?Finish.Down:Finish.Hair,9,9,frame*tangent,.053f);
                    LimbDetail(snow?Branch.SnowPaws:Branch.Fetlocks,first,At(root));
                }
            }
        }

        void GraspingDigits(Vector3 origin,Quaternion frame,float size,int joint,int side,float rank,
            Color skin,Color pad)
        {
            Vector3 At(Vector3 p)=>origin+frame*p*size;
            var dark=Mix(Colors.Ink,skin,.38f);
            var flesh=Mix(Colors.Belly,pad,.44f);
            for(int i=0;i<4;i++)
            {
                float lane=i-1.5f;
                float outer=Abs(lane)-.5f;
                var start=new Vector3(.377f*lane,.469f,-.483f);
                var end=new Vector3(lane*(.562f+.125f*rank),.239f,
                    -1.627f-.435f*rank+.321f*outer+.055f*side*lane);
                var direction=end-start;
                var across=Vector3.Cross(direction,Vector3.up).normalized;
                Vector3 Finger(float t)
                {
                    var p=Vector3.Lerp(start,end,t);
                    p.y+=(.121f+.151f*rank)*Sin(PI*t);
                    p.x+=.074f*lane*Sin(PI*t);
                    return At(p);
                }
                mesh.Tube(Finger,t=>new Vector2(1,.957f)*(size*(.255f-.062f*t+.029f*Cos(4*PI*t))*
                    Sqrt(1-.944f*Pow(InverseLerp(.917f,1,t),2))),
                    t=>Mix(Mix(skin,dark,.348f*Sin(PI*t)),flesh,Ease(.687f,1,t)),_=>joint,
                    Finish.Foot,16,12,frame*across);
                // A rounded fingertip wraps the upper edge of its tactile pad.
                var at=At(new Vector3(end.x,.143f,end.z));
                mesh.Oval(at+Vector3.up*(.101f*size),new Vector3(.223f,.193f,.246f)*size,
                    flesh,joint,Finish.Foot,frame,12,8);
                mesh.Oval(at,new Vector3(.235f,.143f,.265f)*size,pad,joint,Finish.Velvet,frame,12,8);
                if(Power(Trait.Paws)>0)
                    NailCrest(genes.AspectOf(Trait.Paws),Power(Trait.Paws),joint,
                        At(new Vector3(end.x,0,end.z)),frame,.204f*size,.242f*size,.434f*size,false,i);
            }

            // The thumb is medial in the local frame of each individual foot.
            float inward=-side;
            float x=1.104f+.316f*rank;
            var p0=At(new Vector3(inward*.54f,.661f,.025f));
            var p1=At(new Vector3(inward*x,.71f,.392f));
            var p2=At(new Vector3(inward*(x+.186f),.389f,-.126f));
            var p3=At(new Vector3(inward*(x-.076f),.235f,-.314f-.298f*rank));
            int thumb=mesh.Count;
            mesh.Tube(t=>Curve(p0,p1,p2,p3,t),t=>Vector2.one*
                (size*(.332f-.115f*t+.033f*Sin(PI*t*3))*(1-.685f*Ease(.88f,1,t))),
                t=>Mix(skin,flesh,Ease(.436f,.93f,t)),_=>joint,Finish.Foot,18,14,Vector3.up);
            mesh.Oval(p3-Vector3.up*size*.066f,new Vector3(.24f,.167f,.231f)*size,pad,
                joint,Finish.Velvet,frame,14,8);
            LimbDetail(Branch.GrippingPaws,thumb,p0);
        }

        void SuctionCup(Vector3 center,Vector3 tangent,Vector3 normal,float width,float length,Skin skin,
            Aspect element,float power)
        {
            var across=Vector3.Cross(tangent,normal).normalized;
            var along=Vector3.Cross(normal,across);
            var pearl=Mix(Colors.Belly,Colors.Glow,.324f);
            var inside=Mix(Colors.Ink,Colors.Accent,.21f);
            // Turn the lip back into the cavity. Under oblique light the
            // recessed center is visibly below its projecting rim.
            const int sides=12;
            int first=mesh.Count;
            void Ring(float radius,float height,Color color)
            {
                int begin=mesh.Count;
                for(int i=0;i<sides;i++)
                {
                    float a=2*PI*i/sides;
                    // The recessed cavity stays open. Only its rolled lip
                    // flares into petals, prisms, sun rays or scallops.
                    float profile=element switch {
                        Aspect.Bloom=>.373f*Cos(5*a),Aspect.Frost=>.438f*Cos(3*a),
                        Aspect.Sun=>.633f*Cos(6*a),Aspect.Fire=>.552f*Sin(4*a+.8f),
                        Aspect.Moon=>.672f*Sin(a),Aspect.Storm=>.512f*Sin(3*a),
                        _=>0
                    };
                    float flare=power*profile*Ease(.09f,.6f,height);
                    var p=center+normal*(width*(height+flare))+
                        (across*(width*Cos(a))+along*(length*Sin(a)))*(radius*(1+.468f*flare));
                    if(element!=Aspect.None && height>.09f)
                        color=Mix(Deep(element),Light(element),Ease(.013f,.876f,height+flare));
                    mesh.Point(p,color,skin,Finish.Enamel);
                }
                if(begin!=first)mesh.Band(begin-sides,sides);
            }
            Ring(.692f,-.516f,Colors.Accent);
            Ring(.86f,.097f,Colors.Belly);
            Ring(1,.347f,pearl);
            Ring(.919f,.584f,pearl);
            Ring(.602f,.607f,Colors.Belly);
            Ring(.514f,.481f,inside);
            Ring(.319f,.117f,Shade(inside,.497f));
            int core=mesh.Point(center+normal*(width*.052f),Shade(inside,.478f),skin,Finish.Enamel);
            for(int i=0;i<sides;i++)mesh.Tri(core,core-sides+i,core-sides+(i+1)%sides);
            if(element!=Aspect.None)DetailRange(first,Detail.Blossom);
        }

        void HookedBarb(Vector3 center,Vector3 tangent,Vector3 normal,float radius,float rank,Skin skin,
            Aspect element,float power)
        {
            var across=Vector3.Cross(tangent,normal).normalized;
            float reach=radius*(.859f+1.274f*rank);
            var root=center+normal*(radius*.691f);
            var bend=root+normal*(reach*.571f)+tangent*(radius*.291f);
            var hook=root+normal*reach-tangent*(radius*.318f);
            var tip=hook-tangent*(reach*.517f)-normal*(radius*.154f);
            var baseColor=Mix(Colors.Accent,Colors.Ink,.68f);
            if(element!=Aspect.None)
            {
                Vector3 Thorn(float t)
                {
                    float bow=element switch {
                        Aspect.Storm=>.53f*Sin(8*t),Aspect.Frost=>.217f*t,Aspect.Fire=>.436f*Sin(4*t),
                        Aspect.Moon=>-.739f*Sin(PI*t),Aspect.Sun=>-.416f*t,_=>-.274f*Sin(5*t)
                    };
                    return Curve(root,bend,hook,tip,t)+power*t*radius*(normal*.643f*t+tangent*bow);
                }
                if(element==Aspect.Fire)Blaze(Thorn,_=>skin,across,radius*.545f,power,rank,0,false);
                else Vane(element,Thorn,_=>skin,across,radius*.781f,radius*.41f,power,rank,0,false,null,14,8);
                return;
            }
            mesh.Tube(t=>Curve(root,bend,hook,tip,t),
                t=>new Vector2(.69f,1)*(radius*.674f*Pow(1-t,.809f)),
                t=>Mix(baseColor,Bone,Ease(.169f,.796f,t)),_=>skin,Finish.Enamel,11,9,across,.054f);
        }

        void LegPlates(Limb l,Vector3 outside,float rank)
        {
            var across=Vector3.Cross(outside,Vector3.up);
            int count=4;
            var shell=Mix(Colors.Accent,Colors.Ink,.396f);
            var lip=Mix(Colors.Glow,Colors.Belly,.217f);
            var aspect=genes.AspectOf(Trait.Crawler);
            int level=genes.AspectRank(Trait.Crawler);
            float power=Power(Trait.Crawler);
            for(int i=0;i<count;i++)
            {
                float row=i/(float)(count-1);
                float from=Lerp(.024f,.628f,row);
                float width=l.radius*(1.273f+.702f*rank)*(1-.302f*row);
                float T(float t)=>from+t*(.226f+.069f*rank);
                Vector3 Plate(float t)
                {
                    var p=Vector3.Lerp(l.knee,l.hock,T(t));
                    return p+outside*(width*(.179f+.288f*t+.238f*Sin(PI*t)));
                }
                float Profile(float t)=>.363f+.589f*Ease(0,.389f,t)+.192f*Ease(.54f,.811f,t)-
                    .611f*Ease(.82f,1,t);
                int first=mesh.Count;
                // Harden the outer lip near the tarsus first, then replace
                // the overlapping plates up the tibia towards the knee.
                if(level>0 && (level>=3 || i>=count-level))
                {
                    Vector3 Ridge(float t)
                    {
                        float bend=aspect switch {
                            Aspect.Moon=>.33f*Sin(PI*t),Aspect.Fire=>.147f*Sin(7*t+i),
                            Aspect.Storm=>.19f*Sin(11*t),Aspect.Bloom=>-.172f*t*t,
                            Aspect.Sun=>.315f*t,_=>.196f*t
                        };
                        return Plate(t)+outside*width*(.071f+power*(bend+.439f*t*t));
                    }
                    Skin Joint(float t)=>LinkSkin(l,(1+T(t))/3);
                    float Scale(float t)=>Profile(t)*(1-Ease(.694f,1,t));
                    Vane(aspect,Ridge,Joint,across,width*1.116f,width*.582f,power,i,0,false,
                        Scale,16,aspect==Aspect.Frost?8:12);
                    if(level>=4)
                    {
                        Vector3 Keel(float t)=>Ridge(t)+outside*width*.497f*Scale(t);
                        if(aspect==Aspect.Fire)Blaze(t=>Keel(1-t)+outside*width*t*.298f,
                            t=>Joint(1-t),across,width*.366f,power,i,0,false);
                        else Thread(Keel,Joint,width*.091f,Mid(aspect),Light(aspect),
                            aspect==Aspect.Storm?Detail.Bolt:Detail.Inlay,14,.778f,i);
                    }
                    LimbDetail(Branch.ArmoredLegs,first,Plate(.38f));
                    continue;
                }
                mesh.Tube(Plate,t=>new Vector2(.921f,.679f)*(width*Profile(t)),
                    t=>Mix(shell,Colors.Ink,row*.534f),t=>LinkSkin(l,(1+T(t))/3),
                    Finish.Enamel,11,12,across,0,(t,a)=>
                    {
                        var shade=Mix(shell,Colors.Ink,row*.386f+.312f*Abs(Cos(a)));
                        var ridge=Mix(shade,Colors.Base,.469f*Pow(Abs(Sin(a)),8));
                        return Mix(ridge,lip,.805f*Ease(.698f,.79f,t)*(1-Ease(.841f,.944f,t)));
                    });
                LimbDetail(Branch.ArmoredLegs,first,Plate(.38f));
            }
        }

        void ForelegScythe(Limb l,Vector3 outside,float rank)
        {
            var direction=Vector3.Lerp(outside,Vector3.back,.389f).normalized;
            var across=Vector3.Cross(direction,Vector3.up);
            float extent=(.366f+.647f*rank)*LimbScale;
            float width=(.092f+.119f*rank)*LimbScale;
            var root=Vector3.Lerp(l.knee,l.hock,.234f);
            var a=root+direction*(.381f*extent)+Vector3.up*(.174f*extent);
            var b=root+direction*(1.045f*extent)+Vector3.up*(.059f*extent);
            var tip=root+direction*extent-Vector3.up*(.419f*extent);
            tip.y=Max(tip.y,l.ankle.y+.207f*LimbScale);
            var edge=Mix(Bone,Colors.Glow,.339f);
            var dark=Mix(Colors.Ink,Colors.Accent,.33f);
            Vector3 Edge(float t)=>Curve(root,a,b,tip,t);
            Skin joint=LinkSkin(l,1.234f/3);
            int first=mesh.Count;
            var aspect=genes.AspectOf(Trait.Crawler);
            int level=genes.AspectRank(Trait.Crawler);
            float power=Power(Trait.Crawler);
            float join=level==0?1:level==1?.773f:level==2?.473f:.129f;
            float Breadth(float t)=>width*(.497f+.806f*Sin(PI*t))*Pow(1-t,.694f);
            mesh.Tube(t=>Edge(t*join),t=>new Vector2(.306f,1)*Breadth(t*join),
                t=>Mix(dark,edge,t*join),_=>joint,Finish.Enamel,23,12,across,0,
                (t,f)=>Mix(Mix(dark,Colors.Accent,.711f*t*join),edge,
                    Max(Ease(.648f,1,t*join),Ease(.701f,.93f,Abs(Sin(f))))));
            float U(float t)=>Lerp(join*.91f,1,t);
            Vector3 Sickle(float t)
            {
                float bow=aspect switch {
                    Aspect.Moon=>1.129f*Sin(PI*t),Aspect.Bloom=>.439f*Sin(5*t),
                    Aspect.Storm=>.408f*Sin(14*t),Aspect.Fire=>.511f*Sin(8*t),
                    Aspect.Sun=>.26f*t,_=>.448f*t
                };
                return Edge(U(t))+power*width*(direction*t*.634f+Vector3.up*bow);
            }
            if(level>0)
            {
                Vane(aspect,Sickle,_=>joint,Vector3.up,width,width*.37f,power,0,0,false,
                    t=>Breadth(U(t))/width,26,aspect==Aspect.Frost?8:14);
                Vector3 Spine(float t)=>Sickle(t)+Vector3.up*Breadth(U(t))*.878f;
                if(aspect==Aspect.Fire)Blaze(Spine,_=>joint,across,width*power*.55f,power,0,2,false);
                else Thread(Spine,_=>joint,width*power*.119f,Mid(aspect),Light(aspect),
                    aspect==Aspect.Storm?Detail.Bolt:Detail.Inlay,21,.996f);
            }
            // A shorter row of teeth follows the concave cutting edge.
            for(int i=0;i<3;i++)
            {
                float t=.183f+i*.137f;
                var start=level>=3?Sickle(InverseLerp(join*.91f,1,t)):Edge(t);
                var p=start-Vector3.up*width*.536f;
                var bevel=p-Vector3.up*(width*.785f);
                if(level>=3)
                {
                    var tooth=bevel+direction*(width*.425f)-Vector3.up*(width*.21f);
                    Vane(aspect,u=>Curve(start,bevel,tooth,u),_=>joint,direction,
                        width*.318f,width*.171f,power,i,0,false,u=>1-u,9,8);
                    continue;
                }
                mesh.Stem(p,bevel,bevel+direction*(width*.425f)-Vector3.up*(width*.21f),
                    width*.29f,0,dark,edge,joint,Finish.Enamel,7,8);
            }
            LimbDetail(Branch.BladeLegs,first,root);
        }
    }
}
