using UnityEngine;
using UnityEngine.SceneManagement;

public class SlimeEnemy2D : MonoBehaviour
{
    [Header("Enemy Health & Persistence")]
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private string enemyId = "";

    [Header("Contact Damage")]
    [SerializeField] private int contactDamage = 15;
    [SerializeField] private float damageCooldown = 0.6f;

    [Header("Crystal Drop on Death")]
    [SerializeField] private GameObject crystalDropPrefab;
    [SerializeField] private int crystalDropAmount = 1;
    [SerializeField] private Vector2 dropOffset = new Vector2(0f, 0.35f);

    private int _currentHealth;
    private float _nextDamageTime;
    private bool _isDead;

    private void Awake()
    {
        _currentHealth = Mathf.Max(1, maxHealth);

        if (string.IsNullOrWhiteSpace(enemyId))
        {
            string sceneName = SceneManager.GetActiveScene().name;
            Vector3 p = transform.position;
            enemyId = $"{sceneName}_{gameObject.name}_{p.x:F2}_{p.y:F2}";
        }
    }

    private void Start()
    {
        if (WorldProgressState.GetOrCreate().IsEnemyDefeated(enemyId))
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        if (_isDead || amount <= 0)
        {
            return;
        }

        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;
        WorldProgressState.GetOrCreate().MarkEnemyDefeated(enemyId);
        SpawnCrystalDrop();
        Destroy(gameObject);
    }

    private void SpawnCrystalDrop()
    {
        if (crystalDropPrefab == null)
        {
            Debug.LogWarning($"SlimeEnemy2D on '{gameObject.name}' has no Crystal Drop Prefab assigned.");
            return;
        }

        Vector3 spawnPos = transform.position + (Vector3)dropOffset;
        GameObject drop = Instantiate(crystalDropPrefab, spawnPos, Quaternion.identity);
        drop.SetActive(true);

        ResourcePickup2D pickup = drop.GetComponent<ResourcePickup2D>();
        if (pickup != null)
        {
            pickup.ConfigureAsDroppedLoot(crystalDropAmount);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void TryDamagePlayer(GameObject target)
    {
        if (_isDead || Time.time < _nextDamageTime || target == null)
        {
            return;
        }

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = target.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth != null && !playerHealth.IsDead)
        {
            _nextDamageTime = Time.time + damageCooldown;
            playerHealth.TakeDamage(contactDamage);
        }
    }
}