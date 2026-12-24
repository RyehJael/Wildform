using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        float LobeTaper=>genes[Modifier.WingTaper]/20f;

        // Both kinds of veined wing share the same two pairs. A tapered
        // lobe has a narrow leading edge, a bowed tip and a shallow camber.
        // All veins, highlights and local aspects use the same coordinates.
        Vector3 LobeProfile(Vector3 v,int side,bool rear,float u,float t,bool broad)
        {
            float taper=LobeTaper;
            if(taper>0)
            {
                float a=PI*u;
                float end=Pow(Max(0,Sin(a)),.647f);
                float along=(.106f+.894f*end)*(broad?3.17f:2.53f)*(rear?.897f:1);
                float chord=(.237f+.181f*end)*(rear?1.14f:1);
                float sweep=rear?.244f:-.127f;
                float tip=along*t;
                var blade=new Vector3(side*(tip-.071f*(1-t)),
                    (.078f+.049f*(rear?0:1))*tip+.105f*Sin(PI*t)+.057f*Sin(2*a)*t,
                    (rear?.102f:-.05f)+sweep*tip-chord*Cos(a)*t);
                v=Vector3.Lerp(v,blade,taper);
            }
            if(rear && genes.HasChanges(Modifier.HindwingLength))
            {
                float scale=genes.Scale(Modifier.HindwingLength);
                v.x*=Lerp(1,scale,Ease(0,.23f,t));
                v.y*=Sqrt(scale);
            }
            if(genes.HasChanges(Modifier.WingSeparation))
                v.z+=(rear?1:-1)*genes[Modifier.WingSeparation]*.032f*Abs(v.x)*Ease(0,.21f,t);
            return v;
        }

        // Construct both lobes from a common hinge. The costal edge, cell
        // walls, marginal spots and underside all sample the same camber.
        void VeinedWings(Vector3 mount,int side,int joint,int tip,float size)
        {
            bool frost=Has(Branch.FrostWings);
            float rank=L(frost?Branch.FrostWings:Branch.MosaicWings);
            float scale=size*(.747f+.352f*rank);
            float mature=wingDisplay*rank;
            // A pale membrane takes its color from the coat. Warning
            // pigments fill the cells independently of the vein pigment.
            float melanin=L(Trait.Melanism);
            float amber=L(Trait.Amber);
            float dust=L(Trait.Dusting);
            float chroma=Max(Colors.Intensity,L(Trait.Verdant));
            var dark=Mix(Shade(Colors.Base,.611f),Colors.Ink,.327f+.673f*Max(melanin,chroma));
            var ivory=Mix(Hex(0xfffbed),Colors.Glow,.126f*Colors.Intensity);
            var deep=Mix(Shade(Colors.Base,.861f),Colors.Accent,Max(amber,.618f*chroma));
            var bright=Mix(Mix(Colors.Base,ivory,.155f),Colors.Glow,Max(amber,.494f*chroma));
            var azure=Mix(Hex(0x5875d4),Colors.Ink,.263f*Colors.Intensity);
            var glacial=Mix(Hex(0x84f9ff),Colors.Glow,.231f*Colors.Intensity);
            if(frost)dark=Mix(azure,ivory,.37f);
            Skin Bind(float t)=>t<.238f?new Skin(body,joint,Ease(0,.238f,t)):
                new Skin(joint,tip,Ease(.238f,.683f,t));

            for(int lobe=0;lobe<2;lobe++)
            {
                bool rear=lobe==1;
                Vector3 V(float span,float chord)=>new Vector3(side*span,0,chord);
                var a=rear?V(1.91f,.379f):V(1.066f,-1.119f);
                var b=rear?V(2.312f,.974f):V(1.846f,-1.693f);
                var c=rear?V(1.87f,1.963f):V(2.784f,-1.872f);
                var d=rear?V(1.192f,1.97f):V(3.016f,-1.433f);
                var e=rear?V(.607f,2.014f):V(3.238f,-.913f);
                var f=rear?V(.14f,1.68f):V(2.679f,.328f);
                var g=rear?V(.212f,1.22f):V(1.779f,.683f);
                int cells=rear?10:12;
                float Apex(float u)=>rear?0:Exp(-Pow((u-.428f)/.179f,2));
                Vector3 Wing(float u,float t)
                {
                    float split=rear?.53f:.466f;
                    var rim=u<split?Curve(a,b,c,d,u/split):Curve(d,e,f,g,(u-split)/(1-split));
                    float scallop=Sin(u*cells*PI);
                    // Long leading cells and deeper bays share their contour
                    // with the vein tips, crystal roots and marginal spots.
                    float span=t*(1-(.019f+.029f*mature)*scallop*scallop*t*t);
                    var v=rim*span;
                    v.x*=1+mature*t*t*(rear?.062f*Sin(PI*u):.118f*Apex(u));
                    // Separately seated hindwings pass behind the forewings.
                    v.x-=side*.078f*(1-t);
                    v.z+=(rear?.086f:-.036f)+Sin(PI*t)*(rear?-.052f+.084f*u:.036f);
                    v.y=Abs(v.x)*.216f+t*(rear?-.061f:.138f)+.116f*Sin(PI*t)
                        +.027f*Sin(PI*(u*3+t))*t;
                    return mount+scale*LobeProfile(v,side,rear,u,t,true);
                }
                Color Pigment(float u,float t)
                {
                    float curl=Sin(7*t+2*Sin(8*u));
                    float veins=Cos(2*PI*cells*u+.46f*curl);
                    float grain=Sin(41*t+15*u+2*curl+1.8f*veins);
                    float tone=.28f+.34f*Sin(PI*t)+.111f*curl-.146f*veins+.087f*grain;
                    if(frost)
                    {
                        float facets=.5f+.5f*Sin(PI*Floor(u*cells*2)*.703f+Floor(t*4)*1.84f);
                        var ice=Mix(azure,glacial,.69f*tone+.37f*facets);
                        float ridge=Abs(t-.706f+.07f*Abs(2*Repeat(u*cells,1)-1));
                        return Mix(ice,ivory,mature*(1-Ease(.008f,.046f,ridge)));
                    }
                    var field=Mix(deep,bright,tone-.167f);
                    float margin=.897f-.062f*Max(melanin,dust)-.168f*Apex(u)-.028f*veins;
                    float open=Ease(.037f,.21f,t)*Ease(.012f,.05f,u)*(1-Ease(.954f,.994f,u));
                    // A row of bright windows follows the arc of the margin.
                    float pane=(1-Ease(.025f,.079f,Abs(t-margin+.091f)))*(.5f-.5f*veins);
                    field=Mix(field,Mix(Colors.Glow,ivory,.41f),mature*pane);
                    return Mix(dark,field,open*(1-Ease(margin-.017f,margin+.017f,t)));
                }
                if(genes.AspectRank(Trait.MothWings)>0)
                {
                    AspectLobe(Wing,Pigment,Bind,cells,scale,rear,true,side);
                    continue;
                }
                Sheet(Wing,Pigment,(u,t)=>Bind(t),cells*8,54,frost?Finish.Petal:Finish.Membrane);

                // Long central cell. Radial veins fork from either side of
                // the cell to the border instead of all meeting at one point.
                float Inner(float u)=>.484f+.151f*Cos((u-.43f)*PI*1.18f);
                float Junction(float u)=>.246f+.471f*u;
                for(int j=0;j<=cells;j++)
                {
                    float u=j/(float)cells;
                    bool edge=j==0 || j==cells;
                    float begin=edge?0:Inner(u);
                    float Lane(float t)=>edge?u:Lerp(Junction(u),u,t)+.013f*Sin(PI*2*t+3*u)*Sin(PI*t);
                    float T(float t)=>Lerp(begin,1,t);
                    mesh.Tube(t=>Wing(Lane(t),T(t)),t=>Vector2.one*scale*
                        (edge?.023f:(.0187f-.006f*t)),_=>dark,t=>Bind(T(t)),Finish.Petal,21,7);
                }
                for(int j=0;j<2;j++)
                {
                    float u=j;
                    mesh.Tube(t=>Wing(Junction(u),Inner(u)*t),t=>Vector2.one*(.019f*scale),
                        _=>dark,t=>Bind(Inner(u)*t),Finish.Petal,17,7);
                }
                mesh.Tube(u=>Wing(Junction(u),Inner(u)),_=>Vector2.one*(scale*.016f),
                    _=>dark,u=>Bind(Inner(u)),Finish.Petal,31,7);
                mesh.Tube(u=>Wing(u,1),_=>Vector2.one*(scale*.018f),_=>dark,_=>tip,Finish.Petal,84,7);

                if(frost)
                {
                    // Faceted crystal blades grow out of the veins. Each has
                    // a pointed end and a raised central ridge on both faces.
                    for(int j=1;j<cells;j++)
                    {
                        float u=j/(float)cells;
                        var root=Wing(u,.737f);
                        var rim=Wing(u,1);
                        var direction=(rim-root).normalized;
                        var cross=(Wing(u+.012f,1)-Wing(u-.012f,1)).normalized;
                        float reach=(.117f+.593f*rank)*(j%2==0?1:.54f)*(rear?.696f:1);
                        var end=rim+scale*reach*(direction+Vector3.up*.218f);
                        end+=scale*reach*mature*Apex(u)*new Vector3(.29f*side,.15f,0);
                        float span=Vector3.Distance(Wing(u+.49f/cells,1),Wing(u-.49f/cells,1));
                        mesh.Tube(t=>Vector3.Lerp(root,end,t),
                            t=>new Vector2(.578f*span,.087f*scale)*(t<.39f?t/.39f:(1-t)/.61f),
                            t=>Mix(azure,ivory,t),_=>tip,Finish.Iridescent,10,4,cross,0,
                            (t,k)=>Mix(Mix(azure,glacial,.47f+.42f*Cos(k)),ivory,Ease(.44f,1,t)));
                    }
                    continue;
                }

                if(dust<=0)continue;
                void Spot(float u,float t,float w,float h)
                {
                    var center=Wing(u,t);
                    var tangent=Wing(u+.003f,t)-Wing(u-.003f,t);
                    var radial=Wing(u,t+.002f)-Wing(u,t-.002f);
                    var normal=Vector3.Cross(tangent,radial).normalized;
                    mesh.Oval(center,new Vector3(w,h,.013f)*scale,ivory,Bind(t),Finish.Petal,
                        Quaternion.LookRotation(normal,radial),10,6);
                }
                for(int j=0;j<cells;j++)
                {
                    float u=(j+.5f)/cells;
                    float w=(.044f+.014f*Sin(j*2.134f)+.017f*rank)*(.36f+.64f*dust);
                    Spot(u,.919f,w,w*.806f);
                    if(dust>=.6f)Spot(u+.022f,.972f,w*.448f,w*.391f);
                    if(dust>=.4f && Apex(u)>.45f)Spot(Lerp(u,Junction(u),.333f),.791f,w*1.12f,w*1.43f);
                }
            }
        }

        void SailWing(int i,int side,float z,float angle,Vector3 seat,float scale,Func<float,Vector3> arm)
        {
            float rank=L(Branch.SailWings);
            float display=wingDisplay;
            var art=new WingArt(genes,Trait.BatWings);
            float aspect=Power(Trait.BatWings);
            float reach=4.403f+1.632f*rank;
            float wrist=2.586f/reach;
            // Span and camber are measured in the rig's bind frame.
            Vector3 At(float x,float y,float depth)=>seat+new Vector3(
                side*(.743f*x-.669f*y),.669f*x+.743f*y,depth)*scale;
            var bone=Mix(Hex(0x532528),Colors.Ink,.263f+.199f*Colors.Intensity);
            bone=Mix(bone,art.Ink,aspect);
            var web=Mix(Hex(0x973722),Colors.Accent,.116f+.271f*Colors.Intensity);
            var light=Mix(Hex(0xd56a42),Colors.Glow,.283f*Colors.Intensity);
            var sand=Mix(Gold,Bone,.46f);
            sand=Mix(sand,art.Light,aspect);
            var hand=arm(1);
            // The fourth digit arches away from the wrist and sweeps
            // back into a narrow point, with the sail following its arc.
            var end=At(reach+.296f*display,.077f+.279f*display,.722f+.055f*display);
            Vector3 Finger(float u)=>WebFinger(Curve(hand,At(3.539f,.034f,-.348f-.231f*display),
                At(reach-.649f+.494f*display,.198f+.354f*display,.124f-.622f*display),end,u),
                art,side,u,1,scale,true);
            var point=Finger(1);
            int digit=mesh.Count;
            mesh.Tube(Finger,t=>Vector2.one*scale*(.073f-.066f*t)*(1+.172f*display)*WebBoneWidth(art,t),
                t=>Mix(Mix(bone,Colors.Ink,t*.571f),sand,display*Ease(.68f,.97f,t)),
                _=>wingTips[i],Finish.Enamel,37,14,Vector3.forward);
            mesh.Oval(hand,Vector3.one*(.114f*scale),bone,wingTips[i],Finish.Satin);
            for(int j=-1;j<=1;j++)
            {
                float offset=.156f*j;
                var knuckle=At(2.597f+offset,.072f,-.472f+.048f*Abs(j));
                var nail=At(2.612f+offset*1.633f,.173f,-.678f+.096f*Abs(j));
                var claw=At(2.637f+offset*(1.732f+.25f*display),-.029f-.088f*display,
                    -.775f+.114f*Abs(j)-display*(.117f-.064f*Abs(j)));
                mesh.Tube(t=>Curve(hand,knuckle,nail,t),t=>Vector2.one*scale*
                    (.069f-.032f*t+.012f*Sin(3*PI*t)),t=>Mix(bone,Colors.Base,t*.524f),
                    _=>wingTips[i],Finish.Satin,13,9,Vector3.up);
                mesh.Stem(nail,nail+scale*new Vector3(.022f*side,.048f,-.133f),claw,
                    .049f*scale,0,Mix(Bone,bone,.389f),Mix(Bone,art.Light,aspect),wingTips[i],Finish.Enamel,11,9);
            }
            if(art.Step>0)DetailRange(digit,Detail.FlightLine,wrist);

            float back=Min(z+scale*1.898f,Max(z+.238f,rump+(HasLegs?-.201f:.139f)));
            float aftAngle=Min(angle,HasLegs?.778f:.584f);
            Vector3 Rib(float t)
            {
                float a=Lerp(angle,aftAngle,t);
                var rib=Reshape(Surface(Lerp(z,back,t),side>0?a:PI-a));
                return rib-new Vector3(side*Cos(a),Sin(a),0)*.039f;
            }
            Vector3 Leading(float u)=>u<wrist?arm(u/wrist):Finger((u-wrist)/(1-wrist));
            Vector3 Trailing(float u)=>Curve(Rib(1),At(1.821f,-.339f,1.313f),
                At(reach-1.614f,-.211f+.262f*display,1.458f-.315f*display),point,u);
            Vector3 Panel(float u,float t)
            {
                var from=Leading(u);
                var to=Trailing(u);
                var p=Vector3.Lerp(from,to,t);
                float curve=Sin(PI*t)*(1-u);
                p+=new Vector3(-side*.669f,.743f,0)*scale*curve*(.211f+.012f*Sin(67*u+1.8f*t));
                return Vector3.Lerp(Rib(t),p,Ease(0,.153f,u));
            }
            Skin Weight(float u,float t)
            {
                // Return to the arm's weighting exactly where its first
                // section becomes rigid, before the elbow begins to rotate.
                if(u<wrist*.246f)
                {
                    float transfer=Ease(.004f,wrist*.246f,u);
                    if(transfer<.24f)
                        return new Skin(body,hip,Backbone(Lerp(z,back,t)).T*(1-transfer/.24f));
                    return new Skin(body,upperPanels[i],Ease(.24f,1,transfer));
                }
                return WingWeight(i,Clamp01(u/wrist));
            }
            Color Tint(float u,float t)
            {
                float rays=.5f+.5f*Cos(u*119+t*3.32f+Sin(11*u));
                var sheet=Mix(web,light,Sin(PI*t)*(.497f+.219f*rays));
                // Swept bars flare across the outer sail and narrow to
                // pale streaks along the leading edge.
                float bar=u+.179f*t*t-.041f*Sin(PI*t);
                float breadth=.019f+.066f*Sin(PI*t);
                float bands=Exp(-Pow((bar-.837f)/breadth,2))+.61f*Exp(-Pow((bar-.664f)/(.7f*breadth),2));
                sheet=Mix(sheet,bone,display*Ease(.682f,.941f,bar)*.84f);
                sheet=Mix(sheet,sand,display*bands*(.628f+.268f*rays));
                return Mix(bone,sheet,Ease(.011f,.152f,t)*(1-.736f*Ease(.872f,1,t)));
            }
            if(art.Step>0)
            {
                Patagium(art,Panel,Weight,Tint,0,side,scale);
                return;
            }
            Sheet(Panel,Tint,Weight,102,27,Finish.Membrane);
            mesh.Tube(u=>Panel(u,1),u=>Vector2.one*(.032f-.026f*u)*scale,
                _=>bone,u=>Weight(u,1),Finish.Satin,73,8,Vector3.up);
        }
    }
}
