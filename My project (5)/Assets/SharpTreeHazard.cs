using UnityEngine;

public class SharpTreeHazard : MonoBehaviour
{
    public int damageAmount = 25;
    public float pushBackDistance = 1.2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damageAmount, transform.position, pushBackDistance);
            }
        }
    }
}
