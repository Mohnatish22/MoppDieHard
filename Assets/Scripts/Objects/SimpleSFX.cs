using UnityEngine;

public class SimpleSFX : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    [Header("Clips")]
    [SerializeField] private AudioClip appearClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip deathClip;

    public void PlayAppear()
    {
        if (appearClip != null)
            source.PlayOneShot(appearClip);
    }

    public void PlayHit()
    {
        if (hitClip != null)
            source.PlayOneShot(hitClip);
    }

    public void PlayDeath()
    {
        if (deathClip != null)
            source.PlayOneShot(deathClip);
    }
}