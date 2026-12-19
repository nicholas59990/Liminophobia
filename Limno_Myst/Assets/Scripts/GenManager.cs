using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using Unity.AI.Navigation;
using System.Collections.Generic;
using System.Collections;

public class GenManager : MonoBehaviour
{
    [Header("Object References")]
    [SerializeField] private Transform WorldGrid;
    [SerializeField] private List<GameObject> RoomPrefabs;
    [SerializeField] private List<GameObject> LightPrefabs;
    [SerializeField] private int mapSize; // MUST BE A SQUARE NUMBER OR IT BREAKS!!!
    [SerializeField] private GameObject EmptyRoomPrefab; // The prefab for an empty room, used to fill in gaps in the grid
    [SerializeField] private GameObject BarrierPrefab; // The prefab for a barrier, used to block off areas of the grid
    [SerializeField] private GameObject SpawnRoomPrefab, ExitRoomPrefab; // The prefabs for the spawn and exit rooms, used to place them in the grid
    [SerializeField] private float npcSpawnHeight = 0.5f; // Spawn height for NPC not to clip through floor
    [SerializeField] private GameObject npcPrefab; // The prefab for Npc
    [SerializeField] private GameObject rocketPrefab; // The prefab for the lost toy rockets
    [SerializeField] private GameObject glovesPrefab; // The prefab for the protective gloves
    [SerializeField] private bool spawnNebulaCollectibles = true; // Determines whether the rockets & gloves spawn
    [SerializeField] private GameObject cupPrefab; // The prefab for the lost cups
    [SerializeField] private GameObject bottlePrefab; // The prefab for the lost bottles
    [SerializeField] private GameObject tradeBottlePrefab; // The prefab for Speedster's trade
    [SerializeField] private bool spawnSpeedsterCollectibles = true; // Determines whether the cups & bottles spawn
    [SerializeField] private GameObject glowstickPrefab; // The prefab for the lost glowsticks
    [SerializeField] private GameObject cerealPrefab; // The prefab for the lost cereals
    [SerializeField] private GameObject burgerPrefab; // The prefab for the lost burgers
    [SerializeField] private bool spawnTravelerCollectibles; // Determines whether the glowsticks, cereal, & burgers spawn
    [SerializeField] private GameObject barPrefab; // The prefab for the five bars
    [SerializeField] private GameObject croissantPrefab; // The prefab for the seven croissants
    [SerializeField] private GameObject sandwichPrefab; // The prefab for the ten sandwiches
    [SerializeField] private GameObject popsiclePrefab; // The prefab for the ten popsicles
    [SerializeField] private bool spawnServerCollectibles; // Determines whether the bar, croissant, sandwich, & popsicle spawn

    // Battery pickups spawned throughout the level
    [Header("Battery Collectibles")]
    [SerializeField] private GameObject bigBatteryPrefab;
    [SerializeField] private GameObject smallBatteryPrefab;
    [SerializeField] private int bigBatterySpawnCount = 2;
    [SerializeField] private int smallBatterySpawnCount = 4;

    [SerializeField] private GameObject enemyModel;
    [SerializeField] private bool enemyHearsFlashlight = false; // Enables flashlight sound detection for this enemy
    [SerializeField] private RuntimeAnimatorController enemyAnimatorController;
    [SerializeField] private List<AIAnimationStateMapping> enemyAnimationStateMappings = new List<AIAnimationStateMapping>();
    [SerializeField] private AudioClip enemyIdleSound;
    [SerializeField] private AudioClip enemyChaseSound;
    [SerializeField, Min(1f)] private float enemyIdleSoundMinInterval = 12f;
    [SerializeField, Min(1f)] private float enemyIdleSoundMaxInterval = 24f;
    [SerializeField, Min(1)] private int enemySpawnCount = 1;
    [SerializeField, Min(0f)] private float enemyMinSpawnDistance = 25f;
    [SerializeField, Min(0.01f)] private float enemyScale = 2f;

