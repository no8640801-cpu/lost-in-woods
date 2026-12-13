using UnityEngine;

public class MudSlipZone : MonoBehaviour
{
    [Range(0.2f, 1f)]
    public float mudSpeedMultiplier = 1f;

    [Range(0f, 1f)]
    public float slipInertia = 0.65f;

    private void OnTriggerEnter(Collider other)
    {
        Slide player = other.GetComponentInParent<Slide>();
        if (player != null)
        {
            player.EnterMud(mudSpeedMultiplier, slipInertia);
            Debug.Log("دخل الطين");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Slide player = other.GetComponentInParent<Slide>();
        if (player != null)
        {
            player.ExitMud();
       
        }
    }
}