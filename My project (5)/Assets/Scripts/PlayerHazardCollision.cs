using UnityEngine;

public class PlayerHazardCollision : MonoBehaviour
{
    [Header("Tags")]
    [SerializeField] private string sharpTag = "sharp";
    [SerializeField] private string semiSharpTag = "semi_sharp";

    [Header("Damage Values")]
    [SerializeField] private float sharpDamage = 70f;
    [SerializeField] private float semiSharpDamage = 50f;

    [Header("Cooldown")]
    [SerializeField] private float damageCooldown = 1f;

    private Life playerLife;
    private float nextDamageTime;

    private void Awake()
    {
        playerLife = GetComponent<Life>();
        if (playerLife == null)
            playerLife = GetComponentInParent<Life>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleHazardCollision(collision.gameObject);
    }

    private void OnCollisionStay(Collision collision)
    {
        HandleHazardCollision(collision.gameObject);
    }

    private void HandleHazardCollision(GameObject otherObject)
    {
        if (playerLife == null || Time.time < nextDamageTime)
            return;

        float damageToApply = 0f;

        if (!string.IsNullOrEmpty(sharpTag) && otherObject.CompareTag(sharpTag))
        {
            damageToApply = sharpDamage;
        }
        else if (!string.IsNullOrEmpty(semiSharpTag) && otherObject.CompareTag(semiSharpTag))
        {
            damageToApply = semiSharpDamage;
        }

        if (damageToApply > 0f)
        {
            playerLife.TakeDamage(damageToApply);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}