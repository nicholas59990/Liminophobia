using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{

    // Exact name of the scene to be loaded
    [SerializeField] private string nextScene = "Level 1";

    // Stops it from firing twice if player touches it again
    private bool loading;

    private void OnTriggerEnter(Collider other)
    {
        // Only react to the player
        if (loading || !other.CompareTag("Player"))
        {
            return;
        }

        loading = true;
        SceneManager.LoadScene(nextScene);
    }
}
