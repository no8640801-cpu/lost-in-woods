using UnityEngine;

public class MudSlipZone : MonoBehaviour
{
    
    public float mudSpeedMultiplier = 0.6f;

   
    public float slipInertia = 0.7f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement movement = other.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.EnterMud(mudSpeedMultiplier, slipInertia);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement movement = other.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.ExitMud();
            }
        }
    }
}