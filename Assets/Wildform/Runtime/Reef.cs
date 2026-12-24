using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep the midline level as the belly deepens. The last few
        // sections narrow into the tail without stretching its fan.
        void ReefProfile(float z,ref float sx,ref float sy,ref float rise)
        {
            float station=(z-.12f)/(rear-.12f);
            float taper=Ease(.12f,1.06f,station);
            float tail=Ease(rear-.08f,rear+.46f,z);
            float disc=L(Trait.DiscBody), puff=L(Trait.PuffBody);
            float swell=puff*(.48f+.52f*puff);
            float arch=1-Ease(.02f,1.01f,Abs(station));
            float waist=Ease(.27f,.98f,station);
            float center=.48f*disc+.55f*swell;
            sx=1-disc*(.49f+.14f*disc+.15f*waist)+swell*(.36f+.06f*arch-.48f*taper);
            sy=1+disc*(.09f+.39f*arch-.32f*waist)+swell*(.39f+.16f*arch-.38f*taper);
            sx=Lerp(sx,1,tail);
            sy=Lerp(sy,1,tail);
            rise=height*(1+center-sy);
        }

        void PlanReefHead(float h)
        {
            float round=L(Trait.PuffBody);
            // The front of an inflated body stays full right up to the
            // gills. A disc instead slopes down to a narrow, high lip.
            skullWidth=Lerp(skullWidth,baseRadii.x*(.85f+.062f*round),h);
            skullHeight=Lerp(skullHeight,baseRadii.y*(.79f+.105f*round),h);
            skullDepth*=1-h*(.178f+.197f*round);
            temple=-h*(.32f-.204f*round);
            brow=-.072f*h*(1-round);
            jawDrop=-.065f*h;
            headY=Lerp(headY,baseAxis.y,h);
        }

        void ReefFace()
        {
            float k=headRank;
            if(Power(Trait.ReefHead)==0)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    // A dark opercular slit with a raised iridescent rim.
                    Vector3 Cover(float t,float edge)
                    {
                        float a=Lerp(-.5f,.37f,t)*(.52f+.48f*k);
                        float z=nose*(-.445f+.142f*Sin(PI*t)+edge);
                        return Surface(z,s>0?a:PI-a)+Vector3.right*(s*.006f);
                    }
                    float Span(float t)=>Pow(Clamp01(Sin(PI*t)),.68f)*(.42f+.58f*k);
                    mesh.Tube(t=>Cover(t,0),t=>Vector2.one*(Span(t)*.018f),
                        t=>Mix(Colors.Ink,Colors.Base,.33f*t),_=>head,Finish.Velvet,26,9);
                    if(k<.4f)continue;
                    mesh.Tube(t=>Cover(t,-.036f),t=>new Vector2(.019f,.029f)*Span(t),
                        t=>Mix(Colors.Belly,Colors.Glow,Sin(PI*t)),_=>head,Finish.Enamel,26,10);
                    if(k<.6f)continue;
                    // The operculum develops a second swept fold, then
                    // short rays and an iridescent line of sensory pores.
                    mesh.Tube(t=>Cover(t,-.096f-.074f*Sin(PI*t)),t=>new Vector2(.034f,.026f)*Span(t),
                        t=>Mix(Colors.Base,Colors.Accent,.55f*Sin(PI*t)),_=>head,Finish.Iridescent,23,8);
                    if(k<.8f)continue;
                    for(int j=0;j<5;j++)
                    {
                        float q=.14f+.17f*j;
                        var origin=Cover(q,-.036f);
                        float reach=.089f+.142f*Sin(PI*q);
                        var edge=origin+new Vector3(.102f*s,.142f*(q-.49f),reach);
                        mesh.Tube(t=>Curve(origin,origin+new Vector3(s*.106f,0,.026f),edge,t),
                            t=>new Vector2(.049f,.026f)*(1-t*t),t=>Mix(Colors.Base,Colors.Glow,t),
                            _=>head,Finish.Iridescent,10,6,Vector3.up);
                        if(k<1)continue;
                        var bead=Cover(q,-.114f-.069f*Sin(PI*q))+Vector3.right*(s*.037f);
                        mesh.Oval(bead,.032f*Vector3.one,Colors.Glow,head,Finish.Enamel,default,9,6,Colors.Accent);
                    }
                }
            }
            if(HasSlot(Slot.Mouth))return;
            float w=.178f-.039f*k;
            float depth=.038f+.061f*k;
            var center=Cheek(0,-.077f,depth*.22f);
            mesh.Oval(center,new Vector3(w*1.1f,.095f,depth*.9f),Mix(Colors.Base,Hex(0xff9961),.49f),head,Finish.Satin);
            mesh.Oval(Cheek(0,-.077f,depth),new Vector3(w,.069f,depth*.23f),Mouth,head,Finish.Velvet);
            for(int j=0;j<2;j++)
            {
                bool upper=j==0;
                Vector3 Lip(float t)
                {
                    float a=PI*t;
                    float x=Cos(a);
                    return Cheek(x*w,-.074f+(upper?.069f:-.077f)*Sin(a)+.033f*x*x,
                        depth*(.48f+.52f*Sin(a)));
                }
                var color=Mix(Colors.Accent,Hex(0xff9961),.73f);
                mesh.Tube(Lip,t=>new Vector2(.043f,.052f)*(.52f+.48f*Sin(PI*t)),
                    t=>Mix(color,Colors.Belly,upper?.13f:.48f),_=>upper?head:jaw,Finish.Satin,24,12,Vector3.forward);
            }
        }
    }
}
