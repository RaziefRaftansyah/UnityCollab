using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class WalkScript : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float jumpHeight = 2f;
    public float gravity = -20f;

    [Header("Climbing")]
    public float climbCheckDistance = 1.5f;
    public LayerMask climbLayer;

    [Header("Rotation")]
    public float rotationSpeed = 10f;

    private CharacterController controller;
    private Animator animator;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Ground Check
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        // Arah gerak mengikuti kamera
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection =
            forward * vertical +
            right * horizontal;

        // Kecepatan
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Gerak karakter
        if (moveDirection.magnitude > 0.1f)
        {
            controller.Move(
                moveDirection.normalized *
                currentSpeed *
                Time.deltaTime
            );

            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Animator
        float speedValue = moveDirection.magnitude;

        animator.SetFloat(
            "Speed",
            isRunning ? 1f : speedValue > 0 ? 0.5f : 0f
        );

        animator.SetBool("Grounded", isGrounded);

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (moveDirection.magnitude < 0.1f)
            {
                animator.SetTrigger("Jump");
            }
            else if (isRunning)
            {
                animator.SetTrigger("SprintJump");
            }
            else
            {
                animator.SetTrigger("Jump");
            }
        }

        // Climb dari posisi diam
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (CanClimb() && moveDirection.magnitude < 0.1f)
            {
                animator.SetTrigger("Climb");
            }
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    bool CanClimb()
    {
        RaycastHit hit;

        return Physics.Raycast(
            transform.position + Vector3.up,
            transform.forward,
            out hit,
            climbCheckDistance,
            climbLayer
        );
    }

    // Dipanggil oleh Animation Event
    public void FinishClimb()
    {
        transform.position +=
            transform.forward * 1.2f +
            Vector3.up * 1.5f;
    }
}