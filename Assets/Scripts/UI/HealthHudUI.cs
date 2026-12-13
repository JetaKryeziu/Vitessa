using TMPro;
using UnityEngine;

public class HealthHudUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private string prefix = "HP: ";

    private void Awake()
    {
        ResolvePlayerHealth();
    }

    private void OnEnable()
    {
        ResolvePlayerHealth();
        Subscribe();
        RefreshText();
    }

    private void Start()
    {
        ResolvePlayerHealth();
        Subscribe();
        RefreshText();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void ResolvePlayerHealth()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }
    }

    private void Subscribe()
    {
        if (playerHealth == null)
        {
            return;
        }

        playerHealth.OnHealthChanged -= HandleHealthChanged;
        playerHealth.OnHealthChanged += HandleHealthChanged;
    }

    private void Unsubscribe()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        if (healthText != null)
        {
            healthText.text = $"{prefix}{current} / {max}";
        }
    }

    private void RefreshText()
    {
        if (playerHealth != null)
        {
            HandleHealthChanged(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }
    }
}