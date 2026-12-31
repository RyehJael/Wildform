using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The winter coat leaves dark, bare shanks below the pale breeches.
        // Match the hard scutes and the ankle with the surrounding skin.
        float WinterDown=>genes.AspectBranchOf(Trait.Feathers)==AspectBranch.Snowfall?
            genes.AspectBranchRank(Trait.Feathers)/(float)AspectBranches.MaxRank:0;
        Color LegKeratin=>Mix(Gold,Colors.Ink,WinterDown);

        // Upright necks can have almost no forward extension. Include the
        // rise above the shoulder when measuring space for the dark bib.
        float CollarSpan=>hasProfile?Ease(.34f,1.59f,Max(reach,headY-baseAxis.y)):0;

        // U advances from nape to rump or shoulder to ankle. V winds around
        // the body from the spine to the belly. Every motif is sampled on
        // the animal's own rings, including the inward side of each limb.
        readonly struct CoatSite
        {
            public readonly float U,V,Along,Arc,Plate,Mirror,Shag,Quill,Jewel,Neck;
            public readonly bool Limb;
            public CoatSite(Creature animal,float u,float v,float along,bool limb,float z=0,float arcOffset=0)
            {
                U=u;V=v;Along=along;Limb=limb;
                Neck=limb?0:animal.CollarSpan;
                float start=animal.hasProfile?Occiput:-.46f*animal.nose;
                Arc=limb?along:z<NeckBase?.24f*InverseLerp(start,NeckBase,z):.24f+.76f*along+arcOffset;
                Plate=animal.L(Branch.PlateScales);
                Mirror=animal.L(Branch.MirrorScales);
                Shag=animal.L(Branch.ShaggyCoat);
                Quill=animal.L(Branch.QuillCoat);
                Jewel=animal.L(Branch.JewelPlumes);
            }
        }

        // Arc is anchored to the neck joint so the profile keeps its rhythm
        // on both a compact trunk and an animal with an extended throat.
        // Rise and sweep are in local radii. Edge is the light caught by
        // the lip of a fold, independent of the fine grain beneath it.
        readonly struct CoatContour
        {
            public readonly float Rise,Sweep,Edge;
            public CoatContour(float rise,float sweep=0,float edge=0)
            {
                Rise=rise; Sweep=sweep; Edge=edge;
            }
        }

        static float MantleBell(float t,float center,float halfWidth)=>Ease(halfWidth,0,Abs(t-center));
        static float MantlePeak(float t,float center,float halfWidth)=>Max(0,1-Abs(t-center)/halfWidth);
        static float MantleBank(float t,float center,float halfWidth,float flat=.55f)=>
            Ease(halfWidth,halfWidth*flat,Abs(t-center));
        static float MantleRake(float t,float center,float leading,float trailing)=>
            MantleBell(t,center,t<center?leading:trailing);

        static CoatContour MatureContour(Trait part,CoatSite site,SurfaceArt art)=>part switch {
            Trait.Fur=>FurContour(site,art),
            Trait.Feathers=>FeatherContour(site,art),
            Trait.Scales=>ScaleContour(site,art),
            Trait.CrystalSkin=>GeodeContour(site,art),
            Trait.Pebbled=>PebbleContour(site,art),
            Trait.Chromatophores=>ColorCellContour(site,art),
            Trait.Sleek=>LiquidContour(site,art),
            _=>HideContour(site,art)
        };

        // Early ranks establish the grain. The largest folds open in the
        // last two ranks and a chosen path inherits its parent's full relief.
        readonly CoatGrowth coatGrowth;
        sealed class CoatGrowth
        {
            public readonly float End;
            public readonly bool Side,Back,Mane;
            public readonly SurfaceArt Art;
            readonly Trait part;
            readonly SurfaceArt parent;
            readonly float growth,branch,loft;

            public CoatGrowth(Creature animal,Trait part)
            {
                this.part=part;
                End=animal.TailJoin();
                var g=animal.genes;
                Side=g.AtSocket(Slot.Sides).HasValue || g.AtSocket(Slot.Fins).HasValue;
                Back=g.AtSocket(Slot.Back).HasValue;
                Mane=g.AtSocket(Slot.Mane).HasValue;
                Art=new SurfaceArt(g,part);
                // Long coats need room above the surrounding nap. Keep the
                // crown lower on upright bodies, which look along the spine.
                float depth=part switch {
                    Trait.Fur=>.98f,Trait.Feathers=>.9f,Trait.Scales=>.77f,
                    Trait.Pebbled=>.72f,Trait.CrystalSkin=>.79f,_=>.65f
                };
                loft=depth*(1-.8f*animal.L(Trait.Upright))*(1-.46f*animal.L(Trait.Bulk));
                growth=Ease(.37f,1,Art.Strength)*Lerp(.59f,1,animal.L(part));
                branch=Ease(0,1,Art.Power);
                parent=branch>0 && branch<1?new SurfaceArt(animal.genes,part,true):default;
            }

            public CoatContour At(CoatSite site)
            {
                if(growth<=0)return default;
                var shape=MatureContour(part,site,Art);
                if(branch>0 && branch<1)
                {
                    var start=MatureContour(part,site,parent);
                    shape=new CoatContour(Lerp(start.Rise,shape.Rise,branch),
                        Lerp(start.Sweep,shape.Sweep,branch),Lerp(start.Edge,shape.Edge,branch));
                }
                // Broaden the difference between incised valleys and lifted
                // creases while leaving the socket and belly profile soft.
                float extra=site.Limb?0:loft*Ease(1.78f,.21f,Abs(site.V))*Ease(.1f,.51f,shape.Rise);
                return new CoatContour(growth*shape.Rise*(1+extra),
                    growth*shape.Sweep*(1+.52f*extra),growth*Clamp01(shape.Edge));
            }

            public CoatSample Highlight(CoatSample grain,float lip)
            {
                if(lip<=0)return grain;
                var art=Art;
                var light=Mix(art.Tip,art.Light,.38f);
                float amount=.37f;
                if(art.Path==AspectBranch.Caldera || art.Path==AspectBranch.Eclipse)
                {
                    light=Mix(light,art.Tip,art.Power);
                    amount-=.14f*art.Power;
                }
                if(art.Path==AspectBranch.Orchard)amount+=.36f*art.Power;
                return new CoatSample(grain.Lift,Mix(grain.Dye,light,lip*amount),
                    grain.Glint+.69f*lip*(1-grain.Glint));
            }
        }

        float CoatRoom(float z,float top)
        {
            float end=coatGrowth.End;
            float room=hasProfile?Ease(Occiput-.101f,Occiput+.13f,z):Ease(-nose*.46f,.08f,z);
            room*=Ease(0,Min(.28f,.18f*end),end-z);
            float edge=Ease(-.94f,-.41f,top);
            room*=HasLegs?Lerp(.42f,1,edge):edge;
            if(coatGrowth.Side)
                room*=1-.67f*Ease(.44f,.07f,Abs(ShoulderZ-z))*Ease(.77f,.25f,Abs(top));
            if(coatGrowth.Back)room*=1-.82f*Ease(.18f,.94f,top)*Ease(-.15f,.18f,z);
            if(coatGrowth.Mane)room*=1-.73f*Ease(Min(.86f,.38f*end),-.04f,z);
            return room;
        }

        float CoatRadius(float z)=>Min(Min(RadX(z),RadY(z)),Max(.33f,height));

        readonly struct CoatSample
        {
            public readonly float Lift,Glint;
            public readonly Color Dye;
            public CoatSample(float lift,Color dye,float glint)
            {
                Lift=lift;
                Dye=dye;
                Glint=Clamp01(glint);
            }
        }

        int skinFirst,skinEnd;
        static CoatSample SkinDesign(Trait part,CoatSite site,SurfaceArt art)=>part switch {
            Trait.Fur=>FurSurface(site,art),
            Trait.Feathers=>FeatherSurface(site,art),
            Trait.Scales=>ScaleSurface(site,art),
            Trait.CrystalSkin=>GeodeSurface(site,art),
            Trait.Pebbled=>PebbleSurface(site,art),
            Trait.Chromatophores=>ColorCellSurface(site,art),
            Trait.Sleek=>LiquidSurface(site,art),
            _=>HideSurface(site,art)
        };

        float CoatLength(float z)
        {
            // Limit compression on a long neck to the spacing of its loft.
            float dz=z-NeckBase;
            if(dz<0 && hasProfile)
                dz+=Min(0,Max(-1,dz/(NeckBase-Occiput)))*Min(3.5f,reach);
            return dz*1.24f/Max(.61f,Min(width,height));
        }

        // A new element begins across the shoulder, wraps from both sides
        // under the chest, then reaches the cheek, belly, and lower limbs.
        float SpreadOnBody(CoatSite site,float z,float strength)
        {
            float h=Cos(site.V);
            float cheek=hasProfile?Ease(Occiput-.39f,Occiput+.04f,z):Ease(-nose*.85f,-nose*.29f,z);
            float slope=.31f*Abs(site.Along-.27f)+.2f*(1-h)+.23f*(1-cheek)
                +.09f*Clamp01(-site.U)+.053f*Sin(4*site.U+3*h)+.029f*Sin(8*h-site.U);
            return Ease(slope-.16f,slope+.16f,strength)*Ease(-nose*.93f,-nose*.51f,z);
        }

        // Keep the material of the living surface, including its original
        // marking coordinates. UV5.yzw carry luminance, current and coverage
        // independently of the surface ID shared by adjoining triangles.
        void Emboss(int index,CoatSite site,CoatSample sample,float cover,float power,Vector3 shift,float run=0)
        {
            mesh.SetPosition(index,mesh.Position(index)+shift);
            float blend=cover*Lerp(.46f,.97f,power);
            mesh.Tint(index,sample.Dye,blend);
            float phase=3.7f*site.U+2.3f*Cos(site.V)+.68f*Sin(2*site.U+4*Cos(site.V));
            float glint=sample.Glint;
            // The lateral line is narrower than a triangle on a long tail.
            // Interpolate its phase, then resolve the pores per pixel. Its
            // cadence carries on across the seam even if ring spacing changes.
            if(!site.Limb && coatGrowth.Art.Path==AspectBranch.Orchard && Has(Trait.Scales))
            {
                float arc=run>0?1+.76f*run/Max(1.5f,coatGrowth.End-NeckBase):site.Arc;
                float u=run>0?CoatLength(coatGrowth.End+run):site.U;
                float lane=(Abs(site.V)-1.48f-.09f*Sin(12*arc))/.119f;
                float thread=Rounded(lane)*Ease(.023f,.083f,arc);
                glint=.24f*glint+.76f*thread;
                phase=11.8f*arc+1.7f*u;
            }
            surfaceSamples??=new();
            surfaceSamples.Add((index,new Vector4(0,glint,phase,blend)));
        }

        // Both the root and the tip follow the fold. Neck locks are
        // already in fitted space, while body locks still pass through
        // the trunk warp along with the surface they grow from.
        void DrapeLock(int first,float z,float angle,Vector3 normal,Vector3 across,Trait part,bool fitted=false)
        {
            if(genes.AspectRank(part)==0)return;
            var art=coatGrowth.Art;
            float end=coatGrowth.End;
            var site=new CoatSite(this,CoatLength(z),Repeat(angle+PI*.5f,2*PI)-PI,
                InverseLerp(NeckBase,end,z),false,z);
            float cover=SpreadOnBody(site,z,art.Strength)*art.Strength;
            if(cover<.014f)return;
            var contour=coatGrowth.At(site);
            float room=CoatRoom(z,Sin(angle));
            float radius=CoatRadius(z)*room*cover;
            var radial=new Vector3(Cos(angle),Sin(angle),0);
            var shift=radial*(radius*contour.Rise);
            if(fitted)
            {
                var socket=Surface(z,angle);
                shift=Reshape(socket+shift)-Reshape(socket);
            }
            var sample=coatGrowth.Highlight(SkinDesign(part,site,art),room*contour.Edge);
            float k=cover*(.36f+.64f*L(part));
            float side=Cos(angle)>0?-1:1;
            float phase=2.37f*site.U+5.3f*Cos(site.V);
            float wind=Sin(phase+art.Power*Cos(3*site.V));
            float drape=art.Family switch {
                Aspect.Fire=>-.38f, Aspect.Frost=>.081f, Aspect.Bloom=>.44f,
                Aspect.Storm=>.23f+.42f*wind, Aspect.Moon=>.56f, _=>-.1f
            };
            drape=Lerp(drape,art.Path switch {
                AspectBranch.Phoenix=>-.59f,AspectBranch.Snowfall=>.49f,AspectBranch.Eclipse=>.91f,
                AspectBranch.Aurora=>.58f*wind,AspectBranch.Tempest=>.73f*wind, _=>drape
            },art.Power);
            var slip=across.normalized*(side*drape*.145f*k);
            float rise=(.029f+.82f*sample.Lift)*k;
            bool feather=part==Trait.Feathers;
            float down=feather && art.Path==AspectBranch.Snowfall?art.Power:0;
            if(fitted && down>0)
            {
                rise*=1-.77f*down;
                slip*=1-.82f*down;
            }
            else if(down>0)
            {
                float flat=down*site.Neck*(1-Ease(0,.39f,z));
                rise*=1-.86f*flat;
                slip*=1-.89f*flat;
            }
            float sheen=(feather?.31f:.24f)*sample.Glint;
            // A lock rooted just before a steep incline used to disappear
            // into the next fold. Comb each ring along the rising face, then
            // let the free tips clear the leeward side of the fold.
            bool follow=!fitted && z>-.06f && art.Strength>.37f;
            float prior=-1,sweep=0;
            var brushed=Vector3.zero;
            for(int i=first;i<mesh.Count;i++)
            {
                float t=mesh.Parameters(i).w;
                var stroke=normal*(rise*Ease(0,.69f,t))+slip*t*t;
                if(prior!=t)
                {
                    prior=t;
                    float lift=Lerp(.78f,1.05f,Ease(0,.81f,t));
                    brushed=shift*lift;
                    sweep=radius*contour.Sweep*lift;
                    if(follow && t>0)
                    {
                        // Use the center of the section so the underside of
                        // a feather cannot go up a different slope to its tip.
                        int last=i+1;
                        float station=mesh.Position(i).z;
                        while(last<mesh.Count && mesh.Parameters(last).w==t)
                            station+=mesh.Position(last++).z;
                        station=Clamp(station/(last-i),z,end);
                        var next=new CoatSite(this,CoatLength(station),site.V,
                            InverseLerp(NeckBase,end,station),false,station);
                        var aheadFold=coatGrowth.At(next);
                        float depth=CoatRadius(station)*CoatRoom(station,Sin(angle))*cover;
                        float ahead=depth*aheadFold.Rise;
                        float root=radius*contour.Rise;
                        float towards=Ease(0,.46f,t)*(ahead>root?.99f:.28f);
                        float loft=Lerp(root*lift,ahead,towards);
                        float comb=Ease(.01f,.43f,loft)*Ease(.04f,.76f,t);
                        brushed=radial*loft+normal*(comb*(feather?.098f:.066f));
                        sweep=Lerp(sweep,depth*aheadFold.Sweep,towards)+comb*wind*.054f;
                    }
                }
                mesh.SetPosition(i,mesh.Position(i)+stroke+brushed);
                mesh.Rake(i,sweep);
                float lip=Ease(.39f,1,t);
                var tint=Mix(Shade(sample.Dye,.68f+.37f*t),art.Light,lip*(.075f+sheen));
                if(fitted && down>0)
                    tint=Mix(tint,Shade(sample.Dye,.98f+.26f*t),down);
                mesh.Tint(i,tint,Min(1,cover*1.12f));
            }
            DetailRange(first,Detail.Cuticle,phase,k*(feather?.018f:.031f));
        }

        float GrainDepth(Trait part,float strength)
        {
            float register=part switch {
                Trait.CrystalSkin=>1.36f,Trait.Scales=>1.18f,Trait.Sleek=>.94f,
                Trait.Pebbled=>1.09f,Trait.Chromatophores=>.92f,_=>1
            };
            return Lerp(.47f,1,L(part))*Lerp(.23f,1,strength)*register;
        }

        void GrowSkin()
        {
            var coat=genes.Equipped(Slot.Skin);
            skinFirst=mesh.Count;
            if(RootedHide)
            {
                WovenFlanks();
                DetailRange(skinFirst,Detail.Bark);
                skinEnd=mesh.Count;
            }
            if(tailStart>0)
            {
                CoverStock(stock,coat);
                if(brushes!=null)foreach(var brush in brushes)CoverStock(brush,coat);
            }
            if(coat is not Trait part || genes.AspectRank(part)==0 || RootedHide)return;

            var art=coatGrowth.Art;
            float strength=art.Strength;
            float depth=GrainDepth(part,strength);
            float end=coatGrowth.End;
            int last=tailStart>0?trunkRings:trunkRings-1;
            for(int i=1;i<last;i++)
            {
                int first=browRing+i*BodySides;
                float station=trunkStations[i];
                float z=station*(station<0?nose:end);
                if(z<-.93f*nose)continue;
                float u=CoatLength(z),along=InverseLerp(NeckBase,end,z);
                float radius=CoatRadius(z);
                for(int j=0;j<BodySides;j++)
                {
                    float a=2*PI*j/BodySides;
                    float top=Sin(a);
                    float v=Repeat(a+PI*.5f,PI*2)-PI;
                    var site=new CoatSite(this,u,v,along,false,z);
                    float cover=SpreadOnBody(site,z,strength);
                    if(cover<.0001f)continue;
                    float room=CoatRoom(z,top);
                    var contour=coatGrowth.At(site);
                    var sample=coatGrowth.Highlight(SkinDesign(part,site,art),room*contour.Edge);
                    float scale=radius*cover*room;
                    float lift=(sample.Lift*depth+contour.Rise)*scale;
                    mesh.Rake(first+j,contour.Sweep*scale);
                    var shift=new Vector3(Cos(a),top,0)*lift;
                    if(shift.y<0)shift.y=Max(shift.y,-Max(0,mesh.Position(first+j).y-.055f)*.48f);
                    Emboss(first+j,site,sample,cover,strength,shift);
                }
            }
            skinEnd=mesh.Count;
        }

        void CarveLimb(Trait part,int first,int rows,int sides,float outer,SurfaceArt art)
        {
            float strength=art.Strength;
            float bulk=Lerp(.59f,1.15f,L(part))*strength;
            for(int j=0;j<rows;j++)
            {
                float t=j/(float)(rows-1);
                float reach=Ease(.17f+.52f*t,.51f+.46f*t,strength);
                if(reach<=0)continue;
                int ring=first+j*sides;
                var center=Vector3.zero;
                for(int k=0;k<sides;k++)center+=mesh.Position(ring+k);
                center/=sides;
                for(int k=0;k<sides;k++)
                {
                    float v=Repeat(k*PI*2/sides-outer+PI,PI*2)-PI;
                    float cover=reach*(.71f+.29f*Ease(-1,.28f,Cos(v)))*Ease(1,.91f,t);
                    var site=new CoatSite(this,t*(rows<24?2.4f:rows>76?8f:5.2f),v,t,true);
                    var contour=coatGrowth.At(site);
                    var sample=coatGrowth.Highlight(SkinDesign(part,site,art),.62f*contour.Edge);
                    var d=mesh.Position(ring+k)-center;
                    float amount=bulk*cover*Ease(0,.2f,t)*Ease(.94f,.74f,t)*(rows>76?.54f:1);
                    Vector3 shift=d*(Min(.29f,sample.Lift)+.31f*contour.Rise)*amount;
                    if(shift.y<0)shift.y=Max(shift.y,-Max(0,center.y+d.y-.035f)*.33f);
                    Emboss(ring+k,site,sample,cover,strength,shift);
                }
            }
        }

        // On an articulated link or a searching arm, transfer the sampled
        // ring's actual weights. The sockets differ from a walking leg.
        void LinkCoat(int first,int rows,int sides)
        {
            if(genes.Equipped(Slot.Skin) is not Trait part || genes.AspectRank(part)<2)return;
            var art=new SurfaceArt(genes,part);
            Skin Joint(int j)
            {
                var w=mesh.WeightAt(first+j*sides);
                return new Skin(w.boneIndex0,w.boneIndex1,w.weight1);
            }
            if(RootedHide)
            {
                int start=mesh.Count;
                for(int k=0;k<3;k++)
                {
                    int Row(float t)=>RoundToInt(t*(rows-1));
                    int At(float t)=>first+Row(t)*sides+(RoundToInt(sides*(k/3f+.7f*t))%sides);
                    mesh.Tube(t=>mesh.Position(At(t)),t=>{
                        int index=At(t);
                        int ring=first+Row(t)*sides;
                        float r=Vector3.Distance(mesh.Position(index),mesh.Position(ring+(index-ring+sides/2)%sides));
                        return Vector2.one*Min(.035f,r*.18f)*art.Strength*Ease(0,.2f,t)*Ease(1,.74f,t);
                    },t=>Cambium(t,k,t*3),t=>Joint(Row(t)),Finish.Satin,rows,6);
                }
                DetailRange(start,Detail.Bark);
            }
            else CarveLimb(part,first,rows,sides,0,art);
        }

        void LimbCoat(Limb limb,Trait coat,int first,int sides,int rings)
        {
            var art=new SurfaceArt(genes,coat);
            if(RootedHide)
            {
                int start=mesh.Count;
                RootGlove(limb,first,sides,rings);
                DetailRange(start,Detail.Bark);
            }
            else CarveLimb(coat,first,rings+1,sides,limb.side<0?PI:0,art);
        }
    }
}
