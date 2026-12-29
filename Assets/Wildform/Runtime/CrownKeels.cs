using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // These codes identify the fluting coordinates on a Crown surface.
        enum CrestBlade { Scimitar=10, Chamber, Spur, Left, Right }

        void BladeCrest()
        {
            var seat=Surface((Has(Trait.FlowMane) || Has(Trait.Spines)?-.65f:-.566f)*nose,PI*.5f);
            int first=mesh.Count,joints=pivots.Count;
            crestArt=new CrownArt(genes,Trait.CranialBlade);
            int stage=genes[Trait.CranialBlade];
            if(Has(Branch.TwinCrest))
            {
                int style=genes[Branch.TwinCrest];
                BladePlate(CrestBlade.Left,style,stage,seat);
                BladePlate(CrestBlade.Right,style,stage,seat);
            }
            else if(Has(Branch.HatchetCrest))
            {
                int style=genes[Branch.HatchetCrest];
                BladePlate(CrestBlade.Chamber,style,stage,seat);
                BladePlate(CrestBlade.Spur,style,stage,seat);
            }
            else BladePlate(CrestBlade.Scimitar,stage,stage,seat);

            // A long snout can change the seat without pulling a thin edge
            // through the taper of the skull. Keep the joints in that frame.
            float scale=Lerp(1,skullHeight,.61f);
            Mount(first,seat,Quaternion.identity,new Vector3(Lerp(1,skullWidth,.65f),scale,scale),joints);
            Bud(Trait.CranialBlade,first,seat);
        }

        // The two sides of a section can grow independently. In the vertical
        // plates they follow the cutting and trailing edges. On the paired
        // sails and the rear spur they run along the lower and upper margins.
        readonly struct BladeSection
        {
            public readonly Vector3 Near,Far;
            public readonly float Depth;
            public BladeSection(Vector3 a,Vector3 b,float d){Near=a;Far=b;Depth=d;}
            public Vector3 At(float v)=>Vector3.Lerp(Near,Far,.5f+.5f*v);
        }

        // The first cut happens in the bone itself. A fault, a rolled lip
        // or a new sinus is visible even before the layers clear the plate.
        // These contours recede with the plate when its growth opens out.
        static BladeSection OpenSeams(BladeSection bone,CrestBlade part,Aspect family,float t,float k)
        {
            bool spur=part==CrestBlade.Spur;
            bool pair=part is CrestBlade.Left or CrestBlade.Right;
            bool upright=!spur && !pair;
            bool axe=part==CrestBlade.Chamber;
            float edge=Ease(.07f,.41f,t);
            float crest=part switch {CrestBlade.Left or CrestBlade.Right=>.37f,CrestBlade.Chamber=>.74f,_=>.53f};
            float Notch(float pos,float span)=>Max(0,1-Abs(t-pos)/span);
            float Roll(float pos,float span)=>SmoothStep(0,1,Notch(pos,span));
            float near=0,far=0,depth=0;
            switch(family)
            {
                case Aspect.Fire:
                    // The free edge forms a taller tongue above a cleft.
                    far=.53f*Sin(14*t-2*crest)-.74f*Roll(crest+.15f,.089f);
                    near=upright?.48f*Sin(12*t):0;
                    break;
                case Aspect.Frost:
                    // A high cold front breaks along a succession of facets.
                    far=.65f*Notch(crest,.096f)+.86f*Notch(crest+.19f,.11f)-.34f*Notch(crest-.13f,.11f);
                    near=pair?0:.39f*Notch(.38f,.13f)+.61f*Notch(.67f,.105f);
                    depth=.31f;
                    break;
                case Aspect.Bloom:
                    // Split the rim between the folded bracts.
                    far=.51f*Roll(crest-.13f,.23f)-.88f*Roll(crest+.043f,.13f)+.57f*Roll(crest+.21f,.18f);
                    near=pair?0:.55f*Roll(.63f,.23f)-.46f*Roll(.41f,.092f);
                    depth=.36f*Roll(.56f,.32f);
                    break;
                case Aspect.Storm:
                    // A deep scoop separates the sheltered bank of wind.
                    far=.82f*Roll(crest+.26f,.23f)-.88f*Roll(crest-.04f,.21f);
                    near=upright?-.44f*Roll(.56f,.29f):0;
                    break;
                case Aspect.Moon:
                    // The two margins bow into a deep concavity.
                    far=pair?.6f*Roll(.22f,.18f)-1.12f*Roll(.61f,.37f):-.82f*Roll(.64f,.30f);
                    near=pair?0:.67f*Roll(.59f,.37f)-.65f*Roll(.87f,.12f);
                    depth=-.21f;
                    break;
                case Aspect.Sun:
                    // Warm lobes push out from either side of a high vault.
                    far=.78f*Roll(crest-.09f,.26f)+.53f*Roll(crest+.25f,.18f);
                    near=upright?.54f*Roll(axe?.73f:.46f,.34f):0;
                    depth=.31f;
                    break;
            }
            float growth=Lerp(.63f,1,Ease(.2f,.48f,k))*edge;
            Vector3 margin=(bone.Far-bone.Near)*(.5f*growth);
            return new BladeSection(bone.Near-near*margin,bone.Far+far*margin,bone.Depth*(1+growth*depth));
        }

        void BladePlate(CrestBlade shape,int stage,int baseStage,Vector3 seat)
        {
            bool twin=shape is CrestBlade.Left or CrestBlade.Right;
            bool spur=shape==CrestBlade.Spur;
            bool hatchet=shape==CrestBlade.Chamber;
            bool standing=!twin && !spur;
            int side=shape==CrestBlade.Left?-1:twin?1:0;
            var ink=crestArt;
            bool magic=ink.Strength>0;
            bool crowded=Has(Trait.FlowMane)||Has(Trait.Spines);
            float stature=(stage-1)*.25f, adult=Ease(.1f,.6f,stature);
            float myth=Ease(.5f,1,stature);
            float bone=(baseStage-1)*.25f;
            float length=nose*(crowded?.71f:HasSlot(Slot.Back)?.91f:1);
            float high=height*(crowded?1.16f:1);
            float gauge=width*(.75f+.25f*bone);
            float lane=Has(Trait.Feelers)?.128f:HasSlot(Slot.Ears)?.18f:.215f;
            // Seat the prong inside the rear wall, including when a branch
            // leans the entire resonating chamber over the face.
            float chamber=stage switch {1=>.38f,2=>.69f,3=>1.09f,4=>1.36f,_=>1.82f};
            float spurRoot=.42f+.06f*adult;
            // Anatomical units for the new growth. A pair of sails share
            // the same pattern, reflected about the gap over the nose.
            float reach=.275f+.725f*stature;
            var offset=Vector3.right*(side*width*lane);
            var scale=new Vector3((side==0?1:side)*gauge*(Has(Trait.Feelers)?1.27f:1.86f),
                high*2.04f,length*1.92f)*reach;
            Vector3 Local(Vector3 p)=>offset+Vector3.Scale(scale,p);
            float convert=Ease(.03f,.98f,ink.Strength);
            BladeSection CrossSection(CrestBlade part,float t)
            {
                float f=1-t, bell=Sin(PI*t);
                bool upright=part is CrestBlade.Scimitar or CrestBlade.Chamber;
                float h,center,radius,depth;
                float x=0,flare=0;
                // Contact at the foot, followed by one of three different
                // growth histories. Stage three is the anatomical landmark.
                if(part==CrestBlade.Scimitar)
                {
                    // A nasal boss acquires an upright cutting edge, then
                    // the high tip draws back into a long recurved sabre.
                    float rise=stage switch {1=>.37f,2=>.68f,3=>1.16f,4=>1.54f,_=>2.15f};
                    float sweep=stage switch {1=>.035f,2=>.26f,3=>.73f,4=>1.24f,_=>1.81f};
                    h=rise*t;
                    center=sweep*(.05f*t+.95f*t*t)-(.016f+.24f*myth)*Sin(Tau*t)*bell;
                    radius=(.305f+.075f*stature)*Pow(f,.48f+.28f*adult)*
                        (1+(.14f+.65f*adult)*t+myth*(1.31f*bell*bell-.56f*Sin(Tau*t)));
                    depth=gauge*(.105f+.045f*stature)*Pow(f,.45f+.34f*adult);
                }
                else if(part==CrestBlade.Chamber)
                {
                    // The rear wall pinches in above the prong, while the
                    // forehead blooms forward into the broad axe head.
                    h=chamber*t;
                    center=-(.05f+.32f*adult+.23f*myth)*t*t+.11f*bell-.08f*myth*Sin(Tau*t);
                    float crown=Ease(.26f,.81f,t);
                    radius=(.29f+.082f*bone+adult*(.32f*crown-.099f*bell)+
                        myth*(.16f*crown+.114f*Sin(PI*3*t)))*Sqrt(1-Pow(t,3+7*adult));
                    depth=gauge*(.134f+.052f*stature)*Sqrt(1-t*t)*(1+.39f*crown);
                }
                else if(part==CrestBlade.Spur)
                {
                    float reach=stage switch {1=>.27f,2=>.55f,3=>.89f,4=>1.41f,_=>1.94f};
                    h=reach*t;
                    center=(.077f+.086f*bone)*t+myth*(.63f*t*t-.14f*bell);
                    radius=(.098f+.127f*stature)*Pow(f,.71f)*(1+myth*.97f*Sin(PI*2*t)*Sin(PI*2*t));
                    depth=gauge*.107f*Pow(f,.62f);
                }
                else
                {
                    // Two separate crests follow the nasal bones from low
                    // ridges to rounded, thin fans with a scooped rear edge.
                    float run=stage switch {1=>.53f,2=>.81f,3=>1.11f,4=>1.43f,_=>1.85f};
                    float rise=stage switch {1=>.27f,2=>.47f,3=>.72f,4=>.96f,_=>1.34f};
                    h=run*t;
                    float arch=Pow(Max(0,bell),.68f-.27f*adult);
                    float top=rise*arch*(.69f+.63f*t+myth*(.25f*bell-.25f*Sin(3*PI*t)+.22f*Sin(5*PI*t)));
                    float root=-.068f-.115f*arch+myth*.77f*Ease(.46f,1,t);
                    center=root+top*.5f;
                    radius=top*.5f;
                    x=side*width*lane*(.81f+.39f*t+.17f*bone);
                    flare=side*width*(.048f+.16f*adult+.34f*myth)*arch*(.67f+.53f*t);
                    depth=gauge*(.061f+.037f*stature)*arch;
                }
                float foot=upright?Sqrt(Ease(0,.135f,t)):part==CrestBlade.Spur?Sqrt(Ease(0,.092f,t)):1;
                float near=center-radius*foot,far=center+radius*foot;
                float d=depth*foot;
                BladeSection original;
                if(upright)
                {
                    float y=high*(h-.156f);
                    float Z(float z)=>length*(z>0?z:z*(.95f-.14f*myth));
                    original=new BladeSection(new Vector3(0,y,Z(near)),new Vector3(0,y,Z(far)),d);
                }
                else if(part==CrestBlade.Spur)
                    original=new BladeSection(new Vector3(0,high*near,length*h),
                        new Vector3(0,high*far,length*h),d);
                else
                {
                    float z0=length*h-nose*(.24f+.19f*adult);
                    if(Has(Trait.Feelers))flare*=.57f;
                    original=new BladeSection(new Vector3(x,high*near,z0),new Vector3(x+flare,high*far,z0),d);
                }
                if(!magic)return original;
                if(convert<1)original=OpenSeams(original,part,ink.Family,t,ink.Strength);

                // The plate itself contracts to a supporting rib as the
                // new surfaces unfold. Leave a solid foot under the skin.
                Vector3 mid,span;
                float blade=Max(0,bell);
                if(upright)
                {
                    bool axe=part==CrestBlade.Chamber;
                    mid=new Vector3(0,Lerp(-.067f,axe?.42f:.51f,t),axe?-.12f*t*t:.42f*t*t);
                    span=Vector3.forward*((axe?.143f:.087f)*foot*Sqrt(f)*(1+.43f*blade));
                }
                else if(part==CrestBlade.Spur)
                {
                    mid=new Vector3(0,.10f*t*t,.43f*t);
                    span=Vector3.up*(.056f*foot*Sqrt(f));
                }
                else
                {
                    mid=new Vector3(.049f*blade,-.04f+.11f*t*t+.154f*blade,-.19f+.70f*t);
                    span=new Vector3(.05f,.183f,0)*blade;
                }
                return new BladeSection(Vector3.Lerp(original.Near,Local(mid-span),convert),
                    Vector3.Lerp(original.Far,Local(mid+span),convert),d*Lerp(1,.58f,convert));
            }
            if(spur)seat+=CrossSection(CrestBlade.Chamber,spurRoot).At(.17f);

            int first=mesh.Count;
            int root=head,tip=head;
            if(magic)
            {
                int parent=spur?crestRays[0].root:head;
                root=Joint("Crest "+shape+" base",seat+CrossSection(shape,twin?.4f:.11f).At(twin?-1:0),parent);
                tip=Joint("Crest "+shape+" lip",seat+CrossSection(shape,twin?.54f:.59f).At(0),root);
                crestRays.Add((root,tip,side,spur?.51f:twin?.18f*side:0));
            }
            Skin Bind(float u)
            {
                if(!magic)return head;
                int support=spur?crestRays[0].root:head;
                return u<.52f?new Skin(support,root,Ease(.085f,.46f,u)):new Skin(root,tip,Ease(.54f,.93f,u));
            }

            // Raised flutes grow out of the bone. Their axes follow the
            // sweep of the scimitar, the resonating cavity, or the spread
            // of the sails. The material uses the same section coordinates.
            const int rings=92,sides=40;
            var baseTint=Mix(Colors.Ink,Hex(twin?0x142e41:0x492032),.72f);
            var field=Mix(Colors.Accent,Hex(hatchet?0x008e92:twin?0xe52131:0xc01741),.89f);
            var amber=Mix(Hex(0xf09938),Colors.Accent,.18f);
            var edge=Mix(Hex(0xffedb1),Colors.Belly,.19f);
            for(int i=0;i<=rings;i++)
            {
                float t=.5f-.5f*Cos(PI*i/rings);
                var rib=CrossSection(shape,t);
                float arch=Sin(PI*t);
                float sweep=Sin(Tau*t);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=Tau*j/sides,u=Cos(a),v=Sin(a);
                    var p=rib.At(v);
                    float across=.5f+.5f*v;
                    float face=twin?across:t;
                    float axis=twin?(t-.45f)*(.48f+.65f*across)+.065f*v*v:
                        hatchet?.49f*v+.22f*sweep-.15f*arch:
                        spur?.38f*v+.22f*t:.52f*v+.24f*arch-.11f*sweep;
                    float groove=Pow(.5f+.5f*Cos(Tau*axis*(twin?7:4)),3);
                    float vein=1-Ease(.014f,.095f,Abs(axis+.08f));
                    float keel=Ease(.55f,.79f,Abs(v))*(1-Ease(.8f,.96f,Abs(v)));
                    float relief=.26f+.38f*adult+.36f*myth;
                    p.x+=u*rib.Depth*(1+relief*(.42f*vein+.22f*groove+.4f*keel));
                    float band=Ease(.22f,.82f,face+.17f*groove);
                    var color=Mix(baseTint,field,.27f+.73f*band);
                    float gold=hatchet?.23f*band*band:twin?.59f*band*across:.28f*(1-across)*band;
                    color=Mix(color,amber,gold+relief*(.23f*groove+.51f*keel));
                    color=Mix(color,baseTint,.63f*Ease(.79f,.9f,Abs(v)));
                    float rim=Ease(.904f,.99f,Abs(v));
                    float gild=Ease(.79f,.99f,face);
                    color=Mix(color,Mix(amber,edge,gild),rim+myth*(.55f*vein+.23f*gild));
                    if(magic)
                    {
                        float pigment=.16f+.35f*face+.13f*groove+.13f*vein+.16f*keel+.38f*rim;
                        var baseColor=ink.Paint(pigment);
                        if(ink.Family==Aspect.Bloom)
                        {
                            // Keep the supporting stalk green under the
                            // flowers. Only the Briar path grows heartwood.
                            var stalk=Mix(Hex(0x124d37),Hex(0x91c433),pigment);
                            float wood=ink.Path==AspectBranch.Briar?ink.Power:0;
                            baseColor=Mix(stalk,Mix(Hex(0x431b25),Hex(0x8c4220),pigment),wood);
                        }
                        color=Mix(color,baseColor,ink.Grow(face));
                    }
                    float weight=twin?across*Ease(0,.24f,arch)+.32f*Ease(.56f,1,t)*myth:t;
                    mesh.Point(seat+p,color,Bind(weight),Finish.Enamel,u,v,t);
                }
                if(i>0)mesh.Band(start-sides,sides,standing);
                if(i==0 || i==rings)
                    mesh.Pole(start,sides,(standing?Vector3.up:Vector3.forward)*(i==0?-1:1));
            }
            DetailRange(first,Detail.Crown,(float)shape,ink.Family==Aspect.Bloom?CrestCanvas.Stalk:myth);
            if(magic)
            {
                var canvas=new CrestCanvas(this,shape,seat+offset,scale,
                    t=>CrossSection(shape,t),offset,Bind);
                canvas.Grow();
            }
        }
    }
}
