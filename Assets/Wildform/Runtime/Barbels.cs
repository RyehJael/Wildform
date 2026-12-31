using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Each whisker owns a chain. The follicle is pinned to the fitted
        // jaw, while the two rows pick up different currents past the face.
        struct BarbelRig
        {
            public int[] joints;
            public int side;
            public float phase,room;
            public bool chin;
        }
        BarbelRig[] barbelRigs;
        SurfaceArt barbelArt;

        void BuildBarbels()
        {
            const Trait part=Trait.Barbels;
            barbelArt=new SurfaceArt(genes,part);
            int pairs=genes[Modifier.BarbelPairs];
            barbelRigs=new BarbelRig[2*pairs];
            // First a long cheek pair and a shorter chin pair. New growth
            // fills out the cheek fan before adding another chin filament.
            int chinCount=(pairs+1)/3;
            int cheekCount=pairs-chinCount;
            for(int i=0;i<pairs;i++)
            {
                bool chin=i%3==1;
                int index=chin?i/3:i-(i+1)/3;
                int count=chin?chinCount:cheekCount;
                float lane=count<=1?.41f:index/(count-1f);
                for(int s=-1;s<=1;s+=2)
                    GrowBarbel(i*2+(s>0?1:0),s,chin,lane,index);
            }
        }

        void GrowBarbel(int slot,int side,bool chin,float lane,int index)
        {
            const Trait part=Trait.Barbels;
            var art=barbelArt;
            float rank=L(part),mature=Ease(.2f,1,rank);
            float spread=genes[Modifier.BarbelSpread]/16f;
            float curl=genes[Modifier.BarbelCurl]/16f;
            float length=genes.Scale(Modifier.BarbelLength);
            bool swimForm=genes.Swims;
            // Leave the centre of the chin free when a beak, trunk or
            // oral arms already occupy it. Wide pinnae lower the route
            // of the cheek row, underneath their lowest moving rib.
            float dew=art.Family==Aspect.Bloom && art.Path==AspectBranch.None?art.Strength:0;
            float fanRoom=Max(L(Trait.FrilledEars),L(Trait.FanEars));
            bool occupied=genes.AtSocket(Slot.Mouth) is Trait mouth && mouth!=Trait.Snout;
            float station=chin?(occupied?Lerp(.787f,.703f,lane):Lerp(.955f,.845f,lane)):
                Lerp(.553f,.654f,lane)+.04f*fanRoom;
            float angle=chin?(occupied?Lerp(-1.09f,-.93f,lane):Lerp(-1.31f,-.93f,lane)):
                Lerp(-.239f,-.525f,lane)-.18f*fanRoom;
            // A tusk emerges beside the lips. Seat the rows behind its
            // enamel collar so even a curled tusk leaves the tips free.
            bool ivoryGuard=Has(Trait.Tusks);
            if(ivoryGuard)
            {
                station=chin?Lerp(.523f,.41f,lane):Lerp(.377f,.49f,lane);
                angle=chin?Lerp(-1.23f,-.907f,lane):Lerp(-.288f,-.531f,lane)-.14f*fanRoom;
            }
            // A flared lip occupies the front of the cheeks and chin.
            // Root these filaments a little farther back along the jaw.
            float hood=OrchidLip && !ivoryGuard?new SurfaceArt(genes,Trait.Beak).Power:0;
            station-=hood*(chin?.25f:.17f);
            if(dew>0 && !ivoryGuard)
            {
                angle=Lerp(angle,chin?-1.26f:-.67f-.23f*lane,dew);
                station=Lerp(station,chin?.59f:.633f-.09f*lane,dew);
            }
            Vector3 Seat(float u,float a)
            {
                var p=Surface(-u*nose,side==1?a:PI-a);
                return Shaped?Reshape(p):p;
            }
            var socket=Seat(station,angle);
            var cheek=Seat(.55f,0);
            var outward=Vector3.right*side;
            float size=Clamp(Sqrt(Abs(cheek.x-pivots[head].x)),.65f,1.53f);
            float seed=index*1.91f+(chin?2.54f:0);
            float depth=Max(.01f,socket.y-.16f);
            float flow=(.38f+1.83f*rank)*size*length;
            flow*=chin?.49f+.27f*lane:.92f+.17f*Sin(PI*lane)+.15f*lane;
            float radius=(chin?.022f:.047f)*size*(.59f+.41f*rank)*Pow(length,.32f);
            float room=Clamp01(depth/(flow*.61f));
            // On a low animal direct the lower row along the ground. In
            // water the large upper fan streams past the gills and the fine
            // lower row hangs from the lip, with room to drift between rows.
            float rake=swimForm?(chin?-.21f+.33f*lane:.98f):-.31f+.43f*lane;
            if(occupied && chin)rake=swimForm?.26f:-.08f;
            if(ivoryGuard)rake=Max(.105f,rake);
            float fan=swimForm?(chin?.27f+.37f*lane:.41f+.23f*lane):.92f;
            fan=Max(.17f,fan+.44f*spread)+.24f*(1-room);
            float drop=chin?.91f-.12f*lane:.136f+(.31f+.22f*mature)*lane;
            var direction=(outward*fan+Vector3.forward*rake+Vector3.down*drop*room).normalized;
            var vertical=Vector3.ProjectOnPlane(Vector3.up,direction).normalized;
            var across=side*Vector3.Cross(direction,vertical);
            // Bury the base by less than a root diameter. The first section
            // clears the cheek before the shaft yields to the current.
            var normal=(outward*(chin?.39f:1)+Vector3.down*(chin?1:.33f)+Vector3.back*.32f).normalized;
            var start=socket-normal*(radius*.73f);
            var outTurn=normal*(chin?.108f:.133f)*Min(flow,size*1.65f);
            float tipCurl=.039f*Sin(seed+.49f)+.21f*curl;
            float flower=art.Path==AspectBranch.Orchard?Ease(0,1,art.Power):0;
            float pendent=size*length*(.45f+.89f*rank)*(chin?.84f+.12f*lane:1+.16f*lane);
            Vector3 Strand(float t)
            {
                float arc=PI*t;
                var p=start+flow*direction*t+outTurn*(1-Pow(1-t,6));
                if(!chin && fanRoom>0 && swimForm)
                {
                    float lower=fanRoom*Min(size,flow)*Ease(.005f,.94f,flow*t/size);
                    p+=lower*(outward*.22f-Vector3.up*room*(.53f-.17f*lane));
                }
                float drift=mature*(.051f*Sin(2*arc+.27f*seed)-.051f*Sin(.27f*seed)*(1-t))+
                    .031f*Sin(arc);
                float lift=drift+tipCurl*t*t*(1.73f*t-.73f);
                float lateral=mature*.052f*Sin(arc*1.54f+seed)*t;
                var sweep=new Vector3(0,lift,lateral);
                if(art.Strength>0)sweep+=BarbelBend(art,t,seed);
                p+=flow*(sweep.x*direction+vertical*sweep.y+across*sweep.z);
                if(flower>0)
                {
                    // Pendulous stamens. The outside filaments sweep clear
                    // of the chin pair and arc back beneath their own weight.
                    float fall=Min(pendent,depth*.81f);
                    float fanOut=(chin?.108f+.25f*lane:.42f+.42f*lane)*(.87f+.47f*spread);
                    float lead=(chin?.72f:.52f)+.08f*Sin(seed);
                    float droop=1.19f*t*t-.19f*t*t*t;
                    float flex=Sin(PI*t)*(.117f+curl*.13f);
                    var filament=start+outward*(pendent*(fanOut*t+flex))+
                        Vector3.back*(pendent*(lead*Lerp(1-Pow(1-t,2.1f),t*t,hood)+.26f*t*t)+.52f*(pendent-fall)*t)+
                        Vector3.down*(fall*droop+.086f*size*Sin(PI*t));
                    p=Vector3.Lerp(p,filament,flower);
                }
                if(dew>0)
                {
                    // A thread of sap drawn out under the chin. The swell
                    // travels down the strand instead of pulling at the jaw.
                    float trail=flow*(chin?.91f:1);
                    float droop=Min(depth*.9f,.91f*trail);
                    float fanOut=(chin?.112f:.235f)+.25f*spread;
                    var thread=start+Vector3.down*droop*(t+.024f*Sin(2*arc))+
                        outward*(trail*t*(fanOut+.07f*Sin(arc+seed)))+
                        Vector3.back*trail*(.42f*t+.34f*Sin(1.38f*arc)*t+.063f*Sin(arc));
                    p=Vector3.Lerp(p,thread,Ease(.08f,.98f,dew));
                }
                // Conservative clearance for ordinary strides, even at full
                // length. Blend the limit so the last segment still curls.
                float floorY=Min(start.y,.109f+.041f*size+radius);
                if(p.y<floorY+.20f)
                    p.y=Lerp(p.y,floorY+.2f*Exp((p.y-floorY-.20f)*5),Ease(.01f,.16f,t));
                return p;
            }

            int first=mesh.Count;
            var joints=new int[7];
            joints[0]=head;
            for(int j=1;j<joints.Length;j++)
                joints[j]=Joint("Barbel "+slot+"."+j,Strand((j-.8f)/(joints.Length-1)),joints[j-1]);
            barbelRigs[slot]=new BarbelRig {joints=joints,side=side,phase=seed,chin=chin,room=room};
            Skin Bind(float t)=>Chain(joints,t);
            float strength=art.Strength,power=art.Power;
            var ivory=Mix(Hex(0xffefd7),Colors.Belly,.13f);
            Color Pigment(float t)
            {
                if(strength==0)return Mix(Mix(Colors.Base,ivory,.61f),ivory,Ease(.01f,.208f,t));
                float value=.15f+.83f*t+.068f*Cos(15*t+seed);
                if(art.Path==AspectBranch.Eclipse)value*=1-.51f*power;
                var pigment=Shade(art.Paint(value),.74f+.26f*art.Grow(t));
                if(dew>0)return Mix(pigment,Mix(Hex(0x948331),Hex(0xafe9f7),Ease(.035f,.47f,t)),dew);
                return Mix(pigment,Mix(Hex(0xb8494a),Hex(0xffca46),Ease(0,.42f,t)),flower);
            }
            Vector2 Radius(float t)
            {
                float r=radius*(.65f+.48f*(1-Ease(.01f,.29f,t))+.23f*rank)*Pow(Max(0,1-t),.712f);
                if(strength==0)return Vector2.one*r;
                var filament=Vector2.one*(size*(.0081f+.008f*Ease(.44f,0,t)+.004f*t*t+.002f*dew));
                return Vector2.Lerp(r*TendrilSection(art,t,seed),filament,Max(flower,.99f*dew));
            }
            mesh.Tube(Strand,Radius,Pigment,Bind,strength>0?Finish.Petal:Finish.Enamel,strength>0?64:32,
                art.Family==Aspect.Frost?6:9,vertical);
            if(strength>0)
            {
                DetailRange(first,TendrilMaterial(art),seed);
                if(dew>0)
                {
                    int startDrop=mesh.Count;
                    int beads=1+RoundToInt((1+4*rank)*dew);
                    for(int j=0;j<beads;j++)
                    {
                        float t=.32f+.67f*(j+1)/beads;
                        float r=size*(.014f+.027f*Pow(.5f+.5f*Cos(2.92f*j+seed),3))*(.51f+.49f*rank);
                        mesh.Oval(Strand(t),new Vector3(r,r*1.58f,r),
                            Hex(0x9be9fa),Bind(t),Finish.Enamel,Quaternion.FromToRotation(Vector3.up,
                                (Strand(t+.003f)-Strand(t-.003f)).normalized),10,7,Hex(0x3b7da3));
                    }
                    DetailRange(startDrop,Detail.Dew,seed);
                }
                else if(flower<1)BarbelEdges(art,Strand,Bind,vertical,across,flow,radius,seed,room,chin);
                if(flower>0)PollenTip(Strand,Bind,size*(chin?.9f:1)*Pow(length,.23f),art.Power,seed);
            }
            RecordBud(part,first,socket);
        }

        // A paired, furrowed anther grows directly out of the last joint.
        // Its two halves open along a seam as the pollen ripens.
        void PollenTip(Func<float,Vector3> strand,Func<float,Skin> bind,float size,float power,float phase)
        {
            int first=mesh.Count;
            var tip=strand(1);
            var axis=(tip-strand(.944f)).normalized;
            var along=Vector3.Cross(axis,Abs(axis.z)<.91f?Vector3.forward:Vector3.right).normalized;
            var cross=Vector3.Cross(axis,along);
            var baseColor=Hex(0xbe5413);
            var pollen=Hex(0xffcf4c);
            float scale=size*(.36f+.64f*power);
            var skin=bind(1);
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Lobe(float t)=>tip+scale*(axis*(.144f*t-.067f)+
                    along*(s*t*(.018f+.026f*power))+cross*(.03f*Sin(t*PI)));
                mesh.Tube(Lobe,t=>new Vector2(.031f,.041f)*scale*Pow(Clamp01(Sin(PI*t)),.52f),
                    t=>Mix(baseColor,pollen,.23f+.74f*t),t=>skin,Finish.Gold,13,8,along);
                int grains=RoundToInt(17*Ease(.35f,1,power));
                for(int j=0;j<grains;j++)
                {
                    float t=.22f+.61f*(j+.5f)/grains;
                    float a=phase+j*2.4f;
                    var n=along*Cos(a)+cross*Sin(a);
                    mesh.Oval(Lobe(t)+n*(scale*.031f),Vector3.one*(scale*(.009f+.004f*Sin(7*a))),
                        Mix(pollen,Hex(0xffee99),.4f+.38f*Cos(a)),skin,Finish.Gold,Quaternion.identity,5,3);
                }
            }
            DetailRange(first,Detail.Petal,phase);
        }

        // A whisker and an oral arm can both flatten into a ribbon or
        // swell into a row of buds. Keep the actual shaft solid even when
        // its edges carry a translucent current.
        static Detail TendrilMaterial(SurfaceArt art)
        {
            if(art.Power>=.4f)return art.Path switch {
                AspectBranch.Phoenix=>Detail.Plume,AspectBranch.Caldera=>Detail.Coal,
                AspectBranch.Glacier=>Detail.Prism,AspectBranch.Snowfall=>Detail.Snow,
                AspectBranch.Orchard=>Detail.Petal,AspectBranch.Briar=>Detail.Sap,
                AspectBranch.Tempest=>Detail.Nimbus,AspectBranch.Lightning=>Detail.Arc,
                AspectBranch.Aurora=>Detail.Pearl,AspectBranch.Eclipse=>Detail.Umbra,
                AspectBranch.Daybreak=>Detail.Solar,_=>Detail.Night
            };
            return art.Family switch {
                Aspect.Fire=>Detail.Ember,Aspect.Frost=>Detail.Ice,Aspect.Bloom=>Detail.Leaf,
                Aspect.Storm=>Detail.Bolt,Aspect.Moon=>Detail.Pearl,_=>Detail.Gilt
            };
        }

        static Vector2 TendrilSection(SurfaceArt art,float t,float phase)
        {
            float bell=Max(0,Sin(PI*t));
            float lobe=.5f+.5f*Cos(27*t+phase);
            float facet=Abs(2*PingPong(5*t+phase,1)-1);
            float point=Pow(lobe,4);
            Vector2 family=art.Family switch {
                Aspect.Fire=>new(1.34f+.47f*Sin(14*t+phase),.85f+.2f*lobe),
                Aspect.Frost=>new(1.09f+.91f*facet,.74f+.34f*facet),
                Aspect.Bloom=>new(.97f+1.17f*lobe,.64f+.27f*lobe),
                Aspect.Storm=>new(.84f+.69f*point,.71f+.53f*point),
                Aspect.Moon=>new(1.16f+1.07f*bell,.53f+.32f*lobe),
                _=>new(1.34f+.52f*bell,.64f+.22f*facet)
            };
            Vector2 branch=art.Path switch {
                AspectBranch.Phoenix=>new(1.12f+bell+.73f*lobe,.56f),
                AspectBranch.Caldera=>new(1.06f+.63f*facet,.84f+.55f*facet),
                AspectBranch.Glacier=>new(.91f+1.77f*facet,.63f+.39f*facet),
                AspectBranch.Snowfall=>new(.86f+1.03f*point,.72f+.95f*point),
                AspectBranch.Orchard=>new(.87f+1.67f*lobe,.61f+.73f*lobe),
                AspectBranch.Briar=>new(.94f+1.74f*point,.87f+.49f*point),
                AspectBranch.Tempest=>new(.91f+.81f*lobe,.9f+.75f*lobe),
                AspectBranch.Lightning=>new(.62f+.91f*facet,.51f),
                AspectBranch.Aurora=>new(.98f+2.12f*bell,.46f),
                AspectBranch.Eclipse=>new(1.14f+1.01f*Sin(PI*t*t),.68f+.29f*point),
                AspectBranch.Daybreak=>new(1.09f+.88f*facet+.49f*bell,.47f),
                AspectBranch.Starfall=>new(.74f+2.19f*Rounded((t-.88f)/.114f),.65f+.33f*lobe),
                _=>family
            };
            return Vector2.Lerp(Vector2.one,Vector2.Lerp(family,branch,art.At(t)),.41f+.59f*art.Grow(t));
        }

        // Tangent, lift and drift in the transported plane of the whisker.
        // First inflect the tip, then let the new habit reach the follicle.
        static Vector3 BarbelBend(SurfaceArt a,float t,float seed)
        {
            float tail=t*t,arch=Sin(PI*t),wave=8*t+seed;
            float angular=Asin(Sin(17*t+seed));
            var parent=a.Family switch {
                Aspect.Fire=>new Vector3(-.07f*t,.31f*tail+.11f*t*Sin(wave),.06f*t*Cos(wave)),
                Aspect.Frost=>new Vector3(.07f*t,-.276f*tail,.032f*angular*t),
                Aspect.Bloom=>new Vector3(-.18f*tail,.171f*t*Sin(wave),.16f*t*Cos(wave)),
                Aspect.Storm=>new Vector3(.04f*t,.104f*t*angular,.08f*t*Cos(wave)),
                Aspect.Moon=>new Vector3(.21f*t,-.17f*arch+.22f*tail,.1f*t*Cos(5*t+seed)),
                _=>new Vector3(.05f*t,.213f*arch,.094f*tail)
            };
            float wind=12*t+seed;
            var mature=a.Path switch {
                AspectBranch.Phoenix=>new Vector3(.14f*t,.49f*tail-.156f*arch,.11f*t*Sin(wave)),
                AspectBranch.Caldera=>new Vector3(-.21f*tail,-.23f*tail+.08f*t*angular,.07f*arch),
                AspectBranch.Glacier=>new Vector3(.04f*t,-.44f*tail,.054f*arch),
                AspectBranch.Snowfall=>new Vector3(.14f*t,-.155f*tail+.13f*arch,.08f*t*Sin(wave)),
                AspectBranch.Orchard=>new Vector3(-.16f*tail,.156f*arch-.458f*tail,.11f*t*Sin(wave)),
                AspectBranch.Briar=>new Vector3(-.34f*tail,.22f*arch-.17f*t*angular,.12f*t*Cos(wave)),
                AspectBranch.Tempest=>new Vector3(-.07f*t,.179f*t*Sin(wind),.179f*t*Cos(wind)),
                AspectBranch.Lightning=>new Vector3(.28f*t,.176f*t*angular,.16f*t*Asin(Cos(wind))),
                AspectBranch.Aurora=>new Vector3(.39f*t,.234f*Sin(7*t)*t+.08f*arch,.21f*t*Cos(wave)),
                AspectBranch.Eclipse=>new Vector3(-.58f*tail+.177f*t*Sin(8*t),-.177f*t*(1-Cos(8*t)),.12f*t*Cos(wave)),
                AspectBranch.Daybreak=>new Vector3(-.21f*t,.31f*arch+.412f*tail,.217f*t),
                AspectBranch.Starfall=>new Vector3(.57f*t,.26f*arch-.29f*tail,.021f*t*Cos(wind)),
                _=>parent
            };
            return Vector3.Lerp(parent,mature,a.At(t))*(.36f+.64f*a.Grow(t))*(.28f+.72f*Ease(0,.27f,t));
        }

        // All split fibres, calyces and vanes share station weights with
        // their shaft. They keep the same seam even at full extension.
        void BarbelEdges(SurfaceArt a,Func<float,Vector3> strand,Func<float,Skin> bind,
            Vector3 up,Vector3 across,float flow,float radius,float phase,float room,bool chin)
        {
            float k=a.Strength,b=a.Power;
            float span=Min(flow*.26f,radius*11)*(chin?.7f:1);
            up*=.19f+.81f*room;
            void Silk(Detail finish,float width,float flat,Color low,Color high,
                Func<float,Vector3> edge,Func<float,Skin> contact,float seed,int rings=14)
            {
                if(width<.0006f)return;
                int start=mesh.Count;
                mesh.Tube(edge,t=>{
                    float bell=Max(0,Sin(PI*t));
                    float size=finish switch {
                        Detail.Ice or Detail.Prism or Detail.Coal=>Min(.47f+1.1f*t,(1-t)*2.6f),
                        Detail.Sap or Detail.Arc=>1-t,
                        Detail.Leaf or Detail.Petal=>Pow(bell,.68f)*(1.26f-.51f*t),
                        _=>Pow(bell,.69f)
                    };
                    return new Vector2(1,flat)*(width*size);
                },t=>Mix(low,high,t),contact,Finish.Petal,rings,finish==Detail.Ice?5:8,up);
                DetailRange(start,finish,seed);
            }
            // Gather each ribbon back into the same tip, so the highlights
            // follow the sweep of the whole filament as the jaw moves.
            void Wake(Detail mode,float size,float lift,float twist,float turns,float flat=.19f)
            {
                Vector3 Path(float t)
                {
                    float angle=phase+turns*t;
                    float bow=.58f*span*Sin(PI*t);
                    return strand(t)+bow*(up*(lift+twist*Sin(angle))+across*twist*Cos(angle));
                }
                Silk(mode,size*span,flat,a.Body,a.Light,Path,bind,phase,46);
            }
            float remaining=k*(1-b);
            switch(a.Family)
            {
                case Aspect.Fire:
                    Wake(Detail.Flame,.204f*remaining,.43f,.23f,10);
                    Wake(Detail.Halo,.43f*remaining,.12f,0,0,.57f);
                    break;
                case Aspect.Frost:
                    Wake(Detail.Prism,.196f*remaining,-.17f,0,0,.57f);
                    break;
                case Aspect.Bloom:
                    Wake(Detail.Sap,.064f*remaining,.06f,.16f,18,.91f);
                    break;
                case Aspect.Storm:
                    Wake(Detail.Arc,.067f*remaining,0,.401f,15,.86f);
                    Wake(Detail.Discharge,.116f*remaining,0,-.42f,15,.68f);
                    break;
                case Aspect.Moon:
                    Wake(Detail.Veil,.314f*remaining,.14f,.23f,8,.41f);
                    Wake(Detail.AuroraEdge,.082f*remaining,-.27f,-.26f,8);
                    break;
                case Aspect.Sun:
                    Wake(Detail.Solar,.183f*remaining,0,.081f,12);
                    break;
            }
            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                    Wake(Detail.Plume,.284f*b,.34f,.13f,7);
                    Wake(Detail.Halo,.63f*b,.31f,.11f,6,.4f);
                    break;
                case AspectBranch.Glacier:
                    Wake(Detail.Ice,.38f*b,-.04f,0,0,.62f);
                    break;
                case AspectBranch.Snowfall:
                    Wake(Detail.Mist,.48f*b,-.76f,.19f,6,.46f);
                    break;
                case AspectBranch.Tempest:
                    Wake(Detail.Gale,.514f*b,0,.583f,13,.71f);
                    Wake(Detail.Gale,.38f*b,0,-.583f,13,.52f);
                    break;
                case AspectBranch.Lightning:
                    Wake(Detail.Discharge,.29f*b,0,0,0,.92f);
                    break;
                case AspectBranch.Aurora:
                    Wake(Detail.Aurora,.69f*b,.067f,.27f,8,.48f);
                    Wake(Detail.AuroraEdge,.22f*b,-.13f,-.58f,9,.4f);
                    break;
                case AspectBranch.Eclipse:
                    Wake(Detail.Umbra,.31f*b,-.22f,.23f,8,.51f);
                    Wake(Detail.AuroraEdge,.085f*b,.12f,-.38f,8);
                    break;
                case AspectBranch.Starfall:
                    Wake(Detail.Night,.138f*b,-.23f,.102f,9,.52f);
                    Wake(Detail.Corona,.427f*b,-.14f,.11f,11,.53f);
                    break;
            }

            // Growth proceeds from the free end inwards. Axils alternate
            // between either edge so the fronds remain legible in profile.
            int count=(chin?2:3)+genes.AspectRank(Trait.Barbels);
            for(int j=0;j<count;j++)
            {
                float u=.803f-.67f*j/(chin?6:7);
                float sign=(j&1)==0?1:-1;
                float seed=phase+2.394f*j;
                float scale=span*(.62f+.38f*Sin(PI*u));
                float parent=remaining*(.6f+.4f*a.Grow(u));
                float path=a.At(u);
                float lean=.39f*Cos(seed);
                var axis=up*sign+across*lean;
                var origin=strand(u);
                void Shoot(Detail mode,float reach,float depth,float size,float bend,float flat,Color from,Color to)
                {
                    float At(float t)=>Clamp01(u+reach*t);
                    Vector3 Point(float t)=>strand(At(t))+scale*(axis*depth*t+across*bend*Sin(PI*t));
                    Silk(mode,size*scale,flat,from,to,Point,t=>bind(At(t)),seed);
                }
                switch(a.Family)
                {
                    case Aspect.Fire:
                        if(j%2==0)Shoot(Detail.Flame,.29f,.74f*parent,.16f*parent,.24f,.32f,a.Body,a.Light);
                        break;
                    case Aspect.Frost:
                        Shoot(Detail.Ice,.188f,.51f*parent,.12f*parent,0,.62f,a.Body,a.Tip);
                        break;
                    case Aspect.Bloom:
                        float leaf=parent;
                        Shoot(Detail.Leaf,.116f,.83f*leaf,.232f*leaf,.15f,.17f,Hex(0x176342),Hex(0xb8de52));
                        break;
                    case Aspect.Storm:
                        if(j%2==0)Shoot(Detail.Arc,.218f,.682f*parent,.042f*parent,.21f,.87f,a.Body,a.Light);
                        break;
                    case Aspect.Moon:
                        Shoot(Detail.Pearl,.105f,.14f*parent,.123f*parent,.044f,.88f,a.Body,a.Light);
                        break;
                    case Aspect.Sun:
                        Shoot(Detail.Solar,.176f,.57f*parent,.119f*parent,0,.27f,a.Body,a.Tip);
                        break;
                }
                switch(a.Path)
                {
                    case AspectBranch.Phoenix:
                        Shoot(Detail.Plume,.31f,.99f*path,.121f*path,.21f,.22f,a.Body,a.Light);
                        break;
                    case AspectBranch.Caldera:
                        Shoot(Detail.Coal,.115f,.267f*path,.289f*path,.01f,.62f,a.Ink,a.Body);
                        Shoot(Detail.Magma,.147f,-.077f*path,.079f*path,0,.64f,a.Tip,a.Light);
                        break;
                    case AspectBranch.Glacier:
                        Shoot(Detail.Prism,.31f,.454f*path,.173f*path,0,.49f,a.Ink,a.Light);
                        break;
                    case AspectBranch.Snowfall:
                        Shoot(Detail.Snow,.114f,.86f*path,.053f*path,.16f,.42f,a.Tip,a.Light);
                        Shoot(Detail.Snow,.04f,.65f*path,.037f*path,.13f,.42f,a.Tip,a.Light);
                        break;
                    case AspectBranch.Briar:
                        Shoot(Detail.Sap,-.085f,.82f*path,.137f*path,.147f,.71f,a.Ink,a.Tip);
                        break;
                    case AspectBranch.Lightning:
                        if(j%2==0)Shoot(Detail.Arc,.23f,.94f*path,.089f*path,.29f,.76f,a.Body,a.Light);
                        break;
                    case AspectBranch.Daybreak:
                        Shoot(Detail.Solar,.28f,1.19f*path,.071f*path,.04f,.47f,a.Body,a.Light);
                        break;
                    case AspectBranch.Starfall:
                        if(j%2==1)Shoot(Detail.Gilt,.366f,-.364f*path,.048f*path,.062f,.68f,a.Tip,a.Light);
                        break;
                }
            }
        }

        void AnimateBarbels(float dt)
        {
            var art=barbelArt;
            float drive=Max(walk,Max(swim,air));
            foreach(var w in barbelRigs)
            {
                int side=w.side;
                var joints=w.joints;
                float phase=w.phase*.48f+side*.23f;
                float clock=age+phase;
                float sweep=Tau*motion.fin+phase;
                Vector3 previous=default;
                for(int j=1;j<joints.Length;j++)
                {
                    float t=j/(joints.Length-1f);
                    float wash=clock*1.73f-5.39f*t;
                    float curl=clock*.93f-3.7f*t;
                    float rush=clock*4.16f-7.91f*t;
                    float tip=Ease(.38f,1,t);
                    float gust=Pow(.5f+.5f*Sin(rush),6);
                    float grasp=Pow(.5f+.5f*Sin(1.13f*clock-1.67f*t),5);
                    var natural=new Vector3(7*Sin(wash),6*Cos(curl),5*Cos(wash));
                    var element=art.Family switch {
                        Aspect.Fire=>new Vector3(-14*gust,8*Cos(rush),7*Sin(rush)),
                        Aspect.Frost=>new Vector3(1.3f*Sin(curl),2*Sin(wash),2*Cos(curl)),
                        Aspect.Bloom=>new Vector3(-9*Cos(curl),8*Sin(curl),12*grasp),
                        Aspect.Storm=>new Vector3(14*Sin(rush),16*Cos(rush),7*gust),
                        Aspect.Moon=>new Vector3(13*Sin(curl),-9*Cos(wash),6*Sin(curl)),
                        Aspect.Sun=>new Vector3(-5*grasp,6*Sin(wash),9*grasp),
                        _=>natural
                    };
                    var mature=art.Path switch {
                        AspectBranch.Phoenix=>new Vector3(-19*gust,-8*Sin(wash),11*Cos(rush)),
                        AspectBranch.Caldera=>new Vector3(5*grasp,3*Sin(curl),-6*grasp),
                        AspectBranch.Glacier=>new Vector3(.56f*Cos(curl),2*Sin(clock),.49f*Sin(clock)),
                        AspectBranch.Snowfall=>new Vector3(7*Cos(curl),-5*Sin(curl),7*Sin(wash)),
                        AspectBranch.Orchard=>new Vector3(11*grasp,5*Sin(curl),-6*Sin(curl)),
                        AspectBranch.Briar=>new Vector3(-8*gust,17*grasp,-14*grasp),
                        AspectBranch.Tempest=>new Vector3(18*Sin(rush),17*Cos(rush),12*Sin(wash)),
                        AspectBranch.Lightning=>new Vector3(8*gust,-16*gust,12*gust*Sin(13*clock)),
                        AspectBranch.Aurora=>new Vector3(16*Sin(wash),13*Cos(wash),9*Cos(curl)),
                        AspectBranch.Eclipse=>new Vector3(21*tip*grasp,-16*Sin(curl),-18*tip*grasp),
                        AspectBranch.Daybreak=>new Vector3(-14*grasp,12*Cos(clock),13*grasp),
                        AspectBranch.Starfall=>new Vector3(5*Sin(rush),-13*gust,-8*Cos(rush)),
                        _=>element
                    };
                    var turn=Vector3.Lerp(natural,Vector3.Lerp(element,mature,art.Power),art.Strength);
                    turn*=t*(w.chin?1.18f:.93f);
                    turn.y+=drive*(4*Cos(sweep-4*t)-6)*t;
                    turn.x+=drive*t*(4*Sin(sweep-6*t)-(w.chin?13:3));
                    turn.x*=w.room;
                    turn.y*=side;
                    turn.z*=side*w.room;
                    // Accumulate curvature, not angle. Preserve the motion
                    // envelope regardless of how tightly the tip is curled.
                    bones[joints[j]].localRotation=Quaternion.Euler(turn-previous);
                    previous=turn;
                }
            }
        }
    }
}
