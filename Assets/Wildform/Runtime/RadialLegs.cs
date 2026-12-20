using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void CarapaceLimb(Limb l,int index)
        {
            float scale=LimbScale;
            Vector3 start=l.root, end=l.ankle;
            float r=l.radius;
            var outside=Vector3.Lerp(l.outward,Vector3.right*l.side,.31f).normalized;
            var across=Vector3.Cross(outside,Vector3.up);
            l.knee=Vector3.Lerp(start,end,.68f)+outside*(.132f*scale);
            // Tuck the arch below the sweep of an ear, fin or folding wing.
            bool overhang=HasSlot(Slot.Sides) || Has(Trait.FanEars);
            // A shallow rib cage brings the trailing membrane close to the
            // knees. Lower the upper link as the space between them narrows.
            float tuck=Has(Trait.BatWings)?L(Trait.Sinuous):0;
            float arch=overhang?.013f+.047f*LegRank:.09f+.173f*LegRank;
            l.knee.y=start.y+scale*(arch-.134f*tuck);
            l.hock=Vector3.Lerp(l.knee,end,.644f)+outside*(.094f*scale);
            l.footRadius=.52f*r;
            Articulate(l,index);
            int stage=genes.AspectRank(Trait.Crawler);
            var enamel=Mix(Colors.Accent,Colors.Ink,.38f);
            var coxa=Vector3.Lerp(start,l.knee,.24f);
            mesh.Oval(coxa,new Vector3(1.16f,1.16f,1.44f)*r,Colors.Base,l.upper,Finish.Leg,
                Quaternion.LookRotation(l.knee-start,Vector3.up));
            mesh.Tube(t=>Curve(start,coxa+Vector3.up*((.053f-.041f*tuck)*scale),l.knee,t),
                t=>Vector2.one*(r*(1+.32f*Sin(t*PI)-.34f*Ease(.6f,.94f,t))),
                t=>Mix(Colors.Base,enamel,Ease(.21f,.86f,t)),t=>LinkSkin(l,t*.333f),Finish.Leg,16,14,across);
            if(stage>0)AspectLinks(l,Trait.Crawler);
            else
            {
                mesh.Oval(l.knee,Vector3.one*r*1.114f,Colors.Ink,l.lower,Finish.Enamel);
                mesh.Oval(l.knee+outside*(r*.49f),Vector3.one*r*.735f,enamel,l.lower,Finish.Enamel);
                mesh.Oval(l.hock,Vector3.one*r*.715f,Colors.Ink,l.heel,Finish.Enamel);
            }
            if(stage<2 || Has(Branch.ArmoredLegs))
                mesh.Tube(t=>Curve(l.knee,Vector3.Lerp(l.knee,l.hock,.4f)+outside*(.038f*scale),l.hock,t),
                    t=>Vector2.one*r*(.85f-.22f*t+.38f*Sin(t*PI)),
                    t=>Mix(enamel,Colors.Glow,.52f*Ease(.63f,.68f,t)*(1-Ease(.76f,.81f,t))),
                    t=>LinkSkin(l,(1+t)/3),Finish.Enamel,18,14,across);
            mesh.Tube(t=>Vector3.Lerp(l.hock,end,t),t=>Vector2.one*r*(.54f+.108f*Sin(t*PI)),
                t=>Mix(enamel,Colors.Base,Ease(.51f,1,t)),t=>LinkSkin(l,(2+t)/3),Finish.Enamel,10,12);
            if(Has(Branch.ArmoredLegs))LegPlates(l,outside,L(Branch.ArmoredLegs));
            if(index<2 && Has(Branch.BladeLegs))ForelegScythe(l,outside,L(Branch.BladeLegs));
        }

        void Tendril(Limb l,int index,bool shod)
        {
            var outDir=l.ankle-l.root;
            outDir.y=0;
            outDir.Normalize();
            var across=Vector3.Cross(outDir,Vector3.up);
            float r=l.radius;
            var start=l.root;
            if(!shod)
            {
                // Without a sole the contacting pad follows the actual sweep
                // of the arm, including the wider arc of the two end pairs.
                l.ankle.y=.56f*r;
                l.outward=outDir;
            }
            var end=l.ankle;
            float span=(end-start).magnitude;
            Vector3 a=Vector3.Lerp(start,end,.21f)-Vector3.up*Min(.28f*span,.28f);
            Vector3 b=end-outDir*(span*.307f);
            b.y=Max(end.y*1.08f,r);
            Vector3 Path(float t) => Curve(start,a,b,end,t)+across*(.053f*l.side*Sin(PI*2*t)*Sin(PI*t));
            l.knee=Path(.3333f);
            l.hock=Path(.6667f);
            l.footRadius=Min(.59f*r,l.size*.7f);
            Articulate(l,index);
            float Radius(float t) => Lerp(1.11f*r,l.footRadius,Ease(.03f,1,t));
            Skin Flex(float t)=>t>.766f?new Skin(l.heel,l.sole,Ease(.766f,.869f,t)):LinkSkin(l,t);
            int first=mesh.Count;
            const int sides=18,rings=39;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                var pos=Path(t);
                var v=(Path(Min(1,t+.01f))-Path(Max(0,t-.01f))).normalized;
                var right=Vector3.ProjectOnPlane(across,v).normalized;
                var up=Vector3.Cross(v,right);
                float radius=Radius(t);
                int from=mesh.Count;
                var pigment=Mix(Colors.Base,Colors.Accent,Ease(.2f,1,t));
                for(int j=0;j<sides;j++)
                {
                    float f=j*PI*2/sides;
                    var p=pos+radius*(right*Cos(f)+up*Sin(f));
                    p.y=Max(p.y,t<.87f?.046f:shod?.012f:0);
                    mesh.Point(p,pigment,Flex(t),Finish.Leg,Cos(f),Sin(f),t);
                }
                if(i>0) mesh.Band(from-sides,sides);
            }
            BlendLimb(first,first+10*sides,.092f);
            var element=genes.AspectOf(Trait.Tentacles);
            float power=Power(Trait.Tentacles);
            if(!shod)
            {
                l.tip=Joint("Curl "+index,end);
                if(element==Aspect.None)
                {
                    var tip=end+outDir*(r*2.7f)+Vector3.up*(r*1.97f);
                    var handle=end+outDir*r*1.91f;
                    mesh.Tube(t=>Curve(end,handle,tip,t),t=>Vector2.one*r*(.553f*(1-t*t)),
                        t=>Mix(Colors.Accent,Colors.Glow,t*.67f),t=>new Skin(l.sole,l.tip,Ease(.14f,.85f,t)),
                        Finish.Satin,16,sides,across);
                }
                mesh.Oval(end,Vector3.one*(.56f*r),Colors.Accent,l.sole,Finish.Satin,default,16,10);
            }
            if(element!=Aspect.None)AspectTentacle(l,Path,Radius,Flex,across,shod);

            bool cups=Has(Branch.Suckers);
            if(!cups && !Has(Branch.BarbedArms))return;
            var branch=cups?Branch.Suckers:Branch.BarbedArms;
            float rank=L(branch);
            int count=(cups?5:3)+genes[branch];
            float step=(shod?.488f:.557f)/(count-1);
            for(int i=0;i<count;i++)
            {
                // The contact surface stays smooth. Alternate the dorsal
                // attachments across the ridge, clear of the body and sole.
                float t=.321f+i*step;
                var tangent=Path(t+.01f)-Path(t-.01f);
                float space=tangent.magnitude*step/.02f;
                var v=tangent.normalized;
                var n=Vector3.Cross(across,v).normalized;
                if(n.y<0)n=-n;
                float lean=(i%2==0?1:-1)*l.side*(cups?.282f:.167f);
                n=(n+Vector3.ProjectOnPlane(across,v).normalized*lean).normalized;
                float radius=Radius(t);
                int detail=mesh.Count;
                var treatment=i>=count-CeilToInt(1.54f*power*count)?element:Aspect.None;
                if(cups)
                {
                    float width=radius*(.556f+.235f*rank);
                    SuctionCup(Path(t)+n*radius,v,n,width,Min(width,space*.462f),Flex(t),treatment,power);
                }
                else HookedBarb(Path(t),v,n,Min(radius,space*.686f),rank,Flex(t),treatment,power);
                LimbDetail(branch,detail,Path(t)+n*radius,Max(1,i-(cups?4:2)));
            }
        }
    }
}
