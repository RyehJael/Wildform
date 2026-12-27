using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The long pinna carries its expression in the two edges of a
        // continuous hollow blade. The shorter ear opens a brush of guard
        // hairs from its outer fold. Both keep their original sockets.
        readonly struct EarBlade
        {
            public readonly Vector3 axis;
            public readonly float inner,outer;
            EarBlade(float x,float y,float z,float left,float right)
            {
                axis=new Vector3(x,y,z);
                inner=left;
                outer=right;
            }
            EarBlade(EarBlade a,EarBlade b,float amount)
            {
                axis=Vector3.Lerp(a.axis,b.axis,amount);
                inner=Lerp(a.inner,b.inner,amount);
                outer=Lerp(a.outer,b.outer,amount);
            }

            static float Petal(float x)=>Sqrt(Max(0,1-x*x));
            static float Point(float x)=>Max(0,1-Abs(x));
            static float Lobe(float t,float count)=>.5f+.5f*Cos(Tau*t*count);
            static float Tooth(float t,float count)=>Abs(PingPong(count*t*2,2)-1);

            // Tilt and width vary together. For example a lop needs its
            // fullest section beyond the bend, a spire needs it below.
            public static EarBlade Long(SurfaceArt art,float t)
            {
                float t2=t*t,u=Sin(PI*t),loop=Sin(Tau*t),arch=Sin(PI*.7f*t);
                float flame=Lobe(t+.04f,3.4f),facet=Tooth(t+.02f,5);
                float heart=Petal((t-.67f)/.31f);
                EarBlade first=art.Family switch {
                    Aspect.Fire=>new(.46f*t2+.066f*Sin(8*t)*u,1.09f*t,.19f*t2,
                        1.36f-.29f*t+.43f*Pow(flame,3),1.12f+.74f*flame),
                    Aspect.Frost=>new(.77f*t-.29f*Point((t-.78f)/.64f),1.17f*t,.11f*t,
                        .97f+.51f*facet,.75f+1.21f*Pow(facet,3)),
                    Aspect.Bloom=>new(.57f*t-.17f*loop,t+.11f*u,.13f*t2,
                        .86f+1.19f*heart,1+.81f*u+.34f*Lobe(t,3)),
                    Aspect.Storm=>new(.53f*t-.083f*Sin(8*t)*u,.94f*t,.29f*t2-.059f*loop,
                        1.08f+1.08f*Lobe(t+.11f,2),1.21f+.72f*Lobe(t,2.4f)),
                    Aspect.Moon=>new(.21f*t+.45f*u,1.06f*t,.19f*t2,
                        .88f-.44f*t,1.16f+.53f*loop),
                    _=>new(.24f*t,1.23f*t,.06f*t,
                        .89f+.88f*Point((t-.48f)/.35f),.97f+.82f*Point((t-.48f)/.35f))
                };
                EarBlade next=art.Path switch {
                    AspectBranch.Phoenix=>new(.89f*t2,1.06f*t,.37f*t2,.8f+.68f*arch,.91f+.36f*flame),
                    AspectBranch.Caldera=>new(.36f*t,.74f*t,.09f*t2,
                        1.71f-.43f*facet,1.16f+t+.69f*Ease(.25f,.34f,facet)),
                    AspectBranch.Glacier=>new(.23f*t+.08f*Point((t-.64f)/.38f),1.1f*t,.12f*t,
                        1.12f+.64f*Point((t-.6f)/.32f),1.13f+1.47f*Point((t-.61f)/.24f)),
                    AspectBranch.Snowfall=>new(.93f*t2,.82f*Sin(1.89f*t),.28f*t,
                        1+.9f*heart,.87f+.65f*Lobe(t,3.1f)+.43f*t),
                    AspectBranch.Orchard=>new(.26f*t+.14f*t2,.93f*t,.17f*t2,.58f+1.73f*heart,.7f+1.88f*heart),
                    AspectBranch.Briar=>new(.13f*t+.7f*t2,.89f*t+.14f*u,.03f*loop,
                        .79f+.31f*Pow(facet,4),.61f+1.49f*Pow(facet,6)),
                    AspectBranch.Tempest=>new(.63f*t+.118f*u,.85f*t,.28f*t+.046f*loop,
                        1.23f+1.23f*Lobe(t+.073f,2.57f),1.21f+.96f*Lobe(t,2.8f)),
                    AspectBranch.Lightning=>new(.58f*t+.18f*Point((t-.53f)/.15f)-.22f*Point((t-.68f)/.27f),
                        1.28f*t,.1f*t,.66f+1.08f*Point((t-.67f)/.06f),.67f+1.2f*Point((t-.53f)/.08f)),
                    AspectBranch.Aurora=>new(.83f*t-.16f*loop,1.041f*t,.32f*t2+.16f*Sin(8*t),
                        .81f+.96f*Lobe(t,2.1f),1.18f-.61f*loop),
                    AspectBranch.Eclipse=>new(.69f*t2-.043f*loop,1.04f*t-.04f*u,.13f*t2,
                        1.52f-.73f*t,1.33f+.51f*loop),
                    AspectBranch.Daybreak=>new(.11f*t+.37f*t2,1.04f*t,.11f*t2,1.23f,.76f+1.16f*t),
                    AspectBranch.Starfall=>new(1.13f*t,1.02f*t-.42f*t2,.39f*t2,.69f+.63f*u,.81f+.45f*loop),
                    _=>first
                };
                return new EarBlade(first,next,art.At(t));
            }

            public static EarBlade Brush(SurfaceArt art,float t)
            {
                float u=Sin(PI*t),loop=Sin(Tau*t),t2=t*t;
                float scallop=Lobe(t,3),edge=Tooth(t,4);
                EarBlade first=art.Family switch {
                    Aspect.Fire=>new(.63f*t+.18f*loop*u,1.23f*t,.22f*t2,1.08f,1+.55f*scallop),
                    Aspect.Frost=>new(1.16f*t,.78f*t,.2f*t,.97f+.47f*edge,1.18f),
                    Aspect.Bloom=>new(.85f*t,.91f*t+.18f*u,.24f*t2,1.26f,1.24f+.73f*u),
                    Aspect.Storm=>new(1.18f*t,.82f*t-.12f*loop,.42f*t,.83f+.46f*scallop,.87f),
                    Aspect.Moon=>new(.56f*t+.36f*u,t,.2f*t2,1.12f,.85f+.36f*loop),
                    _=>new(.48f*t+.29f*t2,1.12f*t,.15f*t,1.14f,1.23f)
                };
                EarBlade next=art.Path switch {
                    AspectBranch.Phoenix=>new(.29f*t+.66f*t2,1.25f*t,.31f*t2,1.19f,.82f),
                    AspectBranch.Caldera=>new(.72f*t,.83f*t,.16f*t,1.27f+.34f*edge,1.47f),
                    AspectBranch.Glacier=>new(.45f*t,1.37f*t,.05f*t,1.27f,1.04f+.7f*Point((t-.64f)/.33f)),
                    AspectBranch.Snowfall=>new(.96f*t2,.94f*t,.29f*t2,1.1f+.71f*scallop,1.3f),
                    AspectBranch.Orchard=>new(.55f*t,.88f*t,.08f*loop,1+.56f*u,1.08f+.81f*u),
                    AspectBranch.Briar=>new(.82f*t-.11f*loop,1.19f*t,.17f*t,.9f+.42f*edge,.71f),
                    AspectBranch.Tempest=>new(.89f*t+.31f*u,.79f*t,.22f*t+.09f*loop,1.4f,1.27f),
                    AspectBranch.Lightning=>new(.74f*t+.2f*Point((t-.55f)/.22f),1.07f*t,.13f*t,.81f,1.02f),
                    AspectBranch.Aurora=>new(1.18f*t,.64f*t+.27f*u,.37f*t,.92f+.46f*loop,1.04f),
                    AspectBranch.Eclipse=>new(1.03f*t,.62f*t+.18f*u,.19f*t,.92f,1.13f),
                    AspectBranch.Daybreak=>new(.25f*t,1.29f*t,.17f*t,1.22f,1.16f),
                    AspectBranch.Starfall=>new(1.32f*t2,1.04f*t,.29f*t,.82f,1.02f),
                    _=>first
                };
                return new EarBlade(first,next,art.At(t));
            }
        }

        void SculptSpire(int s,Vector3 seat,int joint,float rank,bool tuft,bool crown,SurfaceArt art)
        {
            float h=height*(tuft?.565f+.672f*rank:.782f+1.017f*rank)*(1-.18f*L(Trait.EquineHead));
            float w=PinnaWidth(rank,!tuft);
            float mature=Ease(.23f,1,rank);
            float roll=(tuft?.217f:.469f)*mature*(HasSlot(Slot.Back)?.67f:1);
            float sweep=tuft?.786f:.164f;
            float rake=tuft?.62f:.195f;
            float flex=h*(tuft?.085f:.1f);
            var origin=seat-new Vector3(s*.089f,.142f,-.036f);
            var across=new Vector3(s,-rake,0).normalized;
            bool silk=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            bool rock=art.Path==AspectBranch.Caldera;
            bool shadow=art.Path==AspectBranch.Eclipse;
            Skin Bind(float t)=>new(head,joint,Ease(0,.314f,t));
            // All meridians meet at one waving tip. Bring the lip and
            // both sides of the fold to the same phase as they converge.
            Vector4 Motion(float t,float u)=>new(0,t,.91f*u*(1-Ease(.82f,1,t)),flex);
            const int rings=72,sides=36;
            int first=mesh.Count;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float k=art.Grow(t),p=art.At(t),open=.43f+.57f*k;
                var ear=tuft?EarBlade.Brush(art,t):EarBlade.Long(art,t);
                float bow=Sin(PI*t);
                var axis=new Vector3((sweep+.087f*t)*t+roll*(.711f*t*t-.319f*bow),
                    t*(1-.176f*roll*t*t),roll*t*t*t+(.043f*t-.073f*bow)/h);
                axis=Vector3.Lerp(axis,ear.axis,open)*h;
                axis.x=s*(axis.x+(crown?.133f:.024f)*Sin(1.441f*t)+(crown?.29f:0)*h*open*bow);
                var center=origin+axis;
                float profile=tuft?Pow(1-t,.724f)*(1.073f+.355f*bow):Pow(1-t,.43f)*(.738f+.617f*bow);
                profile*=1+mature*(1-open)*(tuft?.192f*bow-.231f*t*t:.187f*Sin(2.51f*PI*t));
                // The low folds gather together at the temple. Preserve
                // their individual cross sections down to the hinge.
                float breadth=w*Max(.001f,profile)*(.32f+.68f*Ease(0,.28f,t));
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*Tau/sides,u=Cos(a),v=Sin(a);
                    float outboard=Abs(u);
                    float rim=Ease(.48f,.88f,outboard);
                    float inlay=Rounded((outboard-.78f)/.103f);
                    float front=Ease(.02f,.27f,v);
                    float acrossScale=Lerp(1,u<0?ear.inner:ear.outer,open);
                    float fold=Sin(8*u+5*t+.6f*Sin(8*t));
                    float shell=art.Family switch {
                        Aspect.Frost=>.16f*Abs(fold),Aspect.Storm=>.23f*fold,
                        Aspect.Bloom=>.23f*(1-Abs(u)),Aspect.Moon=>.12f*fold,_=>.06f*fold
                    };
                    float ridge=art.Path switch {
                        AspectBranch.Caldera=>.24f*Abs(fold),AspectBranch.Aurora=>.31f*fold,
                        AspectBranch.Glacier=>.19f*Abs(fold),AspectBranch.Tempest=>.28f*Sin(t*16+4*u),
                        _=>shell
                    };
                    float depth=(.5f+.12f*mature)*v+.22f*inlay*v+
                        open*(.69f*Lerp(shell,ridge,p)+.61f*rim-.51f+.14f*t*u);
                    var pt=center+breadth*(across*(u*acrossScale)+Vector3.back*depth);
                    float warmth=Ease(.16f,.4f,t);
                    float line=Pow(.5f+.5f*fold,6);
                    float tint=.13f+.46f*t+.18f*rim+.19f*line+.27f*inlay;
                    if(art.Family==Aspect.Bloom)tint+=.17f*Rounded(u/.13f);
                    float target=art.Path switch {
                        AspectBranch.Eclipse=>.057f+.59f*inlay+.21f*rim+.09f*line,
                        AspectBranch.Caldera=>.14f+.59f*line+.16f*rim,
                        AspectBranch.Aurora=>.59f+.24f*Sin(t*6+u*3)+.11f*inlay,
                        AspectBranch.Briar=>.18f+.27f*line+.27f*inlay,
                        AspectBranch.Starfall=>.13f+.38f*line+.41f*inlay,
                        _=>tint
                    };
                    // Shadow inside the listening cup. The line above
                    // it splits toward the rolled edges of the cartilage.
                    float hollow=front*warmth*(1-rim)*(1-Ease(.68f,.97f,t));
                    float ribs=Rounded((outboard-(.34f+.26f*Sin(t*5)))/.077f);
                    float score=.21f*hollow*(ribs-1);
                    if(art.Family==Aspect.Bloom)
                    {
                        float vein=Pow(.5f+.5f*Cos(37*t-6*outboard),8);
                        score+=.22f*vein+.14f*Rounded(u/.12f);
                    }
                    var colour=art.Paint(Lerp(tint,target,p)+score);
                    if(art.Path==AspectBranch.Orchard)
                        colour=Mix(colour,Hex(0x396635),p*(1-Ease(.12f,.46f,t)));
                    mesh.Point(pt,Shade(colour,.71f+.29f*k),Bind(t),Finish.Petal,u,v,t);
                }
                if(i>0)mesh.Band(start-sides,sides,s<0);
                if(i==rings)mesh.Pole(start,sides,Vector3.up);
            }
            int centerIndex=mesh.Point(origin,art.Ink,Bind(0),Finish.Petal);
            for(int j=0;j<sides;j++)
            {
                int left=first+j,right=first+(j+1)%sides;
                if(s>0)mesh.Tri(centerIndex,right,left);
                else mesh.Tri(centerIndex,left,right);
            }
            SurfaceRange(first,silk?Detail.EarFilm:Detail.Pinna,i=>{
                var uv=mesh.Parameters(i);
                return Motion(uv.w,uv.x);
            });
            Vector3 FromRim(float t,int j)
            {
                float f=t*rings;
                int i=Min(rings-1,(int)f),v=first+i*sides+j;
                return Vector3.Lerp(mesh.Position(v),mesh.Position(v+sides),f-i);
            }
            // Trace the two rolled lips along sampled meridians, including
            // their angular cuts. The crease darkens where it meets the root.
            for(int j=5;j<=13;j+=8)
            {
                float u=Cos(j*Tau/sides);
                int border=mesh.Count;
                mesh.Tube(t=>FromRim(t,j),t=>Vector2.one*w*(silk?.029f:.079f)*Sin(PI*t),
                    t=>Shade(art.Paint(shadow?.8f:rock?.63f:.72f+.21f*t),.71f+.29f*art.Grow(t)),
                    Bind,Finish.Enamel,rings,6,across);
                SurfaceRange(border,Detail.Helix,i=>Motion(mesh.Parameters(i).w,u));
            }

            int stage=genes[tuft?Trait.TuftEars:Trait.LongEars];
            int locks=tuft?3+stage:2+(stage+1)/2;
            for(int j=0;j<locks;j++)
            {
                float f=j/(locks-1f);
                float join=.13f+.12f*f;
                float root=tuft?.33f+.41f*f:.3f+.49f*f;
                float q=.27f+.73f*stage/5f;
                float k=.43f+.57f*art.Grow(.81f),p=art.At(.81f);
                int seam=tuft?6:5;
                var a=FromRim(root,seam);
                float Base(float t)=>Lerp(join,root,Clamp01(1.86f*t));
                float Free(float t)=>Ease(.06f,.56f,t);
                float Along(float t)=>Lerp(Base(t),Lerp(root,1,t),Free(t));
                var natural=FromRim(Min(.99f,root+.3f),5)-a;
                if(tuft)natural+=h*new Vector3(s*(.46f-.12f*f),.51f*f-.146f,-.068f)*q;
                else natural+=new Vector3(-.43f*w*s,.061f,-.079f);
                float noise=Sin(j*34.57f);
                EarLock shape=tuft?EarLock.Brush(art,f,noise):EarLock.Tall(art,f,noise);
                Vector3 Curl(float t)
                {
                    var native=natural*t+Vector3.back*(.065f*Sin(PI*t));
                    var lockAxis=shape.Axis(t);
                    lockAxis.x*=s;
                    lockAxis.z+=.04f*noise*t;
                    var terminal=Vector3.Lerp(native,h*q*lockAxis,k);
                    // Draw the brush through the rolled margin. At each
                    // join, the lock follows the ear's skin and flex.
                    var stem=FromRim(Base(t),seam);
                    float stagger=tuft && j%2==0?.85f:1;
                    return Vector3.Lerp(stem,a+terminal*stagger,Free(t));
                }
                Vector2 Profile(float t)
                {
                    float rise=Pow(Max(0,Sin(PI*t)),.61f);
                    float naturalWidth=w*(tuft?.28f:.089f)*rise;
                    float ribbon=shape.Width(t)*q*h*(tuft && j%2==0?.72f:1);
                    return new Vector2(Lerp(naturalWidth,ribbon,k),Lerp(naturalWidth*.6f,ribbon*.51f,k));
                }
                Color Pigment(float t,float angle)
                {
                    float rib=Pow(Abs(Cos(angle)),7);
                    float shade=.12f+.68f*t+.18f*rib+.123f*noise;
                    var accent=art.Path switch {
                        AspectBranch.Caldera=>.14f+.44f*Pow(t,4)+.56f*rib,
                        AspectBranch.Starfall=>.17f+.64f*t*t+.23f*rib,
                        AspectBranch.Eclipse=>.092f+.63f*rib+.23f*t,
                        AspectBranch.Briar=>.19f+.39f*t+.14f*rib,
                        _=>shade
                    };
                    return Shade(art.Paint(Lerp(shade,accent,p)),.71f+.29f*k);
                }
                int start=mesh.Count;
                mesh.Tube(Curl,Profile,t=>Pigment(t,0),t=>Bind(Along(t)),Finish.Petal,26,12,
                    Vector3.Cross(Vector3.forward,Curl(.28f)-Curl(0)),0,Pigment);
                SurfaceRange(start,silk?Detail.EarFilm:Detail.Pinna,i=>{
                    float t=mesh.Parameters(i).w;
                    float phase=Lerp(.91f*Cos(seam*Tau/sides),f*4.7f,Ease(.09f,.9f,t));
                    return new Vector4(0,Along(t),phase,flex*(1+.41f*t*Free(t)));
                });
            }
        }

        // Locks emerge from the cartilage all along the ear. The bend sets
        // the first sweep and the reverse turn sets a hook near the end.
        readonly struct EarLock
        {
            readonly Vector3 end;
            readonly Vector2 bend;
            readonly float radius,fall,turn;
            EarLock(float x,float y,float z,float dx,float dy,float width,float taper=.65f,float hook=0)
            {
                end=new Vector3(x,y,z);
                bend=new Vector2(dx,dy);
                radius=width;
                fall=taper;
                turn=hook;
            }
            EarLock(EarLock start,EarLock tip,float k)
            {
                end=Vector3.Lerp(start.end,tip.end,k);
                bend=Vector2.Lerp(start.bend,tip.bend,k);
                radius=Lerp(start.radius,tip.radius,k);
                fall=Lerp(start.fall,tip.fall,k);
                turn=Lerp(start.turn,tip.turn,k);
            }
            public Vector3 Axis(float t)
            {
                float wave=Sin(PI*t);
                var dir=new Vector2(end.x,end.y).normalized;
                var arc=bend*wave+new Vector2(dir.y,-dir.x)*(Sin(2*PI*t)*turn*t);
                return end*t+new Vector3(arc.x,arc.y,-.058f*wave);
            }
            public float Width(float t)=>radius*Pow(Max(0,Sin(PI*t)),fall)*Lerp(1.27f,.67f,t);

            public static EarLock Tall(SurfaceArt art,float u,float n)
            {
                float bow=Sin(PI*u),j=.021f*n;
                EarLock baseLock=art.Family switch {
                    Aspect.Fire=>new(.19f-.09f*u,.41f+j,-.039f,.029f,.012f,.058f,.84f,.038f),
                    Aspect.Frost=>new(.23f-.12f*u,.28f+.08f*n,.02f,0,0,.046f,1.31f),
                    Aspect.Bloom=>new(.13f+.13f*bow,.09f+.19f*u,-.053f,.021f,-.031f,.084f,.58f),
                    Aspect.Storm=>new(.29f+.11f*bow,.21f+.19f*u,.12f,.049f,-.048f,.059f,.68f,.043f),
                    Aspect.Moon=>new(-.12f*u,.32f+.13f*u,.057f,.071f,.036f,.049f),
                    _=>new(.093f-.072f*u,.4f-.12f*u,.014f,-.031f,.026f,.039f)
                };
                EarLock path=art.Path switch {
                    AspectBranch.Phoenix=>new(.56f-.12f*u,.19f+.29f*u,.18f,.028f,-.095f,.07f,.84f),
                    AspectBranch.Caldera=>new(.056f+j,.21f+j,-.051f,.016f,-.01f,.043f,.67f),
                    AspectBranch.Glacier=>new(.36f-.34f*u,.13f+.36f*u,.04f,0,0,.082f,1.06f),
                    AspectBranch.Snowfall=>new(.33f-.072f*u,-.18f-.12f*bow,.124f,.06f,.097f,.093f,.46f),
                    AspectBranch.Orchard=>new(.19f+.1f*bow,.36f-.12f*u+j,-.077f,.046f,-.042f,.083f,.57f),
                    AspectBranch.Briar=>new(.22f+.1f*bow,-.09f+.19f*u,.043f,.019f,.052f,.053f,1.24f),
                    AspectBranch.Tempest=>new(.23f+.21f*bow,.14f+.13f*u,.11f,.036f,-.083f,.109f,.54f,.056f),
                    AspectBranch.Lightning=>new(.13f+.27f*bow,.31f+.19f*u,.051f,-.05f,.02f,.027f,1.07f,.039f),
                    AspectBranch.Aurora=>new(.51f+.15f*u,.26f+.15f*bow,.13f,-.01f,.06f,.084f,.54f,.091f),
                    AspectBranch.Eclipse=>new(.39f+.11f*u+j,-.23f+.48f*u,-.073f,.105f,-.068f,.061f,.69f,.084f),
                    AspectBranch.Daybreak=>new(.5f-.1f*u,.11f+.38f*u,.02f,-.02f,.03f,.051f,.93f),
                    AspectBranch.Starfall=>new(.49f+.34f*u,-.28f-.08f*bow,.24f,.08f,.16f,.044f),
                    _=>baseLock
                };
                return new EarLock(baseLock,path,art.At(.81f));
            }

            public static EarLock Brush(SurfaceArt art,float u,float n)
            {
                float bow=Sin(PI*u),j=.043f*n;
                EarLock baseLock=art.Family switch {
                    Aspect.Fire=>new(.48f-.24f*u+j,.08f+.71f*u+j,.069f,.035f,-.086f,.074f,.75f,.065f),
                    Aspect.Frost=>new(.52f+j,.26f+.22f*n,.04f,0,0,.063f,1.27f),
                    Aspect.Bloom=>new(.45f+.27f*bow+j,.59f*u-.24f,.073f,.067f,-.031f,.099f,.62f),
                    Aspect.Storm=>new(.84f-.28f*u,.21f*u+.17f*n,.21f,-.03f,.08f,.069f,.73f,.1f),
                    Aspect.Moon=>new(.25f-.34f*u,.37f+.46f*u,.13f,.138f,-.02f,.038f+.07f*u),
                    _=>new(.63f-.25f*u,.81f*u-.09f,.064f,.008f,-.049f,.078f)
                };
                EarLock path=art.Path switch {
                    AspectBranch.Phoenix=>new(.52f+.35f*bow+j,.64f*u-.22f,.18f,.011f,-.14f,.092f,.84f),
                    AspectBranch.Caldera=>new(.31f+.11f*n,.18f*u+.06f,-.049f,-.006f,-.027f,.07f,.72f),
                    AspectBranch.Glacier=>new(.51f-.29f*u,.33f+.22f*bow,.033f,-.016f,-.012f,.105f,1.06f),
                    AspectBranch.Snowfall=>new(.31f+.27f*u,-.51f+.23f*u,.13f,.09f,.064f,.107f,.52f),
                    AspectBranch.Orchard=>new(.32f+.26f*bow+.09f*n,.66f*u-.09f+j,-.083f,.079f,-.059f,.125f,.57f),
                    AspectBranch.Briar=>new(.61f-.29f*u+j,.16f+.39f*u+.18f*n,.062f,-.01f,.079f,.041f,1.21f),
                    AspectBranch.Tempest=>new(.37f+.16f*bow,.42f*u-.14f,.29f,.156f,-.065f,.138f,.51f,.141f),
                    AspectBranch.Lightning=>new(.48f+.32f*u,.28f+u*.47f+.18f*n,.01f,-.012f,.019f,.036f,1.15f,.138f),
                    AspectBranch.Aurora=>new(.81f-.14f*u,.48f*u-.31f,.22f,-.06f,.13f,.118f,.51f,.157f),
                    AspectBranch.Eclipse=>new(.56f+.2f*bow+j,-.64f+.51f*u+j,.126f,.14f,.08f,.063f,.69f,.137f),
                    AspectBranch.Daybreak=>new(.47f-.39f*u,.49f+.28f*u+j,.064f,-.05f,.049f,.054f,.79f),
                    AspectBranch.Starfall=>new(.8f+.33f*u+j,-.27f-.19f*bow+j,.21f,.072f,.198f,.053f+.02f*n),
                    _=>baseLock
                };
                return new EarLock(baseLock,path,art.At(.81f));
            }
        }
    }
}
