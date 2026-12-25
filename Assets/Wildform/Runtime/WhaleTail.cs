using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Continue the torso meridians all the way through both flukes.
        // A longer tail extends the stock without stretching the terminal foil.
        void WhaleTail(Vector3 seat,int sides,float length,float rank,Aspect aspect,float power)
        {
            float scale=.561f+.439f*rank;
            float stock=length-.547f*scale;
            float chord=1.493f*scale;
            float span=1.943f*scale;
            float waist=(.126f+.043f*rank)*genes.Scale(Modifier.TailThickness);
            float depth=(.157f+.064f*rank)*genes.Scale(Modifier.TailThickness);
            bool designed=aspect!=Aspect.None;
            var art=tailArt;
            if(designed)
            {
                var arm=new Foil(art,1,1,4,Colors.Base);
                span*=1+.084f*power+.313f*arm.Sweep;
            }
            tail[0]=hip;
            for(int i=1;i<tail.Length;i++)
                tail[i]=Joint("Tail "+i,seat+Vector3.forward*(length*(i-.7f)/tail.Length),tail[i-1]);

            // Match the height, position and tangent of every incoming point,
            // including the flatter underside of low, legless builds.
            tailStart=mesh.Count;
            int shaft=TailRings;
            const int blade=52;
            TailRings+=blade;
            var from=new Vector3[sides];
            var tangent=new Vector3[sides];
            var direction=new Vector2[sides];
            var underside=new Color[sides];
            for(int j=0;j<sides;j++)
            {
                float angle=Tau*j/sides;
                direction[j]=new Vector2(Cos(angle),Sin(angle));
                var p=from[j]=mesh.Position(tailStart-sides+j);
                var run=(p-Surface(seat.z-.008f,angle))*(stock/.024f);
                run.z=0;
                // Limit the lever on very long stocks so the joining curve
                // cannot overshoot the center of a narrow pelvis.
                tangent[j]=p+Vector3.ClampMagnitude(run,.427f*(p-seat).magnitude)+Vector3.forward*(stock/3);
                underside[j]=BodyCoat(seat.z,angle,CoatAt(seat.z,angle));
            }
            for(int ring=1;ring<=TailRings;ring++)
            {
                float t=Min(1,ring/(float)shaft);
                float u=Max(0,(ring-shaft)/(float)blade);
                float along=Lerp(stock*t,length,Ease(0,.413f,u))/length;
                Skin skin=Chain(tail,Ease(0,.29f,along)*along);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    var d=direction[j];
                    // Bias the rim samples toward the notch. The tall narrow
                    // keel of the peduncle blends into the root of the foil.
                    float lane=d.x*(.713f+.287f*d.x*d.x);
                    Vector3 p;
                    var coat=Mix(Colors.Base,Colors.Belly,.512f*Ease(-.18f,-.93f,d.y));
                    float across=d.x, station=along;
                    if(ring<=shaft)
                    {
                        var root=seat+new Vector3(waist*lane,depth*d.y,stock);
                        var control=root+new Vector3(0,.142f*d.y*Min(stock,3.81f),-stock)/3;
                        p=Curve(from[j],tangent[j],control,root,t);
                        float keel=.035f*Sin(PI*t)*t*Pow(Abs(d.y),8);
                        p.y+=d.y*keel;
                        coat=Mix(underside[j],coat,Ease(0,.718f,t));
                        if(designed)
                        {
                            // Ease into the dorsal keel without changing
                            // the contact angle at either end of the stock.
                            var ridge=new Foil(art,Abs(lane),.37f*t,3,coat);
                            float grip=Ease(.037f,.47f,t);
                            float flex=grip*(1-Ease(.72f,1,t));
                            float lift=flex*(.282f*ridge.Fold+.161f*ridge.Sweep);
                            p.x+=d.x*waist*lift;
                            p.y+=d.y*depth*(lift+flex*.184f*power*d.y*d.y);
                            coat=Mix(coat,ridge.Color,grip*(.65f+.35f*t));
                            station=t;
                        }
                    }
                    else
                    {
                        // Viewed from above the leading edge sweeps aft, then
                        // turns slightly inward at each tip. A shallow concave
                        // trailing edge is interrupted by the medial V.
                        float flare=u*u*(3.612f-2.635f*u);
                        float x=lane*LerpUnclamped(waist,span,flare);
                        float v=Abs(x)/span;
                        float notch=.174f*Pow(Clamp01(1-v/.105f),1.428f);
                        float scallop=.179f*(1-v*v*v)+.104f*Sin(PI*v);
                        float trim=notch+scallop;
                        float z=chord*u-trim*scale*u*u;
                        // Thicker leading edge and smooth undersurface. Cup
                        // the lobes and let the outer tips flex down a little.
                        float thickness=depth*(1-.372f*u)*Pow(1-u,.612f);
                        thickness*=.662f+.338f*Rounded(v/.186f);
                        float bow=.148f*Sin(PI*v)*Ease(0,.47f,u)-.115f*v*v*v;
                        float camber=scale*(bow+.073f*u*u);
                        float rim=Max(Ease(.219f,.036f,Abs(d.y)),Ease(.924f,1,u));
                        coat=Mix(coat,Colors.Ink,(.194f+.203f*v)*rim);
                        coat=Mix(coat,Colors.Accent,.192f*Ease(.109f,.756f,v)*(1-rim));
                        if(designed)
                        {
                            // Both faces meet at the same notch and rim.
                            // Measuring the cut at fixed x keeps every chord
                            // ordered as the two halves fan out from the stock.
                            across=x/span;
                            station=u;
                            // Mirror the relief so both arms still have
                            // matching area and pitch during a downstroke.
                            var spar=new Foil(art,v,1,4,coat);
                            var foil=new Foil(art,v,u,4,coat);
                            float outer=Ease(.009f,.27f,v);
                            z+=scale*u*u*(.166f+.834f*outer)*(.91f*spar.Reach+.458f*spar.Sweep);
                            camber+=scale*u*(.095f+.905f*outer)*(.86f*foil.Fold+.335f*spar.Sweep);
                            thickness*=1+.38f*foil.Fold*u;
                            coat=Mix(coat,foil.Color,.7f+.3f*Ease(0,.32f,u));
                        }
                        p=seat+new Vector3(x,camber+Max(.0005f,thickness)*d.y,stock+z);
                    }
                    mesh.Point(p,coat,skin,Finish.Coat,across,d.y,station);
                }
                mesh.Band(start-sides,sides);
                // The first five rings blend ownership with the body.
                if(designed)
                    DetailRange(start,ring<=shaft?Detail.TailDock:Detail.TailFoil,.5f,.056f*scale*power*u);
            }
            // Pair the dorsal and ventral vertices into a fine trailing edge.
            int end=mesh.Count-sides;
            for(int j=0;j<sides/2;j++)
            {
                int upper=end+j, lower=end+sides-j;
                if(j+1<sides/2)mesh.Tri(upper,upper+1,lower-1);
                if(j>0)mesh.Tri(upper,lower-1,lower);
            }
        }
    }
}
