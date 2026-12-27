using System;

namespace Wildform.EditorTools
{
    static class TransferValidation
    {
        internal static void CheckCodes()
        {
            void Check(bool valid,string name)
            {
                if (!valid) throw new InvalidOperationException("Wildform transfer check failed for "+name);
            }

            var history=new Lineage();
            foreach(var form in Form.All)
            {
                var code=CreatureCode.Encode(form.Genome);
                Check(CreatureCode.TryDecode(" "+code+"\r\n",out var design) && design.Matches(form.Genome),form.Name);
                history.Record(design);
                Check(!CreatureCode.TryDecode(code.Substring(0,code.Length-1),out _),form.Name+" incomplete code");
                Check(!CreatureCode.TryDecode(code+"0",out _),form.Name+" trailing data");
            }
            var last=history.Current;
            history.Undo();
            Check(history.Current.Matches(Form.All[Form.All.Length-2].Genome),"undo");
            history.Redo();
            Check(history.Current.Matches(last),"redo");
            string blank=CreatureCode.Encode(new Genome());
            Check(CreatureCode.TryDecode(blank,out var empty) && empty.Empty,"blank");
            Check(!CreatureCode.TryDecode("WF2:"+blank.Substring(4),out _),"unknown version");
            Check(!CreatureCode.TryDecode(new string('1',4096),out _),"oversized");
            Check(!CreatureCode.TryDecode("WF1:6"+blank.Substring(5),out _),"bad rank");
            Check(!CreatureCode.TryDecode(blank+"1"+new string('0',Genome.SavedParts-1),out _),"orphaned aspect");
            // WF1 used to store effects for the build, eyes, legs, head and neck.
            // Exercise both formats with supported parts on either side of them.
            var body=new Genome().Equip(Trait.Lithe).Equip(Trait.SlitEyes).Equip(Trait.Striders)
                .Equip(Trait.Hooves).Equip(Trait.WedgeHead).Equip(Trait.HeavyNeck).Equip(Trait.Quills);
            var feet=body.WithAspect(Trait.Hooves,Aspect.Frost,5);
            var plain=feet.Encode().Split('~')[2].ToCharArray();
            foreach(var part in new[]{Trait.Lithe,Trait.SlitEyes,Trait.Striders,Trait.WedgeHead,Trait.HeavyNeck})
                plain[Genome.SaveIndex(part)]='5';
            void Migrates(string effects,Genome expected)
            {
                string record=body.Encode()+effects;
                Check(Genome.TryDecode(record,out var journal) && journal.Matches(expected) &&
                    CreatureCode.TryDecode("WF1:"+record,out var saved) && saved.Matches(expected) &&
                    saved.AspectCount==expected.AspectCount && saved.Growth==expected.Growth &&
                    CreatureCode.Encode(saved)==CreatureCode.Encode(expected),"retired effects "+effects);
            }
            Migrates(new string(plain),feet);
            // In permanent order, 10 is Phoenix I and 0A is Frost V.
            Migrates("V10000000000000",body);
            Migrates("V0102030A101000",feet);
            var mixed=feet.WithAspect(Trait.Quills,Aspect.Fire,5).WithAspectBranch(Trait.Quills,AspectBranch.Phoenix,1);
            Migrates("V0110030A040510",mixed);
            Check(mixed.Encode().Split('~')[2]=="V0000000A000010","reserved WF1 pairs");
            Check(!CreatureCode.TryDecode(CreatureCode.Encode(body)+"VUU00000A000010",out _),"invalid retired pair");
            Check(!CreatureCode.TryDecode(CreatureCode.Encode(body)+"V0A10",out _),"missing reserved pairs");
            var orphan=blank.ToCharArray();
            orphan[blank.IndexOf('~')+1+Genome.SaveIndex(Branch.SpikedTail)]='1';
            Check(!CreatureCode.TryDecode(new string(orphan),out _),"orphaned path");
        }
    }
}
