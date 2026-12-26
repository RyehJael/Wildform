using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        int[] armedHinges;

        // Follow the shaft frame through each socket. The lance has a leading
        // pair of points and a shorter pair of guards, the spiked club a fan
        // of progressively more upright teeth. Directions are out, up, aft.
        void ArmedBarb(TailArt art,bool spear,int row,int side,float station,
            Vector3 axis,Vector3 normal,Vector3 at,Skin skin,float span,float radius,
            Func<float,Vector3> oldPath,Func<float,Vector2> oldSize)
        {
            int k=row*4+(side>0?2:0);
            // Keep both weights of the socket as the shaft bends.
            armedHinges[k]=Joint("Barb "+k,at,skin.A);
            armedHinges[k+1]=Joint("Barb "+(k+1),at,skin.B);
            var joint=new Skin(armedHinges[k],armedHinges[k+1],skin.T);
            var up=Vector3.Cross(axis,Vector3.right).normalized;
            var outer=side*Vector3.Cross(up,axis);
            float j=row;
            float s=art.Strength*(.36f+.64f*Ease(.94f-art.Strength,1.31f-.81f*art.Strength,station));
            float b=art.At(station);
            float seed=Repeat(.29f*j+.12f*side,1);
            Vector3 Path(float v)
            {
                float f=Sin(PI*v),wave=Sin(2*PI*v);
                float lift=.11f+j*.24f;
                float bolt=Ease(.32f,.63f,v);
                Vector3 Aim(float x,float y,float z)=>new Vector3(x,y,z)*v;
                // Guard and point pull apart to expose the fork, or fold
                // inward into the cutting edge of a single spearhead.
                var parent=spear ? art.Family switch {
                    Aspect.Fire =>Aim(.43f+.39f*j,.72f-.21f*j,1.41f-.87f*j)+new Vector3(.18f*f,-.13f*wave,0),
                    Aspect.Frost=>Aim(.14f+.59f*j,.17f+.28f*j,1.62f-1.34f*j),
                    Aspect.Bloom=>Aim(.21f+.7f*j,.26f+.41f*j,1.24f-1.44f*j)+new Vector3(.33f*f,0,.21f*f*j),
                    Aspect.Storm=>Aim(.48f+.26f*j,.48f*side+.32f*j,1.38f-.71f*j)+new Vector3(0,.17f*side*wave,0),
                    Aspect.Moon =>Aim(.13f+.39f*j,.42f+.47f*j,1.26f-.59f*j)+new Vector3(.54f*f,-.19f*f,0),
                    _           =>Aim(.33f+.72f*j,.09f+.38f*j,1.51f-1.53f*j)+new Vector3(.09f*f,0,0)
                } : art.Family switch {
                    Aspect.Fire =>Aim(.77f-.17f*j,.91f+.17f*j,.63f-.31f*j)+new Vector3(.19f*f,0,.12f*wave),
                    Aspect.Frost=>Aim(1.39f-.28f*j,lift+.21f*j,.17f-.19f*j),
                    Aspect.Bloom=>Aim(1.21f-.26f*j,.39f+.17f*j,.79f-.36f*j)+new Vector3(0,.36f*f,-.11f*f),
                    Aspect.Storm=>Aim(.79f-.08f*j,lift+.35f*side,1.14f-.24f*j)+new Vector3(.21f*f,side*.12f*wave,0),
                    Aspect.Moon =>Aim(.61f-.14f*j,.7f+.17f*j,1.01f-.35f*j)+new Vector3(.54f*f,-.22f*f,-.16f*f),
                    _           =>Aim(1.12f-.32f*j,lift+.27f*j,.89f-.81f*j)
                };
                var special=spear ? art.Path switch {
                    AspectBranch.Phoenix =>Aim(.44f+.16f*j,.39f+j,1.89f-1.14f*j)+new Vector3(.28f*f,-.14f*wave,0),
                    AspectBranch.Caldera =>Aim(.28f+.81f*j,.16f+.13f*j,1.17f-1.53f*j)+new Vector3(.14f*f,0,.13f*j*f),
                    AspectBranch.Glacier =>Aim(.31f+.21f*j,-.19f+1.19f*j,1.89f-.86f*j),
                    AspectBranch.Snowfall=>Aim(.76f+.29f*j,-.32f+.68f*j,1.04f-.51f*j)+new Vector3(0,.37f*f,.11f*f),
                    AspectBranch.Orchard =>Aim(.53f+.39f*j,.69f-1.16f*j,1.42f-1.06f*j)+new Vector3(.39f*f,-.21f*f,0),
                    AspectBranch.Briar   =>Aim(.64f+.08f*j,.2f+j*.46f,1.14f-1.92f*j)+new Vector3(-.16f*f+.44f*f*j,0,.26f*f),
                    AspectBranch.Tempest =>Aim(.15f+.59f*j,-.46f*side+.33f*j,1.7f-.62f*j)+new Vector3(.44f*f,.41f*f*side,0),
                    AspectBranch.Lightning=>Aim(.68f+.44f*j,.31f+j*.51f,1.73f-1.54f*j)-new Vector3(.31f*bolt,.23f*bolt,0),
                    AspectBranch.Aurora  =>Aim(.57f+.28f*j,.68f-.94f*j,1.78f-.36f*j)+new Vector3(.27f*f,.21f*wave,0),
                    AspectBranch.Eclipse =>Aim(.01f+.27f*j,.09f+.63f*j,1.07f-1.69f*j)+new Vector3(.68f*f,.22f*f,.28f*f*j),
                    AspectBranch.Daybreak=>Aim(.15f+1.09f*j,.49f+.21f*j,1.62f-1.36f*j)+new Vector3(.29f*f,-.19f*f,0),
                    AspectBranch.Starfall=>Aim(.21f+.16f*j,-.25f+.46f*j,2.03f-.68f*j)+new Vector3(.11f*f,.21f*j*f,0),
                    _=>parent
                } : art.Path switch {
                    AspectBranch.Phoenix =>Aim(.51f-.14f*j,1.18f+.13f*j,1.31f-.52f*j)+new Vector3(.38f*f,-.09f*wave,.18f*wave),
                    AspectBranch.Caldera =>Aim(.99f-.21f*j,lift+.09f,.24f-.33f*j),
                    AspectBranch.Glacier =>Aim(1.13f-.37f*j,.68f+.46f*j,.45f-.39f*j),
                    AspectBranch.Snowfall=>Aim(1.07f-.23f*j,-.23f+.38f*j,.71f-.42f*j)+new Vector3(0,.34f*f,0),
                    AspectBranch.Orchard =>Aim(.81f-.23f*j,.94f+.11f*j,.96f-.61f*j)+new Vector3(.39f*f,-.23f*f,0),
                    AspectBranch.Briar   =>Aim(1.06f-.22f*j,lift+.18f,-.48f-.18f*j)+new Vector3(.18f*f,.16f*f,.44f*f),
                    AspectBranch.Tempest =>Aim(.39f-.05f*j,lift-.48f*side,1.44f-.11f*j)+new Vector3(.43f*f,.37f*f*side,0),
                    AspectBranch.Lightning=>Aim(1.52f-.33f*j,lift+.31f*j,.91f-.52f*j)-new Vector3(.21f*bolt,.08f*bolt,.31f*bolt),
                    AspectBranch.Aurora  =>Aim(.93f-.26f*j,.51f+.22f*j,1.57f-.21f*j)+new Vector3(.2f*f,.22f*wave,0),
                    AspectBranch.Eclipse =>Aim(.21f-.08f*j,.62f+.11f*j,.94f-.69f*j)+new Vector3(.81f*f,.29f*f,0),
                    AspectBranch.Daybreak=>Aim(1.34f-.38f*j,lift+.21f*j,.68f-.49f*j)+new Vector3(-.27f*f,.29f*f,0),
                    AspectBranch.Starfall=>Aim(.83f-.21f*j,lift+.08f,1.74f-.43f*j)+new Vector3(.24f*f,0,0),
                    _=>parent
                };
                var d=Vector3.Lerp(parent,special,b);
                var basePoint=at-normal*(radius*.97f*(1-Ease(0,.32f,v)));
                return Vector3.Lerp(oldPath(v),basePoint+span*(outer*d.x+up*d.y+axis*d.z),s);
            }

            Vector2 Size(float v)
            {
                float leaf=Sin(PI*v),taper=1-v;
                float block=1-Ease(.56f,1,v);
                float petal=Sqrt(taper)*(.91f+1.1f*v);
                float lip=Ease(.1f,.44f,v);
                var parent=art.Family switch {
                    Aspect.Fire =>new Vector2(1.4f*taper+.32f*Sin(3*PI*v)*leaf,.66f*taper),
                    Aspect.Frost=>new Vector2(1.14f-.59f*v,.9f-v*.4f)*Min(1,3*taper),
                    Aspect.Bloom=>new Vector2(1.1f*taper+.88f*leaf,.58f*taper),
                    Aspect.Storm=>new Vector2(taper+.69f*leaf,.81f*taper),
                    Aspect.Moon =>new Vector2(taper+.48f*leaf,.61f*taper),
                    _           =>new Vector2(1.31f*taper+.62f*lip*taper,.5f*taper)
                };
                var profile=art.Path switch {
                    AspectBranch.Phoenix =>new Vector2(1.12f*taper+.83f*leaf,.43f*taper),
                    AspectBranch.Caldera =>new Vector2(1.23f,.89f)*block,
                    AspectBranch.Glacier =>new Vector2(1.27f+.34f*lip,.78f)*Min(1,2.77f*taper),
                    AspectBranch.Snowfall=>new Vector2(1.11f,.74f)*Pow(1-v*v,.74f),
                    AspectBranch.Orchard =>new Vector2(1.43f*petal,.64f*Sqrt(taper)),
                    AspectBranch.Briar   =>new Vector2(1.59f*taper*taper,.83f*taper),
                    AspectBranch.Tempest =>new Vector2(petal,.41f*Sqrt(taper)),
                    AspectBranch.Lightning=>new Vector2(taper+.62f*leaf*Ease(.42f,.12f,Abs(v-.45f)),.61f*taper),
                    AspectBranch.Aurora  =>new Vector2(1.11f*petal,.31f*taper),
                    AspectBranch.Eclipse =>new Vector2(taper+.22f*leaf,.67f*taper),
                    AspectBranch.Daybreak=>new Vector2(taper+1.32f*leaf,.39f*taper),
                    AspectBranch.Starfall=>new Vector2(1.27f*taper,.87f*taper)*(.73f+.41f*lip),
                    _=>parent
                };
                var shape=radius*Vector2.Lerp(parent,profile,b);
                // Keep a load-bearing rib visible even in profile, with
                // lighter guards at the base of the terminal blades.
                if(spear)shape+=radius*leaf*(row==0?1:.62f)*new Vector2(.49f,.38f);
                return Vector2.Lerp(oldSize(v),shape,s*Ease(.01f,.22f,v));
            }

            Color Paint(float v,float a)
            {
                float glint=Pow(Abs(Cos(2*a)),10);
                float relief=.13f*glint+.14f*art.Wave(v)*Sin(PI*v);
                float channel=Pow(Abs(Sin(a)),12)*Sin(PI*v);
                float edge=Lerp(.15f,.46f,b)*channel;
                var color=art.Paint(.13f+.71f*v+relief+edge);
                return Mix(Mix(Colors.Ink,Colors.Belly,v),color,.17f+.83f*Ease(.95f-s,1.13f-s,v));
            }
            const int rings=38;
            int first=mesh.Count;
            int facets=art.Family==Aspect.Frost?8:16;
            mesh.Tube(Path,Size,_=>art.Ink,_=>joint,Finish.Enamel,rings,facets,axis,.043f*s,Paint);
            DetailRange(first,Detail.TailBlade,seed,0,station,Min(1,station+.13f));
            PolarLine(first,rings,facets,seed,.056f);
        }

        // Scute relief, pitch, sweep and shoulder fullness. A row is a
        // latitude of the hammer, starting at its pole. Distribute the mass
        // of the strike around its cheeks, leaving the ventral side low.
        static Vector4 ClubFacet(TailArt art,float t,float arc,int row)
        {
            float top=Max(0,Sin(arc)),side=Abs(Cos(arc)),edge=Pow(side,5);
            float collar=Ease(.93f,.73f,t);
            float flank=Cos(arc);
            float scroll=Sin(3*arc+row*1.61f);
            float tooth=.5f+.5f*Cos(4*arc+row*PI);
            float rim=row==1 || row==2?1:0;
            var family=art.Family switch {
                Aspect.Fire =>new Vector4(.18f+1.71f*top+side*tooth,1.18f*collar+.59f,flank,-.41f),
                Aspect.Frost=>new Vector4(-.41f+3.14f*edge*rim+.37f*top,-.12f*collar,0,-.18f),
                Aspect.Bloom=>new Vector4(.12f+.9f*tooth+.66f*top,2.21f*collar,.52f,-.21f),
                Aspect.Storm=>new Vector4(.18f+1.72f*rim*(.63f+.37f*scroll),.52f,1.81f,-.34f),
                Aspect.Moon =>new Vector4(-.39f+2.61f*edge*collar,1.71f*side*collar,2.93f*flank,-.36f),
                _           =>new Vector4(-.32f+(.69f+2.42f*tooth)*(row==1?1.34f:.28f),.31f-1.74f*collar,0,-.59f)
            };
            var branch=art.Path switch {
                AspectBranch.Phoenix  =>new Vector4(.19f+3.14f*top+side*rim,1.74f+2.76f*collar,1.62f*flank,-.71f),
                AspectBranch.Caldera  =>new Vector4(-.61f+.61f*rim+edge*(1.18f+.44f*tooth),-.96f*collar,0,.07f),
                AspectBranch.Glacier  =>new Vector4(.43f+(1+2.12f*top)*tooth+.89f*edge,.81f*rim,0,-.2f),
                AspectBranch.Snowfall =>new Vector4(-.61f+1.51f*top+.21f*side,.52f*rim,-.27f*flank,.36f),
                AspectBranch.Orchard  =>new Vector4(.47f+1.66f*collar+.93f*top,2.79f*collar,1.18f,.02f),
                AspectBranch.Briar    =>new Vector4(.38f+2.82f*tooth,-2.41f*collar,.57f*scroll,-.84f),
                AspectBranch.Tempest  =>new Vector4(.25f+2.06f*collar+.89f*scroll,2.16f*collar,3.52f,-.41f),
                AspectBranch.Lightning=>new Vector4(-.18f+3.81f*tooth*rim,1.42f*scroll,-1.74f*scroll,-.81f),
                AspectBranch.Aurora   =>new Vector4(.16f+1.52f*top+.72f*side,1.77f+.74f*scroll,.91f*flank,-.27f),
                AspectBranch.Eclipse  =>new Vector4(.29f+2.23f*edge+top*rim,2.83f*collar-1.21f,2.42f*flank,-.64f),
                AspectBranch.Daybreak =>new Vector4(.27f+2.74f*rim*(.26f+.74f*top),1.17f*collar,1.16f*flank,-.18f),
                AspectBranch.Starfall =>new Vector4(.12f+1.35f*rim*tooth,-2.6f*collar-.62f,.35f,-.52f),
                _=>family
            };
            var shape=Vector4.Lerp(family,branch,art.At(t));
            shape.w*=art.Strength;
            return shape;
        }

        Vector3 ArmoredArc(TailArt art,Vector3 p,Vector3 seat,float length,float t)
        {
            // Keep the club and spearhead rigid. Put the bend into the
            // counterweight before them, or arch the spines into a crest.
            bool club=Has(Branch.ClubTail),spear=Has(Branch.SpearTail);
            float flex=club?.63f:spear?.79f:.93f;
            float bow=t<flex?Sin(PI*t/flex)*Sin(PI*t/flex):0;
            float reach=t*t*(2-t);
            Vector3 Carry(float rise,float bend,float bank)=>
                new Vector3(bank*(reach-.81f*bow*t),rise*reach+bend*t*bow,0);
            var parent=art.Family switch {
                Aspect.Fire =>Carry(.21f,-.17f,.04f),
                Aspect.Frost=>Carry(-.03f,.13f,0),
                Aspect.Bloom=>Carry(.12f,-.21f,-.17f),
                Aspect.Storm=>Carry(.03f,.14f,.21f),
                Aspect.Moon =>Carry(.24f,.09f,-.09f),
                _           =>Carry(.08f,.22f,.03f)
            };
            var branch=art.Path switch {
                AspectBranch.Phoenix  =>Carry(.32f,-.29f,.11f),
                AspectBranch.Caldera  =>club?Carry(-.19f,.205f,.055f):Carry(-.08f,.16f,-.05f),
                AspectBranch.Glacier  =>Carry(.12f,.08f,0),
                AspectBranch.Snowfall =>club?Carry(.294f,-.117f,-.09f):Carry(-.12f,.24f,.09f),
                AspectBranch.Orchard  =>Carry(.16f,.11f,-.15f),
                AspectBranch.Briar    =>Carry(.08f,-.18f,.23f),
                AspectBranch.Tempest  =>Carry(.2f,-.16f,-.24f),
                AspectBranch.Lightning=>Carry(.11f,.18f,0),
                AspectBranch.Aurora   =>Carry(.19f,-.24f,.13f),
                AspectBranch.Eclipse  =>Carry(.04f,.21f,-.23f),
                AspectBranch.Daybreak =>Carry(.27f,.09f,-.04f),
                AspectBranch.Starfall =>Carry(-.06f,.25f,.19f),
                _=>parent
            };
            var delta=Vector3.Lerp(parent,branch,art.At(t));
            float weight=club?.62f:spear?.92f:1;
            // Ease into the clearance limit. A hard stop here puts a
            // corner in the shaft and turns the guards at the last joint.
            if(delta.y<0)
            {
                float room=Max(.01f,.34f*seat.y/length);
                delta.y/=Sqrt(1+delta.y*delta.y/(room*room));
            }
            return p+length*weight*art.Strength*delta;
        }

        Vector2 ArmoredSize(TailArt art,Vector2 size,float t)
        {
            // A hammer can be broad and flat, tall and cleaving, shouldered
            // in front or behind. Keep its flexor clear. On the other two,
            // support each socket with a corresponding knuckle of the shaft.
            bool club=Has(Branch.ClubTail),spear=Has(Branch.SpearTail);
            float rear=Ease(.68f,.94f,t);
            float ridge=1-Abs(2*rear-1);
            float ring=.5f+.5f*Cos(2*PI*(t-(spear?.933f:.876f))/(spear?.132f:.166f));
            var parent=art.Family switch {
                Aspect.Fire =>new Vector2(.88f+.19f*rear,1.36f-.21f*rear),
                Aspect.Frost=>new Vector2(1.38f-.22f*rear,.75f),
                Aspect.Bloom=>new Vector2(.69f+.59f*rear,.89f+rear*.61f),
                Aspect.Storm=>new Vector2(.95f+.23f*ridge,1.21f-.38f*rear),
                Aspect.Moon =>new Vector2(1.32f-.51f*rear,.61f+.28f*rear),
                _           =>new Vector2(.89f+.49f*ridge,.81f+.37f*ridge)
            };
            var branch=art.Path switch {
                AspectBranch.Phoenix  =>new Vector2(.74f+.19f*ridge,1.43f-.49f*rear),
                AspectBranch.Caldera  =>club?new Vector2(1.61f+.19f*rear,.57f):new Vector2(1.39f+.13f*rear,.84f),
                AspectBranch.Glacier  =>new Vector2(1.04f,1.59f-.46f*rear),
                AspectBranch.Snowfall =>new Vector2(.91f,1.44f+.21f*rear),
                AspectBranch.Orchard  =>new Vector2(1.23f-.43f*rear,1.35f-.53f*rear),
                AspectBranch.Briar    =>new Vector2(.82f,.83f+.23f*ridge),
                AspectBranch.Tempest  =>new Vector2(1.41f-.81f*rear,.74f+.25f*ridge),
                AspectBranch.Lightning=>new Vector2(.57f+.27f*ridge,1.59f-.57f*rear),
                AspectBranch.Aurora   =>new Vector2(.93f-.22f*rear,.82f+.09f*ridge),
                AspectBranch.Eclipse  =>new Vector2(1.52f-.68f*rear,.67f+.12f*rear),
                AspectBranch.Daybreak =>new Vector2(.89f+.29f*rear,1.32f+.24f*ridge),
                AspectBranch.Starfall =>new Vector2(.83f+.37f*rear,.82f+.26f*rear),
                _=>parent
            };
            var cut=Vector2.Lerp(parent,branch,art.At(t));
            if(!club)cut*=spear?.86f+.32f*ring:.86f+.23f*ring;
            return Vector2.Scale(size,Vector2.Lerp(Vector2.one,cut,art.Strength*Ease(.39f,.68f,t)));
        }

        // A hammer is swung from the hips and rolls onto its heavy cheek.
        // A spear aims with the last part of the shaft, and draws back just
        // before a thrust. A thagomizer flares laterally on the backswing.
        void PoseArmored(float time,float travel,float u,ref float pitch,ref float wag,ref float roll)
        {
            var art=tailArt;
            bool club=Has(Branch.ClubTail),spear=Has(Branch.SpearTail);
            float s=art.Strength,b=art.At(u);
            float clock=time*(club?.82f:spear?1.13f:1);
            float lag=(club?1.47f:spear?3.2f:2.25f)*u;
            float Pulse(float angle,int sharpness)=>Pow(.5f+.5f*Sin(angle),sharpness);
            // Each action has a pitch, sweep and bank. The fourth component
            // drives the opening of the two rows of cutting edges.
            Vector4 Action(float phase)
            {
                float slow=.92f*clock-phase;
                float wave=1.81f*clock-phase;
                float flick=4.1f*clock-phase;
                float catchBeat=Pulse(wave,6);
                float gust=Sin(wave+.84f*Sin(slow));
                float glow=Sin(flick+.63f*Sin(wave));
                float drop=Pulse(slow-.53f,4);
                float strike=Pulse(wave,22)-.53f*Pulse(wave+.7f,7);
                var family=art.Family switch {
                    Aspect.Fire =>new Vector4(-2.6f*catchBeat+.74f*glow,1.33f*gust,1.67f*glow,7.2f*glow),
                    Aspect.Frost=>new Vector4(-.77f*Sin(slow),1.16f*Cos(slow),1.11f*drop,2.81f*drop),
                    Aspect.Bloom=>new Vector4(-1.81f*Sin(slow),1.43f*Cos(slow),2.74f*gust,8.2f*Sin(slow)),
                    Aspect.Storm=>new Vector4(1.26f*glow,3.51f*gust,4.37f*Cos(wave),8.41f*gust),
                    Aspect.Moon =>new Vector4(-1.87f*Cos(slow),2.45f*Sin(slow),3*Sin(slow+.74f),6.81f*Cos(slow)),
                    _           =>new Vector4(-2.73f*drop,1.67f*Sin(wave),1.81f*Sin(slow),9.1f*drop)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix  =>new Vector4(-3.47f*catchBeat+.9f*Cos(wave),2.61f*Sin(slow),3*glow,12*Sin(wave)),
                    AspectBranch.Caldera  =>new Vector4(2.64f*strike,1.12f*Sin(slow),-2.87f*drop,3*strike),
                    AspectBranch.Glacier  =>new Vector4(-1.73f*drop,1.9f*Clamp(2*Sin(slow),-1,1),.63f*Cos(slow),-2*drop),
                    AspectBranch.Snowfall =>new Vector4(1.74f*Sin(slow),1.33f*gust,4.22f*Sin(slow),5*Cos(slow)),
                    AspectBranch.Orchard  =>new Vector4(-1.51f*drop,2.84f*Cos(slow),1.82f*Sin(wave),11*(2*drop-.77f)),
                    AspectBranch.Briar    =>new Vector4(2*strike,-3.51f*catchBeat,2.13f*gust,-11*strike),
                    AspectBranch.Tempest  =>new Vector4(2.48f*Sin(wave),3.15f*Cos(wave),6.28f*gust,9.81f*Cos(wave)),
                    AspectBranch.Lightning=>new Vector4(-2.7f*strike,4.1f*strike,2.17f*glow*catchBeat,11.7f*strike),
                    AspectBranch.Aurora   =>new Vector4(2.38f*Sin(slow),2.72f*Cos(slow*.82f),3.87f*gust,8*Sin(slow+.56f*gust)),
                    AspectBranch.Eclipse  =>new Vector4(2.37f*drop,-2.74f*Sin(slow),4.43f*Cos(slow),10*Sin(slow)-5*catchBeat),
                    AspectBranch.Daybreak =>new Vector4(-2.4f*Sin(slow),1.21f*Cos(wave),3.41f*drop,9.63f*Sin(slow)),
                    AspectBranch.Starfall =>new Vector4(3.42f*strike,2.87f*Sin(slow),-4.37f*catchBeat,-10*catchBeat),
                    _=>family
                };
                return Vector4.Lerp(family,path,b);
            }
            var move=Action(lag);
            float force=s*(1+.29f*travel);
            float flex=club?1-Ease(.37f,.77f,u):spear?1-.81f*Ease(.72f,.99f,u):1-.46f*u;
            float brace=1-s*(club?.63f:spear?.58f:.4f);
            pitch=pitch*brace+move.x*force*flex;
            wag=wag*brace+move.y*force*flex*(club?1.56f:spear?.72f:1.43f);
            roll+=move.z*force*(club?1.82f*flex:spear?.68f:1.19f);
            if(u<.999f || armedHinges==null)return;
            // Fire draws the teeth upward, petals unfurl from the center,
            // and opposing currents cant the two banks in the same direction.
            // A spear's guards counter the movement of its leading points.
            float gustSide=art.Family==Aspect.Storm?Lerp(.61f,
                art.Path==AspectBranch.Tempest?1:.15f,b):0;
            float grasp=art.Path is AspectBranch.Eclipse or AspectBranch.Briar?b:0;
            for(int pair=0;pair<armedHinges.Length;pair+=4)
            {
                int row=pair/4;
                var tooth=Action(lag-row*.74f);
                float open=tooth.w*force;
                float lift=art.Family==Aspect.Fire?.67f:art.Family==Aspect.Bloom?.14f:.31f;
                float yaw=spear?(row==0?.56f:-.87f):-.61f;
                float bank=spear?.32f:.82f;
                if(art.Family==Aspect.Bloom)yaw*=1.26f;
                yaw=Lerp(yaw,spear?(row==0?.76f:-1):.87f,grasp);
                for(int k=pair;k<pair+4;k+=2)
                {
                    float side=k==pair?-1:1;
                    var turn=Quaternion.Euler(-lift*open,side*yaw*open,
                        Lerp(side,1,gustSide)*bank*open);
                    bones[armedHinges[k]].localRotation=turn;
                    bones[armedHinges[k+1]].localRotation=turn;
                }
            }
        }
    }
}
