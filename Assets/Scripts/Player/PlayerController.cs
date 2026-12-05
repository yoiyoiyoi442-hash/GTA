// Unity 2022+, C#, Mobile Android
// Attach ke GameObject "Player" dengan Rigidbody + CapsuleCollider

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float jumpForce = 5f;
    public float gravity = -20f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Mobile Input")]
    public Joystick moveJoystick;
    public bool isRunning = false;

    private Rigidbody rb;
    private Animator anim;
    private bool isGrounded;
    private Vector3 velocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        GroundCheck();
        HandleMovement();
        HandleGravity();
        HandleAnimations();
    }

    void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;
    }

    void HandleMovement()
    {
        float h = moveJoystick.Horizontal;
        float v = moveJoystick.Vertical;

        isRunning = new Vector2(h, v).magnitude > 0.8f;
        float speed = isRunning ? runSpeed : walkSpeed;

        Vector3 move = transform.right * h + transform.forward * v;
        rb.MovePosition(rb.position + move * speed * Time.deltaTime);

        if (move.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRot, 10f * Time.deltaTime);
        }
    }

    void HandleGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        rb.MovePosition(rb.position + velocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded)
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
    }

    void HandleAnimations()
    {
        if (anim == null) return;
        float speed = new Vector2(moveJoystick.Horizontal, moveJoystick.Vertical).magnitude;
        anim.SetFloat("Speed", speed);
        anim.SetBool("IsRunning", isRunning);
        anim.SetBool("IsGrounded", isGrounded);
    }
}
