using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A stock starts at a ring of the trunk (or the buried root of a
        // second brush). Some tips are cut into that same loft. The neutral
        // row between materials keeps their integer detail codes apart.
        readonly struct Stock
        {
            public readonly int Root,Sides,Rows,Seam;
            public readonly bool Separate;
            public int First=>Separate?Root:Root+Sides;
            public int End=>Root+(Seam+1)*Sides;
            public bool HasTip=>Seam<Rows;

            public Stock(int root,int sides,int rows,int seam,bool separate=false)
            {
                Root=root;Sides=sides;Rows=rows;Seam=seam;Separate=separate;
            }

            public float Tissue(int row)=>HasTip?Ease(Seam,Seam-Min(9,Seam/4),row):1;
        }

        Stock stock;
        List<Stock> brushes;
        void BrushStock(int start,int rows,int sides)
        {
            brushes??=new();
            brushes.Add(new Stock(start,sides,rows,RoundToInt(rows*.64f),true));
        }

        void TailStock()
        {
            // Lobes, locks, armour and free rays are separate meshes. Only
            // reserve a tip where the blade or brush is part of the loft.
            float tip=genes.Equipped(Slot.Tail) switch {
                Trait.SpadeTail=>.64f,
                Trait.Tail when Has(Branch.ClubTail)=>.72f,
                Trait.TaperTail when Has(Branch.Stinger)=>.74f,
                Trait.TaperTail when Has(Branch.Rattle)=>.65f,
                Trait.SpiritTails=>.64f,
                Trait.PlumeTail=>.52f,
                Trait.TuftTail=>.84f,
                Trait.SilkenTail=>.67f,
                _=>1
            };
            int seam=RoundToInt(tip*TailRings);
            stock=new Stock(tailStart-BodySides,BodySides,TailRings,seam);
        }

        void MapStock(Stock s,Trait? coat)
        {
            // Accessories retain the tail family, including with no skin
            // equipped. The living tissue has either a skin or no element.
            if(coat.HasValue && genes.AspectRank(coat.Value)==0)coat=null;
            for(int i=s.First;i<s.End;i++)
            {
                float k=coat.HasValue?s.Tissue((i-s.Root)/s.Sides):0;
                aspectOwners[i]=k>0?coat:null;
                aspectCoverage[i]=k;
            }
        }

        static void ClearStockMaterial(Stock s,Vector4[] field)
        {
            System.Array.Clear(field,s.First,s.End-s.First);
            // TailDock is the shader's transition to a solid tip. Even
            // a foil or a brush must first cross a dock vertex, otherwise
            // interpolating a material ID could select unrelated effects.
            if(s.HasTip)
                for(int i=s.End;i<s.End+s.Sides;i++)
                    if(field[i].x>0)field[i]=new Vector4((int)Detail.TailDock,field[i].y,field[i].z,0);
        }

        // Unroll markings on the fitted stock. A vertical fluke can have
        // dozens of rings at the same Z, and a hanging brush can drop below
        // the belly. In material space each section faces down the spine.
        void ProjectStock(Stock s)
        {
            float station=mesh.Station(tailStart-BodySides);
            var previous=Vector3.zero;
            float distance=0;
            for(int row=0;row<=s.Seam;row++)
            {
                int first=s.Root+row*s.Sides;
                Vector3 center=Vector3.zero;
                for(int j=0;j<s.Sides;j++)center+=mesh.Position(first+j);
                center/=s.Sides;
                if(row>0)distance+=Vector3.Distance(previous,center);
                previous=center;
                float weight=(s.Separate?1:Ease(0,.34f,distance))*s.Tissue(row);
                if(weight<=0)continue;
                float rx=.5f*Vector3.Distance(mesh.Position(first),mesh.Position(first+s.Sides/2));
                float ry=.5f*Vector3.Distance(mesh.Position(first+s.Sides/4),mesh.Position(first+3*s.Sides/4));
                for(int j=0;j<s.Sides;j++)
                {
                    var uv=mesh.Parameters(first+j);
                    mesh.CoatCoordinates(first+j,new Vector3(rx*uv.x,lift+ry*uv.y,station+distance),weight);
                }
            }
        }

        // Sample the actual curved stock. Ring centres give a stable length
        // through a bend, and opposite meridians follow the twist of a paddle
        // without wrapping the dorsal scales around to the underside.
        void CoverStock(Stock s,Trait? skin)
        {
            int sides=s.Sides;
            float join=TailJoin();
            float distance=0;
            bool sculpt=coatGrowth!=null;
            bool rooted=RootedHide;
            var art=sculpt?coatGrowth.Art:default;
            float strength=art.Strength;
            float bulk=sculpt?GrainDepth(skin.Value,strength):0;
            float span=Max(1.5f,join-NeckBase);
            float u0=CoatLength(join);
            int rumpStart=tailStart-BodySides;
            var previous=Vector3.zero;
            for(int row=0;row<=s.Seam;row++)
            {
                int first=s.Root+row*sides;
                var center=Vector3.zero;
                for(int j=0;j<sides;j++)center+=mesh.Position(first+j);
                center/=sides;
                if(row>0)distance+=Vector3.Distance(previous,center);
                previous=center;
                if(row==0 && !s.Separate)continue;
                float fraction=row/(float)s.Rows;
                float tissue=s.Tissue(row);
                float room=Ease(0,.16f,distance)*Ease(1,.88f,fraction);
                // Continue the body's wave and braid at the join. Limit
                // frequencies on stretched stocks to what the rings resolve.
                float u=u0+Min(CoatLength(join+distance)-u0,row*.096f);
                float arc=Min(.76f*distance/span,row*.008f);
                for(int j=0;j<sides;j++)
                {
                    int i=first+j;
                    int lane=RoundToInt(j*(float)BodySides/sides)%BodySides;
                    float a=2*PI*j/sides;
                    var baseTone=mesh.Pigment(rumpStart+lane);
                    mesh.Tint(i,baseTone,tissue);
                    if(!sculpt || tissue<=0)continue;
                    float top=Sin(a);
                    var site=new CoatSite(this,u,Repeat(a+PI*.5f,2*PI)-PI,1,false,join,arc);
                    float cover=SpreadOnBody(site,join,strength)*tissue;
                    if(cover<.0001f)continue;
                    var d=mesh.Position(i)-center;
                    float free=room*Ease(-1,-.43f,top);
                    CoatSample sample;
                    float amount;
                    if(rooted)
                    {
                        // Rooted hide grows interlacing cambium in place of
                        // the broad hide folds. Keep its roots under the fins.
                        float twist=5*a+2.86f*(u-u0);
                        float band=Pow(.5f+.5f*Cos(twist+.61f*Sin(4*u-a)),3);
                        float cross=Pow(.5f+.5f*Cos(7*a-3.4f*(u-u0)),5);
                        float root=Max(band,cross*.73f);
                        var tint=Mix(Hex(0x42201c),Cambium(fraction,twist,a),root);
                        sample=new CoatSample(.21f*root,tint,.33f*root);
                        amount=free*sample.Lift*bulk;
                        cover*=Ease(0,.18f,distance);
                    }
                    else
                    {
                        var contour=coatGrowth.At(site);
                        // Narrow stocks need the same engraving as the torso,
                        // without the torso's large crests displacing the fins.
                        float crest=free*.24f;
                        sample=coatGrowth.Highlight(SkinDesign(skin.Value,site,art),crest*contour.Edge);
                        amount=free*sample.Lift*bulk+crest*contour.Rise;
                    }
                    var shift=d*(Clamp(amount,-.09f,.24f)*cover);
                    if(shift.y<0)shift.y=Max(shift.y,-Max(0,mesh.Position(i).y-.035f)*.36f);
                    Emboss(i,site,sample,cover,strength,shift,distance);
                }
            }
        }
    }
}