    private List<GameObject> spawnedRockets = new List<GameObject>(); // Stores the five rockets so they can be revealed when Nebula's quest starts
    private List<GameObject> spawnedCups = new List<GameObject>(); // Stores the six cups so they can be revealed when Speedster's quest starts
    private List<GameObject> spawnedBottles = new List<GameObject>(); // Stores the eight bottles so they can be revealed when Speedster's second quest starts
    private List<GameObject> spawnedGlowsticks = new List<GameObject>(); // Stores the five glowsticks so they can be revealed when Traveler's first quest starts
    private List<GameObject> spawnedCereal = new List<GameObject>(); // Stores the seven boxes of cereal so they can be revealed when Traveler's second quest starts
    private List<GameObject> spawnedBurgers = new List<GameObject>(); // Stores the ten burgers so they can be revealed when Traveler's third quest starts
    private List<GameObject> spawnedBars = new List<GameObject>(); // Stores the five bars so they can be revealed when Server's quest starts
    private List<GameObject> spawnedCroissants = new List<GameObject>(); // Stores the seven croissants so they can be revealed when Server's second quest starts
    private List<GameObject> spawnedSandwiches = new List<GameObject>(); // Stores the ten sandwiches so they can be revealed when Server's third quest starts
    private List<GameObject> spawnedPopsicles = new List<GameObject>(); // Stores the ten popsicles so they can be revealed when Server's fourth quest starts

    private GameObject spawnedTradeBottle; // Stores the trade bottle so they can be revealed after 8 bottles are returned
    private GameObject spawnedGloves; // Stores the gloves so they can be revealed after five rockets are returned to Nebula
    private GameObject exitRoom; // Keeps track of the generated exit room
    private GameObject spawnRoom;
    private List<Vector3> generatedRoomPositions = new List<Vector3>(); // Stores only actual room positions, not lights
    public List<GameObject> GeneratedRooms; // A list to keep track of all the rooms that have been generated in the grid
    private Vector3 npcRoomPosition; // Stores the room position used for the NPC
    [Header("Map Generation Settings")]
    public int mapEmptiness; //the chance of an empty room spawning
    public int mapBrightness; //the chance of a light spawning in a room
    private int mapSizeSquareRoot; // The square root of the map size, used for grid calculations
    private Vector3 currentPosition; // The current position in the grid where the next room will be placed
    public GenState currentState; // The current state of the world generation process
    private float currentPositionX, currentPositionZ, positionTracker, currentRoomIndex; // The current X and Z coordinates in the grid and a tracker for how many rooms have been placed in the current row
    [SerializeField] private float roomSize = 7f; // The size of each room, used to calculate the next position in the grid

    private IEnumerator Start()
    {
        GenerateWorld();

        ReduceHidingSpots();

        if (SceneManager.GetActiveScene().name == "Level 1")
        {
            ObjectiveHUD.Instance.SetObjective("Explore Level 1");
        }

        if (SceneManager.GetActiveScene().name == "Level 2")
        {
            ObjectiveHUD.Instance.SetObjective("Explore Level 2");
        }

        if (SceneManager.GetActiveScene().name == "Level 3")
        {
            ObjectiveHUD.Instance.SetObjective("Explore Level 3");
        }

        if (SceneManager.GetActiveScene().name == "Level 4")
        {
            ObjectiveHUD.Instance.SetObjective("Explore Level 4");
        }

        SpawnNPC(); // Spawns the NPC
        SpawnQuestObjects(); // Spawns the five lost toys in random rooms (Nebula's Quest items)
        SpawnSpeedsterCollectibles(); // Spawns the six cups & eight bottles in random rooms (Speedster's Quest items)
        SpawnTravelerCollectibles(); // Spawns the five glowsticks, seven boxes of cereal, & ten burgers in random rooms (Traveler's Quest items)
        SpawnServerCollectibles(); // Spawns the five bars, seven croissants, ten sandwiches, & ten popsicles in random rooms (Server's Quest)
        SpawnBatteryCollectibles(); // Spawns big and small batteries throughout the level

        BuildRuntimeNavMesh();
        // Wait one frame so DontDestroy can remove any duplicate player first
        yield return null;
        SpawnPlayer();
        SpawnHostile();
    }

