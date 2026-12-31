using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Roots turn with the poll. Long locks drape onto the shoulders,
        // then the luminous ends travel in the slipstream of the torso.
        void ManeTrail()
        {
            Trait part=Has(Trait.Mane)?Trait.Mane:Trait.FlowMane;
            var style=new ManeStyle(genes,part);
            float rank=L(part);
            int stage=genes.AspectBranchOf(part)==AspectBranch.Aurora?genes.AspectBranchRank(part):0;
            bool locks=part==Trait.Mane && genes[part]==5;
            // On an unfurled collar the trailing row becomes the curved
            // undersides of the outer leaves, rooted directly at the nape.
            if(locks && style.Family==Aspect.Bloom && style.Path==AspectBranch.None && style.Stage>=3)return;
            bool plume=style.Stage>=3 && stage==0 && style.Family!=Aspect.Bloom &&
                (style.Family!=Aspect.Frost || style.Path==AspectBranch.Snowfall) &&
                style.Path is not (AspectBranch.Eclipse or AspectBranch.Daybreak);
            if(!locks && stage==0 && !plume && style.Path!=AspectBranch.Eclipse)return;
            float length=.3f+.15f*stage;
            float flare=locks?1:Ease(0,.72f,length);
            float scale=Sqrt(genes.Scale(Modifier.HairLength));
            float curl=genes[Modifier.HairCurl]/16f;
            float flow=genes[Modifier.HairFlow]/16f;
            float volume=Sqrt(genes.Scale(Modifier.HairVolume));
            var poll=pivots[head];
            // The long temple locks are built after the skull is fitted.
            // Start them at the same parting as the underlying cheek hair.
            if(locks && mantleParting is float seam)
                poll.z=Max(poll.z,Skull(new Vector3(0,this.lift,seam)).z);
            float top=Reshape(Surface(.14f,PI*.5f)).y;
            float crest=Max(.21f,Reshape(Surface(Occiput,PI*.5f)).y-poll.y);
            float wide=Max(.17f,Abs(Reshape(Surface(Occiput,0)).x-poll.x));
            float back=Clamp(top-poll.y,-.93f,1.14f);
            int first=mesh.Count;
            float lift=crest+(.15f+.33f*rank)*volume;
            float drop=lift-back;
            float shoulder=Max(1.46f,Min(4.3f,.86f*rear-poll.z));
            if(HasSlot(Slot.Sides))shoulder*=.71f;
            float sweep=shoulder*(.57f+.48f*flow+.12f*scale)*(.67f+.33f*rank)*flare;
            if(locks && style.Path==AspectBranch.Glacier)
                FreezeNape(style,poll,crest,wide,back,lift,sweep,volume);
            else if(locks)
            {
                // Alternate broad locks and fine flyaways. A common bend
                // gives the mass a wave, while the ends part independently.
                for(int i=0;i<118;i++)
                {
                    bool fine=i>=62;
                    float seed=i*2.39996f;
                    float side=Sin(seed);
                    float temple=Abs(side);
                    float path=(1-.27f*temple)*(1.06f+.264f*Cos(seed*7));
                    float depth=.5f+.5f*Sin(seed*4.7f);
                    float width=(fine?.014f+.023f*depth:.047f+.077f*depth)*volume*flare;
                    float startHeight=crest*(.91f-.92f*temple*temple);
                    float wave=(.135f+.111f*curl)*flare;
                    float high=(.773f+.191f*Cos(seed*4))*lift;
                    float offset=1.76f*temple+1.17f*Sin(seed*4.8f);
                    Vector3 Lock(float t)
                    {
                        float roll=Ease(0,.49f,t)*flare;
                        float drape=Ease(.26f,1.17f,t)*flare;
                        float y=Lerp(startHeight,high-.84f*temple,roll);
                        y-=drape*(high-back+.01f+.53f*temple+.35f*Cos(3*seed));
                        y+=roll*wave*(Sin(10.6f*t+offset)+.28f*Sin(16*t+seed));
                        float x=side*(wide*(.61f+.48f*roll)+(.41f+.14f*depth)*roll*volume);
                        x+=roll*wave*(.78f*Cos(t*9.34f+offset)+.63f*Sin(6.26f*t+seed));
                        var at=poll+new Vector3(x,y,t*sweep*path);
                        if(style.Stage>0)
                            at+=Vector3.Scale(style.Bend(t,seed),new Vector3(side,.91f,.67f));
                        at.y=Max(.18f,at.y);
                        return at;
                    }
                    if(style.Path==AspectBranch.Eclipse)
                    {
                        high*=1-.29f*style.Branch;
                        wave*=1-.58f*style.Branch;
                        path*=1-.37f*style.Branch;
                    }
                    var dye=Mix(Colors.Ink,Colors.Base,depth);
                    int start=mesh.Count;
                    mesh.Tube(Lock,t=>Vector2.Scale(new Vector2(1,.67f),style.Section(t,seed))*width*Pow(1-t,.612f)*(.78f+.47f*Sin(t*PI)),
                        t=>Mix(dye,Colors.Belly,.07f+(.158f+.46f*depth)*t),t=>new Skin(head,body,Ease(.02f,.514f,t)),
                        LockFinish,30,fine?4:7,Vector3.up,.018f);
                    if(!fine && style.Family==Aspect.Bloom)
                    {
                        DetailRange(start,Detail.Mane,offset,.082f*flare);
                        VineGrowth(style,start,30,7,0,100+i,new Vector3(side,.58f,.2f),.18f*volume,offset,.082f*flare);
                    }
                    else if(!fine && style.Path==AspectBranch.Daybreak)
                        Comb(style,start,30,7,0,100+i,new Vector3(side,.68f,.23f),.17f*volume,offset,.082f*flare);
                    else
                    {
                        DetailRange(start,style.Stage>0?Detail.Mane:Detail.Breeze,offset,(fine?.124f:.082f)*flare);
                        if(!fine && style.Family==Aspect.Frost && style.Path==AspectBranch.None &&
                            style.Stage>=2 && i%6==1 && temple>.4f)
                            FrostFall(style,Lock(.76f),body,new Vector3(side,0,.35f),seed,volume);
                    }
                }
            }

            if(style.Path==AspectBranch.Eclipse)
                EclipseLocks(style,part,poll,crest,wide,back,rank,scale,volume);
            if(plume)
                ManePlumes(style,part,poll,crest,wide,rank,scale,volume,flow,curl);

            // A ribbon has width and depth. Thin wisps separate from each
            // crest and twist around it, even in an end-on or overhead view.
            float reach=(4.16f+2.79f*rank)*length*scale*(1+.21f*flow);
            int ribbons=stage switch {1=>1,2=>3,3=>6,4=>11,5=>21,_=>0};
            for(int i=0;i<ribbons;i++)
            {
                int family=(i+1)%3;
                float seed=i*2.39996f;
                float band=family-1;
                float trail=reach*(.96f+.064f*Cos(seed*4.6f)-.073f*band);
                float size=(i<3?.415f:i<9?.205f:.041f)*volume*Sqrt(length);
                float phase=band*1.07f+.51f*Sin(2*seed);
                Vector3 Wisp(float u)
                {
                    float emerge=Ease(.01f,.35f,u);
                    float bow=Sin(PI*u);
                    float wave=(.126f+.185f*curl)*Sin(15.3f*u+phase);
                    wave+=.08f*Sin(26*u+seed)+.188f*Cos(7*u+phase*.56f);
                    float y=lift*.591f-drop*.396f*bow+.391f*u+.363f*band*emerge;
                    y+=flare*emerge*(wave+.174f*Sin(2*seed)+.435f*u*u);
                    float x=.11f*Cos(seed)+(.379f*Sin(9.5f*u+phase)+.189f*Cos(seed*2))*emerge;
                    var p=poll+new Vector3(x,y,u*trail);
                    p.y=Max(size+.29f,p.y);
                    return p;
                }
                int from=mesh.Count;
                float bias=(i+.5f)/21;
                mesh.Tube(Wisp,t=>new Vector2(1,.57f)*(size*Pow(Clamp01(Sin(PI*t)),.73f)*(1.16f-.36f*t)),
                    t=>PolarLight(.67f*t+phase*.33f+bias*.21f),t=>new Skin(head,body,Ease(0,.192f,t)),
                    Finish.Petal,60,i<3?12:i<9?9:6,Vector3.up,.043f);
                float sway=(.119f+.134f*length)*flare;
                DetailRange(from,Detail.Aurora,phase,sway);
                if(i>=3 || stage<3)continue;
                int edge=mesh.Count;
                mesh.Tube(t=>Wisp(t)+Vector3.up*(size*.79f*Sin(PI*t)),t=>Vector2.one*(.019f*Sin(t*PI)),
                    t=>Mix(PolarLight(phase+t),Color.white,.35f),t=>new Skin(head,body,Ease(0,.192f,t)),
                    Finish.Petal,55,5);
                DetailRange(edge,Detail.AuroraEdge,phase,sway);
                if(stage<5)continue;
                for(int j=0;j<14;j++)
                {
                    float t=.29f+j*.052f;
                    var p=Wisp(t);
                    float k=seed+j*2.4f;
                    var mount=new AspectMount(part,body,p+new Vector3(.23f*Cos(k),.29f*Sin(3*k),0),
                        1,1,k);
                    Spark(mount,mount.Root,.041f+.032f*Sin(k),PolarLight(phase+t),k,.41f);
                }
            }
            // Below a low shoulder, roll long free ends backward as they
            // approach the ground. Include the fine secondary tips, whose
            // curves can travel below their parent's centre line.
            if(style.Stage>0)
            {
                for(int i=first;i<mesh.Count;i++)
                {
                    var p=mesh.Position(i);
                    float hem=.27f+.073f*Max(0,p.z-poll.z);
                    float margin=p.y-hem;
                    if(margin>=.27f)continue;
                    p.y=hem+.27f*Exp(margin/.27f-1);
                    p.z+=.36f*(.27f-margin);
                    mesh.SetPosition(i,p);
                }
            }
            Bud(part,first,poll+Vector3.up*crest);
        }
    }
}
