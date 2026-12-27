using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The cut is sampled in the tail's own frame. Its four values are
        // relief, rake along the spine, lateral bend and breadth. The same
        // rhythm passes through the keel, its flanking scales and the blade.
        static Vector4 TailCut(TailArt art,float t,float cycle)
        {
            float s=art.Strength;
            float theta=2*PI*cycle;
            float wave=Sin(theta),roll=Cos(theta);
            float slow=Sin(theta*.47f),longWave=Cos(theta*.31f);
            float r=Repeat(cycle,1);
            float crest=.5f-.5f*roll;
            float prism=1-Abs(2*r-1);
            float ramp=r<.72f?r/.72f:(1-r)/.28f;
            float flare=ramp*ramp;
            float swirl=Sin(theta+.9f*slow);
            var cut=art.Family switch {
                Aspect.Fire  =>new Vector4(.43f+1.13f*flare,.41f+.34f*ramp,.17f*swirl,.82f+.23f*crest),
                Aspect.Frost =>new Vector4(.43f+1.11f*Min(1,prism*1.61f),.14f+.27f*prism,.09f*slow,.78f+.32f*prism),
                Aspect.Bloom =>new Vector4(.41f+.86f*crest,.47f+.21f*wave,.27f*slow,1.12f+.24f*swirl),
                Aspect.Storm =>new Vector4(.79f+.49f*swirl,.36f+.48f*wave,.24f*roll,1+.21f*slow),
                Aspect.Moon  =>new Vector4(.86f+.36f*slow,.29f-.32f*longWave,.17f*swirl+.24f*longWave,.94f+.23f*slow),
                _            =>new Vector4(.52f+.78f*ramp,.63f-.18f*prism,.08f*slow,.9f+.24f*prism)
            };
            // Young scales sit flush at the dock. Their profile changes
            // from a soft seam to a folded edge as the power moves forward.
            cut=Vector4.Lerp(new Vector4(.34f+.25f*crest,.16f,0,.68f),cut,s);
            if(art.Path==AspectBranch.None)return cut;
            float split=Abs(Sin(theta+.6f*roll));
            float zig=PingPong(2*cycle+.21f,1)*2-1;
            var special=art.Path switch {
                // Long recurved barbs versus broad basalt facets with
                // narrow, deeply recessed joins between adjacent plates.
                AspectBranch.Phoenix  =>new Vector4(.37f+1.56f*flare+.38f*split,.86f+.47f*swirl,.32f*slow,1.19f-.46f*flare),
                AspectBranch.Caldera  =>new Vector4(.24f+Min(1,3.4f*prism),.11f+.21f*zig,.12f*zig,1.31f-.19f*split),
                AspectBranch.Glacier  =>new Vector4(.83f+Min(.94f,prism*1.33f)+.17f*zig,.39f+.27f*prism,.14f*zig,1.28f-.32f*prism),
                AspectBranch.Snowfall =>new Vector4(.71f+.23f*wave+.18f*slow,.23f-.34f*slow,.37f*longWave,1.35f+.24f*roll),
                // Round cupped layers turn back at the lip. Thin woody
                // keels instead climb into raked thorns at each node.
                AspectBranch.Orchard  =>new Vector4(.47f+.94f*Sqrt(crest),.79f-.53f*wave,.39f*slow,1.18f+.42f*crest),
                AspectBranch.Briar    =>new Vector4(.44f+1.72f*flare*flare,-.68f+.41f*slow,.26f*zig,.73f+.23f*prism),
                AspectBranch.Tempest  =>new Vector4(.91f+.47f*swirl+.32f*longWave,.77f+wave*.59f,.48f*slow,1.24f-.31f*roll),
                AspectBranch.Lightning=>new Vector4(.46f+1.19f*prism+.28f*zig,.71f-.49f*zig,.36f*zig,.74f+.31f*prism),
                AspectBranch.Aurora   =>new Vector4(1.08f+.49f*slow+.24f*swirl,.41f+.79f*slow,.51f*longWave+.24f*wave,1+.34f*slow),
                AspectBranch.Eclipse  =>new Vector4(.51f+1.41f*flare+.23f*swirl,.63f-.87f*swirl,.48f*slow,.66f+.31f*wave),
                AspectBranch.Daybreak =>new Vector4(.73f+.56f*crest+.36f*slow,.92f-.27f*roll,.24f*slow,1.27f+.21f*swirl),
                _                     =>new Vector4(.42f+1.05f*Pow(ramp,.68f),1.21f+.36f*slow,.21f*swirl,.86f-.31f*wave)
            };
            return Vector4.Lerp(cut,special,art.At(t));
        }

        // The spade is part of the loft itself. Shifting its shoulder and
        // bevel changes the trailing edge of the same meridians on a lash.
        static Vector2 CarvedSpade(float t,float rank,bool raised,TailArt art)
        {
            float core=(.087f+.397f*Pow(1-t,1.59f))*Min(1,(1-t)/.215f);
            float blade=Ease(.61f,.78f,t)*Pow(Clamp01((1-t)/.149f),.72f);
            return new Vector2(core+.09f*blade*art.Strength,core)*(raised?.82f+.18f*t:1);
        }

        // The keel runs continuously over the actual skinned shaft. Its
        // underside stays inside that shaft even on the most fluted cuts.
        void TailRidges(Trait kind,Func<float,Vector3> path,Func<float,Vector2> size,float blend,int sides,float length)
        {
            var art=new TailArt(genes,kind);
            bool thick=kind==Trait.Tail,blade=kind==Trait.SpadeTail;
            bool paddle=Has(Branch.PaddleTail);
            float armored=L(Branch.RidgeArmor)+L(Branch.KitePlates)+L(Branch.PaddleTail);
            float thickEnd=Has(Branch.ClubTail)?.645f:1;
            float stop=Has(Branch.Rattle)?.856f-.227f*L(Branch.Rattle):
                Has(Branch.Stinger)?.947f:thickEnd;
            float rank=L(kind);
            float s=art.Strength;
            float strength=art.Path==AspectBranch.None?s:1+art.Power;
            int lobes=Clamp(RoundToInt(length*(blade?1.73f:thick?1.92f:2.49f)*stop),4,13);
            int rings=Max(72,lobes*16);
            const int facets=12;
            // Guard hairs on a thick brush overlap in two courses. The
            // lower course curls beneath the upper one. A club, a spear
            // and a paddle have hard exposed flanks instead.
            bool brush=thick && armored==0 && !Has(Branch.SpikedTail) &&
                !Has(Branch.SpearTail) && !Has(Branch.ClubTail);
            int courses=brush?2:1;
            for(int row=-courses;row<=courses;row++)
            {
                bool dorsal=row==0;
                bool guard=Abs(row)==2;
                float from=.029f+.074f*Abs(row);
                float to=stop*(dorsal?.996f:guard?.947f:.981f);
                int first=mesh.Count;
                float seed=Repeat((row+1)*.417f,1);
                for(int i=0;i<=rings;i++)
                {
                    float u=i/(float)rings;
                    float t=Lerp(from,to,u);
                    float shoulder=blade?Ease(.58f,.82f,t):0;
                    float end=Ease(brush?.79f:.89f,1,u);
                    float opening=Ease(.93f-.89f*s,1.19f-.76f*s,t);
                    float emerge=Ease(0,.19f,u)*(1-end);
                    float growth=emerge*(.17f+.83f*opening)*(.44f+.56f*s);
                    float phase=lobes*u+.077f*strength*Sin(6*u+seed)+seed;
                    var cut=TailCut(art,t,phase);
                    float baseAngle=dorsal?0:row*(thick?.982f:1.04f);
                    if(brush)
                        baseAngle*=.72f+.26f*Ease(.18f,.84f,u)+.105f*cut.y;
                    else if(armored>0 && thick)baseAngle*=1.23f;
                    // Fine lateral tracks meet the whip's midline. On
                    // the spade they open over the faces of the blade.
                    if(kind==Trait.TaperTail)
                        baseAngle*=1-.58f*Ease(.31f,.96f,u);
                    baseAngle=Lerp(baseAngle,row*PI*.5f,shoulder);
                    float angle=baseAngle+cut.z*emerge*(dorsal?.58f:.46f)*(1-.91f*shoulder);
                    var skin=Chain(tail,Ease(0,.29f,t)*t);
                    // Transport the raised folds along the smooth spine. A
                    // facet of a wrinkled meridian can face back towards the
                    // rump. Using that face normal for relief folds taller
                    // quills through each other as the tail bends.
                    var axis=(path(Min(1,t+.04f))-path(Max(0,t-.04f))).normalized;
                    var up=Vector3.Cross(axis,Vector3.right).normalized;
                    var normal=up*Cos(angle)+Vector3.Cross(up,axis)*Sin(angle);
                    float radius=Vector3.Distance(TailSurface(t,angle),TailSurface(t,angle+PI))*.5f;
                    float girth=Min(.57f,radius);
                    float height=thick?girth*(armored>0?.34f:.63f):blade?.18f+.064f*rank:girth*.85f;
                    if(!dorsal)height*=guard?.34f:thick?.54f:.36f;
                    height=Lerp(height,dorsal?.068f:.057f,shoulder);
                    if(paddle && !dorsal)height=Min(height,.058f);
                    // Low raised seams underneath the separate, larger folds.
                    height*=blade?.21f:armored>0?.82f:kind==Trait.TaperTail?.35f:.52f;
                    float rise=height*growth*cut.x;
                    float draw=Min(height,(brush?.21f:.29f)*length/lobes)*growth*cut.y;
                    float width=(brush?.41f:thick?.32f:blade?.477f:.372f)*cut.w*(.41f+.59f*s)*Sqrt(emerge);
                    // A sunlit whip raises its dorsal seam into a single
                    // scalloped sail. Storm turns both flanks into competing
                    // waves with long, open crests over the narrow spine.
                    if(kind==Trait.TaperTail && art.Family==Aspect.Sun && dorsal)
                    {
                        float rim=Pow(Abs(Sin(6*PI*u)),.72f);
                        float crest=Lerp(.69f+.31f*rim,art.Path==AspectBranch.Daybreak?
                            1.19f+.23f*rim:Pow(u,1.54f)*(.17f+1.93f*rim),art.At(t));
                        float fin=growth*Min(.49f,.16f*length)*s*Sin(PI*u);
                        rise+=fin*crest;
                        draw+=fin*(u-.29f)*1.22f;
                        width*=1.24f;
                    }
                    if(kind==Trait.TaperTail && art.Family==Aspect.Storm && !dorsal)
                    {
                        float wave=Sin(PI*3*u+.88f*row);
                        float edge=art.Path==AspectBranch.Tempest?1.58f*wave:
                            2*PingPong(4*u-.23f*row,1)-1;
                        float crest=Lerp(wave,edge,art.At(t));
                        float fin=growth*Min(.42f,.13f*length)*s*Sin(PI*u);
                        rise+=fin*(.76f+.68f*crest);
                        draw+=fin*(.88f+.26f*wave);
                        width*=1.47f;
                    }
                    float socket=Min(girth*.141f,.028f);
                    float dye=Max(art.RootDye(t),.16f+.84f*Min(1,growth*2));
                    int ring=mesh.Count;
                    for(int j=0;j<facets;j++)
                    {
                        float phi=2*PI*j/facets;
                        float x=Cos(phi),y=Sin(phi);
                        float rim=Max(0,y);
                        float keel=Pow(rim,4);
                        float fold=rim*Lerp(keel,1,brush?.74f:blade?.33f:.49f);
                        float pleat=Sin(PI*rim);
                        float a=angle+width*x*(1+.17f*rim*s)+.12f*cut.z*pleat*emerge;
                        var at=TailSurface(t,a);
                        float rake=brush?draw+.43f*height*growth:draw;
                        var v=at+normal*(rise*fold-socket*(1-.87f*rim))+axis*(rake*rim*rim);
                        float vein=Pow(rim,10);
                        float light=.17f+.33f*rim+.16f*cut.x+.19f*vein;
                        var tint=art.Paint(light);
                        var coat=Mix(Colors.Base,Colors.Accent,.73f*t);
                        mesh.Point(v,Mix(coat,tint,dye),skin,Finish.Enamel,x,y,u);
                    }
                    if(i>0)mesh.Band(ring-facets,facets);
                }
                DetailRange(first,Detail.TailRidge,seed,0,from,to);
                Bud(kind,first,path((from+to)*.5f));
            }
            if(!Has(Branch.SpikedTail) && !Has(Branch.SpearTail) && !Has(Branch.ClubTail) &&
                !Has(Branch.Stinger) && !Has(Branch.Rattle) && !Has(Branch.ElongatedTail) && !Has(Branch.PaddleTail))
                SculptMantle(kind,art,path,stop,armored>0);
            if(BrushCoverage>0)TailBrush(path,size,BrushCoverage,(10+genes[Modifier.TuftSize])*.1f,blend);
            if(thick)
            {
                TailArmor(length);
                if(Has(Branch.SpearTail))Thagomizer(path,size,L(Branch.SpearTail),true);
                else if(Has(Branch.SpikedTail))Thagomizer(path,size,L(Branch.SpikedTail));
                else if(Has(Branch.ClubTail))Osteoderms(path,size,L(Branch.ClubTail));
            }
            if(Has(Branch.Stinger))VenomSpur(path,size,L(Branch.Stinger));
            else if(Has(Branch.Rattle))KeratinRattle(path,L(Branch.Rattle));
        }

        // Rake the whole plate or horn from its original sockets. A spear
        // follows its own lateral trajectory, a kite rises on its old foot,
        // and the scorpion's lancet still curls forward over the back.
        void CarvedHorn(TailArt art,Func<float,Vector3> path,Vector3 across,
            Func<float,Vector2> size,Skin skin,float station,float seed,float breadth)
        {
            const int rings=28,facets=16;
            int first=mesh.Count;
            var axis=(path(.005f)-path(0)).normalized;
            var flat=Vector3.ProjectOnPlane(across,axis).normalized;
            var edge=Vector3.Cross(axis,flat);
            float s=art.Strength;
            float energy=s*(.19f+.81f*Ease(.87f-.88f*s,1.03f-.71f*s,station));
            float u=Repeat(seed*.3521f,1);
            var heel=TailCut(art,station,u);
            Vector4 Profile(float v)=>TailCut(art,station,u+.89f*v);
            Vector3 Shape(float v)
            {
                var cut=Profile(v);
                float bow=Sin(PI*v);
                float x=heel.y*v*v+.27f*bow*(cut.x-.97f);
                float y=.41f*bow*cut.z+.57f*heel.z*v;
                return path(v)+(flat*x+edge*y)*(breadth*energy);
            }
            Vector2 Span(float v)
            {
                var cut=Profile(v);
                float cuff=1-Ease(.09f,.23f,v);
                float degree=energy*(1-.83f*cuff);
                return Vector2.Scale(size(v),new Vector2(
                    Lerp(1,.47f*cut.x+.79f*cut.w,degree),
                    Lerp(1,.37f*cut.x+.53f*cut.w,degree)));
            }
            Color Paint(float v,float a)
            {
                float flute=Pow(Abs(Cos(3*a+heel.z*Sin(3*v))),6);
                float bright=Ease(.13f,.88f,v+.17f*flute);
                var tint=art.Paint(.1f+.74f*bright+.16f*flute);
                var baseInk=Mix(Colors.Ink,Colors.Belly,Ease(.14f,.61f,v));
                return Mix(baseInk,tint,.21f+.79f*Ease(.94f-energy,1.21f-energy,v));
            }
            mesh.Tube(Shape,Span,_=>art.Ink,_=>skin,Finish.Enamel,rings,facets,across,.037f*s,Paint);
            DetailRange(first,Detail.TailBlade,u,0,station,Min(1,station+.13f));
        }

        // Each scale hugs the curved meridians of the blade. The central
        // fold rises as the edges recede, with no separate cap to detach.
        void CarvedScute(TailArt art,float at,float lane,float span,float width,float height,int row,int column)
        {
            const int rings=13,sides=12;
            int first=mesh.Count;
            float seed=Repeat(.471f*row+.201f*column,1);
            float energy=art.Strength*(.14f+.86f*Ease(.96f-.92f*art.Strength,1.22f-.87f*art.Strength,at));
            float line=.43f*seed;
            var heel=TailCut(art,at,line+.55f);
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float u=at+(t-.5f)*span;
                var cut=TailCut(art,u,line+.82f*t);
                float cover=Pow(Clamp01(Sin(t*PI)),.46f);
                float w=width*cover*Lerp(1,cut.w,energy);
                float angle=lane+cut.z*width*cover;
                var normal=PlateNormal(TailSurface,u,angle);
                var skin=Chain(tail,Ease(0,.29f,u)*u);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=2*PI*j/sides;
                    float x=Cos(phi),y=Sin(phi);
                    float keel=Max(0,y);
                    float h=cover*keel*(.49f+.51f*Pow(keel,4));
                    float relief=height*h*(.74f+.44f*t)*Lerp(1,cut.x+.37f,energy);
                    float p=u+span*.18f*h*heel.y;
                    var point=TailSurface(p,angle+x*w)+normal*(relief-.021f);
                    var scale=art.Paint(.12f+.24f*cover+.43f*h+.21f*t);
                    var natural=Mix(Colors.Ink,Colors.Base,.33f+.46f*h);
                    mesh.Point(point,Mix(natural,scale,.26f+.74f*energy),skin,Finish.Enamel,x,y,t);
                }
                if(i>0)mesh.Band(start-sides,sides);
            }
            DetailRange(first,Detail.TailScale,seed,0,at-.5f*span,at+.5f*span);
        }
    }
}
