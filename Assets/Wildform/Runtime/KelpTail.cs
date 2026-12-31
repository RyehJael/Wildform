using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        List<(int first,int end,int source)> kelpSockets;

        // Orchard turns the fork into the growing end of a kelp stem. New
        // short pinnae open near the split. Older blades stream from the dock.
        void KelpTrain(TailArt art,float rank,float length)
        {
            kelpSockets=new();
            int pairs=2+RoundToInt(2*rank)+art.Step/2;
            float power=art.Power;
            float grown=Ease(.04f,.97f,power);
            float scale=Min(1.68f,Pow(length/5.85f,.64f))*(.65f+.35f*rank);
            float sail=scale*(.23f+.77f*grown);
            int Index(int ring,int lane)=>tailStart+(ring-1)*BodySides+lane;
            Vector3 At(int i)=>Shaped?Reshape(mesh.Position(i)):mesh.Position(i);
            Skin Bind(int i)
            {
                var w=mesh.WeightAt(i);
                return new Skin(w.boneIndex0,w.boneIndex1,w.weight1);
            }

            // Sample actual skinned meridians. Each socket inherits the
            // weights of its own ring, including the blend into the hinge.
            for(int j=0;j<pairs;j++)
            for(int sign=-1;sign<=1;sign+=2)
            {
                float f=j/(pairs-1f);
                float station=.055f+.78f*f+(sign>0?.037f:0);
                int ring=Clamp(RoundToInt(station*TailRings),1,TailRings);
                float phase=2.34f*j+.84f*sign;
                int meridian=sign>0?BodySides/4:BodySides*3/4;
                int root=Index(ring,meridian);
                var rim=At(root);
                var other=At(Index(ring,BodySides-meridian));
                var outward=(rim-other).normalized;
                var along=sign*Vector3.Cross(Vector3.right,outward).normalized;
                var side=Vector3.Cross(outward,along);
                var origin=Vector3.Lerp(rim,other,.22f);
                float size=sail*(1-.66f*Pow(f,1.21f))*(.97f+.084f*Cos(phase));
                float opening=size*(sign==1?1.27f:1.11f);
                if(sign<0 && HasLegs)opening=Min(opening,Max(.085f,origin.y-.23f));
                float reach=size*(sign>0?2.11f:2.48f);
                float tilt=.15f*Sin(phase);
                var axis=outward+tilt*side;
                // Sweep the blade out from its sheath. The curled terminal
                // tongue reverses direction after it clears the broad lip.
                var first=origin+axis*(opening*.32f)+along*(reach*.37f);
                var shoulder=origin+axis*(opening*(.86f+.17f*Cos(phase)))+along*(reach*.46f);
                var tip=origin+axis*(opening*(.93f+.13f*Sin(phase)))+along*(reach*.86f);
                var fold=side*(.172f*size*Cos(phase));
                var turn=tip+along*(.151f*reach)+axis*(opening*.123f);
                var curl=turn+axis*(opening*.187f)-along*(reach*.041f);
                Vector3 Leaf(float t)
                {
                    float u=Clamp01(t/.79f);
                    var blade=Curve(origin,first,shoulder,tip,u);
                    float ripple=Sin(PI*u)*(.136f*Sin(6.9f*u+phase)+.085f*Cos(9*u));
                    if(t>.79f)
                        blade=Curve(tip,tip+.13f*(tip-shoulder),turn,curl,(t-.79f)/.21f);
                    return blade+fold*Sin(PI*t*1.36f)+axis*opening*ripple;
                }
                var bind=Bind(root);
                float width=size*(sign>0?.36f:.418f);
                int start=KelpBlade(Leaf,_=>bind,axis,width,phase,power,.73f*(1-grown),42,24);
                DetailRange(start,Detail.TideFilm,phase,.104f*size);
                if(art.Step>=3)
                {
                    // Smaller green blades clasp the stipe and continue the
                    // woven outline into the lower edge of each golden leaf.
                    var cuff=origin+along*(reach*.52f)+axis*(opening*.37f);
                    Vector3 Sheath(float t)=>Curve(origin,origin+axis*(opening*.27f),
                        cuff-along*(reach*.17f)-axis*(opening*.18f),cuff,t)+side*(size*.12f*Sin(PI*t));
                    int petiole=KelpBlade(Sheath,_=>bind,axis,.49f*width,phase+.7f,power,.76f,24,18);
                    DetailRange(petiole,Detail.Cuticle,phase,.045f*size);
                }
                kelpSockets.Add((start,mesh.Count,root));
                RecordBud(Trait.ForkedTail,start,origin);

                if(art.Step<2 || j==pairs-1)continue;
                // Small translucent air sacs grow on fine stalks in each bay.
                int count=art.Step>=4 && sign>0?2:1;
                for(int n=0;n<count;n++)
                {
                    int source=Index(ring+RoundToInt(.049f*TailRings),meridian+(n==0?8:-8));
                    var p=Vector3.Lerp(At(source),other,.077f);
                    float bulb=scale*(.46f+.54f*grown)*(1-.57f*f)*(n==0?1:.65f);
                    var q=p+bulb*(along*(n==0?.78f:.49f)+outward*(n==0?.49f:.414f)
                        +side*(n==0?-.227f:.195f));
                    int bud=KelpPearl(p,q,.093f*bulb,Bind(source),phase+n);
                    DetailRange(bud,Detail.Cuticle,phase+n);
                    kelpSockets.Add((bud,mesh.Count,source));
                    RecordBud(Trait.ForkedTail,bud,p);
                }
            }

        }

        // The two growing tips uncurl in different planes. Keep the fluke
        // hinge and all seven links, so these fingers roll in the stroke too.
        void KelpVane(TailArt art,Vector3 origin,int side,float span,float mature,float curl)
        {
            float power=art.Power;
            float open=Ease(.06f,.97f,power);
            float size=span*(1-.32f*open);
            var bloom=ForkFamily(Aspect.Bloom);
            Vector3 Axis(float t)
            {
                var bud=bloom.At(t,curl);
                var start=new Vector3(side*bud.x,bud.y,.161f*t*t);
                float turn=(.69f+.19f*mature+.18f*curl)*t*PI;
                float spread=(.4f+.19f*mature)*t;
                var tip=new Vector3(side*spread*(.53f+.48f*Sin(turn)),
                    1.09f*t+.18f*Sin(turn)-.094f*curl*t*t,
                    .264f*t+(.18f+.54f*side)*t*Cos(turn+.16f)+.16f*Sin(PI*t));
                return origin+size*Vector3.Lerp(start,tip,open);
            }
            int first=side<0?1:1+ForkLinks;
            int parent=foilRays[0];
            for(int j=0;j<ForkLinks;j++)
                parent=foilRays[first+j]=Joint((side>0?"Port":"Starboard")+" fluke "+j,Axis(j/(float)ForkLinks),parent);
            Skin Bind(float t)
            {
                float at=Clamp01(t)*ForkLinks;
                int k=Min(ForkLinks-1,(int)at);
                return new Skin(k==0?foilRays[0]:foilRays[first+k-1],foilRays[first+k],at-k);
            }
            int stem=mesh.Count;
            mesh.Tube(Axis,t=>Vector2.one*(size*(.036f+.018f*(1-open))*(1-t*t)),
                t=>Mix(Hex(0x07383b),Hex(0xffcf49),t*t),Bind,Finish.Enamel,48,10);
            DetailRange(stem,Detail.Cuticle,.5f*side);
            int lip=KelpBlade(Axis,Bind,Vector3.forward,size*Lerp(.256f,.065f,open),side,power,1-open);
            DetailRange(lip,Detail.TideFilm,side*.23f);
            int count=FloorToInt((1+3*mature)*power);
            for(int i=0;i<count;i++)
            {
                float root=.078f+.159f*i;
                var seed=Axis(root);
                var along=(Axis(root+.025f)-seed).normalized;
                var outwards=Vector3.Cross(along,Vector3.right)*side;
                var axis=(along+outwards*.74f).normalized;
                float grow=(.37f-.034f*i)*size*power;
                Vector3 Blade(float t)=>seed+grow*(axis*t+outwards*(.23f*t*t+.13f*Sin(PI*t)));
                int leaf=KelpBlade(Blade,_=>Bind(root),outwards,.145f*grow,2.17f*i+side,power,.14f,22,16);
                DetailRange(leaf,Detail.TideFilm,.77f*i+.32f*side,.061f*grow);
            }
            for(int i=stem;i<mesh.Count;i++)
            {
                var offset=mesh.Position(i)-origin;
                forkSize.x=Max(forkSize.x,Abs(offset.x));
                forkSize.y=Max(forkSize.y,offset.y);
            }
        }
    }
}
