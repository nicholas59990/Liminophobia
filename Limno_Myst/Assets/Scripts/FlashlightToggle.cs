using UnityEngine;
using TMPro;

public class FlashlightToggle : MonoBehaviour
{
    [SerializeField] private Light lightObject;
    private bool on = false;

    // Click sound for toggling flashlight on/off
    [SerializeField] private AudioClip toggleSound;

    // Sound that plays when the battery dies
    [SerializeField] private AudioClip deadSound;

    // Used to check if player hiding or in a transition
    private PlayerMovement playerMovement;

    [Header("Battery")]
    [SerializeField] private TMP_Text batteryText; // UI text that shows the percent
    [SerializeField] private float maxBattery = 100f;
    [SerializeField] private float drainPerSecond = 0.1f;

    private float battery;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        battery = maxBattery;
        lightObject.enabled = on;

        // Find the player's movement script in the scene
        playerMovement = FindFirstObjectByType<PlayerMovement>();

        UpdateBatteryText();
    }

    // Update is called once per frame
    void Update()
    {

        // Ignore clicks while the inventory is open ()
        if (Time.timeScale == 0f)
        {
            return;
        }

        // Ignore clicks while a dialogue is playing
        if (DialogueManager.IsPlaying)
        {
            return;
        }

        // Ignore clicks while the player is hiding
        if (playerMovement != null && playerMovement.IsHidden)
        {
            lightObject.enabled = on;
            return;
        }

        // Left click toggles the flashlight
        if (Input.GetMouseButtonDown(0))
        {

            // Can not turn it on with a dead battery
            if (!lightObject.enabled && battery <= 0f)
            {
                // Play the sound
                if (deadSound != null)
                {
                    AudioSource.PlayClipAtPoint(deadSound, transform.position);
                }

                return;

            }

            lightObject.enabled = !lightObject.enabled;

            // Notifies nearby enemies that can hear the flashlight toggle
            EnemyAIController[] enemies = FindObjectsByType<EnemyAIController>(FindObjectsSortMode.None);

            foreach (EnemyAIController enemy in enemies)
            {

                // Sends the player's position so the enemy investigates the correct location
                Vector3 soundPosition = playerMovement != null ? playerMovement.transform.position : transform.position;

                enemy.HearFlashlight(soundPosition);
            }

            // Play the sound
            if (toggleSound != null)
            {
                AudioSource.PlayClipAtPoint(toggleSound, transform.position);
            }
        }

        // Drain the battery while light is on
        if (lightObject.enabled)
        {
            battery -= drainPerSecond * Time.deltaTime;
        
            // Battery ran out (Light dies)
            if (battery <= 0f)
            {
                battery = 0f;
                lightObject.enabled = false;

                // Play the sound
                if (deadSound != null)
                {
                    AudioSource.PlayClipAtPoint(deadSound, transform.position);
                }
            }

            UpdateBatteryText();
        }
    }

    // Called by the Battery item from ItemSO
    public void AddBattery(float amount)
    {
        battery = Mathf.Min(battery + amount, maxBattery);
        UpdateBatteryText();
    }

    // Resets the flashlight battery to full when starting a new game
    public void ResetBattery()
    {
        battery = maxBattery;
        lightObject.enabled = false;
        on = false;

        UpdateBatteryText();
    }

    // Shows the battery as a whole number percent
    private void UpdateBatteryText()
    {
        if (batteryText != null)
        {
            batteryText.text = "Battery " + Mathf.CeilToInt(battery / maxBattery * 100f) + "%";
        }
    }
}
