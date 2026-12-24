using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A translation moves a whole moon around an ellipse without spinning
        // its crescent. A vortex instead rotates each point around the up axis.
        // Both motions use the same two displacement vectors in the shader.
        List<(int first,int end,Vector3 radial,Vector3 tangent,float speed,AspectMount axis,float ratio)> orbits;

        void Revolve(int first,Vector3 radial,Vector3 tangent,float speed)
        {
            orbits??=new();
            orbits.Add((first,mesh.Count,radial,tangent,speed,default,0));
        }

        void Whirlpool(int first,AspectMount axis,float ratio,float speed)
        {
            orbits??=new();
            orbits.Add((first,mesh.Count,default,default,speed,axis,ratio));
        }

        // Skin the orbit plane along with the part. Project its two vectors
        // into the local normal/tangent frame, choosing the tangent so that
        // the first displacement has no bitangent component. Only models
        // which actually circle need tangents or the eighth UV channel.
        void BindOrbits(Vector2[] paths)
        {
            var normals=model.normals;
            var tangents=new Vector4[mesh.Count];
            var radial=new Vector4[mesh.Count];
            var sweep=new Vector4[mesh.Count];
            for(int i=0;i<paths.Length;i++)
            {
                radial[i]=paths[i];
                tangents[i]=new Vector4(1,0,0,1);
            }
            foreach(var move in orbits)
            {
                for(int i=move.first;i<move.end;i++)
                {
                    var a=move.radial;
                    var b=move.tangent;
                    if(move.ratio>0)
                    {
                        var axis=move.axis;
                        var p=mesh.Position(i)-axis.Root;
                        float x=Vector3.Dot(p,axis.Across);
                        float z=Vector3.Dot(p,axis.Face);
                        a=axis.Across*x+axis.Face*z;
                        b=axis.Face*(x*move.ratio)-axis.Across*(z/move.ratio);
                    }
                    var n=normals[i].normalized;
                    if(n.sqrMagnitude<.01f)continue;
                    var t=Vector3.ProjectOnPlane(a,n).normalized;
                    if(t.sqrMagnitude<.01f)t=Vector3.Cross(n,Abs(n.y)<.86f?Vector3.up:Vector3.right).normalized;
                    tangents[i]=new Vector4(t.x,t.y,t.z,1);
                    radial[i].z=Vector3.Dot(a,n);
                    radial[i].w=Vector3.Dot(a,t);
                    sweep[i]=new Vector4(Vector3.Dot(b,n),Vector3.Dot(b,t),Vector3.Dot(b,Vector3.Cross(n,t)),move.speed);
                }
            }
            model.tangents=tangents;
            model.SetUVs(6,radial);
            model.SetUVs(7,sweep);
            orbits=null;
        }
    }
}
