using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LivingTreeUpgradeStation : MonoBehaviour
{
    [Header("Upgrade Cost")]
    [SerializeField] private int shardCost = 3;

    [Header("Optional UI Readouts")]
    [SerializeField] private TMP_Text shardsText;
    [SerializeField] private TMP_Text treeRankText;

    private void Awake()
    {
        PlayerUpgradeState.GetOrCreate();
    }

    private void OnEnable()
    {
        PlayerUpgradeState upgradeState = PlayerUpgradeState.GetOrCreate();
        upgradeState.OnUpgradesChanged += HandleUpgradesChanged;

        if (ShardWalletState.Instance != null)
        {
            ShardWalletState.Instance.OnShardsChanged += RefreshUI;
        }

        RefreshUI(ShardWalletState.Instance != null ? ShardWalletState.Instance.Shards : 0);
    }

    private void OnDisable()
    {
        if (PlayerUpgradeState.Instance != null)
        {
            PlayerUpgradeState.Instance.OnUpgradesChanged -= HandleUpgradesChanged;
        }

        if (ShardWalletState.Instance != null)
        {
            ShardWalletState.Instance.OnShardsChanged -= RefreshUI;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryPurchaseUpgrade();
        }
    }

    public void TryPurchaseUpgrade()
    {
        PlayerUpgradeState upgradeState = PlayerUpgradeState.GetOrCreate();
        if (!upgradeState.CanUpgradeHealth())
        {
            RefreshUI(ShardWalletState.Instance != null ? ShardWalletState.Instance.Shards : 0);
            return;
        }

        if (ShardWalletState.Instance != null && ShardWalletState.Instance.TrySpendShards(shardCost))
        {
            upgradeState.TryUpgradeHealth();
            Debug.Log($"Living Tree upgraded to Rank {upgradeState.HealthUpgradeRank}/{upgradeState.MaxHealthRank}. Bonus Max HP: +{upgradeState.BonusMaxHealth}");
            RefreshUI(ShardWalletState.Instance.Shards);
        }
    }

    private void HandleUpgradesChanged()
    {
        RefreshUI(ShardWalletState.Instance != null ? ShardWalletState.Instance.Shards : 0);
    }

    private void RefreshUI(int currentShards)
    {
        PlayerUpgradeState upgradeState = PlayerUpgradeState.GetOrCreate();

        if (shardsText != null)
        {
            shardsText.text = $"Shards: {currentShards}";
        }

        if (treeRankText != null)
        {
            treeRankText.text = !upgradeState.CanUpgradeHealth()
                ? $"Living Tree: Rank {upgradeState.HealthUpgradeRank}/{upgradeState.MaxHealthRank} (MAX)"
                : $"Living Tree: Rank {upgradeState.HealthUpgradeRank}/{upgradeState.MaxHealthRank} (Cost: {shardCost})";
        }
    }
}