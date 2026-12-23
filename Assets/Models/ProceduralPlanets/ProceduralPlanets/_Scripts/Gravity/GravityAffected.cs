using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GravityAffected : MonoBehaviour
{
    [SerializeField] private float gravitationalConstant = 1f;

    private Rigidbody rb;
    public Rigidbody RB { get { return rb; } }

    private bool isInitialized;
    public bool IsInitialized { get { return isInitialized; } }

    private Vector3 netGravityPull;
    public Vector3 NetGravityPull { get { return netGravityPull; } }

    private GravityAttractor ga;

    private void Start()
    {
        if(!isInitialized)
        {
            Initialize();
        }
    }

    private void FixedUpdate()
    {
        if (isInitialized)
        {
            GetNetGravitationalPull();
        }
    }

    public void Initialize()
    {
        if (!isInitialized)
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            ga = GetComponent<GravityAttractor>();
            netGravityPull = Vector3.zero;

            isInitialized = true;
        }
    }

    private void GetNetGravitationalPull()
    {
        if (GravityAttractor.GravityAttractors == null)
        {
            return;
        }

        if (GravityAttractor.GravityAttractors.Count == 0)
        {
            return;
        }

        Vector3 ngp = Vector3.zero;

        foreach (GravityAttractor attractor in GravityAttractor.GravityAttractors)
        {
            if(ga != null)
            {
                if (attractor != ga)
                {
                    ngp += CalculateGravity(attractor);
                }
            }
            else
            {
                ngp += CalculateGravity(attractor);
            }
        }

        netGravityPull = ngp;

        Attract(ngp);
    }
    private void Attract(Vector3 gravity)
    {       
        if(rb.isKinematic)
        {
            rb.MovePosition(rb.position + (gravity * Time.deltaTime));
        }
        else
        {
            rb.AddForce(gravity);
        }
    }
    private Vector3 CalculateGravity(GravityAttractor attractor)
    {
        Vector3 direction = attractor.transform.position - transform.position;
        float distance = direction.magnitude;
        if (distance == 0f)
        {
            return Vector3.zero;
        }

        Vector3 directionNormalized = direction / distance;
        float gravityForce = gravitationalConstant * ((rb.mass * attractor.RB.mass) / Mathf.Pow(distance, 2f));
        Vector3 gravity = directionNormalized * gravityForce;

        return gravity;
    }
}