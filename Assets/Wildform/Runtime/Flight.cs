using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly int[] elbows=new int[2], wrists=new int[2];
        readonly int[] upperPanels=new int[2], forePanels=new int[2];
        const int WingArmSides=24;
        float spanScale=1;

        // Stretch the open surface, its markings and its hinges in the same
        // span direction. Keep the chord, rib attachments and socket in place.
        void ExtendWing(int side,int first)
        {
            spanScale=genes.Scale(Proportion.Wingspan);
            float chord=genes.Scale(Modifier.WingWidth);
            float sweep=genes[Modifier.WingSweep]*.033f;
            if(spanScale==1 && chord==1 && sweep==0)return;
            int hinge=wings[side];
            var seat=pivots[hinge];
            float angle=Has(Trait.MothWings)?0:42*Deg2Rad;
            var axis=new Vector3((2*side-1)*Cos(angle),Sin(angle),0);
            Vector3 Extend(Vector3 point,float weight)
            {
                float along=Max(0,Vector3.Dot(point-seat,axis));
                float free=Ease(0,.71f,along);
                point.z+=weight*free*((point.z-seat.z)*(chord-1)+sweep*along*Sqrt(spanScale));
                return point+axis*(along*(spanScale-1)*weight);
            }
            for(int i=first;i<mesh.Count;i++)
            {
                var skin=mesh.WeightAt(i);
                float wing=(skin.boneIndex0>=hinge?skin.weight0:0)+(skin.boneIndex1>=hinge?skin.weight1:0);
                mesh.SetPosition(i,Extend(mesh.Position(i),wing));
            }
            for(int i=hinge+1;i<pivots.Count;i++)
                pivots[i]=Extend(pivots[i],1);
        }

        float WingSize()
        {
            bool web=Has(Trait.BatWings);
            float rank=wingMaturity;
            float scale=(.312f+.745f*rank)*(1+.09f*L(Trait.Bulk)+.083f*L(Trait.Length));
            return scale*(1-.293f*L(Trait.Sinuous))*(web?1+.166f*rank:1);
        }

        // A short thorax can put the folded wing over the fan's root.
        // Reserve space between the shoulder blade and pelvis before fitting
        // either joint. Allow body length upgrades to lengthen even that span.
        float WingAndTailRoom(float length)
        {
            // The long upper arm occupies most of the front flank. Give a
            // second set of limbs enough rib cage to sit above the haunch.
            if(HasSlot(Slot.Sides))length+=.305f*L(Branch.KnuckleWalk);
            if(!Has(Trait.SpiritTails) || !(Has(Trait.Wings)||Has(Trait.BatWings)))return length;
            float fan=Ease(.18f,.94f,L(Trait.SpiritTails));
            float setback=(Has(Trait.FanEars)?.237f:0)+(Has(Trait.FlowMane)?.184f:0);
            // A narrow rib cage brings the two wrists closer to the tail
            // fan during the downstroke. Move the fan beyond that sweep.
            setback+=.76f*L(Trait.DiscBody)*WingSize();
            // Small wings fold against the thickest part of a long brush.
            // Include the fan's reach even at the first wing rank.
            float seat=fan*(Max(.39f*BrushLength,1.047f*WingSize())+setback);
            return Max(length,seat+.27f*length);
        }

        // A three-link skeleton for both flight surfaces. Fit the socket on
        // the thorax first, then measure the bones in undistorted model units.
        void FlightRig()
        {
            bool web=Has(Trait.BatWings);
            var part=web?Trait.BatWings:Trait.Wings;
            bool sail=Has(Branch.SailWings);
            float size=WingSize();
            if(Has(Branch.HoverWings))size*=.58f+.094f*L(Branch.HoverWings);
            float z=Min(rump+.075f,.298f+.052f*stretch+(Has(Trait.FanEars)?.237f:0));
            bool ridge=Has(Trait.Shell)||Has(Trait.DorsalFin)||Has(Trait.Plates)||
                Has(Trait.Quills)||Has(Trait.VeilFins);
            float angle=ridge?.459f:HasLegs && !Has(Trait.Stilts)?.932f:.758f;
            float slender=Max(L(Trait.Segmented),L(Trait.DiscBody));
            if(Has(Trait.Spines))angle=Lerp(angle,.38f,slender);
            if(Has(Trait.FlowMane))z=Min(z+.184f,rump+.093f);
            if(!web && Has(Branch.KnuckleWalk))
            {
                float ape=L(Branch.KnuckleWalk);
                z=Lerp(z,Max(z,Min(1.16f,rump-.08f)),ape);
                angle=Lerp(angle,1.136f,ape);
            }
            z=Slide(z,Modifier.WingPosition);
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                var seat=Reshape(Surface(z,s>0?angle:PI-angle));
                // On very thin torsos keep the upper arm's inner surface
                // embedded in the flank without crossing the spinal ridge.
                if(Has(Trait.Spines) || Has(Trait.Quills))seat.x+=s*.11f*slender*size;
                Vector3 At(float x,float y,float depth)=>seat+new Vector3(s*x,y,depth)*size;
                var root=At(Has(Trait.Spines)?-.021f:ridge?-.044f:-.112f,-.084f,.063f);
                var elbow=web?At(.966f,.791f,.746f):At(.884f,.826f,.547f);
                var wrist=web?At(1.86f,2.026f,.316f):At(1.991f,1.837f,.098f);
                if(sail)
                {
                    elbow=At(.948f,.851f,.356f);
                    wrist=At(1.91f,1.738f,-.239f);
                }
                int first=mesh.Count;
                wings[i]=Joint("Wing root "+i,seat,body);
                elbows[i]=Joint("Wing elbow "+i,elbow,wings[i]);
                wrists[i]=Joint("Wing wrist "+i,wrist,elbows[i]);
                wingTips[i]=Joint("Wing fan "+i,wrist,wrists[i]);
                // Let the trailing surface gather without scaling the
                // skeleton or pulling the wrist away from its hinge.
                upperPanels[i]=Joint("Upper wing panel "+i,seat,wings[i]);
                forePanels[i]=Joint("Forewing panel "+i,elbow,elbows[i]);
                Vector3 Leading(float t) => t<.45f ?
                    Curve(root,At(.36f,.293f,.114f),elbow,t/.45f) :
                    Curve(elbow,Vector3.Lerp(elbow,wrist,.47f)+new Vector3(-s*.176f,.091f,-.149f)*size,wrist,(t-.45f)/.55f);
                Color baseColor=Has(Trait.RaptorFeet)?Colors.Belly:Colors.Base;
                Vector2 Muscle(float t)
                {
                    float deltoid=Exp(-Pow((t-.125f)/.104f,2));
                    float elbowPad=Exp(-Pow((t-.461f)/.084f,2));
                    float forearm=Exp(-Pow((t-.592f)/.159f,2));
                    float wristPad=Exp(-Pow((t-.973f)/.097f,2));
                    float bone=.054f+.031f*wristPad;
                    float tissue=(web?.172f:.123f)*Pow(1-t,1.609f)+.045f*elbowPad+.044f*forearm;
                    return size*(sail?.791f:1)*new Vector2(bone+tissue+.079f*deltoid,.87f*(bone+tissue)+.054f*deltoid);
                }
                var art=new WingArt(genes,part);
                Color Arm(float t)
                {
                    var hide=Mix(baseColor,web?Colors.Ink:Colors.Accent,.694f*t);
                    if(art.Family==Aspect.None)return hide;
                    return Mix(hide,art.Paint(.15f+.26f*t),Power(part)*Ease(.02f,.51f,t));
                }
                mesh.Tube(Leading,Muscle,Arm,
                    t=>WingWeight(i,t),web?Finish.Leg:Finish.Satin,37,WingArmSides,Vector3.forward);
                if(art.Family!=Aspect.None)DetailRange(first,Detail.FlightLine);
                BlendLimb(first,first+7*WingArmSides,.19f);
                if(sail) SailWing(i,s,z,angle,seat,size,Leading);
                else if(web) MembraneWing(i,s,z,angle,seat,size,Leading);
                else FlightFeathers(i,s,seat,size,Leading,first);
                ExtendWing(i,first);
                Bud(part,first,seat);
            }
        }

        Skin WingWeight(int i,float t)
        {
            if(t<.238f)return new Skin(body,upperPanels[i],Ease(.046f,.238f,t));
            if(t<.71f)return new Skin(upperPanels[i],forePanels[i],Ease(.276f,.569f,t));
            return new Skin(forePanels[i],wingTips[i],Ease(.71f,1.03f,t));
        }

        void FlightFeathers(int i,int s,Vector3 seat,float scale,System.Func<float,Vector3> leading,int first)
        {
            var folded=new FoldedWing(this,s,seat,scale,first);
            var art=new WingArt(genes,Trait.Wings);
            bool enchanted=art.Family!=Aspect.None;
            bool fire=Has(Trait.Fire);
            bool pale=Has(Trait.RaptorFeet);
            bool hover=Has(Branch.HoverWings);
            float display=wingDisplay;
            float soar=L(Branch.SoaringWings), sun=L(Branch.SunWings);
            Color coverts=pale?Colors.Belly:Mix(Colors.Base,Colors.Accent,.387f);
            Color middle=fire?Hex(0xd52e16):Mix(Colors.Base,Colors.Ink,.392f);
            Color tips=fire?Hex(0xffc52e):Mix(Colors.Ink,Hex(0x2f211e),.524f);
            Color trim=hover?Mix(Colors.Glow,Hex(0x8fffe4),.53f):
                (fire || sun>0)?Hex(0xffef9e):Mix(Colors.Belly,Gold,.38f);
            Vector3 At(float x,float y,float z)=>seat+new Vector3(x*s,y,z)*scale;
            // From the innermost secondary out to the slotted primary tips.
            // Feather length and splay change at the wrist.
            Vector3 Edge(float u)
            {
                float hand=Ease(.426f,.998f,u);
                float spread=Sin(PI*u);
                if(hover)
                {
                    float span=L(Branch.HoverWings);
                    // A continuous leading edge and a pointed, swept set of
                    // tightly overlapping primaries with a narrow trailing edge.
                    float blade=display*Pow(Max(0,u),3);
                    return At(.18f+u*(3.16f+.86f*span)+.28f*spread+.44f*blade,
                        .05f+u*(2.34f+.91f*span)-.16f*spread+.49f*blade,
                        .91f+.58f*spread-.68f*Pow(u,4)+display*.24f*spread-.16f*blade);
                }
                // Full secondaries round out the back of the fan. The
                // outermost primaries curl upward and sweep forward.
                float plume=display*hand;
                return At(.212f+3.59f*u+.782f*spread+.394f*Sin(PI*hand)+.37f*plume,
                    .129f+1.042f*u+1.573f*hand+.544f*Pow(u,8)+.61f*plume*hand,
                    1.242f+.641f*spread-.543f*hand+.144f*Sin(PI*u*2.77f)
                    +display*.44f*spread-.32f*plume*hand);
            }
            Vector3 Base(float u)=>leading(.076f+.924f*(1-Pow(1-u,1.327f)));
            // Scapulars wrap over the shoulder and flow into lesser coverts.
            // Grow from both faces so the underside isn't a bare upper arm.
            for(int face=-1;face<=1;face+=2)
            for(int row=0;row<3;row++)
            for(int j=0;j<14;j++)
            {
                float u=(j+.233f*row)/14;
                float f=.056f+.907f*u;
                float reach=1-.268f*row;
                float size=.247f-.054f*u-.021f*row;
                var normal=new Vector3(s*.38f,-.184f,-.953f).normalized*face;
                var a=leading(f);
                var axis=(leading(f+.013f)-leading(f-.013f)).normalized;
                var travel=new Vector3(s*(.315f+.137f*u),-.146f+.046f*u,.56f)*reach;
                var b=a+scale*(normal*(.327f-.116f*u)+travel*.309f);
                var c=a+scale*(normal*(.318f-.099f*u)+travel*.512f);
                var d=a+scale*(normal*(.201f-.021f*u)+travel);
                var baseTint=Mix(coverts,middle,.087f+.293f*u);
                Color edgeTint=pale?Mix(Colors.Belly,Colors.Base,u):Mix(Colors.Base,Gold,.253f);
                Vector3 Scapular(float t)=>Curve(a,b,c,d,t);
                Color Tint(float t)=>Mix(baseTint,edgeTint,Ease(.48f,1,t)*.61f);
                Skin Bind(float t)=>WingWeight(i,f+.027f*t);
                if(enchanted)
                    Pinion(art,folded,j,-1-row,u,size*scale,scale,axis,Scapular,Bind,Tint);
                else
                    mesh.Tube(Scapular,t=>new Vector2(size,.063f)*scale*Pow(Clamp01(Sin(PI*t)),.462f),
                        Tint,Bind,Finish.Feather,10,8,axis);
                folded.Coverts(row,u,face);
            }
            // Marginal coverts fold over the leading edge of the humerus.
            for(int row=0;row<3;row++)
            for(int j=0;j<12;j++)
            {
                float u=(j+.23f*row)/12;
                float start=.024f+.879f*u;
                Vector3 Feather(float t)
                {
                    float f=start+.233f*t;
                    var p=leading(Min(1,f));
                    p+=new Vector3(s*.612f,.71f,.077f)*scale*Max(0,f-1);
                    var offset=new Vector3(s*(.091f-.084f*row),.125f*row-.114f,-.235f+.06f*u);
                    return p+scale*offset*Sin(2.409f*t)+new Vector3(.117f*s,.096f,.106f)*scale*t*t;
                }
                var under=Mix(coverts,middle,.238f+.203f*u);
                Color Tint(float t)=>Mix(under,coverts,.634f*t);
                Skin Bind(float t)=>WingWeight(i,start+.233f*t);
                if(enchanted)
                    Pinion(art,folded,j,-4-row,u,.148f*scale,scale,new Vector3(-s,1,0),Feather,Bind,Tint);
                else
                    mesh.Tube(Feather,t=>new Vector2(.148f,.063f)*scale*Pow(Clamp01(Sin(t*PI)),.583f),
                        Tint,Bind,Finish.Feather,12,9,new Vector3(-s,1,0));
                folded.Marginals(row,u);
            }
            for(int row=0;row<4+genes[Modifier.FeatherLayers];row++)
            {
                int count=row switch {0=>19,1=>19,2=>16,_=>14};
                float length=row switch {0=>1,1=>.724f,2=>.53f,_=>.346f*Pow(.78f,row-3)};
                float width=(row==0?.232f:.242f-.021f*row)*scale*(1+.124f*display);
                for(int j=0;j<count;j++)
                {
                    float u=(j+.283f*(row%2))/(count-1+.283f*(row%2));
                    float t0=.076f+.924f*(1-Pow(1-u,1.327f));
                    float hand=Ease(.374f,.838f,u);
                    var start=Base(u);
                    var end=Edge(u)+scale*new Vector3(s*.096f,.044f,.048f)*hand*Sin(j*2.661f);
                    if(row==0 && !hover)
                    {
                        float crown=Sin(PI*hand);
                        float flute=j%2==0?1:-.38f;
                        float rise=display*hand*(.41f*crown+.24f*flute*(1-sun));
                        end+=scale*new Vector3(s*.68f*rise,.59f*rise,.32f*display*crown);
                    }
                    if(soar>0)end+=scale*hand*(.21f+soar)*new Vector3(s*.87f,.682f,-.105f);
                    if(sun>0 && row==0)
                    {
                        float ray=(.146f+.574f*sun)*Ease(.27f,.79f,u)*(j%2==0?1:.157f);
                        end+=scale*ray*new Vector3(s*.672f,.622f,.241f);
                    }
                    if(genes.HasChanges(Modifier.FeatherLength))
                    {
                        float primary=genes.Scale(Modifier.FeatherLength);
                        end=start+(end-start)*Lerp(1,primary,row==0?.57f+.43f*hand:.36f);
                    }
                    var across=Vector3.Lerp(Base(Clamp01(u+.02f))-Base(Clamp01(u-.02f)),
                        Edge(u+.02f)-Edge(u-.02f),length);
                    var up=Vector3.Cross(end-start,across).normalized*s;
                    if(up.y<0)up=-up;
                    var p=start-up*.027f;
                    var q=Vector3.Lerp(start,end,.36f)+new Vector3(s*.137f,-.123f,-.053f)*scale;
                    var r=Vector3.Lerp(start,end,.72f)+new Vector3(s*.21f,-.207f,.015f+.31f*display*hand)*scale;
                    Vector3 Shaft(float f)
                    {
                        float t=f*length;
                        var lift=up*scale*((.126f+.103f*display)*Sin(PI*t)+row*.048f*Sin(PI*f*.876f));
                        return Curve(p,q,r,end,t)+lift+new Vector3(0,0,-.052f*row*scale*(1-f));
                    }
                    Vector2 Size(float t)
                    {
                        float blade=Pow(Clamp01(Sin(PI*t)),.401f);
                        float taper=1-.193f*t-.437f*hand*Ease(.583f,1,t)*(row==0?1:0);
                        return new Vector2(width*taper,.042f*scale)*blade;
                    }
                    Color VaneColor(float t)
                    {
                        float band=Ease(.538f,.874f,t);
                        if(hover)
                        {
                            var sheen=Mix(Colors.Base,Colors.Ink,.33f+.38f*u);
                            return Mix(sheen,Mix(Colors.Ink,Hex(0x988d91),.29f),
                                Ease(.13f,.81f,t)*(.48f+.52f*length));
                        }
                        if(sun>0)
                        {
                            var fireTint=Mix(Hex(0xc2492a),Hex(0xffbd38),Ease(.34f,.842f,t));
                            fireTint=Mix(fireTint,Hex(0xfff1ac),Ease(.867f,1,t));
                            return Mix(middle,fireTint,(.394f+.606f*sun)*Ease(.13f,.42f,t));
                        }
                        if(row==0)
                        {
                            var shade=Mix(middle,tips,band);
                            if(soar>0)shade=Mix(shade,Colors.Ink,soar*Ease(.621f,.896f,t));
                            if(pale)shade=Mix(shade,Colors.Base,.425f*Exp(-Pow((t-.52f)/.083f,2)));
                            return Mix(shade,fire?Colors.Glow:Colors.Belly,.369f*Ease(.942f,1,t));
                        }
                        Color edge=Mix(middle,coverts,row*.165f);
                        return Mix(coverts,edge,.947f*Ease(.316f,.884f,t));
                    }
                    Color Pigment(float t)
                    {
                        Color vane=VaneColor(t);
                        if(display<=0)return vane;
                        // Match the bars across adjacent vanes. Shorter
                        // feathers reveal a second arc when the hand folds.
                        float crest=.765f+.126f*Sin(PI*u)-.052f*hand;
                        float bar=row==0?crest:.863f+.037f*Cos(PI*3*u);
                        float band=1-Ease(.018f,.071f,Abs(t-bar));
                        float dark=1-Ease(.026f,.09f,Abs(t-bar+.095f));
                        var field=Mix(vane,Colors.Ink,display*dark*(fire?.19f:.47f));
                        float light=band*(row==0?.93f:.64f)+.45f*Ease(.938f,1,t);
                        return Mix(field,trim,display*light*(hover?.68f:1));
                    }
                    // The innermost secondaries lie over the flank. Keep their
                    // trailing edges with the scapula as the humerus descends.
                    float free=Ease(.087f,.341f,t0);
                    Skin Bind(float t)=>WingWeight(i,t0+.19f*t*length*free);
                    if(enchanted)
                        Pinion(art,folded,j,row,u,width,scale,across,Shaft,Bind,Pigment);
                    else
                        mesh.Tube(Shaft,Size,Pigment,Bind,Finish.Feather,21,12,across.normalized);
                    folded.Flight(row,u);
                }
            }
        }

        void MembraneWing(int i,int s,float z,float angle,Vector3 seat,float scale,System.Func<float,Vector3> leading)
        {
            Vector3 At(float x,float y,float z)=>seat+new Vector3(s*x,y,z)*scale;
            float display=wingDisplay;
            var art=new WingArt(genes,Trait.BatWings);
            Color bone=Mix(Colors.Ink,Hex(0x30171f),.479f);
            bone=Mix(bone,art.Ink,Power(Trait.BatWings));
            Color skin=Mix(Colors.Base,Colors.Accent,.498f);
            Color amber=Mix(Gold,Colors.Glow,.46f);
            var wrist=leading(1);
            var claw=wrist+new Vector3(.025f*s,.279f+.19f*display,.031f-.18f*display)*scale;
            int thumb=mesh.Count;
            mesh.Oval(wrist,Vector3.one*(.139f*scale),bone,wingTips[i],Finish.Satin);
            mesh.Stem(wrist,claw,At(2.109f+.159f*display,2.455f+.15f*display,.189f),(.101f+.026f*display)*scale,0,
                Mix(Gold,art.Body,Power(Trait.BatWings)),Mix(Bone,art.Light,Power(Trait.BatWings)),
                wingTips[i],Finish.Enamel,20,12);
            if(art.Step>0)DetailRange(thumb,Detail.FlightLine,.84f);
            // The plagiopatagium follows the rib cage while the outer panels
            // follow long fingers radiating from a common carpal joint.
            float ribEnd=HasLegs?Max(z+.214f,rump-.427f):rump+.146f;
            float ribZ=Min(ribEnd,z+scale*1.116f);
            float ribAngle=Min(angle,HasLegs?.812f:.713f);
            var trailing=Reshape(Surface(ribZ,s>0?ribAngle:PI-ribAngle));
            var side=new Vector3(s*Cos(ribAngle),Sin(ribAngle),0);
            trailing-=side*.047f;
            // The outer digits lengthen in a graduated sweep. Leave the
            // two innermost ones in place alongside the hip and tail.
            Vector3[] ends={At(3.945f+.32f*display,2.917f+.33f*display,1.858f-.116f*display),
                At(3.715f+.22f*display,1.984f+.19f*display,2.343f),
                At(3.077f+.097f*display,1.232f+.083f*display,2.711f),At(2.034f,.677f,2.818f),
                At(1.143f,.53f,2.222f),trailing};
            float[] roots={1,.997f,.975f,.923f,.398f,.074f};
            float Talon(int n)=>display*Max(0,.084f-.019f*n);
            Vector3 Ray(int n,float t)
            {
                var root=leading(roots[n]);
                if(n==5)
                {
                    // Run the inner margin down the ribs as the wrist opens.
                    float a=Lerp(angle,ribAngle,t);
                    var rib=Reshape(Surface(Lerp(z,ribZ,t),s>0?a:PI-a));
                    return Vector3.Lerp(root,rib-side*.047f,Ease(0,.433f,t));
                }
                float bow=display*(1-.25f*n);
                var joint=Vector3.Lerp(root,ends[n],.514f)+
                    new Vector3(s*(.147f+.125f*bow),.246f+.168f*bow,-.023f-.364f*bow)*scale;
                return WebFinger(Curve(root,joint,ends[n],t),art,s,t,1-.2f*n,scale);
            }
            Skin PanelSkin(int n,float u,float t)
            {
                float axis=Lerp(roots[Max(0,n-1)],roots[n],u);
                if(n==5 && u>.657f)
                {
                    float bind=Ease(.417f,1,u)*Ease(0,.43f,t);
                    // Use two bones at a time. Transfer the load to the spine
                    // before blending in the motion of the rear rib cage.
                    if(bind>.618f)
                        return new Skin(body,hip,Backbone(Lerp(z,ribZ,t)).T*Ease(.618f,1,bind));
                    float lift=Ease(.046f,.238f,axis)*(1-Ease(0,.618f,bind));
                    return new Skin(body,upperPanels[i],lift);
                }
                return WingWeight(i,axis);
            }
            for(int n=0;n<ends.Length;n++)
            {
                if(n>0)
                {
                    Vector3 Panel(float u,float t)
                    {
                        float inner=Sin(PI*u);
                        // Pull the web back from each claw. Adjacent panels
                        // end at the same point on the shared finger.
                        float notch=(.127f+.073f*display)*inner+Lerp(Talon(n-1),Talon(n),u);
                        float v=t*(1-notch*t*t);
                        var edge=Vector3.Lerp(Ray(n-1,v),Ray(n,v),u);
                        float arm=Lerp(roots[n-1],roots[n],u);
                        var crease=leading(arm)-Vector3.Lerp(leading(roots[n-1]),leading(roots[n]),u);
                        return edge+crease*(1-t)+new Vector3(s*.013f,-.073f,.074f)*(scale*inner*Sin(PI*v));
                    }
                    Color Pigment(float u,float t)
                    {
                        float field=Sin(PI*u);
                        float light=field*Ease(.05f,.864f,t);
                        var c=Mix(bone,skin,.279f+.534f*field);
                        c=Mix(c,Colors.Glow,.463f*light);
                        // A pale crescent follows each taut scallop, with a
                        // dark rim and a brighter flare towards the knuckles.
                        float band=t+.145f*field;
                        float flare=Ease(.83f,.965f,band)*(1-Ease(.97f,1.05f,band));
                        c=Mix(c,amber,display*flare*(.72f-.37f*field));
                        return Mix(c,bone,display*.75f*Ease(.904f,.992f,t));
                    }
                    if(art.Step>0)
                        Patagium(art,Panel,(u,t)=>PanelSkin(n,u,t),Pigment,n,s,scale);
                    else Sheet(Panel,Pigment,(u,t)=>PanelSkin(n,u,t),24,23,Finish.Membrane);
                }
                float radius=n==0?.09f:n==5?.025f:.058f;
                float spur=Talon(n);
                Vector2 Finger(float t)
                {
                    float joint=Exp(-Pow((t-1+spur)/.046f,2));
                    float hook=spur*joint*Ease(1,.975f,t);
                    float width=n==5?1:WebBoneWidth(art,t);
                    return scale*radius*width*new Vector2(1+hook*2,1)*(.069f+.931f*Pow(1-t,.682f)+hook*3);
                }
                int digit=mesh.Count;
                mesh.Tube(t=>Ray(n,t),Finger,t=>Mix(bone,Mix(Bone,art.Light,Power(Trait.BatWings)),Ease(.931f-spur,1-spur*.6f,t)),
                    t=>PanelSkin(n,1,t),Finish.Leg,30,12,Vector3.up);
                if(art.Step>0)DetailRange(digit,Detail.FlightLine,1-.2f*n);
            }
        }
    }
}
