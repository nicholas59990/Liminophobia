using UnityEngine;

public class DontDestroy : MonoBehaviour
{

    /*
    * Static variables
    *
    * Rather than each script keeping track of its own separate list, 
    * this variable will be shared by all objects that have the DontDestroy script on them
    */

    // This will create an array with all the objects thar we want to persist from scene to scene
    private static GameObject[] persistentObjects = new GameObject[3];

    // Each persistent object will get its own number
    public int objectIndex;

    void Awake()
    {

        // This will check a specific entry in our array to see if that object already exists in the scene
        if (persistentObjects[objectIndex] == null)
        {

            // If index is empty, this object is now placed in that spot
            persistentObjects[objectIndex] = gameObject;

            // Whatever you reference in the brackets will be preserved when loading a new scene
            DontDestroyOnLoad(gameObject);
        }

        else if (persistentObjects[objectIndex] != gameObject)
        {
            Destroy(gameObject);
        }
    }

}
