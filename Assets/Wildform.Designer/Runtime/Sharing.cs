using System;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine.Scripting;
#endif

namespace Wildform
{
    public sealed partial class WildformGame
    {
        public static bool ClipboardEnabled => Application.platform!=RuntimePlatform.WebGLPlayer;
        public string TransferNote { get; private set; }

        void TransferClipboard(bool copy)
        {
            if (!ClipboardEnabled) return;
            string code;
            try
            {
                if (copy)
                {
                    code=CreatureCode.Encode(History.Current);
                    GUIUtility.systemCopyBuffer=code;
                    Feedback(GUIUtility.systemCopyBuffer==code ? "Code copied. Paste it into a message or text file." : "Could not copy. Try exporting again.");
                    return;
                }
                code=GUIUtility.systemCopyBuffer;
            }
            catch (Exception)
            {
                Feedback("Clipboard unavailable. Please try again.");
                return;
            }
            ImportGenome(code);
        }

        void Feedback(string text)
        {
            if (Window==Dialog.Journal)
            {
                TransferNote=text;
                dirty=true;
            }
            else Tell(text);
        }

        /// <summary>Apply one design as a single undoable edit. Never writes journal slots.</summary>
        [UnityEngine.Scripting.Preserve]
        public void ImportGenome(string code)
        {
            bool valid=CreatureCode.TryDecode(code,out var next);
            string message;
            if (!valid) message="Invalid code. Copy the full WF1: design.";
            else
            {
                if (Replaying) StopReplay();
                Title=Photo=InPaths=InTargets=InShape=false;
                RecipePart=null;
                Open(Dialog.None);
                glade?.Reset();
                ChooseFirstTrait(next);
                bool same=History.Current.Matches(next);
                Change(next);
                glade?.Suggest(next);
                message=same ? "Already editing this design." : "Creature imported. You can undo this edit.";
            }
            Feedback(message);
#if UNITY_WEBGL && !UNITY_EDITOR
            WildformImportResult(valid?1:0,message);
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void WildformGenome(string code);
        [DllImport("__Internal")] static extern void WildformImportResult(int ok,string message);
        [DllImport("__Internal")] static extern void WildformPortrait(string uri);

        // The hosting page calls these methods through Unity SendMessage.
        [Preserve]
        public void ExportGenome() => WildformGenome(CreatureCode.Encode(History.Current));

        bool portraitRequested;
        [Preserve]
        public void CapturePortrait()
        {
            if (Replaying) StopReplay();
            if (Title) Act(Command.Start);
            portraitRequested=true;
        }

        void SendPortrait()
        {
            portraitRequested=false;
            string uri="";
            try
            {
                var bytes=glade.Portrait(creature);
                uri="data:image/jpeg;base64,"+Convert.ToBase64String(bytes);
            }
            catch (Exception error)
            {
                Debug.LogWarning("Could not render the creature portrait. "+error.Message);
            }
            WildformPortrait(uri);
        }
#endif
    }
}
