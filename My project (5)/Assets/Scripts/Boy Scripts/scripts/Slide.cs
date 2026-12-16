using UnityEngine;

public class Slide : MonoBehaviour
{
    private Rigidbody rb;
    private Animator animator;
    private Life healthScript;

    [Header("Movement")]
    public float speed = 8f;
    public float rotationSpeed = 120f;
    public float jumpForce = 10f;
    public float gravityModifier = 1f;
    public bool isOnGround = true;

    [Header("Slide")]
    public float slideDistance = 2.5f;
    public bool slideEverywhere = false; // Keep false so he only slides in mud

    private bool isInMud = false;
    private float mudSpeedMultiplier = 1f;
    private float currentVelocity = 0f;
    private bool slideAfterRelease = false;
    private float horizontalInput;
    private float verticalInput;

    void Awake()
    {
        healthScript = GetComponent<Life>();
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (gravityModifier != 0f)
        {
            Physics.gravity *= gravityModifier;
        }
    }

    public void EnterMud(float multiplier, float inertia)
    {
        isInMud = true;
        mudSpeedMultiplier = multiplier;
    }

    public void ExitMud()
    {
        isInMud = false;
        slideAfterRelease = false;
    }

    public void StopSlide()
    {
        currentVelocity = 0f;
        slideAfterRelease = false;
    }

    void Update()
    {
        bool dead = healthScript != null && healthScript.isDead;
        horizontalInput = dead ? 0f : Input.GetAxis("Horizontal");
        verticalInput = dead ? 0f : Input.GetAxisRaw("Vertical");
        if (dead) StopSlide();

        if (animator != null)
        {
            bool isMoving = Mathf.Abs(horizontalInput) > 0.01f || Mathf.Abs(verticalInput) > 0.01f;
            animator.SetBool("isWalking", isMoving);
        }

        if (!dead && Input.GetKeyDown(KeyCode.Space) && isOnGround)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            if (animator != null) animator.SetTrigger("Jump");
        }
    }

    void FixedUpdate()
    {
        Quaternion turn = Quaternion.Euler(0f, horizontalInput * rotationSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * turn);

        float moveSpeed = isInMud ? speed * mudSpeedMultiplier : speed;

        if (Mathf.Abs(verticalInput) > 0.01f)
        {
            currentVelocity = verticalInput * moveSpeed;
            slideAfterRelease = isInMud || slideEverywhere;
        }
        else if (slideAfterRelease)
        {
            float deceleration = (moveSpeed * moveSpeed) / (2f * Mathf.Max(0.1f, slideDistance));
            currentVelocity = Mathf.MoveTowards(currentVelocity, 0f, deceleration * Time.fixedDeltaTime);
            if (Mathf.Approximately(currentVelocity, 0f))
            {
                slideAfterRelease = false;
            }
        }
        else
        {
            currentVelocity = 0f;
        }

        Vector3 move = rb.rotation * Vector3.forward * currentVelocity;
        rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mud"))
        {
            EnterMud(0.8f, 1f);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Mud"))
        {
            ExitMud();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
    }
}