using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runMultiplier = 1.6f;
    public float jumpForce = 5f;
    public int maxJumps = 2; // allow double jump

    [Header("Physics")]
    public float gravityScale = 2.5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundMask = ~0;

    private Rigidbody rb;
    private int jumpCount = 0;
    private bool isGrounded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.freezeRotation = true;
        // if no groundCheck provided, create a small empty at feet
        if (groundCheck == null)
        {
            GameObject gc = new GameObject("GroundCheck");
            gc.transform.SetParent(transform);
            gc.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            groundCheck = gc.transform;
        }
    }

    void Update()
    {
        HandleMovement();
        // Jump input should be read in Update to capture button down
        HandleJumpInput();
    }

    void HandleMovement()
    {
        float h = GetAxis("Horizontal");
        float v = GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0, v);

        bool running = GetKey(KeyCode.LeftShift) || GetKey(KeyCode.RightShift);
        float speed = walkSpeed * (running ? runMultiplier : 1f);

        Vector3 velocity = new Vector3(dir.x * speed, rb.linearVelocity.y, dir.z * speed);
        rb.linearVelocity = velocity;
    }

    void HandleJumpInput()
    {
        // update grounded state using a sphere check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);
        if (isGrounded)
        {
            jumpCount = 0;
        }

        if (GetJumpDown() && jumpCount < maxJumps)
        {
            // reset vertical velocity before applying jump
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            jumpCount++;
            isGrounded = false;
        }
    }

    private void FixedUpdate()
    {
        // custom gravity
        rb.AddForce(Physics.gravity * (gravityScale - 1f), ForceMode.Acceleration);
    }

    // Input abstraction: use new Input System when available, otherwise fallback to legacy Input
    private float GetAxis(string name)
    {
#if ENABLE_INPUT_SYSTEM
        float x = 0f, y = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
        }
        if (Gamepad.current != null)
        {
            var stick = Gamepad.current.leftStick.ReadValue();
            x += stick.x;
            y += stick.y;
        }
        if (name == "Horizontal") return Mathf.Clamp(x, -1f, 1f);
        return Mathf.Clamp(y, -1f, 1f);
#else
        return Input.GetAxis(name);
#endif
    }

    private bool GetKey(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        switch (key)
        {
            case KeyCode.LeftShift:
            case KeyCode.RightShift:
                return Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            default:
                return Keyboard.current.spaceKey.isPressed;
        }
#else
        return Input.GetKey(key);
#endif
    }

    private bool GetJumpDown()
    {
#if ENABLE_INPUT_SYSTEM
        bool kb = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool gp = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
        return kb || gp;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }
}
