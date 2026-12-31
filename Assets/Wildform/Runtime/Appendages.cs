using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Feather the normals into the actual local flank. Only vertices inside
        // the attachment collar are influenced, leaving the lower limb articulate.
        void BlendSocket(int first,float distance)
        {
            for(int i=first;i<mesh.Count;i++)
            {
                Vector3 p=mesh.Position(i);
                float z=p.z;
                if(z<-nose+.01f || z>rear-.01f) continue;
                float a=Atan2((p.y-AxisY(z))/RadY(z),p.x/RadX(z));
                var at=Surface(z,a);
                var normal=Vector3.Cross(Surface(z,a+.008f)-at,Surface(z+.008f,a)-at).normalized;
                float gap=Vector3.Dot(p-at,normal);
                if(gap<distance) mesh.BlendNormal(i,normal,.94f*(1-Ease(.0f,distance,gap)));
            }
        }

        // Do not multiply every small tuft, shield and quill by the full
        // extension of an enormous body. Keep growing the number of rows,
        // while giving each one more surface area to cover.
        float DetailSpan=>stretch<=11?stretch:11+5*Log(1+(stretch-11)*.2f);

        void Mantle()
        {
            if (Has(Trait.Shell)) Carapace();
            if (Has(Trait.Spines))
            {
                float rank = L(Trait.Spines);
                var art=new SurfaceArt(genes,Trait.Spines);
                if(neckType.HasValue && reach>.53f) NeckSpines(rank,art);
                int count = 3 + genes[Trait.Spines]+RoundToInt(DetailSpan*2);
                float startZ=.147f;
                float endZ=rear-.299f-SlotRank(Slot.Tail)*.136f;
                bool fitTail=art.Strength>0 && HasSlot(Slot.Tail);
                float join=TailJoin();
                if(fitTail)
                {
                    // Leave space for the heel of the last crystal or fan.
                    // Short backs give up only a fraction of the usable span.
                    float margin=Has(Branch.CrystalSpines)?.39f:Has(Branch.QuillRows)?.32f:.26f;
                    endZ=Min(endZ,join-Min(margin,(join-startZ)*.23f));
                }
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i/(count-1);
                    float z = Slide(Lerp(startZ,endZ,t),Modifier.BackPosition);
                    Vector3 seat = Surface(z,PI*.5f);
                    float h = (.211f+.418f*rank)*(.639f+.4f*Sin(PI*t))*(1-.48f*t);
                    float w = Min(.127f,(endZ-startZ)/(count-1)*.332f);
                    int first=mesh.Count;
                    if(art.Strength>0)
                    {
                        SpineCrest(art,seat,Backbone(z),t,i,h,w);
                        Bud(Trait.Spines,first,seat);
                        if(fitTail)FitSpineSweep(first,z,join);
                        continue;
                    }
                    mesh.Tube(f=>seat+new Vector3(0,h*f-.039f,h*(.354f+.193f*t)*f*f),
                        f=>new Vector2(w*1.32f,w)*Pow(1-f,.68f),
                        f=>Mix(Colors.Ink,Colors.Glow,f),_=>Backbone(z),Finish.Enamel,12,7);
                    if(Has(Branch.CrystalSpines))
                    {
                        float rankCrystal=L(Branch.CrystalSpines);
                        for(int side=-1;side<=1;side+=2)
                        {
                            int sign=side;
                            var at=Surface(z,PI*.5f-.124f*side);
                            var tip=at+new Vector3(side*.205f,.57f,.144f)*(.46f+rankCrystal)*(.642f+.323f*Sin(PI*t));
                            mesh.Tube(v=>Vector3.Lerp(at-Vector3.up*.04f,tip,v),
                                v=>new Vector2(w*1.27f,w)*(.525f+rankCrystal*.53f)*(1-Ease(.61f,1,v)),
                                _=>Colors.Glow,_=>Backbone(z),Finish.Enamel,13,6,Vector3.forward,0,
                                (v,a)=>Mix(Hex(0x573590),Mix(Hex(0x65fbff),Colors.Glow,.206f),Clamp01(v+.156f*Cos(a*3+sign))));
                        }
                    }
                    if(Has(Branch.QuillRows))
                    {
                        float strength=L(Branch.QuillRows);
                        for(int row=1;row<=1+(genes[Branch.QuillRows]+1)/2;row++)
                        for(int sign=-1;sign<=1;sign+=2)
                        {
                            float ang=sign*row*(HasSlot(Slot.Sides)?.053f:.136f);
                            var point=Surface(z,PI*.5f-ang);
                            var tip=point+new Vector3(ang*(.316f+.39f*strength),h*(.689f+.2f*strength),(.181f+.429f*strength)*(1-.093f*row));
                            mesh.Stem(point-Vector3.up*.044f,Vector3.Lerp(point,tip,.41f)+Vector3.up*.094f,
                                tip,w*.422f,0,Colors.Ink,Bone,Backbone(z),Finish.Enamel,10,8);
                        }
                    }
                    Bud(Trait.Spines,first,seat);
                }
            }
            if(Has(Trait.DorsalFin)) Keel();
            if(Has(Trait.Plates)) RidgePlates();
            if(Has(Trait.Mane)) Ruff();
            if(Has(Trait.Sail)) DorsalSail();
            if (Has(Trait.Fur)) Tufts();
            if (Has(Trait.Feathers)) Plumage();
        }

        // Grow the crest down the new cervical span. Space the roots by fitted
        // distance, shortening the spikes near horns and ears.
        void NeckSpines(float rank,SurfaceArt art)
        {
            float span=reach+.13f;
            float clear=HasSlot(Slot.Crown) || HasSlot(Slot.Ears)?.393f:.259f;
            int count=Max(1,RoundToInt((span-clear)*(.96f+rank*3.83f)));
            for(int j=0;j<count;j++)
            {
                float u=(j+.5f)/count;
                float z=Occiput+CoatSpan(Occiput,Lerp(clear,span,u));
                float length=CoatSpan(z,.083f);
                var seat=Surface(z,PI*.5f);
                float h=(.246f+.347f*rank)*(.785f+.185f*u);
                int first=mesh.Count;
                if(art.Strength>0)
                    SpineCrest(art,seat,Backbone(z),u-1,j,h,length,true);
                else mesh.Tube(t=>seat+new Vector3(0,h*t-.036f,length*1.137f*t*t),
                    t=>new Vector2(.084f,length*.934f)*Pow(1-t,.71f),
                    t=>Mix(Colors.Ink,Colors.Glow,t),_=>Backbone(z),Finish.Enamel,13,8);
                Bud(Trait.Spines,first,seat);
            }
        }

        void Keel()
        {
            if(Has(Branch.Rorqual)) { WhaleDorsal(); SecondaryKeels(rear*.91f);return; }
            int first=mesh.Count;
            float rank=L(Trait.DorsalFin);
            float at=Slide(.433f+.427f*stretch,Modifier.BackPosition);
            var start=Surface(at,PI*.5f);
            float heightFin=.371f+.917f*rank;
            float mature=Ease(.2f,1,rank);
            float depth=Min(.286f+.21f*stretch,.226f+.274f*rank);
            Vector3 Center(float t)=>start+new Vector3(0,-.122f+t*heightFin,
                (.515f*rank+.083f)*t*t+mature*(.178f*t*t*t-.116f*Sin(PI*t)));
            if(genes.AspectRank(Trait.DorsalFin)>0)
                CarveDorsal(at,start,heightFin,depth*2,.122f);
            else mesh.Tube(Center,t=>new Vector2(.102f,depth*(1-.222f*mature*Sin(PI*t)))*
                    Pow(1-t,.791f-.264f*mature),t=>Colors.Base,_=>Backbone(at),Finish.Satin,42,24,Vector3.right,0,
                (t,a)=>Mix(Mix(Colors.Base,Colors.Ink,.158f+.84f*Ease(.72f,.953f,t)),Colors.Accent,
                    mature*(.622f*Ease(.731f,.911f,Sin(a))+.462f*Rounded((t-.513f+.103f*Sin(a))/.064f))));
            BlendSocket(first,.086f);
            Bud(Trait.DorsalFin,first,start);
            SecondaryKeels(at);
        }

        void SecondaryKeels(float at)
        {
            float rank=L(Trait.DorsalFin);
            int count=genes[Modifier.Dorsals]-1;
            float end=Min(rear-.536f,rump+.373f);
            if(at>.73f*rear && genes.HasChanges(Modifier.Dorsals))end=.16f*rear;
            for(int i=0;i<count;i++)
            {
                float z=i==count-1?end:Lerp(at,end,(i+1f)/count);
                var seat=Surface(z,PI*.5f);
                int first=mesh.Count;
                if(genes.AspectRank(Trait.DorsalFin)>0)
                    CarveDorsal(z,seat,.356f,.386f*rank,.067f,small:true);
                else mesh.Tube(t=>seat+new Vector3(0,.356f*t-.067f,.141f*t*t),
                        t=>new Vector2(.062f,.193f)*rank*Pow(1-t,.751f),
                        _=>Colors.Ink,_=>Backbone(z),Finish.Satin,20,14);
                Bud(Trait.DorsalFin,first,seat);
            }
        }

        void RidgePlates()
        {
            if(Has(Branch.KitePlates) || Has(Branch.RidgeArmor))
            {
                DorsalArmor();
                return;
            }
            float rank=L(Trait.Plates);
            var art=new SurfaceArt(genes,Trait.Plates);
            int count=2+RoundToInt(DetailSpan*3)+(genes[Trait.Plates]+1)/2;
            float age=Ease(.2f,1,rank);
            float span=rear-.436f-SlotRank(Slot.Tail)*.141f;
            float step=span/count;
            for(int i=0;i<count;i++)
            {
                float z=Slide(.155f+step*(i+.5f),Modifier.BackPosition);
                int side=i%2*2-1;
                Vector3 outer=Surface(z,PI*.5f-side*.112f*age);
                int first=mesh.Count;
                float w=(.147f+.253f*rank)*(.75f+.25f*Sin(PI*(i+.5f)/count));
                float high=(.092f+.193f*rank)*(1+age*1.279f*Sin(PI*(i+.5f)/count));
                if(art.Family==Aspect.Bloom)
                    FungalBracket(art,outer,Backbone(z),side,i,(i+.5f)/count,high,w,step,age);
                else if(art.Strength>0)
                    DisplayPlate(art,outer,Backbone(z),side,i,(i+.5f)/count,high,w,step,age,false);
                else mesh.Tube(t=>outer+new Vector3(side*age*.146f*t,high*t-.055f,(.073f+.142f*age)*t*t),
                    t=>new Vector2(w*(1-.573f*age),step*(.459f+age*.331f*Sin(PI*t)))*
                        Pow(Clamp01(1-t*t),.684f),
                    t=>Mix(Colors.Ink,Colors.Accent,t),
                    _=>Backbone(z),Finish.Enamel,14,8,Vector3.right,0,
                    (t,a)=>Mix(Mix(Colors.Ink,Colors.Accent,t),Gold,.771f*Ease(.856f,.964f,t)));
                Bud(Trait.Plates,first,outer);
            }
        }

        void DorsalSail()
        {
            int first=mesh.Count;
            float rank=L(Trait.Sail);
            float start=.151f,end=rear-.264f-SlotRank(Slot.Tail)*.155f;
            float age=Ease(.2f,1,rank);
            int count=3+genes[Trait.Sail]+RoundToInt(4*DetailSpan);
            float Z(float u)=>Slide(Lerp(start,end,u),Modifier.BackPosition);
            Vector3 Rib(float u,float t)
            {
                var surface=Surface(Z(u),PI*.5f);
                float heightSail=genes.Scale(Modifier.BackHeight)*(.344f+.42f*rank)*(.52f+.47f*Sin(PI*u));
                heightSail*=1+age*(.568f*Rounded((u-.313f)/.208f)-.223f*Rounded((u-.724f)/.154f));
                float ripple=(.092f+.094f*rank)*Abs(Sin(PI*count*u))*t*t;
                return surface+new Vector3(0,heightSail*(t-ripple)-.047f,(.133f*genes.Scale(Modifier.BackWidth)+.044f*genes[Modifier.BackSweep])*t*t);
            }
            if(genes.AspectRank(Trait.Sail)>0)
            {
                RibbedSail(Rib,u=>Backbone(Z(u)),count,rank);
                Bud(Trait.Sail,first,Surface((start+end)*.5f,PI*.5f));
                return;
            }
            Sheet(Rib,(u,t)=>Mix(Mix(Colors.Accent,Colors.Glow,.959f*Ease(.25f,.98f,t)),Colors.Ink,
                    age*.687f*Rounded((t-.553f+.067f*Cos(u*PI*4))/.077f)),
                (u,t)=>Backbone(Z(u)),count*10,21);
            for(int i=0;i<=count;i++)
            {
                float u=i/(float)count;
                mesh.Tube(t=>Rib(u,t),t=>Vector2.one*Lerp(.037f,.009f,t)*genes.Scale(Modifier.BackWidth),
                    t=>Mix(Colors.Ink,Bone,t),_=>Backbone(Z(u)),Finish.Enamel,14,9);
            }
            Bud(Trait.Sail,first,Surface((start+end)*.5f,PI*.5f));
        }

        // Hackles overlap down the sides of the throat, following the fitted
        // cervical curve. The root and tip take the same interpolated weights
        // as their underlying stations even on the steepest upright neck.
        void NeckCoat()
        {
            if(Has(Branch.JewelPlumes))return;
            bool feather=Has(Trait.Feathers);
            bool pale=feather && Has(Trait.RaptorFeet);
            float down=feather?WinterDown:0;
            float stretchDown=down*CollarSpan;
            float thickness=SlotRank(Slot.Skin);
            float size=Clamp(Sqrt(skullWidth*skullHeight),.33f,1.017f);
            float length=(feather?.275f:.283f)*size*(.565f+.501f*thickness);
            var random=new System.Random(514);
            float Sample()=> (float)random.NextDouble();
            int rows=feather?8:12;
            for(int row=rows-1;row>=0;row--)
            for(int j=0;j<(feather?22:30);j++)
            {
                float u=(row+(feather?.325f:.65f)*Sample())/rows;
                float z=Lerp(-.523f,.061f,u);
                float a=(j+.5f*(row%2)+.246f*Sample())*2*PI/(feather?22:30);
                float top=Sin(a);
                // Sweep the first rows back from a wide-set or oversized eye
                // on a narrow muzzle, keeping the throat and shoulder fixed.
                if(Has(Trait.EquineHead) && HasSlot(Slot.Eyes))
                {
                    float orbital=Max(0,genes[Modifier.EyeSpacing])*.009f+Max(0,genes[Modifier.EyeSize]-3)*.006f;
                    z+=orbital*(1-u)*(1-u)*Ease(.708f,.348f,Abs(top-.14f));
                }
                if(top>.514f && (HasSlot(Slot.Crown)||HasSlot(Slot.Ears)) && z<-.168f)continue;
                if(Has(Trait.FanEars) && z<-.18f && top>-.63f)continue;
                if(Has(Trait.FlowMane) && top>.36f)continue;
                if(top<-.319f && (Has(Trait.Tusks) || Has(Trait.Trunk)))continue;
                // Stagger the same follicles down the elongated throat so
                // narrow vanes don't leave rings of exposed skin between rows.
                z+=stretchDown*Ease(-.50f,-.31f,z)*(.044f*Sin(11*a+row)-.049f*u);
                var root=Reshape(Surface(z,a));
                if(root.y<length*1.67f)continue;
                // Snowfall combs the neck feathers in the direction of the
                // spine and separates their fine tips from the down below.
                float throat=down*Ease(-.43f,Occiput,z);
                float offset=CoatSpan(z,length*(.855f+.346f*Sample())*(1+1.29f*throat));
                var along=Reshape(Surface(z+offset,a));
                var tangent=(Reshape(Surface(z,a+.02f))-root).normalized;
                var normal=Vector3.Cross(tangent,along-root).normalized;
                float h=(.712f+Sample()*.464f)*length*(1-.65f*down);
                var end=along+normal*.507f*h-Vector3.up*(h*(.481f+.234f*top));
                var mid=Vector3.Lerp(root,end,.496f)+normal*.639f*h;
                var start=root-normal*.073f*size;
                float w=(feather?.146f:.093f)*size*(.796f+.422f*Sample())*(1-.67f*down);
                float bib=Ease(.23f,-.485f,top);
                Color hue=pale?Colors.Belly:Mix(Colors.Base,Colors.Belly,bib);
                Color light=feather?Mix(hue,Colors.Glow,pale?.069f:.353f):Mix(hue,Colors.Belly,.144f);
                hue=Shade(hue,(feather?.864f:.946f)+(feather?.133f:.061f)*Sample());
                int first=mesh.Count;
                mesh.Tube(t=>Curve(start,mid,end,t),
                    t=>new Vector2(w,.259f*w)*Pow(Clamp01(Sin(PI*t)),feather?.648f:.77f)*(1.296f-.761f*t),
                    t=>Mix(hue,light,Ease(.283f,.936f,t)),t=>Backbone(z+offset*t),
                    feather?Finish.Feather:Finish.Hair,7,7,tangent);
                DrapeLock(first,z,a,normal,tangent,feather?Trait.Feathers:Trait.Fur,true);
                mesh.Soften(first,normal);
            }
        }

        bool ClearForCoat(float z,float top)
        {
            if(hasProfile && z<.003f && (Has(Trait.Fur) || Has(Trait.Feathers)))return false;
            if(Has(Trait.RaptorFeet) && z>.44f) return false;
            if(top<-.71f || (z<.06f && top>.38f && (HasSlot(Slot.Ears) || HasSlot(Slot.Crown)))) return false;
            if(Has(Trait.Mane) && z<.22f && top>-.59f)return false;
            if(z>=-.044f && genes.AtSocket(Slot.Back).HasValue)
            {
                if(Has(Trait.Shell) && top>.29f || top>.936f)return false;
            }
            if(HasSlot(Slot.Sides) && Abs(z-ShoulderZ)<.306f && top>-.33f && top<.663f)return false;
            return true;
        }

        void Plumage()
        {
            float rank=L(Trait.Feathers);
            float down=WinterDown;
            if (Has(Trait.Upright) && !hasProfile) BreastFeathers(rank);
            int rows=6+genes[Trait.Feathers]+RoundToInt(DetailSpan*5)+RoundToInt(5*L(Trait.Upright));
            int count=18+2*genes[Trait.Feathers];
            float mature=Ease(.2f,1,rank);
            float coverage=stretch>11?stretch/DetailSpan:1;
            for(int row=rows-1;row>=0;row--)
            for(int j=0;j<count;j++)
            {
                float z=Lerp(-.389f,rear-.372f-SlotRank(Slot.Tail)*.167f,row/(float)(rows-1));
                float a=(j+(row%2)*.5f)/count*PI*2;
                if(!ClearForCoat(z,Sin(a)))continue;
                var n=new Vector3(Cos(a),Sin(a),z<0?z:Max(0,z-rump)).normalized;
                var seat=Surface(z,a);
                var axis=new Vector3(-Sin(a),Cos(a),0);
                float length=(.231f+.139f*rank)*(.941f+.062f*Sin(a*11));
                float fringe=down*(.68f+.32f*Sin(7*a+row*2.4f));
                length*=1+.73f*fringe;
                float shoulder=down*CollarSpan*(1-Ease(0,.39f,z));
                length*=1-.56f*shoulder;
                length*=1-.52f*L(Trait.Upright)*(1-Ease(-.143f,.259f,z));
                length=CoatSpan(z,length*coverage);
                var start=seat-n*.052f;
                float mantle=mature*Ease(-.219f,.736f,Sin(a));
                var tip=seat+n*((.079f+.055f*rank)*(1-.76f*shoulder))+length*Vector3.forward*(1+.491f*mantle)+
                    axis*(.081f*mantle*Sin(a*6));
                var mid=Vector3.Lerp(seat,tip,.446f)+n*(.081f*(1-.76f*shoulder));
                int first=mesh.Count;
                mesh.Tube(t=>Curve(start,mid,tip,t),
                    t=>new Vector2(.143f,.032f)*Pow(Clamp01(Sin(t*PI)),.564f+.391f*mantle)
                        *(1-down*(.27f+.67f*t)),
                    t=>Has(Trait.RaptorFeet)?Mix(Colors.Belly,Colors.Base,.1f+.617f*Ease(.137f,.558f,z)*t):
                            Mix(Mix(Colors.Base,Colors.Glow,.36f*Ease(.716f,.96f,t)),
                                Colors.Ink,.356f*mantle*Rounded((t-.736f)/.086f)),_=>Backbone(z),
                    Finish.Feather,coverage>1.28f?5:9,coverage>1.28f?5:8,axis);
                DrapeLock(first,z,a,n,axis,Trait.Feathers);
                mesh.Soften(first,n);
            }
        }

        // The raised neck exposes a throat arc below the cheek. Short,
        // overlapping rows follow its surface rather than stretching the side
        // coverts through the bend from the neck to the breastbone.
        void BreastFeathers(float rank)
        {
            float size=.64f+.36f*rank;
            for(int row=4;row>=0;row--)
            {
                int count=7+row%2;
                for(int j=0;j<count;j++)
                {
                    float f=2*(j+.5f)/count-1;
                    float a=-PI*.5f+.845f*f;
                    float z=-.479f+row*.088f-.051f*f*f;
                    var seat=Surface(z,a);
                    var normal=new Vector3(Cos(a),Sin(a),z).normalized;
                    var span=new Vector3(-Sin(a),Cos(a),0);
                    var end=Surface(z+CoatSpan(z,(.131f+.024f*(1-Abs(f)))*size),a)+normal*.047f;
                    var bend=Vector3.Lerp(seat,end,.54f)+normal*.069f;
                    var tint=Mix(Colors.Belly,Colors.Glow,(1-Abs(f))*.278f);
                    int first=mesh.Count;
                    mesh.Tube(t=>Curve(seat-normal*.049f,bend,end,t),
                        t=>new Vector2(.146f,.031f)*Pow(Clamp01(Sin(t*PI)),.615f),
                        t=>Mix(Colors.Belly,tint,Ease(.425f,.94f,t)),_=>Backbone(z),
                        Finish.Feather,8,8,span);
                    DrapeLock(first,z,a,normal,span,Trait.Feathers);
                    mesh.Soften(first,normal);
                }
            }
        }

        void Tufts()
        {
            float rank = L(Trait.Fur);
            float lengthen=Nap;
            if(lengthen>0)BellyFur();
            var random = new System.Random(327);
            float Rand() => (float)random.NextDouble();
            // Short, swept locks soften the silhouette. Roots under a socket
            // are reserved for that socket, regardless of the order of edits.
            float tuftSpan=DetailSpan;
            // At the scale of a long segmented animal each lock represents
            // a larger tuft. Follow the same growth curve on both sides.
            if(tuftSpan>8)tuftSpan=8+2.5f*Log(1+(tuftSpan-8)*.4f);
            float coverage=stretch>8?stretch/tuftSpan:1;
            float widthFactor=Sqrt(Sqrt(coverage));
            int samples = RoundToInt((910+tuftSpan*364)*(1+.37f*rank));
            for (int i = 0; i < samples; i++)
            {
                float z = Lerp(-.59f,TailJoin()-.217f,Rand());
                float angle = Rand()*PI*2;
                float top = Sin(angle);
                if(!ClearForCoat(z,top))continue;
                var surface = Surface(z,angle);
                Vector3 n = new Vector3(Cos(angle),top,z<0 ? z : Max(0,z-rump)).normalized;
                float length = (.083f+.155f*rank)*(.65f+.61f*Rand())*(1-.52f*Ease(rump-.21f,rear,z));
                float shag=L(Branch.ShaggyCoat);
                bool quill=Has(Branch.QuillCoat) && top>-.126f && z>-.032f && i%4==0;
                length*=1+shag*1.19f+.88f*lengthen*(1-.46f*top);
                var a = surface-n*.042f;
                var b = surface+n*(length*.42f);
                var c = surface+n*(length*.50f)+new Vector3(0,-length*.39f,CoatSpan(z,length*.82f*Sqrt(coverage)));
                var coat = Shade(Has(Branch.KnuckleWalk)?CoatAt(z,angle):Colors.Base,.98f+Rand()*.047f);
                if(quill)
                {
                    float stage=L(Branch.QuillCoat);
                    float span=length*(1.36f+1.34f*stage);
                    var tip=surface+n*span+Vector3.forward*(span*.529f);
                    int spine=mesh.Count;
                    mesh.Tube(t=>Vector3.Lerp(a,tip,t),
                        t=>Vector2.one*(.034f*(1-t*t)),
                        t=>Mix(Colors.Ink,Bone,Ease(.54f,.62f,t)),_=>Backbone(z),Finish.Enamel,
                        coverage>1.28f?5:8,coverage>1.28f?4:6);
                    DrapeLock(spine,z,angle,n,new Vector3(-Sin(angle),Cos(angle),0),Trait.Fur);
                    continue;
                }
                if(shag>0)
                {
                    c.y=Max(.036f,c.y-shag*.21f);
                    b+=n*.092f*shag;
                    coat=Mix(coat,Colors.Belly,.297f*shag);
                }
                int first=mesh.Count;
                mesh.Tube(t=>Curve(a,b,c,t),t=>new Vector2(.05f*widthFactor,.027f)*(1+shag*.82f)*(1-t),_=>coat,_=>Backbone(z),
                    lengthen>0 || genes.HasChanges(Modifier.BrushLength)?Finish.GuardHair:Finish.Coat,coverage>1.28f?3:4,coverage>1.28f?4:6,new Vector3(-Sin(angle),Cos(angle),0));
                DrapeLock(first,z,angle,n,new Vector3(-Sin(angle),Cos(angle),0),Trait.Fur);
                mesh.Soften(first,n);
            }
        }
    }
}
