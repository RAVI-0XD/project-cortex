using UnityEngine;

namespace Cortex.Space
{
    /// <summary>
    /// Smooth 3rd-person chase camera that follows the player's spaceship with dynamic FOV on boost.
    /// </summary>
    public class SpaceChaseCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 2.5f, -7.8f);
        [SerializeField] private float positionSmooth = 28f;
        [SerializeField] private float rotationSmooth = 18f;
        [SerializeField] private float maxLagDistance = 1.25f;
        [SerializeField] private float baseFov = 65f;
        [SerializeField] private float boostFov = 76f;
        [SerializeField] private float boostCamShake = 0.14f;
        [SerializeField] private float boostCamRotShake = 0.45f;
        [SerializeField] private float boostCamShakeFreq = 32f;

        private Camera _cam;
        private SpaceshipController _ship;
        private float _shakeBlend;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (target != null)
            {
                _ship = target.GetComponent<SpaceshipController>();
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;
            if (_ship == null) _ship = target.GetComponent<SpaceshipController>();

            float dt = Time.deltaTime;
            Vector3 desiredPos = target.TransformPoint(localOffset);
            Vector3 nextPos = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-positionSmooth * dt));
            Vector3 lagOffset = nextPos - desiredPos;
            if (lagOffset.magnitude > maxLagDistance)
            {
                nextPos = desiredPos + lagOffset.normalized * maxLagDistance;
            }
            if (_ship != null)
            {
                _shakeBlend = Mathf.Lerp(_shakeBlend, _ship.IsBoosting ? 1f : 0f, 1f - Mathf.Exp(-10f * dt));
                if (_shakeBlend > 0.01f)
                {
                    float t = Time.time * boostCamShakeFreq;
                    float sx = (Mathf.PerlinNoise(t, 3.1f) - 0.5f) * 2f * boostCamShake * _shakeBlend;
                    float sy = (Mathf.PerlinNoise(t, 9.7f) - 0.5f) * 2f * boostCamShake * _shakeBlend;
                    float sRoll = (Mathf.PerlinNoise(t, 17.4f) - 0.5f) * 2f * boostCamRotShake * _shakeBlend;
                    nextPos += transform.right * sx + transform.up * sy;
                    transform.rotation = transform.rotation * Quaternion.Euler(sy * 1.5f, sx * 1.5f, sRoll);
                }
            }

            transform.position = nextPos;

            Quaternion desiredRot = Quaternion.LookRotation(target.forward, target.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-rotationSmooth * dt));

            if (_cam != null && _ship != null)
            {
                float targetFov = _ship.IsBoosting ? boostFov : baseFov;
                _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFov, 1f - Mathf.Exp(-6f * dt));
            }
        }
    }
}
