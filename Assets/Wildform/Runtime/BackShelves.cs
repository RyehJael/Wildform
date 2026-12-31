using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Use the same socket, section order and skin as the original plate.
        // Its shoulder spreads outward into the gills, folds over along the
        // scalloped margin and closes again at the crown of the cap.
        void FungalBracket(SurfaceArt art,Vector3 seat,Skin skin,int side,int row,float u,
            float heightPlate,float width,float step,float age)
        {
            float flower=art.Path==AspectBranch.Orchard?art.Power:0;
            float thorn=art.Path==AspectBranch.Briar?art.Power:0;
            float phase=5.4f*u+.59f*side;
            float weight=Sin(2.39996f*row);
            float reach=HasSlot(Slot.Sides)?.68f:1;
            float spread=width*reach*(1.19f+.18f*age+.12f*weight);
            float length=Min(width*1.21f,step*(.86f+.11f*age));
            float lift=heightPlate*(.67f+.19f*weight+.22f*thorn+.11f*flower);
            float lean=spread*(.77f-.18f*flower-.33f*thorn);
            float sweep=(.073f+.142f*age)*(1-.34f*flower+.28f*thorn);
            var hub=seat+new Vector3(side*lean,lift,sweep);
            float size=Min(heightPlate,width*1.45f);
            float neck=Min(.34f*width,.53f*step);
            int first=mesh.Count;
            const int rings=36;
            int gills=DetailSpan>6?12:18;
            int sides=4*gills;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float bow=Sin(PI*t);
                float roll=Pow(1-t*t,.684f);
                var native=seat+new Vector3(side*.146f*age*t,heightPlate*t-.055f,(.073f+.142f*age)*t*t);
                float stem=Min(1,3*t);
                float open=Clamp01(3*t-1);
                float top=Clamp01(3*t-2);
                float r=Sin(PI*.5f*(open+top));
                if(i==rings)r=0;
                float edge=Ease(.86f,1,r);
                float flow=art.Grow(t);
                float unfold=Ease(.04f,.97f,flow);
                float rise=heightPlate*(.018f+.042f*age);
                var origin=Vector3.Lerp(seat-Vector3.up*.073f,hub,stem);
                // The foot retains a plate's broad footprint. The narrow waist
                // bends out of the spine, then fans into the underside of the cap.
                origin.x-=side*.24f*width*Sin(PI*stem);
                origin.z-=.26f*sweep*Sin(PI*stem);
                float foot=Pow(1-stem,3);
                float radius=neck*(1+1.37f*foot+.46f*Pow(stem,4))*(1-open);
                float upper=Ease(.60f,.75f,t);
                float blade=art.At(r);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=Tau*j/sides;
                    float x=Cos(a),z=-Sin(a);
                    var plate=native+roll*new Vector3(width*(1-.573f*age)*x,0,
                        step*(.459f+.331f*age*bow)*z);
                    float vein=.5f+.5f*Cos(gills*a+.52f*r);
                    float ripple=Sin(5*a+phase+1.32f*r);
                    float petal=.5f+.5f*Cos(6*a+phase);
                    float spike=Pow(.5f+.5f*Cos(6*a+phase+1.31f*r),5);
                    float flare=1+.083f*ripple+.054f*Sin(3*a+row);
                    float curve=r*(.15f+.092f*ripple+.31f*side*x+.08f*z*weight);
                    float turn=a+.12f*r;
                    if(art.Path==AspectBranch.Orchard)
                    {
                        // The gills become the ribs of six petals. Broad clefts
                        // expose the gold throat between the upturned lobes.
                        flare=Lerp(flare,.72f+.44f*petal,blade*r);
                        curve=Lerp(curve,r*r*(.36f+.61f*petal)-.08f*r,blade);
                        turn+=.28f*r*flower;
                    }
                    else if(art.Path==AspectBranch.Briar)
                    {
                        // Gather each group of gills into a horn that leans
                        // back toward the stalk. Both faces meet at its edge.
                        flare=Lerp(flare,.71f+.59f*spike,blade*r);
                        curve=Lerp(curve,r*r*(-.14f+.87f*spike),blade);
                        turn-=.37f*r*thorn;
                    }
                    float rim=(1-top)*open;
                    float baseRise=rise*stem+size*(.29f*Sin(.5f*PI*top)-.12f*(1-open)*stem);
                    float grooves=.075f*size*(1-upper)*rim*(1-vein);
                    float ridge=.5f+.5f*Cos(7*a+phase+stem);
                    float stalkWidth=radius*(.92f+.19f*ridge);
                    var cap=origin+new Vector3((stalkWidth+spread*r*flare)*Cos(turn),
                        baseRise+size*curve-grooves,-((.89f-.31f*foot)*stalkWidth+length*r*flare)*Sin(turn));
                    float band=.5f+.5f*Cos(22*r+.9f*ripple+phase);
                    Color gill=Mix(Hex(0x71441e),Hex(0xffdf95),.19f+.76f*vein);
                    Color stalk=Mix(art.Ink,art.Body,.13f+.37f*stem+.42f*ridge);
                    Color under=Mix(stalk,gill,open*(1-.52f*thorn));
                    Color mantle=art.Paint(.23f+.18f*band+.28f*r+.11f*vein+.23f*spike*thorn);
                    mantle=Mix(mantle,Hex(0xffcc58),flower*Ease(.39f,.14f,r));
                    Color rimTint=Mix(Hex(0xffedaa),art.Light,.56f*flower+.56f*thorn);
                    Color pigment=Mix(Mix(under,mantle,upper),rimTint,edge*(.87f-.55f*thorn));
                    Color natural=Mix(Mix(Colors.Ink,Colors.Accent,t),Gold,.771f*Ease(.856f,.964f,t));
                    mesh.Point(Vector3.Lerp(plate,cap,unfold),Mix(natural,pigment,flow),skin,
                        Finish.Petal,x,z,t);
                }
                if(i>0)mesh.Band(start-sides,sides);
            }
            DetailRange(first,Detail.Back,phase,size*(.115f+.036f*flower-.055f*thorn));
        }
    }
}
