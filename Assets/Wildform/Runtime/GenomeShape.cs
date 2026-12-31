using System;
using UnityEngine;

namespace Wildform
{
    public sealed partial class Genome
    {
        // Zero means follow the fitted form. Counts, angles with a natural
        // setting, and other absolute values use value + 1 when overridden.
        readonly sbyte[] shape=new sbyte[Modifiers.Count];

        // Older recipes addressed a lone crown accessory by the primary dials.
        // Resolve reads and writes together so repeated adjustments accumulate.
        Modifier EditDial(Modifier id) =>
            id is >=Modifier.CrownLength and <=Modifier.CrownCurve && Equipped(Slot.Crown) is Trait top
                ?Modifiers.LocalDial(top,id):id;

        public bool HasChanges(Modifier id) => shape[(int)EditDial(id)]!=0;
        public int this[Modifier id]
        {
            get
            {
                id=EditDial(id);
                int saved=shape[(int)id];
                if(saved==0)return Default(id);
                return Absolute(id)?saved-1:saved;
            }
        }
        public float Scale(Modifier id)=>Modifiers.Scale(this[id]);

        static bool Absolute(Modifier id) => id is Modifier.Segments or Modifier.LegPairs or
            Modifier.ArmPairs or Modifier.TailPairs or Modifier.TailPlane or Modifier.SwimStroke or Modifier.Palmation or
            Modifier.FinPairs or Modifier.Dorsals or Modifier.EyePairs or Modifier.CrestPairs or Modifier.BarbelPairs;

        public int Default(Modifier id) => id switch {
            Modifier.Segments=>NaturalSegments(),
            Modifier.LegPairs=>Has(Trait.Tentacles)?this[Branch.WebbedArms]>0?4:this[Trait.Tentacles]:
                Has(Trait.Filaments)?1+this[Trait.Filaments]/2:Has(Trait.Crawler)?this[Trait.Crawler]:
                Has(Trait.Stilts)?1:Equipped(Slot.Legs).HasValue?2:0,
            Modifier.ArmPairs=>this[Trait.ArmCrown],
            Modifier.BarbelPairs=>Has(Trait.Barbels)?1+this[Trait.Barbels]:0,
            Modifier.EyePairs=>Has(Trait.ManyEyes)?1+this[Trait.ManyEyes]:0,
            Modifier.CrestPairs=>Mathf.Max(0,this[Trait.PlumeCrest]-1),
            Modifier.FinPairs=>Has(Trait.BladeFins)?
                Has(Trait.Streamlined) && this[Branch.Rorqual]==0 && Swims?2:1:0,
            Modifier.Dorsals=>Has(Trait.DorsalFin)?Has(Trait.Streamlined) && this[Branch.Rorqual]==0 &&
                this[Trait.DorsalFin]>2?2:1:0,
            Modifier.TailPairs=>Mathf.Max(0,this[Trait.SpiritTails]-1),
            Modifier.TailPlane=>this[Branch.FlukeTail]>0?18:0,
            Modifier.SwimStroke=>HasChanges(Modifier.TailPlane)?this[Modifier.TailPlane]>=9?1:0:
                this[Branch.FlukeTail]>0 || this[Branch.Rorqual]>0?1:0,
            Modifier.Palmation=>4*this[Branch.PalmateAntlers],
            // Physical locks, drape and wind response develop together.
            Modifier.HairLength=>HairStage(-5,-3,0,1,Has(Trait.FlowMane)?5:2),
            Modifier.HairVolume=>HairStage(-4,-2,0,1,3),
            Modifier.HairFlow=>HairStage(-4,-2,0,2,6),
            Modifier.HairCurl=>HairStage(-6,-3,0,2,6),
            _=>0
        };

        int HairStage(int one,int two,int three,int four,int five)=> (this[Trait.Mane]+this[Trait.FlowMane]) switch {
            1=>one,2=>two,3=>three,4=>four,5=>five,_=>0
        };

