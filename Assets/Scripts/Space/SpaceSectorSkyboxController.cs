using UnityEngine;

namespace Cortex.Space
{
    /// <summary>
    /// Smoothly crossfades the space skybox between 4 distinct sector backgrounds as the ship flies through space.
    /// </summary>
    public class SpaceSectorSkyboxController : MonoBehaviour
    {
        [System.Serializable]
        public struct SectorTheme
        {
            public string sectorName;
            public Material sourceMaterial;
        }

        [Header("References")]
        [SerializeField] private Transform playerShip;
        [SerializeField] private Material dynamicSkyboxMaterial;

        [Header("Sector Themes (0: +X/+Z, 1: -X/+Z, 2: +X/-Z, 3: -X/-Z)")]
        [SerializeField] private SectorTheme[] sectors = new SectorTheme[4];

        [Header("Transition")]
        [SerializeField] private float transitionDuration = 3.0f;

        public string CurrentSectorName { get; private set; }

        private int _currentIndex = 0;
        private int _targetIndex = 0;
        private float _blend = 0f;
        private bool _isTransitioning = false;
        private Material _runtimeSkybox;

        private static readonly int NebulaTexId = Shader.PropertyToID("_NebulaTex");
        private static readonly int StarTexId = Shader.PropertyToID("_StarTex");
        private static readonly int NebulaTintId = Shader.PropertyToID("_NebulaTint");
        private static readonly int NebulaIntId = Shader.PropertyToID("_NebulaIntensity");
        private static readonly int StarIntId = Shader.PropertyToID("_StarIntensity");

        private static readonly int NebulaTexBId = Shader.PropertyToID("_NebulaTexB");
        private static readonly int StarTexBId = Shader.PropertyToID("_StarTexB");
        private static readonly int NebulaTintBId = Shader.PropertyToID("_NebulaTintB");
        private static readonly int NebulaIntBId = Shader.PropertyToID("_NebulaIntensityB");
        private static readonly int StarIntBId = Shader.PropertyToID("_StarIntensityB");
        private static readonly int BlendId = Shader.PropertyToID("_Blend");

        private void Start()
        {
            if (playerShip == null)
            {
                var shipObj = GameObject.Find("PlayerShip");
                if (shipObj != null) playerShip = shipObj.transform;
            }

            if (dynamicSkyboxMaterial != null)
            {
                _runtimeSkybox = new Material(dynamicSkyboxMaterial);
                RenderSettings.skybox = _runtimeSkybox;
            }

            if (sectors != null && sectors.Length > 0)
            {
                _currentIndex = GetSectorIndex(playerShip != null ? playerShip.position : Vector3.zero);
                _targetIndex = _currentIndex;
                ApplySlotA(sectors[_currentIndex].sourceMaterial);
                if (_runtimeSkybox != null) _runtimeSkybox.SetFloat(BlendId, 0f);
                CurrentSectorName = sectors[_currentIndex].sectorName;
            }
        }

        private void Update()
        {
            if (playerShip == null || _runtimeSkybox == null || sectors == null || sectors.Length < 4) return;

            int desired = GetSectorIndex(playerShip.position);
            if (!_isTransitioning && desired != _currentIndex)
            {
                _targetIndex = desired;
                ApplySlotB(sectors[_targetIndex].sourceMaterial);
                _blend = 0f;
                _isTransitioning = true;
            }

            if (_isTransitioning)
            {
                _blend += Time.deltaTime / Mathf.Max(0.1f, transitionDuration);
                if (_blend >= 1f)
                {
                    _currentIndex = _targetIndex;
                    ApplySlotA(sectors[_currentIndex].sourceMaterial);
                    _runtimeSkybox.SetFloat(BlendId, 0f);
                    CurrentSectorName = sectors[_currentIndex].sectorName;
                    _isTransitioning = false;
                }
                else
                {
                    _runtimeSkybox.SetFloat(BlendId, Mathf.SmoothStep(0f, 1f, _blend));
                }
            }
        }

        private static int GetSectorIndex(Vector3 pos)
        {
            bool east = pos.x >= 0f;
            bool north = pos.z >= 0f;
            if (east && north) return 0;   // Veridia / Purple Nebula
            if (!east && north) return 1;  // Pyros / Blue Nebula
            if (east && !north) return 2;  // Solara / Green Nebula
            return 3;                      // Cryo Deep Void / Starfield
        }

        private void ApplySlotA(Material src)
        {
            if (src == null || _runtimeSkybox == null) return;
            _runtimeSkybox.SetTexture(NebulaTexId, src.GetTexture(NebulaTexId));
            _runtimeSkybox.SetTexture(StarTexId, src.GetTexture(StarTexId));
            _runtimeSkybox.SetColor(NebulaTintId, src.GetColor(NebulaTintId));
            _runtimeSkybox.SetFloat(NebulaIntId, src.GetFloat(NebulaIntId));
            _runtimeSkybox.SetFloat(StarIntId, src.GetFloat(StarIntId));
        }

        private void ApplySlotB(Material src)
        {
            if (src == null || _runtimeSkybox == null) return;
            _runtimeSkybox.SetTexture(NebulaTexBId, src.GetTexture(NebulaTexId));
            _runtimeSkybox.SetTexture(StarTexBId, src.GetTexture(StarTexId));
            _runtimeSkybox.SetColor(NebulaTintBId, src.GetColor(NebulaTintId));
            _runtimeSkybox.SetFloat(NebulaIntBId, src.GetFloat(NebulaIntId));
            _runtimeSkybox.SetFloat(StarIntBId, src.GetFloat(StarIntId));
        }
    }
}
