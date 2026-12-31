using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed class Glade : IDisposable
    {
        readonly Camera camera;
        readonly Transform platform;
        readonly Material woods, stone;
        readonly Mesh disc, sky;
        readonly GameObject backdrop;
        readonly Fireflies motes;
        float distance, radius, time, focus, yaw, pitch;
        Vector3 target;
        float turn = 32, angle = 13, zoom = 1;
        Vector2 gaitView;
        bool snapped;
        bool manual;
        const float FieldOfView = 20;
        public float Zoom => zoom;

        public Glade(Camera view)
        {
            camera = view;
            camera.fieldOfView = FieldOfView;
            camera.nearClipPlane = .044f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex(0x346655);
            camera.allowHDR = true;
            var settings = camera.GetUniversalAdditionalCameraData();
            settings.renderPostProcessing = true;
            settings.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            settings.antialiasingQuality = AntialiasingQuality.High;
            settings.volumeLayerMask = 1;
            var grading = view.gameObject.AddComponent<Volume>();
            grading.isGlobal = true;
            grading.priority = 99;
            grading.profile.Add<Tonemapping>().mode.Override(TonemappingMode.None);
            grading.profile.Add<Bloom>().intensity.Override(.10f);
            var sun = RenderSettings.sun;
            if (!sun) sun = UnityEngine.Object.FindFirstObjectByType<Light>();
            if (sun)
            {
                RenderSettings.sun = sun;
                sun.transform.rotation = Quaternion.LookRotation(new Vector3(.44f,-.835f,.331f));
                sun.shadows = LightShadows.Soft;
                sun.shadowBias = .25f;
                sun.shadowNormalBias = .28f;
            }
            woods = new Material(Resources.Load<Shader>("Wildform/Distance"));
            woods.mainTexture = Resources.Load<Texture2D>("Wildform/Glade");
            stone = new Material(Resources.Load<Shader>("Wildform/Pedestal"));
            sky = new Mesh {
                name = "Distant woodland",
                vertices = new[]{new Vector3(-1,-1,0),new Vector3(1,-1,0),new Vector3(1,1,0),new Vector3(-1,1,0)},
                triangles = new[]{0,1,2,2,3,0}
            };
            backdrop = Place("Glade",sky,woods);
            backdrop.transform.SetParent(camera.transform,false);
            backdrop.transform.localPosition = new Vector3(0,0,15);
            disc = Platform();
            platform = Place("Sun dial",disc,stone).transform;
            motes = new Fireflies();
        }

        static GameObject Place(string name, Mesh mesh, Material material)
        {
            var obj = new GameObject(name);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = obj.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return obj;
        }

        public void Orbit(Vector2 delta)
        {
            // Pick up the current view on the first drag and keep it across
            // subsequent speed changes, edits and ability previews.
            turn+=gaitView.x;
            angle+=gaitView.y;
            gaitView=default;
            manual = true;
            turn = Repeat(turn+delta.x+180,360)-180;
            angle = Clamp(angle+delta.y,-85,87);
        }

        public void Magnify(float amount) => zoom = Clamp(zoom*Exp(amount),.64f,2.2f);

        public void Reset(bool snap = false)
        {
            manual = false;
            gaitView=default;
            turn = 32;
            angle = 13;
            zoom = 1;
            if (snap) snapped = false;
        }

        // An edit that completes a recipe gets its intended view regardless of
        // order. Look down on low bodies as they grow, unless the player has
        // already chosen an orbit. Changing a rank never resets their zoom.
        public void Suggest(Genome genes)
        {
            if(manual)return;
            int match=Form.RecipeIndexOf(genes);
            if(match>=0)
            {
                var form=Form.RecipeAt(match);
                turn=form.Angle;
                angle=Min(65,form.Elevation);
                return;
            }
            else if(genes.Has(Trait.Mantled) && genes.Has(Trait.ArmCrown))turn=49;
            else if(genes.Has(Trait.Sinuous) && !genes.Equipped(Slot.Legs).HasValue)turn=52;
            bool overhead=genes.Has(Trait.Sinuous) || genes.Has(Trait.Mantled) || genes.AspectRank(Trait.Shell)>0
                || genes[Branch.MosaicWings]>0 || genes[Branch.SailWings]>0 || genes[Branch.CrescentWings]>0;
            angle=overhead?Min(65,Form.ElevationFor(genes)):13;
            // Long, low frames and spread veined wings read best from above,
            // even after saving and reloading a custom build.
            if(genes.Has(Trait.Segmented))
                angle=Max(angle,genes.Has(Trait.MothWings)?Lerp(29,46,InverseLerp(6,12,genes[Modifier.Segments])):24);
        }

        public void SetAngle(float degrees,float elevation=13)
        {
            Reset();
            turn=degrees;
            angle=elevation;
        }

        // Offer a natural side view of a new tail, unless the player is directing the camera.
        public void Reveal(Trait part)
        {
            if (manual) return;
            turn=Catalogue.Get(part).Slot switch {
                Slot.Tail => part==Trait.SpiritTails?44:69,
                Slot.Sides or Slot.Feet or Slot.Legs => 46,
                Slot.Back => part==Trait.Mane?28:61,
                Slot.Head => 38,
                Slot.Neck => 63,
                Slot.Build => part==Trait.Sinuous || part==Trait.Streamlined ? 64 : 43,
                Slot.Eyes or Slot.Ears => 19,
                Slot.Mouth or Slot.Crown => 29,
                _ => part==Trait.Length ? 69 : turn
            };
        }

        public void Frame(Creature creature, float dt, float horizontalCenter, bool title, bool photo, float wave)
        {
            time += dt;
            float t = snapped ? 1-Exp(-9*dt) : 1;
            float speed = snapped ? 1-Exp(-21*dt) : 1;
            if(!manual)
            {
                var guide=title?Vector2.zero:creature.MovementView(turn);
                gaitView=Vector2.Lerp(gaitView,guide,1-Exp(-5*dt));
            }
            yaw = Repeat(LerpAngle(yaw,turn+gaitView.x+(title ? 6*Sin(time*.33f) : 0),speed),360);
            pitch = Lerp(pitch,angle+gaitView.y,speed);
            focus = Lerp(focus,horizontalCenter,t);
            var go = creature.Bounds;
            Quaternion look=Quaternion.Euler(pitch,-yaw,0);
            var view=creature.ViewBounds(look);
            float curl=creature.ContinuousShadow?1:creature.Genes.Level(Trait.Sinuous);
            float desiredRadius=Max(1.88f,Max(go.size.y*.818f,creature.Length*.64f+.541f));
            desiredRadius=Max(desiredRadius,go.size.z*.65f*curl);
            float groundZ=Lerp(creature.Midpoint,go.center.z,curl);
            desiredRadius=Max(desiredRadius,creature.SupportRadius*1.125f);
            float available=(title?.483f:photo?.925f:horizontalCenter*1.91f)*camera.aspect;
            float vertical=(title?.612f:photo?.683f:.542f)+(photo?.068f:.039f)*creature.FlightBlend;
            float span=Max(view.size.y/vertical,view.size.x/(available*.923f));
            float padding=creature.Genes.Has(Trait.BatWings)||creature.Genes.Has(Trait.Wings)?1.079f:1.025f;
            // Looking down the length of a creature brings one end much
            // closer to the lens. Reserve that depth as the view foreshortens.
            float depth=view.extents.z;
            float perspective=Lerp(.57f,1.146f,Ease(.197f,.743f,depth/span));
            float desired=(span*padding/(2*Tan(FieldOfView*Deg2Rad*.5f))+perspective*depth)/zoom;
            radius = Lerp(radius,desiredRadius,t);
            // During an orbit, follow the silhouette and pull back as quickly
            // as the view turns. Ease back in when the silhouette narrows.
            distance = Lerp(distance,desired,desired>distance?speed:t);
            target=Vector3.Lerp(target,go.center+look*view.center,manual?speed:t);
            camera.transform.SetPositionAndRotation(target-look*Vector3.forward*distance,look);
            // An open wingspan can push the camera hundreds of units back.
            // Keep a full diagonal beyond the smoothed focus for the moving
            // creature and its platform, in both culling and projection.
            camera.farClipPlane = Max(80, distance + 2*Max(view.extents.magnitude,radius));
            var projection = Matrix4x4.Perspective(FieldOfView,camera.aspect,camera.nearClipPlane,camera.farClipPlane);
            projection.m02 = 1-2*focus;
            projection.m12 = title ? -.032f : (photo ? 0 : -.078f);
            camera.projectionMatrix = projection;
            platform.position = new Vector3(0,-.001f,groundZ);
            platform.localScale = Vector3.one*radius;
            platform.gameObject.SetActive(pitch>-.4f);
            stone.SetVector("_Contact",new Vector4(creature.Diameter*(.62f-.25f*curl),Lerp(creature.Length*.6f,go.size.z*.58f,curl),groundZ,creature.FloatHeight));
            stone.SetVectorArray("_Tracks",creature.Tracks);
            stone.SetFloat("_ContinuousShadow",creature.ContinuousShadow?1:0);
            stone.SetFloat("_Supports",creature.HasLegs?1:curl);
            stone.SetVector("_Bloom",new Vector4(.19f+.73f*wave,Sin(wave*PI),0,0));
            woods.SetVector("_View",new Vector4(.027f*Sin(yaw*Deg2Rad),-.023f*Sin(pitch*Deg2Rad),
                (title ? .59f : 1.465f)+Max(0,zoom-1),title?1:0));
            motes.Float(camera,creature,dt);
            snapped = true;
        }

        public void Burst(Creature creature, bool strong, Trait? trait = null) => motes.Burst(creature,strong,trait);

#if UNITY_WEBGL && !UNITY_EDITOR
        // Render just the glade camera, without the screen-space editor. Keep the
        // current orbit and pose but fit the entire silhouette, even when zoomed.
        internal byte[] Portrait(Creature creature)
        {
            const int width=640, height=480;
            const float aspect=width/(float)height;
            var active=RenderTexture.active;
            var previous=camera.targetTexture;
            var position=camera.transform.position;
            var projection=camera.projectionMatrix;
            var target=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
            Texture2D image=null;
            try
            {
                var look=camera.transform.rotation;
                var view=creature.ViewBounds(look);
                float span=Max(view.size.x/(aspect*.84f),view.size.y/.75f);
                float range=span/(2*Tan(FieldOfView*Deg2Rad*.5f))+view.extents.z;
                camera.targetTexture=target;
                camera.transform.position=creature.Bounds.center+look*(view.center-Vector3.forward*range);
                camera.projectionMatrix=Matrix4x4.Perspective(FieldOfView,aspect,camera.nearClipPlane,
                    Max(camera.farClipPlane,range+2*Max(radius,view.extents.magnitude)));
                camera.Render();
                RenderTexture.active=target;
                image=new Texture2D(width,height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,width,height),0,0,false);
                var jpeg=image.EncodeToJPG(80);
                return jpeg.Length<=160000 ? jpeg : image.EncodeToJPG(62);
            }
            finally
            {
                camera.targetTexture=previous;
                camera.transform.position=position;
                camera.projectionMatrix=projection;
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);
                if (image) UnityEngine.Object.Destroy(image);
            }
        }
