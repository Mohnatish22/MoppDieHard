using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ReflectableItemAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [Header("Clips")]
    [SerializeField] private AudioClip appearClip;
    [SerializeField] private AudioClip hitClip;

    [Header("Settings")]
    [SerializeField] private float volume = 1f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.97f, 1.03f);

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    public void PlayAppear()
    {
        PlayClip(appearClip);
    }

    public void PlayHit()
    {
        PlayClip(hitClip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.volume = volume;
        audioSource.PlayOneShot(clip);
    }
}