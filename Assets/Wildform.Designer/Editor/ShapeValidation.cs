using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Wildform.Trait;
using static Wildform.Modifier;
using Object=UnityEngine.Object;

namespace Wildform.EditorTools
{
    public static class ShapeValidation
    {
        static void Require(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException("Wildform shape validation failed for "+message);
        }

        static void RoundTrip(Genome g,string label)
        {
            var code=CreatureCode.Encode(g);
            Require(code.Length<=512 && CreatureCode.TryDecode(code,out var loaded) &&
                loaded.Matches(g) && CreatureCode.Encode(loaded)==code,label+" transfer");
        }

        static int Rebuild(Genome current,Genome target)
        {
            int count=0;
            foreach(var edit in current.StepsTo(target))
            {
                Require(DesignStep.TryDecode(edit.Encode(),out var command) &&
                    command.Equals(edit),"replay token "+edit.Part);
                Require(command.CanApply(current),"blocked valid step "+edit.Part);
                var next=command.Apply(current);
                Require(++count<=5000 && Math.Abs(edit.Direction)==1 && current!=next,"stalled at "+edit.Part);
                int delta=edit.Kind switch {
                    EditKind.Part=>next[edit.Part]-current[edit.Part],
                    EditKind.Shape=>next[edit.Modifier]-current[edit.Modifier],
                    EditKind.Style=>next[edit.Style]-current[edit.Style],
                    EditKind.AspectBranch=>next.AspectBranchRank(edit.Part)-
                        (current.AspectBranchOf(edit.Part)==edit.Path?current.AspectBranchRank(edit.Part):0),
                    _=>next.AspectRank(edit.Part)-(current.AspectOf(edit.Part)==edit.Aspect?current.AspectRank(edit.Part):0)
                };
                Require(delta==edit.Direction,"non-unit edit at "+edit.Part);
                current=next;
            }
            Require(current.Matches(target) && current.Encode()==target.Encode(),"rebuild "+target.Encode());
            return count;
        }