    public void GenerateWorld()
    {
        mapSizeSquareRoot = (int)Mathf.Sqrt(mapSize);
        for (int i = 0; i < mapEmptiness; i++) //Spawns empty rooms based on the mapEmptiness variable
        {
            RoomPrefabs.Add(EmptyRoomPrefab); //Adds the empty room prefab to the list of room prefabs
        }
        for (int state = 0; state < System.Enum.GetNames(typeof(GenState)).Length; state++)
        {
            for (int i = 0; i < mapSize; i++)
            {
                if (positionTracker == mapSizeSquareRoot) //move the postion back to the start of the next row if the current row is full
                {
                    positionTracker = 0;
                    currentPositionX = 0;
                    currentPositionZ += roomSize;
                }
                currentPosition = new(currentPositionX, 0, currentPositionZ);
                switch (currentState)
                {
                    case GenState.GeneratingRoom:
                        GeneratedRooms.Add(Instantiate(RoomPrefabs[Random.Range(0, RoomPrefabs.Count)], currentPosition, Quaternion.identity, WorldGrid)); //Instantiates the room prefab at the current position and sets its parent to the WorldGrid
                        generatedRoomPositions.Add(currentPosition);
                        break;
                    case GenState.GeneratingLight:
                        int lightChance = Random.Range(-1, mapBrightness); //Generates a random number between 0 and 100 to determine if a light should be spawned
                        if (lightChance == 0) //If the random number is 0, spawn a light
                            GeneratedRooms.Add(Instantiate(LightPrefabs[Random.Range(0, LightPrefabs.Count)], currentPosition, Quaternion.identity, WorldGrid)); //Instantiates the light prefab at the current position and sets its parent to the WorldGrid
                        break;
                    case GenState.GeneratingBarrier:
                        if (i == 0)
                        {
                            GenerateBarrier();
                        }
                        break;
                }
                currentRoomIndex++;
                positionTracker++; //keeps track of how many rooms have been placed in the current row
                currentPositionX += roomSize; //Adds more position to the X axis for the next room to be placed
            }
            NextState(); //Moves to the next state in the world generation process
            switch (currentState)
            {
                case GenState.GeneratingSpawnRoom:
                    int spawnRoomReplace = Random.Range(0, GeneratedRooms.Count); //Generates a random number between 0 and the number of generated rooms to determine which room to replace with the spawn room
                    spawnRoom = Instantiate(SpawnRoomPrefab, GeneratedRooms[spawnRoomReplace].transform.position, Quaternion.identity, WorldGrid); //Instantiates the spawn room prefab at the position of the room to be replaced
                    Destroy(GeneratedRooms[spawnRoomReplace]); //Removes the room that is being replaced
                    GeneratedRooms[spawnRoomReplace] = spawnRoom; //Replaces the old room with the new spawn room
                    break;
                case GenState.GeneratingExitRoom:
                    int exitRoomReplace = Random.Range(0, GeneratedRooms.Count); //Generates a random number between 0 and the number of generated rooms to determine which room to replace with the exit room
                    exitRoom = Instantiate(ExitRoomPrefab, GeneratedRooms[exitRoomReplace].transform.position, Quaternion.identity, WorldGrid); //Instantiates the exit room prefab at the position of the room to be replaced
                    Destroy(GeneratedRooms[exitRoomReplace]); //Removes the room that is being replaced
                    GeneratedRooms[exitRoomReplace] = exitRoom; //Replaces the old room with the new exit room
                    break;
            }
        }
    }

