using UnityEngine;
using UnityEngine.SceneManagement; // needed for SceneManager

public class PauseMenu : MonoBehaviour
{

    [SerializeField] private GameObject pausePanel;

    // The panel that lists the controls
    [SerializeField] private GameObject controlsPanel;

    // Other scripts can check this
    public static bool IsPaused {get; private set;}

    // Update is called once per frame
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (IsPaused)
        {
            Resume();
        }

        // Only pause during normal play (not with inventory open or in dialogue)
        else if (Time.timeScale != 0f && !DialogueManager.IsPlaying)
        {
            Pause();
        }
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioListener.pause = true; // Pause all game audio
    }

    // Public so the Resume button can call it
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        controlsPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        AudioListener.pause = false; // Resume all game audio
    }

    // Public so the Quit button can call it
    public void Quit()
    {
       // Unfreeze the game and reset the pause state
       Time.timeScale = 1f;
       IsPaused = false;

       // Make sure audio is restored when returning to the Main Menu
       AudioListener.pause = false;

       // Show the cursor for the menu
       Cursor.lockState = CursorLockMode.None;
       Cursor.visible = true;

       // Destroy everything that survived scene changes
       foreach (DontDestroy obj in FindObjectsByType<DontDestroy>(FindObjectsSortMode.None))
        {
            Destroy(obj.gameObject);
        }

        SceneManager.LoadScene("StartMenu");
    }

    // Public so the Controls button can call it
    public void ShowControls()
    {
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    // Public so the Back button can call it
    public void HideControls()
    {
        controlsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }
}
