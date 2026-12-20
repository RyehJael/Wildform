using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Every leg has a planted end effector independent of the breathing spine.
        // Its upper attachment follows the same two bones as the local body ring.
        sealed class Limb
        {
            public Vector3 root, knee, hock, ankle, outward;
            public Skin mount;
            public int upper, lower, heel, sole, tip;
            public int first, soleFirst, last;
            public float side, size, radius, footRadius, reach, socketWidth, spacing;
            public float thigh, shin, cannon, toe, heelLength, depth;
            public float soleWidth, soleTop;
            public float flexion;
            public bool posed;
            public bool supporting;
            public float print, shift;
            public Vector2[] roll;
            public bool hind;
        }
        readonly Limb[] limbs=new Limb[2*Catalogue.MaxRank];
        int pairCount;
        float strideLimit;
        public float SupportRadius { get; private set; }
        float LimbScale => (1+.16f*L(Trait.Bulk))*(1-.32f*L(Trait.Sinuous)-.105f*L(Trait.Streamlined)-.082f*L(Trait.Lithe));

        float StanceHeight()
        {
            // Measure from the underside, reserving clearance for large toes even
            // when a short leg has been paired with a max-rank foot.
            float run=Has(Trait.Pillars)?.47f+.406f*LegRank:
                      Has(Trait.Stilts)?.55f+.663f*LegRank:
                      Has(Trait.Striders)?.472f+.77f*LegRank+.765f*L(Trait.Hooves):
                      Has(Trait.Haunches)?.436f+.844f*LegRank+.19f*L(Trait.RaptorFeet):
                      Has(Trait.Crawler)?.238f+.472f*LegRank:
                      Has(Trait.Tentacles)?.112f+.241f*LegRank:
                      .174f+.247f*LegRank;
            if(Has(Branch.LongStride))run+=.161f+.884f*L(Branch.LongStride)+.372f*(1-L(Trait.Hooves));
            if(Has(Branch.StoutStride))run-=.117f+.339f*L(Branch.StoutStride);
            if(Has(Branch.Sprawl))run=.526f-.318f*L(Branch.Sprawl);
            run-=.19f*L(Branch.CatStride);
            if(Has(Trait.Filaments))run=.274f+.13f*LegRank;
            if(Perching)run=.285f-.144f*L(Branch.PerchingFeet);
            return LimbScale*(run+.115f*FootRank);
        }

        void LimbPairs()
        {
            Trait? leg=genes.Equipped(Slot.Legs), shoe=genes.Equipped(Slot.Feet);
            bool column=leg==Trait.Pillars, tall=BirdStance;
            float reachRank=L(Branch.LongStride), stout=L(Branch.StoutStride), sprawl=L(Branch.Sprawl);
            bool soft=leg==Trait.Tentacles, insect=InsectLegs;
            bool fine=leg==Trait.Filaments;
            bool radial=soft || insect;
            pairCount=fine?1+genes[Trait.Filaments]/2:radial?genes[leg.Value]:tall?1:2;
            float scale=LimbScale;
            float footSize=scale*(.115f+.093f*FootRank)*(column?1.24f:soft?.65f:insect?.66f:tall?.9f:1);
            if(fine)footSize*=shoe.HasValue?.77f:.284f;
            if (shoe==Trait.Talons || shoe==Trait.Claws || shoe==Trait.WebFeet) footSize*=radial?.771f:.952f;
            if(shoe==Trait.RaptorFeet) footSize*=1.046f;
            if(shoe==Trait.Hooves) footSize*=.982f;
            if(shoe==Trait.Paws)footSize*=1+.083f*L(Branch.CatStride);
            if(Has(Branch.PerchingFeet))footSize*=.805f-.264f*L(Branch.PerchingFeet);
            if(reachRank>0)footSize*=1-.123f*reachRank;
            float length=shoe==Trait.Talons || shoe==Trait.RaptorFeet?4.25f:shoe==Trait.WebFeet?3.35f:shoe==Trait.Claws?3.31f:2.82f;
            float breadth=shoe==Trait.WebFeet?1.73f:shoe==Trait.Talons || shoe==Trait.Claws || shoe==Trait.RaptorFeet?1.5f:1.23f;
            // The footprint includes the outside fringe and medial thumb.
            // Reserve the more generous stance before solving any leg lengths.
            if(Has(Branch.SnowPaws)) { breadth=1.58f; length=3.09f; }
            if(Has(Branch.GrippingPaws)) { breadth=1.748f; length=3.424f; }
            if(Has(Branch.SplitHooves)) { breadth=1.42f; length=2.96f; }
            if(Has(Branch.Fetlocks)) { breadth=1.46f; length=3.14f; }
            float travel=scale*(tall?.32f:soft?.113f:insect?.169f:column?.177f:leg==null?.111f:.258f);
            strideLimit=travel*(.61f+.39f*LegRank);
            float headroom=Has(Trait.Tusks) || Has(Trait.Maw) || Has(Trait.FanEars)?.135f:0;
            bool neck=HasSlot(Slot.Neck), skull=HasSlot(Slot.Head);
            float centerZ=Midpoint+(neck?.22f:skull?.13f:0);
            float span=Max(0,stretch-(neck?.50f:skull?.30f:0));
            float shoulderLimit=neck?.015f:skull?-.105f:-.424f;
            float front=neck?.04f:skull?-.105f:-.409f+headroom+.12f*L(Trait.Upright);
            float back=rump+(HasSlot(Slot.Tail)?.086f:.151f);
            // Reserve root spacing on squat bodies. The mid-limbs spread
            // along the belly arc even when a wide head takes up shoulder room.
            float reserve=radial?Max(.657f,(pairCount-1)*.255f):leg==Trait.Haunches?.934f:.734f;
            float shortage=Max(0,reserve-(back-front));
            front=Max(shoulderLimit,front-shortage*.36f);
            back=Max(back,front+reserve);
            if(fine)
            {
                front=Max(front,.087f);
                back=Min(back,front+.643f+.188f*LegRank);
            }
            float spacing=(back-front)/Max(1,pairCount-1);
            bool skirt=HasSlot(Slot.Sides) || Has(Trait.FanEars);
            bool lowRuff=Has(Trait.Mane) && (!neck || Has(Trait.FlushNeck) || headY-lift<.34f);
            for(int i=0;i<2*pairCount;i++)
            {
                int side=i%2==0?-1:1;
                int row=i/2;
                float f=pairCount==1?.5f:row/(float)(pairCount-1);
                float z=pairCount==1?centerZ:Lerp(front,back,f);
                bool walking=!radial && !tall && leg.HasValue;
                if(walking && neck && spacing>1.19f)
                    z=f<.5f?front+.21f:back-.046f;
                if(walking && lowRuff && f<.5f)
                    z+=Min(.226f*L(Trait.Mane),Max(0,back-z-.859f));
                float angle=soft?-.935f:insect?(skirt?-1.012f:-.727f):tall?-1.137f:-.927f;
                Vector3 center=Reshape(new Vector3(0,AxisY(z),z));
                Vector3 flank=Surface(z,angle);
                flank.x*=side;
                flank=Reshape(flank);
                float localWidth=Reshape(Surface(z,0)).x-center.x;
                float halfHeight=Max(.12f,center.y-Reshape(Surface(z,-PI*.5f)).y);
                // Taper into small cross sections before modelling a thigh. This
                // keeps a narrow pelvis from inheriting a full-size shoulder.
                float tissue=scale*(.83f+.21f*LegRank)*Lerp(.64f,1,InverseLerp(.24f,.72f,localWidth/scale));
                float thick=tissue*(column?.271f:soft?.112f:insect?.083f:tall?.109f:leg==null?.15f:leg==Trait.Haunches?.186f:.137f);
                if(fine)thick*=.365f;
                if(Perching)thick*=.641f-.216f*L(Branch.PerchingFeet);
                thick*=1-.103f*reachRank+stout*(f>.5f?.149f:-.162f);
                // The soft arms also sweep sideways during weight transfer.
                // Leave extra room for that motion at crowded sockets.
                if(radial) thick=Min(thick,spacing*(soft?.323f:.351f));
                float width=Max((tall?.37f:.555f)*localWidth,Max(footSize*breadth+.063f,thick*1.42f));
                float depth=Max(.879f+.24f*scale+span,footSize*length+.458f*scale);
                float contactZ=centerZ+depth*(f-.5f);
                float heading=side*(tall?8:5);
                if(tall) contactZ-=.062f;
                if(Perching)
                {
                    width=Max(localWidth*.245f,footSize*1.693f+.027f);
                    heading=side*13;
                }
                Vector3 start=Vector3.Lerp(flank,center,insect?.132f:soft?.188f:.424f);
                if(!soft && !insect)
                {
                    start.x=center.x+side*(tall?.305f:.472f)*localWidth;
                    start.y=flank.y+halfHeight*(column?.46f:.414f);
                    if(walking)
                    {
                        float h=halfHeight;
                        start.x=center.x+side*(column?.51f:f>.5f?.591f:.601f)*localWidth;
                        float elevation=f>.5f?.616f:.514f;
                        elevation+=reachRank*(f>.5f?-.124f:.145f)+stout*(f>.5f?.061f:-.31f);
                        // Keep the upper leg below the lateral wing/fin girdle.
                        // Posterior fins share space with the pelvic pair.
                        bool fin=Has(Trait.MantleFins);
                        if(skirt && (f<.5f||fin||spacing<1.36f)) elevation=fin?.039f:Has(Trait.BatWings)||Has(Trait.Wings)?.236f:.022f;
                        if(genes.CanFly)
                            elevation=Min(elevation,f<.5f?.091f:.26f);
                        if(lowRuff && f<.5f) elevation=Min(elevation,-.346f);
                        if(HasSlot(Slot.Sides) && (Has(Trait.Plates)||Has(Trait.DorsalFin)||Has(Trait.Shell)))
                            elevation=Min(elevation,-.164f);
                        start.y=center.y+h*elevation;
                        width=Max((column?.56f:.614f)*localWidth,Max(footSize*breadth+.047f,thick*1.29f));
                        float baseZ=f>.5f?z+.118f:z-.075f;
                        contactZ=Lerp(contactZ,baseZ,Ease(.61f,1.49f,spacing));
                        if(f>.5f && leg==Trait.Haunches)contactZ+=.123f;
                        // A relaxed, slightly staggered four-point stance.
                        contactZ+=side*(f>.5f?-.096f:.06f)*Ease(1,1.65f,spacing);
                        if(stout>0)
                        {
                            heading=side*(5+stout*10);
                            contactZ+=stout*scale*(f>.5f?.046f:-.096f);
                        }
                        if(sprawl>0)
                        {
                            // The elbow passes outside the ribcage, with the
                            // hand planted diagonally in front of it.
                            start.x=center.x+side*.76f*localWidth;
                            start.y=center.y-h*(.184f+.24f*sprawl);
                            width=Max(width,localWidth+scale*(.221f+.346f*sprawl));
                            heading=side*(17+sprawl*(f>.5f?29:17));
                            contactZ+=scale*(f>.5f?.049f:-.114f);
                        }
                    }
                }
                if(radial)
                {
                    // The first pair supports the center. Extra pairs fan out
                    // from there, using more of the flank as the body lengthens.
                    float longBody=Ease(.08f,1.95f,span/scale);
                    float fan=(soft?.493f+.628f*LegRank:.384f+.618f*LegRank)*(1-.34f*longBody);
                    float spread=(2*f-1)*fan;
                    float reach=(soft?.492f+.49f*LegRank:.377f+.478f*LegRank)*scale;
                    float radius=reach+(soft?.86f:.791f)*scale;
                    width=Max(breadth*footSize+.12f,localWidth+reach-radius*(1-Cos(spread)));
                    contactZ=centerZ+span*(f-.5f)+radius*Sin(spread);
                    heading=side*(90+spread*Rad2Deg);
                }
                if(fine)
                {
                    float direction=2*f-1;
                    width=Max(footSize*breadth+.163f,localWidth+scale*(.33f+.363f*LegRank-.114f*Abs(direction)));
                    contactZ=z+direction*(.382f+.164f*LegRank);
                    heading=side*(86+direction*48);
                }
                var l=limbs[i]=new Limb {
                    root=start, side=side, hind=f>.5f, mount=Backbone(z), size=footSize, radius=thick,
                    socketWidth=Abs(start.x-center.x), spacing=walking && row>0?z-limbs[i-2].root.z:spacing,
                    ankle=new Vector3(center.x+side*width,.87f*footSize,contactZ),
                    outward=Quaternion.Euler(0,-heading,0)*Vector3.back
                };
                if(radial && row>0)
                {
                    // Asynchronous feet must still clear each other at the
                    // extremes of a stride, even on a short body with wide toes.
                    float gap=Vector3.Distance(l.ankle,limbs[i-2].ankle)-2*breadth*footSize;
                    strideLimit=Min(strideLimit,Max(.04f*scale,.412f*(gap-.075f*scale)));
                }
                int first=mesh.Count;
                if(fine) ThreadLeg(l,i);
                else if(insect) CarapaceLimb(l,i);
                else if(soft) Tendril(l,i,shoe.HasValue);
                else WalkingLeg(l,i,leg);
                l.soleFirst=mesh.Count;
                if(fine && !shoe.HasValue) ThreadToe(l);
                else if(!soft || shoe.HasValue)
                    Foot(l.ankle,footSize,l.sole,Quaternion.Euler(0,-heading,0),
                        shoe==Trait.RaptorFeet ? (l.hind?Trait.Paws:Trait.Talons) : shoe,leg,l.footRadius,side);
                if(shoe.HasValue && genes.AspectRank(shoe.Value)>0)
                    AspectFoot(l,shoe.Value,Quaternion.Euler(0,-heading,0));
                if(!radial)MeasureSole(l,l.soleFirst);
                l.thigh=(l.knee-l.root).magnitude;
                l.shin=(l.hock-l.knee).magnitude;
                l.cannon=(l.ankle-l.hock).magnitude;
                l.first=first;
                l.last=mesh.Count;
                Bud(leg??shoe??Trait.Paws,first,start);
                float spreadRadius=new Vector2(l.ankle.x,l.ankle.z-Midpoint).magnitude;
                float contactRange=radial?2.74f:Has(Branch.GrippingPaws)?2.51f:Has(Branch.SnowPaws)?2.17f:1.76f;
                SupportRadius=Max(SupportRadius,spreadRadius+footSize*contactRange+strideLimit);
            }
            if(pairCount==2 && !radial)
                strideLimit=Min(strideLimit,Max(.054f,(limbs[2].ankle.z-limbs[0].ankle.z-footSize*length-.04f)*.41f));
            MeasureStride(leg,radial);
        }

        // Match pairs in anatomical order. Preserve both end pairs when a new
        // row sprouts in the middle, with the same correspondence on each side.
        bool GrowPairs(Creature previous,Vector3[] delta)
        {
            int oldCount=previous.pairCount;
            if(oldCount==pairCount)return GrowLimbDetails(previous,delta);
            if(!(Has(Trait.Tentacles) || Has(Trait.Crawler))) return false;
            if(oldCount>0 && (previous.genes.Equipped(Slot.Legs)!=genes.Equipped(Slot.Legs) ||
                previous.genes.Equipped(Slot.Feet)!=genes.Equipped(Slot.Feet))) return false;

            int MapRow(int row,int count,int target)
                => RoundToInt((count==1?.5f:row/(float)(count-1))*(target-1));
            var vertices=oldCount>0?previous.model.vertices:null;
            for(int row=0;row<pairCount;row++)
            {
                int oldRow=oldCount>0?MapRow(row,pairCount,oldCount):-1;
                bool existing=oldRow>=0 && (oldCount>=pairCount || MapRow(oldRow,oldCount,pairCount)==row);
                for(int side=0;side<2;side++)
                {
                    var limb=limbs[2*row+side];
                    var old=existing?previous.limbs[2*oldRow+side]:null;
                    // Reducing a specialized limb also removes its plates,
                    // cups or blade. The sole still has its original topology.
                    bool match=old!=null && old.last-old.soleFirst==limb.last-limb.soleFirst;
                    var socket=limb.root+Vector3.up*(previous.floor-floor);
                    for(int i=limb.first;i<limb.last;i++)
                    {
                        var p=mesh.Position(i);
                        // Prior bind coordinates already contain the old floor
                        // height. New pairs unfold from the old belly instead.
                        var start=Vector3.Lerp(socket,p,.022f);
                        if(match && i>=limb.soleFirst)start=vertices[old.soleFirst+i-limb.soleFirst];
                        else if(match && i-limb.first<old.soleFirst-old.first)start=vertices[old.first+i-limb.first];
                        if(oldCount==0) start.y=p.y*socket.y/Max(.01f,limb.root.y);
                        delta[i]=start-p;
                    }
                }
            }
            return true;
        }

        void Articulate(Limb l,int i)
        {
            // Independent links avoid inheriting nonuniform spine scale at the toes.
            legs[i]=l.upper=Joint("Shoulder "+i,l.root);
            l.lower=Joint("Knee "+i,l.knee);
            l.heel=Joint("Hock "+i,l.hock);
            feet[i]=l.sole=Joint("Sole "+i,l.ankle);
            l.reach=Vector3.Distance(l.root,l.ankle);
        }

        static Skin LinkSkin(Limb l,float t)
        {
            if(t<.18f) return new Skin(l.mount.T<.5f?l.mount.A:l.mount.B,l.upper,Ease(.015f,.18f,t));
            if(t<.52f) return new Skin(l.upper,l.lower,Ease(.235f,.45f,t));
            if(t<.815f) return new Skin(l.lower,l.heel,Ease(.55f,.783f,t));
            return new Skin(l.heel,l.sole,Ease(.815f,.994f,t));
        }

        // Cubic through the four joint centers. Horizontal rings keep the inside
        // of thick folded hocks from turning inside out on very short legs.
        static Vector3 Contour(Limb l,float t)
        {
            int i=Min(2,(int)(t*3));
            Vector3 p=i==0?l.root:i==1?l.knee:l.hock;
            Vector3 q=i==0?l.knee:i==1?l.hock:l.ankle;
            Vector3 a=i==0?l.root:i==1?l.root:l.knee;
            Vector3 b=i==0?l.hock:l.ankle;
            return Curve(p,p+(q-a)/6,q-(b-p)/6,q,t*3-i);
        }

        void WalkingLeg(Limb l,int index,Trait? leg)
        {
            if(Has(Branch.Sprawl))
            {
                SprawlingLeg(l,index);
                return;
            }
            bool tall=BirdStance;
            if(leg.HasValue && !tall)
            {
                SculptWalkingLimb(l,index,leg==Trait.Pillars,leg==Trait.Haunches);
                return;
            }
            // Two long avian shanks or the short supports of a feet-only build.
            float sign=l.hind || tall?1:-1;
            float height=l.root.y-l.ankle.y;
            float flex=Min(height,.995f*LimbScale)*(Perching?.327f:tall?.232f:.053f);
            float splay=Min(height*.067f,l.radius)*.64f;
            l.knee=Vector3.Lerp(l.root,l.ankle,tall?.293f:.355f)+new Vector3(l.side*splay,0,-flex*sign*.77f);
            l.hock=Vector3.Lerp(l.root,l.ankle,tall?.568f:.67f)+new Vector3(l.side*splay*.52f,0,sign*flex*.804f);
            Articulate(l,index);
            float shank=l.radius*(tall?.553f:.921f);
            float thigh=Min(l.radius*(tall?1.985f:1.54f),(l.hind?.308f:.275f)+.076f*stretch);
            l.depth=thigh;
            l.footRadius=Clamp(shank*1.05f,l.size*.225f,l.size*.807f);
            Vector2 Profile(float t)
            {
                float calf=Lerp(thigh,shank,Ease(tall?.135f:.25f,tall?.455f:.671f,t));
                float hock=Exp(-Pow((t-.66f)/.076f,2));
                calf+=shank*(tall?.44f:.19f)*hock;
                calf=Lerp(calf,l.footRadius,Ease(.765f,.964f,t));
                calf*=Sqrt(Ease(0,.234f,t));
                return new Vector2(calf,calf*(1+.046f*(1-Ease(.32f,.66f,t))));
            }
            Color finish=Perching?Mix(Colors.Ink,Gold,.207f):tall?Mix(Gold,Colors.Ink,.25f):Mix(Colors.Base,Colors.Ink,.27f);
            int first=mesh.Count;
            const int rings=44, sides=24;
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                Vector3 p=Contour(l,t);
                Vector2 r=Profile(t);
                float band=tall && t>.65f?Pow(.5f+.5f*Cos(2*PI*(t-.707f)/.058f),4):0;
                r*=1+.09f*band;
                Color color=Mix(Mix(Colors.Base,finish,Ease(tall?.31f:.47f,.74f,t)),Gold,.48f*band);
                var skin=LinkSkin(l,t);
                int from=mesh.Count;
                for(int k=0;k<sides;k++)
                {
                    float a=k*PI*2/sides;
                    var v=p+new Vector3(Cos(a)*Max(.0002f,r.x),0,Sin(a)*Max(.0002f,r.y));
                    mesh.Point(v,color,skin,Finish.Leg,Cos(a),Sin(a),t);
                }
                if(j>0)mesh.Band(from-sides,sides);
                else mesh.Pole(from,sides,Vector3.up);
            }
            BlendLimb(first,first+(rings/2)*sides,l.radius*1.07f);
            if(tall && leg.HasValue)WalkingAspect(l,leg.Value,first,sides,rings);
        }

        void SprawlingLeg(Limb l,int index)
        {
            float rank=L(Branch.Sprawl);
            float scale=LimbScale;
            float bend=Min((.181f+.184f*rank)*scale,l.spacing*.197f);
            float outward=l.side*scale*(.139f+.129f*rank);
            l.knee=Vector3.Lerp(l.root,l.ankle,.429f)+
                new Vector3(outward,.067f*scale,l.hind?-bend:bend);
            l.hock=Vector3.Lerp(l.root,l.ankle,.781f)+
                new Vector3(outward*.674f,.028f*scale,l.hind?.543f*bend:-.438f*bend);
            Articulate(l,index);
            float muscle=Min(l.radius*(l.hind?1.493f:1.239f),l.spacing*.214f);
            l.depth=muscle;
            l.footRadius=Min(l.radius*.674f,l.size*.698f);
            Vector3 Path(float t)=>Contour(l,t);
            Vector2 Profile(float t)
            {
                float bulk=1+.209f*Sin(PI*Ease(.011f,.366f,t))+.127f*Sin(PI*Ease(.316f,.651f,t));
                float radius=Lerp(muscle*bulk,l.footRadius,Ease(.294f,.94f,t));
                radius=Min(radius,.803f*Path(t).y)*Sqrt(Ease(0,.133f,t));
                return new Vector2(radius,radius*.851f);
            }
            int first=mesh.Count;
            mesh.Tube(Path,Profile,t=>Mix(Colors.Base,Colors.Ink,.239f*Ease(.31f,1,t)),
                t=>LinkSkin(l,t),Finish.Leg,44,20,Vector3.forward);
            BlendLimb(first,first+10*20,muscle*.821f);
            WalkingAspect(l,Trait.Haunches,first,20,44);
        }

        // Scapula and hip are buried high in the body. The triceps descend
        // behind the foreleg, opposite the forward sweep of the quadriceps.
        // One loft runs past the knee, hock, cannon and fetlock to the heel.
        void SculptWalkingLimb(Limb l,int index,bool column,bool spring)
        {
            bool hind=l.hind, hoof=Has(Trait.Hooves);
            float reachRank=L(Branch.LongStride), stout=L(Branch.StoutStride);
            float cat=L(Branch.CatStride);
            bool raptor=Has(Trait.RaptorFeet) && !hind;
            float height=l.root.y-l.ankle.y;
            float room=Ease(.64f,1.77f,rump);
            float flex=Min(height*.226f,LimbScale*.52f)*(.47f+.53f*room);
            flex=Min(flex,l.spacing*(spring?.231f:.271f));
            if(column) flex*=.21f+.427f*stout;
            flex*=1-.21f*reachRank;
            flex*=1-cat*(hind?.266f:.592f);
            float splay=l.side*Min(.091f,l.radius*.52f);
            l.knee=Vector3.Lerp(l.root,l.ankle,(hind?.459f:.432f)-.063f*reachRank)
                +new Vector3(splay,0,flex*(hind?(spring?-.949f:hoof?-.649f:-.798f):hoof?.212f:.37f));
            l.hock=Vector3.Lerp(l.root,l.ankle,(hind?.713f:.717f)-.041f*reachRank)
                +new Vector3(.39f*splay,0,flex*(hind?(spring?.67f:hoof?.387f:.449f):hoof?-.106f:-.147f));
            Articulate(l,index);
            float bone=l.radius*(column?.995f:hoof?.648f:raptor?.577f:spring?.772f:.748f);
            bone*=1-.142f*reachRank-.066f*stout;
            bone*=1+cat*(hind?.067f:.235f);
            float muscle=Min(l.radius*(column?1.263f:hind?2.351f:1.897f),(.221f+.186f*room)*LimbScale);
            muscle=Min(muscle,l.socketWidth*.861f);
            float deep=Min(muscle*(hind?1.486f:1.263f),(.251f+.296f*room)*LimbScale);
            deep=Min(deep,l.spacing*(hind?.339f:.301f));
            l.depth=deep;
            l.footRadius=Clamp(bone*(hoof?1.089f:column?.984f:1.026f),l.size*.28f,l.size*(column?1.005f:.835f));
            Color distal=raptor?Mix(Gold,Colors.Ink,.27f):
                Mix(Colors.Base,Colors.Ink,column?.08f:Has(Trait.Fur)?.72f:hoof?.114f:.29f);
            if(!raptor)distal=Mix(distal,Mix(Colors.Base,Colors.Belly,.107f),cat);
            const int rings=61,sides=32;
            int first=mesh.Count;
            bool dock=hind && HasSlot(Slot.Tail);
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                float bulge=Exp(-Pow((t-.246f)/.126f,2));
                float calf=Exp(-Pow((t-.479f)/.105f,2));
                float hock=Exp(-Pow((t-.666f)/.054f,2));
                float fetlock=Exp(-Pow((t-.893f)/.046f,2));
                float taper=Ease((hind?.205f:.197f)-.066f*reachRank,(hind?.654f:.584f)-.094f*reachRank,t);
                float distalTendon=Exp(-Pow((t-.791f)/.113f,2));
                float flare=Sqrt(Ease(0,.247f,t));
                float tendon=(hoof?.291f:.131f)*fetlock+(hind?.247f:.159f)*hock;
                tendon+=reachRank*(.225f*hock+.071f*fetlock);
                if(column) tendon=.06f*hock+.048f*calf+.009f*Sin(77*t);
                float x=Lerp(muscle,bone,taper)+bone*tendon;
                float z=Lerp(deep,bone*1.097f,taper)+bone*(tendon+(column?.031f:.321f)*calf+(column?.012f:.103f)*hock);
                x=Lerp(x,l.footRadius,Ease(.886f,.994f,t))*flare;
                z=Lerp(z,l.footRadius,Ease(.886f,.994f,t))*flare;
                Vector3 center=Contour(l,t);
                center.z+=(hind?.11f:-.079f)*bulge*room+.023f*fetlock;
                if(hoof)center.z+=.051f*distalTendon;
                if(hind) center.z+=.012f*hock;
                var skin=LinkSkin(l,t);
                var coat=Mix(Colors.Base,distal,Ease(raptor?.357f:.46f,.69f,t));
                if(raptor)coat=Mix(coat,Gold,.313f*Pow(Max(0,Sin(106*t)),2)*Ease(.47f,.64f,t));
                int from=mesh.Count;
                for(int k=0;k<sides;k++)
                {
                    float a=k*2*PI/sides;
                    float c=Cos(a),d=Sin(a);
                    float bundle=1+(.063f*bulge+.053f*calf)*Cos(3*a+.45f+1.7f*t)*l.side;
                    bundle+=.041f*distalTendon*Cos(4*a);
                    // Shallow cleft behind the deltoid, paired muscle bellies
                    // around the femur and a raised flexor tendon at the hock.
                    float groove=Exp(-Pow((d-(hind?.42f:-.29f)+.7f*(t-.32f))/.156f,2));
                    bundle-=.058f*groove*(bulge+calf);
                    var v=center+new Vector3(c*Max(.0003f,x)*bundle,0,d*Max(.0003f,z));
                    // The upper rear contour is continuous with the pelvis.
                    // Keep it there as the thigh sweeps behind the tail dock.
                    float rumpWeight=dock?.178f*Ease(-.08f,.692f,d):0;
                    // The fold facing the abdomen follows the body farther
                    // down than the freely moving outside of the muscle.
                    float flankWeight=.138f*Ease(.11f,.82f,hind?-d:d);
                    float hold=Max(rumpWeight,flankWeight)*Ease(0,.18f,t)*(1-Ease(.249f,.452f,t));
                    mesh.Point(v,coat,hold>0?LinkSkin(l,t-hold):skin,Finish.Leg,c,d,t);
                }
                if(j>0) mesh.Band(from-sides,sides);
                else mesh.Pole(from,sides,Vector3.up);
            }
            BlendLimb(first,first+27*sides,muscle*.832f);
            WalkingAspect(l,column?Trait.Pillars:spring?Trait.Haunches:Trait.Striders,first,sides,rings);
        }

        // Approximate the closest point on the fitted belly and blend normals
        // across the shoulder. This only affects the proximal part of each limb.
        void BlendLimb(int from,int end,float falloff)
        {
            for(int i=from;i<end;i++)
            {
                var p=mesh.Position(i);
                var q=Shaped?LimbPigment(p):p;
                float z=q.z;
                if(z<-nose+.01f || z>rear-.01f) continue;
                float angle=Atan2((q.y-AxisY(z))/Max(.05f,AxisY(z)-floor),q.x/RadX(z));
                var at=Reshape(Surface(z,angle));
                var normal=Vector3.Cross(Reshape(Surface(z,angle+.01f))-at,Reshape(Surface(z+.01f,angle))-at).normalized;
                float gap=Vector3.Dot(p-at,normal);
                if(gap<falloff)mesh.BlendNormal(i,normal,.965f*(1-Ease(0,falloff,gap)));
            }
        }
    }
}