    // Reduces the number of hiding spots in depending on the current level
    private void ReduceHidingSpots()
    {

        int reductionPercentage = 0;

        // Each new level removes another 15% of the original hiding spots
        switch (SceneManager.GetActiveScene().name)
        {
            case "Level 1":
                reductionPercentage = 15;
                break;

            case "Level 2":
                reductionPercentage = 30;
                break;

            case "Level 4":
                reductionPercentage = 45;
                break;

            default:
                return;
        }

        List<HideInteractable> hidingSpots = new List<HideInteractable>();

        // Collects all hiding spots from the generated room
        foreach (GameObject room in GeneratedRooms)
        {
            if (room != null)
            {
                hidingSpots.AddRange(room.GetComponentsInChildren<HideInteractable>(true));
            }
        }

        // Calculate how many hiding spots should be disabled
        int spotsToDisable = Mathf.RoundToInt(hidingSpots.Count * (reductionPercentage / 100f));

        // Randomly disables the selected hiding spots
        for (int i = 0; i < spotsToDisable; i++)
        {
            int randInd = Random.Range(0, hidingSpots.Count);

            hidingSpots[randInd].gameObject.SetActive(false);
            hidingSpots.RemoveAt(randInd);
        }
    }

    private void GenerateBarrier()
    {
        for (int row = -1; row <= mapSizeSquareRoot; row++)
        {
            for (int col = -1; col <= mapSizeSquareRoot; col++)
            {
                bool isBorder = row == -1 || row == mapSizeSquareRoot || col == -1 || col == mapSizeSquareRoot;
                if (!isBorder)
                {
                    continue;
                }
                Vector3 pos = new Vector3(col * roomSize, 0, row * roomSize);
                Instantiate(BarrierPrefab, pos, Quaternion.identity, WorldGrid);
            }
        }
    }

    private void SpawnPlayer()
    {
        RespawnPlayer();
    }

    public void RespawnPlayer()
    {
        if (spawnRoom == null)
        {
            Debug.LogError("Cannot respawn the player because the generated spawn room is missing.", this);
            return;
        }

        // Find the player that is actually alive (the one carried over from the previous scene)
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Cannot respawn the player because no active object has the Player tag.", this);
            return;
        }

        Rigidbody body = player.GetComponent<Rigidbody>();
        if (body != null && !body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        player.SetActive(false);
        Vector3 spawnPosition = spawnRoom.transform.position + Vector3.up * 1.5f;
        player.transform.SetPositionAndRotation(spawnPosition, spawnRoom.transform.rotation);
        player.SetActive(true);
    }

    private void BuildRuntimeNavMesh()
    {
        if (WorldGrid == null)
        {
            Debug.LogError("Cannot build the runtime NavMesh because WorldGrid is not assigned.", this);
            return;
        }

        NavMeshSurface surface = WorldGrid.GetComponent<NavMeshSurface>();
        if (surface == null)
        {
            surface = WorldGrid.gameObject.AddComponent<NavMeshSurface>();
        }

        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.BuildNavMesh();
    }

    private void SpawnHostile()
    {
        if (enemyModel == null || enemyAnimatorController == null)
        {
            // Debug.LogError("Assign the Bonewalker model and its Animator Controller on GenManager.", this);
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            //Debug.LogError("Cannot spawn Bonewalkers because no active object has the Player tag.", this);
            return;
        }

        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        for (int i = 0; i < enemySpawnCount; i++)
        {
            bool spawned = false;
            while (availableRooms.Count > 0)
            {
                int roomIndex = Random.Range(0, availableRooms.Count);
                Vector3 roomPosition = availableRooms[roomIndex];
                availableRooms.RemoveAt(roomIndex);

                NavMeshHit navMeshHit;
                Vector3 samplePosition = roomPosition + Vector3.up * 2f;
                if (!NavMesh.SamplePosition(samplePosition, out navMeshHit, 4f, NavMesh.AllAreas))
                {
                    continue;
                }

                if ((navMeshHit.position - player.transform.position).sqrMagnitude <
                    enemyMinSpawnDistance * enemyMinSpawnDistance)
                {
                    continue;
                }

                CreateEnemy(navMeshHit.position);
                spawned = true;
                break;
            }

            if (!spawned)
            {
                Debug.LogWarning("No valid distant room remained for an Enemy spawn.", this);
                return;
            }
        }
    }

