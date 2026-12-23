using UnityEngine;

public class CameraForPlayerPlanetaryMovement : MonoBehaviour
{
    [SerializeField] private PlayerPlanetaryMovement planetaryMovement = null;
    [SerializeField] private float xRotateSpeed = 2f;
    [SerializeField] private float yRotateSpeed = 2f;

    [SerializeField] private Vector2 yRotateClamp = new Vector2(15f, 60f);

    [SerializeField] private bool resetPositionIfInputing = false;
    [SerializeField] private Transform resetPosition = null;
    [Range(0.001f, 0.1f)]
    [SerializeField] private float resetPositionThreshold = 0.1f;
    [SerializeField] private float resetPositionMoveSpeed = 4f;
    [SerializeField] private float resetPositionRotationSpeed = 4f;

    private PlayerPlanetaryMovement ppm;
    public PlayerPlanetaryMovement PPM { get { return ppm; } }

    private bool resetPositionInput;
    private bool doReset;
    private Vector2 inputDirection;
    private Transform thisT;
    private Transform target;
    private bool isInitialized;

    private void Start()
    {
        Initialize();
    }
    private void Update()
    {
        if (isInitialized)
        {
            GetInput();
        }
    }
    private void LateUpdate()
    {
        if (isInitialized)
        {
            if (target != null)
            {
                HandleMovement();
            }
        }
    }

    public void Initialize()
    {
        if(planetaryMovement != null)
        {
            ppm = planetaryMovement;
        }

        resetPositionInput = false;
        doReset = false;
        inputDirection = Vector2.zero;
        thisT = transform;

        if (thisT.parent != null)
        {
            target = thisT.parent;
        }

        isInitialized = true;
    }
    public void GetInput()
    {
        inputDirection = Vector2.zero;
        resetPositionInput = Input.GetMouseButton(1);

        if (resetPositionIfInputing)
        {          
            if (ppm != null)
            {
                resetPositionInput = ppm.IsInputing;
            }
        }        

        if (!resetPositionInput)
        {
            if (Input.GetMouseButton(0))
            {
                float x = Input.GetAxis("Mouse X") * xRotateSpeed * Time.deltaTime;
                float y = -Input.GetAxis("Mouse Y") * yRotateSpeed * Time.deltaTime;

                inputDirection = new Vector2(x, y);
            }
        }
    }
    public void HandleMovement()
    {
        if (resetPosition == null)
        {
            PlayerControlledMovement();
        }
        else
        {
            if (!doReset)
            {
                doReset = resetPositionInput;
                PlayerControlledMovement();
            }
            else
            {
                LerpResetPositionHere();
            }
        }
    }

    private void PlayerControlledMovement()
    {
        Vector3 localUp = target.up;
        Vector3 localRight = thisT.right;

        thisT.RotateAround(target.position, localUp, inputDirection.x);

        Vector3 localDirection = thisT.position - target.position;
        float angle = Vector3.Angle(localDirection, localUp);

        if (angle < yRotateClamp.x)
        {
            if (inputDirection.y < 0f)
            {
                thisT.RotateAround(target.position, localRight, inputDirection.y);
            }
        }
        else if (angle > yRotateClamp.y)
        {
            if (inputDirection.y > 0f)
            {
                thisT.RotateAround(target.position, localRight, inputDirection.y);
            }
        }
        else
        {
            thisT.RotateAround(target.position, localRight, inputDirection.y);
        }
    }
    private void LerpResetPositionHere()
    {
        Vector3 smoothMove = Vector3.Slerp(thisT.localPosition, resetPosition.localPosition, Time.deltaTime * resetPositionMoveSpeed);

        if (Vector3.Distance(thisT.position, resetPosition.position) >= resetPositionThreshold)
        {
            Quaternion smoothRotate = Quaternion.Slerp(thisT.localRotation, resetPosition.localRotation, Time.deltaTime * resetPositionRotationSpeed);
            thisT.localPosition = smoothMove;
            thisT.localRotation = smoothRotate;
        }
        else
        {
            doReset = false;
        }
    }
}