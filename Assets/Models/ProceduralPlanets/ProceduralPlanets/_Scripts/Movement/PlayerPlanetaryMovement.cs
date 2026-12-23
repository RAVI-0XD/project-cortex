using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(GravityAffected))]
public class PlayerPlanetaryMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float forwardMaxSpeed = 12f;
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float accelerationLerp = 0.2f;

    [Header("Surface Check Settings")]
    [SerializeField] private List<Transform> groundChecks;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private LayerMask groundLayer = 0;

    private Transform cam;
    private Transform thisT;
    private Rigidbody rb;
    private GravityAffected gravity;
    private float currentSpeed;

    private bool isInputing;
    public bool IsInputing { get { return isInputing; } }

    private Vector3 gravityUp;
    public Vector3 GravityUp { get { return gravityUp; } }

    private float forward;
    private float turn;

    private Vector3 vel;
    private Vector3 posCache;

    private void Start()
    {
        cam = Camera.main.transform;
        thisT = transform;
        rb = GetComponent<Rigidbody>();
        gravity = GetComponent<GravityAffected>();

        currentSpeed = 0f;
        isInputing = false;
        gravityUp = -gravity.NetGravityPull;

        vel = Vector3.zero;
        posCache = thisT.position;
    }
    private void Update()
    {
        HandleInput();
    }
    private void FixedUpdate()
    {
        gravityUp = -gravity.NetGravityPull;
        HandleMovement();
    }

    private void HandleInput()
    {        
        forward = 0f;
        turn = 0f;

        forward = Input.GetAxisRaw("Vertical");
        turn = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(forward) > 0.01f)
        {
            if (!isInputing)
            {
                isInputing = true;
            }
        }
        else if (Mathf.Abs(turn) > 0.01f)
        {
            if (!isInputing)
            {
                isInputing = true;
            }
        }
        else
        {
            if (isInputing)
            {
                isInputing = false;
            }
        }
    }
    private void HandleMovement()
    {
        vel = thisT.position - posCache;

        Quaternion desiredRotation = Quaternion.FromToRotation(thisT.up, gravityUp) * thisT.rotation;
        rb.MoveRotation(Quaternion.Slerp(thisT.rotation, desiredRotation, rotationSpeed * Time.deltaTime));

        if (IsGrounded())
        {
            HandleGroundedMovement();
        }

        posCache = thisT.position;
    }

    private void HandleGroundedMovement()
    {       
        Vector3 inputDirection = new Vector3(turn, 0f, forward);        

        if (inputDirection.magnitude > 1f)
        {
            inputDirection = inputDirection.normalized;
        }

        float inputMagnitude = inputDirection.magnitude;
        float inputSpeed = inputMagnitude * forwardMaxSpeed;

        Vector3 worldDirection = cam.TransformDirection(inputDirection);
        Vector3 projected = worldDirection - Vector3.Project(worldDirection, gravityUp);
        Vector3 cameraRelativeDirection = projected.normalized;

        if (cameraRelativeDirection != Vector3.zero)
        {
            Quaternion forward = Quaternion.LookRotation(cameraRelativeDirection, gravityUp);

            Quaternion smoothRotate = Quaternion.Slerp(thisT.rotation, forward, inputMagnitude * rotationSpeed * Time.deltaTime);

            rb.MoveRotation(smoothRotate);
        }

        float speed = Mathf.Lerp(currentSpeed, inputSpeed, Time.deltaTime * inputMagnitude * accelerationLerp);

        currentSpeed = speed;
        Vector3 move = Time.deltaTime * speed * inputMagnitude * cameraRelativeDirection;

        rb.MovePosition(rb.position + move);
    }
    private bool IsGrounded()
    {
        RaycastHit hit;
        Vector3 down = -gravityUp.normalized;        

        if (groundChecks != null)
        {
            for (int i = 0; i < groundChecks.Count; i++)
            {
                if (groundChecks[i] != null)
                {
                    Ray ray = new Ray(groundChecks[i].position, down * groundCheckDistance);

                    if (Physics.Raycast(ray, out hit, groundCheckDistance, groundLayer))
                    {
                        return true;
                    }
                }
            }
        }
        
        return false;
    }    
}