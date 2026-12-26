using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Each attachment is an axolotl-like spray of stalks. The upper
        // stalk reaches over its neighbours. The lower ones trail or hook
        // around the shoulder. Coordinates here are outward, up and aft.
        static Vector3 GillLine(SurfaceArt art,float t,float f,float longRay,float seed)
        {
            float q=t*t, bow=Sin(PI*t), crest=1-f, band=Sin(PI*f);
            float lift=1-2*f, wave=Sin(8.2f*t+seed);
            float step=2*Abs(Repeat(3.5f*t+seed*.14f,2)-1)-1;
            float rise=.76f+.24f*longRay;
            var line=art.Family switch {
                Aspect.Fire=>new Vector3((.71f+.32f*f)*t+.13f*wave*q,
                    (.49f+1.23f*lift)*rise*t+.47f*q-.22f*bow,
                    (.64f+.56f*f)*t+.23f*bow+.21f*wave*q),
                Aspect.Frost=>new Vector3((.89f+.51f*longRay)*t,
                    (.24f+1.29f*lift)*rise*t-.16f*q,
                    (.28f+.92f*band+.16f*longRay)*t),
                Aspect.Bloom=>new Vector3(.86f*t+.36f*bow+.19f*longRay*q,
                    (.28f+.91f*lift)*t+.27f*Sin(PI*t+f)*t,
                    (.81f+.71f*band)*rise*t-.16f*wave*q),
                Aspect.Storm=>new Vector3(.94f*t+.2f*wave*t,
                    (.23f+.89f*lift)*rise*t+.21f*Sin(10*t+2*f)*t,
                    (1.22f+.65f*crest+.41f*longRay)*t),
                Aspect.Moon=>new Vector3(.71f*t+.52f*bow,
                    (.96f*lift+.16f)*t+.66f*bow+.43f*q,
                    (.57f+1.11f*f)*t+.38f*bow),
                _=>new Vector3((.73f+.44f*band)*t,
                    (1.28f*lift+.31f)*rise*t,
                    (.32f+1.18f*band+.24f*longRay)*t)
            };
            if(art.Path==AspectBranch.None)return line;

            float sweep=.81f+.19f*Cos(6*f);
            float curl=4.89f*t+.62f*f;
            var next=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.94f*t+.23f*bow,
                    (.32f+1.36f*lift)*t+.69f*q-.29f*bow,
                    (1.51f+.8f*crest-.77f*band)*t+.14f*wave*t),
                AspectBranch.Caldera=>new Vector3((.78f+.54f*longRay)*t+.096f*bow,
                    (.26f+.97f*lift)*rise*t+.19f*q+.074f*wave*t,
                    (.29f+.51f*band+.43f*longRay)*t-.11f*bow),
                AspectBranch.Glacier=>new Vector3((.67f+.17f*f)*t,
                    (1.79f-1.91f*f)*rise*t+.22f*longRay*t,
                    (.27f+1.22f*f+.26f*longRay)*t),
                AspectBranch.Snowfall=>new Vector3((1.03f+.52f*band)*t,
                    (.23f+.97f*lift)*rise*t-.71f*q+.22f*bow,
                    (1.33f-.58f*f+.19f*longRay)*t),
                AspectBranch.Orchard=>new Vector3((.91f+.35f*longRay)*t+.19f*bow,
                    (.34f+1.21f*lift)*t+.18f*Cos(seed)*q,
                    (.43f+.72f*band)*t+.18f*bow),
                AspectBranch.Briar=>new Vector3(.89f*t+.17f*wave*t,
                    (1.23f*lift+.21f)*t+.32f*Sin(curl)*q,
                    (.76f+.71f*longRay)*t+.49f*bow-.24f*q),
                AspectBranch.Tempest=>new Vector3((.67f+.43f*band)*t+.17f*Sin(curl)*t,
                    (.24f+.61f*lift)*t+.29f*Sin(7*t+f)*t,
                    (1.36f+.21f*wave)*t),
                AspectBranch.Lightning=>new Vector3((.86f+.39f*longRay)*t+.13f*step*t,
                    (.16f+1.29f*lift)*t+.38f*step*t,
                    (1.63f-.42f*f+.28f*longRay)*t-.23f*step*t),
                AspectBranch.Aurora=>new Vector3(.89f*t+.31f*Sin(5*t+2*f)*t,
                    (.25f+1.04f*lift)*t+.27f*Sin(8*t+4*f)*t,
                    (1.89f+.72f*longRay+.33f*band)*t),
                AspectBranch.Eclipse=>new Vector3(.79f*t+.48f*bow-.17f*wave*t,
                    (.11f+1.28f*lift)*t-.49f*q+.29f*Cos(curl)*q,
                    (1.17f+.54f*longRay)*t+.31f*Sin(curl)*q),
                AspectBranch.Daybreak=>new Vector3((.68f+.84f*band)*t,
                    (1.26f*lift+.47f)*sweep*t+.35f*q,
                    (.16f+.76f*f+.32f*longRay)*t-.19f*bow),
                _=>new Vector3(.78f*t+.24f*bow,
                    (.13f+.76f*lift)*t+.53f*bow-.72f*q*q,
                    (1.35f+.73f*crest+.17f*longRay)*t)
            };
            return Vector3.Lerp(line,next,art.At(t));
        }

        // A stalk can flatten to a translucent blade, keep its needle
        // section or widen around an inner seam of molten rock.
        static Vector2 GillWidth(SurfaceArt art,float t)
        {
            float bow=Max(0,Sin(PI*t)),leaf=Pow(bow,.72f),lip=1-Ease(.86f,1,t);
            float tooth=1-t;
            var radius=art.Family switch {
                Aspect.Fire=>new Vector2(.113f*leaf+.04f*tooth,.074f*leaf),
                Aspect.Frost=>new Vector2(.139f,.072f)*Pow(tooth,.64f),
                Aspect.Bloom=>new Vector2(.174f*leaf+.033f*tooth,.054f*leaf),
                Aspect.Storm=>new Vector2(.119f,.068f)*Sqrt(tooth),
                Aspect.Moon=>new Vector2(.15f,.055f)*leaf,
                _=>new Vector2(.143f,.061f)*Sqrt(tooth)
            };
            var next=art.Path switch {
                AspectBranch.Phoenix=>new Vector2(.048f*tooth+.105f*leaf,.065f*leaf),
                AspectBranch.Caldera=>new Vector2(.12f+.014f*Cos(16*t),.101f)*(1-Ease(.94f,1,t)),
                AspectBranch.Glacier=>new Vector2(.154f,.111f)*(1-Ease(.54f,1,t)),
                AspectBranch.Snowfall=>new Vector2(.071f,.038f)*leaf,
                AspectBranch.Orchard=>new Vector2(.067f+.054f*t,.061f)*lip,
                AspectBranch.Briar=>new Vector2(.099f,.079f)*Pow(tooth,.57f),
                AspectBranch.Tempest=>new Vector2(.172f,.109f)*Sqrt(bow),
                AspectBranch.Lightning=>new Vector2(.076f,.043f)*Sqrt(tooth),
                AspectBranch.Aurora=>new Vector2(.211f,.028f)*leaf,
                AspectBranch.Eclipse=>new Vector2(.086f,.064f)*Sqrt(tooth),
                AspectBranch.Daybreak=>new Vector2(.148f,.064f)*leaf,
                AspectBranch.Starfall=>new Vector2(.052f,.039f)*(tooth+.84f*Rounded((t-.92f)/.067f))*lip,
                _=>radius
            };
            return Vector2.Lerp(new Vector2(.116f,.057f)*leaf,Vector2.Lerp(radius,next,art.At(t)),art.Grow(t));
        }

        static Color GillTone(SurfaceArt art,float t,float angle,bool blade)
        {
            float rim=Pow(Abs(Cos(angle)),4);
            float rib=Pow(Abs(Sin(angle)),8);
            float radial=.18f+.52f*t+.28f*rim+.13f*rib;
            if(blade)radial+=.087f;
            if(art.Family==Aspect.Bloom)radial+=.073f*Cos(27*t+2*angle);
            float value=art.Path switch {
                AspectBranch.Caldera=>.12f+.19f*t+.58f*Pow(Abs(Sin(angle+.49f*Sin(11*t))),9)
                    +(blade?.43f*Ease(.87f,.93f,t):.72f*Ease(.935f,.99f,t)),
                AspectBranch.Glacier=>.24f+.55f*t+.23f*Cos(3*angle+.37f),
                AspectBranch.Lightning=>.21f+.67f*rim+.22f*t,
                AspectBranch.Eclipse=>.076f+.21f*t+.62f*rim+.39f*Pow(Abs(Sin(angle+.44f*Sin(7*t))),8),
                AspectBranch.Starfall=>.24f+.26f*rim+.56f*Ease(.45f,.91f,t),
                _=>radial
            };
            var shade=art.Paint(Lerp(radial,value,art.At(t)));
            if(art.Path==AspectBranch.Orchard)
                shade=Mix(shade,Hex(0x377540),art.Power*(1-Ease(.23f,blade?.54f:.77f,t)));
            return shade;
        }

        void GillFrond(SurfaceArt art,Func<float,Vector3> natural,Vector3 seat,int sign,int ray,float rank,
            float f,int joint,int tip)
        {
            float size=.56f+.44f*rank;
            float phase=5.7f*f+.24f*Sin(2.4f*ray);
            float seed=.7f*phase+1.2f*(ray&1);
            float longRay=(1-.73f*(ray&1))*(.84f+.16f*Cos(5.72f*ray));
            bool high=HasLegs;
            bool shell=Has(Trait.Shell);
            var root=natural(0);
            Vector3 Local(Vector3 v)
            {
                if(shell){v.x+=.24f*v.z;v.y*=.83f;}
                if(high && v.y<0)v.y*=.28f;
                return new Vector3(sign*v.x,v.y,v.z)*size;
            }
            Vector3 Axis(float t)
            {
                var target=Vector3.Lerp(root,seat,t)+Local(GillLine(art,t,f,longRay,seed));
                return Vector3.Lerp(natural(t),target,art.Grow(t));
            }
            Skin Bind(float t)=>new(joint,tip,Ease(.45f,.92f,t));
            var across=new Vector3(0,1,(2*f-1)*.91f);
            Color Paint(float t,float a)
            {
                var plain=Mix(Colors.Base,Mix(Colors.Accent,Colors.Glow,t*t),Ease(0,.37f,t));
                return Mix(plain,GillTone(art,t,a,false),art.Grow(t));
            }
            bool stone=art.Path==AspectBranch.Caldera || art.Family==Aspect.Frost && art.Path!=AspectBranch.Snowfall;
            bool film=art.Path==AspectBranch.Aurora && art.Power>=.6f;
            float sway=size*(.099f+.032f*longRay)*(stone?.44f:1);
            int first=mesh.Count;
            mesh.Tube(Axis,t=>GillWidth(art,t)*(.83f+.17f*size),t=>Paint(t,0),Bind,
                Finish.Petal,32,stone?8:12,across,0,Paint);
            if(art.Path==AspectBranch.Caldera)
            {
                // Turn the last rings back inside the basalt lip. The
                // luminous throat is recessed in the shaft of the gill.
                var recess=(Axis(1)-Axis(.9f))*art.Power;
                for(int v=first;v<mesh.Count;v++)
                {
                    var uv=mesh.Parameters(v);
                    float lip=Ease(.78f,.935f,uv.w);
                    float inset=Ease(.94f,1,uv.w);
                    inset-=lip*(1-inset)*(.23f*uv.x+.12f*uv.y);
                    if(lip>0)mesh.SetPosition(v,mesh.Position(v)-inset*recess);
                }
            }
            DetailRange(first,film?Detail.SideFilm:Detail.Side,phase,sway);

            // Lamellae emerge in the gaps between existing ones. Following
            // the parent skin and phase at each fork keeps the seams shut
            // as the fan pumps. Different growth fronts change the length,
            // direction and cross section of these smaller fronds.
            int initial=genes[Trait.GillFrills]-1;
            int count=initial+1+RoundToInt(2*art.Strength);
            bool fine=art.Path is AspectBranch.Snowfall or AspectBranch.Phoenix or AspectBranch.Lightning;
            if(fine)count+=RoundToInt(3*art.Power);
            for(int i=0;i<count;i++)
            {
                float n=i<initial?.417f+.129f*i:(i-initial) switch {
                    0=>.29f,1=>.482f,2=>.741f,3=>.61f,4=>.84f,_=>.355f
                };
                float side=(i&1)==0?1:-1;
                float vane=Cos(i*2.39996f+seed);
                float amount=art.At(n);
                float y=1-2*f;
                float reach=.92f+.21f*vane;
                float angle=i*2.39996f;
                var delta=art.Family switch {
                    Aspect.Fire=>new Vector3(.22f+.11f*vane,.43f+.11f*side,.14f),
                    Aspect.Frost=>new Vector3(.36f,.21f*y+.064f*side,.31f+.081f*side),
                    Aspect.Bloom=>new Vector3(.31f,.16f*side,.29f),
                    Aspect.Storm=>new Vector3(.16f,.12f*side,.67f),
                    Aspect.Moon=>new Vector3(.38f,.13f*y,.34f),
                    _=>new Vector3(.32f,.37f*y,.27f)
                };
                var next=art.Path switch {
                    AspectBranch.Phoenix=>new Vector3(.23f,.25f*y+.17f*side,.57f),
                    AspectBranch.Caldera=>new Vector3(.34f,.23f*y+.071f*side,.13f),
                    AspectBranch.Glacier=>new Vector3(.21f,.41f*Max(.19f,y+.47f),.21f),
                    AspectBranch.Snowfall=>new Vector3(.25f,-.41f,.21f*side),
                    AspectBranch.Orchard=>new Vector3(.39f,.37f*Sin(angle),.37f*Cos(angle)),
                    AspectBranch.Briar=>new Vector3(.27f,.24f*side,-.23f),
                    AspectBranch.Tempest=>new Vector3(.24f,.13f*side,.38f),
                    AspectBranch.Lightning=>new Vector3(.31f,.33f*side,.55f),
                    AspectBranch.Aurora=>new Vector3(.25f,.12f*y,.91f),
                    AspectBranch.Eclipse=>new Vector3(.31f,-.42f,.26f),
                    AspectBranch.Daybreak=>new Vector3(.46f,.34f*y,.13f),
                    AspectBranch.Starfall=>new Vector3(.13f,-.46f,.49f+.12f*vane),
                    _=>delta
                };
                var fork=Vector3.Lerp(delta,next,amount)*reach;
                float width=art.Family switch {
                    Aspect.Fire=>.063f, Aspect.Frost=>.055f, Aspect.Bloom=>.097f,
                    Aspect.Storm=>.061f, Aspect.Moon=>.087f, _=>.069f
                };
                width=Lerp(width,art.Path switch {
                    AspectBranch.Phoenix=>.067f, AspectBranch.Caldera=>.086f,
                    AspectBranch.Glacier=>.094f, AspectBranch.Snowfall=>.036f,
                    AspectBranch.Orchard=>.133f, AspectBranch.Briar=>.069f,
                    AspectBranch.Tempest=>.129f, AspectBranch.Lightning=>.034f,
                    AspectBranch.Aurora=>.053f, AspectBranch.Eclipse=>.042f,
                    AspectBranch.Daybreak=>.086f, AspectBranch.Starfall=>.029f,
                    _=>width
                },amount);
                float join=art.Path switch {
                    AspectBranch.Orchard=>Lerp(n,.78f+.06f*vane,amount),
                    AspectBranch.Phoenix=>Lerp(n,.21f+.064f*i,amount),
                    AspectBranch.Snowfall=>Lerp(n,.22f+.071f*i,amount),
                    _=>n
                };
                float extent=i<initial?1:Ease(.04f,.6f+.19f*(i-initial),art.Strength);
                var origin=Axis(join);
                var plain=natural(join+.136f)-natural(join)+
                    new Vector3(sign*.131f,.164f*y,.066f)*(.61f+.74f*Ease(.2f,1,rank));
                var bend=art.Family switch {
                    Aspect.Fire=>new Vector3(.06f,.09f,-.07f*side),
                    Aspect.Bloom=>new Vector3(.112f,.07f*side,0),
                    Aspect.Moon=>new Vector3(.12f,.112f,0),
                    _=>Vector3.zero
                };
                var curl=art.Path switch {
                    AspectBranch.Phoenix=>new Vector3(.01f,.092f,.04f),
                    AspectBranch.Caldera=>Vector3.zero,
                    AspectBranch.Snowfall=>new Vector3(.042f,.046f,.02f),
                    AspectBranch.Orchard=>new Vector3(-.07f,.062f*Sin(angle),.062f*Cos(angle)),
                    AspectBranch.Briar=>new Vector3(.13f,.02f,.11f),
                    AspectBranch.Tempest=>new Vector3(.064f,.087f*side,.021f),
                    AspectBranch.Lightning=>new Vector3(-.04f,-.084f*side,0),
                    AspectBranch.Aurora=>new Vector3(.062f,.12f*side,0),
                    AspectBranch.Eclipse=>new Vector3(.15f,-.03f,.097f),
                    AspectBranch.Starfall=>new Vector3(.017f,.1f,.087f),
                    _=>bend
                };
                Vector3 BranchLine(float t)
                {
                    float arc=Sin(PI*t);
                    if(art.Path==AspectBranch.Lightning)
                        arc=Lerp(arc,1-Abs(2*Repeat(1.7f*t,1)-1),amount);
                    var tipOffset=Local(fork*t+Vector3.Lerp(bend,curl,amount)*arc);
                    var bud=plain*t+Vector3.right*(sign*.067f*arc);
                    return origin+extent*Vector3.Lerp(bud,tipOffset,art.Grow(join));
                }
                Vector2 Section(float t)
                {
                    float leaf=Max(0,Sin(PI*t));
                    float drop=Sqrt(1-t*t);
                    float shape=art.Family switch {
                        Aspect.Frost=>1-t,
                        Aspect.Bloom or Aspect.Moon=>Pow(leaf,.74f),
                        _=>Sqrt(1-t)
                    };
                    shape=Lerp(shape,art.Path switch {
                        AspectBranch.Caldera=>1-Ease(.67f,1,t),
                        AspectBranch.Glacier=>1-Ease(.47f,1,t),
                        AspectBranch.Phoenix or AspectBranch.Orchard or AspectBranch.Tempest=>Sqrt(leaf),
                        AspectBranch.Briar=>Pow(1-t,1.34f),
                        AspectBranch.Starfall=>.53f*drop+.84f*Rounded((t-.91f)/.069f)*(1-Ease(.93f,1,t)),
                        _=>shape
                    },amount);
                    float thickness=stone?.69f:film?.22f:.44f;
                    return Vector2.Lerp(new Vector2(.037f,.024f)*drop,
                        new Vector2(1,thickness)*shape*width*size,art.Grow(join))*extent;
                }
                Color Tint(float t,float a)=>Mix(Mix(Colors.Accent,Colors.Glow,t),
                    GillTone(art,t,a,true),art.Grow(join));
                float follow=Min(1,join+.27f*extent);
                var face=art.Path==AspectBranch.Orchard?
                    Vector3.Lerp(across,new Vector3(0,Cos(angle),-Sin(angle)),amount):across;
                first=mesh.Count;
                mesh.Tube(BranchLine,Section,t=>Tint(t,0),t=>Bind(Lerp(join,follow,t)),
                    Finish.Petal,12,8,face,0,Tint);
                var mark=film && i%3!=0 || art.Path==AspectBranch.Starfall && i%3==0?Detail.SideFilm:
                    i%3==0 && art.Family is Aspect.Fire or Aspect.Sun or Aspect.Storm?Detail.SideEdge:Detail.Side;
                DetailRange(first,mark,phase,sway,join,follow);
            }
        }
    }
}
