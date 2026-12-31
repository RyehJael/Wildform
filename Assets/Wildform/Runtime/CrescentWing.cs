using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The working edge runs over 64 stations between the shoulder and
        // hook. Align sharp corners to stations so both faces meet at the
        // same point. Positive distances grow out from the original web.
        readonly struct CrescentEdge
        {
            public readonly float Front,Back,Sweep;
            public CrescentEdge(float front,float back,float sweep=0)
            {
                Front=front;
                Back=back;
                Sweep=sweep;
            }

            public static CrescentEdge Blend(CrescentEdge a,CrescentEdge b,float t)=>
                new(Lerp(a.Front,b.Front,t),Lerp(a.Back,b.Back,t),Lerp(a.Sweep,b.Sweep,t));
        }

        // Tapered points, rounded lobes and straight shelves share the same
        // span coordinate. Sweep bends the free end of a lobe along the wing.
        static CrescentEdge CrescentProfile(WingArt art,float x,float branch)
        {
            float Point(float center,float radius)=>Max(0,1-Abs(x-center)/radius);
            float Round(float center,float radius)
            {
                float d=(x-center)/radius;
                return Sqrt(Max(0,1-d*d));
            }
            float Teeth(float pitch,float offset=0)=>Abs(2*Repeat((x-offset)/pitch,1)-1);
            float Wave(float pitch,float offset=0)=>Cos(2*PI*(x-offset)/pitch);
            CrescentEdge family;
            switch(art.Family)
            {
                case Aspect.Fire:
                {
                    // Alternating tongues lean out of a common flame front.
                    float tongue=Pow(Teeth(10,2),1.55f)*(.79f+.22f*Wave(20,2))*Ease(0,9,x);
                    family=new(.09f+.11f*Wave(20,5),.97f*tongue-.18f,
                        .49f*tongue*tongue-.16f*Sin(PI*tongue));
                    break;
                }
                case Aspect.Frost:
                {
                    float tooth=Teeth(6,2);
                    family=new(.17f*Teeth(6,5)-.12f,
                        .56f*tooth*tooth*(1+.27f*Wave(18,2))-.22f);
                    break;
                }
                case Aspect.Bloom:
                {
                    // A midrib ends in a pointed tip between two full cheeks.
                    float leaf=Teeth(22,10);
                    float bud=Pow(leaf,.53f)+.31f*Pow(leaf,8);
                    family=new(.26f*Sin(PI*leaf)-.08f,.82f*bud-.34f,.18f*leaf);
                    break;
                }
                case Aspect.Storm:
                    family=new(.075f+.087f*Wave(32,17),.046f+.17f*Wave(32,9));
                    break;
                case Aspect.Moon:
                    family=new(-.29f*Round(33,29),.26f-.88f*Round(31,25));
                    break;
                case Aspect.Sun:
                {
                    float ray=Teeth(10,3);
                    float corona=Round(32,31);
                    family=new(.32f*corona-.14f,.84f*Pow(ray,2.1f)+.15f*corona-.20f,
                        (.17f+.012f*(x-32))*ray*ray);
                    break;
                }
                default:return default;
            }
            if(art.Path==AspectBranch.None)return family;

            CrescentEdge path;
            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // Long pinions meet in deep V cuts.
                    float vane=Teeth(14,5);
                    float feather=Pow(vane,.63f)*(.91f+.19f*Wave(72,36));
                    path=new(.25f*Pow(vane,3),1.28f*feather-.50f,-.32f*feather*feather);
                    break;
                }
                case AspectBranch.Caldera:
                {
                    // Level basalt caps, interrupted by narrow vent mouths.
                    float shelf=Clamp01(5*Teeth(20,11)-.49f);
                    float height=x<21?.67f:x<41?.88f:.56f;
                    path=new(.18f*Clamp01(5*Teeth(20,7)-.45f),height*shelf-.36f,.17f*shelf);
                    break;
                }
                case AspectBranch.Glacier:
                {
                    float tower=Point(12,5)*.74f+Point(31,6)+Point(49,4)*.67f;
                    float step=Clamp01(Max(Point(12,9),Max(Point(31,11),Point(49,8)))*4);
                    path=new(.24f*tower,.96f*tower+.44f*step-.37f,.11f*tower);
                    break;
                }
                case AspectBranch.Snowfall:
                {
                    float drift=Pow(Abs(Sin(PI*(x-2)/20)),.62f);
                    float lace=Abs(Sin(.25f*PI*x));
                    path=new(.12f+.12f*drift,.43f*drift+.115f*lace-.04f,.09f*drift);
                    break;
                }
                case AspectBranch.Orchard:
                {
                    // Each petal has a broad cup and a small notch at its lip.
                    float cup=Teeth(16,6);
                    float lip=Sqrt(Max(0,cup*(2-cup)))-.29f*Pow(cup,9);
                    path=new(.16f*cup-.21f,.92f*lip-.37f);
                    break;
                }
                case AspectBranch.Briar:
                {
                    float thorn=Teeth(16,9);
                    float spike=Pow(thorn,2.3f);
                    path=new(.33f*Pow(1-thorn,4)-.12f,1.19f*spike-.34f,
                        .13f*thorn-.55f*spike*spike);
                    break;
                }
                case AspectBranch.Tempest:
                {
                    float roll=.5f+.5f*Wave(30,10);
                    path=new(.19f*Wave(30,3),.94f*roll-.36f,
                        .61f*Pow(roll,5)-.15f*roll);
                    break;
                }
                case AspectBranch.Lightning:
                {
                    // Hard reversals and short returns form a continuous bolt.
                    float snap=Repeat(x+10,16);
                    float bolt=snap<9?snap/9:snap<11?0:(snap-11)*.094f;
                    path=new(.14f-.16f*Teeth(16,4),.316f*bolt-.084f+.094f*Wave(32,9));
                    break;
                }
                case AspectBranch.Aurora:
                {
                    float curtain=Wave(21,6+.026f*x);
                    path=new(-.27f*curtain,.10f+.41f*curtain+.06f*Wave(10.5f,8),
                        .22f*curtain);
                    break;
                }
                case AspectBranch.Eclipse:
                {
                    float disk=Round(31,12);
                    float hollow=Round(12,7)+Round(50,7);
                    path=new(.29f*disk-.11f,.71f*disk-.52f*hollow,.32f*disk);
                    break;
                }
                case AspectBranch.Daybreak:
                {
                    float dawn=Round(32,23);
                    path=new(.24f*dawn,.63f*dawn-.19f+.30f*Pow(Teeth(6,2),3));
                    break;
                }
                case AspectBranch.Starfall:
                {
                    // A narrow trail opens out into shoulders below the point.
                    float r=Abs(StarTrail(x));
                    float star=r<2?1.25f-.24f*r:r<4?.77f-.19f*(r-2):Max(0,.39f-.18f*(r-4));
                    float trail=TrailLength(x)*star;
                    path=new(-.19f*Point(31,26),trail-.19f,.24f*trail);
                    break;
                }
                default:return family;
            }
            return CrescentEdge.Blend(family,path,branch);
        }

        static float StarTrail(float x)=>Repeat(x-1,20)-10;
        static float TrailLength(float x)=>x<1 || x>=61?0:x<21?.82f:x<41?1:.91f;

        // Opposite faces share a chord coordinate so veins meet at both
        // edges. The shoulder seam and the final hook stay on the plain rig.
        void CrescentWing(int i,int side,float z,float angle,Vector3 seat,float scale,WingArt art)
        {
            const int rings=96, sides=56;
            int first=mesh.Count;
            float baseRank=L(Trait.BatWings), k=L(Branch.CrescentWings);
            float depth=Power(Trait.BatWings);
            bool lightning=art.Path==AspectBranch.Lightning;
            bool carved=art.Path!=AspectBranch.None && !lightning;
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
                float bay=Repeat(6*u,1);
                float ribs=Pow(Abs(Cos(6*PI*u)),8)*(1-k)*arc;
                float scallop=Sin(PI*bay);
                float margin=Ease(.14f,.38f,u)*arc;
                float branch=art.At(u);
                float stationIndex=row-18;
                var edge=CrescentProfile(art,stationIndex,branch);
                float growth=depth*Ease(.135f,.29f,u)*(1-Ease(.72f,.94f,u));
                float front=edge.Front*growth*Ease(.20f,.37f,u);
                float back=Max(-.52f*chord-front,edge.Back*growth);
                float sweep=edge.Sweep*growth;
                float web=chord+.38f*ribs+back+front;
                // Bend only the portion that projects beyond the scallop.
                // A barb curls at its end without dragging the wrist along.
                float lip=Max(.001f,back+.29f*growth);
                float trail=art.Path==AspectBranch.Starfall?TrailLength(stationIndex):0;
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
                    var dye=Mix(Colors.Base,Colors.Belly,.22f*v+.19f*arc);
                    if(art.Family!=Aspect.None)
                    {
                        float fold=Sin(PI*(6*u+.29f*Sin(4*v)));
                        float line=Pow(Abs(fold),8);
                        float stop=.14f+.32f*v+.15f*ribs+.23f*line+.064f*fold;
                        var pigment=art.Paint(stop);
                        float ridgeHeight=.083f*line+.049f*fold;
                        if(lightning)
                        {
                            var plum=Mix(Hex(0x211629),Hex(0x583251),.15f+.73f*v+.12f*Sin(13*u+4*v));
                            pigment=Mix(pigment,plum,branch);
                            ridgeHeight*=1-branch;
                        }
                        else if(carved)
                        {
                            var (_,height,color)=WebFold(art,bay,v,u);
                            pigment=Mix(pigment,color,branch);
                            ridgeHeight=Lerp(ridgeHeight,height*scallop,branch);
                        }
                        relief+=margin*v*depth*ridgeHeight;
                        dye=Mix(dye,pigment,depth);
                    }
                    float rim=Max(0,1-(1-v)*web/lip);
                    float rake=sweep*rim*rim;
                    if(trail>0 && growth>0)
                    {
                        // At one height across the trail, open a pair of
                        // diamond shoulders. The base remains a narrow shaft.
                        float level=((back-(1-v)*web)/growth+.19f)/trail;
                        float flare=Max(0,1-Abs(level-.77f)/.20f);
                        float drop=Clamp(StarTrail(stationIndex),-1,1);
                        rake+=branch*growth*.17f*flare*drop;
                        dye=Mix(dye,art.Light,branch*growth*Ease(.51f,.86f,level)*(.68f+.22f*drop));
                    }
                    var offset=span*(along+.23f*arc*v+rake)+normal*(lift+relief-bow*v)+
                        Vector3.forward*(lead-front+v*web);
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
                    mesh.Point(p,dye,bone,Finish.Membrane,u,v,u);
                }
                if(row>0)mesh.Band(mesh.Count-2*sides,sides,side<0);
            }
            if(art.Family!=Aspect.None)DetailRange(first,Detail.Patagium,lightning?2:-1);
        }
    }
}
