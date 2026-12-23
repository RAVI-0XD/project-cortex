using UnityEngine;
using UnityEngine.InputSystem;

namespace Cortex.Space
{
    /// <summary>
    /// Adds organic flight feel to the ship model: gentle hover, steering bank tilt,
    /// and high-frequency engine shake while boosting.
    /// </summary>
    public class ShipFlightFeel : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpaceshipController shipController;
        [SerializeField] private Transform shipModel;

        [Header("Hover & Banking")]
        [SerializeField] private float hoverAmplitude = 0.06f;
        [SerializeField] private float hoverFrequency = 1.6f;
        [SerializeField] private float bankAngle = 14f;
        [SerializeField] private float bankSmooth = 7f;

        [Header("Boost Shake")]
        [SerializeField] private float boostShakePos = 0.008f;
        [SerializeField] private float boostShakeRot = 0.25f;
        [SerializeField] private float boostShakeFreq = 34f;

        private Vector3 _baseLocalPos;
        private Quaternion _baseLocalRot;
        private float _currentBank;
        private float _boostIntensity;

        private void Awake()
        {
            if (shipController == null) shipController = GetComponent<SpaceshipController>();
            if (shipModel == null && transform.childCount > 0) shipModel = transform.GetChild(0);

            if (shipModel != null)
            {
                _baseLocalPos = shipModel.localPosition;
                _baseLocalRot = shipModel.localRotation;
            }
        }

        private void Update()
        {
            if (shipModel == null) return;

            float dt = Time.deltaTime;
            float t = Time.time;

            // Gentle hover bobbing
            float hoverY = Mathf.Sin(t * hoverFrequency) * hoverAmplitude;
            float hoverX = Mathf.Cos(t * hoverFrequency * 0.7f) * (hoverAmplitude * 0.4f);

            // Steering bank input (visual tilt)
            float steerInput = 0f;
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) steerInput -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) steerInput += 1f;
            }
            if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
            {
                steerInput += Mathf.Clamp(Mouse.current.delta.ReadValue().x * 0.08f, -1f, 1f);
            }
            steerInput = Mathf.Clamp(steerInput, -1f, 1f);

            float targetBank = -steerInput * bankAngle;
            _currentBank = Mathf.Lerp(_currentBank, targetBank, 1f - Mathf.Exp(-bankSmooth * dt));

            // Smoothly ramp boost shake
            bool boosting = shipController != null && shipController.IsBoosting;
            _boostIntensity = Mathf.Lerp(_boostIntensity, boosting ? 1f : 0f, 1f - Mathf.Exp(-10f * dt));

            Vector3 shakeOffset = Vector3.zero;
            Vector3 shakeEuler = Vector3.zero;
            if (_boostIntensity > 0.01f)
            {
                float sx = (Mathf.PerlinNoise(t * boostShakeFreq, 1.3f) - 0.5f) * 2f;
                float sy = (Mathf.PerlinNoise(t * boostShakeFreq, 7.9f) - 0.5f) * 2f;
                float sz = (Mathf.PerlinNoise(t * boostShakeFreq, 14.2f) - 0.5f) * 2f;

                shakeOffset = new Vector3(sx, sy, sz * 0.5f) * (boostShakePos * _boostIntensity);
                shakeEuler = new Vector3(sy, sx, sz) * (boostShakeRot * _boostIntensity);
            }

            shipModel.localPosition = _baseLocalPos + new Vector3(hoverX, hoverY, 0f) + shakeOffset;

            // Apply bank around PlayerShip's forward axis, then model's base rotation (-90 Y)
            Quaternion bankRot = Quaternion.Euler(shakeEuler.x, shakeEuler.y, _currentBank + shakeEuler.z);
            shipModel.localRotation = bankRot * _baseLocalRot;
        }
    }
}
