using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        Color Bone => Mix(Colors.Belly,Colors.Glow,.22f);
        Color Gold => Mix(Hex(0xf2ae47), Colors.Glow,.33f);
        Color Mouth => Mix(Hex(0x351d32), Colors.Ink,.19f);


        int tongueJoint;
        int[] satelliteEyes;

        Vector3 Cheek(float x, float y, float offset = 0) => Front(x*width,y*height,offset);

        void AnimateHead(float breath, float stride, float bite, float look)
        {
            if(coilBones!=null) UnrollFeeder(bite,breath,stride);
            if(bellJoint!=0)
                bones[bellJoint].localRotation=Quaternion.Euler(3*breath-6*stride+7*bite,0,3*stride+5*look);
            // Long pinnae can brush a raked crown during a strong listening
            // pose. Keep their twitch within the remaining angular clearance.
            if ((Has(Trait.SweptHorns) || Has(Trait.PlumeCrest)) &&
                (Has(Trait.LongEars) || Has(Trait.Ears) || Has(Trait.TuftEars)))
                foreach (int ear in ears)
                    bones[ear].localRotation=Quaternion.Slerp(Quaternion.identity,bones[ear].localRotation,.238f);
            if (tongueJoint!=0)
            {
                float flick=Pow(Clamp01(Cos(age*2.3f)),4);
                bones[tongueJoint].localRotation=Quaternion.Euler(
                    3*breath+flick*10*Sin(32*age),stride*2+6*Sin(5*age),0);
                bones[tongueJoint].localScale=new Vector3(1,1,.71f+.25f*flick+.32f*bite);
            }
            if (satelliteEyes!=null)
                for (int i=0;i<satelliteEyes.Length;i++)
                {
                    // The outer lids close a little faster, but the whole
                    // cluster follows the same blink and defensive squint.
                    float open=bones[eyes[i%2]].localScale.y;
                    open=Max(.066f,open-(.31f-.11f*(i/2))*open*(1-open));
                    bones[satelliteEyes[i]].localScale=new Vector3(1,open,1);
                }
            if (Has(Trait.Maw) || longJaw || Has(Trait.ForkedTongue))
                bones[jaw].localRotation=Quaternion.Euler((VentralBite?-11.7f:longJaw?-8.49f:-6)*bite-.48f*breath,0,0);
            if(Has(Branch.SpearBeak))bones[jaw].localRotation=Quaternion.Euler(-8*bite-.23f*breath,0,0);
            void Sway(int[] joints,bool antenna)
            {
                for (int i=0;i<joints.Length;i++)
                {
                    if (joints[i]==0) continue;
                    float sway=Sin(age*3.2f+i*.52f);
                    bones[joints[i]].localRotation=Quaternion.Euler(
                        3*sway+2*stride,2*breath,(1+i%2)*sway+2*look);
                    if(antenna && lures[i]!=0)
                        bones[lures[i]].localRotation=Quaternion.Euler(
                            7*Sin(age*3.2f+i*.52f-.94f)-5*stride,0,3*breath-4*sway);
                }
            }
            if(Has(Trait.Feelers))Sway(antennaJoints,true);
            if(Has(Trait.PlumeCrest))Sway(crownJoints,false);
        }

        const float GrazingEyeScale=1.511f;
        static float BeadWidth(float rank)=>.106f-.044f*rank;

        void Face()
        {
            if(baleen>0)
            {
                WhaleFeatures();
                if(!HasMouthpiece && (!HasSlot(Slot.Eyes) || Has(Trait.BeadEyes)))
                {
                    WhaleEyes();
                    return;
                }
            }
            if(Has(Branch.OctopusMantle) && Has(Trait.SlitEyes) && !HasMouthpiece)
            {
                OctopusFace();
                return;
            }
            Trait? style=genes.Equipped(Slot.Eyes);
            float ape=L(Branch.ApeMuzzle);
            float rank=style.HasValue?L(style.Value):0;
            bool many=style==Trait.ManyEyes;
            if(many) satelliteEyes=new int[2*(genes[Modifier.EyePairs]-1)];
            float spacing=.409f;
            bool broadBite=Has(Branch.ArmoredJaw) || Has(Branch.SaberFangs);
            if (Has(Trait.Snout)) spacing=.463f;
            if (Has(Trait.Maw)) spacing=style==Trait.BeadEyes?.64f:.47f;
            if (Has(Trait.ForkedTongue)) spacing=.473f+.16f*L(Trait.DiamondHead);
            if (Has(Trait.Trunk)) spacing=.511f+.065f*L(Trait.DomedHead);
            if (Has(Trait.Beak)) spacing=.505f;
            if (Has(Trait.ButtonSnout)) spacing=.465f;
            if (Has(Trait.Coil)) spacing=.552f;
            if (broadBite) spacing=.505f;
            float eyeLine=Has(Trait.Maw)?.147f:Has(Trait.Snout)?.152f:.098f;
            if(broadBite || Has(Trait.Trunk) || Has(Trait.Beak))eyeLine=.177f;
            if(Has(Trait.ButtonSnout))eyeLine=.153f;
            if(Has(Trait.Tusks)&&(style==Trait.FacetEyes||style==Trait.MysticEyes))
                eyeLine=Max(eyeLine,.181f);
            // Reserve a clean cheek margin around each lens, even on broad jaws.
            for (int i=0;i<2;i++)
            {
                int s=2*i-1;
                float x=s*(many?spacing*.77f+.025f:spacing);
                float y=eyeLine+(style==Trait.KeenEyes?.057f:0);
                // A narrow, sloping wedge carries the side lenses along
                // the upper rim of the cheek, clear of the pointed snout.
                if(many)y+=.148f*L(Trait.WedgeHead);
                if(many && (Has(Trait.Trunk) || Has(Trait.ArmCrown) || Has(Trait.Beak) || longJaw))y=.314f;
                Vector2 size=style switch {
                    Trait.SlitEyes => new(.155f+.035f*rank,.104f+.058f*rank),
                    Trait.KeenEyes => new(.14f+.055f*rank,.127f+.021f*rank),
                    Trait.BeadEyes => new(BeadWidth(rank),.126f-.05f*rank),
                    Trait.FacetEyes=> new(.157f+.049f*rank,.18f+.066f*rank),
                    Trait.MysticEyes=> new(.139f+.021f*rank,.155f+.022f*rank),
                    Trait.ManyEyes=> new(.125f-.01f*rank,.141f-.012f*rank),
                    _ => new(.151f,.183f)
                };
                // Place the eyes on the orbital plane, behind the nasal bridge.
                // Predatory eyes face forward, grazers and swimmers look laterally.
                if(hasProfile && !many)
                {
                    float orbit=Has(Trait.Maw)?.758f:Has(Trait.Trunk)?.773f:Has(Trait.ArmCrown)?.863f:
                        Has(Trait.ReefHead)?.722f:
                        Has(Trait.EquineHead)?.771f:Has(Trait.Beak)?.704f:Has(Trait.ForkedTongue)?.747f:
                        longJaw?.707f:spacing;
                    if(HasSlot(Slot.Ears))
                        orbit=Min(orbit,style==Trait.FacetEyes||style==Trait.MysticEyes?.569f:.749f);
                    x=s*Lerp(spacing,orbit,Clamp01(.44f+.81f*headRank));
                    if(Has(Trait.EquineHead)) y=.159f;
                    if(Has(Trait.Trunk))y=-.039f;
                    if(Has(Trait.Beak))y=.119f;
                    if(Has(Branch.SpearBeak))y=.211f;
                    if(Has(Trait.Maw))y=.067f;
                    if(longBite>0)
                    {
                        x=s*(HasSlot(Slot.Ears)?.561f:.661f);
                        y=.557f;
                    }
                    if(Has(Trait.ForkedTongue))y=.23f;
                    if(Has(Trait.ArmCrown))y=.061f;
                    float scale=Has(Trait.ArmCrown)?(HasSlot(Slot.Ears)?1.141f:1.43f):Has(Trait.Maw)?.968f:Has(Trait.Trunk)?1.137f:
                        Has(Trait.EquineHead)?(style==Trait.BeadEyes?GrazingEyeScale:.985f):Has(Trait.ForkedTongue)?.887f:Has(Trait.Beak)?.937f:.928f;
                    // Large lateral lenses and a broad muzzle share the
                    // cheeks. Raise and narrow the orbit before either grows.
                    if((style==Trait.MysticEyes || style==Trait.FacetEyes) && HasMouthpiece)
                    {
                        x=s*.558f;
                        y=.264f;
                        scale=Min(scale,.794f);
                    }
                    if(Has(Trait.RoundEars) || (Has(Trait.EquineHead) && HasSlot(Slot.Ears) && !Has(Trait.ArmCrown) && style!=Trait.BeadEyes))
                        x=s*Min(Abs(x),.629f);
                    if(CrowdedTemples && !Has(Trait.ArmCrown))
                    {
                        // Short skulls and thick cheeks leave less depth
                        // between the back of the brow and the pinna.
                        float room=Ease(.52f,.97f,skullDepth/Max(1,skullWidth));
                        x=s*Min(Abs(x),.569f+.106f*room);
                    }
                    size*=scale;
                    if(Has(Trait.ReefHead) && !HasMouthpiece)
                    {
                        y+=.083f*headRank;
                        if(style==null)size=Vector2.one*(.157f+.031f*headRank);
                    }
                    if(Has(Trait.Coil) && style==Trait.FacetEyes)size*=1.63f+.174f*L(Trait.Segmented);
                    if(longBite>0)size*=1.076f;
                    if(Has(Trait.EquineHead)||Has(Trait.DomedHead))size.y*=.816f;
                    if(Has(Trait.ForkedTongue))size.y*=1.189f;
                    if(Has(Trait.ArmCrown) && style==Trait.KeenEyes)size.y*=1.213f;
                    if(felineRank>0 && style==Trait.KeenEyes)
                    {
                        x=Lerp(x,s*.436f,felineRank);
                        y=Lerp(y,.318f,felineRank);
                        size=Vector2.Scale(size,new Vector2(1-.032f*felineRank,1-.239f*felineRank));
                    }
                    if(ape>0 && style==Trait.KeenEyes)
                    {
                        x=Lerp(x,s*.306f,ape);
                        y=Lerp(y,.286f,ape);
                        size=Vector2.Scale(size,new Vector2(1-.241f*ape,1-.437f*ape));
                    }
                }
                size*=1+.08f*L(Trait.Bulk);
                if(!many && style==Trait.SlitEyes)size*=1+.138f*L(Trait.DiamondHead);
                if(style==Trait.BeadEyes)size.y*=1-.212f*L(Trait.DomedHead);
                if(style==Trait.FacetEyes && HasMouthpiece)
                    size*=.882f;
                int first=mesh.Count;
                PlaceEyes(ref x,ref y,ref size);
                // A folded orchid hood tightens the opening around the
                // corners. Keep the glass, lids and brow on the same ellipse.
                if(OrchidLip && (style==Trait.SlitEyes || style==Trait.KeenEyes))
                    size.y*=1-.43f*new SurfaceArt(genes,Trait.Beak).Power;
                int lens=eyes[i]=Lens(x,y,size,style,rank);
                if (many) BrowEyes(i,x,y,rank);
                else if(style==Trait.MysticEyes)
                {
                    // A raised gilt orbital and a free-standing brow gem.
                    var pos=pivots[lens];
                    var rot=LensRotation(pos,y);
                    float radius=size.x*1.22f;
                    if(rank>=.4f)mesh.Tube(t=>pos+rot*new Vector3(radius*Cos(2*PI*t),1.13f*radius*Sin(2*PI*t),.012f),
                        _=>Vector2.one*(.009f+.004f*rank),_=>Gold,_=>lens,Finish.Gold,48,8,Vector3.forward);
                    if(rank>=.6f)mesh.Oval(Cheek(x*.768f,y+.329f,.022f),new Vector3(.041f,.074f,.035f)*(1+.32f*rank),
                        Colors.Glow,head,Finish.Enamel,rot,6,5,Colors.Accent);
                }
                else if(felineRank>0 && style==Trait.KeenEyes)
                    FelineOrbit(s,y,size,lens);
                else if(ape>0 && style==Trait.KeenEyes)
                    ApeOrbit(s,y,size,lens);
                else if(hasProfile && style!=Trait.FacetEyes)
                    OrbitRidge(s,x,y,size,lens);
                else if(style!=Trait.BeadEyes && style!=Trait.FacetEyes)
                {
                    bool fierce=style==Trait.KeenEyes||style==Trait.SlitEyes;
                    float span=fierce?.272f:.164f;
                    float rise=fierce?.098f:.0f;
                    float liftBrow=fierce?.157f:.329f;
                    float thick=fierce?.025f+.016f*rank:.019f;
                    mesh.Tube(t=>Cheek(x+s*(t-.56f)*span,
                            y+liftBrow+.029f*Sin(t*PI)+rise*t-.029f*t,.014f),
                        t=>Vector2.one*(thick*Pow(Clamp01(Sin(t*PI)),.5f)),
                        _=>fierce ? Mix(Mouth,Colors.Ink,.49f) : Mix(Colors.Ink,Colors.Base,.23f),
                        _=>head,Finish.Velvet,18,10,Vector3.up);
                }
                if(!many && style!=Trait.MysticEyes && hasProfile)
                {
                    Vector3 seat=pivots[lens];
                    float scale=Sqrt(skullWidth*skullHeight);
                    if(Has(Trait.Maw)) scale*=1.18f;
                    Mount(first,seat,SurfaceTurn(seat,LensRotation(seat,y)),Vector3.one*scale);
                }
                if(style.HasValue)Bud(style.Value,first,pivots[lens]);
            }
            if(Has(Trait.ReefHead)) ReefFace();
            if(longBite>0) LongMandible();
            else if(felineRank>0) FelineMuzzle();
            else if(ape>0) ApeMuzzle(ape);
            else if(longJaw) NasalDetails();
            else if((!HasMouthpiece && !Has(Trait.ReefHead) && !Has(Branch.OctopusMantle) && baleen==0) || Has(Trait.Fangs)) Smile();
        }

        // The first two extra pairs of sockets wrap the
        // temples, the next arc over the primary lenses, and the smallest
        // sit above the bridge of the nose, clear of the crown's base.
        void BrowEyes(int side,float x,float y,float rank)
        {
            float spread=Abs(x)-.34f;
            bool highBridge=Has(Trait.Trunk) || Has(Trait.ArmCrown) || (Has(Trait.Fangs) && longJaw);
            float bridge=highBridge ? .479f : y+.128f;
            float brow=highBridge ? .658f : y+.375f;
            for(int pair=0;pair<satelliteEyes.Length/2;pair++)
            {
                (float u,float v,float radius)=pair switch
                {
                    0 => (.576f+.78f*spread, y+.078f, .09f),
                    1 when satelliteEyes.Length==4 && !highBridge =>
                        (.753f+.48f*spread, y+.137f, .088f),
                    1 => (.487f+.68f*spread, y+.256f, .073f),
                    2 => (.266f+.54f*spread, y+.293f, .069f),
                    3 => (.109f+.13f*spread, bridge, .062f),
                    4 => (.086f, brow, .058f),
                    // Continue around the temple, then arc back to the centre.
                    5 => (.713f+.43f*spread, y+.151f, .067f),
                    6 => (.621f+.24f*spread, y+.343f, .060f),
                    7 => (.424f+.17f*spread, y+.451f, .056f),
                    8 => (.242f+.13f*spread, y+.488f, .051f),
                    9 => (.084f, brow+.154f, .044f),
                    _ => (.777f+.23f*spread, y-.043f, .048f)
                };
                if(pair>=5 || genes.HasChanges(Modifier.EyeHeight) || genes.HasChanges(Modifier.EyeSpacing))
                {
                    v=Clamp(v,-.48f,.785f);
                    u=Clamp(u,.067f,Sqrt(.934f-v*v));
                }
                float r=radius*(1+.086f*L(Trait.Bulk))*genes.Scale(Modifier.EyeSize);
                int first=mesh.Count;
                var eye=Lens(Sign(x)*u,v,new Vector2(r,r*1.09f*genes.Scale(Modifier.EyeOpening)),Trait.ManyEyes,rank,satellite:true);
                satelliteEyes[2*pair+side]=eye;
                Sprout(Trait.ManyEyes,pair+1,first,pivots[eye]);
            }
        }

        Quaternion LensRotation(Vector3 pos,float y)
        {
            var n=new Vector3(pos.x/(width*width),y/height,pos.z/(nose*nose)).normalized;
            return Quaternion.LookRotation(-n,Vector3.up);
        }

        // The contour and glass are built in lens space. The aperture narrows at
        // its corners for a stalking gaze, while the shader receives a round iris.
        int Lens(float x,float y,Vector2 size,Trait? style,float rank,Vector3? seat=null,bool satellite=false)
        {
            Vector3 pos=seat??Cheek(x,y,.004f);
            var rot=LensRotation(pos,y);
            if(genes.HasChanges(Modifier.EyeTilt))rot*=Quaternion.AngleAxis(Sign(x)*genes[Modifier.EyeTilt]*5,Vector3.forward);
            int joint=Joint("Lens",pos,head);
            bool angular=(style==Trait.SlitEyes||style==Trait.KeenEyes||style==Trait.ManyEyes) && !Has(Trait.ArmCrown)
                && !(mantleRank>0 && style==Trait.SlitEyes && !HasMouthpiece);
            bool faceted=style==Trait.FacetEyes;
            float depth=size.y*(faceted?.626f:.373f);
            float tilt=angular?Sign(x)*(hasProfile?.144f:.212f+.123f*rank):0;
            if(style==Trait.KeenEyes)tilt+=Sign(x)*.174f*felineRank;
            float ape=style==Trait.KeenEyes?L(Branch.ApeMuzzle):0;
            tilt*=1-.6f*ape;
            Color rim=angular?Mix(Colors.Ink,Mouth,.72f):Mix(Colors.Ink,Colors.Base,.39f);
            bool small=style==Trait.ManyEyes && size.x<.1f;
            var aspect=style.HasValue?genes.AspectOf(style.Value):Aspect.None;
            float power=style.HasValue?Power(style.Value):0;
            if(aspect!=Aspect.None)
            {
                // Preserve the blink pivot and the predatory tilt. The bezel
                // follows the contour of the new lens on both sides of the lid.
                size*=1+power*(style==Trait.BeadEyes?.457f:small?.063f:.151f);
                depth*=1+power*(aspect==Aspect.Frost?.51f:.163f);
            }
            int rings=small?14:22;
            int sides=faceted?16:small?24:36;
            for(int pass=0;pass<2;pass++)
            {
                bool glass=pass==1;
                var finish=glass?Finish.Iris:Finish.Velvet;
                for(int i=0;i<=rings;i++)
                {
                    int first=mesh.Count;
                    float latitude=PI*(i/(float)rings-.5f);
                    float r=Max(.0002f,Cos(latitude));
                    for(int j=0;j<sides;j++)
                    {
                        float a=2*PI*j/sides;
                        float u=Cos(a)*r,v=Sin(a)*r;
                        float outer=glass?1:1.13f;
                        if(aspect!=Aspect.None)
                        {
                            float lobe=style switch {
                                Trait.SlitEyes=>.72f,Trait.KeenEyes=>.81f,Trait.BeadEyes=>.91f,
                                Trait.ManyEyes=>.68f,Trait.FacetEyes=>1.12f,_=>1
                            };
                            float shape=aspect switch {
                                Aspect.Fire=>.19f*v*(1-2*u*u)+.052f*Sin(3*a),
                                Aspect.Frost=>.106f*Cos(6*a),
                                Aspect.Bloom=>.133f*Sin(5*a),
                                Aspect.Storm=>.119f*Cos(3*a)*Sign(x),
                                Aspect.Moon=>-.144f*Cos(2*a)+.083f*Sin(a),
                                _=>.098f*Cos(8*a)
                            };
                            outer*=1+power*lobe*shape*r;
                        }
                        float contour=angular?1-.541f*u*u:1;
                        Vector3 local=new(size.x*u*outer,size.y*(v*contour+u*tilt)*outer,
                            depth*(Sin(latitude)*(glass?1:.72f)+(glass?0:.37f)));
                        // Show a wider ring of amber around the small pupil.
                        float iris=1+ape*.436f*(1-r*r);
                        mesh.Point(pos+rot*local,glass?Colors.Iris:rim,joint,finish,
                            u*iris,(angular?v*contour+u*tilt:v)*iris,Sin(latitude));
                    }
                    if (i>0) mesh.Band(first-sides,sides);
                    if (i==0||i==rings) mesh.Pole(first,sides,rot*(i==0 ? Vector3.back : Vector3.forward));
                }
            }
            if(!satellite && style.HasValue)
                EyeFrame(style.Value,Sign(x),joint,pos,rot,size,depth,angular,tilt);
            return joint;
        }

        void OrbitRidge(int side,float x,float y,Vector2 size,int lens)
        {
            Vector3 seat=pivots[lens];
            var rot=LensRotation(seat,y);
            bool raptor=Has(Trait.Beak)||Has(Trait.RidgedHead)||longBite>0;
            bool socket=Has(Trait.ArmCrown);
            Color surrounding=Has(Trait.RaptorFeet)?Colors.Belly:Colors.Base;
            Color crease=Mix(Colors.Ink,Mouth,.49f);
            if(OrchidLip)
            {
                // The lip's dark edge continues around the natural orbital.
                float spread=new SurfaceArt(genes,Trait.Beak).Power;
                surrounding=Mix(surrounding,Hex(0x6b1435),spread);
                crease=Mix(crease,Hex(0x320b22),spread);
                rot*=Quaternion.AngleAxis(side*genes[Modifier.EyeTilt]*5*spread,Vector3.forward);
            }
            for(int i=0;i<2;i++)
            {
                bool upper=i==0;
                float h=upper?1:-1;
                Vector3 Arc(float t)
                {
                    float a=PI*t;
                    return seat+rot*new Vector3(side*size.x*1.104f*-Cos(a),
                        size.y*(1.012f*h*Sin(a)-(raptor?.32f:.127f)*Cos(a)),.006f);
                }
                float w=size.y*(upper && raptor?.492f:.238f);
                mesh.Tube(Arc,t=>new Vector2(w,w*.86f)*Pow(Max(0,Sin(PI*t)),.51f),
                    t=>Mix(crease,surrounding,upper?.738f:.35f),_=>head,Finish.Velvet,23,12,Vector3.forward);
                if(upper && !socket && (!Has(Trait.Maw) || longBite>0) && !Has(Trait.DiamondHead) && !Has(Trait.ReefHead))
                {
                    mesh.Tube(t=>Arc(t)+rot*new Vector3(0,.429f*size.y,.032f),
                        t=>new Vector2(.816f*size.y,.676f*size.y)*Sin(PI*t),
                        _=>surrounding,_=>head,Finish.Satin,22,14,Vector3.forward);
                }
            }
        }

        void Smile()
        {
            float saber=L(Branch.SaberFangs);
            float mature=Ease(.2f,1,L(Trait.Fangs));
            float half = Has(Trait.Fangs) ? .215f+.045f*L(Trait.Fangs)+.126f*mature : .14f;
            if(saber>0)half=.297f+.074f*saber;
            float Smile(float x) => -.163f-.041f*(1-x*x/(half*half));
            mesh.Tube(t=> {
                float x = (t*2-1)*half;
                return Front(x,Smile(x),.014f);
            },t=>Vector2.one*(.021f*Pow(Max(0,Sin(PI*t)),.24f)),
                _=>Mouth,_=>jaw,Finish.Velvet,32,12,Vector3.up);
            if (!Has(Trait.Fangs)) return;
            for (int side = -1; side <= 1; side+=2)
            {
                int s = side;
                float rank = L(Trait.Fangs);
                float x = s*half*.71f;
                var socket = Front(x,Smile(x),.024f);
                int first=mesh.Count;
                if(genes.AspectRank(Trait.Fangs)>0)
                {
                    float span=Min(socket.y-.057f,.124f+.236f*rank+.223f*saber);
                    float widthFang=.059f+.036f*rank;
                    Vector3 Fang(float t)=>Curve(socket+Vector3.up*.024f,
                        socket+new Vector3(s*.073f,-span*.53f,-.132f),
                        socket+new Vector3(-s*.021f,-span,.011f),t);
                    AspectQuill(Trait.Fangs,Fang,_=>head,Vector3.right,widthFang,widthFang,s);
                }
                else if(saber>0) Saber(s,socket,saber);
                else
                {
                    float length = .092f + .22f*rank;
                    mesh.Tube(t=>Curve(socket+Vector3.up*.015f,socket+new Vector3(s*(.018f+.047f*mature),
                            -length*.46f,-.07f-.098f*mature),socket+new Vector3(-s*(.026f+.077f*mature),-length,.014f),t),
                        t=>new Vector2(1,1+.467f*mature)*((.045f+.03f*rank)*Pow(1-t,.69f)),
                        t=>Mix(Mix(Colors.Ink,Bone,.55f),Bone,Ease(0,.27f,t)),_=>head,Finish.Enamel,18,16);
                }
                if(saber==0 && genes[Trait.Fangs]>=2)
                {
                    int n=genes[Trait.Fangs]>=4?2:1;
                    for(int j=0;j<n;j++)
                    {
                        float dx=s*half*(j==0?.342f:.107f);
                        float size=(.416f+mature*.689f)*(j==0?.149f:.091f);
                        var tooth=Front(dx,Smile(dx),.022f);
                        Vector3 Incisor(float t)=>tooth+new Vector3(-.012f*s*t,.012f-size*t,-.037f*Sin(t*PI));
                        if(genes.AspectRank(Trait.Fangs)>0)
                        {
                            float w=.027f+.019f*mature;
                            AspectQuill(Trait.Fangs,Incisor,_=>head,Vector3.right,w,w,s);
                            continue;
                        }
                        mesh.Tube(Incisor,
                            t=>Vector2.one*(.027f+.019f*mature)*Pow(1-t,.694f),
                            t=>Mix(Shade(Bone,.672f),Bone,Ease(.04f,.463f,t)),_=>head,Finish.Enamel,12,10);
                    }
                }
                Bud(Trait.Fangs,first,socket);
            }
        }

        void Saber(int s,Vector3 socket,float rank)
        {
            // An oval root flattens into a blade. The tip hooks back as the
            // jaw recedes, leaving the lower lip free to open independently.
            float space=hasProfile ? (Skull(socket).y-.11f)/skullHeight : socket.y-.11f;
            float length=Lerp(.373f,Min(.738f,space),rank);
            float girth=.071f+.026f*rank;
            float arc=.117f+.136f*rank;
            Vector3 Blade(float t)=>socket+Curve(
                new Vector3(0,.045f,.064f),
                new Vector3(s*.032f,-length*.374f,-arc),
                new Vector3(s*.039f,-length*.784f,-.442f*arc),
                new Vector3(-s*.033f,-length,.036f+.092f*rank),t);
            Color ivory=Mix(Bone,Hex(0xfff9e7),.62f);
            Color root=Mix(Colors.Ink,Gold,.54f);
            mesh.Tube(Blade,t=>new Vector2(1-.41f*t,1.27f+.33f*t)*girth*Pow(1-t,.638f)*Sqrt(Ease(0,.133f,t)),
                _=>ivory,_=>head,Finish.Enamel,37,24,Vector3.right,0,
                (t,a)=>Mix(Mix(root,ivory,Ease(.029f,.258f,t)),Gold,
                    Ease(.84f,.995f,-Sin(a))*(.12f+.22f*rank)));
        }

        // The first head meridian becomes the open margin of the nasal bridge.
        // The upper border reaches farther up the forehead, stopping short of
        // the eye sockets. Every point is shared with the trunk's first band.
        bool CrowdedNose => Has(Trait.ManyEyes) || Has(Trait.FacetEyes) || Has(Trait.MysticEyes);
        float TrunkSeam(float a) => -nose*(CrowdedNose?.969f:.917f-.089f*Ease(.19f,.92f,Sin(a)));

        void Muzzle()
        {
            if(Has(Trait.Coil)) { CoiledFeeder(); return; }
            if(Has(Trait.ButtonSnout)) { ButtonMuzzle(); return; }
            if(Has(Branch.SpearBeak)) { SpearBill(); return; }
            if(Has(Trait.ArmCrown)) { ArmCrown(); return; }
            if(longJaw)return;
            if(Has(Trait.Maw)) { Maw();return; }
            if(Has(Trait.ForkedTongue)) { ForkedTongue();return; }
            if(Has(Trait.Beak)) { Bill(); return; }
            if(!Has(Trait.Trunk)) return;
            int first=mesh.Count;
            bool crowded=CrowdedNose;
            var basePoint=Cheek(0,crowded?-.144f:.102f,-.148f);
            float rank=L(Trait.Trunk);
            var art=new SurfaceArt(genes,Trait.Trunk);
            float reach=nose*(.36f+.605f*rank)*genes.Scale(Modifier.MuzzleLength);
            float mature=Ease(.18f,1,rank);
            float rim=genes.AspectRank(Trait.Trunk)>0?.046f+.055f*Power(Trait.Trunk):0;
            float down=Min((.73f+.71f*rank)*height,basePoint.y-.092f-rim);
            if (Has(Trait.DomedHead) && HasLegs)
                down=Lerp(down,Max(down,(headY-.291f)/skullHeight),rank);
            Vector3 Nose(float t)
            {
                // A rounded bridge descends into a muscular trunk. Two cubics
                // share the tangent at the long, nearly straight middle section.
                var m=basePoint+new Vector3(.031f,-.698f*down,-.613f*reach);
                var v=new Vector3(.038f,.244f*down,.031f*reach);
                var tip=t<.599f ? Curve(basePoint,basePoint+new Vector3(0,.048f,-.573f*reach),m+v,m,t/.599f)
                    : Curve(m,m-v*.669f,m+new Vector3(-.073f,-.399f*down,-.241f*reach),
                        m+new Vector3(-.176f,-.081f*down,-.457f*reach),(t-.599f)/.401f);
                // A young trunk hangs down. The distal grip doubles back in
                // a high, asymmetric curl once the bridge has lengthened.
                float lift=Ease(.656f,1,t);
                tip.x+=(.087f-.23f*mature)*reach*lift;
                tip.y+=.027f*genes[Modifier.MuzzleCurve]*reach*t*t+(.387f*mature-.138f)*down*lift*lift;
                tip.z+=.192f*mature*reach*lift*lift*lift;
                if(art.Strength>0)
                {
                    float bend=art.Grow(t)*Ease(.14f,.82f,t)*MouthRelief(art,t,0).y;
                    tip.x+=.106f*reach*bend;
                    tip.y+=.139f*down*lift*bend;
                }
                return tip;
            }
            for (int i=0;i<trunk.Length;i++)
                trunk[i]=Joint("Trunk "+i,Nose(i*.245f),i==0?head:trunk[i-1]);
            float Fold(float t) => Cos(t*PI*(46+17*t))*.65f+.35f*Sin(t*PI*97);
            float Radius(float t) => genes.Scale(Modifier.MuzzleWidth)*width*(.252f+.069f*rank)*(crowded?.703f:1)*
                (1.186f-.475f*Ease(0,.349f,t)-.457f*Ease(.087f,.954f,t)+.021f*Ease(.922f,1,t))*
                (1+(.007f+.046f*mature)*Fold(t)*Ease(.113f,.38f,t)+.286f*mature*Ease(.879f,.983f,t));

            const int rings=146, bridge=23;
            const float blend=bridge/(float)rings;
            Vector3 Section(float t,float a)
            {
                var tangent=(Nose(Min(1,t+.003f))-Nose(Max(0,t-.003f))).normalized;
                var x=Vector3.ProjectOnPlane(Vector3.right,tangent).normalized;
                var y=Vector3.Cross(x,tangent);
                float k=art.Grow(t);
                float ribs=k>0?MouthRelief(art,t,a).x:0;
                return Nose(t)+(x*Cos(a)+y*(.883f*Sin(a)))*(Radius(t)*(1+.73f*k*ribs));
            }
            var origin=new Vector3[BodySides];
            var tangentIn=new Vector3[BodySides];
            var tangentOut=new Vector3[BodySides];
            var shoulder=new Vector3[BodySides];
            for(int j=0;j<BodySides;j++)
            {
                float a=j*2*PI/BodySides;
                var p=origin[j]=mesh.Position(browRing+j);
                var q=shoulder[j]=Section(blend,a);
                var direction=(p-Surface(TrunkSeam(a)+.004f,a)).normalized;
                tangentIn[j]=p+direction*(.424f*Vector3.Distance(p,q));
                tangentOut[j]=q-(Section(blend+.004f,a)-q)*(blend/.012f);
            }
            int last=browRing;
            for(int i=1;i<=rings;i++)
            {
                float t=i/(float)rings;
                int start=mesh.Count;
                var shade=Mix(Colors.Base,Colors.Ink,.034f+.122f*t-.036f*Fold(t));
                Skin skin=i<bridge?new Skin(head,trunk[0],Ease(0,blend,t)):
                    Chain(trunk,(t-blend)/(1-blend));
                for(int j=0;j<BodySides;j++)
                {
                    float a=j*2*PI/BodySides;
                    var p=i<bridge?Curve(origin[j],tangentIn[j],tangentOut[j],shoulder[j],t/blend):Section(t,a);
                    var c=i<bridge?Mix(CoatAt(TrunkSeam(a),a),shade,t/blend):shade;
                    if(art.Strength>0)
                    {
                        var cut=MouthRelief(art,t,a);
                        float stripe=.43f*cut.x+.053f*Fold(t);
                        c=Mix(c,MouthPaint(art,c,t,cut.z+stripe),Ease(0,.097f,t));
                    }
                    mesh.Point(p,c,skin,Finish.Satin,Cos(a),Sin(a),t);
                }
                mesh.Join(last,start,BodySides,true);
                last=start;
            }
            var outwards=(Nose(1)-Nose(.98f)).normalized;
            var rot=Quaternion.LookRotation(outwards);
            float radius=Radius(1);
            var cap=mesh.Point(Nose(1)+outwards*(radius*.184f),
                MouthPaint(art,Mix(Colors.Belly,Colors.Base,.674f),1,.42f),trunk[^1],Finish.Satin);
            for(int j=0;j<BodySides;j++)mesh.Tri(cap,last+(j+1)%BodySides,last+j);
            // A prehensile lip curls just beyond the paired nostrils.
            var end=Nose(1);
            var finger=rot*Vector3.up*radius;
            mesh.Tube(t=>Curve(end+finger*.397f-outwards*.041f,end+finger*1.129f,
                    end+finger*.879f+outwards*radius*.75f,t),
                t=>new Vector2(.592f,.35f)*radius*Sqrt(1-t*t),
                t=>MouthPaint(art,Mix(Colors.Base,Colors.Belly,.247f*t),1,.32f+.45f*t),_=>trunk[^1],Finish.Satin,13,16);
            if(genes[Trait.Trunk]>=4)
                mesh.Tube(t=>Curve(end-finger*.396f,end-finger*1.17f,
                        end-finger*.692f+outwards*radius*(.561f+.587f*mature),t),
                    t=>new Vector2(.415f,.34f)*radius*Sqrt(1-t*t),
                    t=>MouthPaint(art,Mix(Colors.Base,Colors.Belly,.329f*t),1,.36f+.38f*t),_=>trunk[^1],Finish.Satin,13,12);
            for(int s=-1;s<=1;s+=2)
                mesh.Oval(end+rot*Vector3.right*(s*radius*.389f)+outwards*radius*.169f,
                    new Vector3(.246f,.372f,.068f)*radius,Mouth,trunk[^1],Finish.Velvet,rot);
            Bud(Trait.Trunk,first,basePoint);
        }
    }
}
