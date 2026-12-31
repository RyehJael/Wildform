using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Local coordinates are outward, upward and half-width. Keeping
        // the two cups on separate curves lets the cleft open, hook or
        // face back into itself without rotating the skull attachment.
        static Vector3 PinnaFork(SurfaceArt art,float t,bool lower)
        {
            float bow=Sin(PI*t);
            float wave=Sin(Tau*t);
            float lobe=Sqrt(Max(0,1-t*t));
            float tip=1-t;
            float cut=Abs(2*PingPong(t*3.4f,1)-1);
            float barbs=Pow(1-Abs(Repeat(4*t+.3f,1)*2-1),3);
            float curl=Sin(1.55f*PI*t);
            float shelf=Ease(.42f,.50f,t)-Ease(.72f,.78f,t);
            float plate=Clamp01(tip*3.5f);
            float twin=lower?.71f:1;
            float rise=lower?.13f:.08f;
            Vector3 family=art.Family switch {
                // Tongues lean apart, then return to the rising column.
                Aspect.Fire=>new((lower?1.14f:.47f)*t+.115f*wave*twin,
                    (lower?.98f:1.42f)*t-(lower?.28f:.06f)*bow,
                    tip*(1+.44f*bow+.34f*Sin(12*t))),
                Aspect.Frost=>new((lower?.91f:.21f)*t,(lower?.84f:1.32f)*t,
                    Min(1.1f-.33f*t,tip*1.78f)*(.79f+.32f*cut)),
                Aspect.Bloom=>new((lower?1.24f:.72f)*t-(lower?-.08f:.27f)*bow,
                    (lower?.36f:1.11f)*t-rise*bow,
                    lobe*(.89f+.59f*bow)),
                Aspect.Storm=>new((lower?1.46f:.84f)*t+.12f*curl,
                    (lower?.36f:1.19f)*t+(lower?-.24f:.19f)*wave,
                    tip*(.88f+.52f*bow+.29f*Cos(11*t))),
                Aspect.Moon=>new((lower?1.32f:.99f)*t+(lower?.08f:-.38f)*bow,
                    (lower?.83f:1.12f)*t+(lower?-.39f:.23f)*bow,
                    tip*(.98f+.29f*bow)),
                _=>new((lower?1.04f:.44f)*t,(lower?.58f:1.45f)*t,
                    lobe*(.84f+.49f*bow)*(1-.42f*t))
            };
            Vector3 path=art.Path switch {
                AspectBranch.Phoenix=>new((lower?1.58f:1.27f)*t-.23f*bow,
                    (lower?.74f:1.39f)*t+(lower?-.13f:.23f)*bow,
                    lobe*(1-.62f*t+.37f*bow-.45f*barbs*bow)),
                AspectBranch.Caldera=>new((lower?1.03f:.24f)*t,(lower?.31f:.93f)*t,
                    plate*(.97f+.36f*shelf+.24f*Ease(.6f,.75f,t))),
                AspectBranch.Glacier=>new((lower?.77f:.39f)*t,(lower?.41f:1.68f)*t,
                    Min(1-.22f*t,4*tip)*(.94f+.17f*shelf)),
                AspectBranch.Snowfall=>new((lower?1.17f:.97f)*t,(lower?-.16f:.44f)*t+
                    (lower?.16f:.48f)*bow,lobe*(1+.21f*Cos(13*t)+.34f*t)),
                AspectBranch.Orchard=>new((lower?1.15f:.53f)*t+(lower?.19f:-.21f)*bow,
                    (lower?.92f:1.16f)*t-.15f*bow,lobe*(.85f+.93f*t+.26f*bow)),
                AspectBranch.Briar=>new((lower?1.46f:1.11f)*t-(lower?.23f:-.17f)*bow,
                    (lower?.52f:.71f)*t+(lower?-.39f:.42f)*bow,tip*(.8f+1.11f*barbs*bow)),
                AspectBranch.Tempest=>new((lower?1.19f:.6f)*t+(lower?-.04f:-.06f)*wave,
                    (lower?.16f:.89f)*t+(lower?.14f:.16f)*bow,lobe*(1.19f+.27f*Sin(16*t))),
                AspectBranch.Lightning=>new((lower?1.47f:.62f)*t+.27f*(cut-1)*t,
                    (lower?.6f:1.32f)*t+(lower?.39f:-.1f)*(cut-1)*t,
                    tip*(.79f+.62f*cut)),
                AspectBranch.Aurora=>new((lower?1.72f:1.63f)*t,
                    (lower?.11f:.74f)*t+(lower?-.1f:.21f)*bow+.16f*wave,
                    lobe*(.84f+.32f*Sin(10*t))),
                AspectBranch.Eclipse=>new((lower?1.21f:.79f)*t+.09f*bow,
                    (lower?-.43f:.89f)*t+(lower?.42f:.45f)*bow,
                    tip*(.93f+.28f*wave)),
                AspectBranch.Daybreak=>new((lower?1.34f:.15f)*t+.23f*bow,
                    (lower?.11f:1.22f)*t+.17f*bow,tip*(1+.76f*barbs*bow)),
                AspectBranch.Starfall=>new((lower?1.52f:1.62f)*t,
                    (lower?-.53f:.44f)*t+(lower?.14f:.61f)*bow,tip*(.98f+.42f*Sin(8*t))),
                _=>family
            };
            return Vector3.Lerp(family,path,art.At(t));
        }

        // A graduated row of lamellae forms the outer half of the
        // upright ear. The index f runs from the cheek to the high tip.
        // Bow, spacing and reach follow the row as well as each blade.
        // Every leaflet runs from the shared cartilage to its own free
        // tip. Keep the midrib fixed while the blade rolls into a petal
        // or hardens into a recurved woody hook.
        static Vector3 PinnaLeaf(SurfaceArt art,float t,float f,float alternating)
        {
            float bow=Max(0,Sin(PI*t));
            float lobed=Pow(bow,.52f);
            float tall=Sin(PI*f);
            float end=1-f;
            float offset=alternating*.084f;
            float flare=.62f+.32f*tall+offset-.24f*f;
            var leaf=new Vector3(flare*t-.037f*bow,
                (.11f+.68f*f)*t-.14f*bow,lobed*(1.13f+.39f*bow)*(1.16f-.34f*t));
            var mature=art.Path switch {
                AspectBranch.Orchard=>new Vector3((.55f+.39f*tall)*t+.16f*bow*end,
                    (-.21f+.96f*f+offset)*t-.08f*bow,
                    lobed*(.74f+1.52f*t)*(1-.18f*Ease(.83f,1,t))),
                AspectBranch.Briar=>new Vector3((.53f+.39f*end+offset)*t+.12f*bow,
                    (.27f+.35f*f)*t+.43f*bow,
                    Min(t*3.2f,(1-t)*1.56f)*(1.16f-.76f*t)),
                _=>leaf
            };
            return Vector3.Lerp(leaf,mature,art.At(t));
        }

        static float PinnaInk(SurfaceArt art,float t,float u,float v,bool cup,float phase)
        {
            float edge=Ease(.74f,.99f,Abs(u));
            float lip=Pow(Max(0,1-Abs(Abs(u)-.69f)*5),2);
            float stripe=Pow(.5f+.5f*Cos(13*u+3*t+phase),5);
            float mid=Pow(1-Abs(u),5);
            float web=.5f+.5f*Sin(29*t-8*Abs(u)+phase);
            float vein=Pow(web,8)*(1-edge);
            float facet=Abs(2*PingPong(1.43f*t+.82f*u,1)-1);
            float pool=cup?.33f:.46f;
            float warm=.32f+.43f*t+.18f*stripe;
            float family=art.Family switch {
                Aspect.Fire=>warm+.14f*lip+.14f*edge,
                Aspect.Frost=>.25f+.39f*facet+.19f*t+.24f*edge,
                Aspect.Bloom=>.28f+.32f*t+.21f*vein+.36f*mid+.23f*edge,
                Aspect.Storm=>pool+.26f*Sin(t*8+3*u)+.34f*lip+.16f*edge,
                Aspect.Moon=>.28f+.33f*t+.24f*edge+.21f*lip,
                _=>.35f+.41f*t+.18f*stripe+.31f*lip
            };
            float path=art.Path switch {
                AspectBranch.Phoenix=>warm+.26f*vein+.31f*mid,
                AspectBranch.Caldera=>.13f+.12f*facet+.16f*vein+.72f*lip+.31f*mid,
                AspectBranch.Glacier=>.15f+.46f*facet+.28f*stripe+.29f*edge,
                AspectBranch.Snowfall=>.43f+.29f*t+.17f*stripe+.22f*edge,
                AspectBranch.Orchard=>.24f+.53f*t+.23f*stripe+.24f*edge,
                AspectBranch.Briar=>.16f+.22f*stripe+.26f*mid+.36f*t*t,
                AspectBranch.Tempest=>.12f+.37f*stripe+.38f*t+.14f*edge,
                AspectBranch.Lightning=>.11f+.31f*t+.66f*lip+.69f*mid,
                AspectBranch.Aurora=>.49f+.19f*Sin(u*3+phase+4*t)+.19f*edge,
                AspectBranch.Eclipse=>.09f+.16f*stripe+.68f*edge+.45f*lip+.14f*t*t,
                AspectBranch.Daybreak=>.34f+.57f*t+.27f*stripe+.13f*edge,
                AspectBranch.Starfall=>.14f+.54f*t*t+.51f*mid+.34f*lip,
                _=>family
            };
            float inner=cup?Ease(.21f,.94f,v)*Sin(PI*t):0;
            return Lerp(family,path,art.At(t))-.21f*inner;
        }

        void SculptSpray(int s,Vector3 seat,int joint,float rank,bool split,bool crown,SurfaceArt art)
        {
            float maturity=Ease(.23f,1,rank);
            float h=height*(.565f+.672f*rank)*(1-.18f*L(Trait.EquineHead));
            float w=PinnaWidth(rank,false);
            float growth=split?L(Branch.SplitEars):art.Strength;
            float sweep=Has(Trait.EquineHead)?.276f:.352f;
            float roll=.143f*maturity*(HasSlot(Slot.Back)?.67f:1);
            float bend=Has(Trait.EquineHead) && !HasMouthpiece && !crown?-.156f:.043f;
            bool horn=Has(Trait.Horn);
            float spread=crown?.192f:.024f;
            var root=seat-new Vector3(.089f*s,.142f,-.036f);
            bool crystal=art.Path==AspectBranch.Glacier;
            bool polar=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            bool hook=art.Path is AspectBranch.Briar or AspectBranch.Eclipse;
            // The first two levels open the margin. Subsequent shoots
            // alternate between established leaves without moving their roots.
            int count=split?1:7;

            // Each lobe is a closed pinna with a rolled helix and an
            // indented bowl. Leaf veins rise from the actual front lamina.
            // All branches begin inside the same upper cup.
            Vector3 Upper(float t)
            {
                float native=Pow(1-t,.724f)*(1.073f+.355f*Sin(PI*t))*
                    (1+maturity*(.192f*Sin(PI*t)-.231f*t*t));
                var start=new Vector3((sweep+.087f*t)*t+roll*(.711f*t*t-.319f*Sin(PI*t)),
                    t*(1-.176f*roll*t*t),native);
                var shape=PinnaFork(art,t,false);
                if(!split)
                {
                    // The rachis stays steeper than a free fork. This
                    // leaves a continuous outside edge for the leaf row.
                    shape.x=.18f*t+.36f*shape.x;
                    shape.y=.47f*t+.61f*shape.y;
                    shape.z*=.73f;
                }
                return Vector3.Lerp(start,shape,split?.45f+.55f*art.Grow(t):art.Grow(t));
            }
            Vector3 Core(float t)
            {
                var path=Upper(t);
                float x=h*path.x+spread*Sin(1.441f*t);
                // A single forehead horn sits just inside a raised
                // lobe. Let the cup lean out before the rim widens.
                if(horn)x+=w*.51f*Ease(0,.33f,t);
                if(crown)x=Max(x,(.51f*h+.16f)*t);
                return root+new Vector3(s*x,h*path.y,h*roll*t*t*t+bend*t-.073f*Sin(PI*t));
            }

            for(int j=0;j<=count;j++)
            {
                bool upper=j==0;
                bool cup=upper || split;
                float f=upper || split?0:(j-1f)/(count-1);
                float join=upper?0:split?.13f:.14f+.63f*f;
                float shoot=cup?1:Ease(.08f+.52f*f+.11f*(j%2),.65f+.32f*f,growth);
                if(shoot<=0)continue;
                float phase=upper?0:split?2.1f:.6f+4.5f*f;
                float scale=upper?1:split?.59f+.41f*growth:shoot;
                float sway=h*(upper?.082f:split?.118f:.139f)*scale;
                float odd=j%2==0?1:-1;
                var anchor=Core(join);
                int rows=upper?52:split?44:26;
                int sides=cup?32:16;

                // Preserve the split's second cartilage at rank one.
                // Leaf pairs unfurl from the low rim towards the point.
                Vector3 Trace(float t,out float radius)
                {
                    if(upper)
                    {
                        radius=w*Upper(t).z*Ease(0,.21f,t);
                        return Core(t);
                    }
                    float k=.45f+.55f*art.Grow(t);
                    float bow=Max(0,Sin(PI*t));
                    float z=t*(.059f+.06f*f)+.036f*bow;
                    Vector3 form;
                    if(split)
                    {
                        var original=new Vector3(1.206f*t*(1-t)+(.43f+.49f*growth)*t*t,
                            .04f*t*(1-t)+(.193f+.337f*growth)*t*t,
                            .59f*Pow(1-t,.614f)*(.73f+bow));
                        form=PinnaFork(art,t,true);
                        form.x*=scale;
                        form.y*=scale;
                        form.z*=.78f*scale;
                        form=Vector3.Lerp(original,form,k);
                    }
                    else
                    {
                        form=PinnaLeaf(art,t,f,odd);
                        // Immature leaflets hug the helix. The full blades
                        // spread out from the edge as their veins extend.
                        form.x*=shoot;
                        form.y=shoot*(form.y+.24f*(1-shoot)*t);
                        form.z*=shoot*.122f;
                        z=shoot*(z+.038f*odd*bow);
                    }
                    radius=(split?w:h)*form.z*(split?Ease(0,.105f,t):1);
                    return anchor+new Vector3(s*form.x,form.y,z+shoot*k*.062f*Sin(t*6+phase)*bow)*h;
                }

                // The inside of a tight curl can be narrower than the
                // ear itself. Keep part of the root-to-tip heading in
                // every section so the lip doesn't turn inside out.
                int startLobe=mesh.Count;
                float flexBase=h*.082f;
                Vector4 Flex(float t,float u)
                {
                    // At the join, inherit the displacement of the upper
                    // fold. Only the free part of a leaf builds up a lag.
                    float free=upper?1:Ease(.035f,.83f,t);
                    float across=join+(1-join)*t;
                    float stiff=Lerp(1,crystal?.39f:hook?.85f:1,art.Power);
                    return new Vector4(0,across,(phase+.38f*u*Sin(PI*t))*free,Lerp(flexBase,sway,free)*stiff);
                }
                var chord=(Trace(1,out _)-Trace(0,out _)).normalized;
                for(int i=0;i<=rows;i++)
                {
                    float t=i/(float)rows;
                    var center=Trace(t,out float radius);
                    float step=cup?.24f:.17f;
                    var tangent=Trace(Min(1,t+step),out _)-Trace(Max(0,t-step),out _);
                    var direction=tangent.normalized+.78f*chord;
                    var right=new Vector3(s*direction.y,-s*direction.x,0).normalized;
                    float k=art.Grow(t);
                    float q=art.At(t);
                    float flute=Sin(PI*t);
                    float thickness=cup?.46f:.23f;
                    float size=Max(.00024f,radius);
                    int start=mesh.Count;
                    var bind=new Skin(head,joint,Ease(0,.307f,join+(1-join)*t));
                    for(int a=0;a<sides;a++)
                    {
                        float angle=Tau*a/sides;
                        float u=Cos(angle),v=Sin(angle);
                        float rim=Pow(Max(0,1-Abs(Abs(u)-.69f)*4.4f),2);
                        float fold=cup?.47f*u*u+.18f*rim:-.19f*u*u+.12f*Pow(1-Abs(u),4);
                        float depth=thickness*v+flute*fold;
                        if(crystal)depth=Lerp(depth,Sign(v)*(.6f-.43f*Abs(u))*thickness,q);
                        float bevel=cup?.073f:.047f;
                        depth+=k*bevel*flute*Sin(9*u+5*t+phase);
                        float span=upper && horn && u<0?u*(1+.32f*u):u;
                        var point=center+size*(span*right+depth*Vector3.back);
                        float ink=PinnaInk(art,t,u,v,cup,phase);
                        var colour=Shade(art.Paint(ink),.71f+.29f*k);
                        if(!split)
                        {
                            var native=Mix(Colors.Base,Colors.Belly,.59f*Ease(.18f,.86f,v));
                            colour=Mix(native,colour,k);
                            if(art.Path==AspectBranch.Orchard && !cup)
                                colour=Mix(colour,Hex(0x50803c),q*Ease(.32f,0,t));
                        }
                        mesh.Point(point,colour,bind,Finish.Petal,u,v,t);
                    }
                    if(i>0)mesh.Band(start-sides,sides,s<0);
                    SurfaceRange(start,polar?Detail.EarFilm:Detail.Pinna,id=>Flex(t,mesh.Parameters(id).x));
                }

                // Trace the rolled inner ridge on the cups and the midrib
                // on each leaf. Use the very same skin and flex samples as
                // the wall beneath them, including on sheer polar silk.
                for(int edge=0;edge<(cup?2:1);edge++)
                {
                    int col=cup?(edge==0?4:12):4;
                    float u=mesh.Parameters(startLobe+col).x;
                    float size=upper?w*.044f:split?w*.033f:h*.007f*shoot;
                    if(polar)size*=cup?1.17f:1.28f;
                    Vector3 Ridge(float t)
                    {
                        float a=t*rows;
                        int k=Min(rows-1,(int)a);
                        int point=startLobe+col+k*sides;
                        return Vector3.Lerp(mesh.Position(point),mesh.Position(point+sides),a-k);
                    }
                    float ink=art.Path switch {
                        AspectBranch.Aurora=>.71f,AspectBranch.Eclipse=>.78f,AspectBranch.Briar=>.58f,
                        AspectBranch.Caldera=>.88f,AspectBranch.Tempest=>.76f,_=>.93f
                    };
                    int start=mesh.Count;
                    const int tube=6;
                    mesh.Tube(Ridge,t=>Vector2.one*(size*Pow(Max(0,Sin(PI*t)),.72f)),
                        t=>Shade(art.Paint(ink*(.72f+.28f*t)),.71f+.29f*art.Grow(t)),
                        t=>new Skin(head,joint,Ease(0,.307f,join+(1-join)*t)),
                        Finish.Enamel,rows,tube,Vector3.back);
                    SurfaceRange(start,Detail.Helix,id=>Flex(((id-start)/tube)/(float)rows,u));
                }
            }
        }
    }
}