        static bool SharedFrame(Modifier id) => id is Modifier.BodyLength or Modifier.BodyThickness or
            Modifier.Taper or Modifier.Posture;

        public Trait? Owner(Modifier id)=>Owner(id,false);

        Trait? Owner(Modifier id,bool archive)
        {
            // Keep the old dimensions editable on their original frames.
            // On segmented animals, the same control describes one link.
            if(id==Modifier.BodyLength && Has(Trait.Segmented))return Trait.Segmented;
            if(id==Modifier.BodyLength && Has(Trait.Length))return Trait.Length;
            if(id==Modifier.BodyThickness && Has(Trait.Bulk))return Trait.Bulk;
            Slot slot=Modifiers.SlotFor(id);
            // Old surface edits travel with the skin effect. Unenchanted
            // skins never reserve these bytes in a compact shape record.
            if(slot==Slot.Affinity && Equipped(Slot.Skin) is Trait skin && AspectRank(skin)>0)
                return skin;
            if(AtSocket(slot) is Trait fitted &&
                (archive?Modifiers.WireSupports(fitted,id):Modifiers.ReplaySupports(fitted,id)))return fitted;
            if(slot==Slot.Free && Modifiers.FreeOwner(id) is Trait trait && Has(trait))return trait;
            if(SharedFrame(id))
            {
                if(Has(Trait.Length))return Trait.Length;
                if(Has(Trait.Bulk))return Trait.Bulk;
            }
            return null;
        }

        public bool CanAdjust(Modifier id)=>Owner(EditDial(id)).HasValue &&
            (id!=Modifier.LegSpacing || this[Modifier.LegPairs]>1);

        /// <summary>Set an integer shape value. Missing anatomy and unchanged
        /// settings return the original snapshot. No game attributes are assigned.</summary>
        public Genome With(Modifier id,int value)
        {
            id=EditDial(id);
            if(!CanAdjust(id))return this;
            var info=Modifiers.Get(id);
            value=Mathf.Clamp(value,info.Min,info.Max);
            if(value==this[id])return this;
            var copy=Copy();
            copy.shape[(int)id]=(sbyte)(Absolute(id)?value==Default(id)?0:value+1:value);
            if(id is Modifier.TailPlane or Modifier.LegPairs)copy.ReconcileShape(null);
            return copy.Measure();
        }

        public Genome Adjust(Modifier id,int direction) => With(id,this[id]+Math.Sign(direction));
        public Genome Reset(Modifier id) => With(id,Default(id));

        public Genome ResetShape(Trait part)
        {
            if(!Has(part))return this;
            Genome changed=null;
            foreach(var info in Modifiers.ReplayFor(part))
                if(HasChanges(info.Id))
                    (changed??=Copy()).shape[(int)info.Id]=0;
            changed?.ReconcileShape(null);
            return changed?.Measure()??this;
        }

        /// <summary>Fit the catalogue example in a single action. The parent
        /// stage remains independently editable before and after styling.</summary>
        public Genome Equip(Trait part) => Has(part)?this:With(part,BaseStage(part));
        public static int BaseStage(Trait part) => part==Trait.Segmented ? 5 : 3;

        void ReconcileShape(Trait? replaced)
        {
            for(int i=0;i<shape.Length;i++)
            {
                if(shape[i]==0)continue;
                var id=(Modifier)i;
                // Preserve trunk dimensions when changing the frame. Other
                // part-specific controls leave with their sockets.
                if((replaced is Trait old && Modifiers.ReplaySupports(old,id) &&
                    !SharedFrame(id)) ||
                    !CanAdjust(id) || Absolute(id) && Default(id)==shape[i]-1)shape[i]=0;
            }
        }

        bool SameShape(Genome other,Trait part)
        {
            if(!Has(part))return true;
            foreach(var info in Modifiers.ReplayFor(part))
                if(shape[(int)info.Id]!=other.shape[(int)info.Id])return false;
            return true;
        }

