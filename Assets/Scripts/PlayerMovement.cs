using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 6f;
    public float jumpForce = 7f;

    [Header("Ratón")]
    public float mouseSensitivity = 0.1f;
    public Transform cameraTransform;
    public Animator animator;

    private Rigidbody rb;
    private bool isGrounded;
    float xRotation = 0f;

    private InputSystem_Actions input;
    private Vector2 moveInput;
    private Vector2 lookInput;

    void Awake()
    {
        input = new InputSystem_Actions();
    }

    void OnEnable()
    {
        input.Enable();
    }

    void OnDisable()
    {
        input.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        moveInput = input.Player.Move.ReadValue<Vector2>();
        lookInput = input.Player.Look.ReadValue<Vector2>();

        Look();
        Jump();

        bool moving = moveInput.magnitude > 0.1f;
        animator.speed = moving ? 1f : 0f;
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 velocity = direction * speed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    void Look()
    {
        if (lookInput.sqrMagnitude < 0.001f) return;

        float mouseX = lookInput.x * mouseSensitivity * 100f * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * 100f * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        Quaternion playerRotation = Quaternion.Euler(0f, rb.rotation.eulerAngles.y + mouseX, 0f);
        rb.MoveRotation(playerRotation);
    }

    void Jump()
    {
        if (input.Player.Jump.WasPressedThisFrame() && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
