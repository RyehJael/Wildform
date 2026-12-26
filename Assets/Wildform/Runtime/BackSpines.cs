using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        enum SpineKind { Crest, Crystal, Fan, Puffer }

        // Measure after the player's width and sweep adjustments. Shorten
        // one entire row about its own socket, keeping the branches joined
        // and the pointed silhouette intact even on long trailing forms.
        void FitSpineSweep(int first,float z,float join)
        {
            float end=z;
            for(int i=first;i<mesh.Count;i++)end=Max(end,mesh.Position(i).z);
            float room=join-z-.058f;
            if(end-z<=room || end<=z)return;
            float scale=Max(0,room)/(end-z);
            for(int i=first;i<mesh.Count;i++)
            {
                var p=mesh.Position(i);
                p.z=z+(p.z-z)*scale;
                mesh.SetPosition(i,p);
            }
        }

        // Keep each specialist row rooted in its own patch of skin. In
        // particular, fanning the quills should never move a socket away
        // from the fitted flank. The neck shares only the central row.
        void SpineCrest(SurfaceArt art,Vector3 seat,Skin skin,float u,int row,float h,float w,bool neck=false)
        {
            float sign=(row&1)==0?1:-1;
            float offset=neck?1.137f*w:h*(.354f+.193f*u);
            var along=Vector3.forward*(neck?Min(.31f,w*3.25f):1);
            float clearance=neck?.44f:HasSlot(Slot.Sides)?.55f:1;
            SpineBlade(art,SpineKind.Crest,skin,seat,Vector3.up,Vector3.right*(sign*clearance),
                along,u,0,row*2.4f,h,neck?.93f*w:1.32f*w,neck?.084f:w,
                new Vector3(0,h,offset));
            if(neck)return;

            if(Has(Branch.CrystalSpines))
            {
                float size=L(Branch.CrystalSpines);
                float l=(.46f+size)*(.642f+.323f*Sin(PI*u));
                float radius=w*(.525f+size*.53f);
                for(int s=-1;s<=1;s+=2)
                {
                    var socket=Surface(seat.z,PI*.5f-.124f*s);
                    SpineBlade(art,SpineKind.Crystal,skin,socket,Vector3.up,Vector3.right*(s*clearance),
                        along,u,s,2.4f*row+s*.71f,.57f*l,1.27f*radius,radius,
                        new Vector3(s*.205f*l,.57f*l+.04f,.144f*l));
                }
            }
            if(!Has(Branch.QuillRows))return;
            int count=1+(genes[Branch.QuillRows]+1)/2;
            float strength=L(Branch.QuillRows);
            for(int j=1;j<=count;j++)
            for(int s=-1;s<=1;s+=2)
            {
                float lane=j/(float)count;
                float a=s*j*(HasSlot(Slot.Sides)?.053f:.136f);
                var socket=Surface(seat.z,PI*.5f-a);
                float rise=h*(.689f+.2f*strength);
                SpineBlade(art,SpineKind.Fan,skin,socket,Vector3.up,Vector3.right*(s*clearance),
                    along,u,lane*s,2.4f*row+.75f*j,rise,w*.422f,w*.422f,
                    new Vector3(a*(.316f+.39f*strength),rise+.044f,(.181f+.429f*strength)*(1-.093f*j)));
            }
        }

        // Local coordinates are spread, rise and rake measured in shaft
        // lengths. The original spine is a single line of opposed blades.
        // Each family changes the rhythm along the line as well as the cut.
        static Vector3 CrestLine(SurfaceArt art,float t,float u,float n)
        {
            float b=Sin(PI*t),s=Sin(2*PI*t),q=t*t,c=q*t;
            float fan=Clamp01(u)-.5f;
            var basis=art.Family switch {
                Aspect.Fire=>new Vector3(.19f*s*t,(1.48f+.37f*n)*t,.11f*q+.16f*s+.28f*c),
                Aspect.Frost=>new Vector3(.17f*t,(1.08f+.38f*n)*t,-.27f*t+.13f*q),
                Aspect.Bloom=>new Vector3(.43f*b-.14f*c,(.99f+.17f*n)*t+.18f*b,.39f*q-.06f*s),
                Aspect.Storm=>new Vector3(.17f*b,.69f*t+.14f*s,1.09f*q+.12f*Abs(s)),
                Aspect.Moon=>new Vector3(.12f*q,1.37f*t-.29f*c,.61f*b-.25f*q),
                _=>new Vector3(.48f*q,(1.34f-.6f*Abs(fan))*t,fan*1.65f*t+.08f*b)
            };
            var split=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.24f*b,(1.23f+.21f*n)*t+.18f*s,1.14f*q+.21f*s),
                AspectBranch.Caldera=>new Vector3(.27f*t,(.67f+.16f*n)*t,.14f*t-.092f*Abs(s)),
                AspectBranch.Glacier=>new Vector3(.26f*t,(1.51f+.58f*n)*t,.17f*t),
                AspectBranch.Snowfall=>new Vector3(.28f*b+.37f*q,1.46f*t-1.02f*c,.58f*q-.13f*b),
                AspectBranch.Orchard=>new Vector3(.38f*q,(1.07f+.15f*n)*t-.18f*c+.11f*b,.15f*t+.09f*s),
                AspectBranch.Briar=>new Vector3(.09f*s+.17f*q,1.39f*t-.73f*c,-.36f*b+.43f*c),
                AspectBranch.Tempest=>new Vector3(.36f*s*t,.76f*t+.12f*b,.61f*q-.12f*s),
                AspectBranch.Lightning=>new Vector3(.21f*t+.15f*Abs(s),(1.47f+.37f*n)*t,.66f*t-.36f*Abs(s)),
                AspectBranch.Aurora=>new Vector3(.24f*s*t,(1.02f+.33f*n)*t+.31f*s,1.55f*q+.26f*b),
                AspectBranch.Eclipse=>new Vector3((.57f+.19f*n)*b+(.22f+.22f*n)*t,
                    (1.69f+.26f*n)*t-1.29f*c,.56f*q-.31f*Sin(2.19f*PI*t)*t),
                AspectBranch.Daybreak=>new Vector3(.13f*b,(1.83f-.93f*Abs(fan))*t,fan*2.05f*q),
                AspectBranch.Starfall=>new Vector3(.33f*t,.48f*t+.29f*b,1.66f*q+.13f*t),
                _=>basis
            };
            return Vector3.Lerp(basis,split,art.At(t));
        }

        // Side crystals cleave in pairs around the median spine. Broad
        // roots and straight planes make even the soft paths read as gems.
        static Vector3 PrismLine(SurfaceArt art,float t,float u,float n)
        {
            float b=Sin(PI*t),s=Sin(2*PI*t),q=t*t,c=q*t;
            float fan=u-.5f;
            var basis=art.Family switch {
                Aspect.Fire=>new Vector3(.43f*t+.14f*s,(1.21f+.17f*n)*t,.35f*t+.13f*b),
                Aspect.Frost=>new Vector3(.66f*t,(1.17f-.38f*n)*t,-.35f*t),
                Aspect.Bloom=>new Vector3(.76f*b+.38f*t,.83f*t+.28f*b,.13f*t),
                Aspect.Storm=>new Vector3(.56f*t,.73f*t,.95f*t-.26f*b),
                Aspect.Moon=>new Vector3(.67f*b+.08f*t,1.22f*t,.48f*b-.19f*t),
                _=>new Vector3(.91f*t,(.77f+.21f*n)*t,1.34f*fan*t)
            };
            var split=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.48f*q+.16f*b,(.96f+.2f*n)*t,1.27f*q-.13f*b),
                AspectBranch.Caldera=>new Vector3(.51f*t,(.49f-.14f*n)*t,.04f*t),
                AspectBranch.Glacier=>new Vector3(.21f*t,(1.23f-.52f*n)*t,.22f*t),
                AspectBranch.Snowfall=>new Vector3(.91f*q,.41f*t+.28f*b,.41f*q),
                AspectBranch.Orchard=>new Vector3(.68f*t,1.01f*t-.34f*c,.23f*t),
                AspectBranch.Briar=>new Vector3(.39f*q,(.84f+.27f*n)*t+.16f*b,-.6f*q+.07f*t),
                AspectBranch.Tempest=>new Vector3(.39f*b+.31f*q,.58f*t+.09f*s,.56f*t+.13f*b),
                AspectBranch.Lightning=>new Vector3(.72f*t-.18f*Abs(s),(1.43f+.31f*n)*t,.58f*t),
                AspectBranch.Aurora=>new Vector3(.71f*q+.14f*s,(.93f-.29f*n)*t+.12f*b,1.29f*q),
                AspectBranch.Eclipse=>new Vector3(.91f*q,.24f*t+.43f*b,-.36f*q),
                AspectBranch.Daybreak=>new Vector3(.42f*q,(1.39f-.84f*Abs(fan))*t,2.17f*fan*t),
                AspectBranch.Starfall=>new Vector3(.31f*t,.44f*t+.13f*b,1.71f*t),
                _=>basis
            };
            return Vector3.Lerp(basis,split,art.At(t));
        }

        // Adjacent quills shear past each other. Change the cant from
        // inside to outside so their free edge draws a coherent fan.
        static Vector3 FanLine(SurfaceArt art,float t,float u,float lane,float n)
        {
            float b=Sin(PI*t),s=Sin(2*PI*t),q=t*t,c=q*t;
            float l=Abs(lane),f=u-.5f;
            var basis=art.Family switch {
                Aspect.Fire=>new Vector3((.15f+1.07f*l)*q+.19f*s,(1.29f+.22f*n)*t,.56f*q+.12f*s),
                Aspect.Frost=>new Vector3(1.32f*l*t,(1.26f-.31f*l)*t,-.37f*l*t),
                Aspect.Bloom=>new Vector3(1.18f*l*t+.32f*b,(1.21f-.78f*l)*t+.25f*b,.64f*q),
                Aspect.Storm=>new Vector3(.8f*l*q+.19f*s,.5f*t+.15f*b,(1.92f-.57f*l)*t),
                Aspect.Moon=>new Vector3(.51f*l*t+.63f*b,(1.37f-.24f*l)*t,.84f*b-.46f*q),
                _=>new Vector3(1.28f*l*t,(1.43f-.59f*l*l)*t,(.34f+1.46f*f)*t)
            };
            var split=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(1.29f*l*q,(1.36f-.39f*l)*t+.34f*b,(.9f+.73f*l)*q),
                AspectBranch.Caldera=>new Vector3(.88f*l*t,(.59f+.21f*n)*t,.25f*t),
                AspectBranch.Glacier=>new Vector3(.66f*l*t,(1.62f-.66f*l+.36f*n)*t,.19f*t),
                AspectBranch.Snowfall=>new Vector3(1.42f*l*t,(.81f-.67f*l)*t+.55f*b,1.13f*q),
                AspectBranch.Orchard=>new Vector3(1.14f*l*q,(1.12f-.53f*l)*t+.28f*b,.31f*l*t-.19f*s),
                AspectBranch.Briar=>new Vector3(.74f*l*t+.16f*s,(1.09f+.33f*n)*t-.31f*c,-.71f*q+.16f*s),
                AspectBranch.Tempest=>new Vector3(.66f*l*t+.22f*b,.61f*t+.071f*s,.9f*q+.38f*l*b),
                AspectBranch.Lightning=>new Vector3((.12f+1.36f*l)*t-.21f*Abs(s),(1.17f+.41f*n)*t,1.18f*l*t-.36f*Abs(s)),
                AspectBranch.Aurora=>new Vector3(1.24f*l*t+.26f*s,(1.03f-.38f*l)*t+.32f*Sin(6*t+l*3)*t,1.91f*q),
                AspectBranch.Eclipse=>new Vector3(1.23f*l*t+.39f*b,(1.32f-.47f*l)*t-.76f*c,.94f*q+.32f*s*t),
                AspectBranch.Daybreak=>new Vector3(1.04f*l*t,(1.74f-.28f*l-1.22f*Abs(f))*t,2.65f*f*q),
                AspectBranch.Starfall=>new Vector3(.66f*l*t,.43f*t+.32f*b,(2.44f-1.17f*l)*q),
                _=>basis
            };
            return Vector3.Lerp(basis,split,art.At(t));
        }

        // A puffer has hundreds of tiny sockets, not a single ridge.
        // Spread around the girth and sweep with the water. The stagger
        // of neighboring rows opens holes between the fully grown lobes.
        static Vector3 PufferLine(SurfaceArt art,float t,float u,float lane,float n)
        {
            float b=Sin(PI*t),s=Sin(PI*2*t),q=t*t,c=q*t;
            float side=Sin(lane*.45f);
            var basis=art.Family switch {
                Aspect.Fire=>new Vector3(.24f*s,(1.37f+.38f*n)*t,.59f*q+.16f*s),
                Aspect.Frost=>new Vector3(-.32f*side*t,(1.12f+.45f*n)*t,-.11f*t),
                Aspect.Bloom=>new Vector3(.22f*b+.41f*side*q,.72f*t+.31f*b,.61f*q),
                Aspect.Storm=>new Vector3(.21f*s,.61f*t+.08f*b,1.14f*t-.28f*b),
                Aspect.Moon=>new Vector3(.68f*b+.17f*q,1.09f*t-.36f*c,.31f*t-.39f*b),
                _=>new Vector3(.19f*side*t,(1.19f+.09f*n)*t,.78f*(u-.25f)*t)
            };
            var split=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.47f*side*q,(1.26f+.26f*n)*t+.22f*b,1.23f*q),
                AspectBranch.Caldera=>new Vector3(.07f*t,(.57f+.19f*n)*t,.11f*q),
                AspectBranch.Glacier=>new Vector3(.24f*side*t,(1.53f-.58f*n)*t,.33f*t),
                AspectBranch.Snowfall=>new Vector3(.49f*side*q,.38f*t+.42f*b,.76f*q),
                AspectBranch.Orchard=>new Vector3(.19f*side*t,(.76f+.31f*n)*t,.38f*q),
                AspectBranch.Briar=>new Vector3(-.24f*s,(1.44f-.22f*n)*t-.74f*c,.52f*b-.41f*c),
                AspectBranch.Tempest=>new Vector3(.46f*t,.64f*t+.04f*s,.54f*t-.17f*s),
                AspectBranch.Lightning=>new Vector3(.34f*side*t+.25f*Abs(s),(1.26f+.42f*n)*t,.73f*t-.29f*Abs(s)),
                AspectBranch.Aurora=>new Vector3(.43f*s*t,.79f*t+.17f*s,1.81f*q+.18f*b),
                AspectBranch.Eclipse=>new Vector3(.74f*q+.23f*s*t,1.71f*t-1.45f*c,.53f*s*t+.21f*q),
                AspectBranch.Daybreak=>new Vector3(.38f*side*t,(1.72f-1.46f*Abs(u-.47f))*t,1.64f*(u-.37f)*t),
                AspectBranch.Starfall=>new Vector3(.24f*side*t,.41f*t+.29f*b,1.46f*t),
                _=>basis
            };
            return Vector3.Lerp(basis,split,art.At(t));
        }

        // The two radii describe a chord and a thickness. Preserve the
        // corners of a crystal and the much thinner tips of a quill fan.
        static Vector2 SpineSection(SpineKind kind,SurfaceArt art,float t)
        {
            bool prism=kind==SpineKind.Crystal;
            bool fan=kind==SpineKind.Fan;
            float r=1-t,b=Sin(PI*t),blade=Sqrt(r),bud=Sqrt(Max(0,b));
            float cut=1-Ease(.67f,1,t);
            float pearl=.53f*r+.86f*bud;
            float spark=.74f*r+.43f*blade+.19f*Sin(5*PI*t)*b;
            float drift=(1+.19f*Sin(5*PI*t))*pearl;
            float bevel=prism?1-Ease(.83f,1,t):1-Ease(.52f,1,t);
            var basis=art.Family switch {
                Aspect.Fire=>new Vector2(1.28f*spark,.92f*blade),
                Aspect.Frost=>new Vector2(.92f*cut,.81f*bevel),
                Aspect.Bloom=>new Vector2(1.48f*pearl,.51f*blade),
                Aspect.Storm=>new Vector2(1.32f*drift,.74f*blade),
                Aspect.Moon=>new Vector2(1.2f*blade,.67f*blade),
                _=>new Vector2(.71f*r+.76f*b,.38f*r+.51f*b)
            };
            var split=art.Path switch {
                AspectBranch.Phoenix=>new Vector2(1.26f*drift,.48f*blade),
                AspectBranch.Caldera=>new Vector2(1.48f,1.33f)*((1-.23f*b)*(1-Ease(.89f,1,t))),
                AspectBranch.Glacier=>new Vector2(1.46f*bevel,cut),
                AspectBranch.Snowfall=>new Vector2(.71f*blade,.51f*blade),
                AspectBranch.Orchard=>new Vector2(1.08f,1.04f)*(.54f*r+.64f*bud*t*t),
                AspectBranch.Briar=>new Vector2(.73f*r+.16f*blade,.91f*r),
                AspectBranch.Tempest=>new Vector2(1.45f,1.26f)*drift,
                AspectBranch.Lightning=>new Vector2(.91f,.81f)*(.64f*blade+.42f*Abs(Sin(2*PI*t))),
                AspectBranch.Aurora=>new Vector2(1.47f*pearl,.36f*blade),
                AspectBranch.Eclipse=>new Vector2(.68f*blade,.57f*blade),
                AspectBranch.Daybreak=>new Vector2(.42f*r+1.17f*bud,.61f*blade),
                AspectBranch.Starfall=>new Vector2(.51f*blade+.56f*r,.81f*r),
                _=>basis
            };
            var section=Vector2.Lerp(basis,split,art.At(t));
            float start=prism?1-Ease(.61f,1,t):fan?r:Pow(r,kind==SpineKind.Puffer?.79f:.68f);
            if(prism)section*=1.04f-.28f*b+.26f*bevel;
            else if(fan)section*=1.42f-.64f*t;
            else if(kind==SpineKind.Puffer)section*=.88f;
            return Vector2.Lerp(Vector2.one*start,section,art.Grow(t));
        }

        void SpineBlade(SurfaceArt art,SpineKind kind,Skin skin,Vector3 seat,Vector3 normal,
            Vector3 side,Vector3 along,float u,float lane,float seed,float height,
            float width,float depth,Vector3 natural,float sweep=0)
        {
            bool fan=kind==SpineKind.Fan;
            bool prism=kind==SpineKind.Crystal;
            bool small=kind==SpineKind.Puffer;
            float n=Cos(seed);
            float inset=small?.034f:prism?.04f:fan?.044f:.039f;
            var root=seat-normal*inset;
            Vector3 Local(Vector3 p)=>side*p.x+normal*p.y+along*p.z;
            Vector3 Axis(float t)
            {
                float q=t*t;
                var start=normal*(natural.y*t)+Vector3.forward*(natural.z*(prism?t:q))
                    +Vector3.right*(natural.x*t);
                if(fan)start+=(Vector3.up*.232f-Vector3.forward*.18f*natural.z)*t*(1-t);
                var target=kind switch {
                    SpineKind.Crystal=>PrismLine(art,t,u,n),
                    SpineKind.Fan=>FanLine(art,t,u,lane,n),
                    SpineKind.Puffer=>PufferLine(art,t,u,lane,n),
                    _=>CrestLine(art,t,u,n)
                };
                return root+Vector3.Lerp(start,Local(target)*height+normal*(inset*t),art.Grow(t))
                    +Vector3.forward*(sweep*height*q);
            }
            Vector2 Radius(float t)=>Vector2.Scale(new Vector2(width,depth),SpineSection(kind,art,t));
            Color ColorAt(float t,float a)
            {
                float rim=Pow(Abs(Cos(a)),5);
                float facet=prism?.14f*Cos(3*a):.04f*Sin(3*a);
                float stripe=art.Family==Aspect.Bloom?.28f*Pow(Abs(Sin(a)),8):0;
                float value=.079f+.79f*t+.14f*rim+facet+stripe;
                float path=art.At(t);
                if(art.Path==AspectBranch.Caldera)
                {
                    float fissure=Ease(.77f,.96f,Cos(3*a+.92f*Sin(9*t+seed)));
                    value=Lerp(value,.13f+.18f*t+.57f*fissure+.42f*Ease(.81f,.95f,t),path);
                }
                else if(art.Path==AspectBranch.Eclipse)
                    value=Lerp(value,.19f+.16f*t+.57f*rim,path);
                else if(art.Path==AspectBranch.Orchard)
                    value=Lerp(value,.15f+.82f*Ease(.34f,.81f,t),path);
                else if(art.Path==AspectBranch.Starfall)
                    value=Lerp(value,.94f-.57f*t+.29f*rim,path);
                var source=Mix(Colors.Ink,small||fan?Bone:Colors.Glow,t);
                if(prism)source=Mix(Hex(0x573590),Hex(0x65fbff),t+facet);
                return Mix(source,art.Paint(value),art.Grow(t));
            }
            bool stone=prism || art.Path==AspectBranch.Caldera || art.Family==Aspect.Frost;
            int rings=small?10:fan?14:prism?16:24;
            int faces=stone?6:small||fan?8:12;
            float phase=u*5.28f+lane*.54f+n*.33f;
            float sway=height*(small?.084f:fan?.117f:prism?.057f:.093f);
            int first=mesh.Count;
            mesh.Tube(Axis,Radius,t=>ColorAt(t,0),_=>skin,Finish.Enamel,rings,faces,along.normalized,0,ColorAt);
            DetailRange(first,Detail.Back,phase,sway);

            // A fan has a full forest of lateral ribs already. Carve the
            // outer margin only. On a puffer, leave breathing space between
            // clusters and keep the gill cover free of branching points.
            if(fan && Abs(lane)<.99f || small && (side.sqrMagnitude<.11f || n<-.21f))return;
            SpineBuds(art,kind,skin,Axis,normal,side,along,height,width,depth,phase,sway,n);
        }

        // Grow from a point on the changing parent curve, with identical
        // joint, wave phase and flex at the join. The softer forms open
        // into a blade on the far side of their narrow attachment.
        void SpineBuds(SurfaceArt art,SpineKind kind,Skin skin,System.Func<float,Vector3> axis,
            Vector3 up,Vector3 side,Vector3 along,float h,float w,float depth,float phase,float sway,float n)
        {
            bool small=kind==SpineKind.Puffer;
            bool crystal=kind==SpineKind.Crystal;
            bool crest=kind==SpineKind.Crest;
            bool fan=kind==SpineKind.Fan;
            float sign=n<0?-1:1;
            void BudAt(float at,Vector3 bend,Vector3 end,float radius,float scale,
                Detail mode=Detail.Back,bool open=false,float light=.39f)
            {
                if(scale<.035f)return;
                float span=h*scale;
                var start=axis(at);
                Vector3 Offset(Vector3 p)=>(side*p.x+up*p.y+along*p.z)*span;
                var middle=start+Offset(bend);
                var tip=start+Offset(end);
                Vector3 Line(float t)=>Curve(start,middle,tip,t);
                float r=radius*Min(w,.24f*h)*scale;
                Vector2 Section(float t)
                {
                    float blade=open?.25f*(1-t)+.94f*Sin(PI*t):Pow(1-t,crystal?.31f:.74f);
                    return new Vector2(blade*r,Min(depth*scale,r)*blade*(open?.37f:.77f));
                }
                int first=mesh.Count;
                mesh.Tube(Line,Section,t=>art.Paint(light+(.99f-light)*t),_=>skin,Finish.Enamel,
                    small?5:crystal?7:10,open?8:6,along.normalized);
                DetailRange(first,mode,phase,sway,at,Lerp(at,1,scale));
            }

            // The family's original lateral growth folds back into the
            // blade as its daughter shoots emerge from successive nodes.
            float baseGrowth=Ease(.25f,.96f,art.Strength)*(1-Ease(.19f,.85f,art.Power));
            float branch=Ease(.07f,.83f,art.Power);
            float outer=Ease(.34f,1,art.Power);
            if(baseGrowth>.035f)
            {
                switch(art.Family)
                {
                    case Aspect.Fire:
                        BudAt(.24f,new(.39f,.19f,-.1f),new(.16f,.59f+.17f*n,.25f),.65f,
                            baseGrowth,Detail.BackEdge,true,.55f);
                        if(crest)BudAt(.47f,new(-.31f,.32f,.03f),new(-.13f,.56f,-.24f),.53f,baseGrowth);
                        break;
                    case Aspect.Frost:
                        BudAt(.17f,new(.18f,.21f,.12f),new(.37f,.42f,.21f),.59f,baseGrowth);
                        break;
                    case Aspect.Bloom:
                        BudAt(.19f,new(.07f,.42f,-.15f),new(-.48f,.66f,-.28f),.98f,baseGrowth,Detail.Back,true);
                        break;
                    case Aspect.Storm:
                        BudAt(.33f,new(.28f,.21f,.25f),new(.27f,.08f,.67f),.6f,baseGrowth,Detail.BackEdge);
                        break;
                    case Aspect.Moon:
                        BudAt(.35f,new(.44f,.17f,.24f),new(.18f,.54f,-.17f),.42f,baseGrowth,Detail.BackFilm,true);
                        break;
                    case Aspect.Sun:
                        if(!crest)
                            BudAt(.12f,new(.27f,.34f,.08f),new(.57f,.77f,-.19f),.51f,baseGrowth,Detail.BackEdge,true);
                        break;
                }
            }
            if(branch<.035f)return;
            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                    // Successive pinions stream downhill from the high keel.
                    for(int i=0;i<(crest?4:2);i++)
                        BudAt(.17f+i*.134f,new(.25f,.19f,.26f),new(.24f+.073f*i,.24f+.131f*i,.64f),
                            .69f,i<2?branch:outer,i==0?Detail.BackEdge:Detail.Back,true,.28f);
                    break;
                case AspectBranch.Caldera:
                    // Hot, split outcrops replace the side flames.
                    BudAt(.12f,new(.21f,.11f,.05f),new(.46f,.37f-.13f*n,.06f),.77f,branch,Detail.Back,false,.15f);
                    if(crest || crystal)
                        BudAt(.46f,new(.17f,.11f,.08f),new(.23f,.17f,.18f),.33f,outer,Detail.BackEdge,false,.8f);
                    break;
                case AspectBranch.Glacier:
                    BudAt(.11f,new(.16f,.39f,-.09f),new(.29f,.82f-.24f*n,-.19f),.83f,branch);
                    if(!small)BudAt(.19f,new(.13f,.21f,.18f),new(.22f,.46f,.38f),.9f,outer,Detail.Back,false,.58f);
                    break;
                case AspectBranch.Snowfall:
                    for(int i=0;i<(crest?5:small?2:3);i++)
                    {
                        float s=(i&1)==0?1:-1;
                        BudAt(.19f+.13f*i,new(.18f*s,.24f,.14f),new(.36f*s,.19f-.046f*i,.27f),
                            .65f,i<2?branch:outer,Detail.Back,true,.59f);
                    }
                    break;
                case AspectBranch.Orchard:
                    // Open the petals around the moving heart, rather than
                    // around the stem below its last bend. Each petal is
                    // broadest across the cup, even on the puffer's flank.
                    int petals=small||fan||crystal?4:6;
                    float size=Min(w*1.24f,h*(small?.19f:.16f));
                    var foot=axis(.64f);
                    var heart=axis(.93f);
                    for(int i=0;i<petals;i++)
                    {
                        float scale=(i&1)==0?branch:outer;
                        if(scale<.035f)continue;
                        float a=2*PI*i/petals+phase;
                        var outwards=side*Cos(a)+along*Sin(a);
                        var tangent=along*Cos(a)-side*Sin(a);
                        var bend=heart+size*(outwards*.83f+up*.66f);
                        var rim=heart+size*(outwards*2.14f+up*(.28f+.32f*Cos(3*a)));
                        int first=mesh.Count;
                        mesh.Tube(t=>Vector3.Lerp(foot,Curve(foot,bend,rim,t),scale),
                            t=>new Vector2(1,.32f)*(scale*size*(.61f+.73f*t)*Pow(Max(0,Sin(PI*t)),.68f)),
                            t=>art.Paint(.32f+.53f*t),_=>skin,Finish.Enamel,small?6:10,8,tangent.normalized);
                        DetailRange(first,Detail.Back,phase,sway,.64f,Lerp(.64f,1,scale));
                    }
                    break;
                case AspectBranch.Briar:
                    for(int i=0;i<(crest?4:2);i++)
                    {
                        float s=(i&1)==0?1:-1;
                        BudAt(.26f+.147f*i,new(.18f*s,.11f,.03f),new(.32f*s,-.07f,.18f*sign),
                            .63f,i<2?branch:outer,Detail.Back,false,.17f);
                    }
                    break;
                case AspectBranch.Tempest:
                    BudAt(.19f,new(.41f,.24f,.26f),new(.14f,.06f,.63f),1.07f,branch,Detail.Back,true,.28f);
                    if(crest)BudAt(.41f,new(-.29f,.22f,.18f),new(-.23f,.07f,.48f),.93f,outer,Detail.BackFilm,true);
                    break;
                case AspectBranch.Lightning:
                    BudAt(.26f,new(.13f,.26f,-.28f),new(.45f,.64f,-.26f),.57f,branch,Detail.BackEdge);
                    if(!small)BudAt(.57f,new(-.19f,.07f,.18f),new(-.34f,.38f,.28f),.45f,outer,Detail.BackEdge);
                    break;
                case AspectBranch.Aurora:
                    BudAt(.18f,new(.44f,.04f,.66f),new(.26f,.37f,1.51f),1.13f,branch,Detail.BackFilm,true,.63f);
                    if(!small)BudAt(.53f,new(-.42f,.51f,.31f),new(-.13f,.27f,1.16f),.58f,outer,Detail.BackFilm,true,.71f);
                    break;
                case AspectBranch.Eclipse:
                    BudAt(.33f,new(.58f,.31f,.03f),new(.44f,-.19f,.39f),.51f,branch,Detail.Back,false,.09f);
                    if(crest)BudAt(.64f,new(.44f,.28f,.18f),new(.36f,-.21f,.34f),.33f,outer,Detail.BackEdge,false,.13f);
                    break;
                case AspectBranch.Daybreak:
                    for(int i=0;i<(crest?2:1);i++)
                        BudAt(.11f+.23f*i,new(.24f,.57f,0),new(.62f,.99f+.09f*n,.29f*(2*i-1)),
                            .51f,i==0?branch:outer,Detail.BackEdge,true,.54f);
                    break;
                case AspectBranch.Starfall:
                    BudAt(.17f,new(.23f,.19f,.49f),new(.25f,-.01f,1.41f),.37f,branch,Detail.BackEdge,false,.75f);
                    if(!small)BudAt(.61f,new(-.21f,.04f,.51f),new(-.25f,-.17f,1.37f),.29f,outer,Detail.BackFilm,false,.83f);
                    break;
            }
        }
    }
}
