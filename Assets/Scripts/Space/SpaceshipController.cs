using UnityEngine;
using UnityEngine.InputSystem;

namespace Cortex.Space
{
    /// <summary>
    /// Arcade 6-DOF spaceship flight controller inspired by No Man's Sky.
    /// W/S: Thrust, Shift: Boost, A/D: Yaw, Q/E: Roll, Mouse: Pitch/Yaw, Space: Brake.
    /// </summary>
    public class SpaceshipController : MonoBehaviour
    {
        [Header("Thrust & Inertia")]
        [SerializeField] private float cruiseSpeed = 35f;
        [SerializeField] private float boostSpeed = 95f;
        [SerializeField] private float acceleration = 8.5f;
        [SerializeField] private float spaceDrag = 0.25f;

        [Header("Steering & Inertia")]
        [SerializeField] private float pitchSpeed = 65f;
        [SerializeField] private float yawSpeed = 65f;
        [SerializeField] private float rollSpeed = 95f;
        [SerializeField] private float mouseSensitivity = 1.6f;
        [SerializeField] private float turnResponsiveness = 4.2f;
        [SerializeField] private float brakeStrength = 0.9f;

        public float CurrentSpeed { get; private set; }
        public bool IsBoosting { get; private set; }

        private Vector3 _velocity;
        private Vector3 _angularVelocity;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (kb == null) return;

            if (kb.escapeKey.wasPressedThisFrame)
            {
                bool locked = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = locked;
            }

            float dt = Time.deltaTime;

            // Steering input (Mouse + Keyboard)
            float pitchInput = 0f;
            float yawInput = 0f;
            float rollInput = 0f;

            if (kb.upArrowKey.isPressed) pitchInput -= 1f;
            if (kb.downArrowKey.isPressed) pitchInput += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) yawInput -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) yawInput += 1f;
            if (kb.qKey.isPressed) rollInput += 1f;
            if (kb.eKey.isPressed) rollInput -= 1f;

            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yawInput += Mathf.Clamp(delta.x * 0.05f * mouseSensitivity, -1.5f, 1.5f);
                pitchInput += Mathf.Clamp(-delta.y * 0.05f * mouseSensitivity, -1.5f, 1.5f);
            }

            Vector3 targetAngularVel = new Vector3(
                pitchInput * pitchSpeed,
                yawInput * yawSpeed,
                rollInput * rollSpeed
            );
            _angularVelocity = Vector3.Lerp(_angularVelocity, targetAngularVel, 1f - Mathf.Exp(-turnResponsiveness * dt));

            transform.Rotate(
                _angularVelocity.x * dt,
                _angularVelocity.y * dt,
                _angularVelocity.z * dt,
                UnityEngine.Space.Self
            );

            // Thrust & Boost
            float thrustInput = 0f;
            if (kb.wKey.isPressed) thrustInput += 1f;
            if (kb.sKey.isPressed) thrustInput -= 0.5f;

            IsBoosting = kb.leftShiftKey.isPressed && thrustInput > 0f;
            float targetMaxSpeed = IsBoosting ? boostSpeed : cruiseSpeed;

            if (kb.spaceKey.isPressed)
            {
                _velocity = Vector3.Lerp(_velocity, Vector3.zero, 1f - Mathf.Exp(-brakeStrength * dt));
                if (_velocity.sqrMagnitude < 0.04f) _velocity = Vector3.zero;
            }
            else if (Mathf.Abs(thrustInput) > 0.01f)
            {
                Vector3 desiredVel = transform.forward * (thrustInput * targetMaxSpeed);
                _velocity = Vector3.Lerp(_velocity, desiredVel, 1f - Mathf.Exp(-acceleration * 0.18f * dt));
            }
            else
            {
                // Low space drag so the ship carries momentum and drifts naturally
                _velocity = Vector3.Lerp(_velocity, Vector3.zero, 1f - Mathf.Exp(-spaceDrag * dt));
            }

            transform.position += _velocity * dt;
            CurrentSpeed = _velocity.magnitude;
        }
    }
}
