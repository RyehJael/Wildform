using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public readonly struct Palette
    {
        public readonly Color Base, Ink, Accent, Glow, Belly, Iris;
        public readonly int Element;
        public readonly float Intensity;
        // Recolor an ingredient before it is mixed with the other pigments.
        // HSL lets a dark ingredient become pale without changing its blend.
        static Color Recolor(Color c,int turn,int saturation,int lightness)
        {
            if(turn==0 && saturation==0 && lightness==0)return c;
            Color.RGBToHSV(c,out float hue,out float s,out float value);
            float light=value*(1-s*.5f);
            float chroma=value*s;
            float sat=chroma/Max(.0001f,1-Abs(2*light-1));
            hue=Repeat(hue+turn/72f,1);
            sat=Lerp(sat,saturation>0?1:0,Abs(saturation)*.05f);
            light=Lerp(light,lightness>0?.98f:.02f,Abs(lightness)*.05f);
            value=light+sat*Min(light,1-light);
            return Color.HSVToRGB(hue,2*(1-light/value),value);
        }

        public Palette(Genome g)
        {
            var element=g.SkinAspect;
            Element=(int)element;
            Intensity=g.Equipped(Slot.Skin) is Trait skin?g.AspectRank(skin)/(float)Catalogue.MaxRank:0;
            (int body, int ink, int accent, int glow, int eyes) = element switch {
                Aspect.Fire  => (0xf76b49,0x8d2545,0xeb3037,0xffcd55,0xff933f),
                Aspect.Frost => (0x81d8f1,0x405dab,0x378dfa,0xa4ffff,0x5bc5ff),
                Aspect.Bloom when g.Has(Trait.Hide)=>(0x793e24,0x351b20,0xaa5a2a,0xfbb343,0xffbf42),
                Aspect.Bloom => (0x8edfa0,0x146765,0x239768,0xe6ff72,0x32e8c5),
                Aspect.Storm => (0x8995ce,0x332e72,0x514ec3,0xffee54,0xffce41),
                Aspect.Moon  => (0xc09bef,0x592977,0x894ce0,0xffb1fe,0xec84ff),
                Aspect.Sun   => (0xffc24c,0xb94d35,0xf88c22,0xfff7a6,0x4ee8cb),
                _ when g.Has(Trait.Scales) => (0x5fc2b7,0x1c5372,0x299586,0xffd475,0x55e3ce),
                _ when g.Has(Trait.Fur) => (0xecaa73,0x953e33,0xd78546,0xffe5a4,0x35e4c4),
                _ => (0xfffdf7,0x586486,0x53b8b1,0xffd77d,0x42e8d2)
            };
            float amount = Element > 0 ? .07f + .78f*Intensity :
                g.Has(Trait.Scales) || g.Has(Trait.Fur) ? .35f + .46f*(g.Level(Trait.Scales)+g.Level(Trait.Fur)) : 1;
            Color coat = Mix(Hex(0xfffdf9), Hex(body), amount);
            Color outline = Hex(ink), pigment = Hex(accent), light = Hex(glow);
            // Mix inherited pigments in a stable order. Even opposing adaptations
            // retain their own local markings, independent of the overall tint.
            Color Green(Color c)=>Recolor(c,g[Modifier.VerdantHue],g[Modifier.VerdantSaturation],g[Modifier.VerdantLightness]);
            Color Amber(int hex)=>Recolor(Hex(hex),g[Modifier.AmberHue],g[Modifier.AmberSaturation],g[Modifier.AmberLightness]);
            Color Dark(int hex)=>Recolor(Hex(hex),g[Modifier.MelaninHue],g[Modifier.MelaninSaturation],g[Modifier.MelaninLightness]);
            void Inherit(Trait trait, float hue, float saturation, float value, float weight)
            {
                if (!g.Has(trait)) return;
                float influence = (.26f+.74f*g.Level(trait))*weight;
                Color Tone(float h,float sat,float v)
                {
                    var c=Color.HSVToRGB(h,sat,v);
                    return trait==Trait.Verdant?Green(c):c;
                }
                coat = Mix(coat,Tone(hue,saturation,value),influence);
                outline = Mix(outline,Tone(hue,.72f,.31f),influence*.74f);
                pigment = Mix(pigment,Tone(hue,.84f,.92f),influence*.48f);
                light = Mix(light,Tone(Repeat(hue-.05f,1),.55f,1),influence*.53f);
            }
            Inherit(Trait.Feathers,.073f,.88f,1,.49f);
            Inherit(Trait.Sleek,.577f,.44f,.67f,.9f);
            Inherit(Trait.Hide,.613f,.13f,.63f,1);
            Inherit(Trait.Pebbled,.215f,.52f,.595f,.87f);
            Inherit(Trait.Mask,.018f,.84f,.98f,.36f);
            Inherit(Trait.Countershade,.579f,.44f,.565f,.66f);
            Inherit(Trait.Fins,.52f,.56f,.93f,.32f);
            Inherit(Trait.Spines,.74f,.39f,.97f,.29f);
            Inherit(Trait.Shell,.28f,.31f,.88f,.33f);
            Inherit(Trait.Stripes,.085f,.65f,1,.53f);
            Inherit(Trait.Spots,.119f,.42f,.99f,.51f);
            Inherit(Trait.Heatproof,.069f,.71f,.95f,.73f);
            Inherit(Trait.Regrowth,.29f,.61f,.83f,.71f);
            Inherit(Trait.Amphibious,.51f,.77f,.86f,.7f);
            Inherit(Trait.Insulation,.565f,.119f,.99f,.87f);
            Inherit(Trait.Poison,.77f,.61f,.47f,.67f);
            Inherit(Trait.Nocturnal,.66f,.57f,.27f,.89f);
            // Body color and exposed keratin are inherited separately. Keep a
            // warm ventral tone on hides, and ivory through the flight coverts.
            if(Element==0 && g.Has(Trait.Fur))
            {
                float weight=Clamp01(g.Level(Trait.Insulation)*.79f);
                coat=Mix(Hex(0xc56b35),Hex(0xfff1d6),weight);
                outline=Hex(0x492a2a);
                pigment=Hex(0x9c3923);
                eyes=0xe79222;
            }
            if(Element==0 && g.Has(Trait.Feathers))
            {
                coat=Mix(Hex(0xebc891),Hex(0xb3733c),g.Level(Trait.Feathers)*.78f);
                outline=Hex(0x372122); pigment=Hex(0x78432c); light=Hex(0xe3ad54);
            }
            if(g.Has(Trait.Scales) && element==Aspect.Fire)
            {
                float warmth=g.Level(Trait.Scales)*(.49f+.51f*Intensity);
                coat=Mix(coat,Hex(0xa4341c),warmth*.93f);
                outline=Mix(outline,Hex(0x35182a),warmth*.82f);
                pigment=Mix(pigment,Hex(0xe64a13),warmth*.74f);
                light=Mix(light,Hex(0xffbc4d),warmth);
                eyes=0xffca36;
            }
            if(g.Has(Trait.Hide)) // Natural folds remain visible under the elemental layer.
            {
                coat=Mix(coat,Hex(0x988e83),g.Level(Trait.Hide)*.71f);
                outline=Mix(outline,Hex(0x483d37),g.Level(Trait.Hide));
            }
            if(g.Has(Trait.Chromatophores))
            {
                coat=Mix(coat,Hex(0xbb4934),g.Level(Trait.Chromatophores)*.93f);
                outline=Hex(0x521829); pigment=Hex(0xcc633e); light=Hex(0xfdd68a);
            }
            if(g.Has(Trait.EquineHead) && Element==0)
            {
                coat=Mix(coat,Hex(0xf2ebdc),.76f*g.Level(Trait.EquineHead));
                outline=Hex(0x655676); pigment=Hex(0xb59169); light=Hex(0xffeca9);
            }
            if(g.Has(Trait.VeilFins))
            {
                float pearl=g.Level(Trait.VeilFins)*(1-.83f*Intensity);
                coat=Mix(coat,Hex(0xb4def2),.86f*pearl);
                outline=Mix(outline,Hex(0x162842),pearl);
                pigment=Mix(pigment,Hex(0x277e9e),pearl);
                light=Mix(light,Hex(0xffc454),pearl);
                if(Element==0)eyes=0xf67928;
            }
            if(g.Has(Trait.Quills))
            {
                float gold=g.Level(Trait.Quills)*(1-.83f*Intensity);
                coat=Mix(coat,Hex(0xffce62),gold);
                outline=Mix(outline,Hex(0x432432),gold);
                pigment=Mix(pigment,Hex(0xe78023),gold);
                light=Mix(light,Hex(0xffec9a),gold);
                if(Element==0)eyes=0x309a96;
            }
            // Structural colors follow the equipped traits, even on a mixed body.
            // Skin pigments remain visible beneath style colors.
            float energy=Intensity;
            void Tint(Branch part, int surface, int dark, int highlight, int shine, int iris)
            {
                if(g[part]==0)return;
                float w=(.46f+.54f*g[part]/Catalogue.MaxRank)*(1-.67f*energy);
                coat=Mix(coat,Hex(surface),w);
                outline=Mix(outline,Hex(dark),w);
                pigment=Mix(pigment,Hex(highlight),w);
                light=Mix(light,Hex(shine),w);
                eyes=iris;
            }
            Tint(Branch.KitePlates,0x819861,0x343e32,0xc16b38,0xef9639,0xa0611b);
            Tint(Branch.RidgeArmor,0x657044,0x202c25,0x808253,0xb0a255,0xe9b43f);
            Tint(Branch.BluntMuzzle,0x513225,0x21181a,0x362320,0xaf8450,0x8c552b);
            Tint(Branch.FelineMuzzle,0xcf914f,0x38211c,0xa4602c,0xf7c16c,0xf1ac34);
            Tint(Branch.OctopusMantle,0xc75243,0x601d3c,0xe97845,0xffda88,0xffbd42);
            Tint(Branch.ApeMuzzle,0x37333a,0x171521,0x69636a,0xaaa6a4,0xb8722d);
            Tint(Branch.Rorqual,0x345f88,0x0e2741,0x6b99b5,0xb6d5dc,0x925628);
            Tint(Branch.Patchwork,0xf5cb81,0x7c390e,0xa45422,0xeec277,0x733818);
            Tint(Branch.JewelPlumes,0x17886f,0x0f2c39,0x128983,0x91efb4,0x27202b);
            Tint(Branch.SailWings,0x985236,0x3c2430,0xb84931,0xffb748,0xf1bc45);
            if(g.Has(Trait.CrystalSkin))
            {
                float k=g.Level(Trait.CrystalSkin)*(1-.41f*Intensity);
                coat=Mix(coat,Hex(0x6943ac),k);
                outline=Mix(outline,Hex(0x211454),k);
                light=Mix(light,Hex(0x66f8f0),k);
            }
            // Pigments are inherited independently of body proportions. A
            // dark coat can still carry vivid warning colors in its markings.
            Inherit(Trait.Verdant,.322f,.64f,.58f,.57f);
            float green=g.Level(Trait.Verdant);
            float amber=g.Level(Trait.Amber)*(1-.57f*Intensity);
            float melanin=g.Level(Trait.Melanism)*(1-.31f*Intensity);
            coat=Mix(coat,Amber(0xf98c26),.872f*amber);
            outline=Mix(outline,Amber(0x90431e),.72f*amber);
            pigment=Mix(pigment,Amber(0xed4007),amber);
            light=Mix(light,Amber(0xffba3b),amber);
            coat=Mix(coat,Mix(Dark(0x24202b),Shade(coat,.174f),.163f),melanin);
            outline=Mix(outline,Dark(0x15121d),melanin);
            var iris=Mix(Hex(eyes),Green(Hex(0xd3af4c)),green*(1-.8f*Intensity));
            iris=Mix(iris,Amber(0xd67919),amber);
            iris=Mix(iris,Dark(0x644939),melanin);
            if(element!=Aspect.None && g.Equipped(Slot.Skin) is Trait surface)
            {
                // Tint the ground between the new folds, including the face
                // and ankle where rigid facets would obstruct a joint.
                var art=new Creature.SurfaceArt(g,surface);
                var ground=art.Paint(element==Aspect.Frost?.51f:.33f);
                if(surface==Trait.Hide && element==Aspect.Bloom)ground=Hex(0x573222);
                if(surface==Trait.Feathers && art.Path==AspectBranch.Snowfall)
                {
                    // A pale face and dark keratin frame a warm winter iris.
                    ground=Mix(ground,art.Tip,art.Power);
                    coat=Mix(coat,art.Light,art.Power);
                    outline=Mix(outline,art.Ink,art.Power);
                    pigment=Mix(pigment,art.Body,art.Power);
                    light=Mix(light,art.Light,art.Power);
                    iris=Mix(iris,Hex(0xe03c1a),art.Power);
                }
                if(surface==Trait.Sleek && art.Path==AspectBranch.Lightning)
                {
                    coat=Mix(coat,art.Ink,art.Power);
                    outline=Mix(outline,art.Ink,art.Power);
                    pigment=Mix(pigment,art.Body,art.Power);
                    light=Mix(light,art.Light,art.Power);
                    iris=Mix(iris,Hex(0xff961c),art.Power);
                }
                if(surface==Trait.Scales && art.Path==AspectBranch.Orchard)
                {
                    ground=Mix(ground,Hex(0x194435),art.Power);
                    coat=Mix(coat,Hex(0x25472d),art.Power);
                    outline=Mix(outline,Hex(0x062939),art.Power);
                    iris=Mix(iris,Hex(0x98dcff),art.Power);
                    light=Mix(light,Hex(0x58e5ff),art.Power);
                }
                if(surface==Trait.Sleek && art.Path==AspectBranch.Orchard)
                {
                    // Pale waxy tegument between the petals, with contrasting
                    // plum sockets and the bright pale green of the ovary.
                    ground=Mix(ground,Hex(0xffdbd9),art.Power);
                    outline=Mix(outline,Hex(0x590e30),art.Power);
                    iris=Mix(iris,Hex(0xc2ffd9),art.Power);
                }
                coat=Mix(coat,ground,art.Strength*(.44f+.23f*art.Power));
            }
            Base = coat;
            Belly = Mix(Hex(0xfff7ed), Base, .11f+.42f*g.Level(Trait.Nocturnal));
            if(g.Has(Trait.Sleek)) Belly=Mix(Belly,Hex(0xc6d4df),g.Level(Trait.Sleek));
            if(g.AspectBranchOf(Trait.Sleek)==AspectBranch.Lightning)
                Belly=Mix(Belly,outline,g.AspectBranchRank(Trait.Sleek)/(float)AspectBranches.MaxRank);
            if(g.Has(Trait.Hide)) Belly=Mix(Belly,coat,.86f*g.Level(Trait.Hide));
            if(g.Has(Trait.Scales)) Belly=Mix(Belly,Hex(Element==1?0xd79752:0xd5bd7c),.8f);
            if(g.AspectBranchOf(Trait.Scales)==AspectBranch.Orchard)
                Belly=Mix(Belly,Hex(0x475725),g.AspectBranchRank(Trait.Scales)/(float)AspectBranches.MaxRank);
            if(g.Has(Trait.Feathers) && Element==1) Belly=Hex(0xffbe46);
            if(g[Branch.BluntMuzzle]>0)Belly=Mix(Belly,Hex(0x806149),.88f);
            if(g[Branch.FelineMuzzle]>0)Belly=Mix(Belly,Hex(0xe9c492),.143f*g[Branch.FelineMuzzle]);
            if(g[Branch.OctopusMantle]>0)Belly=Mix(Belly,Hex(0xffbf84),.2f*g[Branch.OctopusMantle]);
            if(g[Branch.ApeMuzzle]>0)Belly=Mix(Belly,Hex(0x473f42),.2f*g[Branch.ApeMuzzle]);
            if(g[Branch.Rorqual]>0)Belly=Mix(Belly,Hex(0xbbd4d9),.2f*g[Branch.Rorqual]);
            if(g[Branch.RidgeArmor]>0)Belly=Hex(0xd2c49e);
            if(g[Branch.KitePlates]>0)Belly=Hex(0xe3c689);
            if(g[Branch.SailWings]>0)Belly=Mix(Belly,Hex(0xeeb87e),g[Branch.SailWings]*.19f);
            Belly=Mix(Belly,Amber(0xffdc96),.613f*amber);
            Belly=Mix(Belly,Dark(0x403239),melanin);
            Ink = outline;
            Accent = pigment;
            Glow = light;
            Iris = Mix(iris,Color.HSVToRGB(.23f+.24f*g.Level(Trait.Nocturnal),.81f,1),g.Level(Trait.Poison));
        }
    }

    public sealed partial class Creature : IDisposable
    {
        Genome genes;
        public readonly Palette Colors;
        Sculpt mesh = Sculpt.BeginCreature();
        readonly List<Transform> bones = new();
        readonly List<Vector3> pivots = new();
        List<int> waveRoots = new();
        Transform root;
        Material material;
        Mesh model;
        SkinnedMeshRenderer renderer;
        List<(string name,int parent)> skeleton=new();
        public readonly Bounds Bounds;
        readonly Vector3[] silhouette;
        readonly int faceSample,faceSampleEnd;
        // Ground movement fades before full flight. Keep the resting
        // pose off throughout that handover, including water strokes.
        float AtRest=>(1-Ease(0,1,motion.travel))*(1-flying)*(1-motion.paddle);
        float RestingTurn=>-5*genes[Modifier.HeadTurn]*AtRest;

        // A sparse set of points across every loft is sufficient for framing.
        // Testing the projected silhouette avoids empty space between wing tips
        // and tail tips inflating an axis-aligned bounding box at oblique angles.
        public Bounds ViewBounds(Quaternion look)
        {
            var basis=Quaternion.Inverse(look);
            Vector3 min=Vector3.positiveInfinity,max=Vector3.negativeInfinity;
            // A sideways glance can put a broad rack well outside its
            // straight-ahead outline. Frame the intended pose, leaving the
            // small animated nods and blinks free to move within that frame.
            float turn=RestingTurn;
            var pivot=pivots[head];
            var glance=Quaternion.AngleAxis(turn,Vector3.up);
            for(int i=0;i<silhouette.Length;i++)
            {
                var point=silhouette[i];
                if(turn!=0 && i>=faceSample && i<faceSampleEnd)
                    point=pivot+glance*(point-pivot);
                var p=basis*(point-Bounds.center);
                min=Vector3.Min(min,p);
                max=Vector3.Max(max,p);
            }
            var bounds=new Bounds();
            bounds.SetMinMax(min,max);
            return MotionView(basis,bounds);
        }
        readonly int body, head, hip;
        readonly int[] eyes = new int[2], ears = new int[2], wings = new int[2];
        readonly int[] legs = new int[2*Modifiers.MaxPairs], feet = new int[2*Modifiers.MaxPairs];
        int jaw;
        readonly int[] tail = new int[6], trunk = new int[4];

        readonly float width, height, nose, stretch, lift, floor, rear, rump;
        public float Midpoint => (rear-nose)*.5f;
        public float Diameter => width * 2 * genes.Scale(Proportion.BodyThickness);
        public float Length => rear+nose;
        public float Height => floor+height*2*genes.Scale(Proportion.BodyThickness);
        public Transform Root => root;
        public Mesh Model => model;
        public Genome Genes => genes;

        // The fitting pass only needs coordinates in bind space. Defer Unity
        // objects and the final local offsets until every pivot is fitted.
        public sealed class Prepared : IDisposable
        {
            Creature fitted;

            /// <summary>Fit a new body. May run on a worker with an immutable genome.</summary>
            public Prepared(Genome genome)
            {
                fitted=new Creature(genome);
                fitted.mesh.Pack();
            }

            /// <summary>Consume the fit once, on Unity's main thread.</summary>
            public Creature Create(Transform parent,Shader shader,Creature previous=null)
            {
                var rig=fitted ?? throw new ObjectDisposedException(nameof(Prepared));
                fitted=null;
                rig.Bind(parent,shader,previous,previous!=null);
                return rig;
            }

            public void Dispose()
            {
                fitted?.mesh.EndCreature();
                fitted=null;
            }
        }

        public Creature(Transform parent, Genome genome, Shader shader, Creature previous = null, bool morphFromPrevious = true)
            : this(genome)
        {
            Bind(parent,shader,previous,morphFromPrevious);
        }

        Creature(Genome genome)
        {
            genes = genome;
            if(genes.CanFly && genes.Equipped(Slot.Sides) is Trait wing)
            {
                // The arm reaches adult proportions at rank three.
                // The last two ranks enlarge and ornament the open fan.
                wingMaturity=Clamp01(.4f*genes[wing]-.2f);
                wingDisplay=Clamp01(.5f*(genes[wing]-3));
            }
            Colors = new Palette(genes);
            float mass = LateGrowth(L(Trait.Bulk));
            LegRank=SlotRank(Slot.Legs);
            FootRank=SlotRank(Slot.Feet);
            if (LegRank==0) LegRank=FootRank;
            if (FootRank==0) FootRank=LegRank;
            HasLegs=LegRank>0;
            width = .929f + .307f*mass;
            height = .805f + .163f*mass;
            nose = 1.04f + .136f*mass;
            rorqual=L(Branch.Rorqual);
            baleen=L(Branch.BaleenHead);
            nose+=baleen*(1.36f+.91f*rorqual);
            skullType=genes.Equipped(Slot.Head);
            neckType=genes.Equipped(Slot.Neck);
            stretch=PlanLength(mass,out float cap);
            stretch=WingAndTailRoom(stretch);
            floor = HasLegs ? StanceHeight() : .001f;
            lift = height+floor;
            rump = .27f + stretch;
            rear = cap<0?rump+.94f+.18f*mass:rump+cap;
            body = Joint("Spine",new Vector3(0,lift,Midpoint));
            hip = Joint("Pelvis",new Vector3(0,lift,rump),body);
            PlanCervicals();
            cervical=BuildNeck();
            head = Joint("Head",new Vector3(0,lift,hasProfile?-.298f:-.19f),cervical,waveRoot:true);
            if(neckChain!=null)neckChain[^1]=head;

            // Put the hinge near the back of an extended mandible. The jaw
            // can then lower the muzzle while the cheek and orbit stay put.
            var hinge=longJaw || VentralBite ?
                new Vector3(0,AxisY(-.535f*nose)-.144f*height,-.535f*nose) : Cheek(0,-.165f);
            jaw=Joint("Jaw",hinge,head);
            PlanBodyAspect();
            Torso();
            if(genes.AtSocket(Slot.Skin) is Trait skin && genes.AspectRank(skin)>0)
                coatGrowth=new CoatGrowth(this,skin);
            faceFirst=mesh.Count;
            Face();
            // Cheek pigment follows the loft in its original coordinates.
            var orbital=OrchidLip?pivots[eyes[1]]:Vector3.zero;
            Crown();
            Muzzle();
            SkullDetails();
            faceEnd=mesh.Count;
            // The last gills cross onto the neck. Fit them to the same
            // surface and bones as the skin instead of the rigid skull.
            if(!longJaw && HasMawVents)GillVents();
            if(mantleRank>0)MantlePapillae();
            Mantle();
            bool flight=Has(Trait.Wings)||Has(Trait.BatWings);
            // Seat the wing hinge on the fitted segments. Warping a resting
            // hindwing through each constriction would crumple its trailing edge.
            bool fitMoth=Has(Trait.MothWings) && (stance>0 || Has(Trait.Segmented) || (Has(Trait.Sinuous) && !HasLegs)
                || Has(Branch.MosaicWings) || genes[Proportion.Wingspan]>0);
            // The free margin of a broad mantle can reach past the end
            // of the torso. Fit the attachment before extending the web.
            bool fitLobes=genes.CanFly && genes.AtSocket(Slot.Fins).HasValue ||
                Has(Trait.MantleFins) && genes[Modifier.FinWidth]>0;
            // Grow the fan after the body narrows. Squeezing the free
            // rays into a disc's profile catches them in the dorsal veil.
            fitLobes |= Has(Trait.DiscBody) && Power(Trait.Fins)>0;
            fitLobes |= Has(Trait.VeiledFins);
            fitLobes |= rorqual>0 && Has(Trait.BladeFins);
            fitLobes |= OrchardFrills;
            fitLobes |= FittedFins && (Has(Trait.BladeFins) || Has(Trait.Fins) || Has(Trait.GillFrills));
            if(Has(Trait.MothWings) && !fitMoth) Flanks(false,true);
            if(!fitLobes) Flanks();

            bool reshape=Shaped;
            if (reshape) FitSkeleton();
            // Limbs are built against the fitted body. Warping a finished leg
            // with the torso would also bend the ankle and distort the sole.
            int fittedCount=mesh.Count;
            if(Has(Trait.Barbels)) BuildBarbels();
            if(Has(Trait.VeilFins)) VeilFins();
            if(genes.AspectCount>0)AspectMantles();
            if(flight) FlightRig();
            if(fitMoth) Flanks(true,true);
            if(fitLobes) Flanks(true);
            int coatStart=mesh.Count;
            if(hasProfile && (Has(Trait.Fur)||Has(Trait.Feathers)) && !Has(Trait.Mane)) NeckCoat();
            int coatEnd=mesh.Count;
            if (HasLegs) LimbPairs();
            else MeasureBelly();
            // Fit the last rows around the actual limb and fin sockets.
            if(Has(Trait.Quills)) PufferQuills();
            if(Has(Trait.Plates) && FloweringRidge)
            {
                OrchardRidge(new SurfaceArt(genes,Trait.Plates),L(Branch.RidgeArmor));
            }
            GrowSkin();
            if(OrchidLip)OrchidCheeks(orbital);
            if(Has(Trait.FlowMane)) FlowingMane();
            if(Has(Trait.Mane) || Has(Trait.FlowMane))ManeTrail();
            if(genes.AspectCount>0 || details.Count>0)
            {
                MapAspects(fittedCount,coatStart,coatEnd);
            }
            Bounds=mesh.Fit(reshape ? WarpSkin : null,
                fittedCount,reshape && mesh.Count>fittedCount ? LimbPigment : null,hasProfile,Nap);
            if(tailStart>0)
            {
                ProjectStock(stock);
                if(brushes!=null)foreach(var brush in brushes)ProjectStock(brush);
            }
            if(genes.AspectCount>0)
            {
                // Each part builds its own Aspect in its anatomical frame.
                // Only the tail's light trail needs the fitted positions.
                AuroraTail();
                Bounds=mesh.IncludeEffects(Bounds,effectRanges);
            }
            int interval=Max(1,mesh.Count/2317);
            faceSample=(faceFirst+interval-1)/interval;
            faceSampleEnd=(faceEnd+interval-1)/interval;
            silhouette=new Vector3[(mesh.Count-1)/interval+1];
            for(int i=0;i<silhouette.Length;i++)silhouette[i]=mesh.Position(i*interval);
            sections=null;
            if(!Has(Trait.Wings) && (Has(Trait.Sinuous) || (!HasLegs && genes.Swims && !Has(Trait.Mantled))))
                FitWaveAnchors();
        }

        void Bind(Transform parent,Shader shader,Creature previous,bool morphFromPrevious)
        {
            if(genes.CanFly && genes.Equipped(Slot.Sides) is Trait wing)
                previousDisplay=previous!=null && previous.Has(wing)?previous.wingDisplay:wingDisplay;
            root=new GameObject("Living form").transform;
            root.SetParent(parent,false);
            var bind=new Matrix4x4[pivots.Count];
            bones.Capacity=pivots.Count;
            for(int i=0;i<pivots.Count;i++)
            {
                var (name,link)=skeleton[i];
                var node=new GameObject(name).transform;
                node.SetParent(link<0?root:bones[link],false);
                node.localPosition=pivots[i]-(link<0?Vector3.zero:pivots[link]);
                bones.Add(node);
                bind[i]=Matrix4x4.Translate(-pivots[i]);
            }
            skeleton=null;
            model=mesh.Upload("Wildform • skinned anatomy",bind);
            model.bounds=Bounds;
            if(maneJoints!=null || maneLocks.Count>0)MeasureHair();
            // The reticulated pigment needs physical distances along the raised
            // neck and legs. Store its rest position independently of skinning.
            if(Has(Branch.Patchwork))model.SetUVs(3,model.vertices);
            if(aspectOwners!=null)
            {
                BindAspects(previous);
                BindAspectDetails();
            }
            if(Has(Trait.Wings))PrepareFeatherFold();
            if(previous!=null)
            {
                ContinueMotion(previous);
                if(morphFromPrevious)PrepareGrowth(previous);
            }
            if(featherDelta!=null)
            {
                featherFold=model.blendShapeCount;
                model.AddBlendShapeFrame("Folded feathers",100,featherDelta,featherNormals,null);
                featherNormals=null;
            }
            renderer = root.gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh = model;
            renderer.bones = bones.ToArray();
            renderer.rootBone = root;
            // The bind pose has raised wings. A full downstroke reaches both
            // farther out and lower, even when a small animal carries large wings.
            var padding=genes.CanFly?new Vector3(6,10,6):Vector3.one*3.4f;
            if(Has(Trait.ForkedTail) && genes.Swims)padding.z+=2*forkSize.y;
            renderer.localBounds = new Bounds(Bounds.center, Bounds.size + padding);
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.quality = SkinQuality.Bone2;
            material = new Material(shader) { name = "Glazed skin" };
            material.SetVector("_Form",new Vector4(width,height,lift,rump));
            material.SetVector("_Structure",new Vector4(L(Trait.Chromatophores),L(Trait.RaptorFeet),headRank,L(Trait.EquineHead)));
            SetSurface(material);
            material.SetVector("_Hide",new Vector4(L(Trait.Fur),L(Trait.Scales),L(Trait.Stripes),L(Trait.Spots)));
            material.SetVector("_Magic",new Vector4(Colors.Element,Colors.Intensity*(RootedHide?.32f:1),rear,nose));
            material.SetVector("_Traits",new Vector4(L(Trait.Insulation),L(Trait.Poison),L(Trait.Nocturnal),L(Trait.Heatproof)));
            material.SetVector("_Ecology",new Vector4(L(Trait.Regrowth),L(Trait.Amphibious),L(Trait.Paws),L(Trait.Bulk)));
            material.SetVector("_Accent",Colors.Accent);
            material.SetVector("_Ink",Colors.Ink);
            material.SetVector("_Glow",Colors.Glow);
            material.SetVector("_Belly",RootedHide?
                Mix(Colors.Belly,Hex(0x663821),Power(Trait.Hide)*L(Trait.Hide)):Colors.Belly);
            material.SetVector("_BasePigment",Colors.Base);
            var vision=genes.Equipped(Slot.Eyes);
            // The continuous bridge can carry its own grain. Send its owner
            // separately so no material IDs interpolate across the cheek.
            material.SetVector("_Vision",new Vector4(vision.HasValue?Catalogue.RowOf(vision.Value)+1:0,
                SlotRank(Slot.Eyes),OrchardSnout?1+(int)Trait.Snout:0,L(Trait.Streamlined)));
            material.SetFloat("_Feline",felineRank);
            material.SetVector("_Coat",new Vector4(L(Trait.Feathers),L(Trait.Pebbled),L(Trait.Sleek),L(Trait.Hide)));
            float SkinPower(AspectBranch path)=>genes.Equipped(Slot.Skin) is Trait coat && genes.AspectBranchOf(coat)==path?
                genes.AspectBranchRank(coat)/(float)AspectBranches.MaxRank:0;
            material.SetVector("_Evolution",new Vector4(L(Branch.PlateScales),L(Branch.MirrorScales),SkinPower(AspectBranch.Caldera),SkinPower(AspectBranch.Phoenix)));
            material.SetVector("_Climates",new Vector4(SkinPower(AspectBranch.Aurora),SkinPower(AspectBranch.Glacier),L(Branch.WarningRings),L(Branch.ToxicStripes)));
            material.SetVector("_Enchantment",new Vector4(L(Trait.Runic),L(Trait.CrystalSkin),L(Trait.Dusting),0));
            material.SetVector("_Pigments",new Vector4(L(Trait.Verdant),L(Trait.Melanism),L(Trait.Amber),WinterDown));
            material.SetVector("_Wild",new Vector4(L(Branch.Patchwork),L(Branch.JewelPlumes),L(Branch.BluntMuzzle),L(Branch.RidgeArmor)));
            material.SetVector("_Dusk",new Vector4(L(Branch.StarField),L(Branch.LuminousLines),0,0));
            material.SetVector("_Marks",new Vector4(L(Trait.Rosettes),L(Trait.Bands),L(Trait.Mask),L(Trait.Countershade)));
            material.SetVector("_Reef",new Vector4(L(Trait.DiscBody),L(Trait.PuffBody),L(Trait.ReefHead),mantleRank));
            material.SetVector("_Whale",new Vector4(rorqual,baleen,0,0));
            var back=BackStyle(Slot.Back);
            var mane=BackStyle(Slot.Mane);
            material.SetVector("_ManeStyle",mane);
            material.SetVector("_BackStyle",back);
            var fins=FinStyle();
            material.SetVector("_FinStyle",fins);
            var pinna=EarStyle();
            material.SetVector("_EarStyle",pinna);
            // Mesh streams that do not exist are undefined on some graphics
            // backends. Only read channels supplied by this particular mesh.
            if(aspectOwners!=null)
            {
                aspectChannels=model.HasVertexAttribute(VertexAttribute.TexCoord7)?4:
                    model.HasVertexAttribute(VertexAttribute.TexCoord6)?3:
                    model.HasVertexAttribute(VertexAttribute.TexCoord5)?2:1;
                material.SetVector(AspectCueId,new Vector4(0,0,0,aspectChannels));
                // Match the painted vertex owner, including on hybrid builds.
                // The three regions meet on one continuous skin.
                float Panel(Trait part,Branch path)=>Has(path) && Power(part)>0?1+(int)part:0;
                var panels=new Vector4(Panel(Trait.Streamlined,Branch.Rorqual),
                    Panel(Trait.BroadHead,Branch.BaleenHead),Panel(Trait.CrescentTail,Branch.FlukeTail),0);
                if(panels!=Vector4.zero)
                {
                    panels.w=TailJoin();
                    material.SetVector("_WhalePanels",panels);
                }
            }
            if(model.subMeshCount>1)
            {
                veil=new Material(material){name="Luminous film",renderQueue=(int)RenderQueue.Transparent};
                // Shader-only uniforms are not serialized material properties.
                // Initialize the film even for previews which never tick.
                veil.SetVector(AspectCueId,new Vector4(0,0,0,aspectChannels));
                veil.SetVector("_BackStyle",back);
                veil.SetVector("_ManeStyle",mane);
                veil.SetVector("_FinStyle",fins);
                veil.SetVector("_EarStyle",pinna);
                veil.SetFloat("_WriteDepth",0);
                // Premultiplied glass and additive flame light share the
                // transparent pass without dimming the scene behind a flame.
                veil.SetFloat("_Source",(float)BlendMode.One);
                veil.SetFloat("_Destination",(float)BlendMode.OneMinusSrcAlpha);
                veil.SetShaderPassEnabled("ShadowCaster",false);
                renderer.sharedMaterials=new[]{material,veil};
            }
            else renderer.sharedMaterial = material;
            FitMotion(Max(1,mesh.Count/2317));
            featherDelta=null;
            waveRoots=null;
            mesh.EndCreature();
            mesh=null;
        }

        void SetSurface(Material target)
        {
            Vector4 Motif(Modifier scale,Modifier shift,Modifier hue)
                =>new(1/genes.Scale(scale),genes[shift]*.047f,genes[hue]*(5*Deg2Rad),0);
            var dye=Motif(Modifier.AffinityScale,Modifier.AffinityShift,Modifier.AffinityHue);
            dye.w=genes.Equipped(Slot.Skin) is Trait skin?1+(int)skin:0;
            target.SetVector("_AffinityEdit",dye);
            target.SetVector("_FrostingEdit",Motif(Modifier.FrostingScale,Modifier.FrostingShift,Modifier.FrostingHue));
            target.SetVector("_WarningEdit",Motif(Modifier.WarningScale,Modifier.WarningShift,Modifier.WarningHue));
            target.SetVector("_StarEdit",Motif(Modifier.StarScale,Modifier.StarShift,Modifier.StarHue));
            target.SetVector("_SeamEdit",Motif(Modifier.SeamScale,Modifier.SeamShift,Modifier.SeamHue));
            target.SetVector("_VeinEdit",Motif(Modifier.VeinScale,Modifier.VeinShift,Modifier.VeinHue));
            target.SetVector("_RippleEdit",Motif(Modifier.RippleScale,Modifier.RippleShift,Modifier.RippleHue));
            target.SetVector("_TintEdit",new Vector4(genes[Modifier.CoatHue],genes[Modifier.IrisHue],
                genes[Modifier.PatternHue],0)*(5*Deg2Rad));
            target.SetFloat("_Silver",genes[Modifier.HairSilver]/20f);
            target.SetVector("_Trim",new Vector4(genes[Modifier.MarkBorder]/20f,genes[Modifier.IrisGlow]/20f,
                genes[Modifier.FurLength]/20f,BrushCoverage));
            target.SetVector("_PatternEdit",new Vector4(1/genes.Scale(Modifier.PatternScale),
                genes[Modifier.PatternShift]*.047f,genes.Scale(Modifier.PatternContrast),0));
            target.SetVector("_SurfaceEdit",new Vector4(1/genes.Scale(Modifier.CoatScale),
                genes[Modifier.CoatGloss]/16f,genes[Modifier.Saturation]/20f,genes[Modifier.Lightness]/20f));
        }

        /// <summary>Apply a change to pattern or coat shader settings in place.
        /// Returns false without touching the creature if the edit needs a new mesh.</summary>
        public bool TryUpdateSurface(Genome next)
        {
            if(!material || !genes.Matches(next,true))return false;
            genes=next;
            SetSurface(material);
            if(veil!=null)SetSurface(veil);
            return true;
        }

        /// <summary>Play the fitted growth transition again after a preview.</summary>
        public void RestartGrowth()
        {
            morph=model.blendShapeCount>0 && model.GetBlendShapeName(0)=="Growth";
        }

        public void Dispose()
        {
            if (root)
            {
                root.gameObject.SetActive(false);
                Release(root.gameObject);
            }
            Release(model);
            Release(material);
            if(veil!=null)Release(veil);
        }

        static void Release(UnityEngine.Object asset)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) { UnityEngine.Object.DestroyImmediate(asset); return; }
