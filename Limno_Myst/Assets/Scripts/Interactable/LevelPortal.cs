using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{

    // Exact name of the scene to be loaded
    [SerializeField] private string nextScene = "Level 1";

    // Stops it from firing twice if player touches it again
    private bool loading;

    // Portal stays locked until the player has the Key
    private bool isUnlocked;

    // Allows ExitPortal to unlock this portal
    public void UnlockPortal()
    {
        isUnlocked = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only react to the player when the portal is unlocked
        if (loading || !isUnlocked || !other.CompareTag("Player"))
        {
            return;
        }

        loading = true;
        SceneManager.LoadScene(nextScene);
    }
}
