using System;
using TMPro;
using UnityEngine;

public class Life : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float startingHealth = 30f;
    [SerializeField] private float currentHealth;
    [SerializeField] private float drainInterval = 3f;
    [SerializeField] private float drainAmount = 1f;

    [Header("Status & Integration")]
    public bool isDead;
    public bool goalReached;
    public event Action OnGoalReached; // نقطة ربط جاهزة عند الوصول لـ 100

    [Header("UI")]
    public TMP_Text healthText;

    [Header("References")]
    public MonoBehaviour movement;
    public GameOverManager gameOverManager;

    private Rigidbody rb;
    private Animator anim;
    private float drainTimer;

    void Start()
    {
        currentHealth = Mathf.Clamp(startingHealth, 0f, maxHealth);
        isDead = false;
        goalReached = false;
        drainTimer = 0f;

        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

        UpdateHealthUI();
    }

    void Update()
    {
        if (isDead)
            return;

        // ثابت على 100: ما ينزلش تلقائي
        if (currentHealth >= maxHealth)
            return;

        drainTimer += Time.deltaTime;
        if (drainTimer >= drainInterval)
        {
            drainTimer = 0f;
            ChangeHealth(-drainAmount);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleMushroomHit(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleMushroomHit(other.gameObject);
    }

    void HandleMushroomHit(GameObject hitObject)
    {
        if (isDead)
            return;

        if (hitObject.CompareTag("ew"))
        {
            Destroy(hitObject);
            ChangeHealth(-50f);
        }
        else if (hitObject.CompareTag("yum"))
        {
            Destroy(hitObject);
            ChangeHealth(20f);
        }
    }

    void ChangeHealth(float delta)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Clamp(currentHealth + delta, 0f, maxHealth);
        UpdateHealthUI();

        if (currentHealth <= 0f)
        {
            HandleDeath();
        }
        else if (currentHealth >= maxHealth)
        {
            if (!goalReached)
            {
                goalReached = true;
                drainTimer = 0f;
                OnGoalReached?.Invoke();
                Debug.Log("Reached 100 Health! Timer stopped.");
            }
        }
        else
        {
            // نزل عن 100: يرجع الـ drain ويتشيك الفوز من جديد
            goalReached = false;
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = currentHealth.ToString("0");
    }

    void HandleDeath()
    {
        if (isDead)
            return;

        isDead = true;
        UpdateHealthUI();

        if (movement != null)
            movement.enabled = false;

        if (anim != null)
            anim.enabled = false;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (gameOverManager != null)
            gameOverManager.GameOver();
        else
            Debug.LogError("GameOverManager is not assigned!");
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        ChangeHealth(-amount);
    }
}