using UnityEngine;

[RequireComponent(typeof(EnemyStateMachine2D))]
public class SlimeEnemy2D : MonoBehaviour, IDamageable
{
    [Header("Slime Stats")]
    [SerializeField] private int maxHealth = 75;
    [SerializeField] private int contactDamage = 20;
    [SerializeField] private float contactCooldown = 0.75f;

    private int _currentHealth;
    private float _nextContactDamageTime;
    private EnemyStateMachine2D _stateMachine;

    private void Awake()
    {
        _stateMachine = GetComponent<EnemyStateMachine2D>();
        _currentHealth = Mathf.Max(1, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || _currentHealth <= 0)
        {
            return;
        }

        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        Debug.Log($"{gameObject.name} took {amount} damage. Remaining HP: {_currentHealth}/{maxHealth}");

        if (_currentHealth <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        if (_stateMachine != null)
        {
            _stateMachine.TriggerHurt();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (other == null || Time.time < _nextContactDamageTime)
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = other.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            _nextContactDamageTime = Time.time + contactCooldown;
            playerHealth.TakeDamage(contactDamage);
        }
    }
}