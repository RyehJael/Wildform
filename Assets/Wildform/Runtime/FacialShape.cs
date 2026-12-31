using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void PlaceEyes(ref float x,ref float y,ref Vector2 size)
        {
            if(genes.HasChanges(Modifier.EyeSpacing) || genes.HasChanges(Modifier.EyeHeight))
            {
                // Distribute the steps over the usable cheek. Wide-set eyes
                // on a long face would otherwise run out of temple and end
                // up in the neck coat before the last few spacing changes.
                float offset=genes[Modifier.EyeSpacing];
                float limit=Sqrt(.92f-y*y);
                if(Has(Trait.EquineHead) && !HasMouthpiece)
                    limit=Min(limit,.825f);
                float room=offset>0?limit-Abs(x):Abs(x)-.085f;
                x+=Sign(x)*offset*Clamp(room*.1f,0,.031f);

                // Follow the narrowing forehead as the eye moves up.
                float initial=y;
                y=Clamp(y+.034f*genes[Modifier.EyeHeight],-.48f,.76f);
                if(Abs(y)>Abs(initial))x*=Sqrt((.92f-y*y)/(.92f-initial*initial));
            }
            size*=genes.Scale(Modifier.EyeSize);
            size.y*=genes.Scale(Modifier.EyeOpening);
        }

        // One mapping per socket includes the whole surface, including inlays,
        // sprouts and the pivots of moving tips. Keep facial sockets fixed.
        void SculptAttachment(Trait part,int first,Vector3 socket)
        {
            var slot=Catalogue.Get(part).Slot;
            bool ear=slot==Slot.Ears;
            bool crown=slot==Slot.Crown && part!=Trait.Antlers;
            bool mouth=slot==Slot.Mouth && part is not (Trait.Snout or Trait.ArmCrown or Trait.Trunk or Trait.Barbels) &&
                !(longJaw && part is Trait.Maw or Trait.Fangs);
            if(!ear && !mouth && !crown || first==mesh.Count)return;

            var lengthId=ear?Modifier.EarLength:crown?Modifiers.LocalDial(part,Modifier.CrownLength):Modifier.MuzzleLength;
            var widthId=ear?Modifier.EarWidth:crown?Modifiers.LocalDial(part,Modifier.CrownThickness):Modifier.MuzzleWidth;
            float length=genes.Scale(lengthId);
            float width=genes.Scale(widthId);
            float curve=genes[ear?Modifier.EarTilt:crown?Modifiers.LocalDial(part,Modifier.CrownCurve):Modifier.MuzzleCurve];
            var spreadId=Modifiers.LocalDial(part,Modifier.CrownSpread);
            float spread=ear?genes[Modifier.EarSpread]:crown?genes[spreadId]:0;
            if(length==1 && width==1 && curve==0 && spread==0)return;
            Vector3 axis=Vector3.zero;
            float range=.01f;
            for(int i=first;i<mesh.Count;i++)
            {
                Vector3 d=mesh.Position(i)-socket;
                axis+=d*d.sqrMagnitude;
                range=Max(range,d.sqrMagnitude);
            }
            axis=axis.normalized;
            if(mouth && part is Trait.Beak or Trait.Maw or Trait.ForkedTongue or Trait.ButtonSnout)
                axis=Vector3.back;
            if(part==Trait.Fangs)axis=Vector3.down;
            float extent=Sqrt(range);
            float probe=part==Trait.Beak && curve>0?L(Branch.ProbingBeak):0;
            float side=Sign(socket.x);
            bool wideEar=width>1 && part is (Trait.Ears or Trait.TuftEars or Trait.LongEars);
            float outward=wideEar && Has(Trait.Horn)?.96f:.61f;
            var rotate=ear?Quaternion.Euler(5*curve,0,-side*3*spread):Quaternion.identity;
            Vector3 Map(Vector3 p)
            {
                Vector3 offset=p-socket;
                float along=Vector3.Dot(offset,axis);
                float u=Clamp01(along/extent);
                float taper=wideEar?Ease(-.35f,.65f,along/extent):Ease(0,.26f,u);
                var radial=offset-axis*along;
                float gain=Lerp(1,width,.58f+.42f*taper);
                var shape=axis*(along*length);
                if(wideEar)
                {
                    // Fan sideways over the full cup. A thin section grows
                    // more slowly and stays behind the eye during a twitch.
                    float extra=gain-1;
                    shape.x+=radial.x*gain+side*radial.magnitude*extra*outward;
                    shape.y+=radial.y*(1+.25f*extra);
                    shape.z+=radial.z*Sqrt(gain);
                }
                else shape+=radial*gain;
                if(ear)return socket+rotate*shape;
                if(crown)
                {
                    shape.x*=Lerp(1,genes.Scale(spreadId),taper);
                    shape.z+=.035f*curve*extent*length*u*u;
                }
                else
                {
                    // On a fine probe the positive curve first dips, then
                    // turns up at the nail. Both jaws share the same seam.
                    float rise=u*u;
                    if(probe>0)rise=Lerp(rise,1.47f*rise*rise*u-1.13f*u,probe);
                    shape.y+=.033f*curve*extent*length*rise;
                }
                return socket+shape;
            }
            ShapeRange(first,mesh.Count,Map);
        }

        // Keep the nose attached to the muzzle as the pad grows. The rim,
        // nostrils and any local decoration share the same point of contact.
        void ShapeNose(int first,int end,Vector3 center)
        {
            float step=genes[Modifier.NosePad];
            if(step==0)return;
            var scale=new Vector3(1+.07f*step,1+.047f*step,1+.037f*step);
            ShapeRange(first,end,p=>center+Vector3.Scale(p-center,scale));
        }

        void ShapeRange(int first,int end,System.Func<Vector3,Vector3> map)
        {
            var joints=new HashSet<int>();
            for(int i=first;i<end;i++)
            {
                mesh.SetPosition(i,map(mesh.Position(i)));
                var w=mesh.WeightAt(i);
                if(w.boneIndex0>jaw)joints.Add(w.boneIndex0);
                if(w.boneIndex1>jaw && w.weight1>0)joints.Add(w.boneIndex1);
            }
            foreach(int joint in joints)pivots[joint]=map(pivots[joint]);
            for(int i=0;i<buds.Count;i++)
            {
                var bud=buds[i];
                if(bud.first>=first && bud.last<=end)
                    buds[i]=(bud.part,bud.first,bud.last,map(bud.socket));
            }
            for(int i=0;i<sprouts.Count;i++)
            {
                var bud=sprouts[i];
                if(bud.first>=first && bud.last<=end)
                    sprouts[i]=(bud.part,bud.rank,bud.first,bud.last,map(bud.socket));
            }
        }
    }
}
