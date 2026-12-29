using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int[][] veilRays;
        float veilLift;

        // Each bony ray forks into two supports just under the scalloped rim.
        // Both halves of the web and the raised ribs use the same weights.
        void RayFin(Trait part,Func<float,float,Vector3> ray,Func<float,float,Skin> bind,float scale)
        {
            int cells=4+2*genes[part];
            float mature=Ease(1,5,genes[part]);
            bool fan=part==Trait.FanTail;
            var a=genes.AspectOf(part);
            if(a!=Aspect.None)
            {
                AspectSail(part,ray,bind,cells,scale);
                return;
            }
            var dark=Mix(Colors.Ink,Hex(0x15243c),.31f);
            var rim=Mix(Colors.Glow,Colors.Belly,.52f);
            var tint=Mix(Colors.Accent,Colors.Base,.26f);
            Color Panel(float u,float t)
            {
                float flute=Abs(Sin(PI*cells*u));
                float bar=fan?Abs(t-.692f+.033f*Cos(4*PI*u)):Abs(u-.28f+.13f*t);
                float edge=fan?Abs(2*u-1):1-u;
                var field=Mix(Colors.Base,tint,.22f+.47f*t+.24f*flute);
                field=Mix(field,dark,(.179f+.721f*mature)*Ease(.113f,.041f,bar)+Ease(.87f,.98f,edge));
                field=Mix(field,Colors.Accent,.883f*mature*Rounded((t-.459f-.064f*Cos(PI*u*6))/.068f));
                field=Mix(field,Colors.Glow,.61f*Ease(.79f,.87f,t));
                return Mix(field,rim,Ease(.927f,.989f,t));
            }
            Sheet(ray,Panel,bind,8*cells,23,Finish.Membrane);
            for(int j=0;j<=cells;j++)
            {
                float u=j/(float)cells;
                bool leading=j==0 || fan && j==cells;
                float width=(leading?.028f:.014f)*scale;
                mesh.Tube(t=>ray(u,t),t=>Vector2.one*width*(1-.76f*t),
                    t=>Mix(leading?dark:tint,rim,t*t),t=>bind(u,t),Finish.Enamel,23,8);
                if(j==cells || genes[part]<=2)continue;
                float U(float f)=>u+.5f*f/cells;
                float T(float f)=>.57f+.43f*f;
                mesh.Tube(f=>ray(U(f),T(f)),f=>Vector2.one*scale*(.006f-.004f*f),
                    f=>Mix(Colors.Glow,rim,f),f=>bind(U(f),T(f)),Finish.Enamel,9,6);
            }
        }

        // The fin opens radially beyond the narrow tail stalk.
        void CaudalFan(Vector3 seat,float rank)
        {
            const Trait part=Trait.FanTail;
            if(genes.AspectOf(part)!=Aspect.None)
            {
                AspectCaudalFan(seat,rank,tailArt);
                return;
            }
            int first=mesh.Count;
            float span=.266f+.534f*rank;
            Vector3 Ray(float u,float t)
            {
                float side=2*u-1;
                float angle=side*(.523f+.566f*rank);
                float rib=Sin((4+2*genes[part])*PI*u);
                float r=span*t*(1+t*t*(.113f*side*side-.054f*Abs(rib)+
                    Ease(.2f,1,rank)*(.243f*side*side-.169f*Sin(PI*u))));
                return seat+new Vector3(span*.034f*rib*t,
                    side*.062f+Sin(angle)*r,Cos(angle)*r+.086f*side*side*t);
            }
            RayFin(part,Ray,(u,t)=>Chain(tail,.76f+.24f*Ease(0,.41f,t)),.48f+.52f*rank);
            Bud(part,first,seat);
        }

        // Dorsal and anal fins rise from the *fitted* contour so that the
        // moving trailing edges are free of the taper towards the tail.
        void VeilFins()
        {
            const Trait part=Trait.VeilFins;
            float rank=L(part), k=Power(part);
            bool free=genes.Swims;
            veilRays=new int[free?4:1][];
            int start=mesh.Count;
            for(int i=0;i<(free?2:1);i++)
            {
                int first=mesh.Count;
                float sign=i==0?1:-1;
                float lead=(i==0?.11f:.314f)+.18f*stretch;
                float last=TailJoin()-(HasSlot(Slot.Tail)?.102f:.287f);
                float depth=(.164f+.95f*rank)*(i==0?1:.822f);
                float reach=(.216f+.786f*rank)*(free?1:.48f);
                float Z(float u)=>Slide(Lerp(lead,last,u),Modifier.BackPosition);
                Vector3 Seat(float u)=>Reshape(Surface(Z(u),sign*.5f*PI));
                var joints=veilRays[i]=new int[6];
                for(int j=0;j<joints.Length;j++)
                {
                    float u=j/(joints.Length-1f);
                    var anchor=Backbone(Z(u));
                    joints[j]=Joint((i==0?"Dorsal ray ":"Anal ray ")+j,Seat(u),anchor.T>.5f?anchor.B:anchor.A);
                }
                Vector3 Ray(float u,float t)
                {
                    float scallop=Abs(Sin((4+2*genes[part])*PI*u));
                    // The leading ray streams far aft. The shorter middle
                    // rays leave a concave bay before the broad rear lobe.
                    float h=genes.Scale(Modifier.BackHeight)*depth*(.19f+.81f*Pow(1-u,2.16f))*(1-.071f*scallop*t*t);
                    float streamer=(.142f+.616f*Ease(.2f,1,rank))*Pow(1-u,4);
                    float sweep=reach*(.584f+.416f*t)*(1+streamer-.423f*u-.198f*Sin(PI*u));
                    float fold=(.011f+.082f*rank)*Sin((4+2*genes[part])*PI*u)+.046f*Sin(6*t-3*u);
                    sweep*=genes.Scale(Modifier.BackWidth);
                    return Seat(u)+new Vector3(fold*t,sign*(t*h-.041f),sweep*t+.057f*genes[Modifier.BackSweep]*t*t);
                }
                if(k>0)FlowingVeil(Ray,u=>Chain(joints,u),sign,depth,reach,rank);
                else RayFin(part,Ray,(u,t)=>Chain(joints,u),.59f+.41f*rank);
                Bud(part,first,Seat(.412f));
            }
            if(!free)return;

            // Two ribbon-like pelvic feelers trail independently of the anal
            // fin. Measure their full drop when setting the waterline.
            for(int i=0;i<2;i++)
            {
                int first=mesh.Count;
                int s=2*i-1;
                var socket=Reshape(Surface(.113f+.094f*stretch,-.5f*PI+s*.282f));
                float drop=(.167f+rank*.918f)*(1+.216f*k);
                Vector3 Silk(float t)=>socket+new Vector3(s*(.136f*Sin(PI*t)+.122f*t)*rank,
                    .056f-drop*t*(1.332f-.332f*t),drop*t*(.077f+.568f*t*t+.12f*s));
                var chain=veilRays[i+2]=new int[4];
                for(int j=0;j<chain.Length;j++)
                    chain[j]=Joint("Pelvic thread "+s+"."+j,Silk(j*.249f),j==0?body:chain[j-1]);
                Skin Bind(float t)=>Chain(chain,t);
                if(k>0)
                    PelvicSilk(Silk,Bind,s,drop);
                else
                    mesh.Tube(Silk,t=>new Vector2(.024f,.048f)*(.6f+.4f*rank)*Pow(1-t,.629f),
                        t=>Mix(Colors.Glow,Colors.Belly,Ease(.04f,.56f,t)),Bind,Finish.Enamel,36,10);
                Bud(part,first,socket);
            }
            for(int j=start;j<mesh.Count;j++)veilLift=Max(veilLift,.081f-mesh.Position(j).y);
        }

        void DriftVeils(float spread)
        {
            const Trait part=Trait.VeilFins;
            float strength=Power(part);
            var path=genes.AspectBranchOf(part);
            float branch=genes.AspectBranchRank(part)/(float)AspectBranches.MaxRank;
            for(int i=0;i<veilRays.Length;i++)
            {
                bool thread=i>=2;
                var rays=veilRays[i];
                for(int j=0;j<rays.Length;j++)
                {
                    float wave=Tau*motion.fin-j*.77f-i*.82f;
                    float flutter=Sin(wave)*(2.57f+2.16f*walk);
                    float trail=thread?-3.72f*walk:(i==0?1:-1)*(5.3f*walk-6.7f*spread);
                    if(strength>0)
                    {
                        // The fin stroke travels down the web independently
                        // of the surface ripples. A frozen ray flexes very
                        // little, while a streamer continues to undulate.
                        float u=j/(rays.Length-1f),delay=i*.74f+(thread?1.32f:0);
                        float s=age-delay-.63f*u;
                        float flex=genes.AspectOf(part) switch {
                            Aspect.Fire=>Sin(4.74f*s+wave),
                            Aspect.Frost=>-.81f*Sin(wave),
                            Aspect.Bloom=>Sin(1.06f*s)*Cos(PI*u),
                            Aspect.Storm=>1.32f*Sin(3.2f*s+2*u)*(.67f+.33f*Cos(age)),
                            Aspect.Moon=>Cos(1.12f*s-3*u),
                            _=>.62f*Sin(1.71f*s-4*u)
                        };
                        float current=path switch {
                            AspectBranch.Phoenix=>1.48f*Sin(2.48f*s),
                            AspectBranch.Caldera=>-.57f*Sin(wave)+.24f*Sin(1.74f*s),
                            AspectBranch.Glacier=>-1.23f*Sin(wave),
                            AspectBranch.Snowfall=>.78f*Sin(1.25f*s-5*u)*Cos(2*s),
                            AspectBranch.Orchard=>1.14f*Sin(.94f*s)*Sin(PI*u*4),
                            AspectBranch.Briar=>-.45f*Sin(wave)+.59f*Cos(s-3*u),
                            AspectBranch.Tempest=>1.23f*Cos(1.95f*s-4*u),
                            AspectBranch.Lightning=>2*Pow(Max(0,Cos(3.17f*s)),18)-.59f*Sin(wave),
                            AspectBranch.Aurora=>1.57f*Sin(1.43f*s-2.38f*u),
                            AspectBranch.Eclipse=>1.38f*Sin(.88f*s-3*u+Sin(s)),
                            AspectBranch.Daybreak=>Cos(1.51f*s+u)*Cos(PI*u),
                            AspectBranch.Starfall=>Sin(2.17f*s-5*u)*(.46f+u),
                            _=>flex
                        };
                        flutter+=strength*Lerp(flex,current,branch)*(thread?.84f:1.67f)*(1+.34f*walk);
                    }
                    bones[rays[j]].localRotation=Quaternion.Euler(trail+.73f*Cos(wave),flutter*.61f,flutter);
                }
            }
        }

        // Stagger the spines like scales. Sample the actual fitted normals so
        // even the short spines at the back of a round puffer radiate outwards.
        void PufferQuills()
        {
            const Trait part=Trait.Quills;
            int stage=genes[part];
            float rank=L(part);
            var art=new SurfaceArt(genes,part);
            bool crowded=HasLegs || genes.CanFly;
            // Grow a saddle along the spine and down both flanks. The
            // half-angle is measured from the top of each body ring.
            float span=stage switch {1=>.42f,2=>.59f,3=>.76f,4=>.90f,_=>1};
            float arc=stage switch {1=>.48f,2=>.94f,3=>1.48f,4=>2.01f,_=>2.39f};
            bool openBrow=!hasProfile && !HasSlot(Slot.Crown) && !HasSlot(Slot.Ears) && !Has(Trait.ManyEyes);
            float firstRow=Has(Trait.CranialBlade)?Min(.547f,.38f*rear):openBrow?-.43f*nose:NeckBase;
            bool fins=genes.AtSocket(Slot.Fins).HasValue;
            bool smallFan=Has(Trait.Fins) && genes[Trait.Fins]<=2 && !HasLegs && (Has(Trait.PuffBody) || Has(Trait.DiscBody));
            bool longFin=Has(Trait.VeiledFins) || Has(Trait.MantleFins);
            bool tailed=HasSlot(Slot.Tail);
            float last=TailJoin()-(tailed?.117f:.243f);
            // Draw the last ranks up the curved flank before the longer
            // streamers turn aft. Leave room for the fan's lateral beat.
            float train=tailed && art.Path is AspectBranch.Starfall or AspectBranch.Aurora?art.Power:0;
            last-=Min(.21f,.24f*(last-firstRow))*train;
            // An inflated flank carries the rows forward over the cheek and
            // forehead. Leave the sockets of a fitted crown or ears free.
            bool cap=Has(Trait.PuffBody) && !crowded && !HasSlot(Slot.Crown) && !HasSlot(Slot.Ears)
                && !Has(Trait.ManyEyes) && (neckType==null || Has(Trait.FlushNeck));
            // The starter body has no neck seam. Use the extra skin ahead
            // of the shoulders, keeping the eye sockets free.
            if(cap)firstRow=NeckBase;
            int rows=3+stage+RoundToInt(DetailSpan*3)+(openBrow && !cap?2:0);
            float start=Lerp(firstRow,last,.47f*(1-span));
            float end=Lerp(firstRow,last,1-.53f*(1-span));
            int faceRows=cap && stage>=3?stage-1:0;
            if(faceRows>0)start=firstRow;
            for(int row=-faceRows;row<rows;row++)
            {
                float u=Max(0,row)/(rows-1f);
                float z=row switch {
                    -4=>-.696f*nose,-3=>-.443f*nose,-2=>-.179f,-1=>-.033f,
                    _=>Slide(Lerp(start,end,u),Modifier.BackPosition)
                };
                // Shorter arcs leave room at the nape and tail. Lift the
                // margins only over the shoulders and hips, so the middle
                // can still turn the corner onto the lower ribs.
                float flank=arc*(1-.17f*Pow(2*u-1,2));
                if(row<0)flank=arc*(row<=-3?.56f:.88f);
                if(HasLegs)
                {
                    flank=Min(flank,2.13f);
                    var station=Reshape(Surface(z,0));
                    for(int i=0;i<pairCount;i++)
                    {
                        var leg=limbs[i*2+1];
                        // The deepest part of a haunch projects forward
                        // toward the knee, well beyond the hip socket.
                        float center=leg.depth>0?Lerp(leg.root.z,leg.knee.z,.43f):leg.root.z;
                        float gap=Min(Abs(station.z-center),Abs(station.z-leg.root.z));
                        float reach=.12f+Max(leg.radius*2.1f,leg.depth*1.05f);
                        float opening=Ease(.78f*reach,1.21f*reach,gap);
                        float rim=Lerp(.43f,Has(Branch.KnuckleWalk)?.78f:1.41f,rank);
                        flank=Min(flank,Lerp(rim,2.13f,opening));
                    }
                }
                if(genes.CanFly)
                {
                    // A folded wing covers the upper flank behind its hinge.
                    float gap=pivots[wings[0]].z-Reshape(Surface(z,0)).z;
                    bool bat=Has(Trait.BatWings);
                    float shelter=arc*(bat?.185f:Has(Trait.MothWings)?.38f:.31f);
                    flank=Min(flank,Lerp(shelter,arc,Ease(bat?.33f:.12f,bat?.69f:.46f,gap)));
                }
                int count=Max(1,RoundToInt(flank/.315f));
                for(int j=-count;j<=count;j++)
                {
                    float lane=j+.5f*(row&1);
                    if(lane>count)continue;
                    float theta=PI*.5f+lane*flank/count;
                    float y=Sin(theta);
                    // Stop above the orbit and the crescent of the gill cover.
                    if(row==-4 && y<.79f || row==-3 && y<.514f)continue;
                    Vector3 At(float z,float angle)=>Reshape(Surface(z,angle));
                    var seat=At(z,theta);
                    if(fins && row>=-1 && Abs(lane)>.01f)
                    {
                        // The fan sweeps back from the socket. Keep a local
                        // opening, then let the rows meet again behind it.
                        var fin=pivots[FinRoots[0]];
                        float dz=seat.z-fin.z;
                        bool beside=smallFan?dz>-.24f && dz<.66f:longFin || dz>-.49f && dz<.87f;
                        float lower=smallFan?-.57f:Has(Trait.BladeFins) && !HasLegs?-.73f:-.43f;
                        if(beside && y>lower && y<(smallFan?.49f:.78f))continue;
                    }
                    var side=(At(z,theta+.004f)-seat).normalized;
                    var normal=Vector3.Cross(side,At(z+.004f,theta)-seat).normalized;
                    var skin=Backbone(z);
                    int first=mesh.Count;
                    float phase=lane*2.39996f+3.82f*row;
                    float size=(.835f+.145f*Cos(phase))*(genes.CanFly?.71f:HasLegs?.85f:1)*Lerp(.65f,1,Ease(-.85f,.17f,z));
                    size*=Lerp(.73f,1,Ease(-.78f,.05f,y));
                    float h=(.05f+.229f*rank)*size*genes.Scale(Modifier.BackHeight);
                    h*=1+Ease(.2f,1,rank)*(.24f+.351f*Max(0,y)+.189f*Sin(phase));
                    float r=(.04f+.054f*rank)*size*genes.Scale(Modifier.BackWidth);
                    float sweep=.044f*genes[Modifier.BackSweep];
                    if(art.Strength==0)
                    {
                        Vector3 Point(float t)=>seat+normal*((h+.034f)*t-.034f)+
                            Vector3.forward*(h*t*t*(.072f+.336f*u+sweep));
                        var baseColor=Mix(Colors.Ink,Colors.Base,.287f+.29f*u);
                        mesh.Tube(Point,t=>Vector2.one*r*Pow(1-t,.79f),
                            t=>Mix(baseColor,Bone,Ease(.195f,.771f,t)),_=>skin,Finish.Enamel,9,9,side);
                    }
                    else
                    {
                        // Roll the lengthwise axis with the flank. The forward
                        // rows remain short around the eyes and gill openings.
                        float free=row<0?.24f:crowded?.58f:1;
                        float sweepRoom=1-.62f*train*Ease(.57f,1,u);
                        SpineBlade(art,SpineKind.Puffer,skin,seat,normal,side*free,
                            Vector3.Cross(normal,side)*(free*sweepRoom),u,lane,phase,h,r,r,
                            new Vector3(0,h+.034f,h*(.072f+.336f*u)),sweep);
                    }
                    Bud(part,first,seat);
                }
            }
        }
    }
}