        public static void Rules()
        {
            var used=new HashSet<Modifier>();
            var blank=new Genome();
            int settings=0,parts=0;
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                var profile=Modifiers.For(part);
                Require(profile.Count is >0 and <=4,part+" should fit on one detail page");
                var example=blank.Equip(part);
                Require(example.Has(part) && example.Equip(part)==example && example.PartCount==1,"fit "+part);
                Require(profile.Select(p=>p.Id).Distinct().Count()==profile.Count,part+" duplicate");
                foreach(var info in profile)
                {
                    var id=info.Id;
                    var fitted=id==LegSpacing && !example.CanAdjust(id)?example.With(LegPairs,2):example;
                    if(used.Add(id))
                        for(int n=info.Min;n<info.Max;n++)
                            Require(info.Format(n)!=info.Format(n+1),id+" identical labels at "+n);
                    string label=part+" "+id;
                    int start=fitted[id];
                    Require(Modifiers.Get(id).Id==id && info.Min<=start && start<=info.Max &&
                        info.Min<info.Max && !string.IsNullOrEmpty(info.Label),label+" limits");
                    Require(!blank.CanAdjust(id) && blank.With(id,info.Max)==blank && fitted.Owner(id)==part,label+" socket");
                    Require(!fitted.HasChanges(id) && fitted.Default(id)==start && fitted.Reset(id)==fitted,label+" default");
                    Require(fitted.Adjust(id,0)==fitted,label+" zero");
                    foreach(int direction in new[]{-1,1})
                    {
                        int limit=direction<0?info.Min:info.Max;
                        var edge=fitted.With(id,direction*999);
                        var atLimit=new DesignStep(part,id,direction);
                        Require(edge[id]==limit && edge.Adjust(id,direction)==edge && !atLimit.CanApply(edge) &&
                            atLimit.Apply(edge)==edge,label+" bounds");
                        if(limit==start)continue;
                        var edit=new DesignStep(part,id,direction*100);
                        var changed=edit.Apply(fitted);
                        Require(changed[id]==start+direction && changed.Reset(id).Matches(fitted) &&
                            changed.Adjust(id,-direction).Matches(fitted),label+" single step");
                        Require(edge.HasChanges(id) && !fitted.SamePart(edge,part) && edge.ResetShape(part).Matches(example) &&
                            edge.ModifierCount==fitted.ModifierCount+1 &&
                            edge.Growth==fitted.Growth && edge.Count==fitted.Count,label+" isolation");
                        Require(edge.With(part,0).Matches(blank),label+" removal");
                        RoundTrip(edge,label);
                        Require(Rebuild(fitted,edge)==Math.Abs(limit-start),label+" reachability");
                    }
                    settings++;
                }
                parts++;
            }
            Require(used.Count==Modifiers.Active.Count && used.SetEquals(Modifiers.Active.Select(m=>m.Id)),
                "available modifier catalogue");
            var ruff=blank.With(Mane,5);
            Require(ruff.ModifierCount==0 && ruff[HairLength]>0 && ruff[HairVolume]>0 &&
                ruff[HairFlow]>0 && ruff[HairCurl]>0 && ruff[HairTrail]==0,"natural stage five mane");
            foreach(var id in new[]{HairLength,HairVolume,HairFlow,HairCurl,HairTrail})
                Require(!used.Contains(id) && !ruff.CanAdjust(id) && ruff.Adjust(id,1)==ruff,"retired "+id);
            var single=blank.Equip(Crawler).With(LegPairs,1);
            Require(!single.CanAdjust(LegSpacing) && single.Adjust(LegSpacing,1)==single &&
                single.With(LegPairs,2).Adjust(LegSpacing,1).With(LegPairs,1).Matches(single),"nothing to space at one pair");
            var linked=blank.Equip(Segmented).With(Segments,17).With(BodyThickness,8).With(BodyLength,-4);
            var more=linked.Adjust(Segments,1);
            Require(more.ModifierCount==3 && more[Segments]==18 && more[BodyLength]==-4 && more[BodyThickness]==8 &&
                more.Adjust(BodyLength,1)[Segments]==18,"independent pitch and count");
            var shortBody=blank.Equip(Segmented).With(BodyLength,-6);
            var walking=shortBody.Equip(FlushNeck).Equip(Crawler).Equip(FineHead);
            Require(walking[Segments]==shortBody[Segments] && walking.With(Segments,6).With(Crawler,0)[Segments]==6,
                "shoulder clearance must preserve links");
            var switched=linked.Equip(Sinuous);
            Require(!switched.HasChanges(Segments) && !switched.CanAdjust(Segments) &&
                switched[BodyLength]==-4 && switched[BodyThickness]==8,"shared trunk dimensions");
            var classic=blank.Equip(Length).With(BodyThickness,3).With(Taper,7).With(Posture,-4);
            var fuller=classic.Equip(Bulk).With(Length,0);
            var plain=fuller.Equip(Lithe).With(Bulk,0);
            Require(classic.ModifierCount==3 && fuller.Owner(BodyThickness)==Bulk && plain.Owner(Posture)==Lithe &&
                plain[BodyThickness]==3 && plain[Taper]==7 && plain[Posture]==-4 &&
                plain.With(Lithe,0).Empty && plain.With(Lithe,0).ModifierCount==0,"classic body controls");
            Require(linked.Equip(Length).Owner(BodyLength)==Segmented,"one length per segment");
            Rebuild(classic,plain);
            var layered=linked.Equip(Wings).With(Branch.SoaringWings,4).WithAspect(Wings,Aspect.Fire,3)
                .With(WingSweep,7).With(Wingspan,4);
            var small=layered.With(Wings,1);
            Require(small[Branch.SoaringWings]==4 && small.AspectRank(Wings)==3 &&
                small[WingSweep]==7 && small[Wingspan]==4,"retain independent layers");
            Require(small.With(Wings,0).Matches(linked) && small.Equip(BatWings).Matches(linked.Equip(BatWings)) &&
                small.Equip(BladeFins).With(BladeFins,0).Matches(small),
                "remove dependent anatomy");
            var maximal=blank.With(Streamlined,2).With(Branch.Rorqual,2).Equip(CrescentTail)
                .With(Branch.FlukeTail,4).WithAspect(CrescentTail,Aspect.Bloom,4).Equip(DorsalFin).With(Dorsals,8);
            RoundTrip(maximal,"extended code");
            string record=CreatureCode.Encode(maximal);
            int pos=record.LastIndexOf('~');
            for(int i=pos;i<record.Length;i++)
                Require(!CreatureCode.TryDecode(record.Substring(0,i),out _),"truncated modern record "+i);
            Require(CreatureCode.TryDecode(record.Substring(0,pos+1)+"MAA",out var styleOnly) &&
                styleOnly[Branch.FlukeTail]==4 && !styleOnly.HasChanges(Dorsals),"style-only marker");
            foreach(string suffix in new[]{"M","M!","MAB","MAF8","MAQA","MAf8=","MAv8","001200000000","M"+new string('A',141)})
                Require(!CreatureCode.TryDecode(record.Substring(0,pos+1)+suffix,out _),"bad payload "+suffix);
            // Fill every free socket and choose the longest profile in every
            // exclusive one. Include the widest paths field, aspects and a
            // final nonzero setting so trailing zeroes cannot shorten the test.
            var full=blank;
            foreach(var free in Catalogue.Groups.SelectMany(g=>g).Where(t=>Catalogue.Get(t).Slot==Slot.Free))
                full=full.Equip(free);
            foreach(var group in Catalogue.Groups.SelectMany(g=>g).GroupBy(Catalogue.SocketOf))
                if(group.Key!=Slot.Free)full=full.Equip(group.OrderByDescending(t=>Modifiers.For(t).Count).First());
            full=full.Equip(BroadHead).With(Branch.BaleenHead,4).WithAspect(full.Equipped(Slot.Feet).Value,Aspect.Storm,5);
            Genome Fill(Genome basis)
            {
                int available=0;
                for(int i=0;i<Modifiers.Count;i++)
                {
                    var id=(Modifier)i;
                    if(!basis.Owner(id).HasValue)continue;
                    available++;
                    var info=Modifiers.Get(id);
                    basis=basis.With(id,basis[id]==info.Max?info.Min:info.Max);
                    Require(basis.HasChanges(id),"maximal code "+id);
                }
                Require(available==basis.ModifierCount,"mixed controls");
                return basis;
            }
            int Envelope(Genome design)
            {
                string code=CreatureCode.Encode(design);
                Require(code.Length+2<=512 && CreatureCode.TryDecode(code+"\r\n",out var all) &&
                    design.Matches(all) && CreatureCode.Encode(all)==code,"full transfer envelope");
                return code.Length;
            }
            // A shorter editor profile can occupy more bytes when it has
            // reserved positions from older designs. Stress both layouts.
            var dense=full;
            // Exercise the previous single-attachment envelope as well as the
            // wider, always packed format used when sockets are layered.
            foreach(var accessory in new[]{Slot.Mane,Slot.Fins,Slot.Barbels,Slot.Tusks,Slot.Antennae,Slot.Back})
                if(dense.AtSocket(accessory) is Trait old)dense=dense.With(old,0);
            foreach(var part in new[]{Streamlined,ManyEyes,Snout,Antlers,Haunches,TuftTail,MothWings,Mane,Rosettes,Fur})
                dense=dense.Equip(part);
            // A crest trades an antler control for two extra journal positions.
            // Test both widths with the full, unpacked Aspect field.
            var crested=Fill(dense.Equip(CranialBlade).With(Branch.TwinCrest,5));
            Envelope(crested);
            Envelope(Fill(dense.Equip(BatWings).With(Branch.CrescentWings,5)));
            Rebuild(blank,crested);
            dense=Fill(dense);
            int plainSize=Envelope(dense);
            foreach(var part in Catalogue.Groups.SelectMany(g=>g))
                if(dense.Has(part) && Aspects.Supports(part))
                    dense=dense.WithAspect(part,Aspect.Moon,5).WithAspectBranch(part,AspectBranch.Eclipse,5);
            int packedSize=Envelope(dense);
            Require(packedSize<plainSize && dense.AspectCount>1,"packed aspect paths");
            Envelope(Fill(full.Equip(CranialBlade).With(Branch.HatchetCrest,5)
                .WithAspect(CranialBlade,Aspect.Moon,5).WithAspectBranch(CranialBlade,AspectBranch.Aurora,5)));
            full=Fill(full);
            int standardSize=Envelope(full);
            var allPaths=full;
            foreach(var part in Catalogue.Groups.SelectMany(g=>g))
                if(full.Has(part) && Aspects.Supports(part))
                    allPaths=allPaths.WithAspect(part,Aspect.Moon,5).WithAspectBranch(part,AspectBranch.Aurora,5);
            Require(allPaths.AspectCount>=12 && Envelope(allPaths)<=510,"layered transfer envelope");
            Rebuild(blank,allPaths);
            Rebuild(blank,full);
            Rebuild(full,blank);
            var dyes=blank.Equip(Verdant).Equip(Amber).Equip(Melanism)
                .With(VerdantHue,7).With(AmberHue,-11).With(MelaninLightness,8);
            var warmer=dyes.With(Verdant,0);
            Require(warmer[VerdantHue]==0 && warmer[AmberHue]==-11 && warmer[MelaninLightness]==8 &&
                warmer.ResetShape(Amber).Matches(blank.Equip(Amber).Equip(Melanism).With(MelaninLightness,8)),
                "pigments retain separate owners");
            var rng=new System.Random(692);
            int steps=Rebuild(layered,maximal);
            var last=maximal;
            for(int i=0;i<100;i++)
            {
                var g=blank;
                foreach(var group in Catalogue.Groups)
                {
                    if(rng.Next(4)==0)continue;
                    var part=group[rng.Next(group.Length)];
                    g=g.With(part,rng.Next(1,6));
                    var styles=Branches.For(part);
                    if(styles.Length>0 && rng.Next(2)==0)g=g.With(styles[rng.Next(styles.Length)].Id,rng.Next(1,6));
                    if(Aspects.Supports(part) && rng.Next(3)==0)g=g.WithAspect(part,Aspects.All[rng.Next(Aspects.All.Length)],rng.Next(1,6));
                    if(g.AspectRank(part)==AspectBranches.UnlockRank && rng.Next(2)==0)
                        g=g.WithAspectBranch(part,AspectBranches.For(g.AspectOf(part))[rng.Next(2)].Id,rng.Next(1,6));
                    foreach(var info in Modifiers.For(part))
                        if(rng.Next(2)==0)g=g.With(info.Id,rng.Next(info.Min,info.Max+1));
                }
                RoundTrip(g,"mixed "+i);
                steps+=Rebuild(last,g);
                last=g;
            }
            int commands=Transfers(linked);
            Controls();
            Debug.Log($"Wildform shape rules passed. {commands} commands, {parts} parts, {used.Count} modifiers, {settings} settings, {steps} mixed edits, {standardSize} characters for {full.ModifierCount} simultaneous settings. Dense layouts {plainSize} plain, {packedSize} branched.");
        }

