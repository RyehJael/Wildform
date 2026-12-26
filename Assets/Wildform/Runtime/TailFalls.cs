using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Sculpt the hair-bearing spine before the pelvis loft, so the root,
        // the growth interpolation and every joint use the same gesture. A
        // switch has a long lever and carries its weight at the end. The
        // silken tail bears that weight along its entire length.
        Vector3 FallPosture(Trait kind,TailArt art,Vector3 p,Vector3 seat,float length,float t)
        {
            if(t<=.025f)return p;
            bool silk=kind==Trait.SilkenTail;
            float arch=Sin(PI*t),s=t*t;
            float wave=Sin(2*PI*t);
            float reach=Min(2.05f,length);
            float drop=Max(.08f,Min(seat.y-.36f,reach*1.34f));
            // Height is in model units. Fore-aft distance remains relative
            // to the edited length and always leaves the mitre at the hip.
            float x=0,y=0,z=t;
            if(silk)
            {
                switch(art.Family)
                {
                    case Aspect.Fire:
                        x=.14f*wave;y=reach*(.22f*s-.28f*arch);z=t+.07f*arch;
                        break;
                    case Aspect.Frost:
                        y=reach*.11f*arch-drop*.76f*t;z=.51f*t+.13f*arch;
                        break;
                    case Aspect.Bloom:
                        x=.13f*Sin(7*t);y=reach*.21f*arch-drop*.66f*s;z=t+.08f*wave;
                        break;
                    case Aspect.Storm:
                        x=.26f*wave;y=reach*(.08f*wave-.14f*t);z=1.15f*t;
                        break;
                    case Aspect.Moon:
                        x=.18f*Sin(6*t);y=reach*(.17f*wave-.41f*t);z=1.12f*t;
                        break;
                    case Aspect.Sun:
                        y=reach*(.3f*arch+.11f*t);z=.88f*t;
                        break;
                }
            }
            else
            {
                switch(art.Family)
                {
                    case Aspect.Fire:
                        x=.19f*wave;y=-.65f*drop*arch+.13f*reach*s;z=t+.12f*arch;
                        break;
                    case Aspect.Frost:
                        y=-.37f*drop*t+.04f*reach*arch;z=.98f*t;
                        break;
                    case Aspect.Bloom:
                        x=.19f*wave;y=reach*(.56f*s-.15f*arch);z=t-.29f*s*s;
                        break;
                    case Aspect.Storm:
                        x=.23f*wave;y=reach*(.14f*wave-.12f*t);z=1.08f*t;
                        break;
                    case Aspect.Moon:
                        x=.26f*arch;y=reach*.34f*arch-.44f*drop*s;z=t-.08f*wave;
                        break;
                    case Aspect.Sun:
                        y=reach*(.49f*t+.19f*arch);z=.8f*t;
                        break;
                }
            }
            float change=art.At(t);
            if(change>0)
            {
                float zig=Asin(Sin(10*t))*.63662f;
                // Each path keeps the parent's tangent, then opens or weights
                // a different portion of the arc.
                var (side,height,run)=art.Path switch {
                    AspectBranch.Phoenix=>(.18f*arch,.43f*s,.027f*wave),
                    AspectBranch.Caldera=>(-.09f*t,-.42f*s,-.16f*s),
                    AspectBranch.Glacier=>(0f,.14f*t-.087f*arch,.34f*t),
                    AspectBranch.Snowfall=>(.12f*wave,.21f*arch,-.09f*t),
                    AspectBranch.Orchard=>(-.16f*arch,.21f*arch-.07f*t,.06f*t),
                    AspectBranch.Briar=>(.18f*zig,.067f*zig-.13f*arch,.1f*t),
                    AspectBranch.Tempest=>(.27f*Sin(9*t),.28f*Sin(PI*1.54f*t)+.33f*s,-.13f*t),
                    AspectBranch.Lightning=>(-.17f*wave,.157f*zig-.13f*wave,.11f*t),
                    AspectBranch.Aurora=>(.2f*wave,.14f*wave+.24f*s,.17f*t),
                    AspectBranch.Eclipse=>(-.16f*wave,-.32f*arch+.16f*s,-.16f*t),
                    AspectBranch.Daybreak=>(.16f*arch,.19f*s,-.12f*s),
                    _=>(.15f*wave,-.66f*s,.19f*t)
                };
                x+=change*side;
                y+=change*reach*height;
                z+=change*run;
            }
            if(!silk)
            {
                // The switch counterbalances its tip. A crystal pulls down
                // on the shoulder, while a live flame lifts the final joint.
                float fire=L(Branch.FlameTail),ice=L(Branch.FrostTail);
                float hook=Ease(.49f,1,t);
                float clearance=art.Path is AspectBranch.Snowfall or AspectBranch.Eclipse
                    or AspectBranch.Starfall?.39f*change:0;
                y+=fire*(reach*(.21f*hook-.17f*arch)+clearance*hook);
                y+=ice*(reach*(.19f*arch-.14f*s)+clearance*hook);
                z+=ice*(.17f*t-.11f*arch)+fire*(.11f*arch-.09f*s);
            }
            // A low-bodied animal can carry the fall just clear of the
            // ground. Retain the gait-specific posture under the new bend.
            var goal=seat+new Vector3(x,Max(.37f-seat.y,y),z*length);
            float authority=silk?.96f:.83f-.12f*L(Branch.LongStride);
            float open=Ease(.023f,silk?.39f:.56f,t);
            return Vector3.Lerp(p,goal,open*authority*art.Strength);
        }

        void PoseFall(float time,float travel,float u,ref float pitch,ref float wag,ref float roll)
        {
            var a=tailArt;
            bool silk=Has(Trait.SilkenTail);
            float loose=silk?.66f+.69f*u:u*u;
            float lift=sinus(2.71f,4.16f);
            float curl=sinus(1.46f,5.25f);
            float lick=sinus(6.97f,6.3f);
            float billow=sinus(2.21f,2.4f);
            float turn=cosinus(2.21f,2.4f);
            float impulse=Pow(Max(0,Cos(3.69f*time-u*.74f)),8);
            float sinus(float rate,float lag)=>Sin(time*rate-u*lag);
            float cosinus(float rate,float lag)=>Cos(time*rate-u*lag);
            // Pitch bends the spine. Roll throws the side locks into view
            // and wag passes the turn from the root to the fine ends.
            Vector3 riff=a.Family switch {
                Aspect.Fire=>new Vector3(3*lick-2*lift,2*lift,3*sinus(5.1f,4)),
                Aspect.Frost=>new Vector3(.54f*billow,.39f*turn,.27f*lift),
                Aspect.Bloom=>new Vector3(1.72f*billow,2.01f*turn,2.41f*curl),
                Aspect.Storm=>new Vector3(4*sinus(4,6),5*cosinus(4,6),5*lift),
                Aspect.Moon=>new Vector3(3.48f*curl,4.36f*cosinus(1.46f,5.25f),3*turn),
                _=>new Vector3(-2*billow,.91f*lift,4*turn)
            };
            float change=a.At(u);
            if(change>0)
            {
                float clutch=Pow(Max(0,Cos(.93f*time-1.42f*u)),4);
                Vector3 riff2=a.Path switch {
                    AspectBranch.Phoenix=>new Vector3(-4*lift+2.9f*lick,3*billow,6*lick),
                    AspectBranch.Caldera=>new Vector3(.7f*turn,.38f*lift,.29f*curl),
                    AspectBranch.Glacier=>Vector3.zero,
                    AspectBranch.Snowfall=>new Vector3(1.97f*billow,2.82f*curl,4.5f*turn),
                    AspectBranch.Orchard=>new Vector3(1.35f*turn,2.77f*billow,6*sinus(1.51f,2)),
                    AspectBranch.Briar=>new Vector3(2*curl,.79f*turn,.82f*billow),
                    AspectBranch.Tempest=>new Vector3(5*lift,5*cosinus(2.71f,4.16f),8*sinus(3.42f,3)),
                    AspectBranch.Lightning=>new Vector3(-7*impulse,7*impulse*lick,9*impulse*turn),
                    AspectBranch.Aurora=>new Vector3(5.43f*sinus(2.1f,6),4.79f*curl,6*lift),
                    AspectBranch.Eclipse=>new Vector3(4*curl-9*clutch*u,5.7f*cosinus(1.33f,6),5*curl),
                    AspectBranch.Daybreak=>new Vector3(-2.32f*turn,1.6f*curl,4.3f*billow),
                    _=>new Vector3(2.6f*sinus(1.91f,3),2.13f*lift,1.68f*curl)
                };
                riff=Vector3.Lerp(riff,riff2,change);
            }
            float energy=a.Strength*loose*(1-.41f*travel);
            if(!silk)
            {
                float fire=L(Branch.FlameTail),ice=L(Branch.FrostTail);
                // Transfer the impulse into the lifted brush. Leave the
                // heavier frost crown steadier than the curve carrying it.
                riff.x+=fire*(1.36f*lick-1.83f*lift);
                riff.y+=fire*1.41f*curl;
                riff=Vector3.Lerp(riff,new Vector3(.82f*turn,.75f*curl,1.08f*billow),ice*.46f);
            }
            // The root still follows gait and ability cues. Rigid ice
            // and glass damp the free joints more strongly than hair.
            float solid=a.Family==Aspect.Frost?.57f:0;
            if(a.Path!=AspectBranch.None)
                solid=Lerp(solid,a.Path==AspectBranch.Glacier?.92f:
                    a.Path==AspectBranch.Caldera?.72f:a.Path==AspectBranch.Briar?.47f:0,change);
            float damp=1-solid*a.Strength*Ease(.04f,.68f,u)*(.9f-.48f*travel);
            pitch=pitch*damp+riff.x*energy;
            wag=wag*damp+riff.y*energy;
            roll=roll*damp+riff.z*energy;
        }

        // One parcel of hair can belong to an outer veil, a supporting
        // ridge, or a narrow trailing lock. Its lane remains the same as
        // the design grows. The fourth coordinate is the section width.
        static Vector4 SilkStroke(TailArt art,float t,int j,float a,float phase)
        {
            float lane=(j%7-3)/3f;
            float side=Cos(a);
            float face=Sin(a);
            float body=Sin(PI*t);
            float tip=t*t;
            float mass=.5f+.5f*phase;
            float ridge=.5f+.5f*Cos(a*3);
            float throat=Ease(.01f,.44f,t);
            float bow=Sin(t*PI*.84f);
            float edge=Abs(lane);
            float angle=t*6.7f+lane*3.2f;
            float half=j%2==0?-1:1;
            float outer=(j%3-1);
            float lick=Sin(9*t+lane*2.3f+.23f*phase);
            float silk=Sin(5.14f*t+lane*1.65f);
            // A closed shoulder opens into staggered groups. A few fine
            // strands cross the gaps to tie each pair of waves together.
            float fan=.24f*side*bow+.13f*face*t;
            float skirt=.14f*face*bow;
            float reach=.67f+.33f*mass;
            Vector4 parent=art.Family switch {
                Aspect.Fire=>new Vector4(fan+.1f*lick*t,
                    skirt+.17f*lick*t+.59f*lane*t+.46f*tip*(1-edge),
                    (1.12f-.29f*edge+.17f*phase)*tip+.11f*Sin(8*t+lane)*t,
                    1.15f+.34f*lick),
                Aspect.Frost=>new Vector4(.26f*side*throat,
                    -(.17f+.29f*ridge)*tip,
                    (.25f+.49f*lane+.08f*phase)*throat*(.49f+.51f*t),
                    1.2f+.24f*face),
                Aspect.Bloom=>new Vector4(fan+.19f*Cos(angle)*t,
                    .35f*Sin(angle)*t+.12f*phase*t+.21f*lane*tip,
                    (.53f+.43f*lane)*t+.15f*body*phase,
                    1+.73f*Sin(PI*t*t)),
                Aspect.Storm=>new Vector4(.16f*side*t+.19f*Sin(8*t)*half*bow,
                    .55f*half*Sin(t*3.32f)*throat+.15f*lane*t+.14f*phase*bow+.26f*half*tip,
                    (.92f+.37f*phase)*tip,
                    .91f+.19f*lane),
                Aspect.Moon=>new Vector4(fan+.12f*Cos(angle)*t,
                    .25f*silk*throat+.39f*lane*t+.12f*phase*bow,
                    (1.13f+.38f*phase)*tip+.09f*body,
                    1.04f-.21f*lane),
                _=>new Vector4(fan,
                    .9f*lane*t+.19f*body+.07f*phase*t,
                    (.64f+.44f*Cos(1.74f*lane)+.07f*phase)*tip,
                    1.06f+.27f*Cos(3*PI*lane))
            };
            float change=art.At(t);
            if(change==0)return parent;
            Vector4 path;
            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                    // A high, split fountain with smaller tongues returning
                    // into the gap, curling back over the base of the tail.
                    float crest=.97f+.26f*lane+.22f*phase;
                    path=new Vector4(fan+.13f*lick*t,
                        skirt+(.49f*half+.47f)*t+.17f*lane*tip+.17f*lick*throat,
                        (.78f+.41f*half)*Sin(4.4f*t-1.1f)*t*crest+.44f*tip,
                        1.07f+.39f*lick);
                    break;
                case AspectBranch.Caldera:
                    float plate=.5f+.5f*Cos(15*t+.41f*lane);
                    path=new Vector4(.26f*side*throat*(1+.29f*plate),
                        .29f*face*t-.56f*tip+.24f*outer*tip,
                        (.32f+.26f*lane)*t+.072f*plate*throat,
                        1.37f+.32f*plate);
                    break;
                case AspectBranch.Glacier:
                    // The locks fuse into one deep, chiselled spike.
                    float crystal=Min(1,(1-t)*2.2f);
                    path=new Vector4(.23f*side*throat*crystal,
                        -.68f*tip+.09f*lane*body,
                        .61f*tip+.38f*lane*bow*crystal,
                        1.32f+.24f*phase);
                    break;
                case AspectBranch.Snowfall:
                    float bank=Ease(.29f,.93f,t);
                    path=new Vector4(.36f*side*throat,
                        skirt-.31f*tip+.12f*Cos(3*a)*t,
                        .19f*tip+.58f*lane*bank+.061f*phase*body,
                        1.14f+.73f*bank);
                    break;
                case AspectBranch.Orchard:
                    // Two layers of broad cupped petals splay, then fold
                    // toward one another along the rolled lower hem.
                    float rolled=Sin(t*4.31f-.97f)*throat;
                    path=new Vector4(.37f*side*rolled,
                        .52f*face*rolled+.29f*body-.24f*tip+.13f*outer*t,
                        .66f*tip+.42f*lane*rolled+.25f*half*t,
                        1.32f+.91f*Sin(t*t*PI));
                    break;
                case AspectBranch.Briar:
                    float vine=t*7.38f+outer*2.094f;
                    float hook=Ease(.68f,.94f,t);
                    path=new Vector4(.32f*Cos(vine)*throat+.13f*face*t,
                        (.31f+.13f*hook)*Sin(vine)*throat+.28f*lane*hook,
                        (1+.29f*phase)*tip+.049f*Sin(vine*2)*t,
                        1.07f+.16f*Cos(t*27+lane));
                    break;
                case AspectBranch.Tempest:
                    // A roll forms two counterposed curtains of hair
                    // winding around the same pocket of air.
                    float whirl=t*8.61f+half*1.57f+.34f*lane;
                    float spiral=(.36f+.31f*body+.07f*phase)*throat;
                    path=new Vector4(spiral*Cos(whirl)+.11f*side*t,
                        spiral*Sin(whirl)+.19f*lane*t,
                        (1.34f+.36f*phase)*tip,
                        1.1f+.19f*phase);
                    break;
                case AspectBranch.Lightning:
                    float jag=Asin(Sin(14.35f*t-.43f*outer));
                    path=new Vector4(.13f*side*t+.12f*outer*body,
                        (.21f*jag+.48f*outer*t+.08f*lane)*throat,
                        (1.08f+.16f*mass+.18f*outer)*tip,
                        1.04f+.14f*jag);
                    break;
                case AspectBranch.Aurora:
                    float band=8.1f*t+lane*1.51f;
                    path=new Vector4(.33f*Cos(band)*t+.086f*phase*t,
                        (.51f*Sin(band)+lane*.73f)*throat+.19f*face*body,
                        (1.44f+.21f*lane+.27f*phase)*t,
                        1.28f+.27f*silk);
                    break;
                case AspectBranch.Eclipse:
                    // Slow tendrils double back into hooks of several sizes.
                    float grasp=Ease(.57f,1,t);
                    float bend=grasp*(2.95f+.48f*phase);
                    path=new Vector4(.28f*Sin(angle)*throat+.24f*face*tip,
                        .34f*silk*throat+.33f*lane*t-.17f*tip+.24f*half*Cos(bend)*grasp,
                        (.89f+.32f*lane+.22f*phase)*t+.33f*Sin(bend)-.21f*grasp*grasp,
                        1.07f-.24f*grasp);
                    break;
                case AspectBranch.Daybreak:
                    path=new Vector4(.32f*side*t+.071f*lane*body,
                        1.21f*lane*t+.32f*Sin(PI*t)*t+.17f*tip,
                        (.39f+1.03f*Cos(1.61f*lane)+.09f*phase)*t,
                        1.16f+.57f*Sin(PI*t*t));
                    break;
                default: // Starfall
                    path=new Vector4(.19f*side*t+.16f*Sin(angle)*body,
                        -.75f*tip*reach+.19f*lane*t+.19f*face*bow,
                        (.89f+.53f*lane+.32f*phase)*bow+.49f*tip,
                        .76f+.59f*Ease(.62f,.91f,t));
                    break;
            }
            return Vector4.Lerp(parent,path,change);
        }

        // A tuft has only a few active joints. Carry its mass on the last
        // joint, with each lock seated a little higher up the switch. This
        // makes a flower open from a single throat, a fork part at a shared
        // heel, and an arc travel in the same direction as its stem.
        static Vector4 TuftStroke(TailArt art,float t,int j,float a,float phase)
        {
            float x=Cos(a),z=Sin(a),lane=(j%5-2)*.5f;
            float mass=.5f+.5f*phase;
            float b=Sin(PI*t),tip=t*t;
            float rim=.82f+.18f*phase;
            float half=j%2==0?-1:1;
            float opening=Ease(.06f,.82f,t);
            float tines=1-.53f*Abs(lane);
            float crest=Sin(t*7.38f+lane*2.6f);
            float flick=Sin(t*11.15f+lane);
            float wind=4.89f*t;
            float roll=(.39f+.12f*lane)*opening;
            float petal=.19f+.34f*mass;
            Vector4 parent=art.Family switch {
                Aspect.Fire=>new Vector4(.16f*x*b+.11f*crest*t,
                    (.92f-.31f*Abs(lane)+.24f*phase)*tip,
                    (.27f+.37f*lane)*t+.19f*crest*t+.11f*z*b,
                    1.23f+.36f*flick),
                Aspect.Frost=>new Vector4(.16f*x*t,
                    (.4f*lane-.23f)*t,
                    (.99f*tines+.09f*phase)*t,
                    1.29f+.22f*z),
                Aspect.Bloom=>new Vector4(x*petal*opening,
                    (.73f-.31f*mass)*t+.17f*b,
                    z*petal*opening+.07f*t,
                    1.29f+.68f*Sin(PI*tip)),
                Aspect.Storm=>new Vector4(.24f*x*opening,
                    roll*Cos(wind)+.21f*lane*t,
                    .88f*t+roll*Sin(wind)+.086f*z*b,
                    1.13f+.16f*phase),
                Aspect.Moon=>new Vector4(.21f*Sin(wind+a)*opening,
                    (.33f*Sin(wind+.67f*lane)+.41f*lane)*opening+.11f*b*phase,
                    (.82f+.29f*phase)*t,
                    1.13f-.32f*t),
                _=>new Vector4(.26f*x*opening,
                    .59f*lane*opening+.23f*t,
                    (.21f+.51f*tines+.083f*phase)*t+.14f*b,
                    1.19f+.43f*opening)
            };
            float change=art.At(t);
            if(change==0)return parent;
            Vector4 path;
            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                    float height=.83f+.4f*half+.12f*phase;
                    path=new Vector4(.2f*x*t+.14f*Sin(6*t)*b,
                        height*t+.16f*flick*t+.21f*lane*tip,
                        (.38f+.33f*lane)*t+.42f*half*Sin(4*t)*opening,
                        1.14f+.41f*crest);
                    break;
                case AspectBranch.Caldera:
                    float seam=.74f+.17f*Cos(14*t+.36f*lane);
                    path=new Vector4(.26f*x*opening,
                        (.29f*lane+.19f)*opening-.16f*tip,
                        (.56f+.1f*lane+.12f*phase)*t,
                        1.99f*seam);
                    break;
                case AspectBranch.Glacier:
                    path=new Vector4(.13f*x*b,
                        (.23f*lane-.17f)*t,
                        (1.26f*tines+.06f*phase)*t,
                        1.51f-.33f*t);
                    break;
                case AspectBranch.Snowfall:
                    path=new Vector4(.37f*x*Sin(2.34f*t),
                        (.37f*z+.08f)*Sin(2.34f*t),
                        (.43f+.16f*lane)*t+.091f*b,
                        1.34f+.69f*b);
                    break;
                case AspectBranch.Orchard:
                    // Inner petals stay upright. The larger outer petals
                    // roll back under the rim in the final third.
                    float leaf=(.19f+.5f*mass)*Sin(2.37f*tip);
                    path=new Vector4(x*leaf,
                        (.79f-.81f*mass)*tip+.35f*b,
                        z*leaf+.14f*t,
                        1.32f+1.32f*Sin(PI*tip));
                    break;
                case AspectBranch.Briar:
                    float horn=7*t+lane;
                    path=new Vector4(.27f*Cos(horn)*opening,
                        .47f*lane*t+.19f*Sin(horn)*t+.21f*b,
                        (.62f+.23f*phase)*t+.13f*Sin(5*t)*b,
                        1.09f+.17f*Sin(t*25));
                    break;
                case AspectBranch.Tempest:
                    float twirl=t*6.79f+.24f*phase;
                    float swell=(.22f+.39f*t+.11f*lane)*opening;
                    path=new Vector4(.21f*x*t,
                        swell*Cos(twirl)+.09f*lane*t,
                        .77f*t+swell*Sin(twirl),
                        1.23f+.24f*Cos(twirl));
                    break;
                case AspectBranch.Lightning:
                    float jag=Asin(Sin(12*t+.38f*phase));
                    path=new Vector4(.18f*x*t,
                        (.45f*lane+.21f*jag)*opening,
                        (1.04f+.19f*phase)*t,
                        .87f+.23f*jag);
                    break;
                case AspectBranch.Aurora:
                    path=new Vector4(.23f*Cos(7*t+a)*t,
                        (.36f*Sin(7*t+lane)+.46f*lane)*opening,
                        (1.19f+.23f*phase)*t,
                        1.26f+.17f*crest);
                    break;
                case AspectBranch.Eclipse:
                    float reach=Ease(.49f,1,t);
                    float grasp=reach*(4.23f+.36f*phase);
                    path=new Vector4(.38f*Sin(wind+a)*opening,
                        .38f*lane*t-.44f*opening+.31f*half*Cos(grasp)*reach,
                        (.77f+.29f*phase)*t+.29f*Sin(grasp)-.21f*reach,
                        1.04f-.38f*reach);
                    break;
                case AspectBranch.Daybreak:
                    float angle=lane*1.68f+.12f*phase;
                    path=new Vector4(.15f*x*t,
                        (.91f*Sin(angle)+.24f)*t*rim,
                        (.91f*Cos(angle)+.18f)*t*rim,
                        1.43f+.17f*phase);
                    break;
                default: // Starfall
                    path=new Vector4(.26f*x*opening,
                        (-.77f-.36f*phase)*tip+.21f*b,
                        (.64f+.35f*lane)*opening,
                        .74f+.67f*Ease(.56f,.93f,t));
                    break;
            }
            return Vector4.Lerp(parent,path,change);
        }
    }
}