        // Keep the field order of existing saves. Use a compact fourth
        // field for independent styling or new dimensions. A length byte makes
        // a truncated base64 payload invalid even at a complete block boundary.
        bool NeedsShapeField()
        {
            for(int i=0;i<specializations.Length;i++)
                if(specializations[i]>0 && this[StyleParent(i)]!=Catalogue.MaxRank)return true;
            for(int i=0;i<shape.Length;i++)
            {
                if(shape[i]==0)continue;
                if(i>=Proportions.Count || shape[i]<0 || !LegacySize((Proportion)i))return true;
            }
            return false;
        }

        // A solitary sensor continues to occupy its historic crown positions.
        // Swap the four indices rather than duplicating them. In a mixed set
        // the primary crown keeps its dials and both sensors have their own.
        Modifier OrderedDial(Modifier index)
        {
            if(index is not (>=Modifier.CrownLength and <=Modifier.CrownCurve or
                >=Modifier.TuskLength and <=Modifier.FeelerCurve))return index;
            if(Equipped(Slot.Crown) is not Trait sensor || sensor is not (Trait.Tusks or Trait.Feelers))return index;
            var shared=Modifiers.TokenDial(index);
            var local=Modifiers.LocalDial(sensor,shared);
            return index==shared?local:index==local?shared:index;
        }

        string EncodeShape()
        {
            // Omit absent parts. Visit the owner's settings in permanent ID
            // order, independent of UI order and which controls are enabled.
            var bytes=new byte[shape.Length+1];
            int count=0,at=0;
            for(int i=0;i<shape.Length;i++)
            {
                var id=OrderedDial((Modifier)i);
                if(!Owner(id,true).HasValue)continue;
                bytes[++at]=unchecked((byte)shape[(int)id]);
                if(bytes[at]!=0)count=at;
            }
            bytes[0]=(byte)count;
            return "~M"+Convert.ToBase64String(bytes,0,count+1).TrimEnd('=').Replace('+','-').Replace('/','_');
        }

        // Validate the complete legacy payload before dropping retired dials.
        // A former light trail becomes an editable Moon path when the socket
        // is free. Never replace another element to perform this migration.
        void MigrateShape()
        {
            if(HasChanges(Modifier.HairTrail) && AtSocket(Slot.Mane) is Trait hair &&
                AspectBranchRank(hair)==0 && AspectOf(hair) is Aspect.None or Aspect.Moon)
            {
                int rank=Mathf.Clamp((this[Modifier.HairTrail]+3)/5,1,AspectBranches.MaxRank);
                aspects[(int)hair]=(byte)(CoreEffects+((int)AspectBranch.Aurora-1)*AspectBranches.MaxRank+rank);
            }
            ReconcileShape(null);
        }

        bool ReadShape(string field)
        {
            if(field.Length<3 || field.Length>1+4*((shape.Length+3)/3))return false;
            string data=field.Substring(1).Replace('-','+').Replace('_','/');
            byte[] bytes;
            try{bytes=Convert.FromBase64String(data.PadRight(4*((data.Length+3)/4),'='));}
            catch(FormatException){return false;}
            if(bytes.Length<1 || bytes.Length!=bytes[0]+1 || bytes[0]>shape.Length)return false;
            int at=1;
            for(int i=0;i<shape.Length && at<bytes.Length;i++)
            {
                var id=OrderedDial((Modifier)i);
                if(Owner(id,true).HasValue)shape[(int)id]=unchecked((sbyte)bytes[at++]);
            }
            if(at!=bytes.Length)return false;
            for(int i=0;i<shape.Length;i++)
            {
                if(shape[i]==0)continue;
                var id=(Modifier)i;
                var option=Modifiers.Get(id);
                int value=Absolute(id)?shape[i]-1:shape[i];
                if(!Owner(id,true).HasValue || id==Modifier.LegSpacing && this[Modifier.LegPairs]<2 ||
                    value<option.Min || value>option.Max || Absolute(id) && value==Default(id))return false;
            }
            return NeedsShapeField() && EncodeShape()=="~"+field;
        }
    }
}
