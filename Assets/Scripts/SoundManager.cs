using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Singleton instance so other scripts can easily find it
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [Tooltip("Used for 2D sounds (UI clicks, general feedback)")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip correctPlacementClip;
    public AudioClip incorrectPlacementClip;

    private void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Call this when a correct object is placed
    public void PlayCorrectSound(Vector3 position)
    {
        if (correctPlacementClip != null)
        {
            // PlayClipAtPoint creates a temporary audio source at the socket's position
            // so the sound feels like it's coming from the object in 3D space
            AudioSource.PlayClipAtPoint(correctPlacementClip, position, 1f);
        }
    }

    // Call this when a wrong object is placed
    public void PlayIncorrectSound(Vector3 position)
    {
        if (incorrectPlacementClip != null)
        {
            AudioSource.PlayClipAtPoint(incorrectPlacementClip, position, 1f);
        }
    }
}