        static int Transfers(Genome start)
        {
            var tokens=new HashSet<string>();
            void Check(DesignStep edit)
            {
                var token=edit.Encode();
                Require(edit.IsValid && tokens.Add(token) &&
                    DesignStep.TryDecode(token,out var parsed) && parsed.Equals(edit),"non-unique edit "+token);
            }
            foreach(int by in new[]{-1,1})
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                Check(new DesignStep(part,by));
                foreach(var style in Branches.For(part))Check(new DesignStep(style.Id,by));
                if(Aspects.Supports(part))
                {
                    foreach(var aspect in Aspects.All)Check(new DesignStep(part,aspect,by));
                    foreach(var path in AspectBranches.All)Check(new DesignStep(part,path.Id,by));
                }
                foreach(var info in Modifiers.For(part))
                    Check(new DesignStep(part,info.Id,by));
            }
            foreach(string bad in new[]{null,"","0P0","+P","-P00","-P109","-P999","+A1.0","+A1.7",
                "+B0.0","-B1.13","+B15.1","+B1.01","+B2.","+B1","+S999","+M12.2","+M0.","+M0.000","+M8.999","+Z2","-P0 ","+M1.2.3","-M1.9999999"})
                Require(!DesignStep.TryDecode(bad,out _),"invalid token "+bad);
            var history=new Lineage();
            var mirror=history.Current;
            int changes=0;
            history.Changed+=(before,after)=>
            {
                Require(mirror.Matches(before) && !before.Matches(after),"live change order");
                foreach(var edit in before.StepsTo(after))mirror=edit.Apply(mirror);
                Require(mirror.Matches(after) && after==history.Current,"live replay");
                changes++;
            };
            history.Undo();
            history.Record(start);
            history.Record(start);
            int cursor=history.Cursor;
            history.Record(start.Adjust(Segments,1));
            history.Record(start);
            history.Record(start.Equip(Wings));
            history.Record(start.Equip(MothWings));
            history.Undo();
            var recorded=history.Edits(cursor);
            history.Redo();
            history.Record(new Genome());
            Require(changes==8 && mirror.Empty,"live edits include undo and redo once each");
            var progress=start;
            int steps=0;
            foreach(var edit in recorded)
            {
                progress=edit.Apply(progress);
                steps++;
                if(steps==2)Require(progress.Matches(start),"reversal in saved history");
            }
            Require(steps==2+Genome.BaseStage(Wings) && progress.Matches(start.Equip(Wings)),
                "replay snapshot excludes undone and subsequent edits");
            var stale=new DesignStep(BatWings,Wingspan,1);
            Require(!stale.CanApply(progress) && stale.Apply(progress)==progress,"ignore edit from replaced part");
            Require(!new DesignStep(Branch.SoaringWings,1).CanApply(start) &&
                !new DesignStep(Wings,Aspect.Fire,-1).CanApply(progress) &&
                !default(DesignStep).CanApply(start),"require compatible base and direction");
            return tokens.Count;
        }

        // Test the public runtime exactly as a game receiving one edit at a
        // time. Every intermediate design is a possible save point.
        [UnityEditor.MenuItem("Wildform/Validate recipe replay")]
        public static void Replay()
        {
            var forms=Form.All.Concat(Variations.All).Append(new Form("Blank",new Genome())).ToArray();
            int total=0,longest=0;
            foreach(var start in forms)
            foreach(var target in forms)
            {
                string route=start.Name+" to "+target.Name;
                int length=0;
                var g=start.Genome;
                var history=new Lineage();
                history.Record(g);
                int cursor=history.Cursor;
                foreach(var edit in g.StepsTo(target.Genome))
                {
                    if(++length>5000 || !DesignStep.TryDecode(edit.Encode(),out var step) || !step.CanApply(g))
                        throw new InvalidOperationException(route+" failed to apply "+edit.Part);
                    var next=step.Apply(g);
                    if(!next.Matches(target.Step(g,step.Part)) ||
                        !CreatureCode.TryDecode(CreatureCode.Encode(next),out var saved) || !next.Matches(saved))
                        throw new InvalidOperationException(route+" diverged at "+step.Encode());
                    g=next;
                    history.Record(g);
                }
                Require(g.Matches(target.Genome),route+" final state");
                var replay=start.Genome;
                foreach(var edit in history.Edits(cursor))replay=edit.Apply(replay);
                Require(replay.Matches(target.Genome),route+" replay");
                longest=Math.Max(longest,length);
                total+=length;
            }
            Debug.Log($"Wildform replay passed. {forms.Length*forms.Length} routes, {total} steps, longest route {longest}.");
        }

        // Both the geometry and surface studies cover base stages independently
        // of which parts can receive an aspect.
        internal static bool HasStageGeometry(Trait part) => part is Length or Bulk ||
            Catalogue.Get(part).Slot is not (Slot.Free or Slot.Skin or Slot.Marking or Slot.Affinity);

        // Exercise actual geometry and the GPU spine sample field. A valid
        // code alone cannot catch a detached hinge or a silent motion edit.
        // Compare corresponding vertices after removing translation and
        // independent X/Y/Z scaling. New geometry can also introduce an
        // entirely different topology, such as the next pair of limbs.
        [UnityEditor.MenuItem("Wildform/Check base stage shapes")]
        public static void Stages()
        {
            int count=0,corresponding=0;
            void CompareStages(Trait part,string name,Func<int,Genome> grow)
            {
                Vector3[] previous=null;
                for(int rank=1;rank<=Catalogue.MaxRank;rank++)
                {
                    string label=name+" stage "+rank;
                    var points=Creature.StageGeometry(grow(rank),part);
                    Require(points.Length>0,"empty "+label);
                    var box=new Bounds(points[0],Vector3.zero);
                    foreach(var p in points)box.Encapsulate(p);
                    var size=box.size;
                    Require(float.IsFinite(size.sqrMagnitude) && size.sqrMagnitude>0,"invalid "+label);
                    var scale=new Vector3(1/Mathf.Max(.001f,size.x),1/Mathf.Max(.001f,size.y),1/Mathf.Max(.001f,size.z));
                    var center=box.center;
                    for(int i=0;i<points.Length;i++)points[i]=Vector3.Scale(points[i]-center,scale);
                    if(previous!=null)
                    {
                        count++;
                        if(previous.Length==points.Length)
                        {
                            float change=0;
                            for(int i=0;i<points.Length;i++)change+=(points[i]-previous[i]).sqrMagnitude;
                            Require(change>points.Length*1e-6f,label+" only changes size or placement");
                            corresponding++;
                        }
                    }
                    previous=points;
                }
            }
            var crane=Variations.All.Single(f=>f.Name=="Iskella").Genome;
            Require(crane.CanFly && crane[LegPairs]==1 && crane.Has(Stilts) && crane.Has(Talons)
                && crane[Branch.SwanNeck]==5 && crane[Branch.ProbingBeak]==5,"Iskella anatomy");
            foreach(var edit in new Genome().StepsTo(crane))
                if(edit.Kind==EditKind.Shape)
                    Require(Modifiers.For(edit.Part).Any(m=>m.Id==edit.Modifier) &&
                        edit.Modifier is not (CoatHue or IrisHue or Saturation or Lightness),
                        "Iskella hidden detail or pigment "+edit.Modifier);
            foreach(var part in Catalogue.Groups.SelectMany(row=>row).Where(p=>crane.Has(p)))
            {
                Require(Modifiers.For(part).Count<=3,"Iskella details on "+part);
                var region=part==Feathers?Upright:part;
                CompareStages(region,"Iskella "+part,rank=>crane.With(part,rank));
                if(part is not (Wings or PlumeCrest or Feathers or PlumeTail or Talons))continue;
                Require(crane.AspectOf(part)==Aspect.Frost && crane.AspectBranchOf(part)==AspectBranch.Snowfall,
                    "Iskella local Frost on "+part);
                var ice=crane.WithAspectBranch(part,AspectBranch.Snowfall,0);
                CompareStages(region,"Iskella Frost "+part,rank=>ice.WithAspect(part,Aspect.Frost,rank));
                CompareStages(region,"Iskella Snowfall "+part,rank=>crane.WithAspectBranch(part,AspectBranch.Snowfall,rank));
            }
            CompareStages(ArchNeck,"Swan neck",rank=>crane.With(Branch.SwanNeck,rank));
            CompareStages(Beak,"Probing beak",rank=>crane.With(Branch.ProbingBeak,rank));
            foreach(var part in Catalogue.Groups.SelectMany(row=>row))
            {
                if(!HasStageGeometry(part))continue;
                var basis=new Genome();
                if(Catalogue.Get(part).Slot==Slot.Feet)basis=basis.Equip(Striders);
                if(part==FlowMane)basis=basis.Equip(ArchNeck);
                CompareStages(part,part.ToString(),rank=>basis.With(part,rank));
            }
            var crest=new Genome().With(CranialBlade,5);
            foreach(var style in Branches.For(CranialBlade))
                CompareStages(CranialBlade,style.Id.ToString(),rank=>crest.With(style.Id,rank));
            CheckSwimmerNeck(Form.All.Single(f=>f.Name=="Shark"));
            CheckSwimmerNeck(Variations.All.Single(f=>f.Name=="Dolphin"));
            // The flowering ridge is fitted after the legs. Its scutes must
            // still grow with the base stage even at full Orchard strength.
            var garden=Variations.All.Single(f=>f.Name=="Vespertine").Genome;
            foreach(var part in Catalogue.Groups.SelectMany(row=>row).Where(part=>garden.Has(part)))
                Require(Modifiers.For(part).Count<=3,"Vespertine details on "+part);
            CompareStages(Plates,"Orchard ridge",rank=>garden.With(Plates,rank));

            var orchid=Variations.All.Single(f=>f.Name=="Velisca").Genome;
            foreach(var part in Catalogue.Groups.SelectMany(row=>row).Where(part=>orchid.Has(part)))
                Require(Modifiers.For(part).Count<=3,"Velisca details on "+part);
            foreach(var edit in new Genome().StepsTo(orchid))
                if(edit.Kind==EditKind.Shape)
                    Require(Modifiers.For(edit.Part).Any(d=>d.Id==edit.Modifier),"Velisca hidden detail "+edit.Modifier);
            // Each orchid surface must respond both to its host's stage
            // and to the five steps of unfurling on the Orchard path.
            foreach(var part in new[]{Beak,Barbels,FrilledEars,GillFrills})
            {
                CompareStages(part,"Orchard "+part,rank=>orchid.With(part,rank));
                CompareStages(part,part+" unfurling",rank=>orchid.WithAspectBranch(part,AspectBranch.Orchard,rank));
            }
            var kelp=Variations.All.Single(f=>f.Name=="Nereth").Genome;
            Require(kelp.Swims && !kelp.CanFly && !kelp.AtSocket(Slot.Legs).HasValue,"Nereth swimming rig");
            foreach(var part in Catalogue.Groups.SelectMany(row=>row).Where(part=>kelp.Has(part)))
                Require(Modifiers.For(part).Count<=3,"Nereth details on "+part);
            foreach(var edit in new Genome().StepsTo(kelp))
                if(edit.Kind==EditKind.Shape)
                    Require(Modifiers.For(edit.Part).Any(d=>d.Id==edit.Modifier),"Nereth hidden detail "+edit.Modifier);
            foreach(var part in new[]{Snout,LongEars,VeiledFins,ForkedTail})
            {
                CompareStages(part,"Kelp "+part,rank=>kelp.With(part,rank));
                CompareStages(part,part+" Orchard",rank=>kelp.WithAspectBranch(part,AspectBranch.Orchard,rank));
            }
            CompareStages(Barbels,"Dew strands",rank=>kelp.With(Barbels,rank));
            CompareStages(Barbels,"Dew growth",rank=>kelp.WithAspect(Barbels,Aspect.Bloom,rank));

            var ray=Variations.All.Single(f=>f.Name=="Vaulith").Genome;
            Require(ray.CanFly && !ray.AtSocket(Slot.Legs).HasValue && !ray.AtSocket(Slot.Feet).HasValue &&
                ray[Branch.RayBody]>0 && ray[TailPairs]==1 && ray[EyePairs]==3,"Vaulith anatomy");
            foreach(var edit in new Genome().StepsTo(ray))
                if(edit.Kind==EditKind.Shape)
                    Require(Modifiers.Supports(edit.Part,edit.Modifier) &&
                        edit.Modifier is not (CoatHue or IrisHue or Saturation or Lightness),
                        "Vaulith hidden detail or pigment "+edit.Modifier);
            foreach(var part in Catalogue.Groups.SelectMany(row=>row).Where(part=>ray.Has(part)))
            {
                Require(Modifiers.For(part).Count<=3,"Vaulith details on "+part);
                // Skin has no separate attachment. Sample its embossed torso rings.
                var region=part==Sleek?Streamlined:part;
                CompareStages(region,"Vaulith "+part,rank=>ray.With(part,rank));
                if(!Aspects.Supports(part))continue;
                Require(ray.AspectOf(part)==Aspect.Storm && ray.AspectBranchOf(part)==AspectBranch.Lightning,
                    "Vaulith local Storm on "+part);
                CompareStages(region,part+" Lightning",rank=>ray.WithAspectBranch(part,AspectBranch.Lightning,rank));
            }
            CompareStages(Streamlined,"Ray body",rank=>ray.With(Branch.RayBody,rank));
            CompareStages(WedgeHead,"Jackal head",rank=>ray.With(Branch.JackalHead,rank));
            CompareStages(BatWings,"Crescent wings",rank=>ray.With(Branch.CrescentWings,rank));
            CompareStages(BatWings,"Plain crescent",rank=>ray.WithAspect(BatWings,Aspect.None,0).With(Branch.CrescentWings,rank));
            CheckStormShapes(ray);
            Debug.Log($"Wildform base stage shapes passed. {count} transitions, {corresponding} normalized comparisons, "+
                $"{count-corresponding} changes in vertex count.");
        }

        static void CheckStormShapes(Genome ray)
        {
            float Height(Genome g)
            {
                var horns=Creature.StageGeometry(g,SweptHorns);
                return horns.Max(p=>p.y)-horns.Min(p=>p.y);
            }
            float charged=Height(ray);
            var wings=Creature.StageGeometry(ray,BatWings);
            var storm=ray.WithAspectBranch(BatWings,AspectBranch.Lightning,0);
            var natural=ray.WithAspect(SweptHorns,Aspect.None,0);
            var baseStorm=ray.WithAspectBranch(SweptHorns,AspectBranch.Lightning,0);
            var brushes=ray.WithAspectBranch(SpiritTails,AspectBranch.Lightning,0);
            void CheckFan(Genome g)
            {
                var points=Creature.StageGeometry(g,SpiritTails);
                float min=points.Min(p=>p.x),max=points.Max(p=>p.x);
                Require(Mathf.Abs(min+max)<.08f*(max-min),"Unbalanced Spirit tails "+g.AspectBranchOf(SpiritTails));
            }
            Require(Height(natural)>.6f*charged,"Flattened uncharged horns");
            for(int rank=1;rank<=Catalogue.MaxRank;rank++)
            {
                var g=natural.WithAspect(SweptHorns,Aspect.Storm,rank);
                Require(Height(g)>.6f*charged,"Flattened Storm horns "+rank);
                var web=Creature.StageGeometry(storm.WithAspect(BatWings,Aspect.Storm,rank),BatWings);
                Require(web.Length==wings.Length && web.Zip(wings,(p,q)=>(p-q).magnitude).Max()<.3f,
                    "Crescent outline changed under Storm "+rank);
                CheckFan(brushes.WithAspect(SpiritTails,Aspect.Storm,rank));
                CheckFan(brushes.WithAspectBranch(SpiritTails,AspectBranch.Tempest,rank));
                foreach(var path in AspectBranches.For(Aspect.Storm))
                    Require(Height(baseStorm.WithAspectBranch(SweptHorns,path.Id,rank))>.6f*charged,
                        "Flattened "+path.Id+" horns "+rank);
            }
        }

        static void CheckSwimmerNeck(Form form)
        {
            // Follow each longitudinal line of skin through consecutive
            // cross sections. Check both a single crease and repeated folds.
            var points=Creature.StageGeometry(form.Genome,FlushNeck);
            int sides=points.TakeWhile(p=>Mathf.Approximately(p.z,points[0].z)).Count();
            Require(sides>2 && points.Length%sides==0 && points.Length>=3*sides,form.Name+" neck rings");
            for(int side=0;side<sides;side++)
            {
                float turning=0;
                for(int i=side+sides;i<points.Length-sides;i+=sides)
                {
                    var before=points[i]-points[i-sides];
                    var after=points[i+sides]-points[i];
                    float angle=Vector3.Angle(before,after);
                    Require(before.z>0 && after.z>0 && angle<8,form.Name+" neck crease");
                    turning+=angle;
                }
                Require(turning<75,form.Name+" neck folds");
            }
        }

        [UnityEditor.MenuItem("Wildform/Validate modular anatomy")]
        public static void Models()
        {
            var scene=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
            var root=new GameObject("Shape studies");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,scene);
            var shader=Resources.Load<Shader>("Wildform/Porcelain");
            var baked=new Mesh {indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var vertices=new List<Vector3>();
            int models=0;
            try
            {
                void CheckModel(Creature creature,string label)
                {
                    var skin=creature.Root.GetComponent<SkinnedMeshRenderer>();
                    for(int i=0;i<25;i++)
                    {
                        creature.Animate(1f/24,MotionSpeed.Fast,null,1,Mathf.Min(1,i/12f));
                        if(i!=6 && i!=24)continue;
                        skin.BakeMesh(baked);
                        baked.GetVertices(vertices);
                        foreach(var v in vertices)
                            if(!(v.sqrMagnitude<250000))throw new InvalidOperationException(label+" vertex "+v);
                        foreach(var bone in skin.bones)
                            if(!(bone.position.sqrMagnitude<250000))throw new InvalidOperationException(label+" joint "+bone.name);
                    }
                    models++;
                }
                var blank=new Genome();
                float Span(Genome design)
                {
                    using var c=new Creature(root.transform,design,shader);
                    CheckModel(c,"segmented body");
                    return c.Model.bounds.size.z;
                }
                // Settings can still save and replay after their geometry
                // silently hits a limit. Check the last steps on short bodies
                // where the feet, jaw or mantle have little room left.
                void Step(Genome design,Modifier id,int at)
                {
                    var limit=design.With(id,at);
                    var neighbor=limit.Adjust(id,at>0?-1:1);
                    string label=id+" on "+design.Owner(id);
                    using var a=new Creature(root.transform,neighbor,shader);
                    CheckModel(a,label);
                    var previous=vertices.ToArray();
                    using var b=new Creature(root.transform,limit,shader);
                    CheckModel(b,label);
                    if(vertices.Count!=previous.Length)return;
                    for(int i=0;i<vertices.Count;i++)
                        if((vertices[i]-previous[i]).sqrMagnitude>1e-10f)return;
                    throw new InvalidOperationException(label+" has a silent step at "+at);
                }
                void Edge(Genome design,Modifier id,bool high)
                {
                    var setting=Modifiers.Get(id);
                    Step(design,id,high?setting.Max:setting.Min);
                }
                foreach(var part in Catalogue.Groups[Catalogue.PageOf(HighNeck)])
                    Edge(blank.Equip(part),NeckRise,false);
                foreach(var part in new[]{Crawler,Filaments})
                {
                    Edge(blank.Equip(part).With(LegPairs,2),LegSpacing,true);
                    Step(blank.Equip(part).With(LegPairs,Modifiers.MaxPairs),LegSpacing,-1);
                }
                Edge(blank.Equip(Tentacles).With(LegPairs,Modifiers.MaxPairs),Curl,false);
                Edge(blank.Equip(Pillars),Stance,false);
                Edge(blank.Equip(Stilts),Stance,false);
                Edge(blank.Equip(Antlers),CrownSpread,false);
                Edge(blank.With(Antlers,1),CrownLength,false);
                Edge(blank.Equip(Antlers),BeamReach,true);
                Edge(blank.Equip(Antlers).With(Palmation,18),BeamReach,true);
                Edge(blank.Equip(TuftTail),BrushLength,true);
                Edge(blank.Equip(TuftTail).With(BrushLength,8),TipCurl,true);
                Edge(blank.Equip(KeenEyes),EyeOpening,false);
                Edge(blank.Equip(Fur).Equip(Striders).Equip(Paws),FurLength,true);
                Edge(blank.Equip(FlowMane),HairCoverage,true);
                Edge(blank.Equip(MantleFins),FinWidth,true);
                var segments=blank.Equip(Segmented).With(Segments,9);
                float pitch=Span(segments.Adjust(Segments,1))-Span(segments);
                var longer=segments.With(BodyLength,10);
                Require(pitch>.2f && Mathf.Abs(Span(longer.Adjust(Segments,1))-Span(longer)-2*pitch)<.005f,"length per segment");
                Require(Mathf.Abs(Span(segments.With(BodyThickness,4))-Span(segments))<.005f,"thickness independent of length");

                var current=longer.Equip(Crawler).With(LegPairs,Modifiers.MaxPairs).Equip(Claws).WithAspect(Claws,Aspect.Frost,3);
                using(var c=new Creature(root.transform,current,shader))
                {
                    CheckModel(c,"leg pairs");
                    Require(c.Root.GetComponentsInChildren<Transform>().Count(t=>t.name.StartsWith("Shoulder ",StringComparison.Ordinal))
                        ==2*Modifiers.MaxPairs,"leg socket count");
                    using var reduced=new Creature(root.transform,current.With(LegPairs,1),shader,c);
                    CheckModel(reduced,"many to one leg pairs");
                }
                var smooth=Form.All.First(f=>f.Name=="Lion").Genome.With(TuftSize,-10)
                    .With(TailLength,5).With(TailThickness,6).With(TipCurl,8).With(TailCurve,3);
                using(var c=new Creature(root.transform,smooth,shader))
                    CheckModel(c,"smooth curled tail");
                // Test the loose ends again after running. Peak sag can
                // happen during the transition back to a resting pose.
                void CheckHair(Genome design,string name)
                {
                    using var c=new Creature(root.transform,design,shader);
                    var skin=c.Root.GetComponent<SkinnedMeshRenderer>();
                    foreach(var speed in new[]{MotionSpeed.Idle,MotionSpeed.Slow,MotionSpeed.Fast,MotionSpeed.Idle})
                    for(int i=0;i<55;i++)
                    {
                        c.Animate(.041f,speed,null,1,1);
                        if(i%4!=0 && i!=54)continue;
                        skin.BakeMesh(baked);
                        baked.GetVertices(vertices);
                        foreach(var v in vertices)
                            if(!(v.y>=-.002f && v.sqrMagnitude<250000))
                                throw new InvalidOperationException(name+" at "+speed+" frame "+i+" vertex "+v);
                    }
                    models++;
                }
                // Resting symmetry is independent of the camera. The two
                // poses must lead with opposite paws, converge in motion
                // and recover their original sides after stopping.
                void CheckStance()
                {
                    var baseForm=blank.Equip(BroadHead).Equip(Haunches).Equip(Paws);
                    Genome Pose(int sign)=>baseForm.With(HeadTurn,10*sign).With(LeadStep,16*sign);
                    using var left=new Creature(root.transform,Pose(-1),shader);
                    using var right=new Creature(root.transform,Pose(1),shader);
                    Transform Joint(Creature c,string name)=>c.Root.GetComponentsInChildren<Transform>().Single(t=>t.name==name);
                    float Lift(Creature c)=>Joint(c,"Sole 0").position.y-Joint(c,"Sole 1").position.y;
                    foreach(var speed in new[]{MotionSpeed.Idle,MotionSpeed.Fast,MotionSpeed.Idle})
                    {
                        for(int i=0;i<72;i++)
                        {
                            left.Animate(1f/30,speed,null,1,1);
                            right.Animate(1f/30,speed,null,1,1);
                        }
                        float turn=Quaternion.Angle(Joint(left,"Head").rotation,Joint(right,"Head").rotation);
                        if(speed==MotionSpeed.Idle)
                            Require(Lift(left)*Lift(right)<-.01f && turn>90,"resting pose direction");
                        else
                            Require(Mathf.Abs(Lift(left)-Lift(right))<.001f && turn<.1f,"release pose in motion");
                    }
                    models+=2;
                }
                CheckStance();
                var aurelith=Variations.All.First(f=>f.Name=="Aurelith").Genome;
                CheckHair(aurelith,"Aurelith");
                var winged=aurelith.With(Antlers,0).With(Wings,4);
                var plain=winged.WithAspect(Mane,Aspect.None,0);
                using(var c=new Creature(root.transform,winged,shader))
                {
                    Require(winged.AspectBranchOf(Mane)==AspectBranch.Aurora && c.Model.subMeshCount==2,
                        "Aurora on a winged mane");
                    CheckModel(c,"winged Aurora");
                }
                using(var c=new Creature(root.transform,plain,shader))
                {
                    var details=new List<Vector4>();
                    c.Model.GetUVs(5,details);
                    Require(plain.AspectCount==0 && !details.Any(d=>d.x==16),"no light trail without Aurora");
                    CheckModel(c,"winged mane");
                }
                var drake=Variations.All.First(f=>f.Name=="River Drake").Genome;
                foreach(var setting in Modifiers.For(FlowMane))drake=drake.With(setting.Id,drake[setting.Id]+4);
                CheckHair(drake,"River Drake locks");
                var unicorn=Form.All.First(f=>f.Name=="Unicorn").Genome;
                CheckHair(unicorn.With(FlowMane,5).With(HairCoverage,16),"long mane");
                CheckHair(segments.Equip(Crawler).With(Mane,5).With(HairCoverage,16),"wide mane");
                var finish=blank.Equip(Lithe).Equip(Stripes).Equip(Scales).Equip(KeenEyes);
                using(var c=new Creature(root.transform,finish,shader))
                {
                    var model=c.Model;
                    var skin=c.Root.GetComponent<SkinnedMeshRenderer>().sharedMaterial;
                    var tuned=finish.With(PatternScale,10).With(Saturation,10).With(CoatGloss,8)
                        .With(MarkBorder,5).With(IrisHue,15);
                    Require(c.TryUpdateSurface(tuned) && c.Genes==tuned && c.Model==model &&
                        skin.GetVector("_PatternEdit").x==.5f && skin.GetVector("_SurfaceEdit").z==.5f &&
                        skin.GetVector("_SurfaceEdit").y==.5f && skin.GetVector("_Trim").x==.25f &&
                        Mathf.Approximately(skin.GetVector("_TintEdit").y,75*Mathf.Deg2Rad),"in-place surface edit");
                    Require(!c.TryUpdateSurface(tuned.With(BodyLength,1)) && c.Genes==tuned &&
                        !c.TryUpdateSurface(tuned.Equip(Spots)) && c.Model==model,"reject structural surface edit");
                    CheckModel(c,"in-place finish");
                }
                var last=0f;
                for(int i=0;i<=Modifiers.Get(Curvature).Max;i++)
                {
                    using var moving=new Creature(root.transform,blank.Equip(Sinuous).With(Curvature,i),shader);
                    CheckModel(moving,"spine");
                    float sample=0;
                    for(int j=1;j<=24;j++)sample+=Mathf.Abs(moving.UndulationX(.125f*j));
                    Require(i==0 || Mathf.Abs(sample-last)>.00001f,"spine curve "+i);
                    last=sample;
                }
                var swimmer=blank.With(Streamlined,5).Equip(CrescentTail);
                for(int axis=0;axis<2;axis++)
                {
                    using var c=new Creature(root.transform,swimmer.With(SwimStroke,axis),shader);
                    CheckModel(c,"swim axis");
                    float vertical=0;
                    for(int j=0;j<32;j++)vertical+=Mathf.Abs(c.UndulationY(j*.125f));
                    Require((vertical>.01f)==(axis==1),"swim stroke "+axis);
                }
                // Several petals share the same animated stem. It must only be
                // transformed once, even with the largest height and width.
                foreach(var a in new[]{Aspect.Moon,Aspect.Bloom})
                foreach(int rank in new[]{1,4})
                {
                    var flower=blank.With(Shell,1).With(Branch.ThornShell,5).WithAspect(Shell,a,rank);
                    foreach(var setting in Modifiers.For(Shell))flower=flower.With(setting.Id,setting.Max);
                    using var c=new Creature(root.transform,flower,shader);
                    CheckModel(c,a+" blossom");
                }
                // Every style is available on a starter. Include motion and
                // interpolation from the previous stage with its own settings.
                foreach(var style in Branches.All)
                {
                    var part=style.Parent;
                    var variant=blank.With(part,1).With(style.Id,5);
                    if(Aspects.Supports(part))variant=variant.WithAspect(part,Aspect.Sun,3);
                    var tuned=variant;
                    int parity=(int)part;
                    foreach(var setting in Modifiers.For(part))
                        tuned=tuned.With(setting.Id,(++parity%2==0)?setting.Min:setting.Max);
                    using var fitted=new Creature(root.transform,variant,shader);
                    CheckModel(fitted,style.Id.ToString());
                    using var edited=new Creature(root.transform,tuned,shader,fitted);
                    CheckModel(edited,"growing "+style.Id);
                }
                foreach(var form in Variations.All)
                {
                    using var creature=new Creature(root.transform,form.Genome,shader);
                    CheckModel(creature,form.Name);
                }
                Debug.Log($"Wildform modular anatomy passed. {models} posed models including all styles on starter parts.");
            }
            finally
            {
                Object.DestroyImmediate(baked);
                UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static void Controls()
        {
            var root=new GameObject("Modifier controls"){hideFlags=HideFlags.HideAndDontSave};
            root.SetActive(false);
            try
            {
                var game=root.AddComponent<WildformGame>();
                Genome result=null;
                game.Configure(new Genome(),g=>result=g);
                void Do(Command command,int id=0)=>game.Act(command,id);
                foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                {
                    Do(Command.Tab,Catalogue.PageOf(part));
                    int row=Catalogue.RowOf(part);
                    Do(Command.Fit,row);
                    var original=game.Displayed;
                    Require(game.InShape && game.Selected==part && game.Displayed[part]==Genome.BaseStage(part),part+" palette");
                    Require(game.Targets.Contains(part)==Aspects.Supports(part),part+" aspect picker");
                    int cursor=game.History.Cursor;
                    Do(Command.Back);
                    Do(Command.Fit,row);
                    Require(game.InShape && game.History.Cursor==cursor,part+" reopen");
                    Require(game.Setting==game.Settings.Count && game.FirstSetting==0 &&
                        game.Settings.Count<=game.SettingsPerPage && game.SettingsPerPage<=4,part+" base stage focus");
                    for(int i=0;i<game.Settings.Count;i++)
                    {
                        var info=game.Settings[i];
                        if(!game.Displayed.CanAdjust(info.Id))
                        {
                            Do(Command.Increase,i);
                            Require(info.Id==LegSpacing && game.History.Cursor==cursor,"unavailable spacing");
                            int pairs=game.Settings.ToList().FindIndex(item=>item.Id==LegPairs);
                            Do(Command.Increase,pairs);
                            Require(game.Displayed.CanAdjust(info.Id),"spacing enabled by second pair");
                            original=game.Displayed;
                            cursor=game.History.Cursor;
                        }
                        int by=game.Displayed[info.Id]==info.Max?-1:1;
                        Do(by==1?Command.Increase:Command.Decrease,i);
                        Require(game.Displayed[info.Id]==original[info.Id]+by && game.History.Cursor==cursor+1,
                            part+" adjust "+info.Id);
                        var edited=game.Displayed;
                        Do(Command.Undo);
                        Require(game.Displayed==original && game.InShape,part+" undo");
                        Do(Command.Redo);
                        Require(game.Displayed==edited && game.InShape,part+" redo");
                        Do(Command.DefaultSetting,i);
                        Require(game.Displayed.Matches(original),part+" reset");
                        original=game.Displayed;
                        cursor=game.History.Cursor;
                    }
                    if(game.CanSpecialize)
                    {
                        Do(Command.Paths,row);
                        Do(Command.ChooseStyle);
                        Require(game.InPaths && game.Displayed[game.Options[0].Id]==3,part+" apply style");
                        Do(Command.Back);
                        Require(!game.InPaths && game.InShape,part+" style back");
                    }
                    if(Aspects.Supports(part))
                    {
                        Do(Command.OpenAspects,(int)part);
                        Do(Command.Add);
                        Require(game.OnAspects && game.Displayed.AspectRank(part)==1,part+" apply aspect");
                        for(int j=1;j<5;j++)Do(Command.Add);
                        Require(game.PathsOpen && game.AspectRows==8,part+" reveal paths");
                        Do(Command.Select,6);
                        Do(Command.Add,6);
                        Do(Command.Add,6);
                        Require(game.OnAspectPath && game.Displayed.AspectBranchRank(part)==2,part+" advance path");
                        Do(Command.Add,7);
                        Require(game.Displayed.AspectBranchOf(part)==AspectBranch.Caldera &&
                            game.Displayed.AspectBranchRank(part)==1,part+" switch path");
                        Do(Command.Undo);
                        Require(game.Row==6 && game.Displayed.AspectBranchRank(part)==2,part+" undo path");
                        Do(Command.Redo);
                        Do(Command.Subtract,7);
                        Require(game.PathsOpen && game.Displayed.AspectBranchRank(part)==0,part+" remove path");
                        Do(Command.Subtract,0);
                        Require(!game.PathsOpen && game.AspectRows==6,part+" close paths");
                        Do(Command.Back);
                        Require(game.InShape && game.Selected==part,part+" aspect back");
                    }
                    for(int i=0;i<6;i++)Do(Command.Decrease,game.Settings.Count);
                    Require(game.InShape && game.Displayed[part]==1,part+" minimum stage");
                    Do(Command.Remove);
                    Require(!game.InShape && game.Displayed.Empty,part+" explicit removal");
                }
                Do(Command.Recipe);
                int edits=0;
                while(!game.Displayed.Matches(game.Recipe.Genome))
                {
                    Do(Command.MatchStep);
                    Require(++edits<500 && game.Window==Dialog.Recipe,"guided step");
                }
                Do(Command.Cancel);
                int first=Form.All.Length,last=Form.RecipeCount-1;
                for(int index=first;index<=last;index++)
                {
                    var form=Form.RecipeAt(index);
                    Do(Command.Template,index);
                    Require(game.OnForms && game.Row==index && game.Recipe==form && game.Displayed.Matches(form.Genome),form.Name+" template");
                    Do(Command.Recipe);
                    Require(game.RecipeSheets>1 && game.RecipeSheet==0,form.Name+" page count");
                    Do(Command.RecipeSheet,-1);
                    Require(game.RecipeSheet==game.RecipeSheets-1,form.Name+" page wrap");
                    Do(Command.RecipeStart);
                    var basis=form.Basis?.Genome??new Genome();
                    Require(game.Displayed.Matches(basis),form.Name+" starting form");
                    foreach(var step in basis.StepsTo(form.Genome))
                    {
                        var before=game.Displayed;
                        Do(Command.MatchStep);
                        Require(game.Displayed.Matches(step.Apply(before)) && game.RecipeSheet<game.RecipeSheets,
                            form.Name+" recipe "+step.Encode());
                    }
                    Require(game.Displayed.Matches(form.Genome),form.Name+" complete");
                    Do(Command.Cancel);
                }
                game.ImportGenome(CreatureCode.Encode(Form.RecipeAt(first).Genome));
                Do(Command.Recipe);
                Require(game.RecipeIndex==first,"import selects matching recipe");
                Do(Command.Cancel);
                Do(Command.Back);
                Require(result==game.Displayed,"host callback");
            }
            finally{Object.DestroyImmediate(root);}
        }
    }
}