#endif
            UnityEngine.Object.Destroy(asset);
        }

        int Joint(string name, Vector3 position, int parent = -1, bool waveRoot = false)
        {
            int index = pivots.Count;
            skeleton.Add((name,parent));
            pivots.Add(position);
            // Descendants retain their local animation inside the same moving frame.
            waveRoots.Add(waveRoot ? index : parent < 0 ? -1 : waveRoots[parent]);
            return index;
        }

        static Skin Chain(int[] chain, float t)
        {
            float at = Clamp01(t)*(chain.Length-1);
            int i = Min(chain.Length-2,FloorToInt(at));
            return new Skin(chain[i],chain[i+1],at-i);
        }

        float L(Trait t) => genes.Level(t);
        bool Has(Trait t) => genes.Has(t);

        // All sockets sample this same surface. A long body inserts a saddle between
        // the skull and pelvis instead of stretching the face or elongating paws.
        float CrossSection(float z)
        {
            float end = z < 0 ? z/nose : Max(0,(z-rump)/(rear-rump));
            return Sqrt(Max(.0000001f,1-end*end));
        }
        float Neck(float z) => Ease(-.27f,rump*.56f+.38f,z);
        float Waist(float z) => Neck(z)*(1-Ease(.5f*rump,rump+.23f,z));
        float RadX(float z) => width * CrossSection(z) * (1-.055f*Neck(z)-.14f*Waist(z)*L(Trait.Length));
        float RadY(float z) => height * CrossSection(z) * (1-.11f*Neck(z)-.11f*Waist(z)*L(Trait.Length));
        float AxisY(float z) => lift + .045f*(1-Neck(z)) - .025f*Neck(z);
        // Almost every ring samples the same station 96 times. Its radii
        // and centre depend only on z, even when the skin carries a pattern.
        float surfaceZ=float.NaN, surfaceX, surfaceY, surfaceAxis, surfaceRadius;
        Vector3 Surface(float z, float angle)
        {
            if(z!=surfaceZ)
            {
                surfaceZ=z;
                surfaceX=RadX(z);
                surfaceY=RadY(z);
                surfaceAxis=AxisY(z);
                surfaceRadius=CrossSection(z);
                BodyContours(z);
            }
            float y = Sin(angle);
            float h = surfaceY;
            // Full, soft lower cheeks that flatten gently into the ground.
            float widen = 1 - .077f*y;
            float vertical = surfaceAxis+h*y;
            if (y < 0)
            {
                vertical += y*(surfaceAxis-floor-h)*surfaceRadius*surfaceRadius;
                float k = vertical-floor;
                vertical = floor+k*(.4f+.6f*Ease(0,.20f,k));
                // A suspended fish has no flattened contact patch. Keep
                // the curvature around the jaw, belly and caudal stalk.
                float round=Max(L(Trait.DiscBody),L(Trait.PuffBody));
                vertical=Lerp(vertical,surfaceAxis+h*y,round);
            }
            // Round the ribs at mid-height, flatten the shoulder on a
            // heavy build, and let the belly tuck up behind the ribcage.
            float sideCurve=(1-y*y)*Abs(y);
            float x=surfaceX*Cos(angle)*widen*(1+shoulderVolume+flankRoll*sideCurve);
            float contour=backLine*Max(0,y)*y+bellyTuck*Max(0,-y)*Ease(floor,floor+.34f,vertical);
            vertical+=surfaceY*contour;
            if(HasLegs && (Has(Trait.Striders) || Has(Trait.Haunches) || Has(Trait.Pillars)))
            {
                // The upper edge of each limb disappears under a sheet of
                // muscle continuing across the shoulder blade or iliac crest.
                float side=Cos(angle);
                float shoulder=(z-.255f-.257f*y)/.266f;
                float haunch=(z-rump+.131f-.178f*y)/.362f;
                float scapula=.105f*Exp(-shoulder*shoulder)-.057f*Exp(-Pow((shoulder-1.13f)*1.747f,2));
                float gluteal=.114f*Exp(-haunch*haunch)-.043f*Exp(-Pow((haunch+1.051f)*2,2));
                float muscle=(scapula+gluteal)*side*side*Ease(-.031f,.261f,z);
                x*=1+muscle*(1-.54f*L(Trait.Pillars));
                vertical+=height*muscle*y*.424f;
            }
            if(rorqual>0 || baleen>0)WhaleSection(z,angle,ref x,ref vertical);
            if(bodyElement!=Aspect.None)SculptBody(z,angle,ref x,ref vertical);
            return new Vector3(x,vertical,z);
        }

        Color CoatAt(float z,float a)
        {
            // Reserve exposed underfur at the muzzle, throat and inside the legs.
            if(felineRank>0 && z<.31f)return FelineCoat(z,a);
            if(Has(Branch.ApeMuzzle) && z<0)return ApeCoat(z,a);
            if(Has(Branch.KnuckleWalk) && z>=0 && Has(Trait.Fur))
            {
                float n=z/rump;
                float arch=Sin(a)+.104f*Cos(4*a+11*n);
                float saddle=Ease(.114f,.61f,n)*Ease(1.72f,1.09f,n)*Ease(-.48f,.41f,arch);
                return Mix(Colors.Base,Mix(Colors.Glow,Colors.Base,.25f),saddle*L(Branch.KnuckleWalk));
            }
            if(mantleRank>0)return MantleColor(z,a);
            if(rorqual>0)return WhaleCoat(z,a);
            if(Has(Trait.RaptorFeet))
                return Mix(Colors.Belly,Colors.Base,Ease(.092f,.574f,z-.061f*Sin(a)));
            if(Has(Trait.EquineHead))
            {
                float noseShade=Ease(.805f,1.019f,-z/nose);
                return Mix(Colors.Base,Mix(Colors.Ink,Hex(0xb7897d),.54f),noseShade*.72f);
            }
            if(Has(Trait.Trunk))
                return Mix(Colors.Base,Colors.Ink,.172f*Ease(.579f,.947f,-z/nose)*Ease(.51f,-.514f,Sin(a)));
            if(Has(Trait.Snout))
            {
                float bib=Ease(-.034f,-.464f,Sin(a)+.092f*Cos(7*z))*(1-Ease(.117f,.78f,z));
                return Mix(Colors.Base,Colors.Belly,bib);
            }
            return Colors.Base;
        }

        Skin SkinAt(float z,float a,Skin skin)
        {
            if(!hasProfile || z>-.49f*nose || Sin(a)>-.03f) return skin;
            if(VentralBite)
            {
                // Recover the coordinate along the curved lips. The upper jaw
                // is fixed, with the skin stretching down to the lower teeth.
                float u=Atan2(Cos(a),-Sin(a))/BiteArc;
                if(Abs(u)>=1)return skin;
                float t=Clamp01((z/nose-BiteTop(u))/Max(.001f,BiteGape(u)));
                return new Skin(head,jaw,LowerJaw(u)*t*Ease(.49f,.684f,-z/nose));
            }
            if(!(Has(Trait.Snout)||Has(Trait.Fangs)||Has(Trait.EquineHead)||Has(Trait.Maw))) return skin;
            float lower=Ease(.52f,.88f,-z/nose)*Ease(-.03f,-.41f,Sin(a));
            return new Skin(head,jaw,lower);
        }

        Skin Backbone(float z)
        {
            if(hasProfile && z<NeckBase)return NeckSkin(z);
            if (z<.04f) return new Skin(head,body,Ease(-.43f,.04f,z));
            if(!HasLegs && Has(Trait.Mantled))
                return new Skin(body,hip,Ease(hasProfile?NeckBase:.04f,Min(1.28f,rump+.33f),z));
            return new Skin(body,hip,Ease(hasProfile?NeckBase:.04f,rump+.33f,z));
        }

        const int BodySides=96;
        int browRing;
        float[] trunkStations;

        void Torso()
        {
            const int sides=BodySides;
            bool proboscis=Has(Trait.Trunk);
            browRing=mesh.Count;
            int extraThroat=Has(Branch.TowerNeck)?90:0;
            extraThroat+=RoundToInt(14*(genes.Scale(Proportion.NeckLength)-1));
            int extraFace=Has(Branch.LongJaws)?45:0;
            if(baleen>0)extraFace+=64;
            // Keep the normal face and shoulder resolution. The long, nearly
            // cylindrical middle needs fewer rings per unit than the end caps.
            int rings = 86 + RoundToInt(stretch*22-Max(0,stretch-6)*13)+(hasProfile?56+extraThroat+extraFace:0);
            if(shapedRings)rings=Max(rings,84+genes[Modifier.Segments]*15+(hasProfile?56+extraThroat+extraFace:0));
            bool withTail=HasSlot(Slot.Tail);
            float join=withTail?TailJoin():rear;
            trunkStations=new float[rings+1];
            for (int i = 0; i <= rings; i++)
            {
                float t = .5f-.5f*Cos(PI*i/rings);
                float z = Lerp(-nose,withTail ? join : rear,t);
                if(hasProfile)
                {
                    // Keep reinforcement rings around the throat even with a long torso.
                    int fore=48+extraFace, throat=42+extraThroat;
                    if(i<fore) z=Lerp(-nose,Occiput,1-Cos(PI*.5f*i/fore));
                    else if(i<fore+throat) z=Lerp(Occiput,NeckBase,(i-fore)/(float)throat);
                    else z=Lerp(NeckBase,join,Sin(PI*.5f*(i-fore-throat)/(rings-fore-throat)));
                }
                // Comparable across different lengths and throat resolutions.
                trunkStations[i]=z<0?z/nose:z/join;
                int start = mesh.Count;
                var skin = Backbone(z);
                for (int j = 0; j < sides; j++)
                {
                    float a = 2*PI*j/sides;
                    float station=z;
                    if(proboscis && z<Occiput)
                        station+= (nose+TrunkSeam(a))*(1-Ease(-nose,Occiput,z));
                    mesh.Point(Surface(station,a),BodyCoat(station,a,CoatAt(station,a)),SkinAt(station,a,skin),Finish.Coat,Cos(a),Sin(a));
                }
                if (i > 0) mesh.Band(start-sides,sides);
                if ((i == 0 && !proboscis) || (i == rings && !withTail))
                    mesh.Pole(start,sides,i == 0 ? Vector3.back : Vector3.forward);
            }
            trunkRings=rings+1;
            if(withTail)
            {
                TailLoft(join,sides);
                ShapeTail(join);
            }
        }

        // Solve front-facing features against the cheeks, including bulk and squash.
        Vector3 Front(float x, float y, float offset = 0)
        {
            float lo = -nose, hi = -.001f;
            float target = AxisY(-nose)+y;
            for (int i = 0; i < 16; i++)
            {
                float z = (lo+hi)*.5f;
                float sine = (target-AxisY(z))/(RadY(z) + (y < 0 ? (AxisY(z)-floor-RadY(z))*Pow(CrossSection(z),2) : 0));
                float cosine = x/(RadX(z)*(1-.077f*sine));
                if (sine*sine+cosine*cosine > 1) lo = z;
                else hi = z;
            }
            return new Vector3(x,target,hi-offset);
        }
    }
}
