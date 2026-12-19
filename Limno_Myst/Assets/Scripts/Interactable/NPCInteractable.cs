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

    // Determines whether this NPC uses Speedster's quest progression
    [SerializeField] private bool isSpeedster = false;

    // Determines whether this NPC uses the Traveler's quest progression
    [SerializeField] private bool isTraveler = false;

    // Determines whether this NPC uses the Level 4 Server interaction
    [SerializeField] private bool isServer = false;

    // Talks again with fewer toys than needed (Nebula)
    [SerializeField] private TextAsset toysReminderJSON;

    // Hands over the toys, asks for the gloves (Nebulas)
    [SerializeField] private TextAsset toysDoneJSON;

    [SerializeField] private TextAsset petOfferJSON;
    // Petting works & reward is given (Nebula)
    [SerializeField] private TextAsset petSuccessJSON;

    // Everything finished
    [SerializeField] private TextAsset questDoneJSON;

    // Dialogue played when the player has not collected enough cups
    [SerializeField] private TextAsset cupsReminderJSON;

    // Dialogue played after the player collects all six cups
    [SerializeField] private TextAsset cupsDoneJSON;

    // Dialogue played when player has not collected enough bottles
    [SerializeField] private TextAsset bottlesReminderJSON;

    // Dialogue played after player collects all eight bottles
    [SerializeField] private TextAsset bottlesDoneJSON;

    // Speedster's one time trade dialogue
    [SerializeField] private TextAsset speedsterTradeJSON;

    // Dialogue played after Speedster's quest is completed
    [SerializeField] private TextAsset SpeedsterDoneJSON;

    // Dialogue played when player has not collected enough glowsticks
    [SerializeField] private TextAsset glowsticksReminderJSON;

    // Dialogue played after player has collected all glowsticks
    [SerializeField] private TextAsset glowsticksDoneJSON;

    // Dialogue played when player has not collected enough cereal
    [SerializeField] private TextAsset cerealReminderJSON;

    // Dialogue played after player has collected all cereal
    [SerializeField] private TextAsset cerealDoneJSON;

    // Dialogue played when player has not collected enough burgers
    [SerializeField] private TextAsset burgersReminderJSON;

    // Dialogue played after player has collected all burgers
    [SerializeField] private TextAsset burgersDoneJSON;

    // Traveler's one time trade dialogue
    [SerializeField] private TextAsset travelerTradeJSON;

    // Dialogue played after player has completed the trade & no more quests are left
    [SerializeField] private TextAsset travelerDoneJSON;

    // Dialogue played when the player has not collected enough bars
    [SerializeField] private TextAsset barsReminderJSON;

    // Dialogue player after the player collects all five bars
    [SerializeField] private TextAsset barsDoneJSON;

    // Dialogue played when the player has not collected enough croissants
    [SerializeField] private TextAsset croissantsReminderJSON;

    // Dialogue played after the player collects all seven croissants
    [SerializeField] private TextAsset croissantsDoneJSON;

    // Dialogue played when the player has not collected enough sandwiches
    [SerializeField] private TextAsset sandwichesReminderJSON;

    // Dialogue played after the player collects all ten sandwiches
    [SerializeField] private TextAsset sandwichesDoneJSON;

    // Dialogue played when the player has not collected enough popsicles
    [SerializeField] private TextAsset popsiclesReminderJSON;

    // Dialogue played after the player collects all ten popsicles
    [SerializeField] private TextAsset popsiclesDoneJSON;

    // Dialogue played after Server's quest is completed
    [SerializeField] private TextAsset serverDoneJSON;

    // Names of the collectible items in inventory
    [SerializeField] private string cupName = "Cup";
    [SerializeField] private int cupsNeeded = 6;
    [SerializeField] private string bottleName = "Booze";
    [SerializeField] private int bottlesNeeded = 8;
    [SerializeField] private string toyName = "Rocket";
    [SerializeField] private int toysNeeded = 5;
    [SerializeField] private string glovesName = "Gloves";
    [SerializeField] private string tradeBottleName = "Bottle";
    [SerializeField] private string glowstickName = "Glowstick";
    [SerializeField] private int glowsticksNeeded = 5;
    [SerializeField] private string cerealName = "Cereal";
    [SerializeField] private int cerealNeeded = 7;
    [SerializeField] private string burgerName = "Burger";
    [SerializeField] private int burgersNeeded = 10;
    [SerializeField] private string greenBullName = "GreenBull";
    [SerializeField] private string barName = "Bar";
    [SerializeField] private int barsNeeded = 5;
    [SerializeField] private string croissantName = "Croissant";
    [SerializeField] private int croissantsNeeded = 7;
    [SerializeField] private string sandwichName = "Sandwich";
    [SerializeField] private int sandwichNeeded = 10;
    [SerializeField] private string popsicleName = "Popsicle";
    [SerializeField] private int popsiclesNeeded = 10;


    // The Trade Item prefabs
    [SerializeField] private GameObject bigBatteryPref;
    [SerializeField] private GameObject smallBatteryPref;

    // The Trade Item prefab
    [SerializeField] private GameObject energyDrinkPref;
    // The Key pickup prefab
    [SerializeField] private GameObject rewardPref;

    // Sound played after successfully petting Nebula
    [SerializeField] private AudioClip petSound;

    // Where the quest is at (For Nebula, Speedster, & Traveler)
    private enum Stage
    {
        Intro,
        FindToys,
        FindGloves,
        FindCups,
        FindBottles,
        SpeedsterTrade,
        FindGlowsticks,
        FindCereal,
        FindBurgers,
        TravelerTrade,
        FindBars,
        FindCroissants,
        FindSandwiches,
        FindPopsicles,
        Done,
    }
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

    public void Interact(PlayerInteract playerInteract)
    {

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
            // Camera.main.transform.position = dialogueCameraPoint.position;
            // Camera.main.transform.LookAt(transform.position + Vector3.up * 1.5f);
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

        // Uses Speedster's separate quest progression when the NPC is Speedster
        if (isSpeedster)
        {
            SpeedsterQuestInteract();
            return;
        }

        // Uses the Traveler's separate quest progression when the NPC is Traveler
        if (isTraveler)
        {
            TravelerQuestInteract();
            return;
        }

        // Uses the Server's separate quest progression
        if (isServer)
        {
            ServerQuestInteract();
            return;
        }

        switch (stage)
        {
            case Stage.Intro:

                ObjectiveHUD.Instance.CompleteObjective();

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

                    ObjectiveHUD.Instance.CompleteObjective();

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
                ObjectiveHUD.Instance.CompleteObjective();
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
        if (petSound != null)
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

    // Gives Speedster's key reward after receiving the eight bottles
    private void GiveSpeedsterReward()
    {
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
                    Instantiate(rewardPref, transform.position + transform.forward, Quaternion.identity);
                }
            }
        }
    }

    // Gives Traveler's key reward after receiving the 10 burgers
    private void GiveTravelerReward()
    {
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
                    Instantiate(rewardPref, transform.position + transform.forward, Quaternion.identity);
                }
            }
        }
    }

    // Gives Server's key reward after receiving the 10 popsicles
    private void GiveServerReward()
    {
        // Puts the key straight into the player's inventory
        if (rewardPref != null)
        {
            Item reward = rewardPref.GetComponent<Item>();

            if (reward != null)
            {
                int leftover = inventoryManager.AddItem(reward.itemName, reward.quantity, reward.sprite, reward.itemDescription);

                // Inventory Full
                if (leftover > 0)
                {
                    Instantiate(rewardPref, transform.position + transform.forward, Quaternion.identity);
                }
            }
        }
    }

    // Trades One energy drink (From Level 2 NPC Trade) for 3 Big Batteries & 4 Small Batteries
    private void HandleTravelerTrade()
    {
        // Only trades if the player selected the first dialogue choice
        if (DialogueManager.Instance.LastChoiceIndex != 0)
        {
            return;
        }

        // Checks that the player has the GreenBull
        if (!inventoryManager.HasItem(greenBullName))
        {
            return;
        }

        // Removes the GreenBull from the player's inventory
        inventoryManager.RemoveItem(greenBullName);

        // Gives the player three Big Batteries
        if (bigBatteryPref != null)
        {
            Item reward = bigBatteryPref.GetComponent<Item>();

            if (reward != null)
            {
                int leftover = inventoryManager.AddItem(reward.itemName, 3, reward.sprite, reward.itemDescription);

                // Inventory Full
                if (leftover > 0)
                {
                    Instantiate(bigBatteryPref, transform.position + transform.forward, Quaternion.identity);
                }
            }
        }

        // Gives the player four Small Batteries
        if (smallBatteryPref != null)
        {
            Item reward = smallBatteryPref.GetComponent<Item>();

            if (reward != null)
            {
                int leftover = inventoryManager.AddItem(reward.itemName, 4, reward.sprite, reward.itemDescription);

                // Inventory Full
                if (leftover > 0)
                {
                    Instantiate(smallBatteryPref, transform.position + transform.forward, Quaternion.identity);
                }
            }
        }

        // Prevents the player from trading with the Traveler again
        stage = Stage.Done;
    }

    // Trades one Bottle (Bottle_002) for a energy drink
    private void GiveEnergyDrink()
    {
        // Removes the trade bottle from inventory
        inventoryManager.RemoveItem(tradeBottleName);

        // Adds the Energy Drink to player's inventory
        if (energyDrinkPref != null)
        {
            Item reward = energyDrinkPref.GetComponent<Item>();

            if (reward != null)
            {
                int leftover = inventoryManager.AddItem(reward.itemName, reward.quantity, reward.sprite, reward.itemDescription);

                // Inventory Full
                if (leftover > 0)
                {
                    Instantiate(energyDrinkPref, transform.position + transform.forward, Quaternion.identity);
                }
            }
        }

        // Prevents the player from trading again
        stage = Stage.Done;
    }

    private void KillPlayer()
    {
        Debug.Log("Player petted without gloves");

        // Reset flashlight battery when Nebula kills the player
        ResetPlayerBattery();

        SceneLoader sceneLoader = FindFirstObjectByType<SceneLoader>();

        if (sceneLoader != null)
        {
            sceneLoader.LoadScene("EndScene");
        }
    }

    // Handles Speedster's separate quest progression
    private void SpeedsterQuestInteract()
    {
        switch (stage)
        {
            case Stage.Intro:

                ObjectiveHUD.Instance.CompleteObjective();

                StartCoroutine(Talk(inkJSON, () =>
                {
                    // Only starts the cup quest if the player asks for help
                    if (DialogueManager.Instance.LastChoiceIndex == 2)
                    {
                        // Moves Speedster's quest to the cup finding stage
                        stage = Stage.FindCups;

                        // Reveals the six cups after the introduction dialogue
                        genManager.RevealCups();
                    }
                }));
                break;

            case Stage.FindCups:
                if (inventoryManager.CountItem(cupName) >= cupsNeeded)
                {

                    ObjectiveHUD.Instance.CompleteObjective();
                    StartCoroutine(Talk(cupsDoneJSON, () =>
                        {
                            if (DialogueManager.Instance.LastChoiceIndex == 1)
                            {
                                // Removes the six cups from the player's inventory
                                inventoryManager.RemoveItem(cupName);

                                // Moves the quest to the bottle finding stage
                                stage = Stage.FindBottles;

                                // Reveals the eight bottles after Speedster receives the cups
                                genManager.RevealBottles();
                            }
                        }));
                }
                else
                {
                    // Remind the player to collect the remaining cups
                    StartCoroutine(Talk(cupsReminderJSON, null));
                }
                break;

            case Stage.FindBottles:
                if (inventoryManager.CountItem(bottleName) >= bottlesNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();
                    StartCoroutine(Talk(bottlesDoneJSON, () =>
                        {
                            if (DialogueManager.Instance.LastChoiceIndex == 1)
                            {
                                // Removes the eight bottles from the player's inventory
                                inventoryManager.RemoveItem(bottleName);

                                // Moves the quest to Speedster's trade stage
                                stage = Stage.SpeedsterTrade;

                                // Gives the player the key after receiving the eight bottles
                                GiveSpeedsterReward();

                                // Reveals the separate bottle for trade only if player agreed to the trade
                                genManager.RevealTradeBottle();
                            }
                        }));
                }
                else
                {
                    // Remind the player to collect the remaining bottles
                    StartCoroutine(Talk(bottlesReminderJSON, null));
                }
                break;

            case Stage.SpeedsterTrade:
                StartCoroutine(Talk(speedsterTradeJSON, () =>
                {
                    // Checks whether the player has the trade bottle
                    if (inventoryManager.CountItem(tradeBottleName) >= 1)
                    {
                        ObjectiveHUD.Instance.CompleteObjective();
                        GiveEnergyDrink();
                    }
                }));
                break;

            case Stage.Done:
                // Plays Speedster's final dialogue after the quest is completed
                StartCoroutine(Talk(SpeedsterDoneJSON, null));
                break;
        }
    }

    // Handles the Traveler's separate quest progression
    private void TravelerQuestInteract()
    {
        switch (stage)
        {
            case Stage.Intro:
                // Completes the current exploration objective
                ObjectiveHUD.Instance.CompleteObjective();

                StartCoroutine(Talk(inkJSON, () =>
                {
                    // Starts the glowstick quest after the introduction
                    stage = Stage.FindGlowsticks;

                    // Reveals the five glowsticks
                    genManager.RevealGlowsticks();
                }));
                break;

            case Stage.FindGlowsticks:
                if (inventoryManager.CountItem(glowstickName) >= glowsticksNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(glowsticksDoneJSON, () =>
                    {
                        // Removes the five glowsticks from inventory
                        inventoryManager.RemoveItem(glowstickName);

                        // Moves the quest to the cereal stage
                        stage = Stage.FindCereal;

                        // Reveals the seven cereal boxes
                        genManager.RevealCereal();
                    }));
                }
                else
                {
                    // Reminds the player to collect remaining glowsticks
                    StartCoroutine(Talk(glowsticksReminderJSON, null));
                }
                break;

            case Stage.FindCereal:
                if (inventoryManager.CountItem(cerealName) >= cerealNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(cerealDoneJSON, () =>
                    {
                        // Removes the seven cereal boxes from inventory
                        inventoryManager.RemoveItem(cerealName);

                        // Moves the quest to the burger stage
                        stage = Stage.FindBurgers;

                        // Reveals the ten burgers
                        genManager.RevealBurgers();
                    }));
                }
                else
                {
                    // Reminds the player to collect the remaining cereal
                    StartCoroutine(Talk(cerealReminderJSON, null));
                }
                break;

            case Stage.FindBurgers:
                if (inventoryManager.CountItem(burgerName) >= burgersNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(burgersDoneJSON, () =>
                    {
                        // Removes the ten burgers from inventory
                        inventoryManager.RemoveItem(burgerName);

                        // Gives the player the key after completing the quest
                        GiveTravelerReward();

                        // Moves the quest to the optional trade stage
                        stage = Stage.TravelerTrade;
                    }));
                }
                else
                {
                    // Reminds the player to collect the remaining burgers
                    StartCoroutine(Talk(burgersReminderJSON, null));
                }
                break;

            case Stage.TravelerTrade:
                // Handles the Traveler's optional GreenBull trade
                StartCoroutine(Talk(travelerTradeJSON, HandleTravelerTrade));
                break;
            case Stage.Done:
                // Plays the Traveler's final dialogue
                StartCoroutine(Talk(travelerDoneJSON, null));
                break;
        }
    }

    // Handles the Server's separate quest progression
    private void ServerQuestInteract()
    {
        switch (stage)
        {
            case Stage.Intro:
                // Completes the current exploration objective
                ObjectiveHUD.Instance.CompleteObjective();

                StartCoroutine(Talk(inkJSON, () =>
                {
                    // Starts the bar finding stage
                    stage = Stage.FindBars;

                    // Reveals the five bars
                    genManager.RevealBars();
                }));
                break;

            case Stage.FindBars:
                if (inventoryManager.CountItem(barName) >= barsNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(barsDoneJSON, () =>
                    {
                        // Removes the five bars from inventory
                        inventoryManager.RemoveItem(barName);

                        // Moves the quest to the croissant stage
                        stage = Stage.FindCroissants;

                        // Reveals the seven croissants
                        genManager.RevealCroissants();
                    }));
                }
                else
                {
                    // Reminds the player to collect the remaining bars
                    StartCoroutine(Talk(barsReminderJSON, null));
                }
                break;

            case Stage.FindCroissants:
                if (inventoryManager.CountItem(croissantName) >= croissantsNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(croissantsDoneJSON, () =>
                    {
                        // Removes the seven croissants from inventory
                        inventoryManager.RemoveItem(croissantName);

                        // Moves the quest to the sandwich stage
                        stage = Stage.FindSandwiches;

                        // Reveals the ten sandwiches
                        genManager.RevealSandwiches();
                    }));
                }
                else
                {
                    // Reminds the player to collect the remaining croissants
                    StartCoroutine(Talk(croissantsReminderJSON, null));
                }
                break;

            case Stage.FindSandwiches:
                if (inventoryManager.CountItem(sandwichName) >= sandwichNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(sandwichesDoneJSON, () =>
                    {
                        // Removes the ten sandwiches from inventory
                        inventoryManager.RemoveItem(sandwichName);

                        // Moves the quest to the popsicle stage
                        stage = Stage.FindPopsicles;

                        // Reveals the ten popsicles
                        genManager.RevealPopsicles();
                    }));
                }
                else
                {
                    // Reminds the player to collect the remaining sandwiches
                    StartCoroutine(Talk(sandwichesReminderJSON, null));
                }
                break;

            case Stage.FindPopsicles:
                if (inventoryManager.CountItem(popsicleName) >= popsiclesNeeded)
                {
                    ObjectiveHUD.Instance.CompleteObjective();

                    StartCoroutine(Talk(popsiclesDoneJSON, () =>
                    {
                        // Removes the ten popsicles from inventory
                        inventoryManager.RemoveItem(popsicleName);

                        // Gives the player the key after completing the Server's quest
                        GiveServerReward();

                        // Marks the Server quest as completed
                        stage = Stage.Done;
                    }));
                }
                else
                {
                    // Reminds the player to collect the remaining popsicles
                    StartCoroutine(Talk(popsiclesReminderJSON, null));
                }
                break;

            case Stage.Done:
                // Plays the final Server dialogue
                StartCoroutine(Talk(serverDoneJSON, null));
                break;
        }
    }

    // Resets the persistent player's flashlight battery after death
    public void ResetPlayerBattery()
    {
        FlashlightToggle flashlight = FindFirstObjectByType<FlashlightToggle>();

        if (flashlight != null)
        {
            flashlight.ResetBattery();
        }
    }
}