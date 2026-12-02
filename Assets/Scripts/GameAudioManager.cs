
using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance;

    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Sound Effects")]
    public AudioClip doorOpenSound;
    public AudioClip doorCloseSound;
    public AudioClip memoryActivationSound;
    public AudioClip puzzleOpenSound;
    public AudioClip correctAnswerSound;
    public AudioClip incorrectAnswerSound;
    public AudioClip puzzleCompleteSound;
    public AudioClip flashbackSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public AudioClip GetSound(string soundName)
    {
        switch (soundName)
        {
            case "PuzzleOpen": return puzzleOpenSound;
            case "Correct": return correctAnswerSound;
            case "Incorrect": return incorrectAnswerSound;
            case "Complete": return puzzleCompleteSound;
            case "Flashback": return flashbackSound;
            default: return null;
        }
    }

}