    private void CreateEnemy(Vector3 position)
    {
        GameObject enemy = Instantiate(enemyModel, position, Quaternion.identity, WorldGrid);
        enemy.transform.localScale = Vector3.one * enemyScale;

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = enemy.AddComponent<NavMeshAgent>();
        }
        agent.speed = 3.5f;
        agent.radius = 0.4f;
        agent.height = 2f;
        agent.stoppingDistance = 1f;

        Animator animator = enemy.GetComponentInChildren<Animator>();
        if (animator == null)
        {
            animator = enemy.AddComponent<Animator>();
        }
        animator.runtimeAnimatorController = enemyAnimatorController;

        EnemyAIAnimationController animationController = enemy.GetComponent<EnemyAIAnimationController>();
        if (animationController == null)
        {
            animationController = enemy.AddComponent<EnemyAIAnimationController>();
        }
        if (enemyAnimationStateMappings.Count > 0)
        {
            animationController.ConfigureAnimationStates(enemyAnimationStateMappings);
        }
        animationController.ConfigureStateSounds(
            enemyIdleSound,
            enemyChaseSound,
            enemyIdleSoundMinInterval,
            enemyIdleSoundMaxInterval);

        if (enemy.GetComponent<EnemyAIController>() == null)
        {
            enemy.AddComponent<EnemyAIController>();
        }

        // Enables flashlight sound detection only when selected in the Inspector
        enemy.GetComponent<EnemyAIController>().SetFlashlightHearing(enemyHearsFlashlight);

