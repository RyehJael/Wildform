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
            int firstJoint=pivots.Count;
            // Leave room for the ear bases, especially on narrow skulls.
            float bare=Clamp01(genes[Modifier.BeamReach]/18f);
            var seat=Surface(Lerp(HasSlot(Slot.Ears)?-.126f:-.272f,-.495f,bare),PI*.5f-side*.31f);
            float spike=L(Branch.SpikedAntlers);
            float radius=spike>0?.079f+.097f*spike:.066f+.077f*L(Trait.Antlers);
            radius*=genes.Scale(Modifier.CrownThickness);
            if(genes[Modifier.Palmation]>0) PalmateBeam(seat,side,genes[Modifier.Palmation]/20f);
            else StagBeam(seat,side,radius);

            BindRack(first,seat,side);

            // Fit the burr to the skull. Keep the whole rack in one frame so
            // the forward tines don't follow the taper of a long muzzle.
            int burr=mesh.Count;
            float amber=genes.AspectOf(Trait.Antlers)==Aspect.Sun?Power(Trait.Antlers):0;
            var baseTone=Mix(AntlerRoot,Hex(0x514956),amber);
            var edge=Mix(Mix(AntlerRoot,Gold,.45f),Hex(0xc2ac92),amber);
            mesh.Oval(seat,new Vector3(1.26f,.61f,1.21f)*radius*(1-.21f*bare),edge,
                head,Finish.Enamel,Quaternion.Euler(0,0,-side*18),24,12,baseTone);
            if(genes.AspectOf(Trait.Antlers)!=Aspect.None)DetailRange(burr,Detail.Antler,5);
            float scale=Lerp(1,skullHeight,.58f);
            Mount(first,seat,Quaternion.identity,new Vector3(Lerp(1,skullWidth,.48f),scale,scale),firstJoint);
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
            float bare=genes[Modifier.BeamReach]*.048f*spread;
            int branching=genes[Modifier.Branching];
            // Prune the outermost tines first. On a young rack even its one
            // remaining shoot can recede gradually over the full range.
            int shoots=level switch { 1=>1, 2=>5, 3=>6, 4=>8, _=>spike>0?14:10 };
            int minimum=Modifiers.Get(Modifier.Branching).Min;
            float remaining=shoots*(minimum-branching)/(float)minimum;
            float sweep=HasSlot(Slot.Back)?.66f:1;
            var art=new AntlerGrowth(genes,side);
            var style=new CrownArt(genes,Trait.Antlers);
            var element=art.Element;
            float power=art.Power;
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
                float bow=element==Aspect.Moon?.192f:.078f;
                var arc=RackBeam(style,t,spike);
                return seat+Curve(Vector3.down*.061f,Offset(.06f,.50f,.046f),
                    Offset(1.05f+.12f*spike,.17f,.63f),Offset(.66f+.13f*spike,1+.13f*spike,.25f+.28f*spike),t)
                    +new Vector3(side*(power*bow*Sin(PI*t)+bare*length*Ease(0,.36f,t)),0,.225f*ears*Ease(0,.42f,t))
                    +art.Bend(t,0)*(.32f*length)+Offset(arc.x,arc.y,arc.z)
                    +new Vector3(-side*curl*t*t*t,-curl*Sin(t*PI),curl*t*t)*length;
            }
            Vector2 Shaft(float t)
            {
                var profile=Vector2.Scale(new Vector2(1,1.09f),art.Section(t));
                return profile*(radius*Pow(1-t,.50f)*(1+.12f*Sin(PI*t)));
            }
            int shaft=mesh.Count;
            mesh.Tube(Beam,Shaft,Horn,_=>head,Finish.Enamel,50,22,Vector3.right,.034f,
                (t,a)=>Mix(Horn(t),ivory,.32f*Pow(Max(0,Cos(a*3-4*t*side)),6)*Sin(t*PI)));
            if(power>0)DetailRange(shaft,Detail.Antler);
            if(art.Path==AspectBranch.Starfall)
                Starfall(art,t=>Beam(.34f+.31f*t),t=>Shaft(.34f+.31f*t).x,.54f*length);
            else if(art.Level>=2)
                AntlerForks(art,t=>Beam(.57f+.43f*t),0,radius*.68f);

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
                // Broaden the shoulder before a crystalline or burning
                // point narrows, keeping a clean window at the branch.
                float shoulder=element switch {
                    Aspect.Fire=>.38f,Aspect.Frost=>.31f,Aspect.Bloom=>.29f,
                    Aspect.Storm=>.36f,Aspect.Moon=>.23f,_=>.24f
                };
                float r=radius*width*Sqrt(growth)*(1+power*(shoulder+.28f*spike));
                float stretch=1+.28f*spike;
                var tip=Vector3.Scale(end,new Vector3(1,stretch,stretch));
                int index=RoundToInt(at*100);
                float size=tip.magnitude;
                Vector3 Path(float t)
                {
                    var natural=Curve(Vector3.zero,bend,tip,t);
                    var shape=RackPoint(style,t,at,index,spike);
                    var delta=size*(art.Bend(t,index)+new Vector3(side*shape.x,shape.y,sweep*shape.z));
                    // Turn a deep inward hook up before it crosses its twin.
                    float room=Max(.001f,side*(start.x-seat.x+growth*natural.x));
                    float excess=Max(0,-side*delta.x*growth-.55f*room);
                    float turn=excess*excess/(.45f*room+excess);
                    var point=start+growth*(natural+delta)+new Vector3(side*turn,.58f*turn,0);
                    // Keep even the inward-curving brow spears on their
                    // own half of the crown at minimum spread.
                    return art.ForkTip(start,point);
                }
                void Point(System.Func<float,Vector3> path,float thickness,float from)
                {
                    int firstRing=mesh.Count;
                    Vector2 Section(float t)=>Vector2.Scale(new Vector2(1,.91f),art.Section(t))*
                        (thickness*Pow(1-t,.67f-.16f*spike));
                    mesh.Tube(path,Section,t=>Horn(Lerp(from,1,t)),_=>head,Finish.Enamel,
                        22,14,Vector3.right,.024f);
                    if(power>0)DetailRange(firstRing,Detail.Antler,3);
                    else if(Has(Trait.Bloom))
                        mesh.Oval(path(1),new Vector3(.052f,.112f,.035f),Colors.Glow,head,Finish.Leaf,
                            Quaternion.FromToRotation(Vector3.up,path(1)-path(.9f)),14,10,Colors.Accent);
                }
                Point(Path,r,at);
                if(art.Level>=2)AntlerForks(art,Path,index,r*.81f);
                if(fork>0)
                {
                    var joint=Path(fork);
                    int branch=mesh.Count;
                    var crotch=Path(fork+.10f)+spur*.24f;
                    Point(t=>art.ForkTip(joint,Curve(joint,crotch,joint+spur,t)+art.Bend(t,index+1)*(.63f*spur.magnitude)),
                        r*.65f,Lerp(at,1,fork));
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
            var art=new AntlerGrowth(genes,side);
            var style=new CrownArt(genes,Trait.Antlers);
            var element=art.Element;
            float power=art.Power;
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
            // Lengthening the pedicle carries the cup out past the ears.
            // Keep the brow shoots on the rising shoulder of the same beam.
            float bare=genes[Modifier.BeamReach];
            float travel=Clamp01(bare/18f);
            // A shorter pedicle holds the bowl higher and fans it outward
            // to clear the face. Keep its sculpture at every beam length.
            float open=Lerp(travel,1,power);
            float shaft=(.48f+.074f*bare*reach)*widthScale;
            float hook=genes[Modifier.CrownCurve]/16f;
            bool sunny=element==Aspect.Sun;
            hub+=new Vector3(side*.14f*widthScale,.061f,0)*reach*power;
            hub=Vector3.Lerp(hub,seat+new Vector3(side*shaft,.032f,.019f),travel);
            Vector3 Beam(float t)
            {
                var a=seat+new Vector3(side*.12f,.4f,sweep*.5f);
                var b=hub+new Vector3(-side*.17f,.035f,0);
                float arch=(.82f+.35f*hook)*Sqrt(reach);
                return Curve(seat-Vector3.up*.066f,
                    Vector3.Lerp(a,seat+new Vector3(side*.30f*shaft,arch,.056f),travel),
                    Vector3.Lerp(b,hub+new Vector3(-side*.37f*shaft,-.156f,-.24f),travel),hub,t);
            }
            int first=mesh.Count;
            // Continue the beam along the front lip until it curls into
            // a fine point. The polished flutes follow that same arc.
            float lipLength=.54f*open;
            Vector3 Lip(float t)
            {
                if(t<=1)return Beam(t);
                Vector3 Offset(float x,float y,float z)=>new Vector3(side*x*widthScale,y,z)*(reach*open);
                return hub+Curve(Vector3.zero,Offset(.47f,-.031f,-.096f),
                    Offset(1.082f,.123f,-.335f),Offset(.883f,.516f+.15f*hook,-.33f),(t-1)/lipLength);
            }
            Vector2 Girth(float t)
            {
                float s=t*(1+lipLength);
                float taper=1-Pow(Ease(.58f,1+lipLength,s),1.24f);
                if(power==0)taper=Lerp(1,taper,open);
                return Vector2.Scale(new Vector2(1,1+.37f*t*(1-open)),art.Section(t))*
                    ((.127f+.03f*rank-.03f*Sin(PI*t))*thicknessScale*taper);
            }
            Color Stem(float t)
            {
                var natural=Mix(root,ochre,.36f*t);
                var polish=Mix(Hex(0x6b5d55),Hex(0xb9ad9d),.42f+.37f*Sin(2*PI*t));
                polish=Mix(polish,Hex(0xffc476),Ease(.58f,.91f,t));
                return sunny?Mix(polish,Hex(0xffecb2),Ease(.85f,1,t)):natural;
            }
            mesh.Tube(t=>Lip(t*(1+lipLength)),Girth,Stem,_=>head,Finish.Enamel,
                72,32,Vector3.forward,.03f+.025f*open);
            if(power>0)DetailRange(first,Detail.Antler);

            // A low brow palm reaches forward, separated by a deep notch
            // from the larger, backward-raking palm. Both grow from the beam.
            Palm(false,hub,reach,10+genes[Modifier.Branching]);
            Palm(true,Beam(Lerp(.88f,.525f,open)),(.17f+.43f*reach)*(1-.26f*upright),3);

            if(sunny && genes.AspectRank(Trait.Antlers)>=3)
            {
                float size=reach*power;
                var pool=hub+new Vector3(.076f*side*widthScale,.091f,.188f)*size;
                AmberGlow(pool,new Vector3(.653f*widthScale,.348f,.345f)*size,side);
                AmberGlow(pool,new Vector3(.476f*widthScale,.156f,.231f)*size,side+1);
                if(art.Path==AspectBranch.Starfall)
                {
                    float Station(float t)=>Lerp(1.018f,.842f,travel)+.241f*t;
                    Starfall(art,t=>Lip(Station(t)),t=>Girth(Station(t)/(1+lipLength)).x,reach);
                }
            }

            void Palm(bool brow,Vector3 center,float span,int fingers)
            {
                int samples=power>0 && !brow?24:18;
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
                        float offset=2*(column/(float)samples-k)-1;
                        // Keep the rim welded and spend the most samples
                        // where an open tine hooks back toward its tip.
                        offset*=Pow(Abs(offset),.54f*open);
                        float f=(k+.5f+.5f*offset)/fingers;
                        float u=2*f-1;
                        float crest=1-Abs(offset);
                        float ridge=Ease(0,1,Pow(crest,1.52f));
                        float angle=brow?Lerp(.18f,1.89f,f):Lerp(-.19f,1.63f,f)+.018f*Sin(5*PI*f);
                        float blade=brow?.62f+.14f*Sin(f*PI):.87f+.13f*Sin(f*PI)+.065f*f
                            -.125f*Sin(f*PI*3+.42f)+.025f*Sin(f*PI*7);
                        float point=Length(k)*(.38f+.65f*rank*rank)*ridge;
                        if(sunny)point+=power*.28f*ridge*(k%2==1?.32f:1);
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
                        // Turn the backward-raked fan into a low, open ladle.
                        // Use the same scalloped mesh at every setting so the
                        // beam, both faces and their common rim grow together.
                        float leaf=Ease(.46f,1,v)*art.Scallop(crest);
                        if(open>0)
                        {
                            float taper=thickness*(j<half?1:-1);
                            // Both sides of a hooked tine narrow toward the
                            // same curved midrib, even if it turns downward.
                            float radial=Lerp(v,1,.94f*leaf);
                            float bendScale=.27f;
                            Vector3 along;
                            if(brow)
                            {
                                var rootOnBeam=Beam(.209f+.459f*f);
                                float h=span*leaf*(.407f+.36f*Sin(PI*f)+.146f*Sin(7*f));
                                along=rootOnBeam+new Vector3(side*(h*(1.37f-.91f*leaf)+v*.061f),
                                    h+.065f*v,v*-.033f+taper*.56f);
                            }
                            else
                            {
                                float fan=Lerp(.762f,1.045f,travel);
                                float a=PI*(fan*f-.053f);
                                float ca=Cos(a),sa=Sin(a);
                                float palm=Ease(.09f,.96f,radial);
                                // Begin with a shallow dish. A tine rises from
                                // its rim, leans out, then hooks back in. Slow
                                // the rise near its tip so it turns nearly flat.
                                float chord=.876f*radial+.11f*Sin(radial*PI);
                                float arc=.268f+.321f*sa+.079f*f+.043f*Sin(23*f);
                                float tine=(.352f+.415f*sa+.101f*Sin(4.16f*k+.8f))*(.48f+.52f*rank);
                                tine+=.251f*(point-.43f*ridge);
                                if(!sunny && k%2==1)tine*=1-.23f*power;
                                bendScale=tine*(sunny?.29f:.65f);
                                float reachIn=(.652f+.42f*hook+.202f*f)*Pow(leaf,1.52f);
                                reachIn*=1-.64f*(1-travel)*Ease(.53f,1,f);
                                float rise=arc*radial*radial-.159f*Sin(PI*radial)+.093f*hook*palm;
                                rise+=tine*leaf*(1.139f-.139f*leaf*leaf*leaf);
                                float dx=ca*chord+.155f*palm+tine*leaf*(.638f*ca+.587f-reachIn);
                                float dz=sa*(.84f*radial+.16f*Sin(PI*radial))-.11f*radial+.074f*Sin(14*f)*palm;
                                if(power>0 && !OriginalPalm(style))
                                {
                                    var cut=PalmCut(style,f,v,leaf,k);
                                    dx+=cut.x;
                                    rise+=cut.y;
                                    dz+=cut.z;
                                }
                                var surface=new Vector3(side*widthScale*dx,rise,dz);
                                var normalOut=new Vector3(-side*ca*palm,1-.45f*palm,-sa*palm).normalized;
                                along=center+span*surface+normalOut*(taper*(1-.78f*leaf)+.016f*ridge*Sin(PI*v));
                            }
                            p=Vector3.Lerp(p,along,open);
                            // Edges are shared. Multiply by the local crest
                            // so adjacent tines join at the bottom of a notch.
                            var bend=art.Bend(leaf,k)*bendScale;
                            bend.x*=widthScale;
                            p+=span*bend;
                            // Short beams have less space for an inward curl.
                            // Compress only its final approach to the skull.
                            if(!brow)
                            {
                                float room=Max(.001f,side*(center.x-seat.x));
                                float excess=Max(0,side*(center.x-p.x)-.63f*room);
                                p.x+=side*excess*excess/(.37f*room+excess);
                            }
                        }
                        var wood=Mix(root,ochre,.03f+.84f*v+.23f*crest*Ease(.18f,.81f,v));
                        var tint=Mix(wood,bone,Ease(.82f,1.18f,v+.28f*rib));
                        if(element==Aspect.None)mesh.Point(p,tint,head,Finish.Enamel,u,v,rib);
                        else if(sunny)
                        {
                            float glow=Ease(.78f,1.33f,v+.28f*rib);
                            Color mineral=Mix(Hex(0x7a6f77),Hex(0x434962),Sin(PI*v));
                            var shine=Mix(Hex(0xff9947),Hex(0xffdb82),glow);
                            float lip=Ease(.86f,.995f,Abs(u));
                            mesh.Point(p,Mix(mineral,shine,.84f*glow+.21f*lip),head,Finish.Petal,u,rib,v);
                        }
                        else
                        {
                            // Unwrap each pointed lobe along its growth axis.
                            // Run the grain up the sides of the point as well
                            // as through the hollow. Both faces share this UV.
                            float flute=k+.5f+.5f*offset/Sqrt(1-.95f*leaf);
                            mesh.Point(p,tint,head,Finish.Petal,flute,rib,.62f*v+.38f*leaf);
                        }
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
                if(power>0)DetailRange(start,Detail.Antler,brow?2:1);
                for(int k=0;k<fingers;k++)
                {
                    int column=k*samples+samples/2;
                    var tip=mesh.Position(edge+column);
                    if(!brow && art.Level>=2)
                    {
                        Vector3 Rib(float t)
                        {
                            // The inner and outer surfaces meet at the rim.
                            // Start inside the bone, midway between them.
                            Vector3 Mid(int i)
                            {
                                int at=start+i*sides;
                                var a=mesh.Position(at+column);
                                return i==rings?a:(a+mesh.Position(at+sides-column))*.5f;
                            }
                            float row=Lerp(.55f*rings,rings,t);
                            int lo=Min(rings-1,FloorToInt(row));
                            return Vector3.Lerp(Mid(lo),Mid(lo+1),row-lo);
                        }
                        AntlerForks(art,Rib,k,.052f*span*thicknessScale,true);
                    }
                    if(power==0 && Has(Trait.Bloom))
                        mesh.Oval(tip,new Vector3(.04f,.09f,.031f),Colors.Glow,head,Finish.Leaf,
                            Quaternion.FromToRotation(Vector3.up,tip-mesh.Position(edge-sides+column)),13,9,Colors.Accent);
                }
            }
        }
    }
}
