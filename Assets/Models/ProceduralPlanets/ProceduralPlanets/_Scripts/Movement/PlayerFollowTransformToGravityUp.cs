using UnityEngine;

public class PlayerFollowTransformToGravityUp : MonoBehaviour
{
    [SerializeField] private GravityAffected gravity = null;

    [SerializeField] private float followDamping = 0.1f;
    [SerializeField] private float followMaxSpeed = 18f;

    [SerializeField] private float rotateSpeed = 4f;

    private Transform thisT;

    private Vector3 velocity;

    private void Start()
    {        
        thisT = transform;
    }

    private void Update()
    {
        if(gravity != null)
        {
            Vector3 wantedPosition = gravity.transform.position;
            Vector3 smoothedPosition = Vector3.SmoothDamp(thisT.position, wantedPosition, ref velocity, followDamping, followMaxSpeed);
            transform.position = smoothedPosition;

            Quaternion wantedRotation = Quaternion.LookRotation(gravity.transform.forward, -gravity.NetGravityPull);
            Quaternion smoothedRotation = Quaternion.Slerp(thisT.rotation, wantedRotation, rotateSpeed * Time.deltaTime);

            transform.rotation = smoothedRotation;            
        }
    }
}