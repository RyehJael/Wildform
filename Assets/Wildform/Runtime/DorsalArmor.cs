using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Measure from the poll in fitted units. This keeps the plate rhythm
        // even when a short section of the reference body becomes a long neck.
        void DorsalArmor()
        {
            var art=new SurfaceArt(genes,Trait.Plates);
            float kite=L(Branch.KitePlates), ridge=L(Branch.RidgeArmor);
            // The first two Bloom stages use the ordinary budding scutes.
            // As their seams split, the outer files unfold over the flanks.
            if(FloweringRidge)return; // Fitted with other flank attachments.
            float end=HasSlot(Slot.Tail)?TailJoin():rear-.206f;
            bool poll=hasProfile && !HasSlot(Slot.Ears) && !HasSlot(Slot.Crown);
            float start=poll?Occiput:.121f;
            float span=end-start+(poll?reach:0);
            // Tail plates have already been fitted to the dock. Their
            // leading edges can reach in front of the last body ring.
            // Reserve that overlap and the rear margin of any raised eye.
            bool fitted=art.Strength>0;
            bool dock=fitted && HasSlot(Slot.Tail);
            bool brow=fitted && poll && ridge>0 && HasSlot(Slot.Eyes);
            float headLimit=start,tailLimit=end;
            if(dock || brow)
            {
                foreach(var b in buds)
                {
                    var slot=Catalogue.Get(b.part).Slot;
                    if(dock && slot==Slot.Tail)
                        for(int j=b.first;j<b.last;j++)tailLimit=Min(tailLimit,mesh.Position(j).z);
                    if(brow && slot==Slot.Eyes)
                        for(int j=b.first;j<b.last;j++)headLimit=Max(headLimit,mesh.Position(j).z);
                }
                if(brow)headLimit=Min(NeckBase,headLimit+.052f);
                if(dock)tailLimit=Max(end-.21f*span,tailLimit-(kite>0?.082f:.039f));
            }
            float throat=brow?Min(.2f*span,SpineZ(headLimit)-SpineZ(start)+.058f):0;
            float dockGap=dock?Min(.28f*span,end-tailLimit+(kite>0?.195f:.048f)):0;
            int rows=Max(3,RoundToInt((span-stretch+DetailSpan)/(kite>0?.414f:.281f)));
            float step=span/rows;
            float Station(float d)=>poll && start+d<NeckBase+reach
                ?start+CoatSpan(start,d):start+d-(poll?reach:0);
            Vector3 At(float d,float a)=>Surface(Station(d),PI*.5f-a);
            Skin Bind(float d)=>Backbone(Station(d));
            for(int row=0;row<rows;row++)
            {
                float d=(row+.5f)*step;
                float placement=.046f*genes[Modifier.BackPosition];
                d=Lerp(d,placement>0?span:0,Abs(placement));
                float u=d/span;
                d+=throat*Ease(.47f,0,u)-dockGap*Ease(.53f,1,u);
                int first=mesh.Count;
                if(kite>0)
                {
                    int side=(rows-row)%2==0?1:-1;
                    float mass=.196f+.804f*Ease(0,.719f,u)-.163f*Ease(.774f,1,u);
                    float heightPlate=(.428f+.994f*kite)*mass*(.886f+.132f*width);
                    float half=(Station(d+.455f*step)-Station(d-.455f*step))*(.534f+.554f*mass);
                    var socket=At(d,side*(.086f+.075f*mass));
                    if(art.Strength>0)
                        DisplayPlate(art,socket,Bind(d),side,row,u,heightPlate,Min(.114f,.052f+.067f*heightPlate),half,kite,true);
                    else Kite(socket,Vector3.up,Bind(d),side,heightPlate,half,kite);
                }
                else
                {
                    int columns=HasSlot(Slot.Sides)?4:6;
                    float spacing=columns==4?.214f:.311f;
                    if(brow)spacing*=Lerp(.56f,1,Ease(0,.23f,u));
                    float h=(.066f+.129f*ridge)*(.46f+.54f*Ease(0,.348f,u));
                    for(int i=0;i<columns;i++)
                    {
                        float lane=i-(columns-1)*.5f;
                        float high=h*(1-.216f*Abs(lane));
                        if(art.Strength>0)
                            PlatedRidge(art,At,Bind,d,lane,step*.489f,spacing,high,u,row);
                        else KeeledScute(At,Bind,d,lane*spacing,step*.489f,spacing*.472f,high,ridge);
                    }
                }
                var socketCenter=At(d,0);
                Bud(Trait.Plates,first,socketCenter);
                if(dock || brow)
                    FitPlateEnds(first,socketCenter.z,brow?headLimit:float.NegativeInfinity,
                        dock?tailLimit:float.PositiveInfinity);
            }
        }

        // Shorten the swept dimension of an overhanging blade uniformly
        // about its own socket. Clipping individual tips would flatten the
        // curled margins of the last two or three rows.
        void FitPlateEnds(int first,float z,float front,float back)
        {
            float lo=z,hi=z;
            for(int j=first;j<mesh.Count;j++)
            {
                float station=mesh.Position(j).z;
                lo=Min(lo,station);
                hi=Max(hi,station);
            }
            if(lo>=front && hi<=back)return;
            float fore=lo<front?Clamp01((z-front)/Max(.001f,z-lo)):1;
            float aft=hi>back?Clamp01((back-z)/Max(.001f,hi-z)):1;
            for(int j=first;j<mesh.Count;j++)
            {
                var p=mesh.Position(j);
                p.z=z+(p.z-z)*(p.z<z?fore:aft);
                mesh.SetPosition(j,p);
            }
        }

        // Read the completed meridians, including the cubic transition from
        // pelvis to tail. Interpolate on the surface rather than duplicating
        // the tail profiles here, so the first scutes cannot float at the join.
        Vector3 TailSurface(float t,float angle)
        {
            float index=Clamp01(t)*TailRings;
            int ring=Min((int)index,TailRings-1);
            int start=tailStart+(ring-1)*BodySides;
            float a=Repeat((.25f-angle/(2*PI))*BodySides,BodySides);
            int j=FloorToInt(a);
            Vector3 Point(int offset)=>Vector3.Lerp(mesh.Position(start+offset),
                mesh.Position(start+offset+BodySides),index-ring);
            return Vector3.Lerp(Point(j),Point((j+1)%BodySides),a-j);
        }

        static Vector3 PlateNormal(Func<float,float,Vector3> at,float t,float a)
        {
            Vector3 across=at(t,a+.01f)-at(t,a-.01f);
            Vector3 along=at(t+.002f,a)-at(t-.002f,a);
            return Vector3.Cross(along,across).normalized;
        }

        void TailArmor(float length)
        {
            float kite=L(Branch.KitePlates), ridge=L(Branch.RidgeArmor);
            float paddle=L(Branch.PaddleTail);
            if(kite+ridge+paddle==0)return;
            var aspect=genes.AspectOf(Trait.Tail);
            var art=aspect==Aspect.None?default:new TailArt(genes,Trait.Tail);
            float stop=Has(Branch.SpearTail)?.709f:Has(Branch.ClubTail)||Has(Branch.SpikedTail)?.456f:
                kite>0?.786f:paddle>0?.949f:.873f;
            int rows=Max(2,RoundToInt(stop*length/(kite>0?.368f:.278f)));
            float step=stop/rows;
            Skin Bind(float t)=>Chain(tail,Ease(0,.29f,t)*t);
            for(int row=0;row<rows;row++)
            {
                float t=(row+.5f)*step;
                float u=t/stop;
                int first=mesh.Count;
                if(kite>0)
                {
                    int side=row%2==0?1:-1;
                    float angle=side*Lerp(.222f,.277f,u);
                    float h=(.416f+.753f*kite)*Pow(1-u,.84f)+.073f;
                    float half=step*length*(.946f-.432f*u);
                    var socket=TailSurface(t,angle);
                    var axis=PlateNormal(TailSurface,t,angle);
                    if(aspect==Aspect.None) Kite(socket,axis,Bind(t),side,h,half,kite);
                    else
                    {
                        var rake=new Vector3(side*.156f*h,0,half*.393f);
                        Vector3 Plate(float v)=>socket+axis*((h+.06f)*v-.06f)+rake*v+Vector3.up*.013f*Sin(PI*v);
                        Vector2 Section(float v)
                        {
                            float shoulder=v<.448f?.38f+.62f*v/.448f:(1-v)/.552f;
                            return new Vector2(half*Pow(shoulder,.879f),Min(.114f,.052f+.067f*h)*Sqrt(1-v));
                        }
                        CarvedHorn(art,Plate,Vector3.forward,Section,Bind(t),t,row,.72f*half);
                    }
                }
                else
                {
                    // The paravertebral ridges converge on the narrow blade.
                    int columns=u>.603f?1:ridge>0 && u<.342f?4:2;
                    float spacing=columns==1?.733f:columns==2?.542f:.411f;
                    float rank=Max(ridge,paddle);
                    float h=(.097f+.137f*rank)*(.8f+.396f*Sin(PI*u))*(1-.704f*Ease(.633f,1,u));
                    for(int i=0;i<columns;i++)
                    {
                        float lane=i-(columns-1)*.5f;
                        float high=h*(1-.319f*Abs(lane));
                        if(aspect==Aspect.None)
                            KeeledScute(TailSurface,Bind,t,spacing*lane,step*.492f,spacing*.455f,high,rank);
                        else
                            CarvedScute(art,t,spacing*lane,step*.984f,spacing*.455f,high,row,i);
                    }
                }
                Bud(Trait.Tail,first,TailSurface(t,0));
            }
        }

        // Thin, staggered bony kites, widest at the shoulders of the plate.
        // The broad faces carry radiating channels and a pale keratin rim.
        void Kite(Vector3 socket,Vector3 axis,Skin skin,int side,float high,float half,float rank)
        {
            float thickness=Min(.114f,.052f+.067f*high);
            Color baseTint=Mix(Colors.Ink,Colors.Base,.524f);
            Color russet=Mix(Hex(0xb24226),Colors.Glow,.268f);
            Color lip=Mix(Colors.Glow,Colors.Belly,.37f);
            Vector3 Plate(float t)=>socket+axis*((high+.062f)*t-.062f)+
                new Vector3(side*high*.156f*t,.013f*Sin(t*PI),half*t*t*.393f);
            Vector2 Profile(float t)
            {
                float shoulder=t<.448f?.38f+.62f*t/.448f:(1-t)/.552f;
                float w=Pow(Max(0,shoulder),.879f);
                return new Vector2(thickness*Pow(1-t,.472f),half*w);
            }
            mesh.Tube(Plate,Profile,_=>baseTint,_=>skin,Finish.Enamel,25,30,Vector3.right,0,
                (t,a)=>
                {
                    float across=Sin(a);
                    float vein=Cos(16*across+.619f*Sin(3*a+t*4));
                    Color tint=Mix(baseTint,russet,Ease(.039f,.481f,t));
                    tint=Mix(tint,Colors.Glow,.732f*Ease(.376f,.972f,t));
                    tint=Shade(tint,1+.085f*rank*vein*Sin(PI*t));
                    return Mix(tint,lip,.81f*Max(Ease(.886f,.992f,Abs(across)),Ease(.883f,.982f,t)));
                });
        }

        // A domed tile with a peaked longitudinal keel. The corners and crown
        // are sampled independently so the armor wraps the flank during flexion.
        void KeeledScute(Func<float,float,Vector3> at,Func<float,Skin> bind,float station,
            float lane,float half,float breadth,float heightScute,float rank)
        {
            const int rings=10,sides=16;
            Color dark=Mix(Colors.Base,Colors.Ink,.721f);
            Color light=Mix(Colors.Base,Colors.Glow,.126f+.112f*rank);
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float y=station+(2*t-1)*half;
                float roll=Pow(Clamp01(Sin(t*PI)),.374f);
                var axis=PlateNormal(at,y,lane);
                var skin=bind(y);
                float rim=Pow(Max(.0001f,roll),.421f);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=2*PI*j/sides;
                    float x=Cos(phi);
                    float a=lane+breadth*x*rim;
                    float ridge=Pow(Max(0,Sin(phi)),11);
                    float arch=roll*Max(0,Sin(phi))*(.39f+.721f*ridge)*(.645f+.68f*t);
                    var p=at(y,a)+axis*(heightScute*arch-.022f);
                    Color color=Mix(dark,light,Clamp01(arch+.081f*ridge));
                    mesh.Point(p,color,skin,Finish.Satin,x,t,arch);
                }
                if(i>0)mesh.Band(start-sides,sides);
            }
        }
    }
}
