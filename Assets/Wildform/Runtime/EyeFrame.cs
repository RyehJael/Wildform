using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The eye socket is a local coordinate system. Lids, markings and
        // enchanted lashes are laid out in that plane and follow the blink.
        void EyeFrame(Trait part,float side,int joint,Vector3 center,Quaternion rot,Vector2 size,
            float depth,bool angular,float tilt)
        {
            int stage=genes[part];
            float r=Min(size.x,size.y);
            var x=rot*Vector3.right*side;
            var y=rot*Vector3.up;
            var z=rot*Vector3.back;
            var dark=Mix(Mouth,Colors.Ink,.47f);
            var rim=Mix(Colors.Iris,Colors.Belly,.4f);
            Vector3 At(float a,float radius=1.06f)
            {
                float u=Cos(a),v=Sin(a);
                float contour=angular?1-.52f*u*u:1;
                return center+radius*(x*(size.x*u)+y*(size.y*(v*contour+side*u*tilt)))+z*(depth*.24f);
            }
            void Lid(float a,float b,float w,float q,Color dye,Finish finish=Finish.Velvet)
            {
                mesh.Tube(t=>At(Lerp(a,b,t),q),t=>new Vector2(1,.78f)*(r*w*Pow(Clamp01(Sin(t*PI)),.59f)),
                    _=>dye,_=>joint,finish,21,6,z);
            }
            void Mark(float a,float w,float h,Color tint)
            {
                mesh.Oval(At(a,1.29f),new Vector3(w,h,.058f)*r,tint,joint,Finish.Enamel,rot,7,5);
            }
            if(stage>=2)
            {
                switch(part)
                {
                    case Trait.SlitEyes:
                    case Trait.KeenEyes:
                    {
                        bool slit=part==Trait.SlitEyes;
                        Lid(-.21f,2.82f,slit?.17f:.21f,1.08f,dark);
                        if(stage>=3)Lid(-2.81f,-.31f,.091f,1.06f,slit?rim:Gold);
                        if(stage>=4)
                        {
                            var end=At(0)+r*(x*(slit?.57f:.43f)+y*(slit?.42f:.21f));
                            mesh.Tube(t=>Curve(At(.55f),At(.09f,1.32f),end,t),
                                t=>new Vector2(.126f,.103f)*(r*(1-t*t)),_=>dark,_=>joint,Finish.Velvet,10,6);
                        }
                        if(stage>=5)
                            for(int n=0;n<3;n++)Mark(-.43f-.29f*n,.094f-.013f*n,.12f-.018f*n,slit?rim:Gold);
                        break;
                    }
                    case Trait.BeadEyes:
                        Lid(-2.81f,.16f,.134f,1.065f,rim);
                        if(stage>=3)Lid(.37f,2.81f,.197f,1.114f,dark);
                        if(stage>=4)Lid(-2.1f,-.153f,.103f,1.257f,Gold,Finish.Enamel);
                        if(stage>=5){Mark(.19f,.193f,.17f,rim);Mark(.68f,.113f,.093f,rim);}
                        break;
                    case Trait.FacetEyes:
                        for(int j=0;j<stage*2;j++)
                        {
                            float angle=j*PI/(stage);
                            var p=At(angle,1.14f);
                            var facing=rot*Quaternion.Euler(0,0,side*angle*Rad2Deg);
                            mesh.Oval(p,r*new Vector3(stage==5?.22f:.146f,.21f,.123f),
                                Mix(rim,dark,.71f),joint,Finish.Velvet,facing,5,4,dark);
                            if(stage>=4)mesh.Oval(p+z*(r*.108f),r*Vector3.one*.044f,rim,joint,Finish.Enamel,rot,5,4);
                        }
                        break;
                    case Trait.MysticEyes:
                        if(stage>=4)Lid(-2.83f,-.31f,.077f,1.389f,Gold,Finish.Gold);
                        if(stage>=5)for(int i=0;i<5;i++)Mark(-2.67f+.566f*i,.081f,.106f,i%2==0?Gold:rim);
                        break;
                    case Trait.ManyEyes:
                        if(stage>=3)Lid(-2.47f,-.83f,.076f,1.08f,rim);
                        break;
                }
            }

            int level=genes.AspectRank(part);
            if(level<2)return;
            var path=genes.AspectBranchOf(part);
            var a=genes.AspectOf(part);
            int rank=genes.AspectBranchRank(part);
            // On the eye, echo the material of the branch in a fringe of
            // tapered lashes. The centre stays clear even on a tiny bead.
            var m=new AspectMount(part,joint,At(.18f),r,(int)side,.31f);
            if(path==AspectBranch.None)
            {
                RootAspect(m,a,level);
                return;
            }
            var ink=Deep(a);
            var hot=Light(a);
            if(rank>=2)
                Filament(m,t=>At(.113f+1.62f*t,1.115f)+z*r*.057f,.044f,Mid(a),hot,Detail.Orbit,17);
            int count=rank switch {1=>1,2=>2,3=>3,_=>4};
            for(int i=0;i<count;i++)
            {
                float t=i/(float)count;
                float turn=.173f+t*1.21f;
                var p=At(turn);
                float k=2.39996f*i;
                var outwards=(x*Cos(turn)+y*Sin(turn)).normalized;
                var tip=p+r*(outwards*(.7f-.23f*t)+y*.327f+x*.293f+z*.15f);
                var bend=p+r*(outwards*.555f+x*.16f);
                Vector3 Lash(float u)=>Curve(p,bend,tip,u);
                switch(path)
                {
                    case AspectBranch.Phoenix:
                        Blade(m,Lash,y,.154f,.066f,Hex(0xe72a41),hot,Detail.Plume,k,.024f);
                        if(rank>=3)Streak(m,Lash(.34f),tip+.167f*r*y,.026f,hot,Detail.Flame,k);
                        break;
                    case AspectBranch.Caldera:
                        Shard(m,p,tip,.123f,Hex(0x170e20),Hex(0x973335),Detail.Coal,k,5,.79f);
                        Orb(m,tip,.066f,hot,Detail.Magma,k);
                        break;
                    case AspectBranch.Glacier:
                        Shard(m,p,tip,.137f,ink,hot,Detail.Prism,k,6,.58f);
                        break;
                    case AspectBranch.Snowfall:
                        Filament(m,Lash,.033f,ink,hot,Detail.Snow,10,k);
                        for(int j=0;j<3;j++)
                        {
                            var ray=r*.217f*(x*Cos(j*PI/3)+y*Sin(j*PI/3));
                            Streak(m,tip-ray,tip+ray,.027f,hot,Detail.Snow,k);
                        }
                        break;
                    case AspectBranch.Orchard:
                        Blade(m,Lash,y,.142f,.067f,ink,Hex(0xaef685),Detail.Sap,k);
                        if(i%2==0)Flower(m,Lash(.52f),.359f,k,rank);
                        break;
                    case AspectBranch.Briar:
                        Filament(m,Lash,.113f,ink,Hex(0x113f26),Detail.Sap,10,k);
                        Shard(m,Lash(.71f),tip-y*r*.284f,.087f,ink,hot,Detail.Sap,k);
                        break;
                    case AspectBranch.Tempest:
                        Blade(m,Lash,y,.213f,.104f,ink,hot,Detail.Gale,k,.072f);
                        Filament(m,Lash,.034f,Mid(a),hot,Detail.Orbit,12,k);
                        break;
                    case AspectBranch.Lightning:
                        Flash(m,p,tip,k,rank>=3);
                        break;
                    case AspectBranch.Aurora:
                        Blade(m,u=>Lash(u)+r*(x*1.62f*u+y*.223f*Sin(9*u+k)),y,.26f,.108f,
                            PolarLight(t),PolarLight(t+.47f),Detail.Aurora,k,.171f,21);
                        break;
                    case AspectBranch.Eclipse:
                        var moon=Lash(.51f);
                        Orb(m,moon,.17f,ink,Detail.Umbra,k,0,11);
                        Halo(m,moon,x*.179f,y*.179f,.021f,hot,k,0,2*PI,Detail.Night);
                        break;
                    case AspectBranch.Daybreak:
                        Blade(m,Lash,y,.113f,.062f,Mid(a),hot,Detail.Solar,k);
                        break;
                    case AspectBranch.Starfall:
                        var drop=At(-.216f-1.27f*t);
                        var pendant=drop-y*r*(.79f-.53f*t);
                        Streak(m,drop,pendant,.023f,hot,Detail.Solar,k);
                        Spark(m,pendant,.16f,hot,k);
                        break;
                }
                if(rank>=4 && path!=AspectBranch.Starfall)Spark(m,tip,.103f,hot,k);
                if(rank==5 && i%2==0)
                {
                    // A small echo by the lower lid finishes the ornament
                    // without occluding vision or stretching across a blink.
                    var cheek=At(-.416f-1.23f*t,1.29f)+z*r*.22f;
                    switch(path)
                    {
                        case AspectBranch.Orchard: Flower(m,cheek,.183f,k,1);break;
                        case AspectBranch.Caldera: case AspectBranch.Briar: case AspectBranch.Starfall:
                            Orb(m,cheek,.073f,hot,Detail.Dew,k,.374f);break;
                        case AspectBranch.Phoenix: case AspectBranch.Daybreak:
                            Orb(m,tip,.036f,hot,Detail.Cinder,k,.31f);break;
                        case AspectBranch.Glacier: case AspectBranch.Snowfall:
                            Shard(m,cheek,cheek-y*.37f*r,.069f,ink,hot,Detail.Prism,k,4,.58f);break;
                        case AspectBranch.Lightning: Flash(m,cheek,cheek+r*(.48f*x-.47f*y),k,false);break;
                        case AspectBranch.Eclipse:
                            Orb(m,cheek,.103f,ink,Detail.Umbra,k,0,11);
                            Halo(m,cheek,x*.208f,y*.067f+z*.044f,.023f,hot,k);break;
                        default:
                            Blade(m,s=>cheek+r*(x*.72f*s-y*.211f*Sin(PI*s)),y,.146f,.072f,hot,Mid(a),Detail.Gale,k,.05f);
                            break;
                    }
                }
            }
            if(rank>=5)
            {
                Filament(m,t=>At(-2.74f+2.81f*t,1.157f),.056f,Mid(a),hot,Detail.Orbit,22);
                for(int j=0;j<4;j++)Spark(m,At(-2.31f+.593f*j,1.21f),.123f,hot,.57f*j);
            }
        }
    }
}
