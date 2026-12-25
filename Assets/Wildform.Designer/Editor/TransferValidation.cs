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
            var orphan=blank.ToCharArray();
            orphan[blank.IndexOf('~')+1+Genome.SaveIndex(Branch.SpikedTail)]='1';
            Check(!CreatureCode.TryDecode(new string(orphan),out _),"orphaned path");
        }
    }
}
