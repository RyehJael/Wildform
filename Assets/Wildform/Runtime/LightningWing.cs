using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The long digit and the arm are enclosed in one continuous foil.
        // U follows the charge out to the tip. Opposite sides of the web
        // share a chord coordinate, so its veins meet at both edges.
        void LightningWing(int i,int side,float z,float angle,Vector3 seat,float scale,WingArt art)
        {
            const int rings=96, sides=56;
            int first=mesh.Count;
            float baseRank=L(Trait.BatWings), k=art.Power;
            float reach=3.46f+.72f*baseRank+.54f*wingDisplay+.47f*k;
            float width=2.1f+.59f*baseRank+.31f*k;
            float aft=Min(z+scale*1.78f,Max(z+.12f,rump+(HasLegs?-.21f:.15f)));
            var span=new Vector3(.743f*side,.669f,0);
            var normal=new Vector3(-.669f*side,.743f,0);
            for(int row=0;row<=rings;row++)
            {
                float u=row/(float)rings;
                float tip=Ease(.72f,1,u);
                float arc=Sin(PI*u);
                float curl=k*(.48f+.52f*baseRank);
                float along=u*reach-.64f*curl*Pow(u,15);
                float lift=(.21f-.64f*baseRank)*arc+(.35f+.96f*curl)*Pow(u,7);
                float lead=-.39f+.57f*Sin(PI*u*.86f)-(.38f+.78f*k)*tip;
                float chord=width*Pow(1-u,.72f);
                float bow=.27f*arc+.22f*tip*(1-Pow(u,12));
                float ribs=Pow(Abs(Cos((4+art.Step)*PI*u)),8)*(1-k)*arc;
                // A single web spans both hinges. Spread their influence
                // along the span to avoid a crease at each joint.
                float distance=u*reach;
                var bone=distance<.72f?new Skin(body,upperPanels[i],Ease(.08f,.72f,distance)):
                    distance<1.92f?new Skin(upperPanels[i],forePanels[i],Ease(.72f,1.92f,distance)):
                    new Skin(forePanels[i],wingTips[i],Ease(1.92f,3.48f,distance));
                for(int j=0;j<sides;j++)
                {
                    float a=j*(2*PI/sides);
                    float v=.5f-.5f*Cos(a);
                    float ridge=(.16f+.15f*baseRank)*(1-u)*(.94f-.59f*v);
                    float relief=Sin(a)*ridge+.18f*arc*Sin(PI*v)+.11f*ribs*v;
                    var offset=span*(along+.23f*arc*v)+normal*(lift+relief-bow*v)+
                        Vector3.forward*(lead+v*(chord+.38f*ribs));
                    var p=seat+scale*offset;
                    // Follow the fitted rib cage at the inner seam with
                    // enough overlap for a bent spine and a folded wrist.
                    if(u<.24f)
                    {
                        float station=Lerp(Max(.068f,z-.31f*scale),aft,v);
                        float roll=Lerp(.16f,angle,.54f+.36f*Sin(a));
                        var flank=Reshape(Surface(station,side>0?roll:PI-roll));
                        flank.x*=.78f;
                        p+=(1-Ease(0,.24f,u))*(flank-seat-scale*Vector3.forward*(-.39f+v*width));
                    }
                    var plum=Mix(Hex(0x211629),Hex(0x583251),.15f+.73f*v+.12f*Sin(13*u+4*v));
                    var dye=Mix(art.Paint(.14f+.32f*v+.15f*ribs),plum,k);
                    mesh.Point(p,dye,bone,Finish.Membrane,u,v,u);
                }
                if(row>0)mesh.Band(mesh.Count-2*sides,sides,side<0);
            }
            DetailRange(first,Detail.Patagium,2);
        }
    }
}
