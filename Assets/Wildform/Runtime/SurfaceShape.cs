using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A position step is a fraction of the usable skin on that side of
        // the natural socket. Both ends stay clear of the throat and tail.
        float Slide(float z,Modifier id)
        {
            float delta=genes[id];
            if(delta==0)return z;
            float limit=delta<0?Min(z,.062f):Max(z,TailJoin()-.106f);
            return Lerp(z,limit,.056f*Abs(delta));
        }

        bool FittedFins => customFrame || genes.HasChanges(Modifier.BodyThickness) ||
            genes.HasChanges(Modifier.FinPosition) || genes.HasChanges(Modifier.FinSweep) ||
            genes.HasChanges(Modifier.FinLength) || genes.HasChanges(Modifier.FinWidth);

        void ShapeFin(int first,Vector3 socket)
        {
            float length=genes.Scale(Modifier.FinLength);
            float width=genes.Scale(Modifier.FinWidth);
            float sweep=genes[Modifier.FinSweep]*.052f;
            if(length==1 && width==1 && sweep==0)return;
            float side=Sign(socket.x);
            Vector3 axis=Vector3.zero;
            for(int i=first;i<mesh.Count;i++)
            {
                var d=mesh.Position(i)-socket;
                axis+=d*d.sqrMagnitude;
            }
            axis.Normalize();
            Vector3 Map(Vector3 p)
            {
                var d=p-socket;
                float along=Vector3.Dot(d,axis);
                float amount=Ease(0,.23f,along);
                var center=axis*along;
                var tip=center*length+(d-center)*width;
                tip.z+=sweep*along*Sqrt(length);
                // Keep the leading cuff, even on an extremely narrow ray.
                tip.x=side*Max(-.18f,side*tip.x);
                return socket+Vector3.Lerp(d,tip,amount);
            }
            ShapeRange(first,mesh.Count,Map);
        }

        // Apply the same treatment to the parts of a row and its decorations.
        // Wide sheets are shaped at generation time along their own base arcs.
        void ShapeBack(Trait part,int first,Vector3 seat)
        {
            if(part is Trait.Quills or Trait.VeilFins or Trait.Sail or Trait.Mane or Trait.FlowMane)return;
            float height=genes.Scale(Modifier.BackHeight);
            float width=genes.Scale(Modifier.BackWidth);
            float sweep=genes[Modifier.BackSweep]*.049f;
            if(height==1 && width==1 && sweep==0)return;
            bool shell=part==Trait.Shell && genes.AspectOf(part) is not (Aspect.Bloom or Aspect.Moon);
            Vector3 Map(Vector3 p)
            {
                var d=p-seat;
                float rise=shell?Max(0,p.y-Surface(Clamp(p.z,.015f,rear-.02f),PI*.5f).y+.108f):d.y;
                float blend=Ease(-.03f,.15f,Abs(rise));
                p.y+=(height-1)*rise*blend;
                p.x+=(width-1)*d.x*blend;
                if(!shell)p.z+=(width-1)*d.z*blend;
                p.z+=sweep*rise*blend*Sqrt(height);
                return p;
            }
            ShapeRange(first,mesh.Count,Map);
        }
    }
}
