using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The whale's swept leading edge is the backbone of each lobe.
        // X scales their span, Y rakes the whole section, Z is local chord.
        // v is the absolute distance to the midline in fractions of span.
        // Both halves must keep the same area through a downstroke.
        static Vector3 FlukeCut(TailArt art,float v)
        {
            float p=v*v;
            float tip=v*p;
            float notch=FoilPoint(v,0,.18f);
            float cup=FoilBay(v,.55f,.44f);
            var baseCut=art.Family switch {
                Aspect.Fire=>new Vector3(1.18f,1.07f*p,
                    1.16f-.48f*notch+.94f*FoilStream(v,.39f,.31f)+.47f*FoilPoint(v,.79f,.19f)),
                Aspect.Frost=>new Vector3(.99f,.46f*Max(0,2*v-1),
                    1.25f+.82f*FoilPoint(v,.52f,.4f)-.36f*notch),
                Aspect.Bloom=>new Vector3(.93f,-.45f*Sin(PI*v),
                    1.11f+1.17f*cup-.41f*notch),
                Aspect.Storm=>new Vector3(1.39f,.62f*Sin(7*v)*v+.42f*p,
                    1.04f+.26f*Sin(11*v)+.44f*FoilBay(v,.29f,.22f)-.34f*notch),
                Aspect.Moon=>new Vector3(1.49f,1.44f*tip,
                    1.07f-.28f*v-.44f*notch),
                _=>new Vector3(1.07f,-.28f*p,
                    1.74f+.17f*Cos(6*PI*v)-.31f*notch-.41f*p)
            };
            if(art.Path==AspectBranch.None)return baseCut;
            var cut=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(1.31f,1.84f*p,
                    .85f+1.29f*FoilStream(v,.3f,.29f)+1.12f*FoilStream(v,.69f,.255f)-.31f*notch),
                AspectBranch.Caldera=>new Vector3(.79f,.41f*p,
                    1.92f-.87f*FoilPoint(v,.41f,.16f)-.42f*FoilPoint(v,.74f,.11f)-.72f*notch),
                AspectBranch.Glacier=>new Vector3(1.21f,.69f*Max(0,1.81f*v-.81f),
                    .99f+.93f*FoilPoint(v,.28f,.26f)+.84f*FoilPoint(v,.78f,.25f)-.37f*notch),
                AspectBranch.Snowfall=>new Vector3(1.19f,-.07f*Sin(PI*v),
                    1.13f+.71f*FoilBay(v,.28f,.31f)+.63f*FoilBay(v,.811f,.233f)-.37f*notch),
                AspectBranch.Orchard=>new Vector3(1.04f,-.23f*Sin(PI*v),
                    1.12f+1.03f*FoilBay(v,.32f,.28f)+.91f*FoilBay(v,.79f,.2f)-.39f*notch-.21f*FoilPoint(v,.32f,.09f)),
                AspectBranch.Briar=>new Vector3(1.34f,.83f*p,
                    .95f+.87f*FoilStream(v,.21f,.19f)+.94f*FoilStream(v,.52f,.23f)+.86f*FoilStream(v,.85f,.17f)-.36f*notch),
                AspectBranch.Tempest=>new Vector3(1.23f,(1.27f*Sin(5.2f*v)+.89f)*v,
                    1.33f+.39f*Cos(8*v)-.95f*notch),
                AspectBranch.Lightning=>new Vector3(1.13f,1.21f*tip-.37f*FoilPoint(v,.58f,.19f),
                    1.11f+.98f*FoilPoint(v,.36f,.17f)+.62f*FoilPoint(v,.74f,.13f)-.39f*notch),
                AspectBranch.Aurora=>new Vector3(1.38f,.81f*p+.42f*Sin(9*v)*v,
                    1.14f+.56f*FoilBay(v,.54f,.42f)-.51f*notch),
                AspectBranch.Eclipse=>new Vector3(1.52f,2.34f*tip,
                    .93f-.33f*notch+1.26f*FoilStream(v,.456f,.33f)-.41f*p),
                AspectBranch.Daybreak=>new Vector3(.942f,-.196f*p,
                    1.43f+.86f*(1-p)+.22f*Cos(11*v)-.69f*notch),
                _=>new Vector3(1.34f,.57f*tip,
                    .85f+1.33f*FoilStream(v,.164f,.213f)+.56f*FoilStream(v,.67f,.264f)-.44f*notch)
            };
            return Vector3.Lerp(baseCut,cut,art.At(.89f));
        }

        // A whale drives a horizontal pair of wings. Let pressure travel out
        // from the stock and keep both tips in phase, even as the free edge
        // changes its timing. x = opening, y = heave, z = trailing flex.
        static Vector3 FlukeGesture(TailArt art,float t,float stroke,float travel,float v)
        {
            float Wave(float speed,float lag,float offset=0)
            {
                float phase=offset-v*lag;
                return Lerp(Sin(t*speed+phase),Sin(stroke+phase),.82f*travel);
            }
            float load=Wave(1.71f,1.52f);
            float curl=Wave(1.23f,3.71f);
            float rush=Wave(2.93f,2.63f);
            float press=Pow(.5f+.5f*Wave(2.34f,1.42f),5);
            float flick=Sin(4*t-6.61f*v);
            float tip=v*v;
            var from=art.Family switch {
                Aspect.Fire=>new Vector3(4*rush,7*rush+2*flick,3*Wave(2.93f,3.61f)),
                Aspect.Frost=>new Vector3(-load,3*Wave(1.25f,.5f),.6f*load),
                Aspect.Bloom=>new Vector3(7*load,4*curl,4*Wave(1.71f,1.52f,1.57f)),
                Aspect.Storm=>new Vector3(-4*flick,9*rush+1.3f*flick,4*curl),
                Aspect.Moon=>new Vector3(3*curl,7*Wave(1.08f,2.21f),-4*load),
                _=>new Vector3(6*press,4*load,-2*rush)
            };
            var to=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(7*press-1,11*press-4*load,6*flick*tip),
                AspectBranch.Caldera=>new Vector3(-2*load,3*load-2*press,1.7f*Wave(1.12f,.91f)),
                AspectBranch.Glacier=>new Vector3(.6f*load,1.8f*Wave(.99f,.29f),.7f*rush*tip),
                AspectBranch.Snowfall=>new Vector3(3*curl,4*Wave(1.14f,2.74f),4*curl+2*tip*flick),
                AspectBranch.Orchard=>new Vector3(8*Wave(1.42f,2.19f),6*curl,4*Wave(1.23f,4.3f,1.5f)),
                AspectBranch.Briar=>new Vector3(-4*press,5*load+4*press,4*press-1),
                AspectBranch.Tempest=>new Vector3(6*rush,11*Wave(2.51f,3.44f),7*Wave(2.51f,3.44f,1.26f)),
                AspectBranch.Lightning=>new Vector3(-7*press,2*rush+13*press,6*tip*flick*press),
                AspectBranch.Aurora=>new Vector3(4*curl,8*Wave(1.76f,4.37f),5*Wave(1.76f,5.11f)),
                AspectBranch.Eclipse=>new Vector3(-7*Wave(.97f,1.44f),-8*tip*curl,4*Wave(.97f,3.7f)),
                AspectBranch.Daybreak=>new Vector3(8*Wave(1.38f,.74f),3*load,2*Wave(1.38f,1.81f)),
                AspectBranch.Starfall=>new Vector3(-3*load,6*Wave(2.1f,2.73f)-5*tip*press,-5*rush),
                _=>from
            };
            return Vector3.Lerp(from,to,art.At(v))*art.Strength;
        }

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
            float coverage=power*(.46f+.54f*power);
            const float shoulder=.73f;
            var tip=designed?FlukeCut(art,1):Vector3.zero;
            if(designed)span*=Lerp(1,tip.x,coverage);
            tail[0]=hip;
            for(int i=1;i<tail.Length;i++)
                tail[i]=Joint("Tail "+i,seat+Vector3.forward*(length*(i-.7f)/tail.Length),tail[i-1]);

            // Match the height, position and tangent of every incoming point,
            // including the flatter underside of low, legless builds.
            if(designed)RigFoil(seat+Vector3.forward*stock);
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
                        // Spread the rays before cutting the edge. This gives
                        // even steep cuts like Briar a straight run of samples
                        // along the chord so they cannot fold back on themselves.
                        float flare=u*u*(3.612f-2.635f*u);
                        if(designed)flare=Lerp(flare,Ease(0,shoulder,u),3.75f*coverage);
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
                            var cut=FlukeCut(art,v);
                            // Use the outermost cut for the smooth leading
                            // sweep. Keep the individual scallops, teeth and
                            // notches on the thinner, flexible trailing side.
                            float sweep=Pow(InverseLerp(waist,span,Abs(x)),2.32f);
                            float lead=Min(u,shoulder)*.69f+(tip.y+tip.z-.715f)*sweep;
                            // Leave enough chord for the two faces to turn at a
                            // deep cleft, even halfway through an upgrade.
                            float hem=Max(lead+.112f,cut.z+cut.y*Ease(waist/span,.64f,v));
                            z=Lerp(z,scale*Lerp(lead,hem,InverseLerp(shoulder,1,u)),coverage);
                            if(u>.42f)skin=FoilWeight(across*Ease(.42f,.8f,u));
                            camber+=scale*u*(.095f+.905f*outer)*(.86f*foil.Fold+.335f*spar.Sweep);
                            thickness*=1+.38f*foil.Fold*u;
                            coat=Mix(coat,foil.Color,.7f+.3f*Ease(0,.32f,u));
                            if(art.Path==AspectBranch.Snowfall)
                                coat=Mix(coat,art.Ink,.38f*art.At(.89f)*(1-.81f*rim));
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
            if(art.Path==AspectBranch.Aurora)
                for(int j=0;j<12;j++)
                    PolarLine(tailStart+shaft*sides+j*sides/12,blade-1,sides,j*2.4f,.088f*scale);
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
