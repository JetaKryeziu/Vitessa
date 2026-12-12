using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TestDamageTrigger2D : MonoBehaviour
{
    [SerializeField] private int damageAmount = 25;

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDealDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Keeps testing smooth if the player stays inside while invulnerability wears off
        TryDealDamage(other);
    }

    private void TryDealDamage(Collider2D other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null)
        {
            health = other.GetComponentInParent<PlayerHealth>();
        }

        if (health != null)
        {
            health.TakeDamage(damageAmount);
        }
    }
}