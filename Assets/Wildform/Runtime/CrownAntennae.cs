using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The open antenna searches around the brow. Fans keep a longer
        // straight run for the comb, a lure must drape from its high point
        // and a club needs an unbroken swing away from both wings.
        static Vector3 AntennaLine(CrownArt art,float t,bool fan,bool beacon,bool club)
        {
            Vector3 Arc(float elbow,float peak,float x,float y,float z,float rise=.83f)
                =>Curve(Vector3.zero,new Vector3(.094f,rise,.027f),new Vector3(elbow,peak,.57f*z),new Vector3(x,y,z),t);
            var stem=fan?art.Family switch {
                Aspect.Fire=>Arc(.23f,.84f,.74f,1.68f,.37f),
                Aspect.Frost=>Arc(.79f,1.03f,1.19f,1.42f,.52f),
                Aspect.Bloom=>Arc(.48f,1.47f,1.34f,.94f,.61f),
                Aspect.Storm=>Arc(.91f,.78f,1.54f,1.17f,.67f),
                Aspect.Moon=>Arc(.17f,1.84f,1.29f,.53f,.42f),
                _=>Arc(.51f,.97f,1.08f,1.11f,.41f)
            }:beacon?art.Family switch {
                Aspect.Fire=>Arc(.84f,1.96f,.78f,1.12f,1.38f,1.57f),
                Aspect.Frost=>Arc(.33f,2.18f,.91f,1.25f,1.09f,1.18f),
                Aspect.Bloom=>Arc(.48f,1.85f,1.24f,.71f,.96f,1.39f),
                Aspect.Storm=>Arc(1.03f,1.53f,1.06f,.98f,1.41f,1.22f),
                Aspect.Moon=>Arc(1.53f,2.06f,.69f,.79f,1.17f,1.43f),
                _=>Arc(.54f,1.54f,.84f,1.24f,1.11f,1.37f)
            }:club?art.Family switch {
                Aspect.Fire=>Arc(.47f,.91f,1.14f,1.31f,.56f),
                Aspect.Frost=>Arc(.34f,1.11f,.51f,1.48f,.92f),
                Aspect.Bloom=>Arc(1.07f,1.78f,.95f,1.13f,.73f),
                Aspect.Storm=>Arc(.77f,.59f,1.41f,.76f,1.06f),
                Aspect.Moon=>Arc(.48f,1.68f,1.43f,.76f,.82f),
                _=>Arc(.82f,.98f,1.31f,1.19f,.51f)
            }:art.Family switch {
                Aspect.Fire=>Arc(1.04f,.93f,.81f,1.45f,.57f),
                Aspect.Frost=>Arc(.41f,.91f,1.14f,1.21f,.47f),
                Aspect.Bloom=>Arc(1.31f,1.34f,.97f,.76f,.58f),
                Aspect.Storm=>Arc(.88f,.7f,1.54f,.89f,.71f),
                Aspect.Moon=>Arc(.22f,1.81f,1.48f,.58f,.68f),
                _=>Arc(.19f,1.08f,.59f,1.61f,.42f)
            };
            if(art.Path==AspectBranch.None)return stem;
            var branch=fan?art.Path switch {
                AspectBranch.Phoenix=>Arc(.53f,.52f,1.26f,1.91f,.21f),
                AspectBranch.Caldera=>Arc(.34f,1.03f,.63f,1.24f,.79f),
                AspectBranch.Glacier=>Arc(.12f,1.06f,.67f,1.97f,.48f),
                AspectBranch.Snowfall=>Arc(.76f,1.74f,1.59f,.64f,.72f),
                AspectBranch.Orchard=>Arc(1.35f,1.11f,.86f,1.46f,.42f),
                AspectBranch.Briar=>Arc(.13f,1.57f,1.41f,1.56f,.72f),
                AspectBranch.Tempest=>Arc(1.52f,.76f,1.26f,1.64f,.88f),
                AspectBranch.Lightning=>Arc(.31f,.99f,1.71f,1.24f,.61f),
                AspectBranch.Aurora=>Arc(.84f,1.73f,1.76f,.92f,.89f),
                AspectBranch.Eclipse=>Arc(1.94f,1.82f,.82f,.72f,1.16f,1.41f),
                AspectBranch.Daybreak=>Arc(.39f,.89f,.89f,1.32f,.36f),
                _=>Arc(.49f,1.18f,1.85f,.53f,.92f)
            }:beacon?art.Path switch {
                AspectBranch.Phoenix=>Arc(.18f,2.34f,.96f,1.59f,1.08f,1.11f),
                AspectBranch.Caldera=>Arc(1.16f,1.71f,.79f,.57f,1.29f,1.34f),
                AspectBranch.Glacier=>Arc(1.49f,2.26f,1.11f,1.32f,1.23f,1.03f),
                AspectBranch.Snowfall=>Arc(.85f,1.81f,1.38f,.59f,1.17f,1.7f),
                AspectBranch.Orchard=>Arc(1.09f,1.77f,1.24f,.98f,.67f,1.21f),
                AspectBranch.Briar=>Arc(.33f,2.29f,1.14f,.61f,1.39f,1.49f),
                AspectBranch.Tempest=>Arc(1.48f,1.45f,1.32f,.94f,1.37f,1.17f),
                AspectBranch.Lightning=>Arc(.31f,1.31f,1.12f,1.19f,1.61f,1.27f),
                AspectBranch.Aurora=>Arc(.79f,2.21f,1.51f,.69f,.99f,1.04f),
                AspectBranch.Eclipse=>Arc(2.02f,2.32f,.81f,.72f,1.24f,1.17f),
                AspectBranch.Daybreak=>Arc(.67f,1.43f,1.12f,1.53f,.74f,1.63f),
                _=>Arc(.42f,2.09f,.79f,.88f,1.72f,1.19f)
            }:club?art.Path switch {
                AspectBranch.Phoenix=>Arc(.91f,.61f,.63f,1.64f,.76f),
                AspectBranch.Caldera=>Arc(.49f,1.36f,1.24f,.72f,.73f),
                AspectBranch.Glacier=>Arc(.36f,.83f,1.08f,1.43f,.33f),
                AspectBranch.Snowfall=>Arc(.24f,1.44f,1.71f,.76f,.64f),
                AspectBranch.Orchard=>Arc(.39f,.89f,.69f,1.41f,.56f),
                AspectBranch.Briar=>Arc(1.23f,1.32f,1.42f,1.21f,.58f),
                AspectBranch.Tempest=>Arc(1.27f,.77f,1.27f,1.49f,.92f),
                AspectBranch.Lightning=>Arc(.47f,.61f,1.44f,1.09f,.79f),
                AspectBranch.Aurora=>Arc(.71f,1.84f,1.89f,.81f,1.19f),
                AspectBranch.Eclipse=>Arc(1.69f,1.93f,.91f,1.22f,.91f),
                AspectBranch.Daybreak=>Arc(.67f,1.24f,1.37f,1.01f,.72f),
                _=>Arc(.59f,1.43f,1.68f,.54f,.93f)
            }:art.Path switch {
                AspectBranch.Phoenix=>Arc(.23f,.99f,.54f,1.87f,.54f),
                AspectBranch.Caldera=>Arc(.31f,1.23f,1.19f,.83f,.61f),
                AspectBranch.Glacier=>Arc(.22f,.59f,.89f,1.68f,.78f),
                AspectBranch.Snowfall=>Arc(1.36f,1.41f,1.39f,.58f,.66f),
                AspectBranch.Orchard=>Arc(.37f,1.46f,1.16f,1.12f,.58f),
                AspectBranch.Briar=>Arc(1.26f,1.49f,.54f,1.46f,.29f),
                AspectBranch.Tempest=>Arc(.86f,1.12f,1.51f,1.47f,.63f),
                AspectBranch.Lightning=>Arc(.72f,.46f,1.61f,1.18f,.78f),
                AspectBranch.Aurora=>Arc(.54f,1.58f,1.78f,1.07f,.47f),
                AspectBranch.Eclipse=>Arc(1.83f,1.81f,.67f,.71f,.74f,1.31f),
                AspectBranch.Daybreak=>Arc(.84f,.97f,.93f,1.32f,.54f),
                _=>Arc(.77f,1.54f,1.65f,.43f,.86f)
            };
            return Vector3.Lerp(stem,branch,art.At(t));
        }

        void SensoryCrown(int s,int index,int joint,Vector3 start,float h,float clearance)
        {
            antennae??=new SensorPair(genes,Trait.Feelers);
            var art=antennae.art;
            float c=L(Branch.ClubFeelers),b=L(Branch.BeaconFeelers),f=L(Branch.FanFeelers);
            bool club=c>0,beacon=b>0,fan=f>0;
            float insect=L(Trait.Segmented);
            float age=Ease(.2f,1,L(Trait.Feelers));
            float size=h*(.84f+.16f*Max(age,Max(c,Max(b,f))));
            float rise=clearance*(.4f+.73f*b)*Min(1.42f,1/genes.Scale(Modifier.FeelerLength))*
                (.59f+.41f*genes.Scale(Modifier.EyeSize));
            Vector3 Natural(float t)
            {
                if(beacon)return Curve(Vector3.zero,new Vector3(-.06f,1.146f,.097f),
                    new Vector3(.223f,1.33f,.842f),new Vector3(.317f,.611f,.905f),t)*(1.043f+.386f*b);
                if(fan)return Curve(Vector3.zero,new Vector3(.093f,.817f,.21f),
                    new Vector3(.517f,.903f,.488f),t)*(1.103f+.276f*f);
                if(club)return Curve(Vector3.zero,new Vector3(.127f,.636f,.027f),
                    new Vector3(.21f,.77f,.44f),new Vector3(.483f,.949f,.592f),t)*(1.173f+.624f*c);
                return Curve(Vector3.zero,new Vector3(.023f,.73f+.513f*age,-.021f),
                    new Vector3(.294f+.513f*age,.865f-.317f*age,.331f+.184f*age),t);
            }
            Vector3 Stem(float t)
            {
                var line=AntennaLine(art,t,fan,beacon,club);
                float ripple=SensorRipple(art,t);
                line.x+=ripple;
                line.y+=.34f*ripple;
                // Both curves start on the same socket. Delaying the
                // transition further would put a knuckle in the fine shaft.
                var p=Vector3.Lerp(Natural(t),line,art.Grow(t));
                if(club)
                {
                    p.x+=.74f*insect*t*t;
                    p.z+=insect*t;
                    p.y*=1-.26f*insect;
                }
                // A high scape gives the combs and hanging lures room to
                // sweep over a compound lens on a short antenna.
                p.y+=rise*Ease(0,.41f,t);
                return start+size*new Vector3(s*p.x,p.y,-p.z);
            }
            var rig=SensorRig(antennae,s,joint,Stem);
            float thickness=(.046f+.015f*art.Strength)*(1+.32f*insect);
            float bands=art.Family==Aspect.Frost?23:art.Family==Aspect.Storm?37:16;
            Vector2 Waist(float t)
            {
                float pulse=.16f*Sin(t*bands)+.09f*Cos(41*t);
                return new Vector2(1,.91f)*thickness*(1-.56f*t+pulse*art.Grow(t));
            }
            int first=mesh.Count;
            mesh.Tube(Stem,Waist,t=>Mix(Colors.Ink,art.Paint(.31f+.53f*t),art.Grow(t)),
                t=>Chain(rig,t),Finish.Satin,55,12,Vector3.forward,.059f);
            DetailRange(first,Detail.Crown);

            // Combs grow bilaterally along the shaft. The other antennae
            // reserve most of the material for the last, mobile organ.
            int count=fan?6+2*genes[Branch.FanFeelers]:club?3:beacon?4:5;
            float fill=fan?1:art.Strength;
            for(int j=0;j<count;j++)
            {
                float u=j/(count-1f);
                float station=fan?.216f+.739f*u:club?.53f+.32f*u:.281f+.54f*u;
                float grow=art.Grow(station);
                var hinge=Stem(station);
                var tangent=(Stem(station+.009f)-Stem(station-.009f)).normalized;
                var rake=SensorBarb(art,u);
                var outwards=new Vector3(s*tangent.y,-s*tangent.x,0).normalized;
                if(!fan)outwards=Vector3.Lerp(outwards,new Vector3(s,.27f,0),.52f).normalized;
                float arch=Sin(PI*u);
                float opening=.44f+.56f*arch;
                float spread=fan?(.39f+.24f*f)*opening:club?.263f:beacon?.34f:.46f;
                float tall=art.Family switch {
                    Aspect.Fire=>.46f+u,Aspect.Frost=>1.12f-.44f*u,Aspect.Bloom=>.72f+.39f*arch,
                    Aspect.Storm=>.94f+.27f*Cos(u*4*PI),Aspect.Moon=>1.36f-.79f*u,_=>.72f+.86f*arch
                };
                float reach=size*spread*Lerp(.76f,tall,grow)*fill;
                float w=fan?.021f+.019f*grow:.024f+.036f*grow;
                for(int dir=1;dir>=(fan?-1:1);dir-=2)
                {
                    float span=dir<0?Min(reach*.74f,Abs(hinge.x)*.58f):reach;
                    Vector3 Comb(float v)
                    {
                        float scallop=Sin(v*PI);
                        float zig=SensorRipple(art,v);
                        var rib=outwards*dir*(rake.x*v+.26f*zig)+
                            tangent*(v*rake.y+.53f*scallop*rake.z)+Vector3.up*(.49f*v*v*rake.w+.49f*zig);
                        var ray=outwards*dir*v+tangent*(.46f*v*v);
                        return hinge+span*(Vector3.Lerp(ray,rib,grow)+Vector3.back*(.09f*scallop));
                    }
                    int startComb=mesh.Count;
                    mesh.Tube(Comb,v=>new Vector2(1,.57f)*w*fill*Lerp(1-v,SensorTaper(art,v),grow),
                        v=>Mix(Colors.Accent,art.Paint(.28f+.64f*v),grow),_=>Chain(rig,station),
                        Finish.Enamel,15,8,tangent);
                    DetailRange(startComb,Detail.Crown,u,0,station,1);
                }
            }
            if(fan)return;
            var tip=Stem(1);
            int bulb=lures[index]=Joint("Sensory cap "+index,tip,rig[^1]);
            var direction=beacon?Vector3.down:(tip-Stem(.943f)).normalized;
            var normal=Vector3.Cross(direction,Vector3.forward).normalized*s;
            float stemLength=beacon?.354f+.16f*b:club?.262f+.19f*c:.229f;
            float radius=beacon?.175f:club?.122f:.112f;
            if(club || beacon)
            {
                float breadth=art.Family==Aspect.Storm?1.31f:art.Family==Aspect.Moon?1.18f:1;
                radius*=Lerp(1,breadth,art.Strength);
            }
            float weight=art.Strength;
            int lobes=art.Family switch {
                Aspect.Fire=>3,Aspect.Frost=>2,Aspect.Bloom=>5,
                Aspect.Storm=>3,Aspect.Moon=>2,_=>4
            };
            int petals=art.Path switch {
                AspectBranch.Phoenix=>4,AspectBranch.Caldera=>5,AspectBranch.Snowfall=>3,
                AspectBranch.Orchard=>6,AspectBranch.Briar=>3,AspectBranch.Eclipse=>3,
                AspectBranch.Daybreak=>7,AspectBranch.Starfall=>3,_=>lobes
            };
            int leaves=1+RoundToInt(Lerp(lobes,petals,art.Power)*weight);
            for(int j=0;j<leaves;j++)
            {
                bool core=j==0;
                float phi=2*PI*(j-1)/Max(1,leaves-1);
                float layer=(j-1f)/Max(1,leaves-2);
                var ray=normal*Cos(phi)+Vector3.Cross(direction,normal)*Sin(phi);
                var rake=SensorBarb(art,Clamp01(layer));
                float length=stemLength*(1+weight*(club?.48f:beacon?.42f:.51f));
                float breadth=core?radius:radius*(beacon?.59f:.74f)*weight;
                Vector3 Cap(float v)
                {
                    float opening=Ease(.013f,.88f,v);
                    float shift=SensorRipple(art,v)*weight;
                    float lift=art.Family==Aspect.Fire?.31f:art.Family==Aspect.Moon?-.29f:.09f;
                    if(core)return tip+length*(direction*v+normal*shift+Vector3.up*(weight*lift*v*v*.57f));
                    var arc=ray*(rake.x*opening+.61f*rake.z*Sin(PI*v)+shift);
                    return tip+length*(direction*(v*(.81f+.31f*rake.y))+
                        arc*(weight*(beacon?.72f:club?.48f:.62f))+Vector3.up*(.47f*weight*rake.w*v*v));
                }
                Vector2 Petal(float v)
                {
                    float pulse=.5f-.5f*Cos(2*PI*v);
                    float bulbous=beacon?Sqrt(pulse):club?(.39f+.91f*v)*Pow(1-v*v,.38f):Sqrt(pulse);
                    float tipShape=SensorTaper(art,v)*(.41f+.67f*Sin(PI*v));
                    if(core && club)tipShape=Lerp(tipShape,bulbous,.39f);
                    float taper=core?Lerp(bulbous,tipShape,weight*.81f):tipShape;
                    return new Vector2(1,core?.93f:.49f)*breadth*taper;
                }
                int startLobe=mesh.Count;
                mesh.Tube(Cap,Petal,v=>Mix(Colors.Glow,art.Paint((core?.62f:.33f)+.54f*v),weight),
                    v=>new Skin(rig[^1],bulb,Ease(0,.14f,v)),Finish.Gold,25,12,normal);
                DetailRange(startLobe,Detail.Crown,Clamp01(layer),0,.72f,1);
            }
        }
    }
}
