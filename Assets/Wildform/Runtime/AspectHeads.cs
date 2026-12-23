using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Follow the fitted brow, cheek and poll. The nasal bridge and
        // orbit stay uncovered, including on long-jawed specializations.
        void HeadAspect(Trait part)
        {
            int first=mesh.Count;
            var a=genes.AspectOf(part);
            float k=Power(part);
            if(baleen>0)
            {
                BaleenAspect(a,k);
                Bud(part,first,Rostrum(1,.345f,0));
                return;
            }
            float size=.55f+.45f*headRank;
            bool earsHere=HasSlot(Slot.Ears);
            bool crest=HasSlot(Slot.Crown);
            bool jaw=Has(Trait.Trunk)||Has(Trait.Tusks)||Has(Trait.ArmCrown);
            for(int s=-1;s<=1;s+=2)
            {
                void Sweep(float station,float theta,float back,float outward,float up,float w,bool focal)
                {
                    float z=-nose*station;
                    var p=Skull(Surface(z,PI*.5f-s*theta));
                    var axis=Skull(new Vector3(0,AxisY(z),z));
                    var n=(p-axis).normalized;
                    var direction=new Vector3(s*outward,up,back);
                    float room=theta>1.63f?jaw?.57f:1:theta>.69f?earsHere?.57f:1:crest?.538f:1;
                    direction*=size*room;
                    if(p.y+direction.y<.249f)direction.y=.249f-p.y;
                    var cross=new Vector3(s*Cos(theta),-Sin(theta),0);
                    PlumeEdge(a,k,p,n,direction,cross,w*size*Sqrt(room),head,theta*7+s,focal);
                }
                switch(part)
                {
                    case Trait.WedgeHead:
                        // Split the existing swept cheek tufts under each ear.
                        for(int j=0;j<3;j++)Sweep(.619f-.024f*j,1.609f+.203f*j,.52f-.082f*j,
                            .47f-.067f*j,.12f-.14f*j,.171f-.016f*j,j==0);
                        break;
                    case Trait.RidgedHead:
                        // Replace the three bony lateral keels.
                        for(int j=0;j<3;j++)Sweep(.615f-.124f*j,1.013f+.23f*j,
                            .481f+.084f*j,.45f+.102f*j,.39f-.15f*j,.181f,j==1);
                        break;
                    case Trait.DomedHead:
                        // A paired whorl blooms above the wide round brow.
                        for(int j=0;j<(k<.59f?1:3);j++)
                            Sweep(.668f-.085f*j,.128f+.139f*j,.339f+.051f*j,.129f+.152f*j,
                                .537f-.125f*j,.18f,j==0);
                        break;
                    case Trait.FineHead:
                        Sweep(.639f,.49f,.652f,.149f,.318f,.132f,true);
                        Sweep(.555f,.768f,.43f,.213f,.19f,.119f,false);
                        break;
                    case Trait.DiamondHead:
                        // Flare the wider rear corners like a viper's horns.
                        Sweep(.523f,.929f,.421f,.537f,.363f,.213f,true);
                        Sweep(.444f,1.29f,.483f,.375f,.106f,.159f,false);
                        break;
                    case Trait.BroadHead:
                        Sweep(.683f,.536f,.625f,.232f,.177f,.211f,true);
                        for(int j=0;j<2;j++)Sweep(.533f-.15f*j,1.48f+.12f*j,.381f,.323f,.041f,.187f,false);
                        break;
                    case Trait.EquineHead:
                        // A swept forelock between the pinnae.
                        Sweep(.55f,.138f,-.537f,.071f,.353f,.135f,true);
                        Sweep(.497f,.344f,-.284f,.134f,.247f,.118f,false);
                        break;
                    case Trait.ReefHead:
                        // An arched gill slit behind the eye opens into a fan.
                        // Both the leading rim and the rays turn with the cheek.
                        float Station(float t)=>.412f-.109f*Sin(PI*t);
                        float Theta(float t)=>1.26f+.794f*t;
                        Vector3 Rim(float t)=>Skull(Surface(-nose*Station(t),PI*.5f-s*Theta(t)));
                        Thread(Rim,_=>head,(.017f+.024f*k)*size,Deep(a),Light(a),Detail.Inlay,25,.64f);
                        int rays=genes.AspectRank(part);
                        for(int i=0;i<rays;i++)
                        {
                            float lane=(i-(rays-1)*.5f)*.43f;
                            float u=.5f+.5f*lane;
                            float flare=1-.37f*Abs(lane);
                            Sweep(Station(u),Theta(u),.459f*flare,.384f*flare,
                                .058f-.287f*lane,.132f*flare,i==rays/2);
                        }
                        break;
                }
            }
            Bud(part,first,Skull(Surface(-.536f*nose,PI*.5f)));
        }
    }
}
