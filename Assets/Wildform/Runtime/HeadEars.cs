using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        bool CrownSpreadsEars => Has(Trait.Antlers) || Has(Trait.SweptHorns) || Has(Trait.Feelers) ||
            Has(Trait.PlumeCrest) || Has(Trait.CranialBlade);

        // Upright ears move down the side of a crowned skull. Give the
        // projecting outer corner of a predatory brow room to pass the root.
        bool CrowdedTemples => CrownSpreadsEars && (Has(Trait.KeenEyes) || Has(Trait.SlitEyes)) &&
            (Has(Trait.Ears) || Has(Trait.LongEars) || Has(Trait.TuftEars));

        void Ear(int s,int index,Trait style)
        {
            int first=mesh.Count;
            float level=L(style);
            bool fan=style==Trait.FanEars;
            bool frill=style==Trait.FrilledEars;
            bool round=style==Trait.RoundEars;
            bool crown=CrownSpreadsEars;
            float angle=(fan||frill)?1.268f:round?.962f:crown?1.113f:.873f;
            bool lateral=CrowdedTemples || Has(Trait.FacetEyes) || Has(Trait.ManyEyes) || Has(Trait.MysticEyes) || Has(Trait.Maw) || Has(Trait.ArmCrown);
            if(Has(Trait.KeenEyes) && (Has(Trait.ForkedTongue) || Has(Trait.EquineHead)))lateral=true;
            bool forwardEar=Has(Trait.EquineHead) && !lateral && !crown && !HasSlot(Slot.Mouth);
            float z=-(lateral?.283f:fan||frill?.344f:round?.313f:forwardEar?.441f:.371f)*nose;
            // A broad pinna and a protruding brow compete for space on a
            // narrow temple. Slide the root along the skull as either grows.
            if(forwardEar && style==Trait.Ears && Has(Trait.BeadEyes) && !Has(Branch.HornBuds))
            {
                float rim=BeadWidth(L(Trait.BeadEyes))*GrazingEyeScale*genes.Scale(Modifier.EyeSize);
                float pinna=PinnaWidth(level,false)*genes.Scale(Modifier.EarWidth)/width;
                // The socket clears a lens of radius .134 and a pinna of
                // radius .242. Reserve only the extra space requested.
                float room=Max(0,rim-.134f)*1.42f+Max(0,pinna-.242f)*.66f;
                room+=Max(0,genes[Modifier.EyeSpacing])*.019f+Max(0,genes[Modifier.EyeHeight])*.049f;
                room+=Max(0,genes[Modifier.EarTilt])*.012f;
                // Move up the temple once we run out of skull behind the ear.
                bool horn=Has(Trait.Horn);
                z+=nose*Min(horn?.303f:.218f,room);
                angle-=Min(horn?.104f:.458f,Max(0,room-.102f)*1.75f);
            }
            if(round && !crown && !lateral)
            {
                z-=.142f*nose*felineRank;
                angle-=.084f*felineRank;
            }
            // Keep round ears forward of a knuckle walker's shoulders,
            // including when a crown is fitted above them.
            if(round && Has(Branch.ApeMuzzle))
            {
                z=Lerp(z,-.661f*nose,L(Branch.ApeMuzzle));
                angle=Lerp(angle,1.423f,L(Branch.ApeMuzzle));
                float clear=ShoulderClearance(level);
                z-=.056f*nose*clear;
                angle-=.302f*clear;
            }
            var socket=Surface(z,PI*.5f-s*angle);
            int joint=ears[index]=Joint("Pinna "+index,socket,head);
            if(genes.AspectRank(style)>0) AspectEar(s,index,socket,joint,style,crown);
            else if(style==Trait.Ears && (Has(Branch.HornBuds)||bluntRank>0))
                LateralEar(s,socket,joint,level);
            else if(fan||round) Conch(s,socket,joint,level,fan);
            else if(frill) AuricularFan(s,socket,joint,level);
            else UprightEar(s,socket,joint,level,style,crown);
            Bud(style,first,socket);
        }

        // The conch is a continuous, closed cup. Its rolled lip projects past
        // the bowl and the two sides meet along the same scalloped perimeter.
        void Conch(int s,Vector3 seat,int joint,float rank,bool fan,SurfaceArt art=default)
        {
            float w=width*(fan?.619f+.542f*rank:.176f+.192f*rank);
            float h=height*(fan?.597f+.503f*rank:.203f+.196f*rank);
            float ape=fan?0:L(Branch.ApeMuzzle);
            float clear=ape>0?ShoulderClearance(rank):0;
            w*=(1-.266f*ape)*(1-.24f*clear);
            h*=1-.32f*ape;
            Vector3 center=seat+new Vector3(s*w*(fan?.42f:.399f+.32f*ape),h*(fan?-.279f:.368f),0);
            Color pink=Mix(Hex(fan?0xf7aaa1:0xfa9791),Colors.Base,fan?.78f:.23f);
            if(!fan)pink=Mix(pink,Hex(0x633820),felineRank);
            pink=Mix(pink,Mix(Colors.Base,Colors.Ink,.532f),ape);
            int stage=genes[fan?Trait.FanEars:Trait.RoundEars];
            float cup=Ease(.21f,.93f,rank);
            int lobes=stage+3;
            bool grown=art.Family!=Aspect.None;
            bool sheer=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            bool crowned=grown && CrownSpreadsEars;
            bool shield=grown && fan && Has(Trait.Shell);
            int sides=grown?160:fan?76:52;
            int rings=grown?44:30;
            float flex=Min(w,h)*(fan?.096f:.14f);
            var ribs=grown?new ConchRib[sides]:null;
            if(grown)for(int j=0;j<sides;j++)ribs[j]=new ConchRib(art,fan,Tau*j/sides);
            for(int i=0;i<=rings;i++)
            {
                float a=PI*i/rings;
                float r=Max(.0003f,Sin(a));
                float front=Cos(a);
                int first=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float q=PI*2*j/sides;
                    float u=Cos(q)*r,v=Sin(q)*r;
                    float radial=Cos(q*lobes+.691f*(1-r));
                    float scallop=fan?1+(.018f+.076f*cup)*radial*r:
                        1+cup*r*(.052f*Cos(2*q)-.031f*Sin(3*q));
                    float x=w*u*scallop*(fan?1+.357f*v:1-.157f*felineRank);
                    if(!fan)x+=w*felineRank*(.288f*v-.076f*v*v);
                    if(fan && u<0) x*=.715f;
                    float y=h*v*scallop*(fan?1-.15f*u:1);
                    if (fan && HasLegs)
                    {
                        // Fold the lower inner edge away from the moving shoulder.
                        // Keep the outer span and the upper rim at their full size.
                        float lower=Ease(.165f,-.465f,v);
                        float foldIn=lower*Ease(.174f,-.529f,u);
                        x+=w*(.226f*foldIn+.174f*lower);
                        y+=h*(.286f*foldIn+.079f*lower);
                        if(Has(Trait.Crawler))y+=h*.539f*Max(0,-v);
                    }
                    float rim=Ease(.51f,.91f,r);
                    float fold=fan?(.073f*Sin(q*5+.36f*(1-r))+.021f*Sin(q*13))*r*r:0;
                    float recess=(fan?.048f:.088f)*Max(0,front)*(1-rim);
                    float back=fan?(.311f*u-.07f*v+.149f*u*u):.066f*u;
                    float depth=back+recess+fold-(fan?.091f:.144f)*front-.047f*rim;
                    if(fan)
                    {
                        // A juvenile fan is gathered at its hinge. A broad
                        // adult pinna opens into alternating convex pleats.
                        depth+=.151f*cup*radial*r*r+.269f*(1-cup)*u*u;
                        x*=.75f+.25f*cup;
                        y+=h*.212f*cup*(u-.52f)*r;
                    }
                    else
                    {
                        // Raise the outer helix and the fork of cartilage
                        // inside it. Keep the lower ear lobe soft and full.
                        float foldAt=.56f+.113f*Sin(2*q)+.061f*v;
                        float ridge=Rounded((r-foldAt)/.104f)*Ease(-.82f,.048f,v);
                        depth+=cup*front*(.112f*(1-rim)-.193f*ridge-.148f*rim);
                        x+=w*cup*(.13f*v-.08f*v*v);
                    }
                    depth*=1-.259f*ape;
                    if(fan)depth+=.142f*(1-Ease(.118f,.683f,u));
                    // Leave room for the lateral eye row at the inner edge.
                    if(fan && u<0)depth+=.289f*u*u;
                    Color wall=Mix(Colors.Base,Colors.Ink,.18f*rim+.08f*(1-v));
                    if(!fan)wall=Mix(wall,Colors.Ink,felineRank*.722f*Ease(.45f,-.18f,front));
                    Color bowl=Mix(pink,Colors.Belly,.091f+.122f*r);
                    float inside=Ease(.02f,.36f,front)*(1-Ease(fan?.587f:.661f,.898f,r));
                    float vein=fan?Pow(Clamp01(.5f+.5f*Cos(12*q-.84f*r)),11)*r*.51f:0;
                    if(fan)vein+=cup*.72f*Pow(.5f+.5f*radial,5)*r;
                    else bowl=Mix(bowl,Mix(Colors.Ink,pink,.427f),cup*Ease(.67f,.094f,r));
                    Color pigment=Mix(wall,Mix(bowl,Colors.Base,vein),inside);
                    if(stage>=4)
                    {
                        float edge=Ease(.907f,.996f,r)*Ease(-.08f,.59f,u+.69f);
                        pigment=Mix(pigment,Colors.Ink,edge*(stage==5?.57f:.28f));
                        if(stage==5) pigment=Mix(pigment,Colors.Belly,.79f*Rounded((r-.936f)/.019f));
                    }
                    if(grown)ribs[j].Shape(art,fan,ape,felineRank,crowned,w,h,u,v,r,front,
                        ref x,ref y,ref depth,ref pigment);
                    // On a knuckle walker the near deltoid rises beside
                    // the cheek. Turn the free lip forwards and upwards.
                    if(clear>0)
                    {
                        float reach=Max(0,.72f*w+x)*clear;
                        depth-=.55f*reach;
                        y+=.22f*reach;
                    }
                    // Roll the rear folds away from the front skirt of
                    // a shell without flattening the face of the fan.
                    if(shield && depth>.073f)
                        depth=.073f+.14f*(1-Exp((.073f-depth)/.14f));
                    var point=center+new Vector3(s*x,y,depth);
                    mesh.Point(point,pigment,new Skin(head,joint,Ease(-.71f,-.171f,u)),
                        Finish.InnerEar,u,grown?v:inside,grown?r*Ease(-.6f,.18f,u):.468f);
                }
                if(grown)
                {
                    bool lip=Abs(i-rings/2)<=(sheer?1:0);
                    var material=lip?Detail.Helix:sheer?Detail.EarFilm:Detail.Pinna;
                    SurfaceRange(first,material,k=>{
                        var p=mesh.Parameters(k);
                        return new Vector4(0,p.w,3.34f*p.y+1.79f*p.x,flex);
                    });
                }
                if(i>0) mesh.Band(first-sides,sides,s<0);
                if(i==0 || i==rings)mesh.Pole(first,sides,i==0?Vector3.back:Vector3.forward);
            }
        }

        float ShoulderClearance(float rank)
        {
            float aspect=Power(Trait.RoundEars);
            return aspect>0?L(Branch.ApeMuzzle)*L(Branch.KnuckleWalk)*
                Ease(.22f,.92f,rank)*(.57f+.43f*aspect):0;
        }

        void AuricularFan(int s,Vector3 seat,int joint,float rank)
        {
            Vector3 a=seat+new Vector3(-s*.063f,-.006f,.026f);
            float reach=width*(.378f+.492f*rank);
            int rays=3+genes[Trait.FrilledEars];
            Vector3 Leaf(float t,float f)
            {
                float notch=1-(.089f+.248f*rank)*Abs(Sin(f*PI*(rays-1)))*t*t;
                notch+=rank*rank*.187f*t*t*Cos(3*PI*f);
                float theta=Lerp(.78f+.53f*rank,-.48f-.39f*rank,f);
                return a+new Vector3(s*Cos(theta)*reach*t*notch,
                    Sin(theta)*reach*t*notch,-.088f*t-.069f*Sin(PI*t)-.092f*Sin(PI*(rays-1)*f)*t+.357f*rank*t*t);
            }
            // Thin, pleated tissue closes around the flexible spurs.
            const int sides=42;
            for(int i=0;i<=48;i++)
            {
                float f=i/48f;
                int first=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=2*PI*j/sides;
                    float t=.5f-.4999f*Cos(phi);
                    var point=Leaf(t,f)+Vector3.back*.033f*Sin(phi);
                    Color color=Mix(Colors.Ink,Colors.Accent,.27f+.64f*t);
                    color=Mix(color,Colors.Glow,.61f*Ease(.64f,.98f,t));
                    mesh.Point(point,color,new Skin(head,joint,Ease(0,.26f,t)),Finish.Satin);
                }
                if(i>0)mesh.Band(first-sides,sides,s<0);
            }
            for(int i=0;i<rays;i++)
            {
                float f=i/(float)(rays-1);
                mesh.Tube(t=>Leaf(t,f),t=>Vector2.one*(.039f*Pow(1-t,.65f)),
                    t=>Mix(Colors.Base,Gold,t),t=>new Skin(head,joint,Ease(0,.26f,t)),Finish.Enamel,17,9,Vector3.forward);
            }
        }

        float PinnaWidth(float rank,bool tall) =>
            width*(tall?.138f+.072f*rank:.188f+.134f*rank)*(1+.19f*L(Trait.Fur));

        void UprightEar(int s,Vector3 seat,int joint,float rank,Trait style,bool crown)
        {
            bool tall=style==Trait.LongEars;
            bool tuft=style==Trait.TuftEars;
            float h=height*(tall?.782f+1.017f*rank:.565f+.672f*rank)*(1-.18f*L(Trait.EquineHead));
            float w=PinnaWidth(rank,tall);
            float sweep=tall?.164f:tuft?.786f:Has(Trait.EquineHead)?.276f:.352f;
            float spread=crown?.133f:.024f;
            int stage=genes[style];
            float age=Ease(.23f,1,rank);
            float roll=tall?.469f*age:tuft?.217f*age:.143f*age;
            if(HasSlot(Slot.Back))roll*=.67f;
            Vector3 start=seat-new Vector3(.089f*s,.142f,-.036f);
            Vector3 Spine(float t) => start+new Vector3(
                s*((sweep+.087f*t)*h*t+spread*Sin(1.441f*t)+h*roll*(.711f*t*t-.319f*Sin(PI*t))),
                h*t*(1-.176f*roll*t*t),h*roll*t*t*t+(Has(Trait.EquineHead) && !HasSlot(Slot.Mouth) && !crown?-.156f:.043f)*t-.073f*Sin(PI*t));
            Vector2 Profile(float t)
            {
                float r=tall?Pow(1-t,.43f)*(.738f+.617f*Sin(PI*t)):
                    Pow(1-t,.724f)*(1.073f+.355f*Sin(PI*t));
                r*=1+age*(tall?.187f*Sin(2.51f*PI*t):.192f*Sin(PI*t)-.231f*t*t);
                return new Vector2(w,w*((tuft?.463f:.57f)+.125f*age))*r;
            }
            Color inner=Mix(Mix(Hex(0xf59295),Colors.Accent,.168f),Hex(0x67606a),Nap);
            var outline=Mix(Colors.Ink,Hex(0x422a34),.44f);
            mesh.Tube(Spine,Profile,_=>Colors.Base,t=>new Skin(head,joint,Ease(0,.314f,t)),
                Finish.InnerEar,34,34,Vector3.right,0,(t,a)=>{
                    float pink=Ease(.468f,.763f,Sin(a))*Ease(.153f,.27f,t)*(1-Ease(.693f,.881f,t));
                    float edge=Ease(.84f-.31f*age,.938f,t);
                    if(stage>=3)pink*=1-.71f*age*Ease(.73f,.921f,Sin(a))*Ease(.18f,.67f,t);
                    var outer=Mix(Colors.Base,outline,edge*.82f);
                    return Mix(outer,Mix(inner,Colors.Belly,.55f*Ease(.35f,.841f,t)),pink);
                });
            if(stage>=2)
            {
                // A raised inner lip traces the pinna toward the folded tip.
                for(int j=-1;j<=1;j+=2)
                {
                    Vector3 Lip(float f)
                    {
                        float u=Lerp(.208f,j==1?.885f:.723f,f);
                        var q=Profile(u);
                        return Spine(u)+new Vector3(j*q.x*.589f,-s*j*q.x*.184f,-.817f*q.y);
                    }
                    mesh.Tube(Lip,t=>Vector2.one*(w*(.082f+.067f*age)*Sin(t*PI)),
                        t=>Mix(Colors.Base,inner,.59f*t),_=>joint,Finish.InnerEar,22,6);
                }
            }
            if(stage>=4 && !tuft)
            {
                int hairs=stage==4?3:7;
                for(int j=0;j<hairs;j++)
                {
                    float u=j/(float)(hairs-1);
                    var basePoint=Spine(.36f+.146f*u);
                    var end=Spine(.67f+.28f*u)+new Vector3(w*s*(.921f-.86f*u),.052f,-.084f);
                    var mid=Vector3.Lerp(basePoint,end,.41f)+Vector3.back*.157f;
                    mesh.Tube(t=>Curve(basePoint,mid,end,t),
                        t=>new Vector2(.137f,.098f)*w*Pow(Clamp01(Sin(PI*t)),.59f),
                        t=>Mix(Colors.Belly,Colors.Base,t),_=>joint,Finish.Hair,11,6);
                }
            }
            if(Nap>0)
            {
                // Short guard hairs inside the pinna curl toward the rim.
                for(int j=0;j<22;j++)
                {
                    float u=.26f+.122f*Sin(4.53f*j);
                    float v=u+(.21f+.31f*Sin(PI*j/22f))*Nap;
                    float f=j/10.5f-1;
                    Vector3 Fur(float at,float x)
                    {
                        var span=Profile(at);
                        return Spine(at)+new Vector3(x*span.x,.018f,-span.y*(.98f-.39f*x*x));
                    }
                    var a=Fur(u,.29f*f);
                    var b=Fur(.5f*(u+v),.69f*f)+Vector3.back*.044f;
                    Fringe(a+Vector3.forward*.022f,b,Fur(v,f*.812f),
                        Vector3.right,w*.119f*Nap,.966f*Nap,joint,j*2.41f);
                }
            }
            if(style==Trait.Ears && Has(Branch.LeafEars))
            {
                float growth=L(Branch.LeafEars);
                int pairs=2+genes[Branch.LeafEars];
                for(int j=0;j<pairs;j++)
                {
                    float u=j/(float)(pairs-1);
                    var root=Spine(.23f+.585f*u);
                    float length=h*(.22f+.411f*growth)*(.84f+.16f*Sin(PI*u));
                    var end=root+length*new Vector3(s*(1-.439f*u),.161f+.738f*u,.077f);
                    var mid=Vector3.Lerp(root,end,.54f)+new Vector3(s*.082f,-.081f,.068f);
                    var leaf=Mix(Hex(0x2a906f),Colors.Accent,.365f);
                    mesh.Tube(t=>Curve(root,mid,end,t),
                        t=>new Vector2(.129f,.042f)*h*Pow(Clamp01(Sin(t*PI)),.656f),
                        t=>Mix(leaf,Colors.Glow,.783f*t*t),_=>joint,Finish.Feather,20,12,Vector3.up);
                    mesh.Tube(t=>Curve(root,mid,end,t)+Vector3.back*.043f*h*Sin(PI*t),
                        t=>Vector2.one*.012f*(1-t*t),_=>Colors.Glow,_=>joint,Finish.Enamel,16,6);
                }
            }
            if(style==Trait.Ears && Has(Branch.SplitEars))
            {
                float growth=L(Branch.SplitEars);
                var a=Spine(.158f);
                var b=a+new Vector3(s*h*.603f,.02f,.07f);
                var end=a+h*new Vector3(s*(.43f+.49f*growth),.193f+.337f*growth,.071f);
                mesh.Tube(t=>Curve(a,b,end,t),
                    t=>new Vector2(w*.59f,w*.36f)*Pow(1-t,.614f)*(.73f+Sin(t*PI)),
                    _=>Colors.Base,_=>joint,Finish.InnerEar,24,22,Vector3.up,0,
                    (t,angle)=>Mix(Mix(Colors.Base,outline,Ease(.62f,.93f,t)),inner,
                        Ease(.25f,.71f,-s*Sin(angle))*Ease(.22f,.38f,t)*(1-Ease(.64f,.9f,t))));
            }
            if(!tuft)return;
            for(int j=0;j<=stage;j++)
            {
                float f=j/(float)stage;
                Vector3 a=Spine(.192f+.179f*f);
                Vector3 b=Spine(.58f)+new Vector3(s*h*.214f,-h*.223f*f,.013f);
                Vector3 c=Spine(.811f)+new Vector3(s*h*(.156f+.341f*age-.151f*f),h*(.177f-(.342f+.326f*age)*f),-.031f);
                mesh.Tube(t=>Curve(a,b,c,t),t=>new Vector2(.109f,.063f)*Pow(Max(0,Sin(PI*t)),.65f)*(1-.44f*t),
                    t=>Mix(Colors.Accent,Colors.Glow,t),_=>joint,Finish.Feather,16,10,Vector3.up);
            }
            for(int j=0;j<1+stage/2;j++)
            {
                float f=j/(float)Max(1,stage/2);
                Vector3 a=Spine(.641f);
                Vector3 b=Spine(.961f)+new Vector3(.192f*h*s,0,-.064f);
                Vector3 c=Spine(1)+new Vector3(s*(.107f+f*.287f)*h,(.136f+age*.387f-f*.312f)*h,-.064f);
                mesh.Stem(a,b,c,w*.162f,0,outline,Colors.Glow,joint,Finish.Enamel,14,8);
            }
        }
    }
}
