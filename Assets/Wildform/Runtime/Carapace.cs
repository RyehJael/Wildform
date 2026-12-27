using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The same plate boundaries at every stage let an upgrade unfold around
        // the ribs in place. The coordinates are (across the arch, along the spine).
        void Carapace()
        {
            int from=mesh.Count;
            int stage=genes[Trait.Shell];
            bool sea=genes[Modifier.ShellProfile]==1;
            float growth=(stage-1)*.25f;
            float domeHeight=genes.Scale(Modifier.BackHeight);
            float spread=genes.Scale(Modifier.BackWidth);
            float span=stage switch { 1=>.36f, 2=>.54f, 3=>.72f, 4=>.88f, _=>1 };
            float arc=stage switch { 1=>.44f, 2=>.75f, 3=>1.10f, 4=>1.41f, _=>1.65f };
            float crown=stage switch { 1=>.049f, 2=>.146f, 3=>.297f, 4=>.48f, _=>.723f };
            float flare=(.051f+.231f*growth)*spread;
            float front=hasProfile?.012f:.046f;
            float back=Max(front+.17f,TailJoin()-.012f);
            float startZ=Slide(Lerp(front,back,.48f*(1-span)),Modifier.BackPosition);
            float endZ=Slide(Lerp(front,back,1-.52f*(1-span)),Modifier.BackPosition);
            if(sea)
            {
                arc*=.91f;
                flare*=1.41f;
                crown*=.43f;
            }
            bool manyLegs=InsectLegs || Has(Trait.Tentacles) || genes[Modifier.LegPairs]>2;
            bool crowded=genes.CanFly || Has(Trait.GillFrills) || HasLegs && HasSlot(Slot.Sides);
            if(crowded)
            {
                // Keep the hinge clear through an entire stroke when wings
                // or a second set of limbs already occupy both flanks.
                arc*=.397f;
                flare*=.45f;
            }
            else if(manyLegs)arc*=.63f;
            // The rounded shoulder of a paw sweeps through the space
            // normally occupied by the front of the bridge.
            else if(Has(Trait.Paws))arc*=.76f;
            crown*=domeHeight;
            bool infused=genes.AspectOf(Trait.Shell)!=Aspect.None;

            // Pull the corners back from the neck and forward from the tail.
            // The marginal plates turn up over the forelimbs and haunches.
            float Z(float u,float a)=>Lerp(startZ,endZ,u+a*a*(.083f-(sea?.258f:.194f)*u));
            float Arc(float u)
            {
                float shoulder=Rounded((u-.152f)/.16f);
                float hip=Rounded((u-.856f)/.185f);
                float opening=.045f*shoulder+(HasLegs?.078f:.045f)*hip;
                return arc*(.74f+.26f*Pow(Max(0,Sin(PI*u)),.55f)-growth*opening);
            }
            Vector3 Top(float u,float a,float relief)
            {
                float z=Z(u,a);
                float angle=a*Arc(u);
                var p=Surface(z,PI*.5f+angle);
                float arch=Max(0,Sin(PI*u));
                float taper=sea?1-.67f*u*u:1;
                float lateral=flare*(.46f+.89f*arch)*taper;
                float rise=crown*(.083f+.917f*Pow(arch,.66f));
                // A long body has a hollow waist and a pelvic crest. Bridge
                // those contours so the shell keeps one continuous vault.
                float ribs=growth*arch;
                lateral+=ribs*Max(0,width*CrossSection(z)-Abs(Surface(z,0).x));
                rise+=ribs*Max(0,AxisY(z)+height*CrossSection(z)-Surface(z,PI*.5f).y);
                float edge=infused?0:Ease(.77f,1,Abs(a));
                float scallop=.5f-.5f*Cos(20*PI*u);
                lateral+=edge*growth*(.063f+.045f*scallop);
                p.x-=Sin(angle)*(.032f+lateral+relief);
                p.y+=Cos(angle)*(.049f+rise+relief)+edge*growth*(.046f-.026f*scallop);
                return p;
            }

            // Paired plastron scutes stay inside the starter shield. A bridge
            // first emerges between the legs, then the plates meet at the keel.
            Vector3 Belly(float u,float a,float relief)
            {
                float v=Abs(a);
                // A row of legs occupies the space between fore and hind
                // sockets. Keep a narrow breastplate between those rows.
                float z=Lerp(startZ,endZ,.027f+.95f*u);
                if(stage<4)return Surface(z,PI*.5f+a*.31f)-Vector3.up*.114f;
                float bridge=manyLegs || crowded || Has(Trait.Paws)?0:Ease(.229f,.36f,u)*
                    (HasLegs?Ease(.574f,.494f,u):Ease(.683f,.561f,u));
                // Spreading the pillar legs leaves room for a wider breastplate.
                float breast=Has(Trait.Pillars)?.42f+.051f*Ease(.218f,.04f,u)+.043f*Ease(.84f,.978f,u):.224f;
                float opening=manyLegs || crowded?.28f:HasLegs?breast:.731f;
                // Turn the bridge into the inner face of the lip, including
                // on the shallower marine arch.
                float angle=a*Lerp(opening,PI-Arc(u)+(infused?.62f:.207f),bridge);
                float turn=1.5f*PI-angle;
                var p=Surface(z,turn);
                float reveal=stage==5?1:Ease(.39f,.75f,v)*(crowded || manyLegs?1:bridge);
                float lip=Ease(.006f,.057f,u)*Ease(.994f,.943f,u)*(1-Ease(.918f,1,v));
                float depth=Lerp(-.072f,.052f+bridge*v*v*flare*.513f+relief,reveal*lip);
                p.x-=Sin(angle)*depth;
                p.y-=Cos(angle)*depth;
                return p;
            }

            var socketCenter=Surface((startZ+endZ)*.5f,PI*.5f)-Vector3.up*.13f;
            bool underside=!crowded || !HasLegs;
            if(infused)
            {
                // This arch is only a guide. Reserve space inside the dome
                // for the depth of the leaves, ice, flames and other folds.
                var art=new ShellForm(genes,sea,crowded,(.49f+.59f*growth)*domeHeight*(sea?.77f:1));
                crown*=art.Vault;
                flare*=.8f;
                art.Fit((u,a)=>Top(u,a,0));
                ShellFlanks(art,Arc);
                if(underside)
                {
                    int bellyStart=mesh.Count;
                    ShellUnderbelly(art,Belly);
                    if(stage==5)plastron=(bellyStart,mesh.Count);
                }
                switch(art.Family)
                {
                    case Aspect.Fire: ShellFire(art);break;
                    case Aspect.Bloom: ShellGarden(art);break;
                    case Aspect.Frost: FrozenShell(art);break;
                    case Aspect.Storm: GaleShell(art);break;
                    default: ShellLight(art);break;
                }
                RecordBud(Trait.Shell,from,socketCenter);
                return;
            }

            var horn=Mix(Hex(sea?0x557a4d:0x865430),Colors.Accent,.18f);
            var shell=Mix(horn,Colors.Ink,.48f);
            var bone=Mix(Hex(0xe8bf79),Colors.Belly,.25f);
            var rim=Mix(shell,bone,.34f);
            float maturity=Ease(1,4,stage);
            float relief=(sea?.057f:.091f)*(.09f+.91f*growth);
            // Bevel each polygon from a raised center to a shared recessed seam.
            // Use identical subdivisions along every adjoining pair of edges.
            void Plate(bool lower,float lift,Color color,float definition,params Vector2[] outline)
            {
                const int steps=6,rings=8;
                int count=outline.Length*steps;
                Vector2 center=Vector2.zero;
                foreach(var corner in outline)center+=corner;
                center/=outline.Length;
                int Vertex(Vector2 at,float r)
                {
                    float h=lift*(1-.49f*r*r)*(1-Ease(.805f,1,r));
                    var p=lower?Belly(at.y,at.x,h):Top(at.y,at.x,h);
                    return mesh.Point(p,color,Backbone(p.z),Finish.Shell,r,definition,sea?-growth:growth);
                }
                int hub=Vertex(center,0);
                for(int k=1;k<=rings;k++)
                {
                    float r=k<=5?k*.16f:k==6?.907f:k==7?.966f:1;
                    int first=mesh.Count;
                    for(int j=0;j<count;j++)
                    {
                        int edge=j/steps;
                        var border=Vector2.Lerp(outline[edge],outline[(edge+1)%outline.Length],(j%steps)/(float)steps);
                        Vertex(Vector2.Lerp(center,border,r),r);
                    }
                    if(k>1)mesh.Band(first-count,count,!lower);
                    else for(int j=0;j<count;j++)
                    {
                        int next=first+(j+1)%count;
                        if(lower)mesh.Tri(hub,next,first+j);
                        else mesh.Tri(hub,first+j,next);
                    }
                }

                // Roll the free edge back into the skin. Its color and normal
                // break at the lip, without any open sheet seen from below.
                if(lower)return;
                int start=mesh.Count-count;
                for(int i=0;i<outline.Length;i++)
                {
                    var a=outline[i];
                    var b=outline[(i+1)%outline.Length];
                    if(!(a.x==b.x && Abs(a.x)==1 || a.y==b.y && (a.y==0 || a.y==1)))continue;
                    int first=mesh.Count;
                    for(int j=0;j<=steps;j++)
                    {
                        var uv=Vector2.Lerp(a,b,j/(float)steps);
                        var p=mesh.Position(start+(i*steps+j)%count);
                        float angle=PI*.5f+uv.x*Arc(uv.y);
                        var inner=Surface(p.z,angle)-new Vector3(Cos(angle),Sin(angle),0)*.024f;
                        var lip=p-Vector3.up*(.034f+.042f*growth);
                        var skin=Backbone(p.z);
                        mesh.Point(p,rim,skin,Finish.Enamel);
                        mesh.Point(lip,Mix(rim,bone,.41f),skin,Finish.Enamel);
                        mesh.Point(inner,Shade(shell,.54f),skin,Finish.Enamel);
                        if(j>0)mesh.Band(first+3*(j-1),3,false,false);
                    }
                }
            }

            // Five vertebrals interlock with four pairs of costals. The outer
            // row has smaller, closely spaced marginal scutes on both sides.
            const float side=.804f;
            Vector2 Spine(int i,int s)=>new(s*(i%2==0?.208f:.354f),i*.1f);
            Vector2 Rail(int i,int s)=>new(s*side,i*.1f);
            for(int i=0;i<10;i+=2)
            {
                Plate(false,relief,Mix(shell,horn,.14f+.09f*Cos(i)),.21f+.79f*Ease(1,3,stage),
                    Spine(i,-1),Spine(i,1),Spine(i+1,1),Spine(i+2,1),Spine(i+2,-1),Spine(i+1,-1));
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<4;i++)
                {
                    int lo=i==0?0:2*i+1, hi=i==3?10:2*i+3;
                    var points=new Vector2[2*(hi-lo+1)];
                    for(int j=lo;j<=hi;j++)
                    {
                        int index=s==1?hi-j:j-lo;
                        points[index]=Spine(j,s);
                        points[points.Length-1-index]=Rail(j,s);
                    }
                    Plate(false,.78f*relief,Mix(shell,horn,i%2==0?.36f:.23f),maturity,points);
                }
                for(int i=0;i<10;i++)
                {
                    int lo=s==1?i:i+1,hi=s==1?i+1:i;
                    Plate(false,relief*.43f,Mix(shell,rim,maturity*(.8f+.19f*Cos(3*i))),Ease(2,4,stage),
                        Rail(lo,s),new Vector2(s,lo*.1f),new Vector2(s,hi*.1f),Rail(hi,s));
                }
            }

            // Legs plus a second set of side attachments occupy both rows
            // of sockets. Keep the armor above the moving limbs in that case.
            if(underside)
            {
                int bellyStart=mesh.Count;
                for(int s=-1;s<=1;s+=2)
                for(int i=0;i<6;i++)
                {
                    float lo=(s==1?i:i+1)/6f,hi=(s==1?i+1:i)/6f;
                    Plate(true,.023f,Mix(bone,rim,.12f+.08f*Cos(i)),.69f,
                        new Vector2(0,lo),new Vector2(s,lo),new Vector2(s,hi),new Vector2(0,hi));
                }
                if(stage==5)plastron=(bellyStart,mesh.Count);
            }

            Vector3 Dome(float t,float a)=>Top(t,a,relief*.49f);
            if(Has(Branch.ThornShell))
            {
                float strength=L(Branch.ThornShell);
                int rows=2+genes[Branch.ThornShell];
                for(int row=0;row<rows;row++)
                for(int col=-1;col<=1;col++)
                {
                    float u=(row+1f)/(rows+1);
                    float lateral=col*.48f;
                    var socket=Dome(u,lateral);
                    var outward=new Vector3(-lateral,.979f,.184f).normalized;
                    float extent=(.194f+.364f*strength)*(1-.215f*Abs(col))*(.78f+.26f*Sin(PI*u));
                    Vector3 point=socket+outward*extent;
                    float r=Min(.136f,(endZ-startZ)/(rows+1)*.393f);
                    mesh.Oval(socket,Vector3.one*(r*1.13f),Colors.Ink,Backbone(socket.z),Finish.Enamel);
                    mesh.Stem(socket,socket+outward*extent*.63f,point+Vector3.forward*.112f,
                        r,0,Mix(Colors.Ink,Gold,.37f),Bone,Backbone(socket.z),Finish.Enamel,11,11);
                }
            }
            if(Has(Branch.ScuteShell))
            {
                float strength=L(Branch.ScuteShell);
                int rows=3+genes[Branch.ScuteShell];
                for(int row=0;row<rows;row++)
                {
                    float f=(row+.5f)/rows;
                    float reach=.462f+.42f*strength;
                    Color edge=Mix(Colors.Belly,Gold,.67f);
                    mesh.Tube(t=>{
                        float a=2*t-1;
                        float u=f+(.257f-.47f*Abs(a))/rows;
                        var center=Dome(u,a*reach);
                        return center+Vector3.up*(.021f+.033f*strength)*(1-a*a);
                    },t=>new Vector2((endZ-startZ)*.549f/rows,.058f+.108f*strength)*
                        Pow(Clamp01(Sin(t*PI)),.41f),_=>shell,t=>Backbone(Dome(f,(2*t-1)*reach).z),Finish.Enamel,
                        32,18,Vector3.forward,0,(t,a)=>Mix(shell,edge,.72f*Ease(.45f,.98f,Cos(a))));
                }
            }
            RecordBud(Trait.Shell,from,socketCenter);
        }
    }
}
