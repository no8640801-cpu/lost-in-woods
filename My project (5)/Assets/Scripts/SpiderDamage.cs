using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderDamage : MonoBehaviour
{
    [SerializeField] private float damage = 30f;      // 30 لنوع و 70 لنوع تاني
    [SerializeField] private float damageCooldown = 1f;
    private float nextDamageTime;

    private void OnTriggerStay(Collider other)
    {
        TryDamage(other.gameObject);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryDamage(collision.gameObject);
    }

    private void TryDamage(GameObject target)
    {
        if (Time.time < nextDamageTime) return;

        Life life = target.GetComponentInParent<Life>();
        if (life == null) return;

        life.TakeDamage(damage);
        nextDamageTime = Time.time + damageCooldown;
    }
}
