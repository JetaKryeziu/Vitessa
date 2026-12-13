using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int baseMaxHealth = 100;
    [SerializeField] private float invulnerabilityDuration = 0.75f;

    [Header("Respawn on Zero Health")]
    [SerializeField] private bool respawnOnDeath = true;
    [SerializeField] private bool reloadSceneOnRespawn = false;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private bool moveToRespawnPointOnStart = false;

    [Header("Debug")]
    [SerializeField] private bool logHealthTrace = false;

    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private float _invulnerableUntil;
    private int _appliedBonusHealth;
    private Vector3 _initialSpawnPosition;
    private bool _isRespawning;
    private bool _loadedSavedHealth;
    private bool _isSubscribed;
    private Rigidbody2D _rb;
    private Collider2D[] _colliders;

    private void Awake()
    {
        baseMaxHealth = Mathf.Max(1, baseMaxHealth);
        _initialSpawnPosition = transform.position;
        _rb = GetComponent<Rigidbody2D>();
        _colliders = GetComponentsInChildren<Collider2D>(true);

        if (moveToRespawnPointOnStart && respawnPoint != null)
        {
            TeleportTo(respawnPoint.position);
        }

        SyncFromSavedOrDefault(allowFullHealOnSpawn: true, caller: "Awake");
    }

    private void OnEnable()
    {
        SubscribeToUpgradeState();
        _isRespawning = false;
        _invulnerableUntil = 0f;
        SetCollidersEnabled(true);
    }

    private void Start()
    {
        SubscribeToUpgradeState();

        if (moveToRespawnPointOnStart && respawnPoint != null)
        {
            TeleportTo(respawnPoint.position);
        }

        SyncFromSavedOrDefault(allowFullHealOnSpawn: false, caller: "Start");
    }

    private void OnDisable()
    {
        SaveCurrentHealthToState("OnDisable");
        UnsubscribeFromUpgradeState();
    }

    private void SubscribeToUpgradeState()
    {
        if (_isSubscribed)
        {
            return;
        }

        PlayerUpgradeState state = PlayerUpgradeState.GetOrCreate();
        state.OnUpgradesChanged -= HandleUpgradesChanged;
        state.OnUpgradesChanged += HandleUpgradesChanged;
        _isSubscribed = true;
    }

    private void UnsubscribeFromUpgradeState()
    {
        if (!_isSubscribed)
        {
            return;
        }

        if (PlayerUpgradeState.Instance != null)
        {
            PlayerUpgradeState.Instance.OnUpgradesChanged -= HandleUpgradesChanged;
        }

        _isSubscribed = false;
    }

    private void HandleUpgradesChanged()
    {
        PlayerUpgradeState upgradeState = PlayerUpgradeState.GetOrCreate();
        int targetBonus = upgradeState.BonusMaxHealth;
        int delta = targetBonus - _appliedBonusHealth;

        _appliedBonusHealth = targetBonus;
        MaxHealth = Mathf.Max(1, baseMaxHealth + _appliedBonusHealth);

        if (delta != 0)
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth + delta, 0, MaxHealth);
        }
        else
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        }

        SaveCurrentHealthToState("HandleUpgradesChanged");
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (logHealthTrace)
        {
            Debug.Log($"[HP-TRACE] HandleUpgradesChanged | delta={delta} | HP={CurrentHealth}/{MaxHealth}");
        }
    }

    public void RecalculateHealth(bool healToFull)
    {
        SyncFromSavedOrDefault(healToFull, "RecalculateHealth");
    }

    private void SyncFromSavedOrDefault(bool allowFullHealOnSpawn, string caller)
    {
        baseMaxHealth = Mathf.Max(1, baseMaxHealth);
        PlayerUpgradeState upgradeState = PlayerUpgradeState.GetOrCreate();
        int targetBonus = upgradeState.BonusMaxHealth;

        _appliedBonusHealth = targetBonus;
        MaxHealth = Mathf.Max(1, baseMaxHealth + _appliedBonusHealth);

        bool hasSaved = upgradeState.HasSavedCurrentHealth;
        int savedHp = hasSaved ? upgradeState.SavedCurrentHealth : -1;

        if (!_loadedSavedHealth && hasSaved)
        {
            CurrentHealth = Mathf.Clamp(savedHp, 0, MaxHealth);
            _loadedSavedHealth = true;
        }
        else if (!_loadedSavedHealth && CurrentHealth <= 0 && allowFullHealOnSpawn)
        {
            CurrentHealth = MaxHealth;
        }
        else
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        }

        SaveCurrentHealthToState($"Sync:{caller}");
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (logHealthTrace)
        {
            Debug.Log(
                $"[HP-TRACE] {caller} | scene={SceneManager.GetActiveScene().name} | " +
                $"loadedSaved={_loadedSavedHealth} | hasSaved={hasSaved} (savedHp={savedHp}) | " +
                $"targetBonus={targetBonus} | HP={CurrentHealth}/{MaxHealth}"
            );
        }
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead || _isRespawning || Time.time < _invulnerableUntil)
        {
            return;
        }

        _invulnerableUntil = Time.time + invulnerabilityDuration;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        SaveCurrentHealthToState("TakeDamage");
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
        {
            OnDied?.Invoke();

            if (respawnOnDeath)
            {
                Respawn();
            }
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        SaveCurrentHealthToState("Heal");
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void Respawn()
    {
        if (_isRespawning)
        {
            return;
        }

        _isRespawning = true;

        if (reloadSceneOnRespawn)
        {
            PlayerUpgradeState.GetOrCreate().ClearSavedHealth();
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
            return;
        }

        Vector3 targetPos = respawnPoint != null ? respawnPoint.position : _initialSpawnPosition;
        TeleportTo(targetPos);
        _invulnerableUntil = 0f;
        SetCollidersEnabled(true);
        CurrentHealth = MaxHealth;
        SaveCurrentHealthToState("Respawn");
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        _isRespawning = false;
    }

    private void SaveCurrentHealthToState(string reason)
    {
        PlayerUpgradeState.GetOrCreate().SaveCurrentHealth(CurrentHealth);
        if (logHealthTrace)
        {
            Debug.Log($"[HP-TRACE] Saved HP={CurrentHealth} ({reason})");
        }
    }

    private void TeleportTo(Vector3 targetPos)
    {
        transform.position = targetPos;
        if (_rb != null)
        {
            _rb.position = targetPos;
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;
        }
    }

    private void SetCollidersEnabled(bool enabled)
    {
        if (_colliders == null)
        {
            return;
        }

        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null)
            {
                _colliders[i].enabled = enabled;
            }
        }
    }
}