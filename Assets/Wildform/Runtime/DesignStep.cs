using System;
using System.Collections.Generic;
using System.Globalization;

namespace Wildform
{
    public enum EditKind { Part, Style, Aspect, Shape, AspectBranch }

    /// <summary>A single transferable edit. Record Kind, Part, the corresponding
    /// Style, Aspect, Path or Modifier, and Direction to replay outside the designer.
    /// Equipping a conflicting form replaces the previous occupant of the slot.</summary>
    public readonly struct DesignStep
    {
        public readonly EditKind Kind;
        public readonly Trait Part;
        public readonly Branch Style;
        public readonly Aspect Aspect;
        public readonly AspectBranch Path;
        public readonly Modifier Modifier;
        public readonly int Direction;

        public DesignStep(Trait part,int direction)
        {
            Kind=EditKind.Part;
            Part=part;
            Style=default;
            Aspect=default;
            Path=default;
            Modifier=default;
            Direction=Math.Sign(direction);
        }

        public DesignStep(Branch style,int direction):this(Branches.Get(style)?.Parent??Genome.LegacyParent(style)??default,direction)
        {Kind=EditKind.Style; Style=style;}
        public DesignStep(Trait part,Aspect aspect,int direction):this(part,direction)
        {Kind=EditKind.Aspect; Aspect=aspect;}
        public DesignStep(Trait part,AspectBranch path,int direction):this(part,direction)
        {Kind=EditKind.AspectBranch; Path=path; Aspect=AspectBranches.Get(path)?.Parent??Aspect.None;}
        public DesignStep(Trait part,Modifier modifier,int direction):this(part,direction)
        {Kind=EditKind.Shape; Modifier=Modifiers.LocalDial(part,modifier);}

        public bool IsValid => Direction!=0 && (uint)Part<Catalogue.Items.Length && Kind switch {
            EditKind.Part=>true,
            EditKind.Style=>(Branches.Get(Style)?.Parent??Genome.LegacyParent(Style))==Part,
            EditKind.Aspect=>Aspect!=Aspect.None && (uint)Aspect<=Aspects.All.Length && Aspects.Supports(Part),
            EditKind.AspectBranch=>AspectBranches.Get(Path)!=null && Aspects.Supports(Part),
            EditKind.Shape=>(uint)Modifier<Modifiers.Count && Modifiers.ReplaySupports(Part,Modifier),
            _=>false
        };

        // Use the same permanent part and style IDs as genome saves. Each token
        // carries its own owner, so a late wing edit cannot change a fitted fin.
        public string Encode()
        {
            if(!IsValid)throw new InvalidOperationException("Cannot encode an invalid design step.");
            string sign=Direction>0?"+":"-";
            string Id(int number)=>number.ToString(CultureInfo.InvariantCulture);
            string part=Id(Genome.SaveIndex(Part));
            return Kind switch {
                EditKind.Style=>sign+"S"+Id(Genome.SaveIndex(Style)),
                EditKind.Aspect=>sign+"A"+part+"."+Id((int)Aspect),
                EditKind.AspectBranch=>sign+"B"+part+"."+Id((int)Path),
                EditKind.Shape=>sign+"M"+part+"."+Id((int)Modifiers.TokenDial(Modifier)),
                _=>sign+"P"+part
            };
        }

        public static bool TryDecode(string token,out DesignStep step)
        {
            step=default;
            if(string.IsNullOrEmpty(token) || token.Length<3 || token.Length>9 ||
                token[0]!='+' && token[0]!='-')return false;
            int direction=token[0]=='+'?1:-1;
            int at=2;
            int ReadId()
            {
                int start=at,n=0;
                while(at<token.Length && token[at]>='0' && token[at]<='9')
                    n=n*10+token[at++]-'0';
                return at==start || at>start+1 && token[start]=='0'?-1:n;
            }
            int owner=ReadId();
            if(owner<0)return false;
            if(token[1]=='S' && at==token.Length)
            {
                if(owner is >=42 and <=45)
                {
                    step=new DesignStep((Branch)owner,direction);
                    return true;
                }
                foreach(var entry in Branches.All)
                    if(Genome.SaveIndex(entry.Id)==owner)
                    {
                        step=new DesignStep(entry.Id,direction);
                        return true;
                    }
                return false;
            }
            int option=-1;
            if(token[1]=='M' || token[1]=='A' || token[1]=='B')
            {
                if(at==token.Length || token[at++]!='.')return false;
                option=ReadId();
                if(option<0)return false;
            }
            if(at!=token.Length)return false;
            for(int i=0;i<Catalogue.Items.Length;i++)
            {
                var part=(Trait)i;
                if(Genome.SaveIndex(part)!=owner)continue;
                var edit=token[1] switch {
                    'P'=>new DesignStep(part,direction),
                    'A'=>new DesignStep(part,(Aspect)option,direction),
                    'B'=>new DesignStep(part,(AspectBranch)option,direction),
                    'M'=>new DesignStep(part,(Modifier)option,direction),
                    _=>default
                };
                if(!edit.IsValid)return false;
                step=edit;
                return true;
            }
            return false;
        }

        int Stage(Genome current) => Kind switch {
            EditKind.Part when Catalogue.Get(Part).Slot==Slot.Affinity=>current.LegacyRank(Part),
            EditKind.Style when Catalogue.Get(Part).Slot==Slot.Affinity=>current.Equipped(Slot.Skin) is Trait skin &&
                current.AspectBranchOf(skin)==Genome.LegacyPath(Style)?current.AspectBranchRank(skin):0,
            EditKind.Part=>current[Part],
            EditKind.Style=>current[Style],
            EditKind.Aspect=>current.AspectOf(Part)==Aspect?current.AspectRank(Part):0,
            EditKind.AspectBranch=>current.AspectBranchOf(Part)==Path?current.AspectBranchRank(Part):0,
            _=>current[Modifier]
        };

        /// <summary>Check anatomy and visual limits without allocating a genome.
        /// The host can then decide which changes to offer or allow.</summary>
        public bool CanApply(Genome current)
        {
            if(current==null || !IsValid || Kind!=EditKind.Part && !current.Has(Part) &&
                (Catalogue.Get(Part).Slot!=Slot.Affinity || current.LegacyRank(Part)==0))return false;
            int stage=Stage(current);
            if(Kind==EditKind.AspectBranch)
                return current.AspectOf(Part)==Aspect && current.AspectRank(Part)==AspectBranches.UnlockRank &&
                    (Direction>0?stage<AspectBranches.MaxRank:stage>0);
            if(Kind!=EditKind.Shape)return Direction>0?stage<Catalogue.MaxRank:stage>0;
            var info=Modifiers.Get(Modifier);
            return current.CanAdjust(Modifier) && (Direction>0?stage<info.Max:stage>info.Min);
        }

        public Genome Apply(Genome current)
        {
            if(!CanApply(current))return current;
            int next=Stage(current)+Direction;
            return Kind switch {
                EditKind.Part=>current.With(Part,next),
                EditKind.Style=>current.With(Style,next),
                EditKind.Aspect=>current.WithAspect(Part,Aspect,next),
                EditKind.AspectBranch=>current.WithAspectBranch(Part,Path,next),
                _=>current.With(Modifier,next)
            };
        }
    }

