using UnityEngine;

namespace Cortex.Space
{
    /// <summary>
    /// Generates a distant procedural starfield and dense local space-dust speed streaks
    /// that stretch dynamically with ship velocity for a strong sense of speed.
    /// </summary>
    public class StarfieldGenerator : MonoBehaviour
    {
        [Header("Distant Stars")]
        [SerializeField] private int starCount = 1800;
        [SerializeField] private float minStarDistance = 11000f;
        [SerializeField] private float maxStarDistance = 16000f;
        [SerializeField] private float minStarSize = 18f;
        [SerializeField] private float maxStarSize = 45f;

        [Header("Local Space Dust & Boost Speed Lines")]
        [SerializeField] private int dustCount = 900;
        [SerializeField] private float dustRadius = 52f;
        [SerializeField] private SpaceshipController shipController;

        private Transform _followTarget;
        private ParticleSystem _starSystem;
        private ParticleSystem _dustSystem;
        private ParticleSystemRenderer _dustRenderer;
        private ParticleSystem.Particle[] _dustParticles;
        private float _boostStreakBlend;

        private void Start()
        {
            if (Camera.main != null) _followTarget = Camera.main.transform;
            if (shipController == null)
            {
                var shipObj = GameObject.Find("PlayerShip");
                if (shipObj != null) shipController = shipObj.GetComponent<SpaceshipController>();
            }

            Texture2D softTex = CreateSoftCircleTexture();
            CreateStarfield(softTex);
            CreateSpaceDust(softTex);
        }

        private void LateUpdate()
        {
            if (_followTarget == null)
            {
                if (Camera.main != null) _followTarget = Camera.main.transform;
                if (_followTarget == null) return;
            }

            if (_starSystem != null)
            {
                _starSystem.transform.position = _followTarget.position;
            }

            if (_dustSystem != null && _dustParticles != null)
            {
                int count = _dustSystem.GetParticles(_dustParticles);
                Vector3 center = _followTarget.position;
                Vector3 shipForward = shipController != null ? shipController.transform.forward : _followTarget.forward;
                float speed = shipController != null ? shipController.CurrentSpeed : 0f;
                bool boosting = shipController != null && shipController.IsBoosting;

                // Round floating dust normally; stretched speed lines ONLY when boosting
                if (_dustRenderer != null)
                {
                    _boostStreakBlend = Mathf.Lerp(_boostStreakBlend, boosting ? 1f : 0f, 1f - Mathf.Exp(-10f * Time.deltaTime));
                    if (_boostStreakBlend > 0.05f)
                    {
                        _dustRenderer.renderMode = ParticleSystemRenderMode.Stretch;
                        _dustRenderer.lengthScale = Mathf.Lerp(1.0f, 12.0f, _boostStreakBlend);
                    }
                    else
                    {
                        _dustRenderer.renderMode = ParticleSystemRenderMode.Billboard;
                        _dustRenderer.lengthScale = 1.0f;
                    }
                }

                // Assign relative velocity so StretchedBillboard aligns with travel direction
                Vector3 streakVel = -shipForward * Mathf.Max(0.5f, speed);
                float r2 = dustRadius * dustRadius;

                for (int i = 0; i < count; i++)
                {
                    _dustParticles[i].velocity = streakVel;
                    Vector3 offset = _dustParticles[i].position - center;
                    if (offset.sqrMagnitude > r2)
                    {
                        // Respawn ahead of the ship/camera so streaks continuously rush toward you
                        Vector3 respawnDir = Random.onUnitSphere;
                        if (speed > 2f && Vector3.Dot(respawnDir, shipForward) < 0f)
                        {
                            respawnDir = -respawnDir;
                        }
                        _dustParticles[i].position = center + respawnDir * (dustRadius * Random.Range(0.75f, 0.98f));
                    }
                }

                _dustSystem.SetParticles(_dustParticles, count);
            }
        }

        private void CreateStarfield(Texture2D softTex)
        {
            GameObject starObj = new GameObject("DistantStars");
            starObj.transform.SetParent(transform, false);

            _starSystem = starObj.AddComponent<ParticleSystem>();
            var main = _starSystem.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = starCount;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = _starSystem.emission;
            emission.enabled = false;
            var shape = _starSystem.shape;
            shape.enabled = false;

            var renderer = starObj.GetComponent<ParticleSystemRenderer>();
            renderer.material = CreateParticleMaterial(softTex);

            ParticleSystem.Particle[] stars = new ParticleSystem.Particle[starCount];
            Color[] palette =
            {
                new Color(0.95f, 0.97f, 1.0f, 1f),
                new Color(0.75f, 0.86f, 1.0f, 1f),
                new Color(1.0f, 0.92f, 0.76f, 1f),
                new Color(1.0f, 0.78f, 0.62f, 1f)
            };

            for (int i = 0; i < starCount; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                float dist = Random.Range(minStarDistance, maxStarDistance);
                stars[i].position = dir * dist;
                stars[i].startSize = Random.Range(minStarSize, maxStarSize);
                stars[i].startColor = palette[Random.Range(0, palette.Length)];
                stars[i].remainingLifetime = float.MaxValue;
                stars[i].startLifetime = float.MaxValue;
            }

            _starSystem.SetParticles(stars, starCount);
        }

        private void CreateSpaceDust(Texture2D softTex)
        {
            GameObject dustObj = new GameObject("SpaceDust");
            dustObj.transform.SetParent(transform, false);

            _dustSystem = dustObj.AddComponent<ParticleSystem>();
            var main = _dustSystem.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = dustCount;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = _dustSystem.emission;
            emission.enabled = false;
            var shape = _dustSystem.shape;
            shape.enabled = false;

            _dustRenderer = dustObj.GetComponent<ParticleSystemRenderer>();
            _dustRenderer.material = CreateParticleMaterial(softTex);
            _dustRenderer.renderMode = ParticleSystemRenderMode.Billboard;
            _dustRenderer.velocityScale = 0.035f;
            _dustRenderer.lengthScale = 1.0f;

            _dustParticles = new ParticleSystem.Particle[dustCount];
            Vector3 center = _followTarget != null ? _followTarget.position : Vector3.zero;

            for (int i = 0; i < dustCount; i++)
            {
                _dustParticles[i].position = center + Random.insideUnitSphere * dustRadius;
                _dustParticles[i].startSize = Random.Range(0.04f, 0.11f);
                _dustParticles[i].startColor = new Color(0.75f, 0.90f, 1.0f, Random.Range(0.18f, 0.38f));
                _dustParticles[i].remainingLifetime = float.MaxValue;
                _dustParticles[i].startLifetime = float.MaxValue;
            }

            _dustSystem.SetParticles(_dustParticles, dustCount);
        }

        private static Texture2D CreateSoftCircleTexture()
        {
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
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Material CreateParticleMaterial(Texture2D tex)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");

            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            return mat;
        }
    }
}
