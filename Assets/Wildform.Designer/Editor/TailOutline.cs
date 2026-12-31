using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform.EditorTools
{
    // Project the filled triangles of a skinned tail without materials.
    // Normalize translation and uniform scale, keeping the aspect ratio.
    static class TailOutline
    {
        // Material ownership includes trails and film. Anatomical ranges
        // also include the skin-covered shaft and the roots of split brushes.
        internal static bool[] Selection(List<Vector4> owners,Trait part,Creature fitted=null)
        {
            var visible=new bool[owners.Count];
            for(int i=0;i<owners.Count;i++)
            {
                var o=owners[i];
                visible[i]=o.w>=.03f && RoundToInt(o.z/o.w)==(int)part+1;
            }
            if(fitted!=null)
                foreach(var (owner,first,end) in fitted.AttachmentRanges())
                    if(owner==part)
                        for(int i=first;i<end;i++)visible[i]=true;
            return visible;
        }

        internal static bool[] Project(List<Vector3> points,List<Vector4> owners,int[] triangles,
            Trait part,Quaternion view,int w=164,int h=112,Creature fitted=null)
        {
            var lo=Vector2.positiveInfinity;
            var hi=Vector2.negativeInfinity;
            var uv=new Vector2[points.Count];
            var visible=Selection(owners,part,fitted);
            var inv=Quaternion.Inverse(view);
            for(int i=0;i<points.Count;i++)
            {
                if(!visible[i])continue;
                Vector2 p=inv*points[i];
                lo=Vector2.Min(lo,p);
                hi=Vector2.Max(hi,p);
                uv[i]=p;
            }
            var mid=(lo+hi)*.5f;
            var half=new Vector2(w-1,h-1)*.5f;
            float scale=Min((w-3)/(hi.x-lo.x),(h-3)/(hi.y-lo.y));
            for(int i=0;i<points.Count;i++)if(visible[i])uv[i]=half+(uv[i]-mid)*scale;
            var image=new bool[w*h];
            for(int i=0;i<triangles.Length;i+=3)
            {
                int ia=triangles[i],ib=triangles[i+1],ic=triangles[i+2];
                if(!visible[ia] || !visible[ib] || !visible[ic])continue;
                var a=uv[ia];var b=uv[ib];var c=uv[ic];
                int left=CeilToInt(Min(a.x,Min(b.x,c.x))),right=FloorToInt(Max(a.x,Max(b.x,c.x)));
                int bottom=CeilToInt(Min(a.y,Min(b.y,c.y))),top=FloorToInt(Max(a.y,Max(b.y,c.y)));
                b-=a;c-=a;
                float det=b.x*c.y-b.y*c.x;
                if(Abs(det)<1e-6f)continue;
                for(int y=bottom;y<=top;y++)
                for(int x=left;x<=right;x++)
                {
                    int index=y*w+x;
                    if(image[index])continue;
                    float dx=x-a.x,dy=y-a.y;
                    float s=(dx*c.y-dy*c.x)/det,t=(dy*b.x-dx*b.y)/det;
                    if(s>=0 && t>=0 && s+t<=1)image[index]=true;
                }
            }
            return image;
        }

        internal static float Overlap(bool[] a,bool[] b)
        {
            int both=0,either=0;
            for(int i=0;i<a.Length;i++)
            {
                if(a[i] || b[i])either++;
                if(a[i] && b[i])both++;
            }
            return either==0?1:both/(float)either;
        }
    }
}
