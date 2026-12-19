using UnityEngine;

public class EndSceneAudio : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip deathSoundBackup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Randomly choose a death sound
        AudioClip soundChosen = Random.Range(0,2) == 0 ? deathSound : deathSoundBackup;

        // Play the sound
        AudioSource.PlayClipAtPoint(soundChosen, Vector3.zero);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
