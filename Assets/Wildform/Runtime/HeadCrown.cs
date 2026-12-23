using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly int[] crownJoints=new int[2*Modifiers.MaxPairs+1];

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

        void SweptHorn(int s)
        {
            int first=mesh.Count;
            float strength=L(Trait.SweptHorns);
            bool pinnae=HasSlot(Slot.Ears);
            var socket=Surface(-(pinnae?.479f:.319f)*nose,PI*.5f-s*(pinnae?.254f:.338f));
            var root=socket-new Vector3(s*.053f,.099f,0);
            float h=height*(.426f+1.189f*strength);
            float bend=Has(Trait.Spines)?.769f:HasSlot(Slot.Back)?.298f:.666f;
            float span=width*(.147f+.289f*strength)*(pinnae?.64f:1);
            float thickness=width*(.117f+.115f*strength)*(pinnae?.686f:1);
            float growthRings=(3+2*genes[Trait.SweptHorns])*PI;
            Vector3 Tip(float t)=>Curve(root,
                root+new Vector3(s*span*.42f,h*.312f,.18f),
                root+new Vector3(s*span*.563f,h*.483f,bend*h*.556f),
                root+new Vector3(s*span,h*.933f,bend*h),t);
            Color baseTint=Mix(Colors.Ink,Mouth,.463f);
            Color ridges=Mix(Bone,Gold,.245f);
            if(genes.AspectRank(Trait.SweptHorns)>0)
                AspectQuill(Trait.SweptHorns,Tip,_=>head,Vector3.right,thickness,thickness,s);
            else mesh.Tube(Tip,t=>Vector2.one*(thickness*Pow(1-t,.695f)*(1+.044f*Sin(t*growthRings))),
                t=>Mix(baseTint,ridges,Ease(.07f,.934f,t)),_=>head,Finish.Enamel,49,28,Vector3.right,.043f,
                (t,a)=>Mix(Mix(baseTint,ridges,Ease(.04f,.912f,t)),Colors.Glow,
                    Ease(.853f,1,Sin(t*growthRings-.36f*Cos(a)))*.235f));
            mesh.Oval(socket,new Vector3(thickness*1.19f,.079f,thickness*1.144f),
                Mix(Colors.Base,Colors.Ink,.24f),head,Finish.Satin,
                Quaternion.Euler(-24,0,-s*19),23,13);
            Bud(Trait.SweptHorns,first,socket);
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
                float w=width*(.082f+.058f*strength)*(1-.28f*f)*(second?.699f:1)*(HasSlot(Slot.Ears)?.721f:1);
                Color fire=Mix(Hex(0xff612b),Colors.Accent,second?.759f:.361f);
                if(genes.AspectRank(Trait.PlumeCrest)>0)
                    AspectQuill(Trait.PlumeCrest,Feather,t=>new Skin(head,joint,Ease(.064f,.271f,t)),
                        Vector3.right,w*1.28f,w*.63f,d);
                else mesh.Tube(Feather,t=>new Vector2(w,w*.496f)*Pow(1-t,.644f)*(.622f+.646f*Sin(t*PI)),
                    _=>fire,t=>new Skin(head,joint,Ease(.064f,.271f,t)),Finish.Feather,32,16,Vector3.right,0,
                    (t,a)=>Mix(Mix(fire,Gold,Ease(.163f,.823f,t)),Colors.Glow,
                        Max(Ease(.588f,.936f,t),.727f*Ease(.871f,1,Sin(a)))));
                Sprout(Trait.PlumeCrest,pair+1,plume,seat);
            }
            Bud(Trait.PlumeCrest,first,Surface(-.429f*nose,PI*.5f));
        }

        void Feeler(int s,int i)
        {
            float strength=L(Trait.Feelers);
            int first=mesh.Count;
            var seat=Surface(-.566f*nose,PI*.5f-s*.232f);
            var start=seat-new Vector3(.029f*s,.043f,0);
            int joint=crownJoints[i]=Joint("Antenna "+i,seat,head);
            float h=height*(.517f+.579f*strength);
            if(genes.AspectRank(Trait.Feelers)>0)AspectFeeler(s,joint,start,h);
            else if(Has(Branch.ClubFeelers)) ClubAntenna(s,i,joint,start,h,L(Branch.ClubFeelers));
            else if(Has(Branch.FanFeelers)) CombFeeler(s,joint,start,h,L(Branch.FanFeelers));
            else if(Has(Branch.BeaconFeelers)) BeaconFeeler(s,i,joint,start,h,L(Branch.BeaconFeelers));
            else
            {
                Vector3 end=seat+new Vector3(.294f*s*h,h*.865f,-h*.331f);
                Vector3 bend=seat+new Vector3(.023f*s*h,h*.73f,.021f);
                mesh.Tube(t=>Curve(start,bend,end,t),t=>Vector2.one*(.043f-.019f*t),
                    t=>Mix(Colors.Base,Colors.Ink,t),t=>new Skin(head,joint,Ease(0,.266f,t)),Finish.Satin,21,12);
                float r=.069f+.048f*strength;
                mesh.Oval(end,new Vector3(r,r*1.23f,r),Colors.Glow,joint,Finish.Gold,default,19,15,Colors.Accent);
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
            Color Tooth(float t)=>Mix(rootTint,ivory,Ease(.01f,.431f,t));
            if(genes.AspectRank(Trait.Tusks)>0)
                AspectQuill(Trait.Tusks,t=>Curve(a,c,d,p,t),_=>head,Vector3.right,thick*1.27f,thick*(1+blade),s);
            else mesh.Tube(t=>Curve(a,c,d,p,t),
                t=>new Vector2(1-.47f*blade,1+.657f*blade*Ease(0,.38f,t))*thick*Pow(1-t,.628f),
                Tooth,_=>head,Finish.Enamel,43,24,Vector3.right,0,
                (t,angle)=>Mix(Tooth(t),Gold,blade*Ease(.789f,.997f,Abs(Sin(angle)))*.61f));
            if(!Has(Trait.Trunk))mesh.Oval(seat,new Vector3(thick*1.19f,thick*1.17f,guarded?.043f:.096f),
                Mix(Colors.Base,Colors.Ink,.119f),head,Finish.Satin,
                Quaternion.Euler(-14,-s*16,0),18,12);
            Bud(Trait.Tusks,first,seat);
        }
    }
}
