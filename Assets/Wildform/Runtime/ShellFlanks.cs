using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Each closed section crosses the spine, wraps a flank and finishes
        // in a free tip. The underside folds back into the torso. Adjacent
        // sections overlap so there is no need for a continuous backing mesh.
        void ShellFlanks(ShellForm f,Func<float,float> arc)
        {
            float k=f.K,spike=f.Thorn,plate=f.Plate;
            float wind=f.Path==AspectBranch.Tempest?f.P:0;
            float ice=f.Path==AspectBranch.Glacier?f.P:0;
            float snow=f.Path==AspectBranch.Snowfall?f.P:0;
            float rock=f.Path==AspectBranch.Caldera?f.P:0;
            float spark=f.Path==AspectBranch.Lightning?f.P:0;
            float aurora=f.Path==AspectBranch.Aurora?f.P:0;
            float recess=Max(rock,Max(aurora,wind));
            float unit=Min(f.H,Min(f.W*1.34f,f.D*1.52f));
            float relief=unit*(.58f+.42f*k)*(f.Crowded?.58f:1);
            int count=f.Family switch {
                Aspect.Fire=>6,Aspect.Frost=>5,Aspect.Bloom=>5,
                Aspect.Storm=>4,Aspect.Moon=>4,_=>6
            };
            count+=RoundToInt(2*plate+spike);
            const int rings=28,sides=24;
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<count;i++)
            {
                float station=(i+.5f)/count;
                float phase=i*2.4f+.38f*s;
                float variation=Sin(phase);
                float full=Sin(PI*station);
                float age=k*(.65f+.35f*full);
                float reach=.939f+.06f*variation;
                float sway=.018f,glow=.11f;
                int first=mesh.Count;
                for(int ring=0;ring<=rings;ring++)
                {
                    float t=ring/(float)rings;
                    float bell=Max(0,Sin(PI*t));
                    float tip=Ease(.64f,1,t);
                    float open=Ease(0,.18f,t);
                    float wave=Sin(11*t+phase);
                    float bend=1.9f*station-.95f;
                    // Span and sweep are measured in rows along the spine.
                    float span,sweep,flare,curl;
                    switch(f.Family)
                    {
                        case Aspect.Bloom:
                            // A sheath of overlapping, arching leaves. The
                            // front and back leaves fan away from the heart.
                            span=Pow(bell,.51f+.29f*spike-.2f*plate)*(1.17f-.31f*t);
                            sweep=bend*(t-.59f)*.91f+.13f*wave*bell;
                            flare=.09f+.11f*tip+.14f*spike*tip;
                            curl=age*(.081f*bell-.085f*tip+.18f*spike*tip);
                            sway=.034f;
                            break;
                        case Aspect.Fire:
                            // Forked flames rake aft. Caldera draws the same
                            // folds down into the feet of the basalt cliffs.
                            span=Pow(bell,.54f+.23f*spike-.22f*rock)*(1.34f-.68f*t);
                            sweep=(.89f*(t-.38f)+.23f*wave)*(.45f+.55f*full)*(1-.86f*rock);
                            flare=.072f+.24f*tip*(1-rock);
                            curl=age*((.26f+.19f*variation+.23f*spike)*tip+.07f*bell)*(1-rock);
                            glow=.36f-.31f*rock;
                            sway=.071f*(1-rock);
                            break;
                        case Aspect.Frost:
                            // Broad hexagonal ice floes turn over at a cut
                            // edge. Snow pulls the exposed corners down.
                            span=Min(1,Min(6*t,5*(1-t)))*(.89f+.09f*ice-.21f*spike*t);
                            sweep=.32f*(t-.46f)+.17f*variation*bell;
                            flare=.1f+(.12f+.11f*ice)*tip;
                            curl=age*((.23f+.14f*variation+.25f*spike-.47f*snow)*tip);
                            glow=.18f;
                            sway=0;
                            break;
                        case Aspect.Storm:
                            // A gust combs both flanks aft. Under Tempest the
                            // two sides twist into the same rotating cloud.
                            span=Pow(bell,.36f+.26f*spark)*(1.13f-.24f*t);
                            float gust=1.23f*(t-.52f)-.28f*Sin(2*PI*t);
                            float bolt=Abs(t-.62f)-.24f;
                            sweep=Lerp(gust,-2.3f*bolt,spark)*(.31f+.69f*full)*Lerp(1,s,wind);
                            flare=(.1f+.17f*tip)*(1-.78f*wind);
                            curl=age*((.26f+.2f*spike)*tip+.16f*bell)*(1-wind);
                            sway=.047f*(1-wind);
                            glow=.16f+.19f*spark;
                            break;
                        case Aspect.Moon:
                            // A nacreous lip rolls under each fluted scallop.
                            span=Pow(bell,.38f+.31f*spike)*(1.06f-.13f*t);
                            sweep=.37f*Sin(PI*(t+.29f))+.29f*tip;
                            flare=.063f+.18f*Sin(PI*tip)+.09f*tip;
                            curl=age*(.08f*bell+.09f*tip+.17f*spike*tip)*(1-aurora);
                            glow=.22f;
                            break;
                        default:
                            // Pleated gold rays widen before the lance tips.
                            span=Min(Pow(bell,.32f),3.94f*(1-t))*(.85f+.26f*t);
                            sweep=.78f*(t-.4f)*(bend+.31f)+.21f*tip;
                            flare=.081f+(.23f+.12f*spike)*tip;
                            curl=age*(.14f*bell+(.12f+.2f*spike)*tip);
                            glow=.24f;
                            break;
                    }
                    span*=1+.14f*plate;
                    float across=Lerp(-.219f,reach,t);
                    // Keep the shoulders proud but let the crest and the
                    // interior of a crater or cyclone occupy the full arch.
                    float mass=(.34f+.57f*Ease(.26f,.93f,t))*(1-.84f*recess);
                    float lip=Ease(.68f,1,t);
                    for(int j=0;j<sides;j++)
                    {
                        float angle=2*PI*j/sides;
                        float x=Cos(angle),y=Sin(angle),v=Abs(x);
                        // Roll the ends back before the neck and tail taper.
                        // Extending into either socket pinches the whole fold.
                        float u=station+(sweep+span*x)/count;
                        const float turnIn=.046f;
                        if(u<turnIn)u=turnIn*turnIn/(2*turnIn-u);
                        if(u>1-turnIn)u=1-turnIn*turnIn/(2*turnIn+u-1);
                        float rib=Pow(1-v,9);
                        float edge=Ease(.69f,1,v);
                        float ridge,light,trim;
                        switch(f.Family)
                        {
                            case Aspect.Bloom:
                                float veins=Pow(.5f+.5f*Cos(32*t-7*v+2*v*v),4);
                                ridge=.19f-.16f*v*v+.058f*rib+.032f*veins;
                                trim=.48f*rib+.18f*veins+.28f*edge;
                                light=.14f+.41f*tip+.19f*variation;
                                break;
                            case Aspect.Fire:
                                float split=Abs(x+.29f*wave*bell);
                                float core=Ease(.54f,.03f,split);
                                ridge=.09f+.12f*core+.052f*Sin(9*x+7*t);
                                trim=(.68f*core+.41f*edge)*(1-.89f*rock);
                                light=(.62f*tip+.16f*wave)*(1-rock);
                                break;
                            case Aspect.Frost:
                                float bevel=Ease(.58f,.93f,v);
                                ridge=.22f-.083f*bevel+.068f*x*variation;
                                trim=.43f*bevel+.18f*Ease(.67f,.7f,t);
                                light=.25f*variation+.32f*tip+.14f*x+.24f*snow;
                                break;
                            case Aspect.Storm:
                                float fold=Cos(8*x+5*t+phase);
                                ridge=.18f+.057f*fold+.08f*wind*wave;
                                trim=(.69f*edge+.22f*rib)*(1-wind);
                                light=.15f+.19f*fold+.28f*tip;
                                break;
                            case Aspect.Moon:
                                float flute=Cos(12*x+4*t);
                                ridge=.16f+.052f*flute+.052f*tip;
                                trim=.43f*edge+.22f*rib+.13f*flute;
                                light=.03f+.37f*tip+.12f*variation;
                                break;
                            default:
                                float keel=1-v;
                                ridge=.24f*keel+.086f*edge;
                                trim=.58f*rib+.42f*edge;
                                light=.26f*keel+.46f*tip+.09f*variation;
                                break;
                        }

                        float a=s*across;
                        var p=f.At(u,a);
                        float turn=arc(u)*a;
                        var normal=new Vector3(-Sin(turn),Cos(turn),0);
                        // Seal each section at the root and the free tip.
                        var skin=Surface(p.z,PI*.5f+turn)-normal*.024f;
                        float wall=open*Lerp(Ease(-.71f,.24f,y),1,lip);
                        p=Vector3.Lerp(skin,p,wall*(.84f+.16f*lip-.18f*recess));
                        p+=normal*(relief*open*mass*(flare+y*ridge*span));
                        p.y+=relief*curl;
                        var paint=Mix(f.Ink,f.Body,.56f+.41f*y+.08f*variation);
                        paint=Mix(paint,f.Edge,light+trim);
                        paint=Mix(paint,f.Light,Max(0,trim-.34f)*(.48f+.52f*k)+.37f*tip);
                        paint=Shade(paint,(.72f+.24f*tip+.06f*variation)*(1-.22f*aurora));
                        mesh.Point(p,paint,Backbone(p.z),Finish.Shell,x,y,t);
                    }
                    int row=mesh.Count-sides;
                    if(ring>0)mesh.Band(row-sides,sides,s<0);
                    if(ring==0 || ring==rings)mesh.Pole(row,sides,ring==0?Vector3.down:new Vector3(-s,.12f,0).normalized);
                }
                ShellMark(first,phase,relief*k*sway,glow);
            }
        }
    }
}
