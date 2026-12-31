using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // One continuous stock, ending in a second pair of flexible spines.
        // The fork is a single station for the swimming wave. The free margins
        // ride their own joints instead of shearing with the trunk underneath.
        const int ForkLinks=7;
        float forkBeat;
        Vector2 forkSize;

        // When the raised stock straightens, its last few rings move well
        // behind their bind stations. Carry their whole cross sections into
        // the hinge frame so the wave can't shear the throat of the fork.
        void FitForkAnchors()
        {
            float hinge=pivots[foilRays[0]].z;
            for(int ring=1;ring<=TailRings;ring++)
            {
                float t=ring/(float)TailRings;
                if(t<=.57f)continue;
                int first=tailStart+(ring-1)*BodySides;
                float z=.5f*(mesh.Position(first).z+mesh.Position(first+BodySides/2).z);
                var mount=new Vector4(Lerp(z,hinge,Ease(.78f,.925f,t)),0,0,Ease(.57f,.84f,t));
                for(int j=0;j<BodySides;j++)waveVertices[first+j]=mount;
            }
            // A kelp blade can sweep back over several joints. Keep the
            // blade on its own ring as the travelling wave passes beneath it.
            if(kelpSockets!=null)
                foreach(var (first,end,source) in kelpSockets)
                {
                    var mount=waveVertices[source];
                    mount.x=Lerp(mesh.Position(source).z,mount.x,mount.w);
                    mount.w=1;
                    for(int j=first;j<end;j++)waveVertices[j]=mount;
                }
        }

        void BuildForkedTail(float join,int sides)
        {
            float rank=L(Trait.ForkedTail);
            float mature=Ease(.2f,1,rank);
            tailScale=genes.Scale(Modifier.TailLength);
            float reach=.89f+1.94f*rank;
            tailReach=reach*tailScale;
            tailExtension=Max(0,tailReach-reach);
            TailRings=60+RoundToInt(6*tailExtension);
            var art=tailArt;
            float kelp=art.Path==AspectBranch.Orchard?art.Power:0;
            float span=(.47f+1.68f*rank)*Pow(genes.Scale(Modifier.TailSpread),.91f);
            // A very short tail still needs room to open behind the hips.
            float length=tailReach+Min(.77f,.126f*span)+Max(0,rear-join-.365f);
            float liftEnd=(.12f+1.59f*mature)*Pow(tailScale,.69f);
            float rake=ForkSlope(art);
            Vector3 Fit(Vector3 p)=>Shaped?Reshape(p):p;
            Vector3 At(float z)=>Fit(new Vector3(0,AxisY(z),z));
            // Keep the original pigment field through the stock. Cross
            // sections behind the rump scale about their own centre, so
            // invert that fitted frame before the shared skinning pass.
            Vector3 Bind(Vector3 p)
            {
                if(!Shaped)return p;
                var o=new Vector3(0,lift,p.z);
                var center=Fit(o);
                var unit=Fit(o+new Vector3(1,1,0))-center;
                return new Vector3((p.x-center.x)/Max(.01f,unit.x),
                    lift+(p.y-center.y)/Max(.01f,unit.y),p.z);
            }
            var seat=At(join);
            float dip=Min(.18f*length,Max(0,seat.y-.48f)*.55f)*mature;

            Vector3 Stalk(float t)
            {
                // Keep the underside low until the third joint, then turn
                // the narrow part sharply up into the root of the two vanes.
                float bow=Sin(PI*t);
                float z=join+length*t*(1+.445f*mature*(1-t*t));
                var axis=At(z);
                axis.y+=liftEnd*t*t*t*(1+.28f*rake)-dip*bow*bow;
                return axis;
            }
            int firstJoint=pivots.Count;
            tail[0]=hip;
            for(int i=1;i<tail.Length;i++)
                tail[i]=Joint("Tail "+i,Stalk((i-.66f)/tail.Length),tail[i-1]);
            var basePoint=Stalk(.925f);
            int fork=Joint("Fluke hinge",basePoint,tail[^1],true);
            float radius=Clamp(.074f+.101f*rank+.031f*span,.099f,.34f);
            if(kelp>0)radius=Lerp(radius,.021f+.014f*rank+.004f*span,kelp);
            var from=new Vector3[sides];
            var start=new Vector3[sides];
            var radial=new Vector2[sides];
            tailStart=mesh.Count;
            TailStock();
            float lever=Min(.337f,.21f*length);
            for(int j=0;j<sides;j++)
            {
                float a=Tau*j/sides;
                radial[j]=new Vector2(Cos(a),Sin(a));
                var p=from[j]=Fit(mesh.Position(tailStart-sides+j));
                var tangent=(p-Fit(Surface(join-.006f,a)))*(lever/.006f);
                tangent.z=0;
                start[j]=p+Vector3.forward*lever+Vector3.ClampMagnitude(tangent,.38f*(p-seat).magnitude);
            }
            float girth=Clamp(.51f*(from[0]-from[sides/2]).magnitude,radius,1.48f);
            float blend=Clamp(3*lever/length,.16f,.58f);
            Vector2 Size(float t)
            {
                float tap=Lerp(girth,radius,Pow(t,.8f));
                tap*=1+.11f*mature*Sin(PI*t*2);
                // Carry the shape of the lobes through the stock without
                // changing the shared body ring or squeezing the hinge.
                if(art.Strength>0)tap*=Lerp(1,art.Width(t),Ease(0,.32f,t)*Ease(.97f,.79f,t));
                if(kelp>0)tap=Lerp(tap,Lerp(girth,radius,Pow(t,.59f)),kelp);
                tap*=1-.92f*Ease(.96f,1,t);
                return new Vector2(1,.93f)*tap;
            }
            var edge=new TailSection(Stalk,Size(blend),blend);
            var next=new TailSection(Stalk,Size(blend+.004f),blend+.004f);
            for(int i=1;i<=TailRings;i++)
            {
                float t=i/(float)TailRings;
                var section=new TailSection(Stalk,Size(t),t);
                int ring=mesh.Count;
                Skin skin=t<.84f?Chain(tail,Ease(0,.23f,t)*t/.84f):
                    new Skin(tail[^1],fork,Ease(.84f,.925f,t));
                for(int j=0;j<sides;j++)
                {
                    var d=radial[j];
                    var p=section.Point(d);
                    if(t<blend)
                    {
                        var end=edge.Point(d);
                        var last=end-(next.Point(d)-end)*(blend/.012f);
                        p=Curve(from[j],start[j],last,end,t/blend);
                    }
                    if(art.Strength>0)
                    {
                        float phase=Tau*j/sides;
                        float flute=.118f*art.Flute(t,phase)*art.Strength*Ease(.03f,.39f,t)*Ease(1,.87f,t);
                        // The vine twists and swells under each pair of buds.
                        // Its skin, including any braid or luminous pores,
                        // comes from exactly the same sample as the trunk.
                        if(kelp>0)
                        {
                            float roll=.091f*Cos(3*phase-10*t)+.071f*Pow(.5f+.5f*Cos(41*t),4);
                            flute=Lerp(flute,roll*Ease(1,.93f,t),kelp*Ease(0,.15f,t));
                        }
                        p+=(section.Point(d)-section.Point(Vector2.zero))*flute;
                    }
                    mesh.Point(Bind(p),Colors.Base,skin,Finish.Coat,d.x,d.y,t);
                }
                mesh.Band(ring-sides,sides);
                if(i==TailRings)mesh.Pole(ring,sides,section.Axis);
            }

            foilRays=new int[2*ForkLinks+1];
            foilRays[0]=fork;
            for(int side=-1;side<=1;side+=2)
            {
                int first=mesh.Count;
                var curl=genes[side>0?Modifier.PortCurl:Modifier.StarboardCurl];
                if(kelp>0)KelpVane(art,basePoint,side,span,mature,curl/16f);
                else ForkVane(art,basePoint,side,span,mature,curl/16f);
                RecordBud(Trait.ForkedTail,first,basePoint);
            }
            if(kelp>0)KelpTrain(art,rank,length);
            // The dock already follows the fitted meridians. Preserve the
            // cross-section of the flukes on narrow or flattened builds.
            mountedJoints??=new();
            for(int j=firstJoint;j<pivots.Count;j++)mountedJoints.Add(j,Matrix4x4.identity);
        }

        // The fork grows from two short paddles into paired, recurved sails.
        // Each shape describes the shoulder, the direction through that
        // shoulder, the upper arch, and the returning end in the lobe plane.
        readonly struct ForkShape
        {
            public readonly Vector2 Shoulder,Through,Arch,Tip;
            public readonly float Depth;
            public ForkShape(float x,float y,float dx,float dy,float ax,float ay,float tx,float ty,float depth)
            {
                Shoulder=new Vector2(x,y);
                Through=new Vector2(dx,dy);
                Arch=new Vector2(ax,ay);
                Tip=new Vector2(tx,ty);
                Depth=depth;
            }
            public Vector2 At(float t,float curl)
            {
                var m=Shoulder;
                if(t<.54f)
                    return Curve(Vector2.zero,new Vector2(.088f,.286f),m-Through,m,t/.54f);
                float v=(t-.54f)/.46f;
                var tip=Tip+new Vector2(-.32f*curl,-.12f*curl-.15f*curl*curl);
                var arch=Arch+new Vector2(.06f*curl,.13f*curl);
                return Curve(m,m+.852f*Through,arch,tip,v);
            }
        }

        static float ForkSlope(TailArt art)
        {
            float angle=art.Family switch {
                Aspect.Fire=>.91f,Aspect.Frost=>.39f,Aspect.Bloom=>-.52f,
                Aspect.Storm=>.19f,Aspect.Moon=>.82f,Aspect.Sun=>-.2f,_=>0
            };
            return art.Strength*Lerp(angle,art.Path switch {
                AspectBranch.Caldera=>-.72f,AspectBranch.Glacier=>.9f,AspectBranch.Briar=>.73f,
                AspectBranch.Tempest=>-.27f,AspectBranch.Eclipse=>.05f,AspectBranch.Starfall=>.64f,
                AspectBranch.Phoenix=>.74f,
                _=>angle
            },art.At(.7f));
        }

        static ForkShape ForkFamily(Aspect a)=>a switch {
            Aspect.Fire=> new(.612f,.638f,.091f,.304f,.49f,1.158f,.947f,1.408f,.192f),
            Aspect.Frost=>new(.584f,.56f,.237f,.19f,.91f,.876f,.973f,1.21f,.055f),
            Aspect.Bloom=>new(.75f,.354f,.255f,.162f,1.023f,.91f,.729f,.962f,.226f),
            Aspect.Storm=>new(.646f,.555f,.239f,.034f,1.29f,.679f,.89f,1.16f,.292f),
            Aspect.Moon=>new(.837f,.566f,.164f,.275f,.998f,1.27f,.29f,1.081f,.135f),
            _=>new(.795f,.44f,.251f,.133f,1.125f,.683f,1.099f,.913f,.113f)
        };
        static ForkShape ForkPath(AspectBranch a)=>a switch {
            AspectBranch.Phoenix=>new(.627f,.624f,.21f,.23f,.594f,1.2f,1.05f,1.41f,.17f),
            AspectBranch.Caldera=>new(.611f,.342f,.257f,.124f,.874f,.738f,.804f,.876f,.137f),
            AspectBranch.Glacier=>new(.435f,.576f,.156f,.231f,.581f,.973f,.613f,1.42f,.031f),
            AspectBranch.Snowfall=>new(.789f,.359f,.256f,.06f,1.28f,.91f,.766f,.862f,.195f),
            AspectBranch.Orchard=>new(.529f,.536f,.173f,.173f,.725f,1.13f,.487f,1.129f,.264f),
            AspectBranch.Briar=>new(.563f,.336f,.312f,.097f,1.15f,.91f,.506f,1.17f,.168f),
            AspectBranch.Tempest=>new(.829f,.529f,.088f,.305f,.713f,1.05f,.294f,.842f,.33f),
            AspectBranch.Lightning=>new(.614f,.571f,.267f,.117f,.603f,.873f,1.112f,1.364f,.042f),
            AspectBranch.Aurora=>new(.962f,.396f,.302f,.079f,1.49f,.986f,1.288f,1.258f,.283f),
            AspectBranch.Eclipse=>new(.607f,.665f,.097f,.294f,.31f,1.01f,.113f,.726f,.256f),
            AspectBranch.Daybreak=>new(.832f,.472f,.249f,.262f,1.051f,1.05f,.928f,1.105f,.096f),
            AspectBranch.Starfall=>new(.725f,.435f,.28f,.188f,1.18f,1.131f,.549f,1.021f,.084f),
            _=>default
        };

        // Cut the web itself. Both the bone ridges and the thin translucent
        // selvedge will use this boundary, including its lobes and incisions.
        static float ForkEdge(TailArt art,float t,bool inner)
        {
            float q=t+(inner?0:.036f);
            float Spike(float center,float reach)=>Max(0,1-Abs((q-center)/reach));
            float Bell(float center,float reach)=>Rounded((q-center)/reach);
            // The two margins shed flame at different heights. A long
            // shoulder feeds each tongue and a short cut opens behind it.
            float Tongue(float at,float width)=>q<at
                ? Pow(Clamp01(1+(q-at)/width),1.55f)
                : Pow(Clamp01(1-(q-at)/(.38f*width)),.78f);
            float petals=Abs(Sin(PI*q*5.8f));
            float family=art.Family switch {
                Aspect.Fire=>.67f+.17f*Sin(11*q)+(inner
                    ? .98f*Tongue(.32f,.164f)+.7f*Tongue(.573f,.17f)+1.31f*Tongue(.742f,.114f)
                    : 1.63f*Tongue(.477f,.243f)+1.45f*Tongue(.671f,.117f)+1.88f*Tongue(.821f,.097f)),
                Aspect.Frost=>.867f+.65f*Spike(.305f,.18f)+.87f*Spike(.59f,.107f)+.84f*Spike(.796f,.134f),
                Aspect.Bloom=>1.19f+.46f*Sin(5.4f*q)+.085f*Abs(Sin(42*q)),
                Aspect.Storm=>.92f+.396f*Sin(16.1f*q)+.62f*Bell(.628f,.142f),
                Aspect.Moon=>.51f+.657f*Bell(.488f,.122f),
                _=>.9f+.54f*petals+.532f*Bell(.52f,.251f)
            };
            float path=art.Path switch {
                AspectBranch.Phoenix=>.56f+.84f*Bell(.202f,.055f)+1.22f*Bell(.416f,.077f)
                    +1.35f*Bell(.628f,.072f)+1.17f*Bell(.789f,.058f),
                AspectBranch.Caldera=>1.62f-.77f*Spike(.39f,.048f)-.58f*Spike(.616f,.059f)
                    -.695f*Spike(.787f,.043f)+.107f*Cos(36*q),
                AspectBranch.Glacier=>.719f+1.483f*Spike(.382f,.16f)+1.53f*Spike(.607f,.102f)
                    +1.46f*Spike(.827f,.175f),
                AspectBranch.Snowfall=>.811f+.984f*Pow(petals,.615f)+.233f*Abs(Sin(57*q)),
                AspectBranch.Orchard=>.57f+1.493f*Bell(.283f,.105f)+1.447f*Bell(.575f,.106f)
                    +1.87f*Bell(.792f,.087f),
                AspectBranch.Briar=>.427f+.465f*Bell(.385f,.229f)+1.5f*Spike(.29f,.052f)
                    +1.23f*Spike(.501f,.048f)+1.49f*Spike(.727f,.081f),
                AspectBranch.Tempest=>1.085f+.82f*Bell(.29f,.13f)+.41f*Sin(q*22.17f),
                AspectBranch.Lightning=>.321f+1.38f*Spike(.28f,.101f)+1.58f*Spike(.54f,.115f)
                    +2.17f*Spike(.766f,.087f),
                AspectBranch.Aurora=>1.226f+.517f*Cos(q*19.43f)+.275f*Sin(q*31.64f),
                AspectBranch.Eclipse=>.437f+.55f*Bell(.22f,.119f)+.73f*Bell(.58f,.151f)
                    +1.07f*Spike(.751f,.069f),
                AspectBranch.Daybreak=>1.18f+.618f*Pow(Abs(Sin(13*q)),.475f),
                AspectBranch.Starfall=>1+.19f*Sin(8.6f*q)+.083f*Sin(22*q)+.019f*Sin(209*q),
                _=>family
            };
            float plain=.862f+.167f*Sin(PI*q)+.057f*Cos(21*q);
            return Lerp(plain,Lerp(family,path,art.At(t)),art.Strength*(.51f+.49f*art.Strength));
        }

        void ForkVane(TailArt art,Vector3 origin,int side,float span,float mature,float curl)
        {
            const int sections=80, lanes=20;
            var small=new ForkShape(.537f,.201f,.257f,.115f,.963f,.384f,.957f,.539f,.013f);
            var adult=new ForkShape(.72f,.374f,.287f,.177f,1.128f,.91f,.807f,1.025f,.123f);
            var family=ForkFamily(art.Family);
            var end=ForkPath(art.Path);
            float power=art.Strength;
            float growth=power*(.46f+.54f*power);
            float facet=art.Family==Aspect.Frost?growth:0;
            float stone=art.Path is AspectBranch.Glacier or AspectBranch.Caldera?art.Power:0;
            float stiff=Max(stone,facet*(art.Path==AspectBranch.Snowfall?1-art.Power:1));
            float flick=art.Path==AspectBranch.Phoenix?art.Power:0;
            float strike=art.Path==AspectBranch.Lightning?art.Power:0;
            float wave=art.Family==Aspect.Storm?growth*(1-strike):0;
            float drift=art.Path==AspectBranch.Aurora?art.Power:0;
            float silk=art.Path==AspectBranch.Starfall?mature*art.At(.84f):0;
            float flame=art.Family==Aspect.Fire?growth*(1-art.At(.7f)):0;

            Vector2 Axis(float t)
            {
                var natural=Vector2.Lerp(small.At(t,curl),adult.At(t,curl),mature);
                var element=Vector2.Lerp(family.At(t,curl),end.At(t,curl),art.At(t));
                var p=Vector2.Lerp(natural,element,growth);
                float bell=Sin(PI*t);
                p.x+=bell*(wave*.067f*Sin(11.71f*t)+drift*.079f*Cos(14*t));
                p.y+=bell*(wave*.095f*Cos(13.66f*t)+drift*.161f*Sin(10*t));
                p.x+=strike*bell*.14f*(PingPong(8.5f*t,1)-.5f);
                p.x+=flame*.067f*Sin(12.9f*t-1.6f)*bell;
                p.x=Max(.031f*t,p.x);
                return p;
            }

            // A symmetric pair rests square to the stalk. Only a difference
            // in the two curls pulls the fork toward the tighter lobe.
            float twist=Clamp(genes[Modifier.PortCurl]-genes[Modifier.StarboardCurl],-10,10)*Deg2Rad;
            Vector3 Point(float x,float y,float z)=>
                origin+span*new Vector3(side*x*Cos(twist)-z*Sin(twist),y*(1+.41f*silk),side*x*Sin(twist)+z*Cos(twist));

            var grid=new Vector3[sections+1,lanes+1];
            for(int i=0;i<=sections;i++)
            {
                float t=i/(float)sections;
                var spine=Axis(t);
                var before=spine-Axis(Max(0,t-.032f));
                var after=Axis(Min(1,t+.032f))-spine;
                var along=(before+after).normalized;
                var normal=new Vector2(-along.y,along.x);
                float d=Lerp(Lerp(small.Depth,adult.Depth,mature),Lerp(family.Depth,end.Depth,art.At(t)),growth);
                float arc=Sin(PI*t);
                float depth=d*arc*(.66f+.34f*Sin(6.71f*t));
                float width=(.015f+.221f*Ease(.015f,.437f,t))*(1-Ease(.49f,.886f,t));
                width+=.011f*Ease(1,.881f,t);
                width*=1+.34f*silk+.15f*flame;
                width+=.036f*(1-Ease(.1f,.34f,t))*mature;
                float upper=width*ForkEdge(art,t,true);
                float lower=width*ForkEdge(art,t,false)*(.57f+.22f*Sin(PI*t));
                // On the inside of a tight hook the ribbon can be wider
                // than its bend radius. Shorten the concave margin only,
                // keeping neighbouring folds in order through the turn.
                float k=2*(before.x*after.y-before.y*after.x)/
                    Max(.000001f,before.magnitude*after.magnitude*(before+after).magnitude);
                if(k*upper>.87f)upper=.87f/k;
                if(k*lower<-.87f)lower=-.87f/k;
                for(int j=0;j<=lanes;j++)
                {
                    float u=(2f*j-lanes)/lanes;
                    float flank=Abs(u);
                    float pleat=Sin(PI*(5*u+.27f*t));
                    float flute=arc*arc*flank;
                    float drape=.015f*(1-stiff)*pleat+.019f*stiff*(PingPong(6*u,1)-.5f);
                    float billow=.072f*flank*(.54f+.46f*Sin(8*t+u))+drape;
                    billow+=drift*.164f*Sin(15*t+4*u);
                    float size=u>0?upper:lower;
                    var xy=spine+normal*(size*u);
                    // Draw the free, hottest tufts up from the same cloth.
                    // Keep each cut and the ribs that border it inseparable.
                    float rise=flame*flank*flank*Max(0,size-.58f*width);
                    xy.y+=rise*1.28f;
                    xy.x+=rise*.21f*Sin(13*t+3*flank);
                    float rip=.18f*size*flank*flank*(flick+strike);
                    xy+=along*(rip+.017f*flute*pleat*(1-stiff));
                    // Opposite margins share a narrow throat before parting.
                    if(xy.x<.022f)xy.x=Lerp(.003f,.022f,Ease(-.047f,.022f,xy.x));
                    grid[i,j]=Point(xy.x,xy.y,depth+billow*flute+.147f*t*t);
                    var offset=grid[i,j]-origin;
                    forkSize.x=Max(forkSize.x,Abs(offset.x));
                    forkSize.y=Max(forkSize.y,offset.y);
                }
            }

            int index=side<0?1:1+ForkLinks;
            int parent=foilRays[0];
            for(int k=0;k<ForkLinks;k++)
            {
                int row=RoundToInt(k*sections/(float)ForkLinks);
                parent=foilRays[index+k]=Joint((side>0?"Port":"Starboard")+" fluke "+k,grid[row,lanes/2],parent);
            }
            Skin Weight(float t)
            {
                float s=Clamp01(t)*ForkLinks;
                int k=Min(ForkLinks-1,(int)s);
                return new Skin(k==0?foilRays[0]:foilRays[index+k-1],foilRays[index+k],s-k);
            }
            // The translucent web is punctuated by a raised dark midrib and
            // fine pleats. Colour travels lengthwise in each pleat.
            bool glass=art.Path==AspectBranch.Aurora;
            bool thick=art.Path is AspectBranch.Glacier or AspectBranch.Caldera or AspectBranch.Briar;
            for(int face=0;face<2;face++)
            for(int j=0;j<=lanes;j++)
            {
                int strip=mesh.Count;
                float lane=j/(float)lanes;
                float u=2*lane-1;
                for(int i=0;i<=sections;i++)
                {
                    float t=i/(float)sections;
                    var shade=ForkPigment(art,t,u);
                    mesh.Point(grid[i,j],shade,Weight(t),Finish.Membrane,u,t,t);
                }
                if(j>0)mesh.Band(strip-sections-1,sections+1,face==1,false);
                var finish=glass || (thick && art.Power>=.6f) ? Detail.TailFoil:Detail.TideFilm;
                DetailRange(strip,finish,lane);
                if(face==0 && (j==3 || j==8 || j==12 || j==17))
                    PolarLine(strip,sections,1,side*lane,.036f*span);
            }

            // Lay the supporting rays on the very same samples as the film.
            // At full growth the central ray becomes a fine curling filament.
            float Ray(int j,float t)
            {
                if(j==0)return .021f*(1-.88f*t)*(1+.42f*stiff);
                if(Abs(j)==10)return (.0024f+.0024f*mature)*(1-.73f*t);
                float main=Abs(j)==2?.009f:.0037f;
                return main*(1-.79f*t)*(.36f+.64f*Sin(PI*t))*(.43f+.57f*mature);
            }
            void Rib(int j)
            {
                float lane=.5f+j*.05f;
                int at=mesh.Count;
                Vector3 Edge(float t)
                {
                    float s=Clamp01(t)*sections;
                    int i=Min(sections-1,(int)s);
                    int k=j+lanes/2;
                    return Vector3.Lerp(grid[i,k],grid[i+1,k],s-i);
                }
                Color BoneColor(float t)
                {
                    float fade=Ease(.054f,.85f,t);
                    float hot=Abs(j)==10?.83f+.17f*t:j==0?.049f+.83f*t*t*t:.22f+.55f*fade;
                    if(j==2 || j==-2)hot*=.48f+.33f*t;
                    var light=art.Paint(hot);
                    if(art.Family==Aspect.Fire)
                        light=Mix(ForkFlame(t,j*.1f),light,art.At(t));
                    if(art.Path==AspectBranch.Starfall)
                    {
                        float line=Abs(j)==6?Pow(.5f+.5f*Cos(12*t+j*.32f),8):0;
                        light=Mix(light,Mix(ForkCopper(hot),Hex(0xfff6d1),line),art.At(t));
                    }
                    var c=Mix(Mix(Colors.Ink,Colors.Glow,hot),light,power);
                    return Mix(Colors.Base,c,Ease(0,.146f,t));
                }
                mesh.Tube(Edge,t=>Vector2.one*(span*Ray(j,t)),BoneColor,Weight,
                    Finish.Enamel,j==0 || Abs(j)==10?sections:sections/2,j==0?9:6,Vector3.forward);
                if(power>0 && (glass || j!=0 && Abs(j)!=2))
                    DetailRange(at,j==0?Detail.TailRidge:Detail.TailRay,lane);
            }
            Rib(0);
            for(int j=-10;j<=10;j+=4)Rib(j);
        }

        static Color ForkCopper(float x)
        {
            return x<.26f?Mix(Hex(0x261937),Hex(0x771e35),x/.26f):
                x<.58f?Mix(Hex(0x771e35),Hex(0xd84729),(x-.26f)/.32f):
                x<.82f?Mix(Hex(0xd84729),Hex(0xff903d),(x-.58f)/.24f):
                Mix(Hex(0xff903d),Hex(0xffde8d),(x-.82f)/.18f);
        }

        // A winding core of white gold burns up the central shaft. Hot
        // strands split off into the surrounding amber and scarlet layers.
        static Color ForkFlame(float t,float u)
        {
            float arc=Sin(PI*t);
            float shift=.19f*Sin(13*t)*arc;
            float current=Abs(u-shift);
            float flow=.5f+.5f*Cos(12*(u-shift)-4*t);
            float heat=Clamp01(1.15f-.66f*current-.58f*t+.24f*flow*arc);
            return heat<.35f?Mix(Hex(0xae091c),Hex(0xfa3005),heat/.35f):
                heat<.62f?Mix(Hex(0xfa3005),Hex(0xff8b08),(heat-.35f)/.27f):
                heat<.88f?Mix(Hex(0xff8b08),Hex(0xffda30),(heat-.62f)/.26f):
                Mix(Hex(0xffda30),Hex(0xfff9ad),(heat-.88f)/.12f);
        }

        Color ForkPigment(TailArt art,float t,float u)
        {
            float arc=Sin(PI*t);
            float wing=Abs(u);
            float ridge=Sin(2*PI*(2.5f*u+.23f*t));
            float tooth=.084f*Sin(19*t+12*u)+.097f*ridge;
            float run=.49f*Ease(.06f,.73f,t)+.41f*wing+.104f*Sin(11*t+u*3);
            float clean=Clamp01(.06f+run+tooth);
            var natural=Mix(Mix(Colors.Ink,Colors.Accent,.21f+.643f*clean),Colors.Glow,.68f*clean*clean);
            float hot=art.Family switch {
                Aspect.Fire=>.053f+.48f*wing+.37f*arc+.18f*t+tooth-.22f*Ease(.4f,0,wing),
                Aspect.Frost=>.39f+.22f*Sign(ridge)+.31f*t+.19f*wing,
                Aspect.Bloom=>.124f+.57f*wing+.137f*arc+.125f*Cos(41*t-7*wing),
                Aspect.Storm=>.26f+.37f*t+.18f*Sin(17*t-2.8f*u)+.163f*wing,
                Aspect.Moon=>.194f+.45f*t+.34f*wing*wing+tooth*.56f,
                _=>.47f+.25f*wing+.24f*ridge+.19f*arc
            };
            float branch=art.Path switch {
                AspectBranch.Phoenix=>hot+.182f*Sin(23*t+u*2),
                AspectBranch.Caldera=>.118f+.152f*wing+.62f*Pow(.5f+.5f*Cos(17*t+2.8f*u),7),
                AspectBranch.Glacier=>.4f+.21f*Sign(ridge)+.35f*t+.12f*Sign(Cos(21*t)),
                AspectBranch.Snowfall=>.493f+.29f*wing+.14f*arc+.104f*Sin(26*t+u),
                AspectBranch.Orchard=>.258f+.551f*wing+.196f*Cos(19*t-2.3f*u),
                AspectBranch.Briar=>.12f+.47f*wing+tooth*.85f,
                AspectBranch.Tempest=>.31f+.328f*wing+.235f*Cos(16*t-5*u),
                AspectBranch.Lightning=>.126f+.82f*Pow(.5f+.5f*Cos(5*u+1.21f*Sin(27*t)),3),
                AspectBranch.Aurora=>.47f+.26f*Sin(8*t+u*2)+tooth,
                AspectBranch.Eclipse=>.047f+.59f*wing*wing+.188f*Pow(.5f+.5f*ridge,5),
                AspectBranch.Daybreak=>.14f+.63f*Ease(.11f,.793f,t)+.188f*ridge,
                AspectBranch.Starfall=>.053f+.48f*wing+.37f*arc+.18f*t+tooth-.22f*Ease(.4f,0,wing),
                _=>hot
            };
            float z=art.At(t);
            float stop=Lerp(hot,branch,z);
            var pigment=art.Paint(stop);
            if(art.Family==Aspect.Fire)pigment=Mix(ForkFlame(t,u),pigment,z);
            if(art.Path==AspectBranch.Starfall)pigment=Mix(pigment,ForkCopper(branch),z);
            float color=art.Strength*Ease(0,.13f,t);
            return Mix(natural,pigment,color);
        }

        // Pressure travels from the fork to each narrowing tip. The stock
        // drives the swimming beat while the distal joints roll, open and
        // twist with different phase delays in the two curtains.
        static Vector3 ForkResponse(TailArt art,float time,float u,float side)
        {
            float slow=Sin(1.29f*time-3.1f*u);
            float curl=Sin(1.61f*time-5.8f*u+side*.54f);
            float jet=Sin(3.51f*time-6.46f*u);
            float flutter=Sin(5.44f*time-11*u+side*.37f);
            float pulse=Pow(.5f+.5f*Sin(2.46f*time-3.64f*u),5);
            float gust=Sin(2.64f*time-3.2f*u+side);
            float roll=Cos(2.64f*time-3.2f*u+side);
            float drift=Cos(1.12f*time-6.19f*u+side*.86f);
            float tip=u*u;
            var a=art.Family switch {
                Aspect.Fire=>new Vector3(1.84f*jet+1.56f*tip*flutter,1.12f*flutter,
                    2.3f*jet+tip*(3.37f*flutter+1.72f*Sin(9.6f*time-17*u+side))),
                Aspect.Frost=>new Vector3(.36f*slow,.27f*slow,.51f*slow),
                Aspect.Bloom=>new Vector3(.68f*curl,1.11f*slow,2.14f*slow),
                Aspect.Storm=>new Vector3(2.41f*gust,2.31f*roll,1.18f*jet),
                Aspect.Moon=>new Vector3(.88f*drift,.36f*slow,2.4f*curl),
                _=>new Vector3(.38f*slow,1.48f*pulse,2.51f*pulse-.63f)
            };
            var b=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(1.64f*jet+1.23f*tip*flutter,.81f*jet,3.4f*pulse-.81f),
                AspectBranch.Caldera=>new Vector3(-.59f*slow,0,.22f*slow-.83f*pulse),
                AspectBranch.Glacier=>new Vector3(0,.21f*slow,-.23f*slow),
                AspectBranch.Snowfall=>new Vector3(1.64f*drift,1.33f*curl,1.41f*tip*flutter),
                AspectBranch.Orchard=>new Vector3(.87f*drift,1.59f*curl,2.59f*slow+.8f*curl),
                AspectBranch.Briar=>new Vector3(.47f*gust,1.33f*pulse,-3.19f*pulse+.51f*slow),
                AspectBranch.Tempest=>new Vector3(3.35f*roll,-3.17f*gust,1.43f*roll),
                AspectBranch.Lightning=>new Vector3(pulse*flutter*2.9f,pulse*jet*3.6f,4.7f*pulse-.73f),
                AspectBranch.Aurora=>new Vector3(2.87f*drift,1.73f*curl,3.17f*tip*curl),
                AspectBranch.Eclipse=>new Vector3(.79f*drift,-.91f*curl,-(2.4f+4*tip)*slow),
                AspectBranch.Daybreak=>new Vector3(.88f*slow,1.95f*slow,2.74f*slow),
                AspectBranch.Starfall=>new Vector3(1.23f*drift,.76f*slow,1.8f*curl+1.47f*tip*jet),
                _=>a
            };
            return Vector3.Lerp(a,b,art.At(u))*art.Strength;
        }

        void AnimateForkedTail(float time,float travel,float sweep,float shine)
        {
            float delay=Sqrt(tailScale);
            float pace=time/Max(.7f,delay);
            float swim=travel*(Axial?1:.52f);
            float beat=1.63f*pace;
            var pelvis=bones[body].localRotation*bones[hip].localRotation;
            var brace=Quaternion.Slerp(Quaternion.identity,Quaternion.Inverse(pelvis),1-1/tailScale);
            int hinge=foilRays[0];
            float stream=Aquatic && !Has(Trait.Mantled)?motion.forkStream*(1-air):0;
            float drive=Ease(0,.87f,stream);
            float pitchAtJoint=0;
            for(int i=1;i<tail.Length;i++)
            {
                float lag=i*.669f*delay;
                float push=Lerp(Sin(beat-lag),Sin(gait-lag),swim);
                float drag=Lerp(Cos(beat-lag),Cos(gait-lag),swim);
                float yaw=(1.14f+1.87f*swim)*push+.86f*Sin(beat*.47f)+3.3f*sweep;
                float bow=(1.34f+2.15f*swim)*drag-1.31f*shine;
                if(stream>0)
                {
                    // Unroll the actual fitted curve, one link at a time.
                    // The shader already bends this chain from side to side.
                    // Supply only the changing elevation of the stroke here.
                    float t=i/(tail.Length-1f);
                    var next=i+1<tail.Length?tail[i+1]:hinge;
                    var span=pivots[next]-pivots[tail[i]];
                    float rake=Atan2(span.y,span.z)*Rad2Deg;
                    float lift=(11+4*run)*t*Cos(forkBeat+2.31f*(1-t));
                    float pitch=(.78f+.09f*run)*rake-lift;
                    float blend=Ease(.15f*t,.8f+.16f*t,stream);
                    bow=Lerp(bow,pitch-pitchAtJoint-1.31f*shine,blend);
                    pitchAtJoint=pitch;
                    yaw=Lerp(yaw,3.3f*sweep,drive);
                }
                var bend=Quaternion.Euler(bow,yaw,.74f*push*(1-drive));
                bones[tail[i]].localRotation=i==1?brace*bend:bend;
            }
            var art=tailArt;
            float stiffness=art.Strength*(art.Family==Aspect.Frost?.63f:0);
            if(art.Path==AspectBranch.Snowfall)stiffness*=1-art.Power;
            if(art.Path is AspectBranch.Caldera or AspectBranch.Glacier)stiffness=Lerp(stiffness,.81f,art.Power);
            float load=Lerp(Sin(beat-3.6f*delay),Sin(gait-3.6f*delay),swim);
            var swivel=Quaternion.Euler(4.2f*swim*load,
                7.1f*Sin(.82f*pace)+swim*9.36f*load,4.38f*Sin(1.64f*pace));
            if(stream>0)
            {
                // A broad pair of flukes trails the turn. Let the stock lead
                // before the web changes pitch and banks across the new stroke.
                float heading=Asin(Clamp(BendAt(pivots[hinge].z).w,-1,1))*Rad2Deg;
                float yaw=-.66f*heading+10*Sin(forkBeat);
                float pitch=61+6*run-(13+3*run)*Cos(forkBeat-1.27f);
                var foil=Quaternion.AngleAxis(-pitchAtJoint,Vector3.right)*
                    Quaternion.Euler(pitch,yaw,8*Sin(forkBeat-.52f));
                swivel=Quaternion.Slerp(swivel,foil,Ease(.2f,1,stream));
            }
            bones[hinge].localRotation=swivel;
            for(int side=-1;side<=1;side+=2)
            {
                int first=side<0?1:1+ForkLinks;
                for(int j=0;j<ForkLinks;j++)
                {
                    float u=j/(ForkLinks-1f);
                    float lag=delay*3.7f+3.1f*u+.19f*side;
                    float wave=Lerp(Sin(beat-lag),Sin(gait-lag),swim);
                    float turn=Lerp(Cos(beat-lag),Cos(gait-lag),swim);
                    if(stream>0)
                    {
                        float wake=forkBeat-1.5f-1.78f*u+.16f*side;
                        wave=Lerp(wave,Sin(wake),drive);
                        turn=Lerp(turn,-Cos(wake),drive);
                    }
                    var impulse=ForkResponse(art,pace,u,side);
                    float flex=1-.85f*stiffness;
                    float pitch=impulse.x+(1.81f+1.28f*swim)*turn*flex;
                    float bank=impulse.y+1.54f*wave*flex+.48f*shine;
                    float cup=impulse.z+(1.89f+.76f*swim)*wave*flex+shine;
                    bones[foilRays[first+j]].localRotation=Quaternion.Euler(pitch,side*bank,side*cup);
                }
            }
            ClearTrain();
        }
    }
}
