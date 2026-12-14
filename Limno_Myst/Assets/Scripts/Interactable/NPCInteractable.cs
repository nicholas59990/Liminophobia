using System.Collections;
using UnityEngine;

public class NPCInteractable : MonoBehaviour, IInteractable
{

    // The compiled Ink Story for this NPC
    [SerializeField] private TextAsset inkJSON;

    // What the NPC says after the player has the key
    [SerializeField] private TextAsset inkJSONAfterKey;

    // The item that switches the dialogue (must match the key's item name)
    [SerializeField] private string itemNeeded = "Key";

    // Where the camera goes while talking
    [SerializeField] private Transform dialogueCameraPoint;

    // Leave hasQuest unticked for normal NPCs
    [SerializeField] private bool hasQuest = false;

    // Talks again with fewer toys than needed (Nebula)
    [SerializeField] private TextAsset toysReminderJSON;
    // Hands over the toys, asks for the gloves (Nebulas)
    [SerializeField] private TextAsset toysDoneJSON;

    [SerializeField] private TextAsset petOfferJSON;

    // Petting works & reward is given (Nebula)
    [SerializeField] private TextAsset petSuccessJSON;
    // Everything finished
    [SerializeField] private TextAsset questDoneJSON;

    [SerializeField] private string toyName = "Rocket";
    [SerializeField] private int toysNeeded = 5;
    [SerializeField] private string glovesName = "Gloves";

    // The Key pickup prefab
    [SerializeField] private GameObject rewardPref;

    // Sound played after successfully petting Nebula
    [SerializeField] private AudioClip petSound;

    // Where the quest is at
    private enum Stage { Intro, FindToys, FindGloves, Done }
    private Stage stage = Stage.Intro;

    // True while a quest dialogue is running
    private bool busy;

    private InventoryManager inventoryManager;

    // Reference to the world gen (Used to reveal Nebula's toys)
    private GenManager genManager;

    public string InteractUIText => "TALK"; // make it show who you are talking with later

    void Start()
    {
        // Gets the inventory manager from the Canvas
        inventoryManager = GameObject.Find("Canvas").GetComponent<InventoryManager>();

        // Finds the generator so Nebula can reveal her toys
        genManager = FindObjectOfType<GenManager>();
    }

    public void Interact(PlayerInteract playerInteract){

        // Ignore it if a dialogue is already open
        if (DialogueManager.IsPlaying)
        {
            return;
        }

        // Move the camera in front of the NPC
        if (dialogueCameraPoint != null)
        {
            Camera.main.transform.position = dialogueCameraPoint.position;
            Camera.main.transform.rotation = dialogueCameraPoint.rotation;
        }

        // Quest NPCs follow their stages
        if (hasQuest)
        {
            QuestInteract();
            return;
        }

        // Pick which dialogue to play
        TextAsset story = inkJSON;

        if (inkJSONAfterKey != null && inventoryManager.HasItem(itemNeeded))
        {
            story = inkJSONAfterKey;
        }

        DialogueManager.Instance.StartDialogue(story);
    }

    // Quest Mode
    private void QuestInteract()
    {
        switch(stage)
        {
            case Stage.Intro:
                StartCoroutine(Talk(inkJSON, () =>
                {
                    // Moves Nebula's quest to the toy finding stage
                    stage = Stage.FindToys;

                    // Reveals the five rockets after the introduction dialogue
                    genManager.RevealRockets();
                }));
                break;

            case Stage.FindToys:
                if (inventoryManager.CountItem(toyName) >= toysNeeded)
                {
                StartCoroutine(Talk(toysDoneJSON, () =>
                    {
                        // Removes the five rockets from the player's inventory
                        inventoryManager.RemoveItem(toyName);

                        // Moves the quest to the gloves stage
                        stage = Stage.FindGloves;

                        // Reveals the gloves after Kitty receives the rockets
                        genManager.RevealGloves();

                        // Handle the player's Yes or No choice
                        HandlePetChoice();
                    }));
                }
                else
                {
                    StartCoroutine(Talk(toysReminderJSON, null));
                }
                break;


            case Stage.FindGloves:
                StartCoroutine(Talk(petOfferJSON, HandlePetChoice));
                break;

            case Stage.Done:
                StartCoroutine(Talk(questDoneJSON, null));
                break;
        }
    }

    // Handles the Yes/No choice from ink
    private void HandlePetChoice()
    {
        // Yes was selected (0)
        if (DialogueManager.Instance.LastChoiceIndex == 0)
        {
            // Check if the player has gloves
            if (inventoryManager.HasItem(glovesName))
            {
                StartCoroutine(Talk(petSuccessJSON, GiveReward));
            }
            else
            {
                KillPlayer();
            }
        }
    }

    // Plays a dialogue, waits for it to end, then runs the action
    private IEnumerator Talk(TextAsset story, System.Action afterDialogue)
    {

        if (story != null)
        {
            DialogueManager.Instance.StartDialogue(story);

            // Wait a frame so IsPlaying has time to turn on
            yield return null;

            while (DialogueManager.IsPlaying)
            {
                yield return null;
            }
        }

        afterDialogue?.Invoke();
    }

    private void GiveReward()
    {

        // // Double check player still has gloves
        // if (!inventoryManager.HasItem(glovesName))
        // {
        //     KillPlayer();
        //     return;
        // }

        // Play the petting sound
        if(petSound != null)
        {
            AudioSource.PlayClipAtPoint(petSound, transform.position);
        }

        // Removes the gloves after successfully petting Nebula
        inventoryManager.RemoveItem(glovesName);

        stage = Stage.Done;

        // Put the key straight into the inventory
        if (rewardPref != null)
        {
            Item reward = rewardPref.GetComponent<Item>();
            if (reward != null)
            {
                int leftover = inventoryManager.AddItem(reward.itemName, reward.quantity, reward.sprite, reward.itemDescription);

                // Inventory Full
                if (leftover > 0)
                {
                    Instantiate(rewardPref, transform.position + transform.forward * 1f, Quaternion.identity);
                }
            }
        }

        // TODO: NPC Rescue
    }

    private void KillPlayer()
    {
        Debug.Log("Player petted without gloves");

        SceneLoader sceneLoader = FindFirstObjectByType<SceneLoader>();

        if (sceneLoader != null)
        {
            sceneLoader.LoadScene("EndScene");
        }

        // // Respawn the player at the spawn room
        // if (genManager != null)
        // {
        //     genManager.RespawnPlayer();
        // }
    }
}