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

    // Whether the portal requires unlocking first
    [SerializeField] private bool requiresUnlock = false;

    // Allows ExitPortal to unlock this portal
    public void UnlockPortal()
    {
        isUnlocked = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only react to the player when unlocking requirements are met
        if (loading || (requiresUnlock && !isUnlocked) || !other.CompareTag("Player"))
        {
            return;
        }

        loading = true;
        SceneManager.LoadScene(nextScene);
    }
}
