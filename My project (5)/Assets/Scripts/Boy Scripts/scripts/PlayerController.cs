//using System.Collections;
//using System.Collections.Generic;
//using System.IO;
//using System.Runtime.CompilerServices;
//using UnityEngine;

//public class PlayerController : MonoBehaviour
//{
//    private Rigidbody rb;
//    private Animator animator;
//    public float speed = 5f;
//    public float rotationSpeed = 100f;
//    private float horizontalInput;
//    private float verticalInput;
//    public float jumpForce = 10f;
//    public float gravityModifier;
//    public bool isOnGround = true;
//    private Life healthScript;



//    void Awake()
//    {
//        healthScript = GetComponent<Life>();
//    }


//    void Start()
//    {
//        animator = GetComponent<Animator>();
//        rb = GetComponent<Rigidbody>();
//        Physics.gravity *= gravityModifier;
//    }


//    void Update()
//    {
//        if (healthScript != null && healthScript.isDead)
//        {

//            return;
//        }

//        horizontalInput = Input.GetAxis("Horizontal");
//        verticalInput = Input.GetAxis("Vertical");

//        bool isMoving = Mathf.Abs(horizontalInput) > 0 || Mathf.Abs(verticalInput) > 0;

//        animator.SetBool("isWalking", isMoving);

//        transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);
//        transform.Rotate(Vector3.up * Time.deltaTime * rotationSpeed * horizontalInput);

//        if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
//        {
//            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
//            isOnGround = false;
//            animator.SetTrigger("Jump");
//        }
//    }

//        private void OnCollisionEnter(Collision collision)
//    {
//        if (collision.gameObject.CompareTag("Ground"))
//        {
//            isOnGround = true;
//        }
//    }
//}

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Animator animator;
    private Life healthScript;

    [Header("Movement")]
    public float speed = 8f;
    public float rotationSpeed = 100f;
    public float jumpForce = 10f;
    public float gravityModifier;
    public bool isOnGround = true;

    [Header("Slide")]
    public float slideDistance = 2.5f;   
    public bool slideEverywhere = false;  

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
    }

    public void StopSlide()
    {
        currentVelocity = 0f;
        slideAfterRelease = false;
    }

    void Update()
    {
        bool dead = healthScript != null && healthScript.isDead;
        horizontalInput = dead ? 0f : Input.GetAxisRaw("Horizontal");
        verticalInput = dead ? 0f : Input.GetAxisRaw("Vertical");
        if (dead) StopSlide();
        transform.Rotate(0f, horizontalInput * rotationSpeed * Time.deltaTime, 0f);
    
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
        transform.Rotate(0f, horizontalInput * rotationSpeed * Time.fixedDeltaTime, 0f);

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
        }
        else
        {
            currentVelocity = 0f;
        }

        Vector3 move = transform.forward * currentVelocity;
        rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
    }
}