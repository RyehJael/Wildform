using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static Wildform.Trait;
using static Wildform.Modifier;

namespace Wildform.EditorTools
{
    // Neighbours on a catalogue page can now have independent sockets.
    // Exercise their save, edit and render paths together.
    internal static class AttachmentSlotValidation
    {
        static void Check(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException("Attachment sockets: "+message);
        }

        static void Replay(Genome start,Genome target)
        {
            Check(CreatureCode.TryDecode(CreatureCode.Encode(target),out var decoded) &&
                decoded.Matches(target),"share code");
            var copy=start;
            foreach(var edit in start.StepsTo(target))
            {
                string token=edit.Encode();
                Check(DesignStep.TryDecode(token,out var next),"invalid edit "+token);
                var updated=next.Apply(copy);
                Check(updated!=copy,"stalled edit "+token);
                copy=updated;
            }
            Check(copy.Matches(target),"incomplete replay");
        }

        static void Swap(Genome design,Trait old,Trait replacement,params Trait[] neighbours)
        {
            Check(design.Conflict(replacement)==old,"incorrect conflict for "+replacement);
            var after=design.With(replacement,2);
            Check(!after.Has(old) && after.AspectRank(old)==0 &&
                after.AtSocket(Catalogue.SocketOf(old))==replacement,"swap "+old);
            foreach(var part in neighbours)
            {
                Check(after.AtSocket(Catalogue.SocketOf(part))==part && after[part]==design[part] &&
                    design.AspectRank(part)>0 && design.SameAspect(after,part),"lost neighbour "+part);
                var dials=Modifiers.For(part).Where(m=>design.HasChanges(m.Id)).ToArray();
                Check(dials.Length>0 && dials.All(m=>after.Owner(m.Id)==part && after[m.Id]==design[m.Id]),
                    "lost setting on "+part);
            }
            var history=new Lineage();
            history.Record(design);
            history.Record(after);
            history.Undo();
            Check(history.Current.Matches(design),"undo "+old);
            history.Redo();
            Check(history.Current.Matches(after),"redo "+replacement);
            Replay(new Genome(),design);
            Replay(design,after);
            Replay(after,design);
        }

