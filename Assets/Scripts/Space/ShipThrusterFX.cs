using UnityEngine;
using UnityEngine.InputSystem;

namespace Cortex.Space
{
    /// <summary>
    /// Animates tapered afterburner plasma cones, soft circular ember sparks,
    /// and thruster point lights for idle, cruise, and heavy boost.
    /// </summary>
    public class ShipThrusterFX : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpaceshipController shipController;
        [SerializeField] private Transform[] flameCones;
        [SerializeField] private ParticleSystem[] fireParticles;
        [SerializeField] private Light[] thrusterLights;

        [Header("Afterburner Jet Scale")]
        [SerializeField] private Vector3 idleScale = new Vector3(0.11f, 0.11f, 0.25f);
        [SerializeField] private Vector3 cruiseScale = new Vector3(0.15f, 0.15f, 0.70f);
        [SerializeField] private Vector3 boostScale = new Vector3(0.22f, 0.22f, 1.55f);

        [Header("Spark Trail Rates")]
        [SerializeField] private float idleRate = 8f;
        [SerializeField] private float cruiseRate = 28f;
        [SerializeField] private float boostRate = 85f;

        private float _blend;
        private Material[] _coneMaterials;
        private static readonly int IntensityId = Shader.PropertyToID("_Intensity");
        private static readonly int SpeedId = Shader.PropertyToID("_Speed");

        private void Awake()
        {
            if (shipController == null)
            {
                shipController = GetComponent<SpaceshipController>();
            }

            if (flameCones != null)
            {
                Mesh coneMesh = BuildTaperedJetMesh();
                _coneMaterials = new Material[flameCones.Length];
                for (int i = 0; i < flameCones.Length; i++)
                {
                    if (flameCones[i] == null) continue;
                    var mf = flameCones[i].GetComponent<MeshFilter>();
                    if (mf != null) mf.sharedMesh = coneMesh;
                    var mr = flameCones[i].GetComponent<MeshRenderer>();
                    if (mr != null) _coneMaterials[i] = mr.material;
                }
            }

            ApplySoftCircleTextureToParticles();
        }

        private void Update()
        {
            bool thrusting = Keyboard.current != null && Keyboard.current.wKey.isPressed;
            bool boosting = shipController != null && shipController.IsBoosting;

            float target = boosting ? 2f : (thrusting ? 1f : 0f);
            _blend = Mathf.Lerp(_blend, target, 1f - Mathf.Exp(-12f * Time.deltaTime));

            float flicker = 0.92f + 0.16f * Mathf.PerlinNoise(Time.time * 32f, 0f);

            Vector3 targetScale = _blend <= 1f
                ? Vector3.Lerp(idleScale, cruiseScale, _blend)
                : Vector3.Lerp(cruiseScale, boostScale, _blend - 1f);
            targetScale.z *= flicker;

            float shaderIntensity = _blend <= 1f
                ? Mathf.Lerp(0.8f, 1.6f, _blend)
                : Mathf.Lerp(1.6f, 3.0f, _blend - 1f);
            float shaderSpeed = _blend <= 1f
                ? Mathf.Lerp(8f, 14f, _blend)
                : Mathf.Lerp(14f, 24f, _blend - 1f);

            if (flameCones != null)
            {
                for (int i = 0; i < flameCones.Length; i++)
                {
                    if (flameCones[i] != null) flameCones[i].localScale = targetScale;
                    if (_coneMaterials != null && i < _coneMaterials.Length && _coneMaterials[i] != null)
                    {
                        _coneMaterials[i].SetFloat(IntensityId, shaderIntensity * flicker);
                        _coneMaterials[i].SetFloat(SpeedId, shaderSpeed);
                    }
                }
            }

            float rate = _blend <= 1f
                ? Mathf.Lerp(idleRate, cruiseRate, _blend)
                : Mathf.Lerp(cruiseRate, boostRate, _blend - 1f);

            float speedMult = _blend <= 1f
                ? Mathf.Lerp(3f, 7f, _blend)
                : Mathf.Lerp(7f, 14f, _blend - 1f);

            float sizeMult = _blend <= 1f
                ? Mathf.Lerp(0.03f, 0.05f, _blend)
                : Mathf.Lerp(0.05f, 0.09f, _blend - 1f);

            if (fireParticles != null)
            {
                foreach (var ps in fireParticles)
                {
                    if (ps == null) continue;
                    var emission = ps.emission;
                    emission.rateOverTime = rate;
                    var main = ps.main;
                    main.startSpeed = speedMult;
                    main.startSize = sizeMult;
                }
            }

            if (thrusterLights != null)
            {
                float intensity = (_blend <= 1f
                    ? Mathf.Lerp(0.8f, 2.5f, _blend)
                    : Mathf.Lerp(2.5f, 6.5f, _blend - 1f)) * flicker;

                foreach (var l in thrusterLights)
                {
                    if (l != null) l.intensity = intensity;
                }
            }
        }

        private void ApplySoftCircleTextureToParticles()
        {
            if (fireParticles == null) return;

            const int size = 32;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();

            foreach (var ps in fireParticles)
            {
                if (ps == null) continue;
                var r = ps.GetComponent<ParticleSystemRenderer>();
                if (r != null && r.material != null)
                {
                    if (r.material.HasProperty("_BaseMap")) r.material.SetTexture("_BaseMap", tex);
                    if (r.material.HasProperty("_MainTex")) r.material.SetTexture("_MainTex", tex);
                }
            }
        }

        /// <summary>
        /// Builds a tapered jet cone extending from z = 0 (nozzle) to z = -1 (tip).
        /// </summary>
        public static Mesh BuildTaperedJetMesh(int segments = 24, int rings = 8)
        {
            Mesh mesh = new Mesh { name = "TaperedJetMesh" };
            int vertCount = (rings + 1) * (segments + 1);
            Vector3[] verts = new Vector3[vertCount];
            Vector3[] norms = new Vector3[vertCount];
            Vector2[] uvs = new Vector2[vertCount];
            int[] tris = new int[rings * segments * 6];

            int v = 0;
            for (int r = 0; r <= rings; r++)
            {
                float t = (float)r / rings; // 0 = nozzle, 1 = tip
                float radius = Mathf.Lerp(1.0f, 0.08f, Mathf.Pow(t, 0.75f));
                float z = -t;

                for (int s = 0; s <= segments; s++)
                {
                    float a = (float)s / segments * Mathf.PI * 2f;
                    float c = Mathf.Cos(a);
                    float sn = Mathf.Sin(a);
                    verts[v] = new Vector3(c * radius, sn * radius, z);
                    norms[v] = new Vector3(c, sn, 0.25f).normalized;
                    uvs[v] = new Vector2((float)s / segments, t);
                    v++;
                }
            }

            int idx = 0;
            int stride = segments + 1;
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int i0 = r * stride + s;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;

                    tris[idx++] = i0;
                    tris[idx++] = i1;
                    tris[idx++] = i2;

                    tris[idx++] = i1;
                    tris[idx++] = i3;
                    tris[idx++] = i2;
                }
            }

            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
