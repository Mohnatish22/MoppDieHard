using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudioController : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip walkClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip damageClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private float walkInterval = 0.4f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    private float walkTimer;
    private bool isMoving;
    private bool isDead;

    private void Awake()
    {
        if (source == null)
            source = GetComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
    }

    private void Update()
    {
        if (isDead)
            return;

        if (!isMoving || walkClip == null)
            return;

        walkTimer -= Time.deltaTime;

        if (walkTimer <= 0f)
        {
            Play(walkClip);
            walkTimer = walkInterval;
        }
    }

    public void SetMoving(bool moving)
    {
        isMoving = moving;

        if (!moving)
            walkTimer = 0f;
    }

    public void PlayHit()
    {
        if (isDead)
            return;

        Play(hitClip);
    }

    public void PlayDamage()
    {
        if (isDead)
            return;

        Play(damageClip);
    }

    public void PlayDeath()
    {
        if (isDead)
            return;

        isDead = true;
        Play(deathClip);
    }

    private void Play(AudioClip clip)
    {
        if (source == null || clip == null)
            return;

        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(clip);
    }
}