        internal static void Run()
        {
            var moth=new Genome().With(MothWings,4).With(Wingspan,2).WithAspect(MothWings,Aspect.Moon,3)
                .With(BladeFins,3).With(FinLength,4).WithAspect(BladeFins,Aspect.Fire,5)
                .WithAspectBranch(BladeFins,AspectBranch.Phoenix,2);
            Swap(moth,MothWings,BatWings,BladeFins);
            Swap(moth,BladeFins,MantleFins,MothWings);
            var griffin=Form.All.First(f=>f.Name=="Griffin").Genome.With(WingWidth,2)
                .WithAspect(Wings,Aspect.Sun,4).With(GillFrills,4)
                .With(FinWidth,3).WithAspect(GillFrills,Aspect.Bloom,4);
            Swap(griffin,GillFrills,VeiledFins,Wings);
            var antennae=new Genome().With(Feelers,3).Adjust(CrownLength,1).Adjust(CrownLength,1);
            Check(antennae[CrownLength]==2 && antennae[FeelerLength]==2 &&
                antennae.CanAdjust(CrownLength) && antennae.HasChanges(CrownLength),"legacy feeler adjustments");
            var horn=antennae.With(Horn,3).With(CrownLength,4);
            Check(horn[FeelerLength]==2 && horn[CrownLength]==4 &&
                horn.With(Horn,0).Matches(antennae),"independent crown adjustments");
            Replay(antennae,horn);
            var crest=new Genome().With(Feelers,3).With(FeelerLength,2).WithAspect(Feelers,Aspect.Storm,4)
                .With(Tusks,3).With(TuskLength,3).WithAspect(Tusks,Aspect.Frost,2)
                .With(Horn,3).With(CrownLength,4).WithAspect(Horn,Aspect.Sun,5);
            Swap(crest,Horn,Antlers,Feelers,Tusks);
            var face=new Genome().With(Snout,3).With(MuzzleLength,2)
                .With(Barbels,4).With(BarbelLength,3).WithAspect(Barbels,Aspect.Frost,4);
            Swap(face,Snout,Beak,Barbels);
            var back=new Genome().With(Shell,4).With(BackHeight,2).WithAspect(Shell,Aspect.Bloom,4)
                .With(FlowMane,5).With(HairSilver,2).WithAspect(FlowMane,Aspect.Moon,5)
                .WithAspectBranch(FlowMane,AspectBranch.Aurora,5);
            Swap(back,Shell,Plates,FlowMane);
            Swap(back,FlowMane,Mane,Shell);

            // Add pectorals under an existing wing. Require separate roots,
            // both surface owners and a real skinned growth transition.
            var scene=EditorSceneManager.NewPreviewScene();
            var baked=new Mesh{indexFormat=IndexFormat.UInt32};
            try
            {
                var parent=new GameObject("Paired attachments");
                SceneManager.MoveGameObjectToScene(parent,scene);
                var shader=Resources.Load<Shader>("Wildform/Porcelain");
                void Fit(Genome design,Trait wing,Trait fin)
                {
                    using var start=new Creature(parent.transform,design.With(fin,0),shader);
                    using var c=new Creature(parent.transform,design,shader,start);
                    int growth=c.Model.GetBlendShapeIndex("Growth");
                    Check(growth>=0,"missing growth on "+fin);
                    var owners=new List<Vector4>();
                    c.Model.GetUVs(4,owners);
                    foreach(var part in new[]{wing,fin})
                    {
                        var pair=c.AttachmentRanges().Where(r=>r.part==part).ToArray();
                        Check(pair.Length==2 && pair.All(r=>owners[r.first].w>.99f &&
                            Mathf.RoundToInt(owners[r.first].z)==1+(int)part),"surface ownership on "+part);
                    }
                    var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                    var flight=Array.Find(skin.bones,b=>b.name=="Wing root 1");
                    var paddle=Array.Find(skin.bones,b=>b.name=="Fin root 1");
                    Check(flight && paddle && flight!=paddle,"paired rig on "+wing);
                    c.Animate(.04f,MotionSpeed.Idle,null,1,.25f);
                    Check(skin.GetBlendShapeWeight(growth)>0,"no growing "+fin);
                    var a=flight.localRotation;
                    var b=paddle.localRotation;
                    for(int i=0;i<54;i++)c.Animate(1/30f,MotionSpeed.Fast,null,1,1);
                    Check(Quaternion.Angle(a,flight.localRotation)>.01f &&
                        Quaternion.Angle(b,paddle.localRotation)>.01f,"idle chain on "+wing+" and "+fin);
                    skin.BakeMesh(baked);
                    Check(baked.vertices.All(p=>float.IsFinite(p.sqrMagnitude)),"invalid pose "+fin);
                }
                Fit(moth,MothWings,BladeFins);
                Fit(griffin,Wings,GillFrills);
                Fit(griffin.With(VeiledFins,4).WithAspect(VeiledFins,Aspect.Fire,5),Wings,VeiledFins);
                var layered=back.With(Sail,4).WithAspect(Sail,Aspect.Fire,3);
                using var sail=new Creature(parent.transform,layered,shader);
                foreach(var mat in sail.Root.GetComponent<SkinnedMeshRenderer>().sharedMaterials)
                {
                    var dorsal=mat.GetVector("_BackStyle");
                    var hair=mat.GetVector("_ManeStyle");
                    Check(dorsal.w==1+(int)Sail && hair.w==1+(int)FlowMane && hair.y>dorsal.y,
                        "mane and dorsal wind on "+mat.name);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(baked);
                EditorSceneManager.ClosePreviewScene(scene);
            }
            Debug.Log("Wildform paired attachments passed. Five secondary sockets, seven swaps, three animated rigs and independent mane motion.");
        }
    }
}
