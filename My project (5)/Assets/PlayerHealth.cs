using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public float invulnerabilityDuration = 1f;
    private float invulnerabilityTimer = 0f;

    public Transform respawnPoint;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(int damage, Vector3 hazardPosition, float pushBackDistance)
    {
        if (invulnerabilityTimer > 0f) return;

        currentHealth -= damage;
        invulnerabilityTimer = invulnerabilityDuration;

        Debug.Log("??? ????! ???? ??????: " + currentHealth);

        // ???? ????? ?????? ?? ?????? ??????
        Vector3 awayDir = (transform.position - hazardPosition).normalized;
        awayDir.y = 0f;
        transform.position += awayDir * pushBackDistance;

        if (currentHealth <= 0)
        {
            RespawnAtCheckpoint();
        }
    }

    public void RespawnAtCheckpoint()
    {
        currentHealth = maxHealth;

        // ????? ???? ????? ?? ??? ?????? ???? ??? ??????/?????
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
        {
            movement.ExitMud();
        }

        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }

        Debug.Log("????? ??? ??? ???? ??????? ???? ?????");
    }
}