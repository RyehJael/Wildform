using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The whole cup, including its inner lip, follows the Aspect's
        // radial profile. Only the bone weights taper at the skull.
        void SculptRound(int s,Vector3 seat,int joint,float rank,bool crown,SurfaceArt art)
        {
            const int sides=160,rings=44;
            float ape=L(Branch.ApeMuzzle);
            float clear=ShoulderClearance(rank);
            float w=width*(.176f+.192f*rank)*(1-.266f*ape)*(1-.24f*clear);
            float h=height*(.203f+.196f*rank)*(1-.32f*ape);
            float size=Min(w,h);
            float cup=Ease(.21f,.93f,rank);
            var center=seat+new Vector3(s*w*(.399f+.32f*ape),h*.368f,0);
            var ribs=new ConchRib[sides];
            for(int j=0;j<sides;j++)ribs[j]=new ConchRib(art,Tau*j/sides);
            int first=mesh.Count;
            for(int i=0;i<=rings;i++)
            {
                float theta=PI*i/rings;
                float r=Max(0,Sin(theta)),front=Cos(theta);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    var profile=ribs[j].Section(art,r,front,cup,felineRank,crown,out var pigment);
                    // The shortest clefts must still seat inside the cheek,
                    // even on an ape whose listening cup sits farther out.
                    float hinge=Ease(-.48f,.18f,profile.x+.42f*profile.y);
                    float x=w*(profile.x-(1-hinge)*(.17f+.32f*ape));
                    float y=h*(profile.y-(1-hinge)*.16f);
                    float depth=size*profile.z*(.42f+.58f*hinge);
                    // Turn the lip away from a knuckle walker's deltoid.
                    float shoulder=Max(0,.72f*w+x)*clear;
                    var point=center+new Vector3(s*x,y+.22f*shoulder,depth-.55f*shoulder);
                    mesh.Point(point,pigment,new Skin(head,joint,hinge),Finish.Petal,
                        r*Cos(Tau*j/sides),r*Sin(Tau*j/sides),r*hinge);
                }
                if(i>0)mesh.Band(start-sides,sides,s<0);
                if(i==0 || i==rings)mesh.Pole(start,sides,i==0?Vector3.back:Vector3.forward);
            }
            Vector4 Flex(int i)
            {
                var p=mesh.Parameters(i);
                return new Vector4(0,p.w,3.34f*p.y+1.79f*p.x,size*.14f);
            }
            bool silk=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            SurfaceRange(first,silk?Detail.EarFilm:Detail.Pinna,Flex);
            if(!silk)return;

            // The luminous thread has its own opaque triangles. Match the
            // film's skin weights and phase at each point around the lip.
            int Lip(int j)=>first+sides*(rings/2)+(j+sides/2)%sides;
            const int cross=8;
            int border=mesh.Count;
            for(int j=0;j<sides;j++)
            {
                int index=Lip(j);
                var p=mesh.Position(index);
                var tangent=(mesh.Position(Lip(j+1))-mesh.Position(Lip(j-1))).normalized;
                var right=Vector3.Cross(tangent,Vector3.forward).normalized;
                var up=Vector3.Cross(tangent,right);
                var weight=mesh.WeightAt(index);
                var skin=new Skin(weight.boneIndex0,weight.boneIndex1,weight.weight1);
                for(int col=0;col<cross;col++)
                {
                    float a=Tau*col/cross;
                    var radial=right*Cos(a)+up*Sin(a);
                    mesh.Point(p+radial*(size*.029f*art.Power),art.Tip,skin,Finish.Enamel);
                }
                if(j>0)mesh.Band(mesh.Count-2*cross,cross);
            }
            mesh.Join(mesh.Count-cross,border,cross);
            SurfaceRange(border,Detail.Helix,i=>Flex(Lip((i-border)/cross)));
        }

        readonly struct ConchRib
        {
            readonly Vector4 form;
            readonly float angle;

            // Edges can be cut straight, tapered to a long point, or
            // rounded over. q is measured from the outside of the ear.
            static float Cut(float q,float center,float arc)=>Max(0,1-Abs((q-center)/arc));
            static float Curl(float q,float center,float arc)=>Pow(Cut(q,center,arc),1.7f);
            static float Petal(float q,float center,float arc)=>Sqrt(Max(0,1-Pow((q-center)/arc,2)));
            static float Wave(float a)=>.5f+.5f*Cos(a);
            static float Saw(float a)=>1-Abs(Repeat(a/PI+1,2)-1);

            // The four coordinates are the reach of the lip, the
            // amount it winds around the bowl, its relief and the
            // strength of the underlying rib.
            public ConchRib(SurfaceArt art,float q)
            {
                angle=q>PI?q-Tau:q;
                form=Cup(art,angle);
            }

            static Vector4 Cup(SurfaceArt art,float q)
            {
                float v=Sin(q);
                float tongues=Curl(q,.24f,.69f)+1.22f*Curl(q,.91f,.58f)+.61f*Curl(q,1.49f,.47f);
                float shards=Saw(10*q-1);
                float leaf=Petal(q,.88f,.72f)+.82f*Petal(q,-.2f,.53f)+.42f*Petal(q,-.97f,.41f);
                float current=Wave(3*q-.91f);
                float tips=Cut(q,.93f,.57f)+.9f*Cut(q,-.99f,.59f);
                float pleat=Wave(14*q+.4f);
                Vector4 basis=art.Family switch {
                    Aspect.Fire=>new(.9f+.83f*tongues+.24f*v,.29f,.21f*Sin(9*q),tongues),
                    Aspect.Frost=>new(1.02f+shards*(.52f-.22f*v),-.09f,.38f*(shards-.5f),shards),
                    Aspect.Bloom=>new(.86f+.81f*leaf,-.11f,-.18f*leaf,leaf),
                    Aspect.Storm=>new(.71f+.98f*current,.67f,.39f*Sin(3*q-.91f),current),
                    Aspect.Moon=>new(.78f+1.09f*tips,.04f,.24f-.51f*tips,tips),
                    _=>new(1.36f+.28f*pleat+.19f*v,.04f,.13f*pleat,pleat)
                };
                if(art.Power==0)return basis;
                float pinion=Wave(7*q-.61f);
                float basalt=Ease(.11f,.36f,Wave(6*q-.65f));
                float prism=Cut(q,.1f,.79f)+.59f*Cut(q,1.18f,.51f);
                float snow=Pow(Wave(6*q-.1f),.51f);
                float blossom=Pow(Wave(7*q+.62f),.39f);
                float thorn=Pow(Saw(11*q),2.37f);
                float cloud=Pow(Wave(9*q+.58f),.34f);
                float bolt=Cut(q,-.53f,.51f)+.78f*Cut(q,.38f,.33f)+.36f*Cut(q,1.13f,.29f);
                float silk=Wave(4*q+1.21f);
                float shade=Pow(Wave(6*q-.11f),1.37f);
                float ray=Pow(Saw(13*q-.66f),1.46f);
                float drop=Pow(Wave(9*q),2);
                Vector4 path=art.Path switch {
                    AspectBranch.Phoenix=>new(.84f+pinion*(.91f+.51f*v),-.35f,-.26f*pinion,pinion),
                    AspectBranch.Caldera=>new(.85f+.37f*basalt-.23f*v,.03f,.34f-.52f*basalt,1-basalt),
                    AspectBranch.Glacier=>new(.84f+1.44f*prism,.07f,.32f*prism,prism),
                    AspectBranch.Snowfall=>new(1.14f+.51f*snow-.34f*v,-.17f,-.19f*snow,snow),
                    AspectBranch.Orchard=>new(.75f+1.02f*blossom,.21f,.29f*blossom,blossom),
                    AspectBranch.Briar=>new(.77f+1.32f*thorn,-.24f,.12f*thorn,thorn),
                    AspectBranch.Tempest=>new(1.05f+.39f*cloud+.48f*Wave(2*q+1.3f),.33f,.34f*Sin(5*q),cloud),
                    AspectBranch.Lightning=>new(.68f+1.67f*bolt,.13f,.16f-.43f*bolt,bolt),
                    AspectBranch.Aurora=>new(.94f+1.21f*silk,-.48f,.58f*Sin(4*q+1.21f),silk),
                    AspectBranch.Eclipse=>new(.62f+1.56f*shade,-.58f,-.28f*shade,shade),
                    AspectBranch.Daybreak=>new(.92f+.26f*v+ray*(.94f+.48f*v),.14f,.18f*ray,ray),
                    _=>new(.85f-.26f*v+drop*(.79f-.42f*v),-.21f,.21f*drop,drop)
                };
                return Vector4.Lerp(basis,path,art.Power);
            }

            // Curl by distance from the bowl. A long flame turns farther
            // than either side of its cleft, without crossing its neighbour.
            public Vector3 Section(SurfaceArt art,float r,float front,float cup,float lion,
                bool crown,out Color colour)
            {
                float k=.42f+.58f*art.Strength,b=art.At(r);
                float reach=Lerp(.78f,form.x,k);
                float distance=r*Lerp(.81f,reach,Ease(0,.88f,r));
                float twist=k*form.y*(distance-.43f);
                float dx=distance*Cos(angle+twist);
                float dy=distance*Sin(angle+twist);
                float edge=Ease(.7f,1,r);
                float arc=Ease(.13f,1,r);
                // Gather the inner folds against the skull. Compression
                // preserves the cuts between them right through the hinge.
                float x=dx*(1-.16f*lion)+.13f*distance+(.11f+.21f*lion)*dy;
                float y=dy*1.03f+.14f*distance;
                if(x<0)x/=1-.33f*x;
                if(y<0)y/=1-.32f*y;
                if(crown && dy>0){x+=.29f*dy;y-=.15f*dy;}
                float ridge=Clamp01(form.w);
                float inner=CurlBand(r,.51f+.083f*Sin(angle*2-2*r),.17f);
                float relief=art.Family switch {
                    Aspect.Fire=>.16f*Sin(8*r+3*angle)-.21f*ridge,
                    Aspect.Frost=>.23f*Abs(2*ridge-1)-.14f,
                    Aspect.Bloom=>-.19f*ridge-.05f*Wave(28*r+7*angle),
                    Aspect.Storm=>.23f*Sin(3*angle-6*r),
                    Aspect.Moon=>-.21f*ridge+.08f*Cos(6*angle),
                    _=>-.21f*ridge+.09f*Pow(ridge,6)
                };
                float z=.15f*x-.18f*front+(.16f+.17f*cup)*(1-arc)
                    +k*(r*r*form.z+arc*relief-.13f*inner-.089f*edge);
                float light=Ease(-.12f,.46f,front);
                float shade=.16f*inner*light+.11f*edge-.075f*(1-light);
                float glaze=Wave(3*angle+9*r+1.67f*Sin(4*angle-3*r));
                float helix=CurlBand(r,.963f,.074f);
                float rib=Pow(ridge,6);
                float thorn=Saw(14*angle+6*r+Sin(11*r));
                float grain=Wave(17*angle+2*Sin(13*r+angle));
                float tone=art.Family switch {
                    Aspect.Fire=>.19f+.28f*glaze+.29f*ridge+.18f*r,
                    Aspect.Frost=>.14f+.26f*thorn+.34f*ridge+.14f*r,
                    Aspect.Bloom=>.14f+.24f*ridge+.23f*grain+.29f*edge,
                    Aspect.Storm=>.18f+.23f*ridge+.24f*glaze+.17f*r,
                    Aspect.Moon=>.28f+.23f*glaze+.22f*ridge+.18f*edge,
                    _=>.34f+.19f*glaze+.21f*ridge+.17f*r
                };
                float path=art.Path switch {
                    AspectBranch.Phoenix=>.17f+.36f*ridge+.25f*glaze+.17f*grain,
                    AspectBranch.Caldera=>.08f+.11f*glaze+.65f*Pow(thorn,6)+.33f*ridge,
                    AspectBranch.Glacier=>.2f+.36f*thorn+.24f*ridge+.12f*grain,
                    AspectBranch.Snowfall=>.27f+.19f*glaze+.14f*ridge+.16f*edge,
                    AspectBranch.Orchard=>.15f+.31f*ridge+.23f*glaze+.17f*edge,
                    AspectBranch.Briar=>.16f+.14f*grain+.21f*ridge+.12f*thorn,
                    AspectBranch.Tempest=>.14f+.33f*glaze+.18f*grain+.18f*edge,
                    AspectBranch.Lightning=>.09f+.18f*glaze+.22f*ridge+.62f*Pow(thorn,6),
                    AspectBranch.Aurora=>.27f+.37f*glaze+.18f*ridge+.12f*edge,
                    AspectBranch.Eclipse=>.06f+.13f*grain+.16f*ridge+.18f*edge,
                    AspectBranch.Daybreak=>.17f+.19f*grain+.33f*ridge+.27f*r,
                    _=>.09f+.11f*glaze+.33f*ridge+.17f*grain
                };
                float outline=Lerp(.21f,art.Path switch {
                    AspectBranch.Eclipse=>.51f,AspectBranch.Caldera=>.04f,
                    AspectBranch.Briar=>.11f,AspectBranch.Starfall=>.32f,_=>.21f
                },b);
                var pigment=art.Paint(Lerp(tone,path,b)+outline*helix+
                    (shade+.22f*rib*arc)*(art.Path==AspectBranch.Eclipse?1-.83f*b:1));
                if(art.Path==AspectBranch.Orchard)
                    pigment=Mix(pigment,Hex(0x377043),b*(1-Ease(.13f,.53f,r)));
                // Keep a deep, smooth well at the hinge. Pleat colours
                // merge before meeting at the common pole of the cup.
                var well=art.Paint(art.Path==AspectBranch.Aurora?.16f+.45f*b:.16f);
                pigment=Mix(well,pigment,Ease(0,.61f,r));
                colour=Shade(pigment,.72f+.28f*art.Strength);
                return new Vector3(x,y,z);
            }

            static float CurlBand(float v,float centre,float width)
                =>1-Ease(0,width,Abs(v-centre));
        }
    }
}
