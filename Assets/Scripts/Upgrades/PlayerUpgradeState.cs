using System;
using UnityEngine;

public class PlayerUpgradeState : MonoBehaviour
{
    public static PlayerUpgradeState Instance { get; private set; }

    [Header("Health Upgrade Config")]
    [SerializeField] private int healthBonusPerRank = 25;
    [SerializeField] private int maxHealthRank = 3;

    public int HealthUpgradeRank { get; private set; }
    public int MaxHealthRank => maxHealthRank;
    public int HealthBonusPerRank => healthBonusPerRank;
    public int BonusMaxHealth => HealthUpgradeRank * healthBonusPerRank;

    public event Action OnUpgradesChanged;

    public static PlayerUpgradeState GetOrCreate()
    {
        if (Instance != null)
        {
            return Instance;
        }

        GameObject go = new GameObject("PlayerUpgradeState");
        return go.AddComponent<PlayerUpgradeState>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool CanUpgradeHealth()
    {
        return HealthUpgradeRank < maxHealthRank;
    }

    public bool TryUpgradeHealth()
    {
        if (!CanUpgradeHealth())
        {
            return false;
        }

        HealthUpgradeRank++;
        OnUpgradesChanged?.Invoke();
        return true;
    }

    public int SavedCurrentHealth { get; private set; }
    public bool HasSavedCurrentHealth { get; private set; }

    public void SaveCurrentHealth(int hp)
    {
        SavedCurrentHealth = Mathf.Max(0, hp);
        HasSavedCurrentHealth = true;
    }

    public void ClearSavedHealth()
    {
        HasSavedCurrentHealth = false;
        SavedCurrentHealth = 0;
    }
}