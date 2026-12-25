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
                Aspect.Fire=>new Vector3(1.16f,.95f*p,
                    1.16f-.48f*notch+.87f*FoilStream(v,.42f,.32f)+.28f*FoilPoint(v,.79f,.23f)),
                Aspect.Frost=>new Vector3(.96f,.63f*Max(0,2*v-1),
                    1.3f+.57f*FoilPoint(v,.55f,.37f)-.36f*notch),
                Aspect.Bloom=>new Vector3(.89f,-.38f*Sin(PI*v),
                    1.11f+1.17f*cup-.41f*notch),
                Aspect.Storm=>new Vector3(1.32f,.52f*Sin(6*v)*v+.46f*p,
                    1.04f+.26f*Sin(11*v)+.44f*FoilBay(v,.29f,.22f)-.34f*notch),
                Aspect.Moon=>new Vector3(1.49f,1.44f*tip,
                    1.07f-.28f*v-.44f*notch),
                _=>new Vector3(1.07f,-.28f*p,
                    1.74f+.17f*Cos(6*PI*v)-.31f*notch-.41f*p)
            };
            if(art.Path==AspectBranch.None)return baseCut;
            var cut=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(1.23f,1.34f*p,
                    .86f+1.04f*FoilStream(v,.32f,.31f)+.88f*FoilStream(v,.71f,.32f)-.31f*notch),
                AspectBranch.Caldera=>new Vector3(.91f,.19f*p,
                    1.7f-.65f*FoilPoint(v,.41f,.16f)-.42f*FoilPoint(v,.74f,.11f)-.72f*notch),
                AspectBranch.Glacier=>new Vector3(1.21f,.69f*Max(0,1.81f*v-.81f),
                    .99f+.93f*FoilPoint(v,.28f,.26f)+.84f*FoilPoint(v,.78f,.25f)-.37f*notch),
                AspectBranch.Snowfall=>new Vector3(.96f,-.25f*Sin(PI*v),
                    1.46f+.57f*FoilBay(v,.36f,.53f)-.38f*notch),
                AspectBranch.Orchard=>new Vector3(1.04f,-.23f*Sin(PI*v),
                    1.12f+1.03f*FoilBay(v,.32f,.28f)+.91f*FoilBay(v,.79f,.2f)-.39f*notch-.21f*FoilPoint(v,.32f,.09f)),
                AspectBranch.Briar=>new Vector3(1.34f,.83f*p,
                    .95f+.87f*FoilStream(v,.21f,.19f)+.94f*FoilStream(v,.52f,.23f)+.86f*FoilStream(v,.85f,.17f)-.36f*notch),
                AspectBranch.Tempest=>new Vector3(1.33f,(.85f*Sin(5.4f*v)+.64f)*v,
                    1.31f+.35f*Cos(8*v)-.82f*notch),
                AspectBranch.Lightning=>new Vector3(1.13f,1.21f*tip-.37f*FoilPoint(v,.58f,.19f),
                    1.11f+.98f*FoilPoint(v,.36f,.17f)+.62f*FoilPoint(v,.74f,.13f)-.39f*notch),
                AspectBranch.Aurora=>new Vector3(1.38f,.81f*p+.42f*Sin(9*v)*v,
                    1.14f+.56f*FoilBay(v,.54f,.42f)-.51f*notch),
                AspectBranch.Eclipse=>new Vector3(1.43f,1.98f*tip,
                    .93f-.33f*notch+1.1f*FoilStream(v,.52f,.33f)-.41f*p),
                AspectBranch.Daybreak=>new Vector3(.89f,-.27f*p,
                    1.43f+.74f*(1-p)+.13f*Cos(10*v)-.38f*notch),
                _=>new Vector3(1.16f,.73f*tip,
                    .91f+.83f*FoilStream(v,.18f,.28f)+.61f*FoilStream(v,.6f,.31f)-.44f*notch)
            };
            return Vector3.Lerp(baseCut,cut,art.At(.89f));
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
                            float hem=cut.z+cut.y*Ease(waist/span,.64f,v);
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
