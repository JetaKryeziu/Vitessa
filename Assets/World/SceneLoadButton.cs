using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadButton : MonoBehaviour
{
    [SerializeField] private string targetSceneName = "VerdantHollow";

    private bool _isLoading;

    public void LoadTargetScene()
    {
        if (_isLoading || string.IsNullOrWhiteSpace(targetSceneName))
        {
            return;
        }

        _isLoading = true;
        SceneManager.LoadScene(targetSceneName);
    }
}