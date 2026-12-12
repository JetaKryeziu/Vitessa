using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    [Header("Invulnerability & Visual Feedback")]
    [SerializeField] private float invulnerabilityDuration = 1.0f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Death / Respawn")]
    [SerializeField] private bool respawnAtStartOnDeath = true;
    [SerializeField] private Vector3 respawnPosition;
    [SerializeField] private bool hasCustomRespawnPosition;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsInvulnerable { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerDied;

    private SpriteRenderer _spriteRenderer;
    private Coroutine _invulnerabilityRoutine;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (!hasCustomRespawnPosition)
        {
            respawnPosition = transform.position;
        }

        ResetHealth();
    }

    public void ResetHealth()
    {
        if (_invulnerabilityRoutine != null)
        {
            StopCoroutine(_invulnerabilityRoutine);
            _invulnerabilityRoutine = null;
        }

        IsInvulnerable = false;
        SetSpriteVisible(true);

        CurrentHealth = Mathf.Max(1, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead || IsInvulnerable)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0)
        {
            HandleDeath();
            return;
        }

        if (invulnerabilityDuration > 0f)
        {
            if (_invulnerabilityRoutine != null)
            {
                StopCoroutine(_invulnerabilityRoutine);
            }
            _invulnerabilityRoutine = StartCoroutine(InvulnerabilityFlashRoutine());
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void HandleDeath()
    {
        OnPlayerDied?.Invoke();

        if (respawnAtStartOnDeath)
        {
            transform.position = respawnPosition;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }

            ResetHealth();
        }
    }

    private IEnumerator InvulnerabilityFlashRoutine()
    {
        IsInvulnerable = true;
        float elapsed = 0f;
        bool visible = true;

        while (elapsed < invulnerabilityDuration)
        {
            visible = !visible;
            SetSpriteVisible(visible);

            float waitTime = Mathf.Max(0.02f, blinkInterval);
            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;
        }

        SetSpriteVisible(true);
        IsInvulnerable = false;
        _invulnerabilityRoutine = null;
    }

    private void SetSpriteVisible(bool isVisible)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = isVisible;
        }
    }
}