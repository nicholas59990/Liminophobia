using UnityEngine;
using UnityEngine.SceneManagement; // needed for SceneManager
using System.Collections;
using System.Security.AccessControl;

public class SceneLoader : MonoBehaviour
{
    // Remember the level where the player dies
    public static string prevLev;

    // Public so a Button can call it
    // Scene must be in the Build Profiles scene list or Unity will refuse to load it
    public void LoadScene(string sceneName)
    {
        // Remember the current level before leaving it
        if (sceneName == "EndScene")
        {
            prevLev = SceneManager.GetActiveScene().name;
        }

        // Clean up when returning to Main Menu
        if (sceneName == "StartMenu")
        {
            // Restore normal gameplay & audio
            Time.timeScale = 1f;
            AudioListener.pause = false;

            // Destroy persistent objects so a fresh game can spawn a new player
            foreach (DontDestroy obj in FindObjectsByType<DontDestroy>(FindObjectsSortMode.None))
            {
                Destroy(obj.gameObject);
            }
        }

        if (sceneName != "StartMenu" && sceneName != "EndScene" && sceneName != "SettingsScene")
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        SceneManager.LoadScene(sceneName);
    }

    public void Start()
    {
        // Show cursor when EndScene loads
        if (SceneManager.GetActiveScene().name == "EndScene" || SceneManager.GetActiveScene().name == "SettingsScene")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Loads the level the player died in
    public void Restart()
    {

        if (ObjectiveHUD.Instance != null)
        {
            ObjectiveHUD.Instance.ResetObjectives();
        }

        InventoryManager inventoryManager = FindFirstObjectByType<InventoryManager>();

        if (inventoryManager != null)
        {
            inventoryManager.ClearInventory();
        }

        LoadScene(prevLev);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        // Closes a built game. Does nothing inside the Unity Editor
        Application.Quit();
    }
}
