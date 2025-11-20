using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    
    [Header("Audio Clips")]
    public AudioClip clickSound;
    public AudioClip winSound;
    public AudioClip drawSound;
    
    private AudioSource audioSource;
    
    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    public void PlayClick()
    {
        PlaySound(clickSound);
    }
    
    public void PlayWin()
    {
        PlaySound(winSound);
    }
    
    public void PlayDraw()
    {
        PlaySound(drawSound);
    }
    
    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
