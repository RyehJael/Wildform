using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int featherFold=-1, featherStart;
        List<Vector3> foldedPoints;
        Vector3[] featherDelta,featherNormals;

        // Use the same feathers, pigment and skin weights in both poses.
        // Build the resting surface once, in the fitted torso's coordinates.
        sealed class FoldedWing
        {
            const int Along=30, Around=14;
            readonly Vector3[,] flank=new Vector3[Along+1,Around+1];
            readonly Creature owner;
            readonly int side;
            readonly float hover, loft;
            int Next=>owner.featherStart+owner.foldedPoints.Count;

            public FoldedWing(Creature animal,int sign,Vector3 seat,float scale,int first)
            {
                owner=animal;
                side=sign;
                if(owner.foldedPoints==null)
                {
                    owner.foldedPoints=new List<Vector3>(70000);
                    owner.featherStart=first;
                }
                hover=animal.L(Branch.HoverWings);
                float rank=animal.wingMaturity;
                float display=animal.wingDisplay;
                float overlap=Sqrt(animal.genes.Scale(Proportion.Wingspan))-1;
                float primaries=Sqrt(animal.genes.Scale(Modifier.FeatherLength))-1;
                overlap+=primaries*.66f;
                float start=Max(.099f,seat.z-.21f*scale);
                float room=Max(.35f,animal.TailJoin()-start);
                float reach=.596f+.26f*animal.L(Branch.SoaringWings)+.56f*hover;
                if(!animal.Has(Trait.PlumeTail))reach+=.177f*display;
                if(animal.Has(Trait.SpiritTails))reach=-.24f;
                // Longer primaries overlap when folded. Leave the brush
                // fan's clearance intact as the stack becomes deeper.
                if(!animal.Has(Trait.SpiritTails))reach+=.43f*overlap;
                float length=Min((2.89f+.54f*hover+.22f*display+.64f*overlap)*scale,room+reach*scale)*(.57f+.43f*rank);
                if(animal.genes.HasChanges(Modifier.Wingspan) && overlap<0)
                    length*=1+.79f*overlap;
                float arc=Min(length,room*.48f);
                float clearance=animal.HasSlot(Slot.Tail)?.50f*animal.width+.07f:.225f;
                bool hips=animal.HasLegs && !animal.Has(Trait.Stilts);
                float lift=hips?.232f:-.064f-.259f*hover;
                bool ridge=animal.Has(Trait.Shell)||animal.Has(Trait.DorsalFin)||animal.Has(Trait.Plates)||
                    animal.Has(Trait.Quills)||animal.Has(Trait.VeilFins);
                float top=ridge?.72f:1.35f;
                float bottom=hips?-.004f:-.408f;
                float shoulder=animal.L(Branch.KnuckleWalk);
                bottom+=.524f*shoulder;
                lift+=.398f*shoulder;
                float spread=(.54f+.46f*rank)*(1-.29f*hover);
                spread*=Pow(animal.genes.Scale(Modifier.WingWidth),.28f);
                float coat=.024f+.086f*animal.L(Trait.Feathers);
                loft=(.55f+.45f*rank)*(1-.16f*hover)*(1+.073f*display+.24f*overlap);

                // Follow the chest, then let the primaries slide past the
                // narrowing rump on a tangent instead of curling under it.
                for(int j=0;j<=Along;j++)
                {
                    float along=j/(float)Along;
                    float z=start+length*along;
                    float glide=InverseLerp(arc,length,z-start);
                    float station=Min(z,start+arc);
                    float mid=Lerp(top,bottom,.46f);
                    float center=mid-.096f*along-.185f*hover;
                    float span=spread*(1-.12f*glide);
                    var axis=animal.Reshape(new Vector3(0,animal.AxisY(station),station));
                    float support=0,hipWidth=0;
                    if(hips && z>station)
                    {
                        // Carry the long flight feathers over the pelvis.
                        float hipZ=Min(z,start+.89f*room);
                        hipWidth=sign*animal.Reshape(animal.Surface(hipZ,sign>0?0:PI)).x;
                        support=Ease(arc,room*.67f,z-start)*(1-Ease(.80f*room,length,z-start));
                    }
                    for(int k=0;k<=Around;k++)
                    {
                        float across=k/(float)Around*1.4f-.2f;
                        float a=center+span*(.46f-across)*(top-bottom);
                        var p=animal.Reshape(animal.Surface(station,sign>0?a:PI-a));
                        p.x=Lerp(p.x,axis.x+sign*clearance,Pow(glide,1.55f));
                        p.y=Lerp(p.y,Max(.25f,axis.y+lift+(.56f-across)*.72f),glide);
                        float wrap=.205f*(1-Ease(.05f,.68f,across));
                        p.x+=sign*support*Max(0,hipWidth-sign*p.x+.074f-wrap);
                        p.z=z;
                        float pad=coat*(1-.68f*glide);
                        flank[j,k]=p+pad*new Vector3(sign*Cos(a),Sin(a),0);
                    }
                }
                // Smooth over the changes of slope at the shoulder and pelvis.
                for(int pass=0;pass<5;pass++)
                for(int k=0;k<=Around;k++)
                {
                    Vector3 prev=flank[0,k];
                    for(int j=1;j<Along;j++)
                    {
                        var here=flank[j,k];
                        flank[j,k]=(prev+2*here+flank[j+1,k])*.25f;
                        prev=here;
                    }
                }
                // The upper arm is nested beneath the shoulder cap. Include
                // both duplicated end rings of the capped leading tube.
                const int cap=WingArmSides+1;
                int end=owner.mesh.Count-2*cap;
                for(int v=first;v<owner.mesh.Count;v++)
                {
                    var uv=owner.mesh.Parameters(v);
                    float t=uv.w;
                    if(v>=end)
                    {
                        t=v<end+cap?1:0;
                        int j=(v-end)%cap;
                        if(j<WingArmSides)uv=owner.mesh.Parameters((t>0?end-WingArmSides:first)+j);
                    }
                    owner.foldedPoints.Add(Point(.06f+.29f*Sin(PI*t),.27f+.38f*t+.12f*uv.x,-.063f+.04f*uv.y));
                }
            }

            Vector3 Point(float u,float v,float height)
            {
                // The wrist forms a rounded leading edge in front of the
                // broad secondaries, with no exposed quill roots.
                v=Lerp(.41f,v,.73f+.27f*Ease(0,.24f,u));
                float x=Clamp01(u)*Along, y=Clamp01((v+.2f)/1.4f)*Around;
                int i=Min((int)x,Along-1),j=Min((int)y,Around-1);
                var a=Vector3.Lerp(flank[i,j],flank[i+1,j],x-i);
                var b=Vector3.Lerp(flank[i,j+1],flank[i+1,j+1],x-i);
                var n=Vector3.Cross(Vector3.forward,b-a).normalized*side;
                return Vector3.Lerp(a,b,y-j)+n*(height*loft);
            }

            // Stack the vanes from the back down towards the belly. Short
            // shoulder feathers cover the roots of the next row like tiles.
            void Vane(float from,float to,float upper,float lower,float width,float depth,float bow,
                Func<float,Vector3> shaft=null,Vector3 across=default,float size=0)
            {
                var mesh=owner.mesh;
                var origin=shaft==null?default:shaft(0);
                var axis=shaft==null?default:shaft(1)-origin;
                var wide=Vector3.ProjectOnPlane(across,axis).normalized;
                var normal=Vector3.Cross(axis,wide).normalized;
                for(int i=Next;i<mesh.Count;i++)
                {
                    var uv=mesh.Parameters(i);
                    float t=uv.w,x=uv.x,y=uv.y;
                    if(shaft==null)
                    {
                        float taper=Pow(Clamp01(Sin(PI*t)),.38f);
                        x*=taper;
                        y*=taper;
                    }
                    else
                    {
                        // A magical vane can include a flame, a vein or a
                        // filament. Carry the entire relief with its shaft.
                        var p=mesh.Position(i)-origin;
                        t=Vector3.Dot(p,axis)/Max(.001f,axis.sqrMagnitude);
                        x=Vector3.Dot(p,wide)/size;
                        y=Vector3.Dot(p,normal)*5/size;
                        if(t>.78f)t=.78f+.31f*(1-Exp(-3.23f*(t-.78f)));
                    }
                    float u=Lerp(from,to,t);
                    float v=Lerp(upper,lower,t)+bow*Sin(PI*t)+x*width;
                    float h=depth*(.44f+.56f*Sin(2.36f*t))-.015f*upper+.032f*side*y+.021f*x;
                    owner.foldedPoints.Add(Point(u,v,h));
                }
            }

            public void Coverts(int row,float u,int face)
            {
                float rounded=Pow(2*u-1,2);
                float start=.015f+.082f*rounded+.044f*(2-row);
                float end=start+(.316f-.063f*row-.11f*u*u+.017f*Sin(31*u))*(1-.39f*hover);
                Vane(start,end,.049f+.549f*u,.039f+.751f*u,.091f,
                    face>0?.141f+.013f*row:.012f,.03f);
            }

            public void Marginals(int row,float u)
            {
                float start=.081f*Pow(2*u-1,2)+.018f*row;
                Vane(start,start+.161f+.038f*row-.041f*u+.013f*Cos(27*u),.17f+.42f*u,.105f+.615f*u,.081f,
                    .175f-.014f*row,-.018f);
            }

            public void Flight(int row,float u,Func<float,Vector3> shaft=null,Vector3 across=default,float size=0)
            {
                float hand=Clamp01((u-.42f)/.58f);
                float start=.041f+.088f*Pow(2*u-1,2);
                float end=row switch
                {
                    0=>.637f+.356f*hand+.052f*Sin(PI*u),
                    1=>.622f+.071f*Sin(PI*u)-.242f*u,
                    2=>.481f+.062f*Sin(PI*u)-.175f*u,
                    _=>.38f+.069f*Sin(PI*u)-.165f*u
                };
                end=Lerp(end,row==0?.48f+.515f*hand:.406f-.061f*row,hover);
                end+=.018f*Sin(41*u+row)-.045f*Ease(.943f,1,u);
                if(row>3)end=Max(start+.063f,end-.016f*(row-3));
                if(row==0 && owner.genes.HasChanges(Modifier.WingSweep))
                    end+=.0047f*hand*owner.genes[Modifier.WingSweep];
                float lower=row==0?.037f+1.056f*u-.218f*hand:.036f+.88f*u;
                // The innermost secondaries tuck beneath the scapulars
                // where the upper back falls away behind the shoulder.
                float tuck=1-Ease(0,.39f,u);
                lower+=(.145f+.05f*hover)*tuck;
                end-=(.036f+.054f*hover)*tuck;
                float width=row==0?.077f:.102f;
                Vane(start,end,.098f+.796f*u,lower,width,.077f+.025f*row,.048f,shaft,across,size);
            }
        }

        void PrepareFeatherFold()
        {
            var points=model.vertices;
            var normals=model.normals;
            var bounds=model.bounds;
            featherDelta=new Vector3[mesh.Count];
            for(int j=0;j<foldedPoints.Count;j++)
            {
                int i=featherStart+j;
                featherDelta[i]=foldedPoints[j]-points[i];
                points[i]=foldedPoints[j];
            }
            model.vertices=points;
            model.RecalculateNormals();
            featherNormals=model.normals;
            for(int i=0;i<points.Length;i++)
            {
                points[i]=mesh.Position(i);
                if(i>=featherStart && i<featherStart+foldedPoints.Count)featherNormals[i]-=normals[i];
                else featherNormals[i]=Vector3.zero;
            }
            model.vertices=points;
            model.normals=normals;
            model.bounds=bounds;
            foldedPoints=null;
        }
    }
}
