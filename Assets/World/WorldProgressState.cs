using System.Collections.Generic;
using UnityEngine;

public class WorldProgressState : MonoBehaviour
{
    public static WorldProgressState Instance { get; private set; }

    private readonly HashSet<string> _defeatedEnemyIds = new HashSet<string>();
    private readonly HashSet<string> _collectedPickupIds = new HashSet<string>();

    public static WorldProgressState GetOrCreate()
    {
        if (Instance != null)
        {
            return Instance;
        }

        GameObject go = new GameObject("WorldProgressState");
        return go.AddComponent<WorldProgressState>();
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

    public bool IsEnemyDefeated(string enemyId)
    {
        return !string.IsNullOrWhiteSpace(enemyId) && _defeatedEnemyIds.Contains(enemyId);
    }

    public void MarkEnemyDefeated(string enemyId)
    {
        if (!string.IsNullOrWhiteSpace(enemyId))
        {
            _defeatedEnemyIds.Add(enemyId);
        }
    }

    public bool IsPickupCollected(string pickupId)
    {
        return !string.IsNullOrWhiteSpace(pickupId) && _collectedPickupIds.Contains(pickupId);
    }

    public void MarkPickupCollected(string pickupId)
    {
        if (!string.IsNullOrWhiteSpace(pickupId))
        {
            _collectedPickupIds.Add(pickupId);
        }
    }

    public void ResetSessionProgress()
    {
        _defeatedEnemyIds.Clear();
        _collectedPickupIds.Clear();
    }
}