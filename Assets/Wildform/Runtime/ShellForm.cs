using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // All growth uses the same fitted arch as the costal plates. The
        // native coordinates retain the waist, leg openings and marine taper.
        sealed class ShellForm
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly float K,P,Thorn,Plate,H;
            public readonly bool Sea,Crowded;
            public readonly Color Edge;
            readonly Color rock,deep;
            public float W {get;private set;}
            public float D {get;private set;}
            public Vector3 Center {get;private set;}
            Func<float,float,Vector3> arch;
            public ShellForm(Genome genes,bool sea,bool crowded,float h)
            {
                var art=new CrownArt(genes,Trait.Shell);
                Family=art.Family;
                Path=art.Path;
                K=art.Strength;
                P=art.Power;
                Thorn=genes[Branch.ThornShell]/(float)Catalogue.MaxRank;
                Plate=genes[Branch.ScuteShell]/(float)Catalogue.MaxRank;
                H=h;
                Sea=sea;
                Crowded=crowded;
                // Orchard flowers keep a living green calyx and green
                // lower shields even when the petals are at full color.
                if(Path==AspectBranch.Orchard)
                {
                    deep=Hex(0x0a3529);
                    Edge=Hex(0xa3e05c);
                    rock=Hex(0x237745);
                    return;
                }
                deep=art.Ink;
                Edge=art.Tip;
                rock=Mix(deep,art.Body,Family==Aspect.Fire?.41f:.76f);
            }
            public void Fit(Func<float,float,Vector3> top)
            {
                arch=top;
                Center=At(.5f,0);
                W=Abs(At(.5f,1).x);
                D=.5f*(At(1,0).z-At(0,0).z);
            }
            public Vector3 At(float u,float a)=>arch(Clamp01(u),Clamp(a,-1,1));

            // The seams remain closed because their displacement depends
            // only on the shared surface coordinates, never on plate index.
            public float Relief(float u,float a)
            {
                float x=Abs(a), y=Sin(PI*u), r=PI*(2*u-1);
                float age=K*K;
                float arch=age*H*Max(0,y)*Ease(.93f,.48f,x);
                float sweep=6*r+(2.13f+Plate)*x;
                float scale=.5f+.5f*Cos(sweep);
                float profile=Family switch {
                    Aspect.Fire=>.084f*scale-.095f*P*(Path==AspectBranch.Caldera?1:0),
                    Aspect.Frost=>.114f*Abs(Cos(sweep*.66f)),
                    Aspect.Bloom=>.11f*Cos(3*r+x*4)*x-.117f,
                    Aspect.Storm=>.089f*Sin(3*r-5*a)*(Path==AspectBranch.Tempest?1-.85f*P:1),
                    Aspect.Moon=>.105f*Sin(2*r+4*x),
                    _=>.113f*scale*scale
                };
                return arch*(profile+.069f*Thorn*scale*scale);
            }

            public Color Pigment(Color horn,Vector2 uv,float r,bool lower)
            {
                float flank=Abs(uv.x);
                float band=Cos(PI*(uv.y*(8+6*Plate)+flank*(1.8f+Thorn)));
                var baseColor=Mix(rock,deep,.19f+.24f*flank+.08f*band);
                float edge=.24f*Ease(.92f,.56f,r)+.12f*Plate+.12f*Thorn*Ease(.29f,.15f,r);
                if(lower)baseColor=Mix(baseColor,horn,.36f);
                var lit=Mix(baseColor,Edge,edge*(Family==Aspect.Fire?.35f:1));
                return Mix(horn,Mix(lit,deep,.77f*Ease(.82f,1,r)),K*(lower?.76f:1));
            }
        }

        // Keep glow and phase in one channel, leaving the full precision
        // of the fourth component for deflection in bind-space units.
        void ShellMark(int first,float phase=0,float sway=0,float glow=0,bool veil=false)
        {
            float packed=Round(Clamp01(glow)*31)+.99f*Repeat(phase/(2*PI),1);
            DetailRange(first,veil?Detail.ShellFilm:Detail.Shell,packed,sway);
        }
    }
}
