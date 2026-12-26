using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The bracket is a continuous double surface. Fold its upper
        // skin and gills together so that a petal cut or rime scallop on
        // the pileus also reappears in the underside and the rolled lip.
        // x scales radius, y offsets height, z twists the gill meridian.
        static Vector3 BracketFold(SurfaceArt art,float r,float a,float upper,float phase)
        {
            float q=r*r;
            float crest=Cos(a);
            float gust=Sin(a);
            float rib=Cos(6*a+phase);
            float scallop=.5f+.5f*rib;
            float flute=Sin(5*a+phase+r*2);
            float flame=Sin(4*a+phase-r*3);
            float lobe=.5f+.5f*Sin(8*a+2*r);
            float hex=1/(1.14f*Cos(Repeat(a,PI/3)-PI/6));
            float dome=(1-r)*upper;
            float veil=q*(1-upper);
            var cap=art.Family switch {
                Aspect.Fire=>new Vector3(1+.17f*flame,.29f*dome+q*(.19f+.24f*flame),.51f*q),
                Aspect.Frost=>new Vector3(hex,.12f*dome+q*(.091f*scallop-.18f*crest),0),
                Aspect.Bloom=>new Vector3(.91f+.19f*flute,.36f*q+.12f*flute*r,.27f*r),
                Aspect.Storm=>new Vector3(1+.32f*gust,.14f*dome+.28f*gust*r+.15f*q*flame,.74f*q),
                Aspect.Moon=>new Vector3(.74f+.27f*q,.36f*dome-.29f*q+.21f*r*crest,-.36f*q),
                _=>new Vector3(.98f+.11f*lobe,.11f*dome+.09f*lobe*r+.14f*r*crest,0)
            };
            if(art.Path==AspectBranch.None)return cap;
            float fin=Pow(scallop,3);
            float hook=Pow(lobe,4);
            var lip=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.95f+q*(.3f*lobe+.46f*gust),
                    r*(.21f+.36f*lobe+.32f*gust),.31f*r),
                AspectBranch.Caldera=>new Vector3(.86f+.08f*rib,
                    .34f*Ease(.36f,.72f,r)-.19f*Ease(.74f,1,r)+.08f*q*flute,0),
                AspectBranch.Glacier=>new Vector3(.85f*hex,
                    .49f*dome+q*(.21f+.41f*fin),0),
                AspectBranch.Snowfall=>new Vector3(1.17f+.061f*flute,
                    .07f*dome-.14f*q-.28f*veil*fin,.12f*r),
                AspectBranch.Orchard=>new Vector3(1.01f+.29f*rib,
                    q*(.24f+.38f*scallop)+.09f*flute*r,.43f*r),
                AspectBranch.Briar=>new Vector3(.89f+.54f*hook,
                    .17f*dome+q*(-.1f+.56f*hook),-.36f*q),
                AspectBranch.Tempest=>new Vector3(1.02f+.14f*flame,
                    .19f*dome+.15f*r*flame+.12f*q*flute,1.22f*r),
                AspectBranch.Lightning=>new Vector3(.68f+.51f*fin,
                    .14f*dome+.32f*q*crest+.49f*fin*q,.46f*Ease(.43f,.58f,r)),
                AspectBranch.Aurora=>new Vector3(.86f+.22f*flute,
                    .12f*dome-.49f*q+.22f*r*flame,1.19f*q),
                AspectBranch.Eclipse=>new Vector3(.76f+.11f*flame,
                    .34f*dome-.19f*r-.49f*q*fin,-1.21f*q),
                AspectBranch.Daybreak=>new Vector3(.81f+.29f*lobe,
                    .53f*r+.28f*q*lobe-.19f*Sin(PI*r),0),
                _=>new Vector3(1+.61f*gust+.16f*flute,
                    .23f*dome-.14f*q-.28f*q*gust,.12f*r)
            };
            return Vector3.Lerp(cap,lip,art.At(r));
        }

        void FungalBracket(SurfaceArt art,Vector3 socket,Skin skin,int side,int row,float u,
            float h,float width,float step,float size,int gills,int rings)
        {
            float phase=u*5.4f+side*.59f;
            float wave=Sin(2.39996f*row);
            float k=art.Strength,p=art.Power;
            float sway=size*.084f*k;
            // Cant and stalk extension are linked to the weight and
            // direction of the mature cap. Keep hanging gills clear.
            var stalk=art.Family switch {
                Aspect.Fire=>new Vector3(.24f,1+.11f*wave,.16f),
                Aspect.Frost=>new Vector3(.54f,1.17f,-.14f),
                Aspect.Bloom=>new Vector3(.36f,.91f,.17f),
                Aspect.Storm=>new Vector3(.16f,1.04f,.42f),
                Aspect.Moon=>new Vector3(.59f,1.47f,.07f),
                _=>new Vector3(.49f,.81f,0)
            };
            var mature=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.84f,.93f,.38f),
                AspectBranch.Caldera=>new Vector3(.24f,.69f,0),
                AspectBranch.Glacier=>new Vector3(.28f,1.31f,-.08f),
                AspectBranch.Snowfall=>new Vector3(.51f,.81f,.19f),
                AspectBranch.Orchard=>new Vector3(.64f,1.03f,0),
                AspectBranch.Briar=>new Vector3(.31f,1.26f+.41f*wave,-.25f),
                AspectBranch.Tempest=>new Vector3(.27f,.92f,.17f),
                AspectBranch.Lightning=>new Vector3(.68f,1.46f,.11f),
                AspectBranch.Aurora=>new Vector3(.49f,1.91f,.41f),
                AspectBranch.Eclipse=>new Vector3(.79f,1.61f+.31f*wave,-.09f),
                AspectBranch.Daybreak=>new Vector3(.49f,.74f,0),
                AspectBranch.Starfall=>new Vector3(.52f,1.28f,.56f),
                _=>stalk
            };
            stalk=Vector3.Lerp(new Vector3(.34f,1,0),Vector3.Lerp(stalk,mature,p),k);
            var reach=new Vector3(side*width*stalk.x,h*stalk.y,stalk.z*step);
            var top=socket+reach;
            float bend=k*size*.067f;
            Vector3 Stem(float t)=>socket+reach*t+new Vector3(-side*bend*Sin(PI*t),
                -.094f*(1-t),wave*bend*Sin(PI*t));
            Color cream=Mix(Colors.Belly,Hex(0xffcf87),.68f);
            Color rust=Mix(Hex(0xa7223c),Colors.Ink,.196f);
            int first=mesh.Count;
            mesh.Tube(Stem,t=>new Vector2(1,.824f)*size*(.092f+.061f*Pow(2*t-1,2)),
                t=>Mix(Mix(Colors.Base,cream,t),art.Paint(.19f+.29f*t),art.Grow(t)),
                _=>skin,Finish.Petal,13,15);
            BlendSocket(first,.109f);
            DetailRange(first,Detail.Back,phase,sway,0,.41f);

            int radial=4*gills;
            Vector3 Scatter(float r,float a,float upper,out float v)
            {
                float flute=1+.052f*r*Sin(7*a+row)+.041f*r*Sin(5*a);
                var form=Vector3.Lerp(new Vector3(flute,0,0),BracketFold(art,r,a,upper,phase),art.Grow(r));
                v=1.18f*r+.16f*Cos(5*a+phase);
                float y=r*((.036f-.017f*k)*Sin(4*a+row)+.088f*side*Cos(a));
                float turn=a+form.z;
                return top+new Vector3(width*r*form.x*Cos(turn),size*(form.y+y),step*.622f*r*form.x*Sin(turn));
            }

            first=mesh.Count;
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                float r=Max(0,Sin(t*PI));
                bool underside=t<.5f;
                float upper=Ease(.22f,.79f,t);
                float kEdge=art.Grow(r);
                int start=mesh.Count;
                for(int i=0;i<radial;i++)
                {
                    float a=2*PI*i/radial;
                    float gill=.5f+.5f*Cos(gills*a+.649f*r);
                    var pos=Scatter(r,a,upper,out float v);
                    float y=underside?-.094f*Cos(PI*t)-.036f*gill*r:
                        .171f*Pow(Clamp01(-Cos(PI*t)),.818f);
                    pos.y+=y*size;
                    float band=.5f+.5f*Cos(23*r+.59f*Sin(5*a));
                    float rim=Ease(.91f,.998f,r);
                    Color n=underside?Mix(Hex(0xa05039),cream,.31f+.661f*gill):
                        Mix(rust,Hex(0xff8440),.244f+.53f*band);
                    float tone=underside?.19f+.44f*gill:
                        .17f+.23f*band+.31f*Pow(Max(0,v),1.6f)+.11f*gill;
                    if(art.Path==AspectBranch.Caldera)
                    {
                        // A bright lake is invisible below eye level. Let
                        // fissures cross the rim and trickle down the gills.
                        float seam=Cos(5*a+phase+.76f*Sin(5.4f*t)+.58f*Sin(3*a));
                        float run=Ease(.61f,.99f,seam)*Ease(.16f,.53f,t);
                        float melt=Max(Ease(.77f,.38f,r)*upper,run);
                        tone=Lerp(tone,.14f+.16f*band+.72f*melt+.13f*rim,p);
                    }
                    Color c=art.Paint(tone+.23f*rim);
                    if(art.Path==AspectBranch.Orchard)
                        c=Mix(c,Hex(0x387140),p*(1-upper)*Ease(.87f,.52f,r));
                    if(art.Path==AspectBranch.Snowfall)c=Shade(c,1-.16f*p*(1-upper));
                    mesh.Point(pos,Mix(Mix(n,cream,rim),c,kEdge),skin,Finish.Petal,
                        Cos(a)*r,Sin(a)*r,r);
                }
                if(j>0)mesh.Band(start-radial,radial,true);
            }
            DetailRange(first,Detail.Back,phase,sway,.41f,1);

            // On drooping forms some gills grow beyond the rolled lip.
            // Their starts are inside the double surface, in the same
            // phase as the underside so that the junction stays closed.
            if(art.Path is not (AspectBranch.Starfall or AspectBranch.Aurora or AspectBranch.Eclipse))return;
            int count=art.Path==AspectBranch.Aurora?14:8;
            for(int i=0;i<count;i++)
            {
                float part=Ease(.13f+.23f*(i%3),.63f+.172f*(i%3),p);
                if(part==0)continue;
                float a=2*PI*i/count+phase;
                var lip=Scatter(.96f,a,.45f,out _);
                var outwards=Vector3.ProjectOnPlane(lip-top,Vector3.up).normalized;
                float scale=part*size*(.83f+.22f*Sin(5*a+row));
                bool dusk=art.Path==AspectBranch.Eclipse;
                bool silk=art.Path==AspectBranch.Aurora;
                Vector3 Fall(float t)=>lip+scale*(Vector3.down*(t*(silk?.46f:dusk?.39f:.31f))+
                    outwards*(dusk?.13f*Sin(PI*1.32f*t):.13f*t)+
                    Vector3.forward*(silk?.24f*t*t:dusk?.11f*t:.48f*t*t));
                first=mesh.Count;
                mesh.Tube(Fall,t=>new Vector2(silk?.11f:dusk?.063f:.021f,silk?.019f:.026f)*
                    scale*Pow(1-t,.61f),t=>art.Paint(.43f+.56f*t),_=>skin,Finish.Satin,
                    12,7,Vector3.Cross(outwards,Vector3.up));
                DetailRange(first,silk?Detail.BackFilm:dusk?Detail.Back:Detail.BackEdge,
                    phase,sway,.95f,1);
            }
        }
    }
}