#endif

        static Mesh Platform()
        {
            var s = new Sculpt();
            const int sides = 180;
            void Ring(float radius, float y, int tint, Finish finish, bool connect)
            {
                int first = s.Count;
                for (int j = 0; j < sides; j++)
                {
                    float a = PI*2*j/sides;
                    s.Point(new Vector3(Cos(a)*radius,y,Sin(a)*radius),Hex(tint),0,finish);
                }
                if (connect) s.Band(first-sides,sides);
            }
            Ring(.0001f,0,0x9faf80,Finish.Stone,false);
            Ring(.75f,0,0x90a878,Finish.Stone,true);
            Ring(.965f,-.001f,0x6d8763,Finish.Stone,true);
            Ring(1,-.036f,0x687b60,Finish.Stone,true);
            Ring(.998f,-.076f,0x495c54,Finish.Stone,true);
            Ring(.975f,-.085f,0x354b46,Finish.Stone,true);
            Ring(.975f,-.084f,0xe8c473,Finish.Gold,false);
            Ring(.982f,-.092f,0xc69448,Finish.Gold,true);
            Ring(.979f,-.099f,0x915b32,Finish.Gold,true);
            Ring(.97f,-.098f,0x283c37,Finish.Stone,false);
            Ring(.955f,-.191f,0x384e46,Finish.Stone,true);
            Ring(.99f,-.214f,0x475d4a,Finish.Stone,true);
            Ring(.97f,-.258f,0x293938,Finish.Stone,true);
            Ring(.75f,-.281f,0x192933,Finish.Stone,true);
            var rng = new System.Random(47);
            float Random01() => (float)rng.NextDouble();
            // Break the rigid outline with moss, ferns and lobed woodland flowers.
            for (int i = 0; i < 25; i++)
            {
                float a = 2*PI*i/25+.084f*Random01();
                Vector3 radial = new(Cos(a),0,Sin(a));
                Vector3 tan = new(-Sin(a),0,Cos(a));
                Vector3 start = radial*(.969f+.012f*Random01());
                float size = .52f+.67f*Random01();
                for (int j = -2; j <= 2; j++)
                {
                    var at = start+tan*(j*.036f)+Vector3.up*(-.023f+.014f*Random01());
                    var moss = Mix(Hex(0x337552),Hex(0x99b942),Random01());
                    s.Oval(at,new Vector3(.066f,.041f,.061f)*size,moss,0,Finish.Leaf,default,8,6,Hex(0x36543d));
                }
                for (int j = 0; j < 13; j++)
                {
                    var basePoint = start+tan*((Random01()-.5f)*.148f);
                    var tip = basePoint+(radial*((Random01()-.21f)*.149f)+Vector3.up*(.023f+.115f*Random01())+
                        tan*((Random01()-.5f)*.181f))*size;
                    var bend = (basePoint+tip)*.5f+Vector3.up*(.042f*size);
                    var top = Mix(Hex(0x71bc59),Hex(0xd4e64c),Random01());
                    s.Tube(t=>Curve(basePoint,bend,tip,t),
                        t=>new Vector2(.022f,.005f)*(Sin(t*PI)*size),
                        t=>Mix(Hex(0x1e6041),top,t),_=>0,Finish.Leaf,6,5,tan);
                }
                if (i%3==1) continue;
                for (int j = 0; j < 3; j++)
                {
                    var at = start+tan*((j-1)*.058f);
                    Vector3 flower = at+Vector3.up*((.065f+Random01()*.053f)*size)+radial*.028f;
                    float r = .014f+.014f*Random01();
                    s.Stem(at,(at+flower)*.5f+tan*.02f,flower,.003f,.003f,Hex(0x429657),Hex(0xa2c338),0,Finish.Leaf,4,5);
                    var tint = j==0 ? Hex(0xff9949) : Hex(0xfff7ce);
                    for (int petal = 0; petal < 5; petal++)
                    {
                        float u = petal*2*PI/5;
                        var dir = tan*Cos(u)+(Vector3.up-radial)*.707f*Sin(u);
                        s.Oval(flower+dir*r*.74f,Vector3.one*r*.63f,tint,0,Finish.Leaf,default,7,5);
                    }
                    s.Oval(flower+(Vector3.up+radial)*r*.26f,Vector3.one*(r*.54f),Hex(0xffae19),0,Finish.Leaf,default,7,5);
                }
            }
            return s.MakeMesh("Woodland dais");
        }

        public void Dispose()
        {
            motes.Dispose();
            if (platform) UnityEngine.Object.Destroy(platform.gameObject);
            foreach (var obj in new UnityEngine.Object[]{sky,disc,woods,stone,backdrop})
                if (obj) UnityEngine.Object.Destroy(obj);
        }
    }
}
