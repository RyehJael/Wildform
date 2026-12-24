using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        const int ToeAngles=30, HeelAngles=10;

        // Measure the pad, hoof wall or talon actually fitted to this ankle.
        // For each half-degree of roll, find the height required to stay on
        // the floor. Integrating that radius gives no-slip travel about the
        // moving contact point, including rounded soles with several toes.
        void SculptFoot(Limb limb,Quaternion rotation)
        {
            var scale=new Vector3(genes.Scale(Modifier.FootWidth),genes.Scale(Modifier.FootHeight),
                genes.Scale(Modifier.FootLength));
            if(scale==Vector3.one)return;
            var inverse=Quaternion.Inverse(rotation);
            var anchor=limb.ankle;
            for(int i=limb.soleFirst;i<mesh.Count;i++)
            {
                var local=inverse*(mesh.Position(i)-anchor);
                mesh.SetPosition(i,anchor+rotation*Vector3.Scale(local,scale));
            }
        }

        void MeasureSole(Limb limb,int start)
        {
            var profile=limb.roll=new Vector2[ToeAngles+1+HeelAngles];
            for(int i=start;i<mesh.Count;i++)
            {
                var p=mesh.Position(i)-limb.ankle;
                limb.toe=Max(limb.toe,-p.z);
                limb.heelLength=Max(limb.heelLength,p.z);
                limb.soleWidth=Max(limb.soleWidth,Abs(p.x));
                limb.soleTop=Max(limb.soleTop,p.y);
            }
            for(int sign=-1;sign<=1;sign+=2)
            for(int j=1;j<=(sign<0?ToeAngles:HeelAngles);j++)
            {
                int n=ToeAngles+j*sign;
                float angle=sign*j*.5f*Deg2Rad;
                float c=Cos(angle),s=Sin(angle);
                float radius=0;
                for(int i=start;i<mesh.Count;i++)
                {
                    var p=mesh.Position(i)-limb.ankle;
                    radius=Max(radius,p.z*s-p.y*c);
                }
                var previous=profile[n-sign];
                float offset=previous.x+sign*.25f*Deg2Rad*(radius+limb.ankle.y+previous.y);
                profile[n]=new Vector2(offset,radius-limb.ankle.y);
            }
        }

        static Vector2 RolledContact(Limb limb,float angle)
        {
            float u=Clamp(ToeAngles+2*angle,0,ToeAngles+HeelAngles);
            int i=Min(FloorToInt(u),limb.roll.Length-2);
            return Vector2.Lerp(limb.roll[i],limb.roll[i+1],u-i);
        }

        // Sizes below are in foot radii. The ankle is the animation pivot, but
        // all the weight-bearing sections use the same ground plane.
        void Foot(Vector3 anchor,float r,int joint,Quaternion orientation,Trait? shoe,Trait? leg,
            float ankleRadius=0,int footSide=1,bool hind=false)
        {
            bool hoof=shoe==Trait.Hooves, paw=shoe==Trait.Paws;
            var owner=Has(Trait.RaptorFeet)?Trait.RaptorFeet:shoe;
            var element=owner.HasValue?genes.AspectOf(owner.Value):Aspect.None;
            float strength=owner.HasValue?Power(owner.Value):0;
            int stage=owner.HasValue?genes[owner.Value]:0;
            float mature=Ease(1,5,stage);
            bool broad=shoe==Trait.WideFeet || !shoe.HasValue && leg==Trait.Pillars;
            bool talon=shoe==Trait.Talons, claw=shoe==Trait.Claws, web=shoe==Trait.WebFeet;
            float perch=talon?L(Branch.PerchingFeet):0;
            float ankle=ankleRadius>0 ? Clamp(ankleRadius/r,.18f,1.25f) :
                leg==Trait.Stilts || leg==Trait.Crawler ? .36f : leg==Trait.Pillars ? .93f : .7f;
            var origin=anchor-Vector3.up*(.87f*r);
            Vector3 At(Vector3 p) => origin+orientation*p*r;
            var amber=Mix(Gold,Colors.Ink,.24f);
            if(perch>0)amber=Mix(amber,Colors.Ink,.67f*perch);
            var skin=talon ? amber : paw && Has(Trait.Fur)?Mix(Colors.Base,Colors.Ink,.67f):
                claw?Mix(Colors.Base,Colors.Ink,.343f):broad?Mix(Colors.Base,Colors.Ink,.079f):Colors.Base;
            if(paw)skin=Mix(skin,Mix(Colors.Base,Colors.Belly,.17f),L(Branch.CatStride));
            var light=Mix(skin,Colors.Belly,paw && !Has(Trait.Fur)?.37f:.167f);
            var shadow=Mix(skin,Colors.Ink,.53f);
            var pad=Mix(Colors.Ink,Hex(0xf7a6a0),.63f);
            float snow=paw && Has(Branch.SnowPaws)?.4f+.6f*L(Branch.SnowPaws):0;
            float grip=paw && Has(Branch.GrippingPaws)?.38f+.62f*L(Branch.GrippingPaws):0;
            if(snow>0)
            {
                skin=Mix(skin,Colors.Belly,.49f*snow);
                light=Mix(skin,Colors.Belly,.67f);
                pad=Mix(pad,Colors.Ink,.33f*snow+.46f*Nap);
            }
            var ankleTint=leg==Trait.Stilts || Perching ? amber : leg==Trait.Tentacles ? Colors.Accent :
                Mix(Colors.Base,Colors.Ink,leg==Trait.Pillars?.14f:leg==Trait.Striders?.20f:.27f);

            // Horizontal sections leave the sole level even when the front
            // projects much farther than the heel. Power < 1 squares the corners.
            void Stack(float x,float z,float yaw,float power,Finish material,int sides,
                params (float y,float width,float front,float rear,Color tint)[] sections)
            {
                var center=At(new Vector3(x,0,z));
                var axes=orientation*Quaternion.Euler(0,yaw,0);
                int first=mesh.Count;
                bool wall=hoof && sections[0].y==0 && element!=Aspect.None;
                float Shape(float v) => power==1 ? v : Sign(v)*Pow(Abs(v),power);
                void Slice((float y,float width,float front,float rear,Color tint) row)
                {
                    int start=mesh.Count;
                    float depth=(row.front+row.rear)*.5f;
                    float offset=(row.rear-row.front)*.5f;
                    for(int j=0;j<sides;j++)
                    {
                        float a=2*PI*j/sides;
                        float u=Shape(Cos(a)), v=Shape(Sin(a));
                        // Only the keratin wall changes. The load-bearing
                        // lower rim and the pastern keep their true profile.
                        float crest=.063f+.717f*Min(1,strength*1.643f);
                        float cover=wall?1-Ease(crest-.145f,crest,row.y):0;
                        float fold=0,raise=0;
                        var tint=row.tint;
                        if(cover>0)
                        {
                            // Folds radiate up from the load-bearing rim.
                            // The coronet is left smooth to meet the ankle.
                            float h=row.y/crest;
                            float ridge=element switch {
                                Aspect.Frost=>Abs(Cos(4*a)),Aspect.Moon=>.5f+.5f*Sin(3*a-2*h),
                                Aspect.Bloom=>.5f+.5f*Cos(6*a+1.5f*h),Aspect.Storm=>Abs(Sin(3*a-1.7f*Sin(8*h))),
                                Aspect.Sun=>Abs(Cos(5*a)),_=>.5f+.5f*Cos(7*a+2*Sin(4*h))
                            };
                            float facet=cover*strength*Ease(0,.143f,row.y);
                            fold=facet*(.21f*ridge+.47f*Fluting(element,row.y,a));
                            raise=facet*.106f*ridge;
                            float face=.2f+.647f*ridge+.171f*v;
                            var enamel=Mix(Deep(element),Mid(element),face);
                            float rim=.88f*Ease(.808f,.998f,ridge)+.75f*Ease(.142f,.039f,row.y);
                            tint=Mix(tint,Mix(enamel,Light(element),rim),cover);
                        }
                        var p=new Vector3(row.width*u*(1+fold),row.y+raise,offset-depth*v*(1+fold));
                        mesh.Point(center+axes*p*r,tint,joint,material,u,v,row.y);
                    }
                    if(start!=first) mesh.Band(start-sides,sides);
                }
                for(int k=0;k<sections.Length;k++)
                {
                    var row=sections[k];
                    if(wall && k>0 && row.y<.75f)
                    {
                        var prior=sections[k-1];
                        int steps=CeilToInt((row.y-prior.y)/.056f);
                        for(int j=1;j<steps;j++)
                        {
                            float t=j/(float)steps;
                            Slice((Lerp(prior.y,row.y,t),Lerp(prior.width,row.width,t),
                                Lerp(prior.front,row.front,t),Lerp(prior.rear,row.rear,t),Mix(prior.tint,row.tint,t)));
                        }
                    }
                    Slice(row);
                    if(wall && row.y<.75f && k<sections.Length-1 && sections[k+1].y>=.75f)
                        DetailRange(first,Detail.Blossom);
                }
                void Cap(int ring,bool top)
                {
                    var row=sections[top?sections.Length-1:0];
                    var p=new Vector3(0,row.y,(row.rear-row.front)*.5f);
                    int mid=mesh.Point(center+axes*p*r,row.tint,joint,material);
                    for(int j=0;j<sides;j++)
                    {
                        int a=ring+j,b=ring+(j+1)%sides;
                        if(top) mesh.Tri(mid,a,b);
                        else mesh.Tri(mid,b,a);
                    }
                }
                Cap(mesh.Count-sides,true);
                Cap(first,false);
            }

            if(Has(Branch.KnuckleWalk) && ApeDigits(shoe))
            {
                var palm=Mix(Colors.Base,Hex(0x493c3a),.42f);
                var leather=Mix(palm,Colors.Ink,.47f);
                var nail=Mix(palm,Hex(0x94847c),.461f);
                float k=L(Branch.KnuckleWalk);
                // Hind heels lie flat. The front palms lift off the ground and
                // flare at the metacarpals, above the weight-bearing fingers.
                float sole=hind?0:.456f;
                float breadth=hind?1:1.236f;
                Stack(0,0,0,.814f,Finish.Foot,24,
                    (sole,.558f*breadth,.719f,.437f,leather),
                    (sole+.086f,.766f*breadth,hind?1.179f:.824f,.557f,palm),
                    (sole+.278f,.822f*breadth,hind?1.322f:1.057f,.736f,palm),
                    (.867f,.751f*breadth,hind?.876f:.954f,.677f,palm),
                    (1.073f,ankle,.931f*ankle,ankle,leather),
                    (1.326f,.703f*ankle,.723f*ankle,.715f*ankle,Colors.Base));
                for(int i=0;i<4;i++)
                {
                    float x=footSide*(i-1.5f)*.429f*breadth;
                    float z=hind?-.952f:-.694f;
                    float tip=(hind?.882f:.657f)+.138f*k-.037f*(i-1)*(i-1);
                    float jointY=hind?.349f:.743f+.174f*k-.029f*(i-1)*(i-1);
                    float w=breadth*(.223f+.015f*Sin(i+1));
                    if(hind)
                    {
                        Stack(x,z,0,.774f,Finish.Foot,16,
                            (0,w*.716f,tip*.722f,.144f,leather),
                            (.062f,w*.975f,tip*.961f,.211f,palm),
                            (.175f,w,tip,.298f,palm),
                            (jointY,w,tip*.93f,.342f,palm),
                            (jointY+.09f,w*.916f,tip*.732f,.423f,leather),
                            (jointY+.159f,w*.608f,.124f,.329f,leather));
                    }
                    else
                    {
                        // Roll the fingertip underneath the palm, showing a
                        // second knuckle and a shallow fold in the skin.
                        Stack(x,z,0,.873f,Finish.Foot,18,
                            (0,w*.718f,tip*.727f,.161f,leather),
                            (.056f,w*.936f,tip*.909f,.29f,palm),
                            (.174f,w,tip,.413f,palm),
                            (.287f,w*.991f,tip*.98f,.421f,palm),
                            (.388f,w*.933f,tip*.889f,.329f,leather),
                            (.439f,w*.884f,tip*.864f,.134f,leather),
                            (.49f,w*.953f,tip*.937f,.081f,palm),
                            (.659f,w*.971f,tip*.931f,.176f,palm),
                            (jointY,w,tip*.742f,.354f,palm),
                            (jointY+.143f,w*.922f,tip*.533f,.356f,palm),
                            (jointY+.236f,w*.747f,.206f,.328f,leather),
                            (jointY+.286f,w*.323f,.117f,.261f,leather));
                        var top=At(new Vector3(x*.684f,1.591f,-.466f));
                        var bridge=At(new Vector3(x*.878f,1.17f,-.866f));
                        var jointBase=At(new Vector3(x,jointY,-1.067f));
                        mesh.Tube(t=>Curve(top,bridge,jointBase,t),
                            t=>new Vector2(.824f,.534f)*(r*w*Sin(t*PI)),t=>Mix(leather,palm,t),
                            _=>joint,Finish.Foot,12,10,orientation*Vector3.right);
                    }
                    var bed=At(new Vector3(x,hind?.427f:.274f,z+(hind?-.616f*tip:.341f)));
                    mesh.Oval(bed,new Vector3(.151f,.069f,.205f)*r,nail,joint,Finish.Foot,
                        orientation*Quaternion.Euler(hind?-14:18,0,0),14,7);
                    if(element!=Aspect.None)NailCrest(element,strength,joint,At(new Vector3(x,0,z)),
                        orientation,w*r,tip*r,jointY*r,false,i);
                }
                // Opposable thumb or hallux, turning inward toward the index
                // finger or diverging medially from the instep, respectively.
                var basePoint=At(new Vector3(-footSide*.557f,hind?.674f:.879f,-.186f));
                var bend=At(new Vector3(-footSide*(hind?1.23f:1.674f),.495f,hind?-.797f:-.46f));
                var end=At(new Vector3(-footSide*(hind?1.164f:.996f),hind?.254f:.343f,hind?-1.536f:-1.096f));
                mesh.Tube(t=>Curve(basePoint,bend,end,t),
                    t=>Vector2.one*r*(.225f+.081f*(1-t))*Sqrt(1-Pow(t,8)),
                    t=>Mix(leather,palm,t),_=>joint,Finish.Foot,20,14,Vector3.up);
                return;
            }
            if(hoof && !Has(Branch.SplitHooves))
            {
                // A single keratin capsule. Keep the heel as broad as the
                // pastern even on the heaviest column legs.
                var wall=Mix(Hex(0x21171a),Colors.Ink,.23f);
                var horn=Mix(wall,Colors.Belly,.27f);
                float w=Max(leg==Trait.Striders?.903f:1.014f,ankle*1.112f);
                float rearEdge=Max(.825f,ankle*1.082f);
                float rim=Max(ankle*1.063f,w*.744f);
                w*=1+.093f*mature;
                horn=Mix(horn,Colors.Belly,.223f*mature);
                Stack(0,0,0,.997f-.295f*mature,Finish.Foot,32,
                    (0,w*.917f,1.314f,rearEdge*.937f,Shade(wall,.63f)),
                    (.053f,w,1.352f,rearEdge,wall),
                    (.117f,w*.989f,1.339f,rearEdge,wall),
                    (.607f,Lerp(w,rim,.614f),Max(.907f,rim),rearEdge*.964f,horn),
                    (.697f,Lerp(w,rim,.773f),Max(.846f,rim),rearEdge*.943f,wall),
                    (.771f,rim*1.039f,Max(.811f,rim),Max(.706f,rim),ankleTint),
                    (.931f,rim,Max(.759f,rim),Max(.679f,rim),skin),
                    (1.17f,ankle,ankle,ankle,ankleTint),
                    (1.223f,ankle*.79f,ankle*.79f,ankle*.79f,ankleTint));
                // Striations run down the growing wall from the coronet.
                // Raised rear bulbs complete the heel at the final ranks.
                for(int i=0;i<stage-1;i++)
                {
                    float f=(i+.5f)/(stage-1)-.5f;
                    var a=At(new Vector3(f*1.57f*rim,.692f,-Max(.823f,rim)*(1-.931f*f*f)));
                    var b=At(new Vector3(f*1.824f*w,.414f,-1.149f*(1-1.002f*f*f)));
                    var c=At(new Vector3(f*1.979f*w,.112f,-1.337f*(1-1.093f*f*f)));
                    mesh.Tube(t=>Curve(a,b,c,t),t=>new Vector2(.059f,.072f)*r*Sin(PI*t),
                        t=>Mix(horn,wall,t),_=>joint,Finish.Enamel,11,7,orientation*Vector3.right);
                }
                if(stage>=4)
                for(int side=-1;side<=1;side+=2)
                    mesh.Oval(At(new Vector3(side*w*.367f,.614f,rearEdge*.808f)),
                        r*new Vector3(.427f,.289f,.33f)*mature,horn,joint,Finish.Foot,orientation,16,12,wall);
                if(Has(Branch.VoltHooves))ChargedHoof(origin,orientation,r,joint,rim);
                if(Has(Branch.Fetlocks))
                    FootFringe(origin,orientation,r,joint,rim,L(Branch.Fetlocks),false);
                return;
            }
            if(hoof)
            {
                // Split keratin toes flare toward the ground and meet under the fetlock.
                var wall=Mix(Shade(Colors.Ink,.55f),Colors.Base,.16f);
                var rim=Shade(wall,.57f);
                var crown=Mix(wall,Colors.Belly,.23f);
                float split=L(Branch.SplitHooves);
                float w=Max(1,ankle*1.014f);
                float buttress=Max(0,ankle*1.05f-.849f);
                for(int side=-1;side<=1;side+=2)
                {
                    float tip=1.14f+.154f*split;
                    float toe=w*(.476f-.024f*split);
                    Stack((.491f+.053f*split)*w*side,-.18f,-side*(7+11*split),.711f,Finish.Enamel,20,
                        (0,toe*.927f,tip-.045f,.975f+buttress,rim),
                        (.043f,toe,tip,1.017f+buttress,rim),
                        (.135f,toe,tip,1.025f+buttress,rim),
                        (.176f,toe*.98f,tip-.031f,1.014f+buttress,wall),
                        (.493f,toe*.94f,.973f+.093f*split,.976f+buttress,wall),
                        (.733f,toe*.89f,.826f,.934f+buttress,crown),
                        (.81f,toe*.794f,.714f,.853f+buttress,crown),
                        (.846f,toe*.54f,.544f,.675f+buttress,wall));
                    // Paired dewclaws sweep down behind the fetlock.
                    var a=At(new Vector3(side*.433f*w,.915f,.472f*w));
                    var b=At(new Vector3(side*.677f*w,.81f,.914f*w));
                    var c=At(new Vector3(side*.631f*w,.721f-.302f*split,(.94f+.174f*split)*w));
                    int dewclaw=mesh.Count;
                    if(strength>=.6f)
                    {
                        var lateral=orientation*Vector3.right;
                        Vane(element,t=>Curve(a,b,c,t)+lateral*(strength*side*.189f*r*t*t),
                            _=>joint,lateral,.286f*r,.197f*r,strength,side,0,false,t=>1-t*t,13,10);
                    }
                    else mesh.Tube(t=>Curve(a,b,c,t),t=>new Vector2(1,.83f)*
                            (r*(.172f+.092f*split)*(1-t*t)),t=>Mix(crown,rim,t),_=>joint,
                            Finish.Enamel,9,10,orientation*Vector3.right);
                    LimbDetail(Branch.SplitHooves,dewclaw,a);
                }
            }

            // Flesh narrows into the shank. Keep enough material around the
            // pivot for both very thin articulated legs and heavy columns.
            float girth=Max(ankle*1.036f,broad?1.07f:paw?.985f+.221f*snow-.093f*grip:hoof?.899f:talon||web?.705f:.865f);
            float front=Max(ankle*1.045f,broad?1.235f:paw?1.26f:hoof?1.021f:talon||web?.978f:1.13f);
            float heel=Max(ankle*1.055f,broad?1.015f:hoof?.857f:talon||web?.688f:.874f);
            var upper=Mix(skin,ankleTint,.49f);
            float seam=ankle*1.036f;
            float Tend(float width,float t) => Lerp(width,seam,t);
            float low=hoof?.64f:paw?.069f:0;
            float rise=hoof?.31f:1;
            int startHeel=mesh.Count;
            Stack(0,0,0,broad?.94f:1,Finish.Foot,24,
                (low,girth*.716f,front*.745f,heel*.726f,shadow),
                (low+.062f*rise,girth*.886f,front*.909f,heel*.889f,shadow),
                (low+.178f*rise,girth*.965f,front*.972f,heel*.969f,skin),
                (low+.364f*rise,girth,front,heel,skin),
                (low+.527f*rise,girth*.994f,front*.988f,heel*.998f,skin),
                (low+.671f*rise,Tend(girth,.086f),Tend(front,.072f),Tend(heel,.088f),skin),
                (.904f,Tend(girth,.312f),Tend(front,.276f),Tend(heel,.342f),upper),
                (1.04f,Tend(girth,.581f),Tend(front,.545f),Tend(heel,.623f),upper),
                (1.136f,Tend(girth,.848f),Tend(front,.809f),Tend(heel,.883f),ankleTint),
                (1.209f,seam*.96f,seam*.96f,seam*.96f,ankleTint),
                (1.24f,seam*.71f,seam*.71f,seam*.71f,ankleTint));
            for(int j=startHeel+7*24;j<startHeel+10*24;j++)
            {
                var radial=mesh.Position(j)-anchor;
                radial.y=0;
                mesh.BlendNormal(j,radial.normalized,.71f*Ease(.87f,1.17f,mesh.Position(j).y/r));
            }
            if(hoof) return;

            if(broad)
            {
                // Nails sit on a curved arc and have a flattened lower edge.
                int count=shoe.HasValue?Min(5,stage+1):3;
                var ivory=Mix(Bone,skin,.514f);
                for(int j=0;j<count;j++)
                {
                    float a=(j/(float)(count-1)-.5f)*(1.301f+1.061f*mature);
                    float x=.92f*girth*Sin(a);
                    float z=.5f*(heel-front)-.46f*(heel+front)*Cos(a);
                    float w=(.272f+.043f*mature)*girth;
                    if(stage>=3)
                    {
                        var start=At(new Vector3(x,.162f,z));
                        var cap=At(new Vector3(x*1.041f,.437f+.249f*mature,z*1.113f));
                        mesh.Tube(t=>Curve(start,cap-Vector3.up*(.129f*r),cap,t),
                            t=>new Vector2(.97f,.583f)*w*r*Sqrt(1-t*t),
                            t=>Mix(ivory,shadow,.467f*t),_=>joint,Finish.Enamel,13,10,
                            orientation*new Vector3(Cos(a),0,Sin(a)));
                    }
                    Stack(x,z,-a*Rad2Deg,.72f,Finish.Enamel,12,
                        (.038f,w*.74f,.148f,.164f,shadow),
                        (.078f,w*.94f,.185f,.201f,ivory),
                        (.206f,w,.204f,.226f,ivory),
                        (.329f,w*.934f,.187f,.234f,ivory),
                        (.419f,w*.702f,.131f,.21f,ivory),
                        (.47f,w*.34f,.059f,.18f,light),
                        (.487f,w*.079f,.011f,.119f,skin));
                    if(element!=Aspect.None)
                        NailCrest(element,strength,joint,At(new Vector3(x,0,z)),
                            orientation*Quaternion.Euler(0,-a*Rad2Deg,0),r*w,r*.268f,r*.507f,true,j);
                }
                return;
            }

            if(!talon && !claw && !web)
            {
                void Cushion(float x,float z,float width,float length)
                {
                    Stack(x,z,0,1,Finish.Velvet,14,
                        (0,width*.62f,length*.62f,length*.62f,pad),
                        (.027f,width*.92f,length*.91f,length*.91f,pad),
                        (.074f,width,length,length,pad),
                        (.137f,width*.8f,length*.8f,length*.8f,pad));
                }
                if(grip>0)
                {
                    GraspingDigits(origin,orientation,r,joint,footSide,grip,skin,pad);
                    Cushion(0,-.123f,girth*.666f,.709f);
                    return;
                }
                int count=paw && stage>=2?4:3;
                for(int j=0;j<count;j++)
                {
                    float n=j-(count-1)*.5f;
                    bool outside=Abs(n)>.7f;
                    float x=n*(paw?.533f+.122f*snow:.537f);
                    float z=paw ? (outside?-.966f:-1.188f) : (outside?-.946f:-1.062f);
                    float w=paw ? (outside?.325f:.359f)*(1+.274f*snow) : .383f;
                    float d=paw ? (outside?.538f:.599f)*(1+.136f*snow) : .486f;
                    float h=(outside?.83f:.937f)*(paw?1+.212f*Nap:.91f);
                    if(paw)
                    {
                        if(stage<2)w*=1.114f;
                        z+=mature*(outside?.099f:-.145f);
                        x*=.947f+.126f*mature;
                        h*=1+.138f*mature;
                    }
                    float baseY=paw?.068f:.008f;
                    Stack(x,z,-n*5,1,Finish.Foot,16,
                        (baseY,w*.565f,d*.573f,d*.583f,paw?light:shadow),
                        (baseY+.065f,w*.805f,d*.816f,d*.833f,light),
                        (h*.297f,w*.962f,d*.956f,d*.975f,light),
                        (h*.468f,w,d,d,light),
                        (h*.648f,w*.943f,d*.935f,d,light),
                        (h*.799f,w*.791f,d*.746f,d*.908f,Mix(light,skin,.26f)),
                        (h*.929f,w*.539f,d*.446f,d*.683f,Mix(light,skin,.64f)),
                        (h*.99f,w*.26f,d*.126f,d*.426f,skin),
                        (h,w*.067f,-d*.076f,d*.217f,skin));
                    if(paw && stage>=3 && Nap<.62f)
                    {
                        // A short, retracting nail stays high in the toe pad.
                        // Long claws have a separate load-bearing shape below.
                        var nail=Mix(Bone,Colors.Ink,.261f);
                        var root=At(new Vector3(x,h*.661f,z-d*.76f));
                        var knuckle=At(new Vector3(x+n*.048f,h*.642f,z-d*(1.061f+.461f*mature)));
                        var tip=At(new Vector3(x+n*.097f,h*(.566f-.308f*mature),z-d*(.957f+.462f*mature)));
                        mesh.Tube(t=>Curve(root,knuckle,tip,t),t=>Vector2.one*(r*.122f*mature)*Pow(1-t,.72f),
                            t=>Mix(shadow,nail,t),_=>joint,Finish.Enamel,11,8);
                    }
                    if(paw) Cushion(x,z,w*(.72f+.122f*snow),d*(.646f+.138f*snow));
                    if(paw && Nap>0)PawFur(At(new Vector3(x,0,z)),orientation*Quaternion.Euler(0,-n*5,0),
                        r*w,r*h,r*d,joint);
                    if(element!=Aspect.None)
                        NailCrest(element,strength,joint,At(new Vector3(x,0,z)),
                            orientation*Quaternion.Euler(0,-n*5,0),r*w,r*d,r*h,false,j);
                }
                if(paw && stage>=4)
                {
                    var side=new Vector3(-footSide*.843f*girth,.719f,-.53f);
                    mesh.Oval(At(side),new Vector3(.412f,.461f,.453f)*r*mature,skin,joint,Finish.Foot,
                        orientation*Quaternion.Euler(-16,21*footSide,0),19,11,light);
                    if(stage==5)
                        mesh.Oval(At(side+new Vector3(-footSide*.232f,-.045f,-.149f)),
                            new Vector3(.201f,.164f,.246f)*r,light,joint,Finish.Foot,orientation,13,9);
                }
                if(paw) Cushion(0,-.123f,girth*(.631f+.112f*snow),.648f+.086f*snow);
                if(snow>0) FootFringe(origin,orientation,r,joint,girth,L(Branch.SnowPaws),true);
                return;
            }

            // Toes fan from the metatarsal. Their horizontal axes are independent
            // so the side toes and the backward-facing spur never twist.
            Vector3 Base(int i) => i==2 ? new Vector3(0,0,.201f) :
                new Vector3(i*(claw?.261f:.151f),0,-.212f);
            Vector3 End(int i)
            {
                if(i==2) return new Vector3(0,0,1.042f+.342f*perch);
                float length=web?2.299f:talon?2.221f:1.856f;
                float delta=web?.584f:talon?.425f:.282f;
                delta*=.334f+1.037f*mature;
                return new Vector3(i*(web?1.512f:talon?1.133f:1.079f)*(.752f+.332f*mature),0,Abs(i)*delta-length);
            }
            Vector3 Digit(int i,float t) => Vector3.Lerp(Base(i),End(i),t);
            if(web)
            {
                // A scalloped, two-sided membrane runs into each toe. The folded
                // edge has thickness so the fan reads from below and in profile.
                const int spans=10;
                const int around=2*(spans+1);
                int film=mesh.Count;
                for(int part=-1;part<=0;part++)
                {
                    for(int ring=0;ring<=10;ring++)
                    {
                        float v=ring*.1f;
                        int start=mesh.Count;
                        for(int k=0;k<around;k++)
                        {
                            bool top=k<=spans;
                            float u=(top?k:around-1-k)/(float)spans;
                            float bow=Sin(u*PI);
                            float scallop=element switch {
                                Aspect.Bloom=>-.126f*bow,Aspect.Moon=>.147f*bow,Aspect.Frost=>.102f*Abs(Sin(3*PI*u)),
                                Aspect.Storm=>.091f*Sin(6*PI*u),Aspect.Fire=>-.137f*Sin(5*PI*u),
                                Aspect.Sun=>-.188f*Cos(4*PI*u),_=>0
                            };
                            float fold=mature*Sin(PI*u*stage)*bow;
                            float t=Lerp(.13f,.649f+.304f*mature-(.223f-.137f*mature)*bow+
                                .064f*fold-strength*scallop*bow,v);
                            var p=Vector3.Lerp(Digit(part,t),Digit(part+1,t),u);
                            p.y=.137f+.33f*(1-t)*(1-t)-.033f*bow+(top?.038f:-.038f)*(1-.32f*v);
                            p.y+=.041f*fold*v;
                            var c=Mix(skin,Colors.Accent,.14f+.56f*v);
                            c=Mix(c,Colors.Glow,mature*(.614f*Ease(.851f,.986f,v)+.343f*Abs(fold)));
                            if(element!=Aspect.None)
                            {
                                float border=Ease(.986f-1.34f*strength,1.18f-1.34f*strength,v);
                                c=Mix(c,Mix(Deep(element),Light(element),.28f+.54f*v+.18f*bow),border);
                                p.y+=strength*(.092f+.142f*scallop)*bow*v;
                            }
                            mesh.Point(At(p),Mix(c,Colors.Belly,.22f*Ease(.83f,1,v)),joint,Finish.Foot,u,v,
                                element==Aspect.None?0:v);
                        }
                        if(ring>0) mesh.Band(start-around,around);
                    }
                    int rim=mesh.Count-around;
                    for(int j=0;j<spans;j++)
                    {
                        int a=rim+j, b=rim+around-1-j;
                        mesh.Tri(a,a+1,b);
                        mesh.Tri(a+1,b-1,b);
                    }
                }
                if(strength>=.6f)
                    DetailRange(film,element==Aspect.Moon?Detail.Veil:SurfaceOf(element));
            }

            for(int i=-1;i<=(talon?2:1);i++)
            {
                bool spur=i==2;
                var axis=(End(i)-Base(i)).normalized;
                var across=orientation*Vector3.Cross(axis,Vector3.up);
                float width=web?.194f:talon?.262f-.059f*perch:.398f;
                float Bulk(float t) => 1-.238f*t+.137f*Sin(PI*t);
                float Thick(float t)
                {
                    float jointRise=(web?.025f:talon?.064f:.043f)*Cos(PI*6*t);
                    float end=web ? Sqrt(1-.998f*Pow(InverseLerp(.892f,1,t),2)) :
                        1-.945f*Ease(.807f,1,t);
                    return width*(Bulk(t)+jointRise)*end;
                }
                // Keep the centerline smooth through the knuckles. A ripple in
                // the path itself would fold the inner rings of thicker digits.
                float Level(float t) => .014f+width*.9f*Bulk(t)+.218f*Pow(1-t,2)
                    +(web?0:.111f*Ease(.596f,.97f,t));
                Vector3 Toe(float t) => At(Digit(i,t)+Vector3.up*Level(t));
                Color Pigment(float t)
                {
                    float plate=talon ? .35f*Pow(Max(0,Sin(29*t)),.68f) : 0;
                    var color=Mix(skin,talon?Gold:light,.34f*t+plate);
                    if(web && strength>0)
                        color=Mix(color,Mix(Mid(element),Light(element),Ease(.89f,1,t)),
                            Ease(1-.79f*strength,1-.307f*strength,t));
                    return color;
                }
                mesh.Tube(Toe,t=>new Vector2(1,.9f)*(Thick(t)*r),Pigment,_=>joint,
                    Finish.Foot,20,12,across);
                if(web)
                {
                    if(strength>=.6f)
                    {
                        // The three toes become the raised ribs of the fan.
                        float widthTip=(strength-.47f)*r;
                        Vector3 Spine(float t)
                        {
                            float u=Lerp(.44f,.986f,t);
                            float bend=element==Aspect.Storm?.156f*Sin(13*t):
                                element==Aspect.Moon?.198f*Sin(PI*t):0;
                            var lift=Thick(u)*.718f+.266f*strength*Sin(PI*t);
                            return Toe(u)+r*lift*Vector3.up+widthTip*(across*bend+orientation*axis*.43f*t*t);
                        }
                        Vane(element,Spine,_=>joint,across,.435f*widthTip,.21f*widthTip,strength,
                            i,0,element==Aspect.Moon,null,15,10);
                    }
                    continue;
                }

                // The horny sheath grows from inside the last knuckle, arches
                // upward and then hooks down into a narrow point.
                float reach=(spur?.426f:talon?.724f:.856f)*(.76f+.24f*FootRank);
                var root=Toe(.795f);
                var tip=At(End(i)+axis*reach+.025f*Vector3.up);
                var high=At(End(i)+axis*(reach*.36f)+Vector3.up*(talon?.553f+.079f*perch:.67f));
                var hook=At(End(i)+axis*(reach*(.89f+.276f*perch))+Vector3.up*(talon?.39f:.481f));
                high.y+=r*(talon?.482f:.216f)*mature;
                hook+=orientation*axis*(r*(talon?.227f:.119f)*mature);
                if(talon)tip-=orientation*axis*(r*.136f*mature);
                if(stage>=3 && !spur)
                {
                    int plates=stage-2;
                    for(int j=0;j<plates;j++)
                    {
                        float u=.421f+j*.168f;
                        var lift=Toe(u)+Vector3.up*(r*width*.775f);
                        var rot=Quaternion.LookRotation(orientation*axis)*Quaternion.Euler(-21,0,0);
                        mesh.Oval(lift,r*width*new Vector3(.947f,.439f,.76f),
                            talon?Gold:Mix(skin,Bone,.413f),joint,Finish.Enamel,rot,13,8,shadow);
                    }
                }
                var baseColor=talon?Hex(0x39231e):Mix(Bone,Colors.Ink,.634f);
                var point=talon?Hex(0x160d0e):Bone;
                float fire=talon?L(Branch.SolarTalons):0;
                if(fire>0)
                {
                    high.y+=r*.446f*fire;
                    hook.y+=r*.259f*fire;
                    tip+=orientation*axis*r*.412f*fire;
                    baseColor=Hex(0xe23911);
                    point=Hex(0xffed71);
                }
                if(element!=Aspect.None)
                {
                    float curl=element switch {
                        Aspect.Fire=>.42f,Aspect.Frost=>.158f,Aspect.Bloom=>.287f,
                        Aspect.Storm=>.34f,Aspect.Moon=>.563f,_=>.221f
                    };
                    // A talon curves back into a sickle. Walking claws
                    // sit lower and lengthen into forward-facing blades.
                    high.y+=r*strength*curl*(talon?1.57f:.812f);
                    hook.y+=r*strength*curl*(talon?.87f:.43f);
                    if(talon)hook+=orientation*axis*(r*strength*.285f);
                    else tip+=orientation*axis*(r*strength*.201f);
                    Vector3 Edge(float t)
                    {
                        var p=Curve(root,high,hook,tip,t);
                        if(element==Aspect.Storm)p+=across*(r*strength*.193f*Sin(3*PI*t));
                        if(element==Aspect.Moon)p+=across*(r*strength*.212f*Sin(PI*t));
                        if(element==Aspect.Frost)p.y+=r*strength*.136f*Abs(Sin(t*PI*2));
                        return p;
                    }
                    // The point converts first. Keep a sheath of the original
                    // keratin until the crest reaches the knuckle at rank 3.
                    float join=Max(0,1-1.72f*strength);
                    if(join>0)
                        mesh.Tube(t=>Edge(join*t),t=>new Vector2(.77f,1)*(r*width*.738f*Pow(1-t*join,.91f)),
                            t=>Mix(baseColor,point,.774f*t*join),_=>joint,Finish.Enamel,9,12,across);
                    float blade=width*r*(.94f-.613f*join);
                    Vane(element,t=>Edge(Lerp(join*.929f,1,t)),_=>joint,across,blade,blade*.73f,strength,i,0,false,
                        t=>Pow(1-t,.719f)*(.771f+(.67f-.618f*join)*Sin(t*PI)),19,12);
                    if(strength>=.8f && !spur)
                    {
                        var seat=Edge(.285f);
                        float crest=(strength-.6f)*2.5f*r;
                        var end=Toe(talon?.586f:.428f)+Vector3.up*(crest*(talon?1.03f:.831f));
                        Vector3 Ridge(float t)=>Curve(seat,Edge(.395f)+Vector3.up*crest*.592f,end,t);
                        if(element==Aspect.Fire)Blaze(Ridge,_=>joint,across,crest*.227f,strength,i,1,false);
                        else if(element==Aspect.Storm)
                            Thread(t=>Ridge(t)+across*(crest*.131f*Sin(11*t)),_=>joint,crest*.104f,
                                Mid(element),Light(element),Detail.Bolt,21,.742f,i);
                        else Vane(element,Ridge,_=>joint,across,crest*(talon?.253f:.32f),
                            crest*.112f,strength,i,0,element==Aspect.Moon,null,13,10);
                    }
                    continue;
                }
                mesh.Tube(t=>Curve(root,high,hook,tip,t),
                    t=>new Vector2(.77f,1)*(r*width*.738f*Pow(1-t,.91f)),
                    t=>Mix(baseColor,point,Ease(.14f,.81f,t)),_=>joint,fire>0?Finish.Flame:Finish.Enamel,13,12,across);
            }
        }
    }
}
