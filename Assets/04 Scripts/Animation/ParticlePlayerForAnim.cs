using UnityEngine;

public class ParticlePlayerForAnim : MonoBehaviour
{
    [SerializeField] private ParticleSystem psChargeTransition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void PlayParticle()
    {
        psChargeTransition.Play();
    }
    
    void StopParticle()
    {
        psChargeTransition.Stop();
    }
    
}