    public sealed partial class Genome
    {
        /// <summary>Find one legal edit toward any design. Install the frame and
        /// styles before comparing counts that depend on those choices.</summary>
        public DesignStep? NextStep(Genome target,Trait? focus=null)
        {
            if(target==null)throw new ArgumentNullException(nameof(target));
            Trait? extra=null;
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                if(focus.HasValue && part!=focus || this[part]==target[part])continue;
                if(target.Has(part))return new DesignStep(part,target[part]-this[part]);
                extra??=part;
            }
            if(extra.HasValue)return new DesignStep(extra.Value,-1);
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                if(focus.HasValue && part!=focus || !Has(part))continue;
                var style=target.Path(part)??Path(part);
                if(style!=null && this[style.Id]!=target[style.Id])
                    return new DesignStep(style.Id,target[style.Id]-this[style.Id]);
                if(!SameAspect(target,part))
                {
                    var a=target.AspectOf(part);
                    if(AspectOf(part)==a && AspectRank(part)==target.AspectRank(part))
                    {
                        var path=target.AspectBranchOf(part);
                        if(path==AspectBranch.None)return new DesignStep(part,AspectBranchOf(part),-1);
                        int current=AspectBranchOf(part)==path?AspectBranchRank(part):0;
                        return new DesignStep(part,path,target.AspectBranchRank(part)-current);
                    }
                    if(a==Aspect.None)return new DesignStep(part,AspectOf(part),-1);
                    int stage=AspectOf(part)==a?AspectRank(part):0;
                    return new DesignStep(part,a,target.AspectRank(part)-stage);
                }
            }
            for(int i=0;i<shape.Length;i++)
            {
                var id=OrderedDial((Modifier)i);
                if(shape[(int)id]==target.shape[(int)id])continue;
                var owner=Owner(id);
                if(!owner.HasValue || focus.HasValue && owner!=focus && !(Has(focus.Value) && Modifiers.ReplaySupports(focus.Value,id)))continue;
                if(this[id]!=target[id])return new DesignStep(focus??owner.Value,id,target[id]-this[id]);
            }
            return null;
        }

        /// <summary>Expand a fitted part, preset or journal entry into exact
        /// single-step edits, independent of input device and frame rate.</summary>
        public IEnumerable<DesignStep> StepsTo(Genome target)
        {
            var current=this;
            while(current.NextStep(target) is DesignStep edit)
            {
                var next=edit.Apply(current);
                if(next==current)throw new InvalidOperationException("Unreachable design step for "+edit.Part);
                yield return edit;
                current=next;
            }
        }
    }
}
