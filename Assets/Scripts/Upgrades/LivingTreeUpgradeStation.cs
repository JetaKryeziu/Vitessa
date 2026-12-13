using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LivingTreeUpgradeStation : MonoBehaviour
{
    [Header("Upgrade Cost & Effect")]
    [SerializeField] private int shardCost = 3;
    [SerializeField] private int healthBonusPerRank = 25;
    [SerializeField] private int maxRank = 3;

    [Header("Optional UI Readouts")]
    [SerializeField] private TMP_Text shardsText;
    [SerializeField] private TMP_Text treeRankText;

    public int CurrentRank { get; private set; }
    public int BonusMaxHealth => CurrentRank * healthBonusPerRank;

    private void OnEnable()
    {
        if (ShardWalletState.Instance != null)
        {
            ShardWalletState.Instance.OnShardsChanged += RefreshUI;
        }
        RefreshUI(ShardWalletState.Instance != null ? ShardWalletState.Instance.Shards : 0);
    }

    private void OnDisable()
    {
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
        if (CurrentRank >= maxRank)
        {
            RefreshUI(ShardWalletState.Instance != null ? ShardWalletState.Instance.Shards : 0);
            return;
        }

        if (ShardWalletState.Instance != null && ShardWalletState.Instance.TrySpendShards(shardCost))
        {
            CurrentRank++;
            Debug.Log($"Living Tree upgraded to Rank {CurrentRank}/{maxRank}. Bonus Max HP: +{BonusMaxHealth}");
            RefreshUI(ShardWalletState.Instance.Shards);
        }
    }

    private void RefreshUI(int currentShards)
    {
        if (shardsText != null)
        {
            shardsText.text = $"Shards: {currentShards}";
        }

        if (treeRankText != null)
        {
            treeRankText.text = CurrentRank >= maxRank
                ? $"Living Tree: Rank {CurrentRank}/{maxRank} (MAX)"
                : $"Living Tree: Rank {CurrentRank}/{maxRank} (Cost: {shardCost})";
        }
    }
}