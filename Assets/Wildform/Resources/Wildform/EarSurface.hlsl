// u is distance along the tissue, measured from the hinge. Adjacent
// layers of a fold share phase, including the fine cap on its rim.
void EarBend(inout float3 p,float4 d,float family,float path)
{
    float u=saturate(d.y),style=_EarStyle.x;
    float s=p.x<0?-1:1;
    float age=_AspectCue.z;
    float ripple=d.z+3.3*u-.21*s;
    float lift=sin(1.47*age-ripple);
    float bend=cos(1.47*age-ripple);
    float quick=sin(4.3*age-ripple*1.32);
    float roll=2.21*age-ripple;
    float3 tissue,mature;
    // Outward spread, vertical pull, curling towards the muzzle.
    if(family==1)
    {
        tissue=float3(.43*quick,.54*lift+.26*sin(11*age-2*ripple),.56*cos(roll+quick));
        mature=path==1?float3(.52*lift,.73*sin(roll),.91*cos(roll-3*u)):
            float3(.15*bend,.09*lift,.21*sin(roll));
    }
    else if(family==2)
    {
        tissue=float3(.14*bend,.16*quick,.26*lift);
        mature=path==3?.25*tissue:float3(.61*sin(roll),.55*lift-.39,.73*cos(roll-u));
    }
    else if(family==3)
    {
        float bloom=.5+.5*cos(.91*age-ripple*.72);
        tissue=float3(.43*lift,.3*bend,.71*cos(roll));
        mature=path==5?float3(.82*bloom-.21,.73*bloom-.28,.82*lift):
            float3(.3*quick,.27*lift,.48*sin(roll+5*u));
    }
    else if(family==4)
    {
        float squall=roll*1.25+.67*lift;
        tissue=float3(.58*quick,.71*sin(roll),.55*bend);
        mature=path==7?float3(.71*cos(squall),.65*sin(squall),.79*cos(squall-1.8*u)):
            .12*tissue+float3(.72,.83,-.5)*BackFlash(d.z,u);
    }
    else if(family==5)
    {
        float gather=age*.86-5*u-d.z+.69*lift;
        tissue=float3(.42*lift,.52*bend,.74*sin(roll));
        mature=path==9?float3(.85*lift,.68*sin(roll-u),1.13*bend):
            float3(.75*cos(gather),.58*sin(gather)-.4,.79*sin(gather-1.4*u));
    }
    else
    {
        tissue=float3(.35*lift,.59*bend,.43*cos(roll));
        mature=path==11?float3(.52+.45*bend,.69*lift,-.56*bend):
            float3(.57*cos(roll),.67*quick-.36,.89*sin(roll-2*u));
    }
    float3 motion=lerp(tissue,mature,_EarStyle.z);
    if(style==2)motion.z+=.41*motion.x;
    else if(style==3)motion.x+=.36*motion.y;
    else if(style==4)motion=motion.zxy*float3(.43,1,.86);
    else if(style==5)motion*=float3(.65,.53,1.2);
    else if(style==6)motion*=float3(.31,.76,1.28);
    else if(style==7)motion.y*=.51;
    else if(style==8)motion.xy=motion.xy+.39*motion.z;
    else if(style==9)motion.y+=.41*motion.x;
    float cue=abs(_AspectCue.x-_EarStyle.w)<.5?_AspectCue.y:0;
    float flex=d.w*_EarStyle.y*u*smoothstep(.08,.77,u);
    p+=float3(s,1,-1)*flex*(motion*(1+.36*cue)+float3(.23,.18,.4)*cue);
}

void EarLight(inout float3 c,float3 n,float3 v,float2 uv,inout float4 d,float2 family,float2 path)
{
    float u=saturate(d.y),phase=d.z;
    float time=_AspectCue.z;
    float breath=.5+.5*cos(5*u+phase-1.55*time);
    float rim=1-saturate(abs(dot(v,n)));
    float lace=pow(saturate(.5+.5*cos(17*u-1.67*phase+3*breath)),6);
    float glow=(.09*breath+.14*rim*rim+.057*lace)*family.y*smoothstep(.09,.85,u);
    float3 hue=sqrt(saturate(c));
    if(path.x==10)glow*=.29;
    if(path.x==9)hue=lerp(hue,lerp(float3(.36,.94,.86),float3(.97,.65,1),breath),path.y);
    if(path.x==12)glow+=.34*pow(breath,8)*lace*path.y;
    c+=hue*glow;
    // Each fan blade carries its own cross section. Keep the fine lines
    // in the same space as the moving fold on both faces of the ear.
    if(_EarStyle.x==6)
    {
        float x=abs(uv.x);
        float spine=1-smoothstep(.018,.093,x);
        float hem=smoothstep(.83,.98,x);
        float3 trim=0;
        if(family.x<1.5)
        {
            float fire=abs(uv.x+.21*sin(9*u+phase)*sin(3.14159*u));
            float seam=path.x==2?path.y:0;
            float core=lerp(1-smoothstep(.04,.36,fire),hem,seam);
            trim=float3(1,.56,.11)*core*(.31+.46*breath);
        }
        else if(family.x<2.5)
        {
            float cut=1-smoothstep(0,.057,abs(frac(3.4*u-.28*x+.11*sin(phase))-.5));
            trim=float3(.59,.95,1)*(.28*hem+.14*spine+.29*cut)*(path.x==4?1-path.y:1);
        }
        else if(family.x<3.5)
        {
            float vein=1-smoothstep(.025,.17,abs(sin(19*u-4*x+1.15*x*x)));
            trim=float3(.85,1,.38)*(.48*spine+.22*vein+.14*hem)*(1-path.y);
        }
        else if(family.x<4.5)
        {
            float strike=path.x==8?path.y:0;
            float arc=abs(uv.x+.48*strike*(abs(2*frac(3*u)-1)-.5));
            trim=float3(.57,.91,1)*(.24*hem+(1-smoothstep(.025,.12,arc))*(.14+strike));
        }
        else if(family.x<5.5)
            trim=lerp(float3(1,.57,.92),float3(.36,1,.94),breath)*(.46*hem+.17*lace);
        else
            trim=float3(1,.86,.44)*(.38*hem+spine*(.53+.38*breath));
        c+=trim*(.23+.57*family.y)*smoothstep(.045,.37,u);
    }
    d.z+=.23*sin(3*u+phase);
    // Share the six palettes without borrowing the dorsal motion.
    d.x-=6;
}
