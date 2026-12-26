using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The inner locks are the tall pilot flame. Outer locks catch the
        // wind and peel off its sides. The fourth channel sculpts the width.
        static Vector4 FlameLock(TailArt art,float t,int j,float a,float phase,float layer)
        {
            float x=Cos(a)*layer,z=Sin(a)*layer,core=1-layer;
            float pair=j%2==0?-1:1,band=j%3-1;
            float body=Sin(PI*t),tip=t*t,lift=.48f+.71f*core+.14f*phase;
            float roll=7*t+phase,wind=Sin(roll),wake=Cos(roll);
            float twist=a+4*t,hook=Ease(.6f,1,t);
            float curl=Asin(Sin(10*t+.33f*phase))*.63662f;
            float rim=Sin(2.34f*t);
            Vector4 flame=art.Family switch {
                // One wavering spire. The lower licks flow around it.
                Aspect.Fire=>new Vector4(.34f*x*rim+.14f*wind*t,
                    (lift+.34f*core)*t,.31f*z*rim+.23f*wake*t+.24f*t,.63f+.18f*wind),
                // A frozen flare that splits away from the core.
                Aspect.Frost=>new Vector4(.53f*x*tip,
                    (.54f+.46f*core+.34f*phase)*t,.25f*z*t+.49f*tip,.74f-.14f*layer),
                // Spiral bud, held open on one side by the heat.
                Aspect.Bloom=>new Vector4(.47f*layer*Cos(twist)*rim,
                    .36f*body+(.69f+.23f*phase-.31f*layer)*tip,
                    .47f*layer*Sin(twist)*rim+.14f*t,.67f+.29f*body),
                Aspect.Storm=>new Vector4(.27f*x*rim+.24f*wind*t,
                    .31f*Sin(6.52f*t)+(.32f*band+.3f)*tip+.21f*z*t,
                    (.72f+.54f*core+.19f*phase)*t,.61f+.17f*wake),
                Aspect.Moon=>new Vector4(.23f*x*t+.16f*wake*t,
                    (.45f+.19f*phase+.31f*pair)*t+.34f*body-.31f*tip,
                    .43f*z*t+.82f*rim,.59f-.17f*t),
                _=>new Vector4(.51f*x*tip,
                    (.44f+.58f*core+.12f*phase)*t+.19f*Sin(6*t)*t,
                    .67f*z*t+.21f*tip-.31f*hook,.57f+.15f*rim)
            };
            float change=art.At(t);
            if(change==0)return flame;
            float whirl=7*t+a*.27f;
            float crown=Ease(.28f,.89f,layer),fold=4.7f*hook;
            Vector4 path=art.Path switch {
                // Two high flames return over a smaller one between them.
                AspectBranch.Phoenix=>new Vector4(.29f*x*rim+.13f*pair*t,
                    (lift+.23f)*t+.29f*hook,
                    .44f*pair*Sin(2.91f*t)+.21f*t+.13f*wind*t,.56f+.17f*wake),
                AspectBranch.Caldera=>new Vector4(.47f*x*tip,
                    (.19f+.47f*layer+.17f*phase)*t+.08f*body,
                    .43f*z*tip+.23f*t,.57f+.12f*Cos(17*t)),
                AspectBranch.Glacier=>new Vector4(.19f*x*t,
                    (1.61f-.91f*layer)*t,.42f*t+.31f*z*t,.78f+.11f*phase),
                AspectBranch.Snowfall=>new Vector4(.44f*x*rim,
                    (.14f+.11f*phase)*t+.51f*body-.35f*layer*tip,
                    .42f*z*t+.73f*t,.72f+.21f*tip),
                AspectBranch.Orchard=>new Vector4(.57f*x*rim,
                    (.91f-.96f*crown)*t+.39f*rim-.19f*hook,
                    .54f*z*rim+.26f*t,.61f+.36f*rim),
                AspectBranch.Briar=>new Vector4(.29f*x*rim+.15f*pair*curl*t,
                    (.74f+.31f*phase)*t+.23f*curl*t,
                    .17f*z*t+.47f*pair*tip+.31f*t,.5f+.24f*Abs(curl)),
                AspectBranch.Tempest=>new Vector4(.41f*Sin(whirl)*t+.18f*x*rim,
                    lift*t+.13f*tip,.41f*Cos(whirl)*t+.18f*z*rim+.26f*t,.62f+.13f*wind),
                AspectBranch.Lightning=>new Vector4(.28f*x*t+.18f*pair*curl*t,
                    .39f*pair*t+.31f*curl*t+.15f*band*t,
                    (.92f+.39f*core+.16f*phase)*t,.52f+.17f*curl),
                AspectBranch.Aurora=>new Vector4(.3f*x*t+.22f*Sin(5*t+z)*t,
                    (.41f+.46f*band)*t+.36f*wind*t,
                    (1.18f+.32f*phase)*t,.68f+.2f*wind),
                AspectBranch.Eclipse=>new Vector4(.36f*x*rim+.14f*wind*t,
                    .24f*body-(.29f+.36f*layer)*tip+.19f*pair*Sin(fold)*hook,
                    (.73f+.34f*phase)*t+.16f*Sin(fold)*hook,.56f-.32f*tip),
                AspectBranch.Daybreak=>new Vector4(.19f*x*rim,
                    (.34f+.83f*Cos(1.46f*z))*t+.11f*wind*t,
                    (.31f+.92f*Sin(1.46f*z))*t,.79f-.21f*tip),
                _=>new Vector4(.17f*x*rim,
                    .36f*body-.41f*tip+.24f*phase*t+.23f*z*t,
                    (.79f+.73f*core+.19f*band)*t,.49f+.24f*hook)
            };
            return Vector4.Lerp(flame,path,change);
        }

        // A frost tuft grows in plates with a shared root. Keep the broad
        // faces straight or bent at a seam, even on the more fluid paths.
        static Vector4 RimeShard(TailArt art,float t,int j,float a,float phase,float layer)
        {
            float x=Cos(a)*layer,z=Sin(a)*layer,core=1-layer;
            float pair=j%2==0?-1:1,band=j%3-1;
            float cut=Max(0,t-.58f)*2.38f;
            float fork=Max(0,t-.33f)*1.49f;
            float crest=.28f+.71f*core+.14f*phase;
            float tip=t*t,b=Sin(PI*t);
            float elbow=Asin(Sin(9*t))*.63662f;
            float rim=Sin(2.72f*t);
            Vector4 shard=art.Family switch {
                Aspect.Fire=>new Vector4(.32f*x*t+.12f*pair*cut,
                    (crest+.38f)*t+.16f*fork,.34f*z*t+.63f*cut,.74f-.19f*layer),
                Aspect.Frost=>new Vector4(.49f*x*t,
                    (crest+.46f*core)*t,.68f*z*t+.39f*t,.91f-.26f*layer),
                Aspect.Bloom=>new Vector4(.69f*x*rim,
                    (.17f+.7f*core)*t+.19f*fork,.58f*z*rim+.17f*t,.69f+.24f*fork),
                Aspect.Storm=>new Vector4(.21f*x*t+.22f*fork,
                    (.37f*z+.17f*pair)*t+.23f*elbow*t,
                    (.74f+.39f*core+.18f*phase)*t,.69f-.13f*layer),
                Aspect.Moon=>new Vector4(.29f*x*t,
                    (.21f+.49f*z)*t+.53f*b-.16f*cut,
                    (.54f+.59f*core)*t-.49f*cut,.59f+.17f*tip),
                _=>new Vector4(.21f*x*t,
                    (.37f+.97f*Cos(2.21f*z))*t,
                    (.34f+.86f*Sin(2.21f*z))*t,.64f-.16f*layer)
            };
            float change=art.At(t);
            if(change==0)return shard;
            float curl=3.61f*t+.18f*phase;
            float diamond=.23f+.92f*(1-Abs(z));
            float spire=1-Ease(.22f,.44f,layer);
            Vector4 path=art.Path switch {
                AspectBranch.Phoenix=>new Vector4(.61f*x*fork,
                    (.52f+.69f*layer+.18f*phase)*t,
                    .26f*z*t+.51f*t-.46f*cut,.56f+.19f*rim),
                AspectBranch.Caldera=>new Vector4(.42f*x*fork,
                    (.31f+.36f*layer+.12f*band)*t,.49f*z*fork+.42f*t,.69f+.04f*fork),
                // Fuse the core into one great lancet with staggered
                // shoulders. Keep its companion shards close to the sides.
                AspectBranch.Glacier=>new Vector4(.16f*x*t,
                    (.32f+.29f*core)*t+.11f*z*t,
                    (1.49f-.89f*layer+.13f*phase)*t,1.01f-.35f*t),
                AspectBranch.Snowfall=>new Vector4(.49f*x*rim,
                    .41f*rim-(.18f+.48f*layer+.17f*phase)*fork,
                    .38f*z*rim+.53f*t,.74f+.24f*rim),
                AspectBranch.Orchard=>new Vector4(.63f*x*fork,
                    (.72f+.29f*core)*t-.59f*layer*cut,
                    .61f*z*fork+.24f*t,.5f+.64f*fork),
                AspectBranch.Briar=>new Vector4(.37f*x*t,
                    (.43f*pair+.36f*phase+.13f)*fork,
                    (.94f+.49f*core)*t-.64f*layer*cut,.72f-.23f*cut),
                AspectBranch.Tempest=>new Vector4(.49f*x*rim+.29f*Sin(curl)*t,
                    .19f*rim+.61f*z*t+.49f*cut,
                    (1.09f+.29f*core)*t-.59f*cut,.51f+.13f*rim),
                AspectBranch.Lightning=>new Vector4(.26f*x*t+.11f*elbow*t,
                    diamond*t+.27f*pair*elbow*t,
                    .63f*z*t+.31f*fork-.27f*elbow*t,.53f+.12f*pair),
                AspectBranch.Aurora=>new Vector4(.54f*x*t+.19f*Sin(6*t+z)*t,
                    (.73f*z+.29f)*t+.26f*Sin(6*t+3*x)*t,
                    (.92f+.29f*phase)*t,.58f+.27f*rim),
                AspectBranch.Eclipse=>new Vector4(.49f*x*rim,
                    .17f*rim+.23f*z*t-(.38f+.49f*core)*fork,
                    (.77f+.18f*phase)*t-.58f*cut,.64f-.23f*t),
                AspectBranch.Daybreak=>new Vector4(.71f*x*t,
                    (.39f+.57f*core+.47f*spire)*t,
                    .51f*z*t+.38f*t,.69f+.16f*cut),
                _=>new Vector4(.36f*x*t,
                    (.24f*band-.14f)*t-.39f*cut,
                    (.83f+.73f*spire+.19f*phase)*t,.47f+.22f*cut)
            };
            return Vector4.Lerp(shard,path,change);
        }

        // Each tongue or plate can move independently of the switch.
        // Open on its own radial axis, so opposite locks part instead of
        // travelling as one solid tuft. Frozen locks articulate at the root.
        void PoseElementLock(int j,float time,float travel,float shine)
        {
            var art=tailArt;
            var joint=bones[flameJoints[j]];
            float layer=Sqrt((j+.5f)/flameJoints.Length);
            float a=j*2.39996f,x=Cos(a),z=Sin(a);
            if(Has(Branch.FrostTail))
            {
                // Lock the length of each shard. Only its hinge moves,
                // with a delayed response in the lighter outer ranks.
                Vector3 hinge=RimeHinge(art,time,x,z,layer);
                hinge*=art.Strength*(1-.37f*travel);
                joint.localRotation=Quaternion.Euler(hinge.x+5*travel+4*z*shine,hinge.y,hinge.z-4*x*shine);
                return;
            }
            float beat=time;
            float ripple=Sin(beat*2.21f-3*layer);
            float roll=Sin(beat*3.71f-a);
            float lick=Sin(beat*(6.36f+.11f*j)+a);
            float drift=Sin(beat*1.4f-z-2*layer);
            float pulse=Pow(Max(0,Cos(beat*3.16f-1.7f*layer)),8);
            float clutch=Pow(Max(0,Cos(beat*1.36f-a*.14f)),4);
            // Angle out from the center, bank sideways, draw upward.
            Vector3 move=art.Family switch {
                Aspect.Fire=>new Vector3(9*lick,5*roll,15*lick),
                Aspect.Frost=>new Vector3(2*ripple,1.7f*drift,1.1f*ripple),
                Aspect.Bloom=>new Vector3(12*drift,7*ripple,6*drift),
                Aspect.Storm=>new Vector3(9*roll,12*Sin(3.71f*beat-layer),7*lick),
                Aspect.Moon=>new Vector3(8*drift,9*ripple,6*roll),
                _=>new Vector3(7*ripple,2*roll,11*drift)
            };
            Vector3 path=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(-13*pulse,6*roll,18*pulse+6*lick),
                AspectBranch.Caldera=>new Vector3(3*pulse,1.4f*ripple,2*ripple),
                AspectBranch.Glacier=>new Vector3(.4f*drift,.93f*ripple,.4f*drift),
                AspectBranch.Snowfall=>new Vector3(6*ripple,8*drift,-6*ripple),
                AspectBranch.Orchard=>new Vector3(16*drift,4*roll,4*ripple),
                AspectBranch.Briar=>new Vector3(-7*clutch,4*roll,3*pulse),
                AspectBranch.Tempest=>new Vector3(11*roll,13*Cos(beat*3.71f-a),8*ripple),
                AspectBranch.Lightning=>new Vector3(11*pulse,12*pulse*lick,14*pulse),
                AspectBranch.Aurora=>new Vector3(9*drift,13*Sin(beat*2.33f-4*x),11*ripple),
                AspectBranch.Eclipse=>new Vector3(-19*clutch,11*drift,-9*clutch),
                AspectBranch.Daybreak=>new Vector3(11*ripple,3*drift,7*ripple),
                _=>new Vector3(4*roll,6*drift,-14*Sin(beat*2.73f-5*layer))
            };
            Vector3 v=Vector3.Lerp(move,path,art.At(.88f));
            float flick=Sin(time*(9.13f+j*.437f)+j*2.34f);
            Vector3 original=new Vector3(8.1f*flick,0,10*Sin(time*11.38f+j*4));
            Vector3 angle=Vector3.Lerp(original,new Vector3(z*v.x,v.y,-x*v.x+.29f*v.y),art.Strength);
            angle.x+=travel*17;
            joint.localRotation=Quaternion.Euler(angle);
            float stretch=Lerp(-.179f*flick,.01f*v.z,art.Strength)+shine*.218f;
            joint.localScale=new Vector3(1-.54f*stretch,1+stretch,1);
        }

        static Vector3 RimeHinge(TailArt art,float time,float x,float z,float layer)
        {
            float press=Sin(time*1.78f-1.86f*layer);
            float wave=Sin(time*2.01f-2.17f*x);
            float open=Sin(time*1.12f-layer);
            float release=Pow(Max(0,Cos(time*2.61f-1.39f*layer)),5);
            float bite=Pow(Max(0,Cos(time*1.07f-2*layer)),3);
            float roll=Sin(3.51f*time-z);
            Vector3 spread=new Vector3(z,0,-x);
            Vector3 tilt=art.Family switch {
                Aspect.Fire=>spread*(6*release)+new Vector3(-2*roll,3*wave,0),
                Aspect.Frost=>spread*(1.7f*press*layer),
                Aspect.Bloom=>spread*(7*open)+new Vector3(0,4*press,0),
                Aspect.Storm=>new Vector3(4*roll,6*wave,-3*x*wave),
                Aspect.Moon=>new Vector3(-5*open,3*press,2*x*open),
                _=>new Vector3(4*z*wave,0,-4*x*press)
            };
            Vector3 path=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(-7*release,2*roll,-6*x*release),
                AspectBranch.Caldera=>spread*(2*release-1.2f*open),
                AspectBranch.Glacier=>new Vector3(.63f*open,.3f*Sin(time),0),
                AspectBranch.Snowfall=>new Vector3(4*wave,4*open,2*z*press),
                AspectBranch.Orchard=>spread*(9*open*layer),
                AspectBranch.Briar=>new Vector3(-5*z*bite,2*roll,4*x*bite),
                AspectBranch.Tempest=>new Vector3(6*roll,7*Cos(3.51f*time-z),4*press),
                AspectBranch.Lightning=>new Vector3(-8*release,6*release*roll,5*x*release),
                AspectBranch.Aurora=>new Vector3(6*wave,5*press,4*Cos(time*2.01f-2.17f*x)),
                AspectBranch.Eclipse=>new Vector3(8*bite,-4*x*press,6*x*bite),
                AspectBranch.Daybreak=>spread*(5*press)+new Vector3(-3*open,0,0),
                _=>new Vector3(4*Sin(time*2.74f-5*layer),2*wave,2*press)
            };
            return Vector3.Lerp(tilt,path,art.At(.88f));
        }
    }
}
