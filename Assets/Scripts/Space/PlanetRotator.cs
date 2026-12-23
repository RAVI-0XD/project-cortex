using UnityEngine;

namespace Cortex.Space
{
    /// <summary>
    /// Slowly rotates a planet or moon around its local axis.
    /// </summary>
    public class PlanetRotator : MonoBehaviour
    {
        [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 1.2f, 0f);

        private void Update()
        {
            transform.Rotate(rotationSpeed * Time.deltaTime, UnityEngine.Space.Self);
        }
    }
}
