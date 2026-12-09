using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GenManager : MonoBehaviour
{
    [Header("Object References")]
    [SerializeField] private Transform WorldGrid;
    [SerializeField] private List<GameObject> RoomPrefabs;
    [SerializeField] private List<GameObject> LightPrefabs;
    [SerializeField] private int mapSize; //MUST BE A SQUARE NUMBER OR IT BREAKS!!!
    [SerializeField] private GameObject EmptyRoomPrefab; // The prefab for an empty room, used to fill in gaps in the grid
    [SerializeField] private GameObject BarrierPrefab; // The prefab for a barrier, used to block off areas of the grid
    [SerializeField] private GameObject SpawnRoomPrefab, ExitRoomPrefab; // The prefabs for the spawn and exit rooms, used to place them in the grid
    // [SerializeField] private GameObject PlayerObject;

    [SerializeField] private GameObject nebulaPrefab; // The prefab for Nebula
    [SerializeField] private GameObject rocketPrefab; // The prefab for the lost toy rockets
    [SerializeField] private GameObject glovesPrefab; // The prefab for the protective gloves
    private List<GameObject> spawnedRockets = new List<GameObject>(); // Stores the five rockets so they can be revealed when Nebula's quest starts
    private GameObject spawnedGloves; // Stores the gloves so they can be revealed after five rockets are returned to Nebula
    private GameObject exitRoom; // Keeps track of the generated exit room
    private GameObject spawnRoom;
    private List<Vector3> generatedRoomPositions = new List<Vector3>(); // Stores only actual room positions, not lights
    public List<GameObject> GeneratedRooms; // A list to keep track of all the rooms that have been generated in the grid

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
        SpawnQuestObjects(); // Spawns Nebula & the five lost toys in random rooms

        // Wait one frame so DontDestroy can remove any duplicate player first
        yield return null;

        SpawnPlayer();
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
        // Find the player that is actually alive (the one carried over from the previous scene)
        GameObject player = GameObject.FindWithTag("Player");
        player.SetActive(false); //Deactivates the player object
        player.transform.position = new Vector3(spawnRoom.transform.position.x, spawnRoom.transform.position.y + 1.5f, spawnRoom.transform.position.z); //Moves the player object to the position of the spawn room and raises it by 1.5 unit on the Y axis
        player.SetActive(true); //Activates the player object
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

    private void SpawnQuestObjects()
    {
        // Creates a separate list of available room positions
        List<Vector3> availableRooms = new List<Vector3>(generatedRoomPositions);

        // Removes the spawn & exit room positions
        availableRooms.Remove(spawnRoom.transform.position);
        availableRooms.Remove(exitRoom.transform.position);

        // Checks that there are enough rooms for Nebula & the five toys
        if (availableRooms.Count < 7)
        {
            Debug.Log("Not enough available rooms to spawn quest objects");
            return;
        }

        // Selects a random room for Nebula
        int ranInd = Random.Range(0, availableRooms.Count);
        Vector3 catPosition = availableRooms[ranInd];
        availableRooms.RemoveAt(ranInd);

        // Spawns Nebula
        Instantiate(nebulaPrefab, catPosition + new Vector3(1.5f, 0.5f, 1.5f), Quaternion.identity, WorldGrid);

        // Spawn five rockets (Each in a random room)
        for (int i = 0; i < 5; i++)
        {
            // Selects a random room from the remaining positions
            ranInd = Random.Range(0, availableRooms.Count);
            Vector3 toyPosition = availableRooms[ranInd];

            // Removes the selected position so it can not be used again
            availableRooms.RemoveAt(ranInd);

            // Spawns the rocket but keeps it hidden until the quest starts
            GameObject rocket = Instantiate(rocketPrefab, toyPosition + new Vector3(1.5f, 0.65f, 1.5f), Quaternion.identity, WorldGrid);
            rocket.SetActive(false);
            spawnedRockets.Add(rocket);
        }

        // Selects a random room for gloves
        ranInd = Random.Range(0, availableRooms.Count);
        Vector3 glovesPosition = availableRooms[ranInd];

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
}
