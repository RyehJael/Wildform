using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A sagittal blade changes the height of its web and the rake of
        // its trailing teeth. A storm crest branches in pairs on either side
        // of the same web. Neither draft lifts the roots off the skull.
        int keelJoint;
        void CrownKeel(Func<float,Vector3> spine,float charge,float span,float rise,float thickness,bool ridge)
        {
            var art=crestArt=new CrownArt(genes,Trait.CranialBlade);
            float strength=art.Strength;
            bool storm=charge>0;
            Vector3 P(float y,float z)=>new(0,rise*y,span*z);
            Vector3 Center(float t)
            {
                float b=Sin(PI*t), u=t*t, w=t*Sin(2*PI*t);
                var parent=art.Family switch {
                    Aspect.Fire=>P(1.57f*t-.176f*w,.974f*t-.061f*b),
                    Aspect.Frost=>P(1.35f*t,1.13f*t),
                    Aspect.Bloom=>P(1.7f*t+.173f*b,.87f*u),
                    Aspect.Storm=>P(1.19f*t+.213f*w,1.461f*t),
                    Aspect.Moon=>P(1.607f*t-.24f*b,1.05f*t+.213f*b),
                    _=>P(1.51f*t+.14f*b,.824f*t)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>P(2.24f*t-.119f*b,1.21f*t+.084f*w),
                    AspectBranch.Caldera=>P(.96f*t+.219f*b,.931f*t),
                    AspectBranch.Glacier=>P(1.951f*t,.719f*t),
                    AspectBranch.Snowfall=>P(1.21f*t+.469f*b,1.26f*u),
                    AspectBranch.Orchard=>P(1.76f*t+.232f*b,.668f*u+.072f*t),
                    AspectBranch.Briar=>P(1.24f*t+.053f*t*Asin(.96f*Sin(12*t)),1.143f*t),
                    AspectBranch.Tempest=>P(1.82f*t-.33f*w,.957f*t-.135f*b),
                    AspectBranch.Lightning=>P(1.36f*t+.096f*t*Asin(.94f*Sin(12*t)),1.447f*t),
                    AspectBranch.Aurora=>P(1.32f*t+.27f*b-.19f*w,1.63f*t),
                    AspectBranch.Eclipse=>P(.913f*t+.691f*b,1.176f*t-.226f*b),
                    AspectBranch.Daybreak=>P(2.17f*t+.137f*b,.49f*t),
                    AspectBranch.Starfall=>P(1.22f*t+.292f*b,1.51f*u),
                    _=>parent
                };
                var target=spine(0)+Vector3.Lerp(parent,path,art.At(t));
                return Vector3.Lerp(spine(t),target,art.Grow(t)*(storm?.62f:1));
            }

            Vector2 Section(float t)
            {
                float crest=Sin(PI*t), f=1-t, growth=art.Grow(t);
                float original=(1+.317f*crest)*Pow(f,.816f);
                float Scallop(float center,float size)=>Rounded((t-center)/size);
                float Tooth(float center,float size)=>Max(0,1-Abs(t-center)/size);
                float body=art.Family switch {
                    Aspect.Fire=>.372f*crest+.53f*Scallop(.381f,.104f)+.839f*Scallop(.643f,.136f),
                    Aspect.Frost=>.364f*crest+1.12f*Tooth(.51f,.35f),
                    Aspect.Bloom=>1.48f*Scallop(.496f,.294f),
                    Aspect.Storm=>.322f*crest+.87f*Scallop(.34f,.141f)+.44f*Scallop(.747f,.187f),
                    Aspect.Moon=>.866f*Scallop(.361f,.23f)+.164f*crest,
                    _=>1.29f*Scallop(.543f,.244f)+.357f*Abs(Sin(5*PI*t))*crest
                };
                float path=art.Path switch {
                    AspectBranch.Phoenix=>1.11f*Tooth(.451f,.224f)+.83f*Tooth(.681f,.136f)+.379f*crest,
                    AspectBranch.Caldera=>1.24f*Scallop(.521f,.383f)+.14f*Abs(Sin(17*t)),
                    AspectBranch.Glacier=>.67f*Tooth(.287f,.224f)+1.27f*Tooth(.667f,.317f),
                    AspectBranch.Snowfall=>.91f*Scallop(.373f,.213f)+.693f*Scallop(.747f,.197f),
                    AspectBranch.Orchard=>1.53f*Scallop(.621f,.289f)+.24f*crest,
                    AspectBranch.Briar=>.39f*crest+.773f*Max(0,Sin(24*t))*crest,
                    AspectBranch.Tempest=>1.39f*Scallop(.711f,.162f)+.44f*Scallop(.317f,.149f),
                    AspectBranch.Lightning=>.19f*crest+.556f*Abs(Sin(17*t))*crest,
                    AspectBranch.Aurora=>.57f*crest*(1+.44f*Sin(16*t)),
                    AspectBranch.Eclipse=>.794f*Scallop(.39f,.171f)+.119f*crest,
                    AspectBranch.Daybreak=>1.791f*Scallop(.461f,.424f)+.15f*Abs(Sin(8*PI*t)),
                    AspectBranch.Starfall=>.72f*Tooth(.42f,.282f)+.23f*crest,
                    _=>body
                };
                float breadth=Lerp(body,path,art.At(t))*Ease(1,.829f,t)+.437f*Pow(f,.83f);
                float web=Lerp(original,breadth*(storm?.51f:.68f),growth);
                return Sqrt(Ease(0,.196f,t))*new Vector2(.17f*width*Pow(f,.674f)*(1+.19f*growth),web*thickness);
            }

            int first=mesh.Count;
            keelJoint=Joint("Crest keel",Center(.127f),head);
            Skin Bind(float t)=>new Skin(head,keelJoint,Ease(.085f,.281f,t));
            Color Paint(float t,float a)
            {
                float face=Abs(Sin(a));
                float line=.076f*Sin(31*t+11*face);
                float pigment=.24f+.283f*t+.317f*Pow(face,5)+.143f*Abs(Cos(a*2))+line;
                return Mix(Colors.Base,art.Paint(pigment),art.Grow(t));
            }
            // At a jagged cut the local tangent can reverse across a
            // single ring. Spread the web over the chord of the whole
            // crest, retaining the profile without folding its surface.
            const int rings=82,sides=26;
            var axis=(Center(1)-Center(0)).normalized;
            var normal=Vector3.Cross(axis,Vector3.right).normalized;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                var size=Section(t);
                var center=Center(t);
                var skin=Bind(t);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=2*PI*j/sides,x=Cos(a),y=Sin(a);
                    var p=center+Vector3.right*(size.x*x)+normal*(size.y*y);
                    mesh.Point(p,Paint(t,a),skin,Finish.Enamel,x,y,t);
                }
                if(i>0)mesh.Band(start-sides,sides);
                if(i==0 || i==rings)mesh.Pole(start,sides,i==0?-axis:axis);
            }
            DetailRange(first,Detail.Crown);
            int count=storm?2+(genes[Branch.StormCrown]+1)/2:Max(2,genes[Trait.CranialBlade]-1);
            for(int j=0;j<count;j++)
            {
                float f=j/(float)(count-1);
                float t=.332f+.46f*f;
                var root=Center(t);
                if(storm)
                {
                    float spread=(.314f+.31f*charge)*(HasSlot(Slot.Ears)?.67f:1);
                    float height=(.493f+.54f*charge)*(1-.319f*f);
                    for(int s=-1;s<=1;s+=2)CrestProng(root,s,j,f,spread,height,ridge);
                }
                else CrestTooth(root,j,f,thickness,ridge);
            }
        }

        // The edge grows out of the keel as a sequence of cut lobes. The
        // first lobe is the lowest and takes the load of the following ones.
        void CrestTooth(Vector3 root,int j,float f,float thickness,bool ridge)
        {
            var art=crestArt;
            float reach=(1.74f-.419f*f)*thickness*(ridge?.689f:1);
            Vector3 Point(float u)
            {
                float b=Sin(u*PI), d=u*u, k=.68f+.32f*f;
                Vector3 Edge(float x,float y,float z)=>new(x*u,y*(ridge?1.28f:1),z*(ridge?.59f:1));
                var natural=Edge(0,d*(.063f+.537f*f),u+.27f*b);
                var body=art.Family switch {
                    Aspect.Fire=>Edge(.086f*Sin(4*u+j),1.43f*u+.23f*f*d,.276f*d-.176f*b),
                    Aspect.Frost=>Edge(.21f*Cos(PI*j),u*(.026f+.44f*f),u*1.67f),
                    Aspect.Bloom=>Edge(.461f*Cos(j*PI),1.267f*d,u+.447f*b),
                    Aspect.Storm=>Edge(.47f*Sin(6*u+f),.375f*u-.39f*b,1.894f*u),
                    Aspect.Moon=>Edge(.167f*b,1.36f*d,u+.329f*b),
                    _=>Edge(.197f*Cos(j*PI),u*(2.18f-1.81f*f),u*(1.81f*f-.56f))
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>Edge(.39f*Cos(j*PI),1.89f*d,1.832f*u+.273f*b),
                    AspectBranch.Caldera=>Edge(.088f*Cos(PI*j),.182f*d,.97f*u),
                    AspectBranch.Glacier=>Edge(.581f*Cos(PI*j),u*(1.132f+.52f*f),.89f*u),
                    AspectBranch.Snowfall=>Edge(.174f*Cos(PI*j),.423f*b-.178f*d,1.14f*u),
                    AspectBranch.Orchard=>Edge(.711f*Cos(j*PI),1.18f*d+.07f*b,1.09f*u+.117f*b),
                    AspectBranch.Briar=>Edge(.21f*Cos(j*PI),.818f*d+.29f*b,-.49f*k*u+.161f*b),
                    AspectBranch.Tempest=>Edge(.443f*Sin(u*PI),.289f*d-.41f*b,1.359f*u+.35f*b),
                    AspectBranch.Lightning=>Edge(.37f*Cos(PI*j),.58f*f*u+.174f*u*Asin(.94f*Sin(13*u)),1.94f*u),
                    AspectBranch.Aurora=>Edge(.45f*Sin(7*u+j),.33f*u*Sin(6*u+j)+.34f*d,2.21f*u),
                    AspectBranch.Eclipse=>Edge(.87f*Cos(PI*j)*b,-.367f*d+.211f*b,1.49f*u+.548f*b),
                    AspectBranch.Daybreak=>Edge(.144f*Cos(j*PI),.493f*u+.851f*f*u,1.39f*u),
                    AspectBranch.Starfall=>Edge(.232f*Cos(j*PI),.447f*b-.17f*d,u*(2.779f-1.031f*f)),
                    _=>body
                };
                return root+reach*Vector3.Lerp(natural,Vector3.Lerp(body,path,art.At(u)),art.Grow(u));
            }
            KeelRay(Point,j,0,f,1.16f,Vector3.right);
        }

        // Paired growths express the same Aspect laterally, opening above
        // the brow. Station is measured from the forehead toward the nape.
        void CrestProng(Vector3 root,int side,int j,float f,float spread,float height,bool ridge)
        {
            var art=crestArt;
            Vector3 Point(float u)
            {
                float b=Sin(PI*u),d=u*u,lick=u*Sin(8*u+f*4);
                float bolt=u*Asin(.974f*Sin(11*u+f));
                float z=(.135f+.229f*f)*u;
                Vector3 Ray(float x,float y,float trail)=>new(side*spread*x,height*y,(ridge?.46f:1)*trail);
                var natural=Ray(u*(1-.31f*f)+.228f*bolt,u,z);
                var body=art.Family switch {
                    Aspect.Fire=>Ray(1.29f*u+.264f*lick,u*(1.39f-.77f*f),z+.13f*lick),
                    Aspect.Frost=>Ray(u*(1.544f-f),u*(.61f+1.07f*f),z),
                    Aspect.Bloom=>Ray(.341f*u+.63f*b,u*(1.31f-.637f*f),.43f*d),
                    Aspect.Storm=>Ray(1.66f*u,u*(1.391f-.751f*f)-.191f*lick,z+.25f*b),
                    Aspect.Moon=>Ray(.67f*u+.789f*b,1.13f*u+.48f*f*d,z-.21f*b),
                    _=>Ray(u*(1.76f-.984f*f),u*(.73f+.811f*f),z)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>Ray((1.833f-.83f*f)*d+.216f*lick,1.88f*u-.87f*f*d,.45f*u),
                    AspectBranch.Caldera=>Ray((1.15f-.61f*f)*u,.612f*u+.164f*b,z),
                    AspectBranch.Glacier=>Ray(.719f*u+.17f*Cos(j*PI)*d,1.94f*u-.786f*f*u,z),
                    AspectBranch.Snowfall=>Ray((1.324f-.574f*f)*u,.74f*u+.49f*b,.573f*d),
                    AspectBranch.Orchard=>Ray(1.676f*d+.226f*b,.961f*u-.346f*f*d,z-.14f*b),
                    AspectBranch.Briar=>Ray(.74f*u+.317f*bolt,u*(1.169f+.318f*Cos(j*PI)),z),
                    AspectBranch.Tempest=>Ray(1.06f*u+.579f*lick,1.61f*u-.547f*f*d,.629f*u-.211f*b),
                    AspectBranch.Lightning=>Ray(1.71f*u+.391f*bolt,1.178f*u-.54f*f*u,z-.136f*bolt),
                    AspectBranch.Aurora=>Ray(1.294f*u+.24f*lick,.963f*u+.238f*lick,1.45f*d),
                    AspectBranch.Eclipse=>Ray(1.511f*u+.334f*b,1.47f*u-1.066f*d+.394f*b,z+.184f*lick),
                    AspectBranch.Daybreak=>Ray((1.34f-.84f*f)*u,(1.234f+.13f*f)*u,z),
                    AspectBranch.Starfall=>Ray((1.981f-.81f*f)*u,.538f*u+.421f*b,.97f*d),
                    _=>body
                };
                return root+Vector3.Lerp(natural,Vector3.Lerp(body,path,art.At(u)),art.Grow(u));
            }
            KeelRay(Point,j,side,f,1,Vector3.forward);
        }

        void KeelRay(Func<float,Vector3> path,int j,int side,float f,float scale,Vector3 across)
        {
            var art=crestArt;
            int id=crestRays.Count;
            int first=mesh.Count;
            int socket=Joint("Crest root "+id,path(.054f),keelJoint);
            int tip=Joint("Crest ray "+id,path(.543f),socket);
            crestRays.Add((socket,tip,side,f));
            Skin Bind(float t)=>t<.31f?new Skin(keelJoint,socket,Ease(.02f,.279f,t)):
                new Skin(socket,tip,Ease(.417f,.814f,t));
            Vector2 Profile(float t)
            {
                float end=1-t,b=Sin(t*PI),rim=Rounded((t-.691f)/.24f);
                float narrow=Pow(end,.74f);
                float parent=art.Family switch {
                    Aspect.Fire=>narrow*(1.12f+.31f*Sin(11*t)),
                    Aspect.Frost=>Min(1,3.54f*end)*(.89f+.281f*t),
                    Aspect.Bloom=>Sqrt(end)*(.737f+1.481f*b),
                    Aspect.Storm=>narrow*(.63f+.47f*rim),
                    Aspect.Moon=>narrow*(1.03f+.443f*b),
                    _=>narrow*(.721f+1.32f*rim)
                };
                float cut=art.Path switch {
                    AspectBranch.Phoenix=>narrow*(1.182f+.49f*rim),
                    AspectBranch.Caldera=>Min(1,7*end)*1.616f,
                    AspectBranch.Glacier=>Min(1,3.41f*end)*(1.21f+.477f*t),
                    AspectBranch.Snowfall=>Sqrt(end)*(.91f+1.46f*rim),
                    AspectBranch.Orchard=>Sqrt(end)*(.691f+2.1f*rim),
                    AspectBranch.Briar=>narrow*(1.13f+.843f*Max(0,Sin(22*t))),
                    AspectBranch.Tempest=>narrow*(.59f+.73f*b),
                    AspectBranch.Lightning=>Pow(end,.842f)*(.671f+.63f*Abs(Sin(15*t))),
                    AspectBranch.Aurora=>Sqrt(end)*(.842f+.336f*Sin(t*12+j)),
                    AspectBranch.Eclipse=>narrow*(.53f+.23f*Sin(7*t)),
                    AspectBranch.Daybreak=>Sqrt(end)*(.96f+1.54f*b),
                    AspectBranch.Starfall=>Pow(end,.991f)*(.741f+.54f*rim),
                    _=>parent
                };
                float breadth=Lerp(narrow,Lerp(parent,cut,art.At(t)),art.Grow(t))*Sqrt(Ease(0,.22f,t));
                return scale*breadth*(side==0?new Vector2(.076f*width,.106f):new Vector2(.086f,.094f));
            }
            Color Shade(float t)=>Mix(Colors.Accent,art.Paint(.341f+.63f*t),art.Grow(t));
            mesh.Tube(path,Profile,Shade,Bind,Finish.Enamel,41,12,across,.051f*art.Strength,
                (t,a)=>Mix(Shade(t),art.Light,art.Grow(t)*Pow(Abs(Sin(a)),7)*.41f));
            DetailRange(first,Detail.Crown,Repeat(f*.619f+.123f*side,1),.018f*art.Strength);
        }
    }
}
