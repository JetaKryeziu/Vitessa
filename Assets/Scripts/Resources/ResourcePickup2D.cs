using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ResourcePickup2D : MonoBehaviour
{
    [SerializeField] private int amount = 1;
    [SerializeField] private bool destroyOnPickup = true;

    private bool _collected;

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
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