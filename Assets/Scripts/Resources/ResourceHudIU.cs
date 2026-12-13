using TMPro;
using UnityEngine;

public class ResourceHudUI : MonoBehaviour
{
    [SerializeField] private PlayerResourceWallet resourceWallet;
    [SerializeField] private TMP_Text resourceText;
    [SerializeField] private string prefix = "Shards: ";

    private void OnEnable()
    {
        if (resourceWallet != null)
        {
            resourceWallet.OnResourceChanged += HandleResourceChanged;
            HandleResourceChanged(resourceWallet.CurrentAmount);
        }
    }

    private void OnDisable()
    {
        if (resourceWallet != null)
        {
            resourceWallet.OnResourceChanged -= HandleResourceChanged;
        }
    }

    private void HandleResourceChanged(int currentAmount)
    {
        if (resourceText != null)
        {
            resourceText.text = $"{prefix}{currentAmount}";
        }
    }
}