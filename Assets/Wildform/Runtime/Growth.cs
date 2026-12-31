using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep the rig phase continuous across an edit. Growth is a bind-space
        // blend shape, so an unfolding ear can twitch while the animal runs.
        readonly List<(Trait part,int first,int last,Vector3 socket)> buds = new();
        // Newly added eyes, tines and plumes emerge from individual sockets.
        readonly List<(Trait part,int rank,int first,int last,Vector3 socket)> sprouts=new();
        void Sprout(Trait part,int rank,int first,Vector3 socket)
            => sprouts.Add((part,rank,first,mesh.Count,socket));
        int tailStart;
        bool morph;
        void Bud(Trait part,int first,Vector3 socket)
        {
            var slot=Catalogue.Get(part).Slot;
            if(slot==Slot.Back)ShapeBack(part,first,socket);
            else if(part is Trait.BladeFins or Trait.Fins or Trait.GillFrills)ShapeFin(first,socket);
            else SculptAttachment(part,first,socket);
            RecordBud(part,first,socket);
        }
        void RecordBud(Trait part,int first,Vector3 socket)=>buds.Add((part,first,mesh.Count,socket));

        int featherGrowth=-1;
        float featherRetraction;
        void SetFeatherFold(float folded)
        {
            if(featherFold<0)return;
            float remaining=morph?renderer.GetBlendShapeWeight(0):0;
            renderer.SetBlendShapeWeight(featherFold,folded*(100-featherRetraction*remaining));
            if(featherGrowth>=0)renderer.SetBlendShapeWeight(featherGrowth,folded*remaining);
        }

#if UNITY_EDITOR
        // Inspect the fitted part alone. Including the unchanged starter
        // body in its bounds would let a pure size change pass a shape test.
        public static Vector3[] StageGeometry(Genome design,Trait part)
        {
            var c=new Creature(design);
            try
            {
                var shape=new List<Vector3>();
                void Add(int start,int end)
                {
                    for(int i=start;i<end;i++)shape.Add(c.mesh.Position(i));
                }

                var slot=Catalogue.Get(part).Slot;
                if(slot is Slot.Build or Slot.Head or Slot.Neck || part is Trait.Length or Trait.Bulk)
                {
                    for(int i=0;i<c.trunkRings;i++)
                    {
                        var t=c.trunkStations[i];
                        float z=t*(t<0?c.nose:c.rear);
                        if(slot==Slot.Head && z>Occiput+.0001f)continue;
                        if(slot==Slot.Neck && (z<Occiput-.0001f || z>NeckBase+.0001f))continue;
                        int first=c.browRing+i*BodySides;
                        Add(first,first+BodySides);
                    }
                }
                if(slot is Slot.Feet or Slot.Legs)
                {
                    for(int i=0;i<c.pairCount*2;i++)
                    {
                        var l=c.limbs[i];
                        Add(slot==Slot.Feet?l.soleFirst:l.first,slot==Slot.Feet?l.last:l.soleFirst);
                    }
                }
                else foreach(var b in c.AttachmentRanges())
                    if(b.part==part)Add(b.first,b.end);
                return shape.ToArray();
            }
            finally { c.mesh.EndCreature(); }
        }

        // The same ranges that grow from a socket also bound its geometry
        // during the editor's attachment tests. Include the integrated tail.
        public IEnumerable<(Trait part,int first,int end)> AttachmentRanges()
        {
            foreach(var bud in buds)
                yield return (bud.part,bud.first,bud.last);
            if(tailStart>0 && genes.Equipped(Slot.Tail) is Trait part)
                yield return (part,tailStart,tailStart+BodySides*TailRings);
        }
