using System;
using UnityEngine;

public class ShardWalletState : MonoBehaviour
{
    public static ShardWalletState Instance { get; private set; }

    [SerializeField] private int startingShards = 0;

    public int Shards { get; private set; }
    public event Action<int> OnShardsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Shards = Mathf.Max(0, startingShards);
        OnShardsChanged?.Invoke(Shards);
    }

    public void AddShards(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Shards += amount;
        OnShardsChanged?.Invoke(Shards);
    }

    public bool TrySpendShards(int cost)
    {
        if (cost <= 0 || Shards < cost)
        {
            return false;
        }

        Shards -= cost;
        OnShardsChanged?.Invoke(Shards);
        return true;
    }
}