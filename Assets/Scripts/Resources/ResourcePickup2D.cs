using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class ResourcePickup2D : MonoBehaviour
{
    [SerializeField] private int amount = 1;
    [SerializeField] private bool destroyOnPickup = true;
    [SerializeField] private string pickupId = "";
    [SerializeField] private bool trackPersistence = true;

    private bool _collected;

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void Awake()
    {
        if (trackPersistence && string.IsNullOrWhiteSpace(pickupId))
        {
            string sceneName = SceneManager.GetActiveScene().name;
            Vector3 p = transform.position;
            pickupId = $"{sceneName}_{gameObject.name}_{p.x:F2}_{p.y:F2}";
        }
    }

    private void Start()
    {
        if (trackPersistence && WorldProgressState.GetOrCreate().IsPickupCollected(pickupId))
        {
            Destroy(gameObject);
        }
    }

    public void ConfigureAsDroppedLoot(int dropAmount)
    {
        amount = Mathf.Max(1, dropAmount);
        trackPersistence = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_collected)
        {
            return;
        }

        PlayerResourceWallet wallet = other.GetComponent<PlayerResourceWallet>();
        if (wallet == null)
        {
            wallet = other.GetComponentInParent<PlayerResourceWallet>();
        }

        if (wallet != null)
        {
            _collected = true;
            wallet.AddResource(amount);

            if (trackPersistence)
            {
                WorldProgressState.GetOrCreate().MarkPickupCollected(pickupId);
            }

            if (destroyOnPickup)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}