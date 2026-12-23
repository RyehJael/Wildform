using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void Antler(int side)
        {
            int first=mesh.Count;
            // Leave room for the ear bases, especially on narrow skulls.
            var seat=Surface(HasSlot(Slot.Ears)?-.126f:-.272f,PI*.5f-side*.31f);
            float spike=L(Branch.SpikedAntlers);
            float radius=spike>0?.079f+.097f*spike:.066f+.077f*L(Trait.Antlers);
            radius*=genes.Scale(Modifier.CrownThickness);
            if(genes[Modifier.Palmation]>0) PalmateBeam(seat,side,genes[Modifier.Palmation]/20f);
            else StagBeam(seat,side,radius);

            // Fit the burr to the skull. Keep the whole rack in one frame so
            // the forward tines don't follow the taper of a long muzzle.
            mesh.Oval(seat,new Vector3(1.26f,.61f,1.21f)*radius,Mix(AntlerRoot,Gold,.45f),
                head,Finish.Enamel,Quaternion.Euler(0,0,-side*18),24,12,AntlerRoot);
            float scale=Lerp(1,skullHeight,.58f);
            Mount(first,seat,Quaternion.identity,new Vector3(Lerp(1,skullWidth,.48f),scale,scale));
            Bud(Trait.Antlers,first,seat);
        }

        Color AntlerRoot=>Mix(Hex(0x542820),Colors.Ink,.23f);
        Color AntlerAmber=>Mix(Hex(0xba6730),Gold,.29f);
        Color AntlerIvory=>Mix(Hex(0xfff0ce),Bone,.23f);

        void StagBeam(Vector3 seat,int side,float radius)
        {
            int level=genes[Trait.Antlers];
            float spike=L(Branch.SpikedAntlers);
            float length=spike>0?.72f+2.25f*spike:.12f+.44f*level;
            float spread=spike>0?.45f+.64f*spike:.43f+.57f*L(Trait.Antlers);
            length*=genes.Scale(Modifier.CrownLength);
            spread*=genes.Scale(Modifier.CrownSpread);
            float curl=genes[Modifier.CrownCurve]*.021f;
            int branching=genes[Modifier.Branching];
            // Prune the outermost tines first. On a young rack even its one
            // remaining shoot can recede gradually over the full range.
            int shoots=level switch { 1=>1, 2=>5, 3=>6, 4=>8, _=>spike>0?14:10 };
            int minimum=Modifiers.Get(Modifier.Branching).Min;
            float remaining=shoots*(minimum-branching)/(float)minimum;
            float sweep=HasSlot(Slot.Back)?.66f:1;
            var element=genes.AspectOf(Trait.Antlers);
            float power=Power(Trait.Antlers);
            var root=AntlerRoot;
            var amber=AntlerAmber;
            var ivory=AntlerIvory;
            Color Horn(float t)=>Mix(Mix(root,amber,Ease(.04f,.76f,t)),ivory,Ease(.71f,1,t));
            // Long ears fold back during a gallop. Carry the beam behind
            // their tips and turn the forward prongs up at the root.
            float ears=L(Trait.LongEars);
            Vector3 Offset(float x,float y,float z)
            {
                float forward=Max(0,-z)*ears;
                return new Vector3(side*spread*x,y+.41f*forward,sweep*(z+.98f*forward))*length;
            }

            // The beam leaves the skull upright, sweeps back through the
            // trez and hooks inward above the crown.
            Vector3 Beam(float t)
            {
                float bow=element switch {
                    Aspect.Fire=>.104f*Sin(7*t),Aspect.Frost=>.071f*t,
                    Aspect.Bloom=>.094f*Sin(6*t),Aspect.Storm=>.073f*Sin(13*t),
                    Aspect.Moon=>.217f*Sin(PI*t),_=>.078f*Sin(PI*t)
                };
                return seat+Curve(Vector3.down*.061f,Offset(.06f,.50f,.046f),
                    Offset(1.05f+.12f*spike,.17f,.63f),Offset(.66f+.13f*spike,1+.13f*spike,.25f+.28f*spike),t)
                    +new Vector3(side*power*bow,0,.225f*ears*Ease(0,.42f,t))
                    +new Vector3(-side*curl*t*t*t,-curl*Sin(t*PI),curl*t*t)*length;
            }
            if(power>=.59f)
            {
                Thread(Beam,_=>head,radius,Deep(element),Light(element),
                    element==Aspect.Storm?Detail.Bolt:Detail.Inlay,48,1);
                if(element==Aspect.Fire)
                    Blaze(t=>Beam(.71f+.29f*t)+Vector3.up*t*.214f,_=>head,Vector3.right,radius,power,side,1,false);
            }
            else
            {
                mesh.Tube(Beam,t=>new Vector2(1,1.09f)*(radius*Pow(1-t,.50f)*(1+.12f*Sin(PI*t))),
                    Horn,_=>head,Finish.Enamel,50,22,Vector3.right,.034f,
                    (t,a)=>Mix(Horn(t),ivory,.32f*Pow(Max(0,Cos(a*3-4*t*side)),6)*Sin(t*PI)));
            }

            // Each tine has its own departure, lift and forward reach. A
            // second fork grows from the parent curve, sharing its color.
            void Tine(int stage,float at,Vector3 bend,Vector3 end,float width,float fork=0,Vector3 spur=default,float growth=1)
            {
                if(level<stage)return;
                if(branching<0)
                {
                    float portion=Clamp01(remaining--);
                    if(portion<=0)return;
                    growth*=portion;
                    spur*=portion;
                }
                var start=Beam(at);
                int first=mesh.Count;
                float r=radius*width*Sqrt(growth);
                float stretch=1+.28f*spike;
                var tip=Vector3.Scale(end,new Vector3(1,stretch,stretch));
                Vector3 Path(float t)=>start+growth*Curve(Vector3.zero,bend,tip,t);
                void Point(System.Func<float,Vector3> path,float thickness,float from)
                {
                    if(element!=Aspect.None)
                        AspectQuill(Trait.Antlers,path,_=>head,Vector3.right,thickness,thickness*.89f,side*at*9);
                    else mesh.Tube(path,t=>new Vector2(1,.91f)*(thickness*Pow(1-t,.67f-.16f*spike)),
                        t=>Horn(Lerp(from,1,t)),_=>head,Finish.Enamel,22,14,Vector3.right,.024f);
                    if(Has(Trait.Bloom))
                        mesh.Oval(path(1),new Vector3(.052f,.112f,.035f),Colors.Glow,head,Finish.Leaf,
                            Quaternion.FromToRotation(Vector3.up,path(1)-path(.9f)),14,10,Colors.Accent);
                }
                Point(Path,r,at);
                if(fork>0)
                {
                    var joint=Path(fork);
                    int branch=mesh.Count;
                    var crotch=Path(fork+.10f)+spur*.24f;
                    Point(t=>Curve(joint,crotch,joint+spur,t),r*.65f,Lerp(at,1,fork));
                    if(stage<5)Sprout(Trait.Antlers,5,branch,joint);
                }
                Sprout(Trait.Antlers,stage,first,start);
            }

            // Brow and bez project over the forehead. The upper crown fans
            // in the opposite direction, leaving windows between the forks.
            Tine(1,.37f,Offset(-.225f,.10f,-.105f),Offset(-.155f,.36f,-.21f),.72f);
            Tine(2,.22f,Offset(-.08f,.04f,-.26f),Offset(.08f,.23f,-.41f),.69f);
            Tine(2,.56f,Offset(.36f,-.01f,.075f),Offset(.43f+.14f*spike,.32f,-.087f),.63f,
                level==5?.46f:0,Offset(.21f,.078f,-.16f));
            Tine(2,.65f,Offset(-.21f,.12f,-.14f),Offset(-.22f,.50f,-.13f),.57f);
            Tine(2,.79f,Offset(.21f,.10f,.17f),Offset(.13f,.35f,.28f),.39f);
            Tine(3,.48f,Offset(-.06f,.21f,.13f),Offset(-.16f,.39f,.27f),.63f);
            Tine(4,.31f,Offset(.14f,-.02f,-.28f),Offset(.35f,.115f,-.36f),.56f);
            Tine(4,.71f,Offset(.16f,.08f,-.20f),Offset(.13f,.26f,-.31f),.49f);
            Tine(5,.54f,Offset(.12f,.23f,.32f),Offset(.014f,.67f,.40f),.56f,
                .44f,Offset(.18f,.18f,.14f));
            Tine(5,.40f,Offset(-.19f,.24f,.03f),Offset(-.27f,.56f,.01f),.57f,
                .41f,Offset(-.13f,.17f,-.12f));

            for(int i=0;i<branching;i++)
            {
                // Interleave short inside and outside shoots. Existing forks
                // retain their seats as each additional tine is grown.
                float u=Repeat(.37f+i*.618034f,1);
                float s=(i%2==0?1:-1);
                Tine(1,.16f+.735f*u,Offset(s*.14f,.054f,.084f),
                    Offset(s*(.19f+.064f*Sin(i*4.1f)),.189f+.076f*u,.147f-.24f*u),.41f);
            }
            if(spike<=0)return;
            // Secondary spears lengthen in place as the specialization grows.
            float growth=.20f+.80f*spike;
            Tine(5,.26f,Offset(.04f,.02f,.21f),Offset(.25f,.14f,.34f),.57f,growth:growth);
            Tine(5,.61f,Offset(.30f,.12f,.22f),Offset(.46f,.36f,.31f),.55f,
                .42f,Offset(.31f,.13f,-.04f)*spike,growth);
            Tine(5,.72f,Offset(.08f,.27f,.11f),Offset(.132f,.55f,.19f),.46f,
                .52f,Offset(.26f,.24f,.07f)*spike,growth);
            Tine(5,.46f,Offset(.15f,.05f,-.31f),Offset(.28f,.25f,-.46f),.56f,
                .42f,Offset(.26f,.11f,-.04f)*spike,growth);
        }

        void PalmateBeam(Vector3 seat,int side,float rank)
        {
            var element=genes.AspectOf(Trait.Antlers);
            float power=Power(Trait.Antlers);
            var root=AntlerRoot;
            var ochre=AntlerAmber;
            var bone=AntlerIvory;
            float reach=(.49f+1.69f*rank)*genes.Scale(Modifier.CrownLength);
            float thicknessScale=genes.Scale(Modifier.CrownThickness);
            float widthScale=genes.Scale(Modifier.CrownSpread);
            // Carry the palm a little higher behind upright ears. The moose's
            // lateral ears leave room for the full forward sweep of the brow.
            float upright=Max(L(Trait.LongEars),Max(L(Trait.TuftEars),bluntRank>0?0:L(Trait.Ears)));
            float sweep=.11f+.31f*upright;
            var hub=seat+new Vector3(side*(.38f+.20f*rank)*widthScale,.355f+.13f*rank+.24f*upright,sweep);
            Vector3 Beam(float t)=>Curve(seat-Vector3.up*.066f,seat+new Vector3(side*.12f,.40f,sweep*.5f),
                hub+new Vector3(-side*.17f,.035f,0),hub,t);
            int first=mesh.Count;
            mesh.Tube(Beam,t=>new Vector2(1,1+.37f*t)*(.127f+.03f*rank-.03f*Sin(PI*t))*thicknessScale,
                t=>element==Aspect.None?Mix(root,ochre,.36f*t):Mix(Deep(element),Mid(element),.34f*t),
                _=>head,Finish.Enamel,24,20,Vector3.forward,.03f);
            if(element!=Aspect.None)DetailRange(first,SurfaceOf(element));

            // A low brow palm reaches forward, separated by a deep notch
            // from the larger, backward-raking palm. Both grow from the beam.
            Palm(false,hub,reach,10+genes[Modifier.Branching]);
            Palm(true,Beam(.88f),(.17f+.43f*reach)*(1-.26f*upright),3);

            void Palm(bool brow,Vector3 center,float span,int fingers)
            {
                const int samples=12;
                int rings=brow?23:38;
                int half=fingers*samples;
                int sides=2*half;
                int start=mesh.Count;
                bool reverse=(side<0)!=brow;
                float pitch=brow?.062f+.98f*upright:.452f+.13f*rank;
                var back=new Vector3(0,Sin(pitch),(brow?-1:1)*Cos(pitch));
                var up=new Vector3(0,Cos(pitch),(brow?1:-1)*Sin(pitch));
                int Column(int j)=>j<=half?j:sides-j;

                // Preserve the same grid through all five ranks. Shorter
                // points first appear as ripples between the long rays.
                float Length(int k)=>brow?k==1?.27f:.39f:k switch {
                    0=>.34f, 1=>.26f, 2=>.50f, 3=>.28f*rank,
                    4=>.25f, 5=>.44f, 6=>.29f*Ease(.42f,.85f,rank),
                    7=>.54f, 8=>.23f, _=>.45f
                };
                for(int i=0;i<=rings;i++)
                {
                    float v=i/(float)rings;
                    float rim=Ease(.57f,1,v);
                    int row=mesh.Count;
                    for(int j=0;j<(i==rings?half+1:sides);j++)
                    {
                        int column=Column(j);
                        int k=Min(fingers-1,column/samples);
                        float f=column/(float)half;
                        float u=2*f-1;
                        float crest=1-Abs(2*(column/(float)samples-k)-1);
                        float ridge=Ease(0,1,Pow(crest,1.52f));
                        float angle=brow?Lerp(.18f,1.89f,f):Lerp(-.19f,1.63f,f)+.018f*Sin(5*PI*f);
                        float blade=brow?.62f+.14f*Sin(f*PI):.87f+.13f*Sin(f*PI)+.065f*f
                            -.125f*Sin(f*PI*3+.42f)+.025f*Sin(f*PI*7);
                        float point=Length(k)*(.38f+.65f*rank*rank)*ridge;
                        if(element!=Aspect.None)
                        {
                            float outline=element switch {
                                Aspect.Fire=>.21f*ridge+.062f*Sin(33*f),
                                Aspect.Frost=>.34f*crest-.21f*ridge,
                                Aspect.Bloom=>.16f*Sin(f*PI)-.19f*ridge,
                                Aspect.Storm=>.19f*Sin(2*PI*f*fingers),
                                Aspect.Moon=>.16f*Cos(f*2*PI)-.14f*ridge,
                                _=>.28f*ridge*(k%2==1?.32f:1)
                            };
                            point+=power*outline;
                        }
                        // Sink the heel, dish the middle and roll the outer
                        // edge back up. Each point curls beyond the rim.
                        float extension=point*rim;
                        float roll=Max(0,v-.76f+extension);
                        float r=blade*v+extension-(brow?.34f:.55f)*roll*roll;
                        float turn=angle+.085f*extension*Sin(k*4.9f+1.6f);
                        float x=Cos(turn)*r;
                        float z=Sin(turn)*r;
                        float cup=-(brow?.15f:.242f)*Sin(.82f*PI*v)
                            +(.26f+.16f*rank)*(x*x+.64f*z*z)+.92f*roll*roll+.31f*extension;
                        cup+=genes[Modifier.CrownCurve]*.016f*(v*v+.39f*extension-.76f*Sin(PI*v));
                        if(!brow)
                        {
                            x=(1.15f+.15f*rank)*x+.21f*z*z-(.05f+.38f*f)*roll*roll;
                            z*=1.26f;
                        }
                        float rib=ridge*Ease(.12f,.81f,v);
                        // Follow the turning lip with the thickness of the bone.
                        // A fixed offset would flatten the tips as they curl up.
                        var ray=Vector3.right*(side*Cos(turn))+back*Sin(turn);
                        float slope=Lerp(-.32f,.63f,Ease(0,.82f,v))+1.39f*roll;
                        var normal=up*Cos(slope)-ray*Sin(slope);
                        float thickness=Sqrt(Max(0,(1-u*u)*(1-v*v)))*(.115f-.041f*v+.041f*rib)*thicknessScale;
                        float relief=.018f*rib*Sin(PI*v)+.025f*Sin(11*f+.42f)*v;
                        var p=center+Vector3.right*(side*x*span*widthScale)+back*(z*span+.083f*u*(1-v))
                            +up*(cup*span+relief)+normal*(j<half?thickness:-thickness);
                        var wood=Mix(root,ochre,.03f+.84f*v+.23f*crest*Ease(.18f,.81f,v));
                        var tint=Mix(wood,bone,Ease(.82f,1.18f,v+.28f*rib));
                        if(element==Aspect.None)mesh.Point(p,tint,head,Finish.Enamel,u,v,rib);
                        else mesh.Point(p,Mix(Mix(Deep(element),Mid(element),v),Light(element),rib*.68f),
                            head,Finish.Petal,u,rib,v);
                    }
                    if(i==0)continue;
                    if(i<rings)mesh.Band(row-sides,sides,reverse);
                    else
                    {
                        // Weld the two faces along their scalloped rim.
                        for(int j=0;j<sides;j++)
                        {
                            int a=j,b=(j+1)%sides;
                            if(reverse)(a,b)=(b,a);
                            mesh.Tri(row-sides+a,row-sides+b,row+Column(a));
                            mesh.Tri(row-sides+b,row+Column(b),row+Column(a));
                        }
                    }
                }
                int edge=mesh.Count-half-1;
                if(element!=Aspect.None)DetailRange(start,element==Aspect.Moon?Detail.Veil:SurfaceOf(element));
                for(int k=0;k<fingers;k++)
                {
                    int column=k*samples+samples/2;
                    var tip=mesh.Position(edge+column);
                    if(element==Aspect.Bloom && k%2==1)Daisy(tip,up,.136f*power,head,k);
                    if(Has(Trait.Bloom))
                        mesh.Oval(tip,new Vector3(.04f,.09f,.031f),Colors.Glow,head,Finish.Leaf,
                            Quaternion.FromToRotation(Vector3.up,tip-mesh.Position(edge-sides+column)),13,9,Colors.Accent);
                }
            }
        }
    }
}
