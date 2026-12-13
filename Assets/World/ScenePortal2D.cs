using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class ScenePortal2D : MonoBehaviour
{
    [SerializeField] private string targetSceneName = "Kingdom";
    [SerializeField] private string requiredPlayerTag = "Player";

    private bool _isLoading;

    private void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isLoading || string.IsNullOrWhiteSpace(targetSceneName))
        {
            return;
        }

        if (other.CompareTag(requiredPlayerTag) || other.GetComponentInParent<PlayerController2D>() != null)
        {
            _isLoading = true;
            SceneManager.LoadScene(targetSceneName);
        }
    }
}