using System;
using UnityEngine;

public class PlayerResourceWallet : MonoBehaviour
{
    [SerializeField] private string resourceName = "Crystal Shard";
    [SerializeField] private int startingAmount = 0;

    public string ResourceName => resourceName;
    public int CurrentAmount { get; private set; }

    public event Action<int> OnResourceChanged;

    private void Awake()
    {
        CurrentAmount = Mathf.Max(0, startingAmount);
        OnResourceChanged?.Invoke(CurrentAmount);
    }

    public void AddResource(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        CurrentAmount += amount;
        OnResourceChanged?.Invoke(CurrentAmount);
        Debug.Log($"Collected +{amount} {resourceName}. Total: {CurrentAmount}");
    }

    public bool TrySpendResource(int amount)
    {
        if (amount <= 0 || CurrentAmount < amount)
        {
            return false;
        }

        CurrentAmount -= amount;
        OnResourceChanged?.Invoke(CurrentAmount);
        return true;
    }
}