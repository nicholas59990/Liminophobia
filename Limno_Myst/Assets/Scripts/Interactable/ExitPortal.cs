using UnityEngine;
using System.Collections;
public class ExitPortal : MonoBehaviour, IInteractable
{

    // The Key required to use the portal
    [SerializeField] private string keyNeeded = "Key";

    // Dialogue when the player does not have the key
    [SerializeField] private TextAsset lockedDialogue;

    private LevelPortal levelPortal;
    private InventoryManager inventoryManager;
    public string InteractUIText => "Use Portal";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Gets the inventory manager
        inventoryManager = GameObject.Find("Canvas").GetComponent<InventoryManager>();

        // Gets the existing LevelPortal component
        levelPortal = GetComponent<LevelPortal>();
    }

    public void Interact(PlayerInteract playerInteract)
    {
        // Do not interact during another dialogue
        if (DialogueManager.IsPlaying)
        {
            return;
        }

        // Check if the player has the key
        if (!inventoryManager.HasItem(keyNeeded))
        {
            // Play the locked dialogue
            if (lockedDialogue != null)
            {
                DialogueManager.Instance.StartDialogue(lockedDialogue);
            }
            return;
        }

        ObjectiveHUD.Instance.CompleteObjective();

        // Remove the Key (Was used to unlock portal)
        inventoryManager.RemoveItem(keyNeeded);

        levelPortal.UnlockPortal();
    }
}
