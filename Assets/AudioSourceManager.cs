using UnityEngine;
using UnityEngine.Audio;

public class AudioSourceManager : MonoBehaviour
{

public static AudioSourceManager Instance;

private AudioSource audioSource;

private void Awake()
{
   
    if (Instance == null)   // Singleton pattern
    {
        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }
    else
    {
        Destroy(gameObject);
        return;
    }

    audioSource = GetComponent<AudioSource>();

    if (audioSource == null)
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }
}

public void PlaySound(AudioClip clip)
{
    if (clip != null)
    {
        audioSource.PlayOneShot(clip);
    }
}

}
