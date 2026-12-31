using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly int[] crownJoints=new int[2*Modifiers.MaxPairs+1];
        readonly int[] antennaJoints=new int[2];

        void Crown()
        {
            if (Has(Trait.CranialBlade)) BladeCrest();
            if (Has(Trait.PlumeCrest)) Crest();
            if (Has(Branch.HornBuds)) CrownBuds();
            else if (Has(Trait.Horn)) ForeheadHorn();

            for (int i = 0; i < 2; i++)
            {
                int s = 2*i-1;
                var pinna=genes.Equipped(Slot.Ears);
                if (pinna.HasValue) Ear(s,i,pinna.Value);
                if (Has(Trait.SweptHorns)) SweptHorn(s);
                if (Has(Trait.Feelers)) Feeler(s,i);
                if (Has(Trait.Tusks)) Tusk(s);
                if (Has(Trait.Antlers)) Antler(s);
            }
        }

        // As the brow flattens, let the skull set the distance between
        // sockets without flattening the shafts or the joints inside them.
        float FlatBrow => hasProfile?Ease(1.4f,2.1f,skullWidth/Max(.001f,skullHeight)):0;
        float SweptHornScale => hasProfile || Has(Trait.Sinuous)?Lerp(1,Min(skullWidth,skullHeight),.45f):1;

        void SweptHorn(int s)
        {
            int first=mesh.Count,firstJoint=pivots.Count;
            float strength=L(Trait.SweptHorns);
            float flat=FlatBrow;
            bool pinnae=HasSlot(Slot.Ears);
            var socket=Surface(-(pinnae?.479f:.319f)*nose,PI*.5f-s*(pinnae?.254f:.338f));
            var root=socket-new Vector3(s*.053f,.099f,0);
            float h=height*(.426f+1.189f*strength);
            float bend=Has(Trait.Spines)?.769f:HasSlot(Slot.Back)?.298f:.666f;
            float span=width*(.147f+.289f*strength)*(pinnae?.64f:1);
            float thickness=width*(.117f+.115f*strength)*(pinnae?.686f:1);
            float growthRings=(3+2*genes[Trait.SweptHorns])*PI;
            float age=Ease(.2f,1,strength);
            // The hook starts high above the ear socket. The horns bow
            // apart at the shoulder, then turn inward at their ivory tips.
            var shoulder=root+new Vector3(s*span*.42f,h*(.312f+.34f*age),.18f-.243f*age);
            var sweep=root+new Vector3(s*span*(.563f+1.363f*age),h*.483f,bend*h*(.556f+.254f*age));
            var point=root+new Vector3(s*span*(1-.246f*age),h*.933f,bend*h*(1+.18f*age));
            if(flat>0)
            {
                // Raise the curve out of a low forehead before turning
                // back. Keep the hook in front of the shoulder on a ray.
                var seat=socket+new Vector3(s*.018f,-1.47f*thickness,0);
                float reach=s*(pinnae?.68f:1)*(.64f+.36f*age);
                root=Vector3.Lerp(root,seat,flat);
                shoulder=Vector3.Lerp(shoulder,seat+h*new Vector3(.47f*reach,.56f,.03f),flat);
                sweep=Vector3.Lerp(sweep,seat+h*new Vector3(.85f*reach,1.19f,.14f),flat);
                point=Vector3.Lerp(point,seat+h*new Vector3((.47f-.315f*age)*reach,1.42f,.25f*bend),flat);
            }
            Vector3 Tip(float t)=>Curve(root,shoulder,sweep,point,t);
            if(genes.AspectBranchOf(Trait.SweptHorns)==AspectBranch.Lightning)
            {
                ConductorHorn(s,socket,Tip,thickness,h,age);
                return;
            }
            Color baseTint=Mix(Colors.Ink,Mouth,.463f);
            Color ridges=Mix(Bone,Gold,.245f);
            bool carved=genes.AspectRank(Trait.SweptHorns)>0;
            if(carved)
                CarveHorn(HornForm.Swept,Tip,thickness,h,s);
            else mesh.Tube(Tip,t=>Vector2.one*(thickness*Pow(1-t,.695f)*(1+(.044f+.132f*age)*Sin(t*growthRings)*Ease(.89f,.49f,t))),
                t=>Mix(baseTint,ridges,Ease(.07f,.934f,t)),_=>head,Finish.Enamel,49,28,Vector3.right,.043f,
                (t,a)=>Mix(Mix(baseTint,ridges,Ease(.04f,.912f,t)),Colors.Glow,
                    Ease(.783f,1,Sin(t*growthRings-.36f*Cos(a)))*(.235f+.287f*age)));
            if(!carved)
            for(int rib=0;rib<genes[Trait.SweptHorns]-2;rib++)
            {
                float at=.21f+rib*.113f;
                float reach=(.131f+.069f*age)*(1-rib*.213f);
                var pivot=Tip(at)+Vector3.right*(s*thickness*Pow(1-at,.72f)*.615f);
                mesh.Tube(t=>Curve(pivot,pivot+new Vector3(s*.723f,.122f,.259f)*reach,
                        pivot+new Vector3(s*.946f,.18f,1.079f)*reach,t),
                    t=>new Vector2(.473f,.313f)*thickness*Pow(1-t,.784f),
                    t=>Mix(baseTint,ridges,t),_=>head,Finish.Enamel,13,10);
            }
            if(!carved)
                mesh.Oval(socket,new Vector3(thickness*1.19f,.079f,thickness*1.144f),
                    Mix(Colors.Base,Colors.Ink,.24f),head,Finish.Satin,
                    Quaternion.Euler(-24,0,-s*19),23,13);
            SculptAttachment(Trait.SweptHorns,first,socket);
            if(flat>0)
            {
                float scale=SweptHornScale;
                if(flat<1)
                {
                    // Blend the original cranial fit into the rigid frame
                    // continuously as head width and height are edited.
                    var origin=Skull(socket);
                    ShapeRange(first,mesh.Count,p=>Vector3.Lerp(socket+(Skull(p)-origin)/scale,p,flat));
                }
                Mount(first,socket,Quaternion.identity,Vector3.one*scale,firstJoint);
            }
            RecordBud(Trait.SweptHorns,first,socket);
        }

        void Crest()
        {
            float strength=L(Trait.PlumeCrest);
            float h=height*(.485f+1.47f*strength);
            bool dorsal=genes.Equipped(Slot.Back).HasValue;
            int first=mesh.Count;
            // Keep a central plume and stagger the side pairs in rows behind
            // its fan. New rows tuck into the gaps left by earlier feathers.
            int count=1+2*genes[Modifier.CrestPairs];
            for(int j=0;j<count;j++)
            {
                int plume=mesh.Count;
                int pair=(j+1)/2;
                bool second=pair>=3;
                int row=pair<3?0:pair<5?1:2+(pair-5)/3;
                float lane=second?.25f+.5f*(pair-3):.5f*pair;
                if(row>=2)lane=.14f+.448f*((pair-5)%3)+.19f*(row%2);
                float d=(j%2==0?1:-1)*lane;
                float f=Abs(d);
                float length=h*(1-.324f*f)*(second?.881f:1)*(HasSlot(Slot.Ears)?.827f:1);
                length*=1-.113f*Max(0,row-1);
                var seat=Surface(-(.486f-.124f*f-.139f*row)*nose,PI*.5f-(HasSlot(Slot.Ears)?.194f:.36f)*d);
                int joint=crownJoints[j]=Joint("Crest "+j,seat,head);
                var start=seat-Vector3.up*.091f;
                var bend=seat+new Vector3(d*.039f,length*.711f,second?-.049f:-.161f);
                var curve=seat+new Vector3(d*.234f,length*1.034f,length*(second?.453f:.316f));
                float trail=(dorsal?.219f:Has(Trait.Upright)?.656f:.512f)+.165f*Max(0,row-1);
                var tip=seat+new Vector3(d*.462f,length*(1.21f-.218f*f),trail*length);
                Vector3 Feather(float t) => Curve(start,bend,curve,tip,t);
                float age=Ease(.2f,1,strength);
                float w=width*(.082f+.058f*strength)*(1-.28f*f)*(second?.699f:1)*(HasSlot(Slot.Ears)?.721f:1);
                Color fire=Mix(Hex(0xff612b),Colors.Accent,second?.759f:.361f);
                if(genes.AspectRank(Trait.PlumeCrest)>0)
                    PlumeVane(Feather,joint,j,d,length,w,dorsal,fire,age);
                else
                {
                    // Arching pennants with a cut vane and a contrasting eye.
                    float Width(float t)=>w*Pow(1-t,.644f-.236f*age)*(.622f+.646f*Sin(t*PI))*
                        (1+age*(1.164f*Rounded((t-.759f)/.217f)-.395f*Rounded((t-.389f)/.18f)
                            -.223f*Ease(.49f,1,Sin(57*t))*Ease(.17f,.67f,t)));
                    Color Pennant(float t,float a)
                    {
                        float d=Pow((t-.731f)/.136f,2)+Pow(Cos(a)/.763f,2);
                        var vane=Mix(Mix(fire,Gold,Ease(.163f,.823f,t)),Colors.Glow,
                            Max(Ease(.588f,.936f,t),.727f*Ease(.871f,1,Sin(a))));
                        vane=Mix(vane,Colors.Ink,age*Ease(1.64f,.974f,d));
                        return Mix(vane,Colors.Accent,age*Ease(.847f,.391f,d));
                    }
                    mesh.Tube(Feather,t=>new Vector2(Width(t),w*.497f*Pow(1-t,.63f)),
                        _=>fire,t=>new Skin(head,joint,Ease(.064f,.271f,t)),Finish.Feather,49,22,Vector3.right,0,Pennant);
                }
                Sprout(Trait.PlumeCrest,pair+1,plume,seat);
            }
            Bud(Trait.PlumeCrest,first,Surface(-.429f*nose,PI*.5f));
        }

        void Feeler(int s,int i)
        {
            float strength=L(Trait.Feelers);
            int first=mesh.Count;
            // A coiled mouth pushes compound lenses up over the brow.
            // Let the growing antennae emerge behind their rear rim.
            float clearance=Has(Trait.Coil) && Has(Trait.FacetEyes)
                ? L(Trait.FacetEyes)*Ease(0,2,genes.AspectRank(Trait.Feelers)):0;
            // A crown owns the poll. Bring the scapes forward along the
            // brow and part them around the base of a medial horn.
            float station=.566f-.197f*clearance;
            float arc=.232f-.063f*clearance;
            if(genes.AtSocket(Slot.Crown) is Trait crown)
            {
                bool medial=crown is Trait.Horn or Trait.CranialBlade;
                station=medial?.618f:.739f;
                arc=medial?.50f:.24f;
            }
            var seat=Surface(-station*nose,PI*.5f-s*arc);
            var start=seat-new Vector3(.029f*s,.043f,0);
            int joint=antennaJoints[i]=Joint("Antenna "+i,seat,head);
            float h=height*(.517f+.579f*strength);
            if(genes.AspectRank(Trait.Feelers)>0)SensoryCrown(s,i,joint,start,h,clearance);
            else if(Has(Branch.ClubFeelers)) ClubAntenna(s,i,joint,start,h,L(Branch.ClubFeelers));
            else if(Has(Branch.FanFeelers)) CombFeeler(s,joint,start,h,L(Branch.FanFeelers));
            else if(Has(Branch.BeaconFeelers)) BeaconFeeler(s,i,joint,start,h,L(Branch.BeaconFeelers));
            else
            {
                int stage=genes[Trait.Feelers];
                float age=Ease(.2f,1,strength);
                Vector3 end=seat+new Vector3(s*h*(.294f+.513f*age),h*(.865f-.317f*age),-h*(.331f+.184f*age));
                Vector3 bend=seat+new Vector3(.023f*s*h,h*(.73f+.513f*age),.021f);
                Vector3 Arc(float t)=>Curve(start,bend,end,t);
                mesh.Tube(Arc,t=>Vector2.one*(.043f-.019f*t+.005f*age*Sin(t*PI*19)),
                    t=>Mix(Colors.Base,Colors.Ink,t),t=>new Skin(head,joint,Ease(0,.266f,t)),Finish.Satin,21,12);
                float r=.069f+.048f*strength;
                var tangent=(end-bend).normalized;
                mesh.Oval(end,new Vector3(r,r,r*(1.092f+.704f*age)),Colors.Glow,joint,Finish.Gold,
                    Quaternion.LookRotation(tangent),19,15,Colors.Accent);
                for(int j=0;j<stage-1;j++)
                {
                    float f=.791f-.151f*j;
                    var p=Arc(f);
                    var normal=Vector3.Cross((Arc(f+.01f)-p).normalized,Vector3.forward)*(-s);
                    var bud=p+normal*(.081f+.14f*age-.018f*j)+tangent*.066f;
                    mesh.Tube(t=>Curve(p,p+normal*.104f,bud,t),t=>Vector2.one*(.024f-.014f*t),
                        t=>Mix(Colors.Ink,Colors.Accent,t),_=>joint,Finish.Satin,13,7);
                    mesh.Oval(bud,Vector3.one*r*(.434f-.06f*j),Colors.Glow,joint,Finish.Gold,default,11,8,Colors.Accent);
                }
            }
            Bud(Trait.Feelers,first,seat);
        }

        void Tusk(int s)
        {
            int first=mesh.Count;
            float strength=L(Trait.Tusks);
            bool spread=Has(Trait.Maw)||Has(Trait.Fangs)||Has(Trait.Snout)||Has(Trait.ArmCrown)||Has(Trait.Beak);
            bool guarded=HasLegs && !Has(Trait.Trunk);
            float side=guarded?(spread?.628f:.387f):spread?.646f:.386f;
            var seat=Cheek(s*side,guarded?(spread?-.439f:-.41f):-.476f);
            float len=nose*(.364f+.662f*strength)*(guarded?.836f:1);
            float thick=width*(.061f+.061f*strength)*(guarded?.754f:1);
            Vector3 a=seat+Vector3.forward*(guarded?.018f:.049f);
            if(Has(Trait.Trunk))
            {
                var root=Cheek(s*(side+.082f),-.193f,-.337f);
                mesh.Tube(t=>Curve(root,seat+new Vector3(0,.057f,-.006f),seat+new Vector3(s*.031f,-.078f,-.126f),t),
                    t=>Vector2.one*thick*Lerp(1.57f,.819f,Ease(.17f,1,t)),
                    t=>Mix(Colors.Base,Colors.Ink,.116f*t),_=>head,Finish.Satin,24,24);
            }
            Vector3 c=seat+new Vector3(s*.143f*len,(guarded?-.179f:-.379f)*len,-.573f*len);
            Vector3 d=seat+new Vector3(s*.124f*len,-.096f*len,-len);
            Vector3 p=seat+new Vector3(s*.112f*len,.214f*len,-len*1.051f);
            float curl=L(Branch.CurledTusks), blade=L(Branch.BladeTusks);
            float mature=blade+curl>0?0:Ease(.2f,1,strength);
            c+=new Vector3(.194f*s,guarded?0:-.076f,.022f)*(mature*len);
            d+=new Vector3(.378f*s,.061f,-.225f)*(mature*len);
            p+=new Vector3(.232f*s,.154f,-.056f)*(mature*len);
            if(curl>0)
            {
                // Curl forward, up, then back toward the cheeks. The last
                // section flares laterally to clear the trunk's grazing arc.
                c=seat+new Vector3(s*.132f,guarded?-.224f:-.314f,-1.16f)*len;
                d=seat+new Vector3(s*(.359f+.292f*curl),-.024f,-1.339f-.447f*curl)*len;
                p=seat+new Vector3(s*(.405f+.413f*curl),.372f+.602f*curl,-1.047f+.472f*curl)*len;
            }
            if(blade>0)
            {
                float reach=1.252f+.517f*blade;
                c=seat+new Vector3(s*.09f,-.093f,-.314f*reach)*len;
                d=seat+new Vector3(s*.184f,-.141f,-.738f*reach)*len;
                p=seat+new Vector3(s*.153f,.033f+.094f*blade,-reach)*len;
            }
            var ivory=Mix(Hex(0xfffaea),Bone,.159f);
            var rootTint=Mix(Hex(0xc7b99c),Colors.Ink,.129f);
            Color Tooth(float t)=>Mix(rootTint,ivory,Ease(.01f,.431f,t)*
                (1-.496f*mature*Ease(.419f,.22f,t)*Ease(.272f,.88f,Cos(t*44))));
            bool carved=genes.AspectRank(Trait.Tusks)>0;
            if(carved)
                CarveTusk(s,t=>Curve(a,c,d,p,t),len,thick,curl,blade,Tooth);
            else mesh.Tube(t=>Curve(a,c,d,p,t),
                t=>new Vector2(1-.47f*blade,1+.657f*blade*Ease(0,.38f,t))*thick*Pow(1-t,.628f)*
                    (1+.149f*mature*Sin(43*t)*Ease(.489f,.217f,t)),
                Tooth,_=>head,Finish.Enamel,43,24,Vector3.right,0,
                (t,angle)=>Mix(Tooth(t),Gold,blade*Ease(.789f,.997f,Abs(Sin(angle)))*.61f));
            if(mature>.5f && !carved)
            {
                var baseTooth=Curve(a,c,d,p,.126f);
                var reach=new Vector3(s*.267f,.083f,-.313f)*(mature*len);
                mesh.Tube(t=>Curve(baseTooth,baseTooth+reach*.87f-Vector3.up*.156f,baseTooth+reach,t),
                    t=>Vector2.one*thick*.637f*Pow(1-t,.649f),Tooth,_=>head,Finish.Enamel,22,12);
            }
            if(!carved && !Has(Trait.Trunk))mesh.Oval(seat,new Vector3(thick*1.19f,thick*1.17f,guarded?.043f:.096f),
                Mix(Colors.Base,Colors.Ink,.119f),head,Finish.Satin,
                Quaternion.Euler(-14,-s*16,0),18,12);
            Bud(Trait.Tusks,first,seat);
        }
    }
}
