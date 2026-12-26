using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The main beam sets the negative space between the two halves.
        // A stag carries an open fork. A spiked rack splays into a second,
        // steeper tier whose points still grow from the same beam.
        static Vector3 RackBeam(CrownArt art,float t,float spike)
        {
            float d=t*t,b=Sin(PI*t),s=Sin(PI*2*t),r=d*t;
            var parent=art.Family switch {
                Aspect.Fire=>new Vector3(-.24f*r+.142f*b,.27f*d,.084f*s),
                Aspect.Frost=>new Vector3(.304f*d,.04f*b,-.17f*d),
                Aspect.Bloom=>new Vector3(.278f*b-.32f*r,.195f*b-.18f*d,.074f*s),
                Aspect.Storm=>new Vector3(.214f*d,-.09f*s-.31f*r,.413f*d),
                Aspect.Moon=>new Vector3(.147f*b-.352f*r,.085f*b+.082f*d,.21f*b),
                _=>new Vector3(.12f*d,.185f*t,-.21f*b)
            };
            var path=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(-.28f*d+.078f*s,.48f*r,.23f*d),
                AspectBranch.Caldera=>new Vector3(.32f*r,-.43f*d,.05f*b),
                AspectBranch.Glacier=>new Vector3(.05f*d-.095f*b,.321f*d,-.124f*b),
                AspectBranch.Snowfall=>new Vector3(.32f*b+.15f*d,-.51f*r+.21f*b,.087f*b),
                AspectBranch.Orchard=>new Vector3(.158f*b-.29f*r,.23f*b-.33f*d,-.173f*d),
                AspectBranch.Briar=>new Vector3(-.152f*b+.076f*r,.21f*d,-.32f*d),
                AspectBranch.Tempest=>new Vector3(.36f*b-.26f*r,-.22f*d-.12f*s,.34f*r),
                AspectBranch.Lightning=>new Vector3(.344f*d-.18f*Abs(s),-.12f*d+.11f*b,.07f*s),
                AspectBranch.Aurora=>new Vector3(.254f*d-.102f*s,.19f*d+.1f*s,.37f*d),
                AspectBranch.Eclipse=>new Vector3(.241f*b-.391f*r,.31f*b-.262f*d,-.23f*r),
                AspectBranch.Daybreak=>new Vector3(.26f*d,-.24f*r,.11f*b),
                AspectBranch.Starfall=>new Vector3(-.17f*r,.32f*b-.198f*d,.18f*b),
                _=>parent
            };
            var shape=Vector3.Lerp(parent,path,art.At(t));
            // The outer cluster of spears leans as a bank, unlike the
            // upright points around a stag's high central fork.
            float rake=art.Family switch {
                Aspect.Fire=>.19f,Aspect.Frost=>-.17f,Aspect.Bloom=>.33f,
                Aspect.Storm=>.36f,Aspect.Moon=>-.09f,_=>.17f
            };
            return art.Grow(t)*(shape+new Vector3(rake*d,-.15f*b,.22f*d)*spike);
        }

        static Vector3 RackPoint(CrownArt art,float t,float at,int index,float spike)
        {
            float p=.5f+.5f*Sin(index*4.11f),alt=2*p-1;
            float r=t*t,b=Sin(PI*t),s=Sin(2*PI*t),q=r*t;
            float outer=Ease(.31f,.78f,at);
            float side=outer*2-1;
            var parent=art.Family switch {
                Aspect.Fire=>new Vector3(.17f*s+.25f*side*r,.51f*p*r,.09f*s*alt),
                Aspect.Frost=>new Vector3((.38f+.31f*spike)*side*t,.29f*alt*t,-.11f*r),
                Aspect.Bloom=>new Vector3(.33f*b-.34f*q,.21f*b-.42f*p*q,.25f*alt*r),
                Aspect.Storm=>new Vector3(.24f*s+.32f*r,-.34f*q,.42f*r),
                Aspect.Moon=>new Vector3(.12f*b-.57f*q,.27f*b+.15f*r,-.14f*q),
                _=>new Vector3(.62f*side*r,.22f*alt*r,.22f*r)
            };
            var path=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.17f*s*alt,.56f*outer*r+.25f*t,.37f*r),
                AspectBranch.Caldera=>new Vector3(.36f*r,.12f*r-.23f*p*t,.22f*alt*t),
                AspectBranch.Glacier=>new Vector3(.23f*t*alt,.78f*p*t,.15f*t*side),
                AspectBranch.Snowfall=>new Vector3(.37f*r,.24f*b-.79f*q,.2f*p*q),
                AspectBranch.Orchard=>new Vector3(.29f*side*b+.18f*r,.31f*b-.61f*q,.41f*side*r),
                AspectBranch.Briar=>new Vector3(.46f*alt*b-.29f*r,.14f*p*r,-.62f*q),
                AspectBranch.Tempest=>new Vector3(.31f*s-.16f*r,-.38f*q+.17f*b,.58f*r),
                AspectBranch.Lightning=>new Vector3(.5f*side*t+.19f*alt*Abs(s),.38f*p*t,-.27f*r),
                AspectBranch.Aurora=>new Vector3(.39f*s+.24f*r,.52f*alt*r,.36f*r),
                AspectBranch.Eclipse=>new Vector3(.25f*b-.66f*r,.25f*b-.67f*q,-.18f*r),
                AspectBranch.Daybreak=>new Vector3(.74f*side*t,.37f*alt*r,-.14f*t),
                AspectBranch.Starfall=>new Vector3(.41f*b,.25f*b-.69f*q,.45f*r),
                _=>parent
            };
            var cut=Vector3.Lerp(parent,path,art.At(at+(1-at)*t));
            // Secondary spikes break the contour above the original tines.
            return art.Grow(at+(1-at)*t)*(cut+spike*new Vector3(.26f*alt*t,
                .38f*alt*r,.254f*side*r));
        }

        // Shape both faces of a palm in the same polar coordinates. x is
        // spread, y is the height of the fan and z is its rearward sweep.
        // The pitch of the rim can change without opening a seam where
        // a finger meets the next one.
        static Vector3 PalmCut(CrownArt art,float f,float v,float leaf,int k)
        {
            float middle=Sin(f*PI),edge=1-middle,u=2*f-1;
            float cut=Sin(PI*f*3),crest=.5f+.5f*Sin(k*4.18f);
            float l=leaf,e=leaf*leaf,root=Ease(.09f,.96f,v);
            float dish=Sin(PI*v),wave=Sin(PI*2*leaf);
            var parent=art.Family switch {
                // Tall tongues grow from the low outer lip towards the heart.
                Aspect.Fire=>new Vector3(.17f*wave+.21f*edge*l,.49f*middle*l-.18f*root*edge,.17f*middle*e),
                Aspect.Frost=>new Vector3(.39f*(1-f)*root+.22f*l,.36f*l*(2*crest-1)-.19f*root,.074f*cut*root),
                Aspect.Bloom=>new Vector3(.27f*root-.26f*e,.21f*dish-.42f*edge*root+.11f*cut*root,.24f*middle*root),
                Aspect.Storm=>new Vector3(.48f*l+.11f*root,.39f*u*root-.19f*l,.39f*e+.12f*root),
                Aspect.Moon=>new Vector3(.223f*root-.64f*e,.36f*root*edge-.23f*middle*l,.13f*middle*e),
                _=>new Vector3(.19f*root+.28f*edge*l,.114f*cut*root+.245f*middle*l,.064f*root)
            };
            var path=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.07f*wave+.24f*e,.82f*l*middle-.081f*edge*root,.24f*l),
                AspectBranch.Caldera=>new Vector3(.465f*root-.129f*e,-.49f*l-.19f*edge*root,.17f*middle*root),
                AspectBranch.Glacier=>new Vector3(.26f*(1-f)*root,.64f*l*(crest-.39f)+.33f*middle*root,.096f*cut*root),
                AspectBranch.Snowfall=>new Vector3(.23f*root+.34f*l,.22f*middle*root-.76f*e,.161f*middle*l),
                AspectBranch.Orchard=>new Vector3(.233f*root+.09f*cut*l,.19f*dish-.58f*edge*root+.25f*cut*root,.32f*middle*e),
                AspectBranch.Briar=>new Vector3( .29f*root-.24f*l,.49f*edge*root-.36f*middle*l+.24f*cut*root,-.38f*e),
                AspectBranch.Tempest=>new Vector3(.26f*root+.29f*wave,.49f*u*root+.12f*dish-.3f*l,.44f*e),
                AspectBranch.Lightning=>new Vector3(.55f*root-.16f*Abs(wave),.56f*(crest-.4f)*l-.163f*root,.14f*l),
                AspectBranch.Aurora=>new Vector3(.21f*root+.31f*l,-.31f*u*root+.23f*cut*root+.119f*wave,.4f*l),
                AspectBranch.Eclipse=>new Vector3(.226f*root-.62f*e,.24f*edge*root-.47f*e,-.24f*e),
                AspectBranch.Daybreak=>new Vector3(.49f*(1-f)*root+.14f*l,-.28f*l+.32f*middle*root,.12f*root),
                // The last step restores every point of the original sunstone.
                AspectBranch.Starfall=>Vector3.zero,
                _=>parent
            };
            return art.Grow(v)*Vector3.Lerp(parent,path,art.At(v));
        }

        // A continuous flex gradient from the fixed burr to the rim keeps
        // the growing forks, welded palms and light channels in register.
        int[] rackJoints;
        void BindRack(int first,Vector3 seat,int side)
        {
            var art=new CrownArt(genes,Trait.Antlers);
            if(art.Strength==0 || OriginalPalm(art))return;
            rackJoints??=new int[6];
            int offset=side<0?0:3;
            for(int j=0;j<3;j++)rackJoints[offset+j]=Joint("Rack "+(offset+j),seat,head);
            float reach=.01f;
            for(int i=first;i<mesh.Count;i++)
                reach=Max(reach,(mesh.Position(i)-seat).sqrMagnitude);
            float scale=3/Sqrt(reach);
            for(int i=first;i<mesh.Count;i++)
            {
                float station=Clamp((mesh.Position(i)-seat).magnitude*scale,0,3);
                int j=Min(2,(int)station);
                int baseJoint=j==0?head:rackJoints[offset+j-1];
                mesh.Rebind(i,new Skin(baseJoint,rackJoints[offset+j],Ease(.08f,1,station-j)));
            }
        }

        bool OriginalPalm(CrownArt art)=>genes[Modifier.Palmation]>0 &&
            art.Path==AspectBranch.Starfall && art.Power>=1;

        void PoseRack(float time,float travel)
        {
            if(rackJoints==null)return;
            var art=new CrownArt(genes,Trait.Antlers);
            bool palm=genes[Modifier.Palmation]>0;
            float spikes=L(Branch.SpikedAntlers);
            float rigidity=palm?.88f:1-.15f*spikes;
            for(int j=0;j<rackJoints.Length;j++)
            {
                int s=j<3?-1:1;
                float station=(j%3+1)/3f;
                float phase=station*(palm?1.36f:2.19f+.48f*spikes);
                float t=time+.116f*travel*Sin(gait);
                float surge=Sin(3.14f*t-phase);
                float drift=Sin(1.03f*t-phase);
                float returnWave=Cos(1.61f*t-1.32f*phase);
                float beat=Pow(Max(0,Sin(2.45f*t-phase)),5);
                float quick=Sin(5.63f*t-2*phase);
                float wind=Cos(2.51f*t-1.61f*phase);
                float open=Cos(1.21f*t-.73f*phase);
                var parent=art.Family switch {
                    Aspect.Fire=>new Vector3(2.7f*surge,quick,1.6f*quick),
                    Aspect.Frost=>new Vector3(.67f*drift,.41f*returnWave,.54f*open),
                    Aspect.Bloom=>new Vector3(-1.52f*open,1.88f*drift,2.52f*open),
                    Aspect.Storm=>new Vector3(2.9f*surge,3.16f*wind,1.22f*quick),
                    Aspect.Moon=>new Vector3(1.65f*drift,2.37f*open,2.83f*drift),
                    _=>new Vector3(1.31f*returnWave,1.32f*surge,-2.67f*beat)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>new Vector3(3.26f*beat,-1.76f*surge,3.83f*beat-1),
                    AspectBranch.Caldera=>new Vector3(-1.12f*beat,.88f*open,1.53f*beat),
                    AspectBranch.Glacier=>new Vector3(.56f*open,1.1f*beat,.3f*wind),
                    AspectBranch.Snowfall=>new Vector3(-1.34f*drift,1.34f*returnWave,2.8f*returnWave),
                    AspectBranch.Orchard=>new Vector3(3.34f*returnWave,1.82f*drift,-2.11f*returnWave),
                    AspectBranch.Briar=>new Vector3(-1.54f*surge,2.26f*beat,2.12f*beat),
                    AspectBranch.Tempest=>new Vector3(3.88f*wind,-3.9f*surge,3.19f*wind),
                    AspectBranch.Lightning=>new Vector3(-3.51f*beat,1.53f*quick,4.9f*beat*quick),
                    AspectBranch.Aurora=>new Vector3(3.1f*returnWave,2.92f*drift,-3.5f*Sin(1.61f*t-2*phase)),
                    AspectBranch.Eclipse=>new Vector3(1.52f*open,-3.2f*drift,4.1f*Pow(.5f+.5f*drift,3)),
                    AspectBranch.Daybreak=>new Vector3(-2.21f*drift,1.17f*open,-3.55f*open),
                    AspectBranch.Starfall=>palm?Vector3.zero:new Vector3(1.61f*returnWave,1.43f*open,-1.56f*drift),
                    _=>parent
                };
                var pose=Vector3.Lerp(parent,path,art.At(station));
                float amount=art.Strength*rigidity*station*station*(1+.34f*travel);
                // Palms cup with the downbeat. Stag tines part, and the
                // second tier of the spiked form recoils across the beam.
                if(palm)pose=new Vector3(1.12f*pose.z,pose.x,.82f*pose.y);
                else pose+=spikes*new Vector3(-.46f*pose.z,.51f*pose.x,-.32f*pose.y);
                bones[rackJoints[j]].localRotation=Quaternion.Euler(pose.x*amount,s*pose.y*amount,s*pose.z*amount);
            }
        }
    }
}
