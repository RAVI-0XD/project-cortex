using System.Collections.Generic;
using UnityEngine;

namespace Cortex.Space
{
    /// <summary>
    /// Generates a thick 3D multi-layered accretion disc connected directly to the event horizon,
    /// high-speed orbiting dust particles, and a gravitational pull around the black hole.
    /// </summary>
    public class BlackHoleController : MonoBehaviour
    {
        [Header("Accretion Disc (3D Thick Multi-Layer)")]
        [SerializeField] private MeshFilter diskMeshFilter;
        [SerializeField] private float innerRadius = 0.48f;
        [SerializeField] private float outerRadius = 4.6f;
        [SerializeField] private float discThickness = 0.42f;
        [SerializeField] private int thicknessLayers = 6;
        [SerializeField] private int radialSegments = 96;
        [SerializeField] private int ringSubdivisions = 14;

        [Header("High-Speed Dust Swirl")]
        [SerializeField] private int dustParticleCount = 450;
        [SerializeField] private float dustOrbitSpeed = 110f;

        [Header("Gravity Well")]
        [SerializeField] private Transform playerShip;
        [SerializeField] private float gravityRange = 2800f;
        [SerializeField] private float maxPullSpeed = 35f;
        [SerializeField] private float eventHorizonRadius = 520f;

        private bool _inDangerZone;
        private float _distanceToShip;
        private ParticleSystem _dustSystem;
        private ParticleSystem.Particle[] _dustParticles;
        private float[] _dustRadii;
        private float[] _dustAngles;
        private float[] _dustHeights;
        private float[] _dustSpeeds;

        private void Awake()
        {
            if (diskMeshFilter != null)
            {
                BuildAccretionDiskMesh();
            }
        }

        private void Start()
        {
            if (playerShip == null)
            {
                var shipObj = GameObject.Find("PlayerShip");
                if (shipObj != null) playerShip = shipObj.transform;
            }

            CreateSwirlingDustParticles();
        }

        private void Update()
        {
            UpdateSwirlingDust(Time.deltaTime);

            if (playerShip == null) return;

            Vector3 toCenter = transform.position - playerShip.position;
            _distanceToShip = toCenter.magnitude;

            if (_distanceToShip < gravityRange && _distanceToShip > eventHorizonRadius * 0.5f)
            {
                float t = 1f - Mathf.Clamp01((_distanceToShip - eventHorizonRadius) / Mathf.Max(1f, gravityRange - eventHorizonRadius));
                float pull = t * t * maxPullSpeed;
                playerShip.position += toCenter.normalized * (pull * Time.deltaTime);
                _inDangerZone = _distanceToShip < eventHorizonRadius * 2.2f;
            }
            else
            {
                _inDangerZone = false;
            }
        }

        private void OnGUI()
        {
            if (!_inDangerZone) return;

            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = new Color(1f, 0.45f, 0.18f, 1f);
            GUI.Label(
                new Rect(0, 28, Screen.width, 36),
                $"WARNING: GRAVITY WELL DETECTED ({_distanceToShip:F0}m)",
                style
            );
        }

        private void CreateSwirlingDustParticles()
        {
            GameObject dustObj = new GameObject("HighSpeedDustSwirl");
            dustObj.transform.SetParent(transform, false);

            _dustSystem = dustObj.AddComponent<ParticleSystem>();
            var main = _dustSystem.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = dustParticleCount;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = _dustSystem.emission;
            emission.enabled = false;
            var shape = _dustSystem.shape;
            shape.enabled = false;

            var renderer = dustObj.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            renderer.material = mat;

            _dustParticles = new ParticleSystem.Particle[dustParticleCount];
            _dustRadii = new float[dustParticleCount];
            _dustAngles = new float[dustParticleCount];
            _dustHeights = new float[dustParticleCount];
            _dustSpeeds = new float[dustParticleCount];

            for (int i = 0; i < dustParticleCount; i++)
            {
                float rNorm = Mathf.Pow(Random.value, 0.7f);
                float radius = Mathf.Lerp(innerRadius * 1.05f, outerRadius * 1.05f, rNorm);
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float halfH = discThickness * 0.65f * (1f - rNorm * 0.6f);
                float y = Random.Range(-halfH, halfH);

                _dustRadii[i] = radius;
                _dustAngles[i] = angle;
                _dustHeights[i] = y;
                _dustSpeeds[i] = (dustOrbitSpeed * Mathf.Deg2Rad) / (0.35f + rNorm * 1.4f);

                _dustParticles[i].position = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
                _dustParticles[i].startSize = Random.Range(0.05f, 0.16f);
                _dustParticles[i].startColor = Color.Lerp(
                    new Color(1.0f, 0.85f, 0.45f, 0.9f),
                    new Color(0.95f, 0.35f, 0.15f, 0.65f),
                    rNorm
                );
                _dustParticles[i].remainingLifetime = float.MaxValue;
                _dustParticles[i].startLifetime = float.MaxValue;
            }

            _dustSystem.SetParticles(_dustParticles, dustParticleCount);
        }

        private void UpdateSwirlingDust(float dt)
        {
            if (_dustSystem == null || _dustParticles == null) return;

            for (int i = 0; i < dustParticleCount; i++)
            {
                _dustAngles[i] += _dustSpeeds[i] * dt;
                float r = _dustRadii[i];
                float a = _dustAngles[i];
                _dustParticles[i].position = new Vector3(Mathf.Cos(a) * r, _dustHeights[i], Mathf.Sin(a) * r);
            }

            _dustSystem.SetParticles(_dustParticles, dustParticleCount);
        }

        [ContextMenu("Rebuild Accretion Disk Mesh")]
        public void BuildAccretionDiskMesh()
        {
            if (diskMeshFilter == null) return;

            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> triangles = new List<int>();

            int layers = Mathf.Max(2, thicknessLayers);
            int stride = radialSegments + 1;

            for (int l = 0; l < layers; l++)
            {
                float layerNorm = layers == 1 ? 0f : (float)l / (layers - 1) * 2f - 1f;
                int baseVertexOffset = vertices.Count;

                for (int r = 0; r <= ringSubdivisions; r++)
                {
                    float rNorm = (float)r / ringSubdivisions;
                    float radius = Mathf.Lerp(innerRadius, outerRadius, rNorm);

                    float profile = Mathf.Sin(Mathf.Clamp01(rNorm * 1.1f) * Mathf.PI * 0.85f) + 0.25f * (1f - rNorm);
                    float y = layerNorm * (discThickness * 0.5f) * profile;

                    for (int s = 0; s <= radialSegments; s++)
                    {
                        float aNorm = (float)s / radialSegments;
                        float angle = aNorm * Mathf.PI * 2f;
                        vertices.Add(new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius));
                        normals.Add(layerNorm >= 0f ? Vector3.up : Vector3.down);
                        uvs.Add(new Vector2(rNorm, aNorm));
                    }
                }

                for (int r = 0; r < ringSubdivisions; r++)
                {
                    for (int s = 0; s < radialSegments; s++)
                    {
                        int i0 = baseVertexOffset + r * stride + s;
                        int i1 = i0 + 1;
                        int i2 = i0 + stride;
                        int i3 = i2 + 1;

                        triangles.Add(i0);
                        triangles.Add(i2);
                        triangles.Add(i1);

                        triangles.Add(i1);
                        triangles.Add(i2);
                        triangles.Add(i3);
                    }
                }
            }

            Mesh mesh = new Mesh { name = "ThickAccretionDiscMesh" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            diskMeshFilter.sharedMesh = mesh;
        }
    }
}
