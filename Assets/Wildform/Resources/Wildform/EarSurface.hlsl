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

void EarLight(inout float3 c,float3 n,float3 v,inout float4 d,float2 family,float2 path)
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
    d.z+=.23*sin(3*u+phase);
    // Share the six palettes without borrowing the dorsal motion.
    d.x-=6;
}
