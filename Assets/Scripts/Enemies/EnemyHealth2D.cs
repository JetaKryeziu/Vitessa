using UnityEngine;

public class EnemyHealth2D : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 75;

    private int _currentHealth;

    private void Awake()
    {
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
        }
    }
}