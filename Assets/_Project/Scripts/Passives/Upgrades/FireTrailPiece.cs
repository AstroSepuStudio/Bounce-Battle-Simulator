using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class FireTrailPiece : MonoBehaviour
{
    [SerializeField] ParticleSystem particles;

    void Awake()
    {
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void Activate(Vector3 position)
    {
        transform.position = position;
        particles.Play();
    }

    public void Deactivate()
    {
        particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}