#endif

        // Number new oral arms in pairs. As the ring fills in, the established
        // pairs slide around the mouth instead of jumping to their new angles.
        bool GrowArms(Creature previous,Vector3[] delta)
        {
            if(arms.Count==0 || previous.arms.Count==0 || arms.Count==previous.arms.Count)return false;
            var old=previous.sprouts.FindAll(p=>p.part==Trait.ArmCrown);
            var vertices=previous.model.vertices;
            int index=0;
            foreach(var arm in sprouts)
            {
                if(arm.part!=Trait.ArmCrown)continue;
                if(index==old.Count)break;
                var from=old[index++];
                if(arm.last-arm.first!=from.last-from.first)continue;
                for(int i=arm.first;i<arm.last;i++)
                    delta[i]=vertices[from.first+i-arm.first]-mesh.Position(i);
            }
            return true;
        }

        bool GrowTail(Creature previous,Vector3[] delta)
        {
            if(tailStart==0 || genes.Equipped(Slot.Tail) is not Trait kind ||
               genes.SamePart(previous.genes,kind)) return false;

            // All tails start on the same ring layout. A first tail extends
            // the rounded cap of the pelvis. During a rank change, keep every
            // meridian on the old dock, including its join with the body.
            int end=tailStart+TailRings*BodySides;
            bool continuing=previous.genes.Has(kind);
            if(!continuing)
            {
                float join=TailJoin();
                for(int i=tailStart;i<end;i++)
                {
                    float t=(1+(i-tailStart)/BodySides)/(float)TailRings;
                    float a=(i-tailStart)%BodySides*(2*PI/BodySides);
                    var cap=Reshape(Surface(Lerp(join,rear,t),a));
                    delta[i]=cap-mesh.Position(i);
                }
                var socket=Reshape(new Vector3(0,AxisY(join),join));
                for(int i=end;i<faceFirst;i++)delta[i]=(socket-mesh.Position(i))*.986f;
                return true;
            }

            var vertices=previous.model.vertices;
            // A longer tail can have more rings. Resample from the shared
            // pelvic ring through the old tip, keeping the meridians aligned.
            for(int ring=0;ring<=TailRings;ring++)
            {
                float u=ring*previous.TailRings/(float)TailRings;
                int lower=Min((int)u,previous.TailRings-1);
                for(int j=0;j<BodySides;j++)
                {
                    int i=tailStart+(ring-1)*BodySides+j;
                    int a=previous.tailStart+(lower-1)*BodySides+j;
                    delta[i]=Vector3.Lerp(vertices[a],vertices[a+BodySides],u-lower)-mesh.Position(i);
                }
            }
            int oldEnd=previous.tailStart+previous.TailRings*BodySides;
            bool sameElement=genes.AspectOf(kind)==previous.genes.AspectOf(kind);
            if(sameElement && previous.faceFirst-oldEnd==faceFirst-end)
            {
                for(int i=end;i<faceFirst;i++)delta[i]=vertices[oldEnd+i-end]-mesh.Position(i);
                return true;
            }
            var old=previous.buds.FindAll(b=>b.part==kind && b.first<previous.faceFirst);
            var branches=buds.FindAll(b=>b.part==kind && b.first<faceFirst);
            // Feather and brush fans grow on both sides of the center.
            // Spines instead accumulate from the base out to the tip.
            // An Aspect change can add tongues, plumes or leaves without
            // removing the whole articulated fan between growth stages.
            bool changing=previous.genes[kind]==genes[kind] && !genes.SameAspect(previous.genes,kind);
            int offset=kind==Trait.SpiritTails || kind==Trait.PlumeTail ? (old.Count-branches.Count)/2 : 0;
            for(int j=0;j<branches.Count;j++)
            {
                var branch=branches[j];
                int k=j+offset;
                bool match=sameElement && k>=0 && k<old.Count && old[k].last-old[k].first==branch.last-branch.first;
                for(int i=branch.first;i<branch.last;i++)
                {
                    var p=mesh.Position(i);
                    if(match)delta[i]=vertices[old[k].first+i-branch.first]-p;
                    else if(changing)
                    {
                        var w=mesh.WeightAt(i);
                        var joint=Vector3.Lerp(pivots[w.boneIndex0],pivots[w.boneIndex1],w.weight1);
                        // A fracture or wake can add vertices to a plate.
                        // The established blade remains seated on the dock.
                        delta[i]=sameElement?(branch.socket-p)*.069f:
                            (joint-p)*.23f+(branch.socket-p)*.053f;
                    }
                    else delta[i]=(branch.socket-p)*.973f;
                }
            }
            return true;
        }

        // A new neck inserts extra rings, and lengthening the body changes
        // the tessellation behind it. Sample the old outline at corresponding
        // anatomical stations so the silhouette can still grow smoothly.
        void GrowProfile(Creature previous,Vector3[] delta)
        {
            var old=previous.trunkStations;
            var points=previous.model.vertices;
            int lower=0;
            for(int ring=0;ring<trunkRings;ring++)
            {
                float z=trunkStations[ring];
                while(lower+2<old.Length && old[lower+1]<z)lower++;
                float t=InverseLerp(old[lower],old[lower+1],z);
                for(int j=0;j<BodySides;j++)
                {
                    int a=lower*BodySides+j,i=ring*BodySides+j;
                    delta[i]=Vector3.Lerp(points[a],points[a+BodySides],t)-mesh.Position(i);
                }
            }
            // A longer torso can move every index without changing a single
            // vertex on the tail, face or limbs. Match each region separately.
            void Fit(int first,int end,int oldFirst,int oldEnd)
            {
                if(end-first!=oldEnd-oldFirst)return;
                for(int i=first;i<end;i++)delta[i]=points[oldFirst+i-first]-mesh.Position(i);
            }
            Fit(trunkRings*BodySides,faceFirst,previous.trunkRings*BodySides,previous.faceFirst);
            Fit(faceFirst,faceEnd,previous.faceFirst,previous.faceEnd);
            Fit(faceEnd,mesh.Count,previous.faceEnd,points.Length);
            morph=true;
        }

        // A single shape adjustment keeps the gait phase without allocating a
        // blend shape that would be replaced before it could play.
        void ContinueMotion(Creature previous)
        {
            age=previous.age;
            motion=previous.motion;
            var before=previous.genes;
            // An ear, coat or color edit can happen in the middle of a
            // stance. Keep the contact and knee history on equivalent legs.
            if(pairCount==previous.pairCount && genes.Equipped(Slot.Legs)==before.Equipped(Slot.Legs))
            {
                for(int i=0;i<pairCount*2;i++)
                {
                    var limb=limbs[i];
                    var old=previous.limbs[i];
                    if(limb.root!=old.root || limb.ankle!=old.ankle)continue;
                    limb.flexion=old.flexion;
                    limb.posed=old.posed;
                    limb.supporting=old.supporting;
                    limb.print=old.print;
                    limb.shift=old.shift;
                }
            }
        }

        void PrepareGrowth(Creature previous)
        {
            var before=previous.genes;
            Trait? change=null;
            int differences=0;
            bool profileEdit=true;
            for (int i=0;i<Catalogue.Items.Length;i++)
            {
                Trait trait=(Trait)i;
                if(before.SamePart(genes,trait))continue;
                if(Catalogue.Get(trait).Slot is not (Slot.Head or Slot.Neck or Slot.Build)
                    && trait is not (Trait.Length or Trait.Bulk))profileEdit=false;
                change=trait;
                differences++;
            }
            if (differences==0 || differences>2) return;
            var delta=new Vector3[mesh.Count];
            // Same topology on consecutive ranks allows an exact vertex morph.
            // Fixed follicles and ring indices survive a change of skin
            // Aspect. A new cut of fur or a woven root network can reorder
            // vertices and must still use its own growth sequence.
            bool skinEdit=differences==1 && change is Trait coat && Catalogue.Get(coat).Slot==Slot.Skin &&
                !RootedHide && !previous.RootedHide && genes.SameBasePart(before,coat);
            bool same=previous.model.vertexCount==mesh.Count && previous.trunkRings==trunkRings &&
                (skinEdit || (!change.HasValue || before.AspectOf(change.Value)==genes.AspectOf(change.Value)) &&
                (profileEdit || differences==1 && change.HasValue && before.Has(change.Value) &&
                    Has(change.Value) && change.Value!=Trait.Fur && before.Path(change.Value)==genes.Path(change.Value)));
            bool matchFold=same;
            if(same)
            {
                var vertices=previous.model.vertices;
                for(int i=0;i<mesh.Count;i++) delta[i]=vertices[i]-mesh.Position(i);
                morph=true;
            }
            else
            {
                foreach(var bud in buds)
                {
                    var slot=Catalogue.Get(bud.part).Slot;
                    if ((before.Has(bud.part) && before.Path(bud.part)==genes.Path(bud.part)) || slot==Slot.Feet || slot==Slot.Legs || slot==Slot.Tail) continue;
                    const float retract=.965f;
                    if(bud.part==Trait.Wings)featherRetraction=retract;
                    for(int i=bud.first;i<bud.last;i++) delta[i]=(bud.socket-mesh.Position(i))*retract;
                    morph=true;
                }
                if (previous.stretch!=stretch || previous.width!=width || previous.floor!=floor)
                {
                    for (int i=0;i<mesh.Count;i++)
                    {
                        Vector3 p=mesh.Position(i);
                        float y = (p.y-floor)/height;
                        delta[i].x += p.x*(previous.width/width-1);
                        delta[i].z += (previous.stretch-stretch)*Clamp01(p.z/rump);
                        delta[i].y += (previous.height-height)*y+(previous.floor-floor)*Clamp01(p.y/Max(.01f,floor));
                    }
                    morph=true;
                }
                if(profileEdit)GrowProfile(previous,delta);
                morph |= GrowTail(previous,delta);
                morph |= GrowArms(previous,delta);
                morph |= GrowPairs(previous,delta);
                foreach(var piece in sprouts)
                {
                    if(!before.Has(piece.part) || before[piece.part]>=piece.rank) continue;
                    var basePoint=WarpSkin(piece.first,piece.socket);
                    for(int i=piece.first;i<piece.last;i++)
                        delta[i]=.963f*(basePoint-mesh.Position(i));
                    morph=true;
                }
            }
            // For a new silhouette the old and new vertex indices may be
            // unrelated. Grow newly fitted pieces from their own moving sockets.
            if(!same && differences==1 && change is Trait target && before.Has(target) &&
               genes.Has(target) && (!genes.SameAspect(before,target) ||
                   !morph && before[target]!=genes[target]))
            {
                var slot=Catalogue.Get(target).Slot;
                if(slot is Slot.Legs or Slot.Feet)
                {
                    // Both upgrades share a bud. Never draw the planted toes
                    // back into the hip when a greave or hoof changes topology.
                    for(int j=0;j<2*pairCount;j++)
                    {
                        var l=limbs[j];
                        int first=slot==Slot.Feet?l.soleFirst:l.first;
                        int end=slot==Slot.Feet?l.last:l.soleFirst;
                        for(int i=first;i<end;i++)
                        {
                            var p=mesh.Position(i);
                            var w=mesh.WeightAt(i);
                            Vector3 center=Vector3.Lerp(pivots[w.boneIndex0],pivots[w.boneIndex1],w.weight1);
                            float fade=Tints.Ease(.02f,.21f,p.y);
                            delta[i]=Vector3.Scale(center-p,new Vector3(.194f,.061f,.194f))*fade;
                        }
                    }
                    morph=true;
                }
                var old=previous.buds.FindAll(b=>b.part==target);
                int number=0;
                var points=previous.model.vertices;
                foreach(var b in buds)
                {
                    if(b.part!=target)continue;
                    bool spreading=target==Trait.Quills && before[target]!=genes[target];
                    int index=number++;
                    if(spreading)
                    {
                        // A new row changes all following indices. Keep each
                        // spine near its own flank and sprout new roots in place.
                        index=-1;
                        float closest=.245f*.245f;
                        for(int j=0;j<old.Count;j++)
                        {
                            float distance=(old[j].socket-b.socket).sqrMagnitude;
                            if(distance>=closest)continue;
                            index=j;
                            closest=distance;
                        }
                    }
                    var prior=index>=0 && index<old.Count?old[index]:default;
                    if(spreading && index>=0)old.RemoveAt(index);
                    if(slot is Slot.Tail or Slot.Legs or Slot.Feet)continue;
                    bool unfolding=genes.AspectOf(target)==before.AspectOf(target);
                    bool match=unfolding && prior.last-prior.first==b.last-b.first;
                    float retract=spreading?.965f:unfolding?.061f:.28f;
                    if(target==Trait.Wings)
                    {
                        matchFold=match;
                        featherRetraction=match?0:retract;
                    }
                    for(int i=b.first;i<b.last;i++)
                    {
                        var p=mesh.Position(i);
                        if(match)delta[i]=points[prior.first+i-b.first]-p;
                        else if(slot is Slot.Head or Slot.Neck or Slot.Build)
                        {
                            // Pull the relief inward without sliding the
                            // individual folds along a long, curved neck.
                            delta[i]=new Vector3(-p.x*.083f,0,0);
                        }
                        else
                        {
                            // Keep the established span when an extra layer
                            // opens. A new element grows from a smaller bud.
                            delta[i]=(b.socket-p)*retract;
                        }
                    }
                    morph=true;
                }
            }
            if(!same)
            {
                foreach(var mount in effectRanges)
                {
                    bool opening=!genes.SameAspect(before,mount.part);
                    var socket=mesh.Position(mount.source);
                    for(int i=mount.first;i<mount.end;i++)
                        delta[i]=delta[mount.source]+(opening?.95f:0)*(socket-mesh.Position(i));
                    morph|=opening;
                }
            }
            if(!morph)return;
            model.AddBlendShapeFrame("Growth",100,delta,null,null);

            // Growth interpolates the open bind pose. Interpolate the fold
            // offsets as well, only while the wing is actually tucked.
            if(!matchFold || featherDelta==null || previous.featherFold<0 ||
               previous.model.vertexCount!=mesh.Count)return;
            System.Array.Clear(delta,0,delta.Length);
            previous.model.GetBlendShapeFrameVertices(previous.featherFold,0,delta,null,null);
            bool changed=false;
            for(int i=0;i<delta.Length;i++)
            {
                delta[i]-=featherDelta[i];
                if(delta[i].sqrMagnitude>1e-12f)changed=true;
            }
            if(!changed)return;
            featherGrowth=model.blendShapeCount;
            model.AddBlendShapeFrame("Feather growth",100,delta,null,null);
        }
    }
}
