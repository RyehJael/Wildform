using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // One relief pattern runs through each section of the bite. X is
        // the change in radius, Y bends the centreline (independent of angle)
        // and Z picks a pigment on the same ridges. Keep the two jaws aligned.
        static Vector3 MouthRelief(SurfaceArt art,float t,float a)
        {
            float arch=Sin(PI*t);
            float leaf=arch*(1.25f-.57f*t);
            float flare=Sin(10*t);
            float facets=Abs(Cos(3*a));
            float petal=Cos(4*a+3*t);
            float wave=Cos(2*a-8*t);
            float point=Pow(Abs(Cos(3*a-4*t)),4);
            float zig=Asin(.94f*Sin(3*PI*t))*.82f;
            var form=art.Family switch {
                Aspect.Fire=>new Vector3(.23f*flare+.14f*wave,.73f*flare,.48f+.23f*wave),
                Aspect.Frost=>new Vector3(.37f*facets-.17f*t,-.48f*t,.25f+.49f*facets),
                Aspect.Bloom=>new Vector3(.47f*arch-.24f*t+.13f*petal,.76f*leaf,.52f+.19f*petal),
                Aspect.Storm=>new Vector3(.18f*zig-.14f*wave,.82f*zig,.51f-.21f*wave),
                Aspect.Moon=>new Vector3(.17f*Cos(2*a)-.29f*arch,.68f*arch-1.16f*t,.49f+.21f*arch),
                _=>new Vector3(.28f*point+.18f*arch,.46f*arch,.41f+.39f*point)
            };
            if(art.Path==AspectBranch.None)return form;
            float flake=Cos(6*a);
            float fold=Sin(4*PI*t);
            float vein=Cos(5*a-8*t);
            var mature=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.48f*leaf+.19f*fold+.12f*vein,1.25f*t-.67f*fold,.57f+.23f*vein),
                AspectBranch.Caldera=>new Vector3(.24f+.19f*facets+.11f*zig,-.41f*arch+.3f*zig,.19f+.33f*point),
                AspectBranch.Glacier=>new Vector3(.49f*facets-.37f*t,-.93f*t*t,.26f+.46f*facets),
                AspectBranch.Snowfall=>new Vector3(.29f*arch+.18f*flake+.14f*fold,.36f*fold,.64f+.18f*flake),
                AspectBranch.Orchard=>new Vector3(.56f*arch+.19f*petal-.16f*fold,.78f*arch+.31f*fold,.59f+.23f*petal),
                AspectBranch.Briar=>new Vector3(.11f*vein+.43f*point-.28f*t,-.63f*leaf+.87f*t*t,.29f+.38f*point),
                AspectBranch.Tempest=>new Vector3(.29f*wave+.19f*leaf,.86f*Sin(2*PI*t),.51f+.26f*wave),
                AspectBranch.Lightning=>new Vector3(.21f*zig+.17f*facets-.19f*t,1.19f*zig+.32f*t,.32f+.39f*point),
                AspectBranch.Aurora=>new Vector3(.34f*arch+.19f*wave,.93f*Sin(6*t),.63f+.23f*wave),
                AspectBranch.Eclipse=>new Vector3(.31f*Cos(2*a)-.31f*leaf,-1.33f*arch+.34f*t,.21f+.28f*point),
                AspectBranch.Daybreak=>new Vector3(.41f*leaf+.19f*vein,.86f*t+.28f*arch,.57f+.24f*vein),
                _=>new Vector3(.47f*point-.18f*arch,-.71f*t+.49f*fold,.21f+.53f*point)
            };
            return Vector3.Lerp(form,mature,art.At(t));
        }

        static Color MouthPaint(SurfaceArt art,Color natural,float t,float value)
            =>Mix(natural,art.Paint(value+.19f*t),art.Grow(t));

        // The terminal nail, nostrils and both cutting edges use this same
        // function, including the hook of a raptor or a broad paddle bill.
        static Vector3 AspectBill(SurfaceArt art,Vector3 v,float t,float angle,bool lower)
        {
            if(art.Family==Aspect.None)return v;
            float k=art.Grow(t)*Ease(0,.36f,t);
            float arch=Sin(PI*t);
            var relief=MouthRelief(art,t,angle);
            v.x*=1+k*relief.x;
            float crest=Abs(Sin(angle))*arch*(lower?-.071f:.159f);
            v.y+=k*(.109f*relief.y+crest*(.68f+relief.x));
            v.z*=1+k*(art.Family==Aspect.Frost?.36f:art.Family==Aspect.Moon?.29f:.159f);
            return v;
        }

        List<(int first,int end,Vector3 root)> whiskerRanges;
        void MarkWhisker(int start,Vector3 root)
        {
            if(genes.AspectRank(Trait.Snout)>0 || genes.AspectRank(Trait.ButtonSnout)>0)
                (whiskerRanges??=new()).Add((start,mesh.Count,root));
        }

        // Apply one continuous warp to the nose leather, the cheeks, the
        // smile and the whisker follicles. The long snout also owns a band
        // of the skull loft, so the warp must vanish at that shared seam.
        void SculptNoseRange(Trait part,Vector3 tip,float radius,int first,int end)
        {
            var art=new SurfaceArt(genes,part);
            bool button=part==Trait.ButtonSnout;
            if(!button && OrchardSnout)
            {
                KelpBridge(art);
                return;
            }
            int hair=0;
            for(int i=first;i<end;i++)
            {
                if(!button && aspectOwners[i]!=part)continue;
                if(i>=sepalStart && i<sepalEnd)continue;
                var p=mesh.Position(i);
                // Sample a whisker at its follicle so even fine tips keep
                // the original sweep through a ridged or scalloped cheek.
                var sample=p;
                if(whiskerRanges!=null && hair<whiskerRanges.Count && i>=whiskerRanges[hair].first)
                {
                    sample=whiskerRanges[hair].root;
                    if(i+1==whiskerRanges[hair].end)hair++;
                }
                var q=(sample-tip)/radius;
                float x=Clamp(q.x,-1.55f,1.55f);
                float y=Clamp(q.y,-1.14f,1.14f);
                float t=button?Ease(1.92f,-.43f,q.z):Ease(.784f,1.037f,-sample.z/nose);
                float k=art.Grow(t)*(button?Ease(2.04f,.87f,q.z):Ease(.784f,.902f,-sample.z/nose));
                // The folded sepals replace the ordinary broad nose relief.
                bool sepals=!button && felineRank>0 && art.Family==Aspect.Bloom;
                if(sepals && mesh.FinishAt(i)==Finish.Coat)k*=1-.94f*felineRank;
                float a=Atan2(y,Abs(x)+.04f);
                var cut=MouthRelief(art,t,a);
                float cheek=Ease(.03f,1.17f,Abs(x));
                float rim=Clamp01(x*x+y*y);
                float flare=cut.x*rim+.19f*Sin(PI*t);
                p.x+=radius*k*x*(.51f*flare+.09f*cheek);
                p.y+=radius*k*(.33f*cut.y+.38f*y*flare+.16f*cheek);
                p.z-=radius*k*(.24f+.28f*flare+.16f*t);
                mesh.SetPosition(i,p);
                bool crease=mesh.FinishAt(i)==Finish.Velvet || button && mesh.FinishAt(i)==Finish.Enamel;
                float pigment=crease?.09f+.21f*cut.z:cut.z+.14f*y+.15f*t;
                var dye=art.Paint(pigment);
                if(sepals)
                {
                    // Leave the dark nose leather and pale pads separate.
                    if(crease)k*=1-felineRank;
                    dye=Mix(dye,Hex(0xffad47),felineRank);
                }
                mesh.Tint(i,dye,k*(mesh.FinishAt(i)==Finish.Velvet?.76f:1));
            }
            whiskerRanges=null;
        }
    }
}
