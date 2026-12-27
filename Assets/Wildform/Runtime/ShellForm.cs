using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The analytic arch locates the roots of each form in body space.
        // It is never tessellated into a second shell under the Aspect.
        sealed class ShellForm
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly float K,P,Thorn,Plate,H;
            public readonly bool Sea,Crowded;
            public readonly Color Ink,Body,Edge,Light;
            public float Vault=>Family switch {
                Aspect.Bloom=>.26f+.12f*Plate,
                Aspect.Fire=>.38f-.19f*(Path==AspectBranch.Caldera?P:0),
                Aspect.Frost=>.43f+.16f*(Path==AspectBranch.Snowfall?P:0),
                Aspect.Storm=>.37f+.44f*(Path==AspectBranch.Tempest?P:0),
                Aspect.Moon=>.47f+.16f*(Path==AspectBranch.Aurora?P:0),
                _=>.42f+.11f*Plate
            };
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
                // The flower opens inside a living green calyx.
                bool green=Family==Aspect.Bloom && Path!=AspectBranch.Briar;
                Ink=green?Hex(0x05392f):art.Ink;
                Body=green?Hex(sea?0x09957d:0x22853e):art.Body;
                Edge=green?Hex(sea?0x9dfaa5:0xb4e645):art.Tip;
                Light=green?Hex(0xf5ff9c):art.Light;
            }
            public void Fit(Func<float,float,Vector3> top)
            {
                arch=top;
                Center=At(.5f,0);
                W=Abs(At(.5f,1).x);
                D=.5f*(At(1,0).z-At(0,0).z);
            }
            public Vector3 At(float u,float a)=>arch(Clamp01(u),Clamp(a,-1,1));
        }

        // One continuous breast lining turns into the skin at all four
        // edges. Keep the support surface clear of the leg sockets.
        void ShellUnderbelly(ShellForm f,Func<float,float,float,Vector3> belly)
        {
            const int rows=60,cols=32;
            int first=mesh.Count;
            for(int i=0;i<=rows;i++)
            {
                float u=i/(float)rows;
                for(int j=0;j<=cols;j++)
                {
                    float a=2f*j/cols-1,v=Abs(a);
                    float sweep=f.Family switch {
                        Aspect.Fire=>.21f*Sin(11*v+9*u)-.83f*v,
                        Aspect.Frost=>.7f*Abs(v-.56f),
                        Aspect.Bloom=>-1.22f*v+.46f*v*v,
                        Aspect.Storm=>.74f*a+.24f*Sin(5*a),
                        Aspect.Moon=>.61f*Cos(PI*v),
                        _=>.76f*v
                    };
                    float wave=.5f+.5f*Cos(2*PI*((5+2*f.Plate)*u+sweep));
                    float line=Max(Pow(wave,5),Pow(1-v,16));
                    var p=belly(u,a,.008f+.016f*line);
                    var shade=Mix(f.Ink,f.Body,.34f+.26f*wave);
                    var tint=Mix(shade,f.Edge,line*(.27f+.36f*f.K));
                    mesh.Point(p,tint,Backbone(p.z),Finish.Shell,line,u,v);
                }
                if(i>0)mesh.Band(mesh.Count-2*(cols+1),cols+1,true,false);
            }
            DetailRange(first,Detail.ShellPlate,-1);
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
