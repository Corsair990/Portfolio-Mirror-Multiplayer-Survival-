using UnityEngine;
using Mirror;
using System;

public class MoveController : NetworkBehaviour
{
    [Header("Components")]
    [SerializeField] private PredictedRigidbody pr;
    [SerializeField] private Camera cam;
    [SerializeField] private Transform cameraMount;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 1.4f;
    [SerializeField] private float runSpeed = 2.5f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float gravityMultiplier = 2.0f;
    [SerializeField] private float jumpForce = 8f;

    [Header("Look Settings")]
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float mouseLookLimit = 90f;

    [Header("Ground Check Settings")]
    [SerializeField] private float groundCheckSphereRadius = 0.2f;
    [SerializeField] private LayerMask groundLayers;

    [Header("Anti-Cheat Settings")]
    [SerializeField] private float maxRotationPerSecond = 360f;

    public Vector2 moveInput { get; private set; }
    public Vector2 mouseInput { get; private set; }
    public bool isSprinting { get; private set; }
    public bool jumpPressed { get; private set; }
    public bool isGrounded { get; private set; }

    private float cameraPitch = 0.0f;
    private Vector2 accumulatedMouseInput = Vector2.zero;


    private void Awake()
    {
        if (pr == null)
        {
            pr = GetComponent<PredictedRigidbody>();
        }
    }

    private void OnEnable()
    {
        if (!isOwned) return;
    }

    private void OnDisable()
    {
        if (!isOwned) return;
    }

    public override void OnStartAuthority()
    {
        if (cam == null)
        {
            cam = Camera.main;
        }

        if (cam)
        { 
            cam.transform.SetParent(cameraMount, false);
            cam.transform.position = cameraMount.position;
            cam.transform.rotation = cameraMount.rotation;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public override void OnStopAuthority()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void GetInput()
    {
        if (!isOwned) return;

        moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).normalized;
        
        Vector2 rawMouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        accumulatedMouseInput += rawMouseDelta;

        isSprinting = Input.GetKey(KeyCode.LeftShift);
        jumpPressed = Input.GetKeyDown(KeyCode.Space);

        float mouseX = rawMouseDelta.x * mouseSensitivity * Time.fixedDeltaTime;
        transform.Rotate(Vector3.up, mouseX);

        float mouseY = rawMouseDelta.y * mouseSensitivity * Time.fixedDeltaTime;
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -mouseLookLimit, mouseLookLimit);

        cameraMount.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
    }

    private void Update()
    {
        if (!isOwned) return;

        GetInput();
    }

    private void FixedUpdate()
    {
        if (!isOwned) return;

        byte moveX = Utils.QuantizeMoveInput(moveInput.x);
        byte moveY = Utils.QuantizeMoveInput(moveInput.y);

        short mouseX = (short)(accumulatedMouseInput.x * 100f); // Scale for precision
        short mouseY = (short)(accumulatedMouseInput.y * 100f);

        CmdProcessInput(moveX, moveY, mouseX, mouseY, isSprinting, jumpPressed);

        accumulatedMouseInput = Vector2.zero;
    }

    [Command]
    private void CmdProcessInput(byte moveX, byte moveY, short mouseX, short mouseY, bool sprinting, bool jump)
    {
        float dequantizedMouseX = mouseX / 100f;
        float dequantizedMouseY = mouseY / 100f;
        Vector2 serverMouseInput = new Vector2(dequantizedMouseX, dequantizedMouseY);

        float maxRotationThisTick = maxRotationPerSecond * Time.fixedDeltaTime;

        float clampedMouseX = Mathf.Clamp(serverMouseInput.x, -maxRotationThisTick, maxRotationThisTick);
        float clampedMouseY = Mathf.Clamp(serverMouseInput.y, -maxRotationThisTick, maxRotationThisTick);

        if (serverMouseInput.sqrMagnitude > 0.01f)
        {
            transform.Rotate(Vector3.up, clampedMouseX * mouseSensitivity *Time.fixedDeltaTime);

            cameraPitch -= clampedMouseY * mouseSensitivity * Time.fixedDeltaTime;
            cameraPitch = Mathf.Clamp(cameraPitch, -mouseLookLimit, mouseLookLimit);

            cameraMount.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
        }

        isGrounded = IsGrounded();

        float dequantizedMoveX = ((float)moveX / 127.5f) - 1.0f;
        float dequantizedMoveY = ((float)moveY / 127.5f) - 1.0f;
        Vector2 serverMoveInput = new Vector2(dequantizedMoveX, dequantizedMoveY);

        Vector3 horizontalVelocity = Vector3.zero;
        if (serverMoveInput.sqrMagnitude > 0.001f)
        {
            float currentSpeed = sprinting ? sprintSpeed : runSpeed;
            Vector3 forward = transform.forward * serverMoveInput.y;
            Vector3 right = transform.right * serverMoveInput.x;
            horizontalVelocity = (forward + right).normalized * currentSpeed;
        }

        float currentVerticalVelocity = pr.predictedRigidbody.linearVelocity.y;
        if (isGrounded && currentVerticalVelocity < 0)
        {
            currentVerticalVelocity = -2f;
        }
        else
        {
            currentVerticalVelocity += Physics.gravity.y * gravityMultiplier * Time.fixedDeltaTime;
        }

        if (jump && isGrounded)
        {
            currentVerticalVelocity = jumpForce;
        }

        pr.predictedRigidbody.linearVelocity = horizontalVelocity + (Vector3.up * currentVerticalVelocity);
    }

    public bool IsGrounded()
    {
        isGrounded = Physics.CheckSphere(transform.position, groundCheckSphereRadius, groundLayers, QueryTriggerInteraction.Ignore);

        return isGrounded;
    }
}