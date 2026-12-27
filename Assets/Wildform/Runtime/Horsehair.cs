using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly System.Collections.Generic.List<(int joint,float station,int side,int bend,int tip)> maneLocks=new();

        void AnimateLocks()
        {
            float speed=walk*run+air;
            float room=HasSlot(Slot.Sides)?.392f:1;
            room*=1+genes[Modifier.HairFlow]*.041f;
            // Adjacent facets share an edge. As they fuse, the curtain
            // follows the neck with less independent swing at the seam.
            if(genes.AspectBranchOf(Trait.FlowMane)==AspectBranch.Glacier)
                room*=1-.167f*genes.AspectBranchRank(Trait.FlowMane);
            float swing=room*Ease(.4f,1,L(Trait.FlowMane));
            // Longer tresses have more leverage. Slow the ripple and limit
            // angular excursion while retaining a longer arc at the tips.
            float inertia=Sqrt(Max(1,genes.Scale(Modifier.HairLength)));
            swing/=inertia;
            foreach(var group in maneLocks)
            {
                float delay=2.56f*group.station+.172f*group.side;
                float weight=group.bend<0?0:swing;
                float wind=(2.47f-.73f*weight)*age/inertia-delay;
                float breeze=Sin(wind);
                float flick=walk*Sin(gait-delay)+air*Sin(wingAngle-delay);
                float pitch=room*(-2.46f+1.54f*breeze-4.26f*walk-10.7f*speed+4.89f*flick);
                pitch=Lerp(pitch,-.54f+2.34f*breeze-3.31f*walk-6.73f*speed+3.06f*flick,weight);
                bones[group.joint].localRotation=Quaternion.Euler(pitch,
                    room*(1.67f*breeze+2.71f*flick),group.side*room*(2.37f*speed+1.236f*breeze));
                if(group.bend<0)continue;
                // The crest follows the neck. A ripple then travels through
                // the hanging curl and finally out through its lighter tip.
                Quaternion Ripple(float lag,float amplitude)
                {
                    float flutter=Sin(wind-lag);
                    float stride=walk*Sin(gait-delay-lag)+air*Sin(wingAngle-delay-lag);
                    float sway=Sin(1.89f*age-.84f*delay-lag);
                    return Quaternion.Euler(swing*amplitude*new Vector3(
                        .77f*flutter+.76f*stride-.21f*speed,.53f*sway+.37f*stride,
                        group.side*(.29f*flutter+.21f*sway)));
                }
                bones[group.bend].localRotation=Ripple(1.63f,7.4f);
                bones[group.tip].localRotation=Ripple(3.32f,11.6f);
            }
        }

        Color HairTone(float t,float strand)
        {
            Color dark=Mix(Colors.Ink,Colors.Base,.35f);
            Color pearl=Mix(Colors.Belly,Colors.Base,.393f);
            return Mix(Mix(dark,pearl,.21f+.547f*strand),pearl,.823f*Ease(.253f,1,t));
        }

        void TailHair(Trait trait,Func<float,Vector3> path,float rank)
        {
            int first=mesh.Count;
            bool tuft=trait==Trait.TuftTail;
            bool pendant=tuft && Has(Branch.LongStride);
            // Calculate the zero end in integers before taking any roots.
            // A smooth tip has no tuft geometry or secondary binding.
            int units=10+genes[Modifier.TuftSize];
            if(units==0)return;
            float volume=units*.1f*(1-Ease(0,.32f,BrushCoverage));
            float clearance=.279f+.215f*L(Trait.Haunches);
            float mature=Ease(.2f,1,rank);
            int stage=genes[trait];
            int count=tuft?8+5*stage:12+11*stage;
            for(int j=0;j<count;j++)
            {
                float angle=j*2.39996f;
                float brightness=.5f+.5f*Sin(7.14f*j);
                float start=tuft?.881f-.134f*mature+.057f*brightness:.047f+.188f*brightness;
                float end=tuft?1:1-.143f*(.5f+.5f*Sin(j*1.57f));
                Vector3 Lock(float t)
                {
                    float u=Lerp(start,end,t);
                    var at=path(u);
                    var tangent=(path(Min(1,u+.006f))-path(Max(0,u-.006f))).normalized;
                    var top=Vector3.Cross(tangent,Vector3.right).normalized;
                    var side=Vector3.Cross(top,tangent);
                    float a=angle+(.34f+.982f*mature)*t+(.118f+.437f*mature)*Sin(t*PI*2);
                    var offset=side*Cos(a)+top*Sin(a);
                    float radius=tuft?.112f:.212f+.082f*Sin(PI*t)+.092f*t;
                    radius*=.669f+.332f*brightness;
                    radius*=volume*(tuft?.641f+.607f*mature:.436f+.723f*mature);
                    float reach=tuft?(.143f+.289f*mature)*Sqrt(volume):.218f+1.196f*mature;
                    float wave=Sin(PI*2.339f*t+.461f*angle);
                    var wind=new Vector3(.096f*Sin(9*t+angle),.129f*wave,.169f*wave)*(.469f+1.329f*mature);
                    if(pendant)
                    {
                        float tuftWidth=radius*Ease(0,.398f,t)*(1-.612f*t*t);
                        float extension=(.097f+.267f*rank)*(.613f+.387f*brightness)*Sqrt(volume);
                        return at+offset*tuftWidth+wind*(.192f*t)+
                            new Vector3(.017f*Sin(angle),-extension,.046f+.058f*rank)*t*t;
                    }
                    float sweep=mature*t*t*(tuft?.13f:.416f);
                    var p=at+offset*radius*Ease(0,.285f,t)+wind*t*(tuft?.219f:1)+
                        new Vector3(.168f*Sin(angle+t*PI),Sin(PI*(1.372f*t+.236f*brightness)),0)*sweep+
                        new Vector3(.049f*Sin(8*t+angle),tuft?.082f:-.138f,reach*(.416f+.584f*brightness))*t*t;
                    // Long locks turn backward as they approach the floor.
                    // Leave the hip room to pitch in the gathered stride.
                    const float bend=.19f;
                    if(!tuft && p.y<clearance+bend)
                    {
                        float lift=clearance+bend*Exp((p.y-clearance)/bend-1)-p.y;
                        p+=new Vector3(0,lift,lift*.689f);
                    }
                    return p;
                }
                var dark=Mix(Colors.Base,Colors.Ink,.901f);
                var brown=Mix(Hex(0x241714),Hex(0x613a25),brightness*.671f);
                float thick=tuft?.052f*Sqrt(volume):(.059f+.079f*rank)*(.791f+.398f*brightness);
                mesh.Tube(Lock,t=>new Vector2(1,.532f)*(thick*(.751f+.249f*rank)*Pow(1-t,tuft?.539f:.419f)),
                    t=>pendant?Shade(brown,.884f+.209f*t):tuft?Mix(dark,Colors.Ink,t):HairTone(t,brightness),
                    t=>Chain(tail,Lerp(start,end,t)),pendant?Finish.Velvet:Finish.Hair,tuft?13:27,9,Vector3.right,.062f);
            }
            Bud(trait,first,path(tuft?.81f:.091f));
        }

        // Grow a brush over the entire curved surface. Each guard follows
        // several successive sections, so the tips point back over the spine
        // on a hooked tail, even as its individual vertebrae move.
        void TailBrush(Func<float,Vector3> path,Func<float,Vector2> size,float brush,float volume,float blend)
        {
            int first=mesh.Count;
            float start=Max(blend,.81f-.71f*brush);
            float length=Min(.18f,.714f/tailReach);
            float tuft=Sqrt(volume*genes.Scale(Modifier.TailThickness))*Ease(0,.35f,brush);
            int count=83+RoundToInt(249*brush);
            const int rings=7,sides=4;
            for(int i=0;i<count;i++)
            {
                float phase=i*2.39996f;
                float from=Lerp(start,.947f,(i+.5f)/count);
                float endLock=Ease(.803f,.929f,from);
                float reach=length*(.699f+.204f*endLock+.266f*Sin(7.149f*i));
                float spread=.062f*tuft*(.93f+.342f*Cos(phase*5));
                float fall=(.087f+.032f*endLock+.029f*Sin(3.21f*i))*tuft;
                for(int j=0;j<=rings;j++)
                {
                    float t=j/(float)rings;
                    float u=from+reach*t;
                    // Once a lock leaves the last full cross-section, continue
                    // along its tangent. Forcing the ends back onto the zero-
                    // radius tip creates a row of visible hoops.
                    float at=Min(.929f+.02f*Sin(phase*1.8f),u);
                    var section=new TailSection(path,size(at),at);
                    float a=phase+.112f*Sin(5*t+phase)*t;
                    var d=new Vector2(Cos(a),Sin(a));
                    var center=path(at);
                    var point=section.Point(d);
                    var n=(point-center).normalized;
                    var across=Vector3.Cross(section.Axis,n);
                    float end=Ease(.926f,1.066f,u);
                    float raise=fall*(.39f*t+.26f*Sin(PI*t))-.023f*(1-t);
                    var p=point+n*(raise+.024f*Sin(6*t+phase)*t*t);
                    p+=section.Axis*((u-at)*tailReach*.95f)-n*(point-center).magnitude*.39f*end;
                    p.y-=(.044f+.041f*Cos(phase))*t*t+.136f*end;
                    float w=spread*Pow(1-t,.76f)*(.69f+.53f*Sin(PI*t));
                    var bone=Chain(tail,Ease(0,.29f,at)*Min(1,u));
                    int row=mesh.Count;
                    for(int k=0;k<sides;k++)
                    {
                        float phi=k*2*PI/sides;
                        var offset=across*Cos(phi)-n*(.46f*Sin(phi));
                        var tint=Shade(Colors.Base,.89f+.13f*t+.076f*Cos(phase));
                        int v=mesh.Point(p+offset*w,tint,bone,Finish.Coat,d.x,d.y,Min(1,u));
                        mesh.BlendNormal(v,n,.74f);
                    }
                    if(j>0)mesh.Band(row-sides,sides);
                }
            }
            Bud(Trait.TuftTail,first,path(start));
        }

        // Build in fitted coordinates so a change in neck length changes the
        // parting and root distribution, never the curvature of a free lock.
        void FlowingMane()
        {
            var style=new ManeStyle(genes,Trait.FlowMane);
            float rank=L(Trait.FlowMane);
            float trail=(.196f+.534f*rank)*(.64f+.36f*neckRank);
            bool crowded=HasSlot(Slot.Sides);
            float cascade=Ease(.4f,1,rank);
            float rise=Ease(.16f,1.32f,headY-lift);
            float length=1.28f+.54f*neckRank+.34f*Max(0,headY-lift)+.173f*(1-rise);
            float limit=HasSlot(Slot.Tail)?TailJoin()-.24f:rear+.26f;
            // Reserve the last bend of a trailing curtain for the moving
            // dock. The extended ice lip and Starfall's heavy tips are
            // formed after the ordinary arc has already been measured.
            bool train=HasSlot(Slot.Tail) && style.Path is AspectBranch.Glacier or AspectBranch.Starfall;
            float curtainEnd=limit-(style.Path==AspectBranch.Glacier?.54f:.26f)*style.Branch;
            // Raised pinnae and feelers occupy the poll. Start the parting
            // behind their roots, with a shorter outward sweep until clear.
            bool part=Has(Trait.Antlers)||Has(Trait.SweptHorns)||Has(Trait.PlumeCrest)||Has(Trait.LongEars)
                ||Has(Trait.Feelers)||Has(Trait.RoundEars)||Has(Trait.CranialBlade)||L(Trait.Ears)>.6f;
            float from=part?-.098f:Occiput;
            if(!part && !hasProfile && !crowded)from-=.097f*cascade;
            float to=crowded?-.042f:.318f;
            float volume=genes.Scale(Modifier.HairVolume);
            float lengthScale=genes.Scale(Modifier.HairLength);
            float coverage=genes[Modifier.HairCoverage]/16f;
            float gust=genes[Modifier.HairFlow]/16f;
            float ringlet=genes[Modifier.HairCurl]/16f;
            to+=coverage*(coverage<0?.46f*(to-from):.33f);
            int count=10+genes[Trait.FlowMane]*3;
            count+=RoundToInt(count*(.37f*(Sqrt(volume)-1)+.17f*coverage));
            int start=mesh.Count;
            int anchor=-1, flow=-1, bend=-1, tip=-1;
            Vector3 SurfacePoint(float z,float a) => Reshape(Surface(z,a));
            // A soft continuous undercoat fills the parting between locks.
            if(cascade>0 && !crowded && style.Path!=AspectBranch.Glacier)
            {
                Vector2 Parting(float u)
                {
                    var width=new Vector2(.241f,.156f)*cascade*(1+.31f*(1-rise))*Pow(Clamp01(Sin(PI*u)),.37f);
                    if(style.Stage==0)return width;
                    // Follow the crest's changing cross section, keeping
                    // the parting below even the thin ribbon profiles.
                    var profile=style.Section(.42f,Tau*u);
                    profile.y*=1+style.Cascade(u,true,.5f).y;
                    return Vector2.Scale(width,profile)*(1-.31f*style.Power);
                }
                mesh.Tube(t=>SurfacePoint(Lerp(from,to,t),PI*.5f),
                    Parting,
                    t=>HairTone(.11f,.42f+.16f*Sin(12*t)),t=>Backbone(Lerp(from,to,t)),
                    LockFinish,38,13,Vector3.right);
            }
            if(style.Stage>0 && mesh.Count>start)DetailRange(start,Detail.Mane);
            var ice=style.Path==AspectBranch.Glacier?new FrozenCurtain(count):null;
            for(int row=0;row<3;row++)
            for(int j=0;j<count;j++)
            {
                int s=row==1?-1:1;
                float u=(j+.15f+.284f*row)/count;
                float station=u<.784f?.59f*u:.4626f+2.49f*(u-.784f);
                float z=Lerp(from,to,Lerp(station,u,crowded?0:cascade*(1-rise)));
                float wave=Sin(j*1.71f+row);
                float breadth=(.739f+.239f*wave)*(row==2?.76f:row==1?.76f:1.19f);
                float fall=trail*(1-.323f*u)*breadth*(crowded?.509f:1);
                float spacing=CoatSpan(z,fall*(.759f+.193f*Sin(4*u)));
                float angle=PI*.5f-s*(.058f+.091f*row);
                float arc=(.772f+.704f*rank)*(1-.32f*u)*(row==2?.49f:1)*(crowded?.55f:1);
                if(part)arc*=.652f+.348f*Ease(0,.45f,u);
                var p=SurfacePoint(z,angle)-Vector3.up*.051f;
                var q=SurfacePoint(z+spacing*.35f,angle-s*.097f)+new Vector3(s*.119f,fall*.669f,0);
                var r=SurfacePoint(z+spacing*.79f,angle-s*arc*.76f)+new Vector3(s*.202f,fall*.34f,.11f);
                var end=SurfacePoint(z+spacing,angle-s*arc)+new Vector3(s*.157f,-fall*.772f,.22f+.157f*wave);
                bool crest=row==2;
                float swell=Sin(7.4f*u+1.26f*row);
                if(cascade>0 && !crowded)
                {
                    // Let the upper row stream above the withers while the
                    // two curtains roll out around the shoulder and hang low.
                    p.y-=.078f*cascade;
                    float span=length*(1-.296f*u)*(crest?1.03f:row==1?.92f:1);
                    span=Min(span,Max(.29f,limit-p.z))*(.878f+.094f*wave+.142f*swell);
                    float at=Min(z+CoatSpan(z,span),rear-.22f);
                    // A low, round skull needs a central sweep to connect
                    // the two sides of the parting as they turn outwards.
                    float center=crest?1-rise:0;
                    float wrap=crest?.524f+.185f*wave+.29f*swell-.282f*center:1.24f+.256f*wave+.27f*swell;
                    var hem=SurfacePoint(at,PI*.5f-s*wrap);
                    var flank=SurfacePoint(z+CoatSpan(z,.61f*span),PI*.5f-s*wrap);
                    hem.x+=s*(.168f+.063f*wave);
                    hem.z=p.z+span;
                    hem.y+=crest?.039f+.137f*swell:-.24f-.113f*wave;
                    hem.y=Max(hem.y,.633f+.054f*swell)+(1-rise)*(.084f*swell+.048f*wave);
                    var liftPoint=Vector3.Lerp(p,hem,.24f);
                    liftPoint.x=Lerp(p.x,flank.x,.59f)+s*(.105f-.159f*center);
                    liftPoint.y=p.y+(crest?.416f:.226f)+.23f*rise+.124f*swell+.086f*wave;
                    var turn=Vector3.Lerp(p,hem,.69f);
                    turn.x=Lerp(flank.x,hem.x,.26f)+s*(.328f+.087f*swell-.198f*center);
                    turn.y+=.15f*swell-(crest?.03f:.171f);
                    q=Vector3.Lerp(q,liftPoint,cascade);
                    r=Vector3.Lerp(r,turn,cascade);
                    end=Vector3.Lerp(end,hem,cascade);
                }
                if(crowded)
                {
                    // Keep a free arc for both a beating wing and a rolling
                    // fin. Leave a little headroom for the free tips.
                    float allowance=(genes.CanFly?.276f:.194f)+(.137f*style.Power);
                    if(!genes.CanFly && HasLegs)
                    {
                        r.y+=.104f;
                        end.y+=.204f;
                    }
                    float stop=Max(p.z+.093f,pivots[wings[1]].z-allowance);
                    r.z=Min(r.z,Lerp(p.z,stop,.756f));
                    end.z=Min(end.z,stop);
                }
                if(HasLegs)end.y+=.152f*Ease(.428f,.906f,u);
                if(!crowded && pairCount==2 && !Radial)
                {
                    // Drape the free ends over the measured shoulder. Keep
                    // room for the scapula to slide under the hair as the
                    // animal turns its head or steps through on that side.
                    var shoulder=limbs[s>0?1:0];
                    float near=Ease(shoulder.root.z-shoulder.depth-.39f,shoulder.root.z-shoulder.depth,end.z);
                    float drape=near*Max(0,shoulder.root.y+.254f*LimbScale-end.y);
                    var lift=new Vector3(s*Min(shoulder.radius*1.21f,.51f*drape),Lerp(.742f,.208f,cascade)*drape,.17f*drape);
                    r+=.38f*lift;
                    end+=lift;
                }
                if(lengthScale!=1 || gust!=0 || volume!=1)
                {
                    // Extend along the outgoing tangent, keeping the forelock
                    // rooted even when the free end runs beyond the shoulder.
                    var rest=end-p;
                    var extra=rest*(lengthScale-1);
                    extra.z+=.36f*gust;
                    extra.y+=.28f*gust-.163f*(lengthScale-1);
                    if(crowded)extra.z*=.52f;
                    // Keep length in the trailing arc as the hair runs out
                    // of room to fall. Carry the middle control point with
                    // the end, avoiding a sharp kink below the shoulders.
                    float floor=.29f+.097f*Sqrt(volume)+.064f*Max(0,end.z+extra.z-p.z);
                    float hem=end.y+extra.y-floor;
                    if(hem<.24f)
                    {
                        float lift=.24f*Exp(hem/.24f-1)-hem;
                        extra.y+=lift;
                        extra.z+=lift*(crowded?.23f:.64f);
                    }
                    end+=extra;
                    end.x+=s*.108f*(volume-1);
                    r+=extra*.55f+new Vector3(s*.22f*(volume-1),.28f*gust,0);
                    q.y+=.183f*(volume-1);
                }
                float seed=2.39996f*j+1.419f*row;
                float size=(.076f+.086f*rank)*(.997f+.248f*wave)*(1+.135f*cascade)*Sqrt(volume);
                Vector3 Lock(float t)
                {
                    float curl=Sin(PI*t*2.38f+.937f*wave)*Sin(PI*t*.858f);
                    var path=Curve(p,q,r,end,t);
                    var bendWave=new Vector3(s*.104f,.096f*wave,.093f)*curl;
                    if(cascade>0 && !crowded)
                    {
                        float ripple=Sin(PI*t*2.36f+3.14f*u+.26f*wave+.45f*row)*Sin(PI*t);
                        bendWave=Vector3.Lerp(bendWave,new Vector3(s*.071f,.109f+.115f*rise,.043f)*ripple,cascade);
                    }
                    if(ringlet!=0)
                    {
                        float twist=t*(7.03f+4.71f*ringlet)+2.4f*u;
                        bendWave+=new Vector3(s*Cos(twist),Sin(twist),.14f*Sin(twist))*
                            (.217f*ringlet*Sin(PI*.84f*t));
                    }
                    if(style.Stage>0)
                    {
                        var bendShape=style.Bend(t,seed)+style.Cascade(u,crest,t)*(crowded?.38f:1);
                        float cut=style.Family==Aspect.Frost?.42f+.44f*style.Branch:0;
                        if(style.Path==AspectBranch.Snowfall)cut=.42f*(1-style.Branch);
                        if(style.Path==AspectBranch.Lightning)cut=.57f*style.Branch;
                        bendWave*=1-cut*style.Power;
                        path+=Vector3.Scale(bendShape,new Vector3(s,1,crowded?.28f:1))*
                            ((.29f+.71f*rank)*(.68f+.32f*wave));
                    }
                    if(style.Path==AspectBranch.Eclipse)
                    {
                        float draw=style.Branch*Ease(.17f,.89f,t);
                        path.z=Lerp(path.z,p.z,.29f*draw);
                        bendWave*=1-.59f*draw;
                    }
                    path+=bendWave;
                    if(train && path.z>curtainEnd)
                    {
                        float excess=path.z-curtainEnd;
                        float turn=excess*excess/(.19f+excess)*style.Branch;
                        path.z-=turn;
                        path.x+=s*Min(.29f,.26f*turn);
                    }
                    if(style.Stage>0 || lengthScale!=1 || gust!=0 || volume!=1 || ringlet!=0 || coverage!=0)
                    {
                        float distance=Max(0,path.z-p.z);
                        float reserve=.20f+size*.54f+.058f*distance;
                        reserve+=.181f*style.Power;
                        float hem=path.y-reserve;
                        if(hem<.212f)path.y+=Ease(.04f,.54f,t)*(.212f*Exp(hem/.212f-1)-hem);
                    }
                    return path;
                }
                var joint=Backbone(z);
                // Locks share the same skin as the neck at the root, then
                // transfer to small groups with independent follow-through.
                int parent=joint.T<.5f?joint.A:joint.B;
                if(anchor!=parent || j%4==0)
                {
                    flow=Joint("Mane lock "+maneLocks.Count,p,parent);
                    if(cascade>0)
                    {
                        bend=Joint("Mane curl "+maneLocks.Count,Lock(.416f),flow);
                        tip=Joint("Mane tip "+maneLocks.Count,Lock(.742f),bend);
                    }
                    maneLocks.Add((flow,u,s,bend,tip));
                    anchor=parent;
                }
                Skin Hair(float t)
                {
                    float root=bend<0?.274f:.137f;
                    if(t<root)return new Skin(joint.A,joint.B,Lerp(joint.T,parent==joint.A?0:1,Ease(0,root,t)));
                    if(bend<0)return new Skin(parent,flow,Ease(root,.976f,t));
                    if(t<.32f)return new Skin(parent,flow,Ease(root,.32f,t));
                    if(t<.62f)return new Skin(flow,bend,Ease(.32f,.62f,t));
                    return new Skin(bend,tip,Ease(.62f,.954f,t));
                }
                float strand=.409f+.331f*wave+.137f*row;
                int first=mesh.Count;
                if(ice!=null)
                {
                    ice.Sample(row,j,Lock,Hair,size);
                    continue;
                }
                int rings=cascade>0?32:22;
                mesh.Tube(Lock,t=>Vector2.Scale(new Vector2(size,size*.562f),style.Section(t,seed))*
                    Pow(1-t,.532f)*(.82f+.398f*Sin(t*PI)),t=>HairTone(t,strand),Hair,
                    LockFinish,rings,11,new Vector3(s*.3f,0,1),.046f);
                if(style.Stage>0)
                    Comb(style,first,rings,11,s>0?3:8,j+row,new Vector3(s,.36f,0),1.42f*size,seed,.078f);
                if(cascade>0 && !crowded && (j+row)%4==0)
                {
                    // Fine strands peel off from the outside of a curl and
                    // rejoin its sweep, with the same skin as the parent lock.
                    Vector3 Wisp(float t)=>Lock(t)+new Vector3(s*(.129f+.039f*wave),
                        .082f*Sin(8*t+row),.096f*t*t)*cascade*Ease(0,.64f,t);
                    first=mesh.Count;
                    mesh.Tube(Wisp,t=>new Vector2(.041f,.022f)*cascade*Pow(1-t,.56f),
                        t=>Mix(HairTone(t,strand),Colors.Belly,.32f),Hair,LockFinish,29,7,Vector3.up);
                    if(style.Stage>0)DetailRange(first,Detail.Mane,seed,.116f);
                }
            }
            if(ice!=null)FreezeCurtain(style,ice);
            Bud(Trait.FlowMane,start,SurfacePoint(from,PI*.5f));
        }
    }
}
