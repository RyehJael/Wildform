using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        sealed partial class CrestCanvas
        {
            // Frost branches like hoarfrost along a growing ridge. A glacier
            // welds the needles into cliffs. Snow loads the tips and rolls
            // them over the lee side of the crest.
            public void Frost()
            {
                float ice=Path==AspectBranch.Glacier?P:0;
                float snow=Path==AspectBranch.Snowfall?P:0;
                float mass=Ease(.04f,.87f,K);
                float reach=mass*(1-.56f*ice-.72f*snow);
                float tines=Ease(.16f,.78f,K)*(1-.92f*ice-.84f*snow);

                // The first frost grows on the exposed edge. The seams
                // migrate toward the root as the old blade crystallizes.
                float rim=1-Ease(.19f,.71f,K);
                if(rim>0)
                {
                    for(int j=0;j<3;j++)
                    {
                        float v=Spur || Blade?-1:1;
                        float stem=(.086f+.036f*j)*rim*Ease(.09f*j,.31f+.12f*j,K);
                        var node=At(.49f+.119f*j,.97f*v);
                        var end=Spur?YZ(-1,.71f):Blade?YZ(1,-.49f):Chamber?YZ(.89f,.54f):V(.13f,1,.41f);
                        Ice(node,node+end*stem,.32f*stem,.28f*stem,.093f);
                    }
                }

                // Opposing crystals grow from the same facet. The last
                // flights divide into finer parallel needles along that cut.
                void Rime(Vector3 root,Vector3 tip,int count,float span,float width)
                {
                    var end=Vector3.Lerp(root,tip,reach);
                    var stem=end-root;
                    var normal=V(0,stem.z,-stem.y).normalized;
                    Ice(root,end,width*mass,.065f*mass,-.08f);
                    for(int j=0;j<count;j++)
                    {
                        float station=(j+.5f)/count;
                        float k=tines*Ease(.13f+.32f*station,.59f+.33f*station,K);
                        if(k<=0)continue;
                        for(int side=-1;side<=1;side+=2)
                        {
                            float spread=span*(1-.53f*station)*(side<0?.78f:1);
                            var start=root+stem*(.16f+.56f*station+.027f*side);
                            var branch=(stem*(.29f-.06f*station)+normal*(side*spread)+
                                Vector3.right*(.036f+.021f*station))*k;
                            Ice(start,start+branch,.046f*k,.032f*k,side*.092f);
                            if(j==count-1)continue;
                            var node=start+.56f*branch;
                            float split=Ease(.57f,.97f,K)*k;
                            Ice(node,node+.21f*stem*split,.021f*split,.016f*split,.21f);
                            if(Blade && j<3)
                            {
                                // The mature rime grows a second plane of
                                // dendrites outside the two rows of needles.
                                float spreadOut=Ease(.8f,1,K)*(1-Ease(0,.7f,P))*k;
                                var axis=(normal*(.27f*side)+stem*.09f+V(.063f*side,0,0))*spreadOut;
                                var elbow=node+.57f*axis;
                                Ice(node,node+axis,.036f*spreadOut,.026f*spreadOut,.13f);
                                Ice(elbow,elbow+(.14f*stem+.058f*side*normal)*spreadOut,
                                    .024f*spreadOut,.016f*spreadOut,.19f);
                            }
                        }
                    }
                }
                if(Blade)
                    Rime(At(.18f,-.38f),YZ(1.11f,.89f),5,.31f,.086f);
                else if(Twin)
                {
                    // An open, steep fan. The foremost barbs point back
                    // over the channel, and the last spray rakes outward.
                    Rime(At(.19f,.04f),V(.18f,1.09f,.32f),4,.21f,.083f);
                    Rime(At(.55f,.23f),V(.36f,.71f,.96f),3,.15f,.063f);
                }
                else
                {
                    // A chisel of ice pushes forward from the chamber.
                    // Only the exposed underside freezes into hanging teeth.
                    var root=Spur?At(.04f):At(.19f,-.24f);
                    var tip=Vector3.Lerp(root,Spur?YZ(.18f,1.02f):YZ(.94f,-.43f),reach);
                    var shoulder=Vector3.Lerp(root,Spur?YZ(.33f,.36f):YZ(.79f,.07f),reach);
                    float r=(Spur?.067f:.153f)*mass;
                    Vector3 Ridge(float u)=>Curve(root,shoulder,shoulder,tip,u);
                    Sweep(Ridge,r,.075f*mass,Cut.Chisel);
                    Ice(root,tip,r*.69f,.053f*mass,-.09f);
                    for(int j=0;j<6;j++)
                    {
                        float v=j/5f;
                        float k=tines*Ease(.12f+.41f*v,.57f+.4f*v,K);
                        var point=Ridge((Spur?.14f:.44f)+(Spur?.74f:.47f)*v);
                        float drop=(.25f+.13f*Cos(13*v))*(1-.33f*v);
                        var fang=point+V(.044f,-drop,Spur?.15f:-.23f)*k;
                        Ice(point,fang,.055f*k,.033f*k,.12f);
                        if(j%2==0)
                            Ice(point,point+YZ(.16f,Spur?.23f:-.13f)*k,.07f*k,.052f*k,-.08f);
                    }
                }
                if(ice>0)IceShelf(ice);
                if(snow>0)Cornice(snow);
            }

            void Ice(Vector3 a,Vector3 b,float width,float depth,float tint)
            {
                if(width<.001f)return;
                Sweep(a,Vector3.Lerp(a,b,.31f),Vector3.Lerp(a,b,.73f),b,width,depth,Cut.Chisel,tint);
            }

            void IceShelf(float ice)
            {
                // Split the rim lengthwise. Its two banks catch the light
                // at different heights across the exposed blue crevasses.
                float heave=Ease(.11f,.86f,ice);
                int count=Twin?4:5;
                for(int j=0;j<count;j++)
                {
                    float q=j/(count-1f);
                    float k=Ease(.36f*q,.56f+.42f*q,ice);
                    if(k<=0)continue;
                    bool odd=j%2==1;
                    float lift=(odd?-.11f:.06f)*heave;
                    Vector3 root,peak;
                    float width;
                    if(Blade)
                    {
                        // The leading wall stands nearly upright. A second
                        // broken edge leans back toward the neck.
                        root=At(.19f+.53f*q,-.47f);
                        peak=V(odd?.081f:0,1.17f-.42f*q+lift,-.17f+.96f*q);
                        width=.157f;
                    }
                    else if(Chamber)
                    {
                        root=At(.54f-.38f*q);
                        peak=V(odd?-.04f:0,.68f+.37f*Sin(PI*q)+lift,-.61f+.89f*q);
                        width=.16f;
                    }
                    else if(Spur)
                    {
                        // An overhanging shelf calves downward in steps.
                        root=At(.18f+.45f*q);
                        peak=V(odd?.057f:0,.58f-.54f*q+.64f*lift,.65f+.33f*q);
                        width=.105f;
                    }
                    else
                    {
                        root=At(.2f+.54f*q,-.14f);
                        peak=V(.048f+.21f*q,.86f+.36f*Sin(PI*q)+lift,-.17f+.81f*q);
                        width=.132f;
                    }
                    var crown=Vector3.Lerp(root,peak,k);
                    Ice(root,crown,k*width,.103f*k,odd?-.13f:.027f);
                    float flank=Ease(.25f+.32f*q,.67f+.31f*q,ice);
                    if(flank<=0)continue;
                    // Buttresses split from the lower wall and leave
                    // the slanted, much brighter table exposed above.
                    for(int side=Twin?1:-1;side<=1;side+=2)
                    {
                        var tip=Vector3.Lerp(root,crown,.69f)+V(side*.19f,lift,.07f*side)*flank;
                        Ice(root,tip,width*.71f*flank,.084f*flank,.096f);
                    }
                }
            }

            void Cornice(float snow)
            {
                // A broad rounded drift rolls over the thinner frozen edge.
                // The long fingers underneath sag as the lip fills up.
                void Drift(Vector3 foot,Vector3 rise,Vector3 high,Vector3 drop,float width,float age)
                {
                    if(age<=0)return;
                    Vector3 Bank(float t)=>Vector3.Lerp(foot,Curve(foot,rise,high,drop,t),age);
                    Sweep(Bank,width*age,.095f*age,Cut.Petal,.093f,.21f,.13f);
                    for(int i=0;i<4;i++)
                    {
                        float q=i/3f;
                        float k=age*Ease(.13f+q*.42f,.56f+q*.43f,snow);
                        if(k<=0)continue;
                        var root=Bank(.43f+.44f*q);
                        float spill=(.34f+.095f*Cos(11*q))*k;
                        var outflow=V(.08f,.16f,.18f*(Chamber?-1:1))*k;
                        var tip=root+outflow-Vector3.up*(spill+.047f*k);
                        Sweep(root,root+outflow,tip-Vector3.forward*(k*.08f),tip,
                            width*.49f*k,.074f*k,Cut.Petal,-.062f,.14f,.45f);
                    }
                }
                float rim=Ease(.0f,.81f,snow);
                float trailing=Ease(.28f,1,snow);
                if(Blade)
                {
                    Drift(At(.19f),YZ(.82f,-.12f),YZ(.97f,.77f),YZ(.64f,1.23f),.157f,rim);
                    Drift(At(.56f),YZ(.86f,.26f),YZ(.81f,1.24f),YZ(.12f,1.13f),.101f,trailing);
                }
                else if(Chamber)
                {
                    Drift(At(.16f),YZ(.85f,.14f),YZ(1.03f,-.52f),YZ(.49f,-.55f),.22f,rim);
                    Drift(At(.36f),YZ(.4f,.39f),YZ(1.02f,.28f),YZ(.88f,-.16f),.124f,trailing);
                }
                else if(Spur)
                    Drift(At(.02f),YZ(.31f,.38f),YZ(.37f,.87f),YZ(-.11f,1.09f),.108f,rim);
                else
                {
                    Drift(At(.18f),V(.05f,.62f,-.12f),V(.4f,.95f,.31f),V(.46f,.35f,.87f),.15f,rim);
                    Drift(At(.54f),V(.13f,.32f,.61f),V(.24f,.66f,.85f),V(.33f,.14f,1.08f),.102f,trailing);
                }
            }

            public void Storm()
            {
                float gust=Ease(.03f,.82f,K);
                float eddy=Path==AspectBranch.Tempest?P:0;
                float bolt=Path==AspectBranch.Lightning?P:0;
                float shear=gust*(1-.77f*bolt-.45f*eddy);
                // The headwind peels open vents. Each bank goes around a
                // different side of the opening, pinching into a fine wake.
                void Front(float at,Vector3 b,Vector3 c,Vector3 tip,float r,float start)
                {
                    float k=shear*Ease(start,start+.53f,K);
                    if(k<=0)return;
                    float first=1-Ease(.18f,.71f,K);
                    var root=Vector3.Lerp(At(at),At(.59f,.98f),first);
                    k=Max(k,first*K*.86f);
                    Vector3 Wind(Vector3 p)=>Vector3.Lerp(root,p,k);
                    var end=Wind(tip);
                    Sweep(root,Wind(b),Wind(c),end,r*k,.065f*k,Cut.Silk,.017f,.35f,.53f);
                    float lift=Ease(.23f+start,.83f+start*.37f,K);
                    var dip=V(.064f,-.28f,0)*lift;
                    var wake=end+V(.076f,-.066f,.12f)*k;
                    Sweep(root,Wind(b+dip),Wind(c+dip*1.36f),wake,
                        r*.46f*k,.044f*k,Cut.Quill,-.13f,-.23f,.69f);
                }
                if(Blade)
                {
                    Front(.24f,YZ(.78f,-.23f),YZ(.61f,.77f),YZ(.85f,1.13f),.132f,0);
                    Front(.56f,YZ(.51f,.32f),YZ(.42f,1.04f),YZ(.54f,1.29f),.086f,.22f);
                    Front(.78f,YZ(.82f,.22f),YZ(.97f,.49f),YZ(1.02f,.86f),.069f,.42f);
                }
                else if(Chamber)
                {
                    Front(.22f,YZ(.91f,-.69f),YZ(.93f,-.16f),YZ(.84f,.36f),.15f,0);
                    Front(.31f,YZ(.71f,-.64f),YZ(.73f,-.59f),YZ(.61f,-.62f),.098f,.16f);
                    Front(.49f,YZ(.69f,-.17f),YZ(.41f,.17f),YZ(.63f,.46f),.095f,.41f);
                }
                else if(Spur)
                {
                    Front(.04f,YZ(.48f,.29f),YZ(.32f,.77f),YZ(.36f,1.15f),.104f,0);
                    Front(.31f,YZ(.18f,.47f),YZ(.12f,.83f),YZ(.051f,1.02f),.079f,.31f);
                }
                else
                {
                    Front(.18f,V(.13f,.96f,.08f),V(.24f,.46f,.76f),V(.28f,1.08f,.93f),.126f,0);
                    Front(.51f,V(.24f,.64f,.39f),V(.33f,.19f,.79f),V(.41f,.77f,1.19f),.091f,.18f);
                    Front(.25f,V(.13f,.84f,-.23f),V(.18f,.88f,.36f),V(.26f,.97f,.58f),.071f,.43f);
                }
                if(eddy>0)Cyclone(eddy);
                if(bolt>0)Discharge(bolt);
            }

            void Cyclone(float eddy)
            {
                // The front rolls up around a hollow eye. Continue the
                // attached stream into the coil so the eye can stay open.
                var center=Blade?YZ(.74f,.64f):Chamber?YZ(.65f,-.24f):
                    Spur?YZ(.26f,.78f):V(.23f,.64f,.46f);
                float h=Blade?.36f:Chamber?.34f:Spur?.24f:.41f;
                float w=Blade?.46f:Chamber?-.36f:Spur?.37f:.4f;
                var foot=At(Spur?.18f:.32f);
                void Roll(float phase,float age,float radius,float thickness,float tint)
                {
                    if(age<=0)return;
                    float curl=Ease(.07f,.97f,eddy);
                    Vector3 Spiral(float u)
                    {
                        float angle=phase-.72f+(4.17f+4.84f*curl)*u;
                        float r=radius*(1-.77f*u);
                        return center+V(Twin?.13f*u:.12f*Sin(3.98f*u+phase),-h*r*Cos(angle),w*r*Sin(angle));
                    }
                    Vector3 Gale(float t)
                    {
                        var start=Spiral(0);
                        var lead=V(0,.23f,.16f);
                        var p=t<.19f?Curve(foot,foot+lead,start-Vector3.forward*(.33f*w),start,t/.19f):
                            Spiral((t-.19f)/.81f);
                        return Vector3.Lerp(foot,p,age);
                    }
                    Sweep(Gale,thickness*age,.086f*age,Cut.Quill,tint,-.77f,.45f,samples:66);
                }
                Roll(0,Ease(0,.67f,eddy),1,Spur?.084f:.121f,-.033f);
                Roll(.54f,Ease(.29f,1,eddy),1.25f,Spur?.044f:.064f,.18f);
            }

            void Discharge(float bolt)
            {
                // Keep a dark, solid branching conductor beneath the bright
                // leader. The next discharge splits at the elbow of the last.
                void Arc(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float radius,float age,int side)
                {
                    if(age<=0)return;
                    Vector3 Leader(float t)
                    {
                        float u=t*age*3;
                        return u<1?Vector3.Lerp(a,b,u):u<2?Vector3.Lerp(b,c,u-1):Vector3.Lerp(c,d,u-2);
                    }
                    Sweep(Leader,radius*age,.042f*age,Cut.Reed,-.11f,samples:30);
                    for(int face=-1;face<=1;face+=2)
                    {
                        Vector3 Wire(float t)=>Leader(t)+Vector3.right*(.039f*face*side*Ease(0,.12f,t)*Ease(1,.89f,t)*age);
                        Sweep(Wire,.34f*radius*age,.021f*age,Cut.Reed,.34f,samples:30);
                    }
                }
                var root=At(Spur?.05f:.22f);
                var first=Blade?YZ(.62f,-.11f):Chamber?YZ(.65f,.12f):
                    Spur?YZ(.38f,.39f):V(.14f,.57f,-.13f);
                var turn=Blade?YZ(.53f,.41f):Chamber?YZ(.58f,-.33f):
                    Spur?YZ(.09f,.64f):V(.24f,.5f,.36f);
                var tip=Blade?YZ(1.22f,.74f):Chamber?YZ(1.09f,-.57f):
                    Spur?YZ(.44f,1.23f):V(.37f,1.21f,.68f);
                float charge=Ease(0,.73f,bolt);
                float burst=Ease(.21f,.96f,bolt);
                Arc(root,first,turn,tip,Spur?.054f:.082f,charge,1);
                // Start forks on their moving leader even while it is growing.
                var node=Vector3.Lerp(root,first,charge*3);
                var split=Vector3.Lerp(node,turn,Clamp01(charge*3-1));
                var lift=Blade?YZ(1.06f,.18f):Chamber?YZ(1.02f,.35f):
                    Spur?YZ(.58f,.8f):V(.17f,1.02f,.12f);
                Arc(node,Vector3.Lerp(node,lift,.51f)+YZ(-.12f,.04f),lift-YZ(.13f,.16f),
                    lift,.041f,burst,1);
                var sweep=Blade?YZ(.83f,1.11f):Chamber?YZ(.83f,-.62f):
                    Spur?YZ(-.084f,1.06f):V(.39f,.61f,1.11f);
                Arc(split,Vector3.Lerp(split,sweep,.54f)+YZ(.1f,-.019f),sweep-YZ(.22f,.18f),
                    sweep,.035f,Ease(.37f,1,bolt),Twin?1:-1);
            }
        }
    }
}
