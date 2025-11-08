using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource knifeSound;
    [SerializeField] private AudioSource moveSound;
    [SerializeField] private AudioClip moveClip;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void PlayKnifeSound(AudioClip clip)
    {
        if (knifeSound != null && clip != null)
            knifeSound.PlayOneShot(clip);
    }

    public void PlayMoveSound()
    {
        if (moveSound != null && moveClip != null)
            moveSound.PlayOneShot(moveClip, 0.1f);
    }
}