        //Debug.Log("Spawned Bonewalker at " + enemy.transform.position, enemy);
    }

    public void NextState()
    {
        currentState++;
        currentRoomIndex = 0;
        currentPositionX = 0;
        currentPositionZ = 0;
        positionTracker = 0;
        currentPosition = Vector3.zero;
    }

    // Spawns the Nebula's collectibles
    private void SpawnQuestObjects()
    {

        // Stops here if Nebula's collectibles should not spawn
        if (!spawnNebulaCollectibles)
        {
            return;
        }

        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Removes the NPC's room so collectibles can not spawn there
        availableRooms.Remove(npcRoomPosition);

        // Checks that there are enough rooms the five toys & gloves
        if (availableRooms.Count < 6)
        {
            Debug.Log("Not enough available rooms to spawn quest objects");
            return;
        }

        // Spawn five rockets (Each in a random room)
        for (int i = 0; i < 5; i++)
        {
            // Selects a random room from the remaining positions
            int toyIndex = Random.Range(0, availableRooms.Count);
            Vector3 toyPosition = availableRooms[toyIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(toyIndex);

            // Spawns the rocket but keeps it hidden until the quest starts
            GameObject rocket = Instantiate(rocketPrefab, toyPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
            rocket.SetActive(false);
            spawnedRockets.Add(rocket);
        }

        // Selects a random room for gloves
        int gloveIndex = Random.Range(0, availableRooms.Count);
        Vector3 glovesPosition = availableRooms[gloveIndex];

        // Spawns the gloves but keeps them hidden until the rockets are returned
        spawnedGloves = Instantiate(glovesPrefab, glovesPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
        spawnedGloves.SetActive(false);
    }

    // Makes all five rockets visible when Nebula's quest begins
    public void RevealRockets()
    {
        foreach (GameObject rocket in spawnedRockets)
        {
            rocket.SetActive(true);
        }
    }

    // Makes the gloves visible after the player returns the five rockets
    public void RevealGloves()
    {
        if (spawnedGloves != null)
        {
            spawnedGloves.SetActive(true);
        }
    }

    // Spawns NPC
    private void SpawnNPC()
    {
        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Selects a random room for Nebula
        int ranInd = Random.Range(0, availableRooms.Count);
        npcRoomPosition = availableRooms[ranInd];

        // Spawns NPC
        GameObject npc = Instantiate(npcPrefab, npcRoomPosition + new Vector3(1.5f, npcSpawnHeight, 1.5f), Quaternion.identity, WorldGrid);
        Debug.Log("Spawned NPC at " + npc.transform.position, npc);
    }

    // Spawns the Speedster's collectibles
    private void SpawnSpeedsterCollectibles()
    {
        // Stops here if Speedster collectibles should not spawn
        if (!spawnSpeedsterCollectibles)
        {
            return;
        }

        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Removes the NPC's room so collectibles can not spawn there
        availableRooms.Remove(npcRoomPosition);

        // Checks that there are enough rooms for Cups, Trade Bottle, & Bottles
        if (availableRooms.Count < 15)
        {
            Debug.Log("Not enough available rooms to spawn quest objects");
            return;
        }

        // Spawn six cups (Each in a random room)
        for (int i = 0; i < 6; i++)
        {
            // Selects a random room from the remaining positions
            int cupIndex = Random.Range(0, availableRooms.Count);
            Vector3 cupPosition = availableRooms[cupIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(cupIndex);

            // Spawns the cup but keeps it hidden until the quest starts
            GameObject cup = Instantiate(cupPrefab, cupPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
            cup.SetActive(false);
            spawnedCups.Add(cup);
        }

        // Spawn eight bottles (Each in a random room)
        for (int i = 0; i < 8; i++)
        {
            // Selects a random room from the remaining positions
            int bottleIndex = Random.Range(0, availableRooms.Count);
            Vector3 bottlePosition = availableRooms[bottleIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(bottleIndex);

            // Spawns the bottle but keeps it hidden until the quest starts
            GameObject bottle = Instantiate(bottlePrefab, bottlePosition + new Vector3(1.5f, 0.91f, 1.5f), Quaternion.identity, WorldGrid);
            bottle.SetActive(false);
            spawnedBottles.Add(bottle);
        }

        // Selects a random room for Speedster's trade bottle
        int tradeBottleIndex = Random.Range(0, availableRooms.Count);
        Vector3 tradeBottlePosition = availableRooms[tradeBottleIndex];

        // Spawns the separate trade bottle but keeps it hidden until trade is offered
        spawnedTradeBottle = Instantiate(tradeBottlePrefab, tradeBottlePosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
        spawnedTradeBottle.SetActive(false);
    }

    // Spawns the Traveler's collectibles
    private void SpawnTravelerCollectibles()
    {
        // Stops here if Traveler's collectibles should not spawn
        if (!spawnTravelerCollectibles)
        {
            return;
        }

        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Removes the NPC's room so collectibles can not spawn there
        availableRooms.Remove(npcRoomPosition);

        // Checks that there are enough rooms for Glowsticks, Cereal, & Burgers
        if (availableRooms.Count < 22)
        {
            Debug.Log("Not enough available rooms to spawn quest objects");
            return;
        }

        // Spawn five glowsticks (Each in a random room)
        for (int i = 0; i < 5; i++)
        {
            // Selects a random room from the remaining positions
            int glowStickIndex = Random.Range(0, availableRooms.Count);
            Vector3 glowStickPosition = availableRooms[glowStickIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(glowStickIndex);

            // Spawns the glowstick but keeps it hidden until the quest starts
            GameObject glowstick = Instantiate(glowstickPrefab, glowStickPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
            glowstick.SetActive(false);
            spawnedGlowsticks.Add(glowstick);
        }

        // Spawn seven cereal boxes (Each in a random room)
        for (int i = 0; i < 7; i++)
        {
            // Selects a random room from the remaining positions
            int cerealIndex = Random.Range(0, availableRooms.Count);
            Vector3 cerealPosition = availableRooms[cerealIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(cerealIndex);

            // Spawns the cereal but keeps it hidden until the quest starts
            GameObject cereal = Instantiate(cerealPrefab, cerealPosition + new Vector3(1.5f, 0.91f, 1.5f), Quaternion.identity, WorldGrid);
            cereal.SetActive(false);
            spawnedCereal.Add(cereal);
        }

        // Spawn ten burgers (Each in a random room)
        for (int i = 0; i < 10; i++)
        {
            // Selects a random room from the remaining positions
            int burgerIndex = Random.Range(0, availableRooms.Count);
            Vector3 burgerPosition = availableRooms[burgerIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(burgerIndex);

            // Spawns the burger but keeps it hidden until the quest starts
            GameObject burger = Instantiate(burgerPrefab, burgerPosition + new Vector3(1.5f, 0.91f, 1.5f), Quaternion.identity, WorldGrid);
            burger.SetActive(false);
            spawnedBurgers.Add(burger);
        }
    }

    // Spawns the Server's collectibles in random rooms
    private void SpawnServerCollectibles()
    {
        // Stops here if Server's collectibles should not spawn
        if (!spawnServerCollectibles)
        {
            return;
        }

        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Removes the NPC's room so collectibles can not spawn there
        availableRooms.Remove(npcRoomPosition);

        // Checks that there are enough rooms for Glowsticks, Cereal, & Burgers
        if (availableRooms.Count < 32)
        {
            Debug.Log("Not enough available rooms to spawn quest objects");
            return;
        }

        // Spawn five bars (Each in a random room)
        for (int i = 0; i < 5; i++)
        {
            // Selects a random room from the remaining positions
            int barIndex = Random.Range(0, availableRooms.Count);
            Vector3 barPosition = availableRooms[barIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(barIndex);

            // Spawns the bars but keeps it hidden until the quest starts
            GameObject bar = Instantiate(barPrefab, barPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
            bar.SetActive(false);
            spawnedBars.Add(bar);
        }

        // Spawn seven croissants (Each in a random room)
        for (int i = 0; i < 7; i++)
        {
            // Selects a random room from the remaining positions
            int croissantIndex = Random.Range(0, availableRooms.Count);
            Vector3 croissantPosition = availableRooms[croissantIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(croissantIndex);

            // Spawns the croissant but keeps it hidden until the quest starts
            GameObject croissant = Instantiate(croissantPrefab, croissantPosition + new Vector3(1.5f, 0.58f, 1.5f), Quaternion.identity, WorldGrid);
            croissant.SetActive(false);
            spawnedCroissants.Add(croissant);
        }

        // Spawn ten sandwich (Each in a random room)
        for (int i = 0; i < 10; i++)
        {
            // Selects a random room from the remaining positions
            int sandwichIndex = Random.Range(0, availableRooms.Count);
            Vector3 sandwichPosition = availableRooms[sandwichIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(sandwichIndex);

            // Spawns the sandwich but keeps it hidden until the quest starts
            GameObject sandwich = Instantiate(sandwichPrefab, sandwichPosition + new Vector3(1.5f, 0.6f, 1.5f), Quaternion.identity, WorldGrid);
            sandwich.SetActive(false);
            spawnedSandwiches.Add(sandwich);
        }

        // Spawn ten popsicle (Each in a random room)
        for (int i = 0; i < 10; i++)
        {
            // Selects a random room from the remaining positions
            int popsicleIndex = Random.Range(0, availableRooms.Count);
            Vector3 popsiclePosition = availableRooms[popsicleIndex];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(popsicleIndex);

            // Spawns the popsicle but keeps it hidden until the quest starts
            GameObject popsicle = Instantiate(popsiclePrefab, popsiclePosition + new Vector3(1.5f, 0.71f, 1.5f), Quaternion.identity, WorldGrid);
            popsicle.SetActive(false);
            spawnedPopsicles.Add(popsicle);
        }
    }

    // Spawns big & small battery pickups in random rooms
    private void SpawnBatteryCollectibles()
    {
        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Removes the NPC's room so collectibles can not spawn there
        availableRooms.Remove(npcRoomPosition);

        // Checks that both batteyr prefabs are assigned
        if (bigBatteryPrefab == null || smallBatteryPrefab == null)
        {
            return;
        }

        // Checks that enough rooms are available
        if (availableRooms.Count < bigBatterySpawnCount + smallBatterySpawnCount)
        {
            Debug.Log("Not enough available rooms to spawn quest objects");
            return;
        }

        // Spawns big batteries in random rooms
        for (int i = 0; i < bigBatterySpawnCount; i++)
        {
            int batteryIndex = Random.Range(0, availableRooms.Count);
            Vector3 batteryPosition = availableRooms[batteryIndex];
            availableRooms.RemoveAt(batteryIndex);

            // Creates the big battery in the selected room
            Instantiate(bigBatteryPrefab, batteryPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
        }

        // Spawns small batteries in random rooms
        for (int i = 0; i < smallBatterySpawnCount; i++)
        {
            int batteryIndex = Random.Range(0, availableRooms.Count);
            Vector3 batteryPosition = availableRooms[batteryIndex];
            availableRooms.RemoveAt(batteryIndex);

            // Creates the small battery in the selected room
            Instantiate(smallBatteryPrefab, batteryPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
        }
    }

    // Makes the cups visible when Speedster's quest starts
    public void RevealCups()
    {
        foreach (GameObject cup in spawnedCups)
        {
            cup.SetActive(true);
        }
    }

    // Makes the bottles visible after the player returns the six cups
    public void RevealBottles()
    {
        foreach (GameObject bottle in spawnedBottles)
        {
            bottle.SetActive(true);
        }
    }

    // Makes the trade bottle visible after the player returns the eight bottles of booze
    public void RevealTradeBottle()
    {
        if (spawnedTradeBottle != null)
        {
            spawnedTradeBottle.SetActive(true);
        }
    }

    // Makes the glowsticks visible when Traveler's quest starts
    public void RevealGlowsticks()
    {
        foreach (GameObject glowstick in spawnedGlowsticks)
        {
            glowstick.SetActive(true);
        }
    }

    // Makes the cereal visible after the player returns the five glowsticks
    public void RevealCereal()
    {
        foreach (GameObject cereal in spawnedCereal)
        {
            cereal.SetActive(true);
        }
    }

    // Makes the burgers visible after the player returns the seven boxes of cereal
    public void RevealBurgers()
    {
        foreach (GameObject burger in spawnedBurgers)
        {
            burger.SetActive(true);
        }
    }

    // Makes the bars visible when Server's quest starts
    public void RevealBars()
    {
        foreach (GameObject bar in spawnedBars)
        {
            bar.SetActive(true);
        }
    }

    // Makes the croissants visible after the player returns the five bars
    public void RevealCroissants()
    {
        foreach (GameObject croissant in spawnedCroissants)
        {
            croissant.SetActive(true);
        }
    }

    // Makes the sandwiches visible after the player returns the seven croissants
    public void RevealSandwiches()
    {
        foreach (GameObject sandwich in spawnedSandwiches)
        {
            sandwich.SetActive(true);
        }
    }

    // Makes the popsicles visible after the player returns the ten sandwiches
    public void RevealPopsicles()
    {
        foreach (GameObject popsicle in spawnedPopsicles)
        {
            popsicle.SetActive(true);
        }
    }
}
