using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        static float Fluting(Aspect a,float t,float angle)
        {
            return a switch {
                Aspect.Fire=>.173f*Sin(angle*3-7*t)*Sin(PI*t)+.061f*Cos(7*angle-4*t),
                Aspect.Frost=>.129f*Cos(6*angle)+.071f*Cos(6*PI*t),
                Aspect.Bloom=>.158f*Sin(3*angle+t*9.56f),
                Aspect.Storm=>.121f*Cos(4*angle-11*t)+.078f*Sin(15*t),
                Aspect.Moon=>.189f*Cos(2*angle+4*t),
                Aspect.Sun=>.112f*Cos(8*angle)+.084f*Sin(5*PI*t),
                _=>0
            };
        }

        // Follow the existing loft all the way around each joint. The
        // attachment and its border use the same ring and the same skin.
        void WalkingAspect(Limb limb,Trait part,int first,int sides,int rings)
        {
            if(genes.Equipped(Slot.Skin) is Trait coat && genes.AspectRank(coat)>0)
                LimbCoat(limb,coat,first,sides,rings);
            var a=genes.AspectOf(part);
            if(a==Aspect.None)return;
            int rank=genes.AspectRank(part);
            float k=Power(part),spread=(rank-1)*.25f;
            bool column=part==Trait.Pillars, spring=part==Trait.Haunches, stilt=part==Trait.Stilts;
            bool low=Has(Branch.Sprawl);
            float joint=column?.858f:spring?low?.592f:.628f:stilt?.657f:.849f;
            float length=limb.root.y-limb.ankle.y;
            float sign=limb.side;
            float scale=Min(limb.radius,Max(.036f,length*(column?.4f:.24f)));
            float phase=limb.hind?1.27f:.32f;
            var outwards=Vector3.right*sign;
            Skin Bind(float u)=>LinkSkin(limb,u);

            Vector3 Ring(float t,float theta)
            {
                float h=Clamp01(t)*rings;
                int j=Min(rings-1,(int)h);
                float lane=Repeat(theta/(2*PI),1)*sides;
                int col=Min((int)lane,sides-1);
                Vector3 At(int row)
                {
                    int band=first+row*sides;
                    return Vector3.Lerp(mesh.Position(band+col),mesh.Position(band+(col+1)%sides),lane-col);
                }
                return Vector3.Lerp(At(j),At(j+1),h-j);
            }
            Vector3 Normal(float u,float theta)=>(Ring(u,theta)-Ring(u,theta+PI)).normalized;

            // Fold a lip out of one face of the pastern. Wide columns have
            // a protective front edge. Runners keep a bare shin with the
            // feathers set behind it, and jumpers carry them on the flank.
            var facing=(outwards+Vector3.forward*(column?-.49f:spring?.047f:stilt?.92f:1.12f)).normalized;
            int bays=column?8:stilt?4:spring?5:6;
            int around=bays*(a==Aspect.Frost?6:10);
            int start=mesh.Count;
            float reach=column?.146f:spring?.109f:stilt?.061f:.088f;
            float lower=joint+(.024f+.032f*spread);
            float upper=joint-reach*(.227f+.773f*spread);
            float crown=scale*.231f*(.41f+.59f*spread);
            const int steps=12;
            for(int i=0;i<=steps;i++)
            {
                float h=i/(float)steps;
                int firstRing=mesh.Count;
                for(int j=0;j<around;j++)
                {
                    float theta=j*Tau/around;
                    float pitch=(a==Aspect.Bloom?.38f:a==Aspect.Sun?-.22f:0)*h*sign*spread;
                    float bay=Repeat((theta+pitch)*bays/Tau+.5f,1)*2-1;
                    float edge=Abs(bay);
                    float crest=a switch {
                        Aspect.Fire=>.64f+.25f*Cos(3*bay)+.087f*Sin(theta*4*sign),
                        Aspect.Frost=>.97f-.32f*edge,Aspect.Bloom=>1-.468f*edge*edge,
                        Aspect.Storm=>.74f+.16f*Cos(PI*bay),Aspect.Moon=>.68f+.29f*edge*edge,
                        _=>.967f-.413f*edge
                    };
                    float top=Lerp(joint,upper,crest);
                    float exposure=Vector3.Dot(Normal(joint,theta),facing);
                    float section=Ease(Lerp(.141f,column?-.61f:-.15f,spread),.746f,exposure);
                    float station=Lerp(joint,Lerp(lower,top,h),.66f+.34f*section);
                    float rib=a is Aspect.Sun or Aspect.Frost ? 1-edge : 1-edge*edge;
                    float lip=Sin(PI*h)*(.28f+.48f*h+.43f*rib)+.355f*Ease(.68f,.92f,h);
                    lip-=.22f*(1-Ease(0,.16f,h))+.611f*Ease(.92f,1,h);
                    lip=Lerp(-.51f,lip,section);
                    var p=Ring(station,theta)+Normal(station,theta)*(crown*lip);
                    Color outer=a==Aspect.Fire?Hex(0x571e2b):Mid(a);
                    var c=Mix(Deep(a),outer,.26f+.54f*rib+.27f*h);
                    float trim=Ease(.74f,.9f,h)+.53f*Ease(.74f,.98f,edge)*h;
                    if(a==Aspect.Bloom)trim+=.39f*Ease(.21f,.02f,edge);
                    if(a==Aspect.Fire)trim+=.66f*Ease(.71f,.99f,edge);
                    mesh.Point(p,Mix(c,Light(a),trim),Bind(station),Finish.Enamel,bay,lip,h);
                }
                if(i>0)mesh.Band(firstRing-around,around,true);
            }
            DetailRange(start,Detail.Blossom);

            // Short, stout columns carry a row of overlapping scales.
            // A stilt grows two high flight spurs. Striders fan the fetlock
            // back into a wing, while spring legs sweep up the quadriceps.
            int count=column?5:stilt?2:spring?limb.hind?3:2:4;
            float span=Min(scale*(column?1.11f:spring?2.73f:stilt?3.71f:2.63f),
                length*(column?.313f:spring?.367f:stilt?.336f:.289f));
            span*=.354f+.646f*spread;
            float radius=scale*(.368f+.632f*spread);
            for(int j=0;j<count;j++)
            {
                float f=j/(float)(count-1);
                float angle=column?Lerp(-1.855f,1.089f,f):stilt?.36f+.96f*f:
                    spring?Lerp(-.82f,.612f,f):Lerp(.14f,1.42f,f);
                float theta=sign>0?angle:PI-angle;
                // The low stance uses a transported tube with a forward seam.
                if(low)theta=angle-sign*.52f*PI;
                float u=column?Lerp(lower,upper,.52f):joint+(f-.5f)*(spring?.124f:.044f)*spread;
                var axis=Normal(u,theta);
                var root=Ring(u,theta)+axis*(.172f*crown);
                float blade=column?(j%2==0?1:.76f):spring?1-.33f*f:
                    stilt?1-.39f*f:.493f+.592f*f;
                float longAxis=span*blade;
                float w=radius*(column?.454f:spring?.547f:stilt?.483f:.432f);
                float turn=column?0:stilt?.54f+f*.45f:spring?(limb.hind?.77f:.39f):.994f;
                Vector3 away=column?axis:Vector3.Lerp(axis,outwards,.457f).normalized;
                Vector3 run=Vector3.forward*turn;
                if(spring && !limb.hind)run*=.71f;
                if(low)run=outwards*.5f+Vector3.forward*.17f;
                float rise=column?.83f:spring?1.04f:stilt?.818f-.249f*f:.886f-.592f*f;
                var along=run+Vector3.up*rise;
                // Wrap the wide edge across the shin rather than through it.
                var across=column?new Vector3(-Sin(theta),0,Cos(theta)):
                    Vector3.Cross(outwards,along).normalized;
                float localPhase=phase+j*1.56f;
                Vector3 Path(float t)
                {
                    float sweep=a switch {
                        Aspect.Bloom=>.277f*Sin(t*PI),Aspect.Frost=>.11f*t,
                        Aspect.Moon=>-.44f*Sin(PI*t)+.21f*t*t,
                        Aspect.Fire=>.241f*t*Sin(6*t+localPhase),
                        _=>.071f*Sin(PI*t)
                    };
                    var direction=along*t+away*(.267f*t+.102f*Sin(PI*t));
                    if(a==Aspect.Fire)direction+=Vector3.up*(.39f*t*t);
                    var p=root+longAxis*(direction+(column?away:across)*sweep);
                    if(spring)
                    {
                        // Stay outside the moving hamstring. Its width can
                        // more than double between the hock and the thigh.
                        float at=Max(.344f,u-.229f*spread*t);
                        var contact=Ring(at,theta);
                        if(!low)p.x=sign*Max(p.x*sign,contact.x*sign+.08f*w*t);
                    }
                    return p;
                }
                Skin SkinAt(float t)=>Bind(spring && !low?u-.19f*spread*t:u);
                if(a==Aspect.Fire)
                {
                    Blaze(Path,SkinAt,across,w*.949f,k,localPhase,rank>=4 && !column?1:0,false);
                }
                else if(a==Aspect.Storm)
                {
                    Vector3 Bolt(float t)
                    {
                        float bend=t<.41f?t/.41f:t<.54f?1-1.79f*(t-.41f)/.13f:-.79f+.79f*(t-.54f)/.46f;
                        return Path(t)+across*(bend*w*.903f);
                    }
                    Cloud(root+away*.22f*w,new Vector3(1.36f,1.086f,1.31f)*w,SkinAt(0),localPhase,k);
                    if(rank>=2 && (!column || j%2==0))
                    {
                        Vane(a,Bolt,SkinAt,across,w*.522f,w*.48f,k,0,0,false,t=>1-t,16,8);
                        Thread(t=>Bolt(t)+away*w*.391f*(1-t),SkinAt,w*.256f,Mid(a),Light(a),Detail.Bolt,21,.93f,localPhase);
                    }
                }
                else
                {
                    float width=w*(a==Aspect.Bloom?1.17f:a==Aspect.Moon?.814f:1);
                    Vane(a,Path,SkinAt,across,width,w*(a==Aspect.Frost?.772f:.372f),k,
                        localPhase,0,a==Aspect.Moon && !column,null,18,a==Aspect.Frost?8:12);
                    if(a==Aspect.Moon || a==Aspect.Sun)
                    {
                        Vector3 Edge(float t)=>Path(t)+away*w*(.36f*Sin(PI*t));
                        Thread(Edge,SkinAt,w*.118f,Mid(a),Light(a),Detail.Inlay,17,.906f);
                    }
                }
            }
            if(rank<3)return;
            float gem=column?-.46f:spring?-.31f:.19f;
            float front=sign>0?gem:PI-gem;
            if(low)front=-sign*.5f*PI;
            var outward=Normal(joint,front);
            var mount=Ring(joint,front)+outward*crown*.65f;
            if(a==Aspect.Bloom)
                Daisy(mount,outward+Vector3.up*.39f,radius*(column?.56f:.89f),Bind(joint),phase,6);
            else if(a==Aspect.Moon)
                Jewel(mount,Vector3.one*radius*(column?.283f:.48f),Bind(joint),a);
        }

        // A radial leg keeps its planted tarsus. Transform the knuckle
        // first, the long outer link second and the upper arch last.
        void AspectLinks(Limb limb,Trait part)
        {
            var element=genes.AspectOf(part);
            float k=Power(part);
            int stage=genes.AspectRank(part);
            bool fine=part==Trait.Filaments;
            var face=fine?limb.outward:Vector3.Lerp(limb.outward,Vector3.right*limb.side,.31f).normalized;
            var side=Vector3.Cross(face,Vector3.up);
            float r=limb.radius;
            float width=r*(fine?.896f+1.34f*k:.827f+.452f*k);
            var rotation=Quaternion.LookRotation(face,Vector3.up);
            float phase=limb.side+(limb.hind?1.17f:0);

            void Hinge(Vector3 center,int bone,float scale)
            {
                if(element==Aspect.Storm) Cloud(center,Vector3.one*scale,bone,phase,k);
                else if(element==Aspect.Bloom)
                {
                    if(stage>=3)Daisy(center,face+.71f*Vector3.up,scale*1.13f,bone,phase);
                    else Jewel(center,new Vector3(.89f,1.16f,.804f)*scale,bone,element,rotation);
                }
                else
                {
                    Jewel(center,Vector3.one*scale*.89f,bone,element,rotation);
                    if(element==Aspect.Sun)
                        Thread(t=>center+scale*(.61f*face+(.94f+.19f*Cos(6*Tau*t))*
                            (side*Cos(Tau*t)+Vector3.up*Sin(Tau*t))),
                            _=>bone,scale*.16f,Mid(element),Light(element),Detail.Gilt,36,0);
                    if(element==Aspect.Moon)
                        Thread(t=>center+scale*(.61f*face+.83f*(side*Cos(Tau*t)+Vector3.up*Sin(Tau*t))),
                            _=>bone,scale*.138f,Mid(element),Light(element),Detail.Inlay,23,0);
                }
            }
            Hinge(limb.knee,limb.lower,width*1.27f);
            Hinge(limb.hock,limb.heel,width*.816f);
            if(stage<2)return;
            for(int i=0;i<2;i++)
            {
                if(i==0 && stage<4)continue;
                if(i==1 && !fine && Has(Branch.ArmoredLegs))continue;
                var start=i==0?limb.knee:limb.hock;
                var end=i==0?limb.root:limb.knee;
                var outward=i==0?Vector3.up:face;
                bool cover=!fine && i==0;
                float size=width*(cover?.777f:fine?.947f:1.062f);
                float span=cover?.69f:1;
                Skin Along(float t)=>LinkSkin(limb,(i+1-t*span)/3);
                Vector3 Rod(float t)
                {
                    float bow=element switch {
                        Aspect.Moon=>1.36f,Aspect.Bloom=>.517f*Sin(5*t),
                        Aspect.Storm=>1.13f*(Abs(Repeat(t*3.57f,1)*2-1)*2-1),
                        Aspect.Fire=>.446f*Sin(9*t+phase),_=>0
                    };
                    var p=Vector3.Lerp(start,end,t*span);
                    float lift=cover?.619f+.374f*t:.24f;
                    return p+outward*size*(Sin(PI*t)*(lift+bow*k)+(cover?.48f:0));
                }
                if(element==Aspect.Fire)Blaze(Rod,Along,side,size*.86f,k,phase,stage>=4?2:1,false);
                else if(element==Aspect.Storm)
                {
                    Thread(Rod,Along,size*.706f,Deep(element),Mid(element),Detail.Blossom,32,.39f,phase);
                    var flash=(face*.74f+Vector3.up*.3f-Vector3.forward*.49f).normalized;
                    Thread(t=>Rod(t)+flash*(size*.608f*(1-.39f*t)),Along,
                        size*.246f,Mid(element),Light(element),Detail.Bolt,32,.48f,phase);
                }
                else if(element==Aspect.Bloom)
                {
                    for(int n=0;n<2;n++)
                    {
                        float sign=n*2-1;
                        Vector3 Blade(float t)=>Rod(t)+side*(size*sign*.901f*Sin(PI*t));
                        Vane(element,Blade,Along,outward,size*.932f,size*.488f,k,phase,0,false,null,16,10);
                    }
                }
                else
                {
                    float breadth=element==Aspect.Sun?1.31f:element==Aspect.Frost?1.09f:.886f;
                    Vane(element,Rod,Along,fine?outward:side,size*breadth,size*.773f,k,phase,0,element==Aspect.Moon,
                        element==Aspect.Frost?t=>1-Abs(1-2*t):null,20,12);
                    if(element==Aspect.Moon)
                        Thread(t=>Rod(t)-outward*size*1.893f*Sin(PI*t),Along,size*.183f,
                            Light(element),Mid(element),Detail.Inlay,22,.26f);
                    else if(!fine && stage>=4)
                        Thread(t=>Rod(t)+outward*size*.71f*Sin(PI*t),Along,
                            size*.126f,Light(element),Mid(element),Detail.Inlay,19,.574f);
                }
                if(!cover && element!=Aspect.Storm)
                    Thread(Rod,Along,size*(fine?.394f:.527f),Deep(element),Mid(element),Detail.Inlay,17,.132f);
            }
        }

        // A footless arm ends in an upturned tip. A shod arm keeps its
        // sole and unfurls the same crest just above the wrist.
        void AspectTentacle(Limb limb,Func<float,Vector3> path,Func<float,float> radius,Func<float,Skin> skin,
            Vector3 side,bool shod)
        {
            const Trait part=Trait.Tentacles;
            int stage=genes.AspectRank(part);
            if(stage==0)return;
            var a=genes.AspectOf(part);
            float k=Power(part);
            float r=limb.radius;
            float phase=limb.side+(limb.hind?1.22f:0);
            if(!shod)
            {
                var end=limb.ankle;
                var outDir=limb.outward;
                var handle=end+outDir*r*1.91f;
                var tip=end+outDir*r*2.7f+Vector3.up*r*1.97f;
                float join=Max(.04f,1-1.47f*k);
                Skin Grip(float t)=>new Skin(limb.sole,limb.tip,Ease(.14f,.85f,t));
                Vector3 Tip(float t)=>Curve(end,handle,tip,t);
                mesh.Tube(t=>Tip(t*join),t=>Vector2.one*r*(.553f*(1-Pow(t*join,2))),
                    t=>Mix(Colors.Accent,Colors.Glow,t*join*.67f),t=>Grip(t*join),Finish.Satin,10,12,side);
                float U(float t)=>Lerp(join*.92f,1,t);
                Vector3 Curl(float t)
                {
                    var p=Tip(U(t));
                    float height=a==Aspect.Fire?1.66f:a==Aspect.Bloom?1.143f:a==Aspect.Moon?1.24f:.736f;
                    p+=Vector3.up*r*k*height*t*t;
                    float bend=a switch {
                        Aspect.Storm=>.462f*Sin(10*t),Aspect.Moon=>1.13f*Sin(1.47f*PI*t),
                        Aspect.Frost=>.523f*t,Aspect.Fire=>.25f*Sin(7*t),
                        Aspect.Sun=>.261f*t,_=>-.393f*t
                    };
                    return p+outDir*(r*k*t*bend);
                }
                Skin Hold(float t)=>Grip(U(t));
                float w=r*(.31f+.574f*k);
                if(a==Aspect.Fire)Blaze(Curl,Hold,side,w*.657f,k,phase,1,false);
                else Vane(a,Curl,Hold,side,w,w*.53f,k,phase,0,a==Aspect.Moon,null,20,12);
                Thread(Curl,Hold,w*.352f,Deep(a),Light(a),a==Aspect.Storm?Detail.Bolt:Detail.Inlay,20,.97f);
                if(stage>=4 && a==Aspect.Bloom)Daisy(Curl(.97f),outDir+Vector3.up,w,limb.tip,phase);
                if(stage>=4 && a==Aspect.Storm)Cloud(Curl(.81f),Vector3.one*w,limb.tip,phase,k);
            }
            if(!shod && stage<4)return;
            if(Has(Branch.Suckers) || Has(Branch.BarbedArms))return;
            // Fold the two flanks of the arm into curling dorsal fins.
            int count=stage<3?1:2;
            for(int j=0;j<count;j++)
            {
                float lane=count==1?0:j*2-1;
                float U(float t)=>.863f-(.046f+.55f*k)*t;
                Skin Flex(float t)=>skin(U(t));
                Vector3 Wave(float t)
                {
                    float u=U(t);
                    float swing=a switch {
                        Aspect.Bloom=>.47f*Sin(PI*t*2),Aspect.Storm=>.34f*Sin(16*t),
                        Aspect.Moon=>.49f*Sin(PI*t),Aspect.Sun=>.41f*t,_=>.14f*Sin(PI*t)
                    };
                    float offset=.68f+(.49f+.6f*k)*Sin(PI*.892f*t)+.49f*k*t;
                    return path(u)+radius(u)*(Vector3.up*(offset+lane*swing*.23f)+
                        side*(lane*(.38f+.59f*t)+swing*k));
                }
                float w=r*(.189f+.442f*k);
                if(a==Aspect.Fire)Blaze(Wave,Flex,side,w,k,j,1,false);
                else Vane(a,Wave,Flex,side,w,.571f*w,k,j,0,a==Aspect.Moon);
            }
        }
    }
}
