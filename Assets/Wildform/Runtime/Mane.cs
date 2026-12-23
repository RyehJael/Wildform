using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int maneFirst, maneLast;
        int[] maneJoints;

        // Trace the back edge of the actual pinnae, horn ridges and cheek
        // ornaments. The brush will part behind an attachment, even as it grows.
        float[] ManeClearance(float loft)
        {
            const int steps=80;
            var edge=new float[steps+1];
            // Only the portions within reach of the ruff should part it.
            // A high, rearward tine can extend well past the wing joints.
            var left=buds.Find(b=>b.part==Trait.Antlers);
            var right=buds.FindLast(b=>b.part==Trait.Antlers);
            float reach=1+(.09f+1.16f*loft)/Min(width,height);
            for(int i=0;i<=steps;i++)edge[i]=-nose;
            for(int i=faceFirst;i<faceEnd;i++)
            {
                Vector3 v=mesh.Position(i);
                float x=Abs(v.x)/width, y=(v.y-AxisY(-.3f))/height;
                if(x*x+y*y<.39f || v.z<-.96f*nose)continue;
                if(x*x+y*y>reach*reach && ((i>=left.first && i<left.last) ||
                    (i>=right.first && i<right.last)))continue;
                int j=RoundToInt(Atan2(x,y)*steps/PI);
                for(int k=Max(j-2,0);k<=Min(j+2,steps);k++)
                    edge[k]=Max(edge[k],v.z+.075f);
            }
            // A gradual parting keeps adjacent locks sweeping in the same
            // direction at the edges of wide ears.
            for(int i=1;i<=steps;i++)edge[i]=Max(edge[i],edge[i-1]-.062f);
            for(int i=steps-1;i>=0;i--)edge[i]=Max(edge[i],edge[i+1]-.062f);
            return edge;
        }

        void Ruff()
        {
            maneFirst=mesh.Count;
            float rank=L(Trait.Mane);
            float full=Ease(.34f,1,rank);
            float feline=felineRank;
            float loft=(.094f+.546f*rank+(.48f-.111f*feline)*full*full)*(.86f+.16f*width);
            float lengthScale=genes.Scale(Modifier.HairLength);
            float volume=genes.Scale(Modifier.HairVolume);
            float coverage=genes[Modifier.HairCoverage]/16f;
            float flow=genes[Modifier.HairFlow]/16f;
            float ringlet=genes[Modifier.HairCurl]/16f;
            loft*=Sqrt(volume);
            var edge=ManeClearance(loft);
            float arc=PI*Clamp(.067f+1.17f*rank+.54f*coverage,.14f,1);
            bool neck=HasSlot(Slot.Neck);
            bool shoulders=HasSlot(Slot.Sides) && !neck;
            float shoulder=ShoulderZ;
            bool legs=HasLegs && !Has(Trait.Stilts) && (!neck || headY-lift<.34f || Has(Trait.FlushNeck));
            // Invert the fitted chin height to reserve clearance in bind space.
            // Leave spring room under the bib for a flare and a nod. The
            // front of a lithe body sits higher than its actual shoulder.
            float clearance=.081f+(.235f+.23f*L(Trait.Lithe))*full+(legs?.16f*FootRank:0);
            Vector3 chin=new Vector3(0,0,-nose);
            float y0=hasProfile?Skull(chin).y:BodyMap(chin).y;
            float scaleY=hasProfile?skullHeight:BodyMap(chin+Vector3.up).y-y0;
            float minY=(clearance-y0)/scaleY;
            float hemRise=full*Ease(.56f,1.57f,lift-minY);
            var dye=Colors.Base;
            float inherited=Clamp01((1-Min(dye.r,Min(dye.g,dye.b)))*1.65f+.31f*Colors.Intensity);
            Color rootTint=Mix(Hex(0x813620),Colors.Ink,inherited);
            Color middle=Mix(Hex(0xe37a31),Mix(dye,Colors.Accent,.52f),inherited);
            Color bright=Mix(Hex(0xffcb67),Mix(dye,Colors.Glow,.57f),inherited);
            rootTint=Mix(rootTint,Hex(0x3d2219),feline);
            middle=Mix(middle,Hex(0x9c5228),feline);
            bright=Mix(bright,Hex(0xf1b864),feline);
            Color cream=Mix(bright,Hex(0xffe6b5),.43f+.5f*feline);

            // Long hair can drape over the shoulder. Leave the wing socket
            // clear and keep the hair on a tall neck close to the poll.
            float nape=.679f+Min(.66f,reach*.853f);
            if(HasSlot(Slot.Sides))nape=Min(nape,.025f+.34f*reach);
            float bib=HasLegs?.181f:-.114f;

            // Radius and depth are shared by every layer. Start at the top
            // of the skull, roll over the temples, then turn under the jaw
            // ahead of the front legs. Keep the unraised fringe off the stage.
            Vector3 Point(float angle,float radius,float depth)
            {
                float u=Abs(Repeat(angle+PI,2*PI)-PI);
                float temple=Ease(.51f,1.46f,u);
                float throat=Ease(legs?1.59f:1.72f,legs?2.32f:2.74f,u);
                float hairline=-.48f-.118f*temple-.201f*throat;
                float at=u*((edge.Length-1)/PI);
                int j=Min((int)at,edge.Length-2);
                float front=Max(hairline*nose,Lerp(edge[j],edge[j+1],at-j));
                float back=(legs?.144f:.282f)-.267f*temple;
                if(shoulders)back=Lerp(back,Min(back,shoulder-.274f),Ease(.59f,1.09f,u));
                back=Lerp(back,legs?-.687f*nose:-.303f,throat);
                // The fringe around a low skull must turn out above the
                // humerus, especially behind a large folded ear.
                float skirt=legs?Ease(.724f,1.692f,u):0;
                back=Max(front+.132f-.092f*skirt,back);
                back=Lerp(back,Min(front+.042f,back),skirt);
                // Once the ruff closes, part the upper locks around the
                // bases of the ears, rather than behind their entire length.
                float part=Min(front,hairline*nose+.06f);
                // Let the cheekbones show in profile and clear the ear cups.
                part+=.197f*feline*temple*(1-throat);
                if(feline>0 && Has(Trait.RoundEars))
                    part+=.186f*feline*Exp(-Pow((u-.807f)/.284f,2));
                front=Lerp(front,part,full);
                back=Lerp(back,Lerp(nape,bib,throat),full);
                // The corner of a ventral jaw reaches far under the cheek.
                // Even a full ruff must leave room for the lower teeth to open.
                if(VentralBite)
                {
                    float jawLine=Ease(1.38f,1.87f,u);
                    front=Lerp(front,Max(front,-.419f*nose),jawLine);
                    back=Max(back,front+.042f);
                }
                back+=coverage*.47f*(1-.58f*throat);
                front-=.093f*coverage;
                float seat=Lerp(-.32f,legs?-.738f*nose:-.604f*nose,throat);
                var p=Surface(seat,PI*.5f-angle);
                // A rounded crest flows down into the nape. Weight draws
                // the cheek hair and dark throat bib down towards the chest.
                float fall=Ease(.32f,1.14f,depth)*full;
                float crown=1-temple;
                p.x+=Sin(angle)*radius*(1-.281f*fall-.12f*feline);
                p.y+=Cos(angle)*radius*(1-.673f*crown*fall-.25f*crown*feline);
                p.y-=Max(0,radius)*full*(.287f*Sin(u)+.216f*throat);
                // Let short strands roll over the hairline. Below the jaw
                // the hair bows outward, then trails back along the breast.
                p.z=LerpUnclamped(front,back,Max(-.086f,depth));
                float drape=Ease(.08f,.98f,radius/loft);
                p.z+=full*throat*drape*(.22f+.36f*feline);
                if(lengthScale!=1 || flow!=0 || ringlet!=0)
                {
                    // Undercoat stays rooted. The outer locks respond more
                    // strongly to length, breeze and wave than the hairline.
                    float extra=(lengthScale-1)*Max(0,radius);
                    float lean=flow*drape;
                    p.z+=extra*(.81f-.42f*throat)+lean*.45f;
                    p.y+=extra*(.19f-.734f*temple)+lean*.21f;
                    p.x+=(extra*.164f+ringlet*.126f*drape*Sin(6*depth+angle*3))*Sin(angle);
                }
                if(genes.CanFly)p.z=Min(p.z,.043f+.41f*reach);
                // Roll the sides up from the breast so a deep bib still
                // has a rounded, broken edge where it meets the forelegs.
                float hem=minY+hemRise*(.276f*Sin(u)+.042f*(1-Cos(18*u+depth*8)));
                if(lengthScale>1 || volume>1)
                {
                    // Deep collars roll up toward the shoulder. Reserve room
                    // under the moving fringe in proportion to its reach.
                    float trail=Max(0,lengthScale-1)*Max(0,radius);
                    float skirtWidth=Max(0,volume-1)*drape;
                    hem+=(.188f*trail+.143f*skirtWidth)/scaleY;
                }
                float above=p.y-hem;
                if(above<.171f)
                {
                    // Turn the last locks back as they run out of room.
                    p.y=hem+.171f*Exp(above/.171f-1);
                    p.z+=Min(.148f,.31f*(.171f-above));
                    p.x*=1-.142f*drape*Ease(.171f,-.399f,above);
                }
                return p;
            }

            const int joints=10;
            maneJoints=new int[joints];
            for(int i=0;i<joints;i++)
            {
                float angle=i*2*PI/joints;
                maneJoints[i]=Joint("Mane "+i,Point(angle,0,.27f),head);
            }

            // A continuous folded undercoat closes the collar even when the
            // neck narrows sharply. The front row of roots sits in its fold.
            const int sections=128, sides=18;
            for(int i=0;i<=sections;i++)
            {
                float f=i*2f/sections-1;
                float angle=f*arc;
                float margin=arc>=PI?1:Ease(1,.85f,Abs(f));
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phase=j*2*PI/sides;
                    float h=(.5f-.5f*Cos(phase))*margin;
                    float radial=Lerp(-.191f,loft*(.46f+.177f*full+.023f*Cos(17*angle)),h);
                    float depth=.357f+.107f*full-(.331f+.075f*full)*Sin(phase)*margin;
                    mesh.Point(Point(angle,radial,depth),Mix(rootTint,middle,.49f*h),head,Finish.Satin);
                }
                if(i>0)mesh.Band(start-sides,sides);
            }

            int stage=genes.AspectRank(Trait.Mane);
            if(stage>0)
            {
                var a=genes.AspectOf(Trait.Mane);
                float k=Power(Trait.Mane);
                // A vane is built around the center of a lock. Turn the lower
                // fringe forward early to clear the full width of its edge.
                float naturalFloor=minY;
                minY+=.213f+.146f*k;
                int count=12+RoundToInt(19*rank);
                for(int i=0;i<count;i++)
                {
                    float angle=arc*((i+.5f)*2/count-1);
                    // Open from the top of the ruff toward the beard.
                    if(Abs(angle)>arc*Min(1,.248f*stage+.056f))continue;
                    int joint=maneJoints[(RoundToInt(angle*joints/(2*PI))+joints)%joints];
                    var side=new Vector3(Cos(angle),-Sin(angle),0);
                    float scale=loft*(.83f+.54f*k)*(1+.17f*Cos(i*PI));
                    float spread=Min(.33f,arc*(1.16f+scale)/count);
                    Skin Lock(float t)=>new Skin(head,joint,Ease(.08f,.92f,t));
                    Vector3 Sweep(float t)
                    {
                        float curl=a==Aspect.Moon?.37f*Sin(PI*t):a==Aspect.Storm?.16f*Sin(2*PI*t):.11f*t;
                        return Point(angle+curl*Sin(angle),Lerp(-.052f,scale,t),
                            .21f+.67f*t*t-.13f*Sin(PI*t));
                    }
                    if(a==Aspect.Storm)
                    {
                        Cloud(Sweep(.68f),Vector3.one*(spread+.071f*k),Lock(.68f),i,k);
                        if(i%3==0)Thread(Sweep,Lock,.035f,Mid(a),Light(a),Detail.Bolt);
                    }
                    else if(a==Aspect.Fire)Blaze(Sweep,Lock,side,spread*.91f,k,i,1,false);
                    else
                    {
                        Vane(a,Sweep,Lock,side,spread*1.35f,spread*.53f,k,i,
                            a==Aspect.Moon?.048f*k:0,a==Aspect.Moon && i%2==0);
                        if(a==Aspect.Bloom && i%4==1)
                            Daisy(Sweep(.56f)+Vector3.back*.14f,Vector3.back,spread*.87f,Lock(.56f),i);
                    }
                }
                if(stage>=4)
                {
                    maneLast=mesh.Count;
                    Bud(Trait.Mane,maneFirst,Surface(-.31f,PI*.5f)-Vector3.up*.112f);
                    return;
                }
                minY=naturalFloor;
            }
            // The nape, full cheek locks, short facing and lighter guard
            // hairs share a fixed topology through all five growth ranks.
            for(int layer=0;layer<5;layer++)
            {
                bool guard=layer>=3, fringe=layer==4;
                int count=layer switch {0=>25,1=>31,2=>39,3=>57,_=>93};
                float step=2*arc/count;
                for(int i=0;i<count;i++)
                {
                    float seed=12.464f*layer+5.731f*i;
                    float angle=-arc+step*(i+.5f+.187f*Sin(14.33f*seed));
                    if(stage>0 && layer<stage && Abs(angle)<arc*.235f*stage)continue;
                    float cheek=Sin(Abs(angle));
                    float beard=Ease(2.08f,PI,Abs(angle));
                    float length=layer switch {0=>.942f,1=>1,2=>.762f,3=>.97f+.169f*Sin(seed),_=>.63f+.197f*Sin(seed)};
                    length*=loft*(.942f+.107f*Sin(3.9f*seed)+.104f*cheek+.173f*beard);
                    float sweep=Sin(angle)*(.272f+.127f*Sin(seed)+.124f*full)*rank;
                    float curl=(.109f*Sin(seed*9.42f)+.053f*Cos(5*angle))*rank*(1+ringlet*.91f);
                    float halfWidth=step*(guard?.413f:1.014f);
                    float thickness=layer switch {0=>.279f,1=>.207f,2=>.14f,3=>.061f,_=>.027f};
                    float from=layer switch {0=>.447f,1=>.243f,2=>.152f,3=>.203f,_=>.041f};
                    float to=layer switch {0=>1.096f,1=>.669f,2=>.204f,3=>.49f+.391f*Cos(3*seed),_=>.034f};
                    to+=.091f*full*Sin(4.64f*seed);
                    int joint=maneJoints[(RoundToInt(angle*joints/(2*PI))+joints)%joints];
                    Color shade=Mix(middle,rootTint,.111f+.105f*Cos(seed*5)+.422f*beard);
                    float sheen=(.402f+.201f*Sin(22*seed)+.081f*layer)*(1-.75f*beard);
                    const int rings=15;
                    int facets=guard?8:12;
                    for(int k=0;k<=rings;k++)
                    {
                        float t=k/(float)rings;
                        float wave=Sin(PI*t);
                        float body=Max(.001f,Pow(Clamp01(wave),.648f)*(1+.276f*Cos(PI*t)));
                        float center=angle+sweep*t*t+curl*(t-.76f*wave)+full*.04f*wave*Sin(seed+7*t);
                        float depth=Lerp(from,to,t*t)-.084f*wave+.033f*full*Sin(8.7f*t+seed)*wave;
                        if(fringe)depth-=.017f*wave+.029f*beard*t;
                        float radial=Lerp(-.062f,length,t+(.065f+.178f*full)*wave);
                        var skin=new Skin(head,joint,Ease(.244f,.949f,t));
                        Color tint=Mix(rootTint,shade,Ease(.023f,.514f,t));
                        tint=Mix(tint,bright,sheen*Ease(.461f,1,t));
                        if(guard)tint=Mix(tint,cream,full*(.693f+.288f*Sin(seed))*Ease(.595f,.973f,t));
                        int start=mesh.Count;
                        for(int j=0;j<facets;j++)
                        {
                            float phi=j*2*PI/facets;
                            float along=Cos(phi);
                            float outward=Sin(phi);
                            float u=center+halfWidth*body*along;
                            float flute=Cos(5*phi+.56f*Sin(t*PI)+seed);
                            float d=depth-thickness*body*outward*(1+.107f*flute);
                            var p=Point(u,radial,d);
                            float light=1-.126f*along*along+.051f*flute*wave;
                            int v=mesh.Point(p,Shade(tint,light),skin,Finish.Hair,along,outward,t);
                            mesh.BlendNormal(v,new Vector3(Sin(u),Cos(u),0),.295f+.24f*t);
                        }
                        if(k>0)mesh.Band(start-facets,facets);
                    }
                }
            }
            maneLast=mesh.Count;
            Bud(Trait.Mane,maneFirst,Surface(-.31f,PI*.5f)-Vector3.up*.112f);
        }

        // A lock can trail several body lengths behind the head. Store small
        // groups of neighboring vertices in each influencing joint's local
        // space. Project just their lower bounds during a nod or a stride.
        // The skin blends nonnegative weights, so clearing both influences
        // also clears the bend between them.
        sealed class HairSupport
        {
            public Transform joint;
            public Vector3 rest;
            public bool raised;
            public readonly System.Collections.Generic.List<Bounds> sections=new();
            int points;

            public void Add(Vector3 p)
            {
                int last=sections.Count-1;
                if(points==0 || points>=24 || sections[last].SqrDistance(p)>.0625f)
                {
                    sections.Add(new Bounds(p,Vector3.zero));
                    points=1;
                    return;
                }
                var box=sections[last];
                box.Encapsulate(p);
                sections[last]=box;
                points++;
            }
        }

        HairSupport[] hairSupports;

        void MeasureHair(int flowStart)
        {
            if(!genes.HasChanges(Modifier.HairLength) && !genes.HasChanges(Modifier.HairVolume) &&
                !genes.HasChanges(Modifier.HairCoverage) && !genes.HasChanges(Modifier.HairCurl) &&
                !genes.HasChanges(Modifier.HairFlow))return;
            var byJoint=new HairSupport[bones.Count];
            void Watch(int id)
            {
                if(id<0)return;
                byJoint[id]=new HairSupport {joint=bones[id],rest=bones[id].localPosition};
            }
            if(maneJoints!=null)foreach(int id in maneJoints)Watch(id);
            foreach(var strand in maneLocks)
            {
                Watch(strand.joint);
                Watch(strand.bend);
                Watch(strand.tip);
            }
            bool ruff=maneJoints!=null;
            for(int i=ruff?maneFirst:flowStart;i<(ruff?maneLast:mesh.Count);i++)
            {
                var p=mesh.Position(i);
                var w=mesh.WeightAt(i);
                if(w.weight0>0)byJoint[w.boneIndex0]?.Add(p-pivots[w.boneIndex0]);
                if(w.weight1>0)byJoint[w.boneIndex1]?.Add(p-pivots[w.boneIndex1]);
            }
            hairSupports=System.Array.FindAll(byJoint,s=>s!=null && s.sections.Count>0);
        }

        void SettleHair()
        {
            var inverse=root.worldToLocalMatrix;
            // Parents come before their children. The curl inherits any
            // correction of its root and the free tip adds only the remainder.
            foreach(var support in hairSupports)
            {
                var joint=support.joint;
                if(support.raised)joint.localPosition=support.rest;
                var pose=inverse*joint.localToWorldMatrix;
                var vertical=new Vector3(pose.m10,pose.m11,pose.m12);
                var extent=new Vector3(Abs(vertical.x),Abs(vertical.y),Abs(vertical.z));
                float low=float.MaxValue;
                foreach(var section in support.sections)
                    low=Min(low,Vector3.Dot(vertical,section.center)-Vector3.Dot(extent,section.extents));
                low+=pose.m13;
                const float cushion=.066f;
                support.raised=low<cushion;
                if(support.raised)
                    joint.position+=root.TransformVector(Vector3.up*(cushion*Exp(low/cushion-1)-low));
            }
        }

        void AnimateMane(float time,float walk,float guard=0)
        {
            for(int i=0;i<maneJoints.Length;i++)
            {
                float a=i*2*PI/maneJoints.Length;
                float sway=Sin(2.47f*time-1.33f*Cos(a));
                float trail=walk*(3.76f+2.64f*Sin(2*gait-.712f*Cos(a)))+1.77f*sway;
                trail*=1+.049f*genes[Modifier.HairFlow];
                var tuft=bones[maneJoints[i]];
                tuft.localRotation=Quaternion.Euler(Cos(a)*trail,-Sin(a)*trail,1.41f*sway);
                tuft.localScale=Vector3.one*(1+.011f*sway+.128f*guard);
            }
        }
    }
}
