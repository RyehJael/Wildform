using System;

namespace Wildform
{
    /// <summary>The same small UTF-8 record is used for clipboard, file and browser transfers.</summary>
    public static class CreatureCode
    {
        const string Prefix="WF1:";

        public static string Encode(Genome design) => Prefix+design.Encode();

        public static bool TryDecode(string text, out Genome design)
        {
            design=null;
            // Check the envelope before splitting untrusted clipboard or upload data.
            if (string.IsNullOrEmpty(text) || text.Length>512) return false;
            var code=text.Trim();
            if (!code.StartsWith(Prefix,StringComparison.Ordinal)) return false;
            var data=code.Substring(Prefix.Length);
            // The journal supports older and retired fields. Shared files must be
            // complete, canonical records so damage cannot look like a legacy save.
            if (data.IndexOf('~')!=Genome.SavedParts || !Genome.TryDecode(data,out var parsed)
                || parsed.Encode()!=data) return false;
            design=parsed;
            return true;
        }
    }
}
