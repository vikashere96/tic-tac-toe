using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance;
    
    [Header("Particle Systems")]
    public ParticleSystem winParticles;
    public ParticleSystem clickParticles;
    
    void Awake()
    {
        Instance = this;
    }
    
    public void PlayWinEffect(Vector3 position)
    {
        if (winParticles != null)
        {
            winParticles.transform.position = position;
            winParticles.Play();
        }
    }
    
    public void PlayClickEffect(Vector3 position)
    {
        if (clickParticles != null)
        {
            clickParticles.transform.position = position;
            clickParticles.Play();
        }
    }
}
