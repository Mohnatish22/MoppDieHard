using UnityEngine;
using System.Collections;

public class EnemyAudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Movement")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moveThreshold = 0.05f;
    [SerializeField] private bool autoDetectMovement = true;

    [Header("Ambient Random")]
    [SerializeField] private AudioClip[] ambientClips;
    [SerializeField] private bool playAmbientRandom = true;
    [SerializeField] private float ambientMinDelay = 2f;
    [SerializeField] private float ambientMaxDelay = 5f;
    [SerializeField] private Vector2 ambientPitchRange = new Vector2(0.95f, 1.05f);
    [SerializeField] private Vector2 ambientVolumeRange = new Vector2(0.15f, 0.3f);

    [Header("Footstep Random")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private bool useRandomFootsteps = true;
    [SerializeField] private float footstepInterval = 0.4f;
    [SerializeField] private Vector2 footstepPitchRange = new Vector2(0.95f, 1.08f);
    [SerializeField] private Vector2 footstepVolumeRange = new Vector2(0.2f, 0.35f);

    [Header("SFX Random")]
    [SerializeField] private AudioClip[] hitClips;
    [SerializeField] private AudioClip[] deathClips;
    [SerializeField] private Vector2 sfxPitchRange = new Vector2(0.95f, 1.05f);
    [SerializeField] private Vector2 sfxVolumeRange = new Vector2(0.85f, 1f);

    [Header("Death")]
    [SerializeField] private float destroyDelayAfterDeath = 0.8f;

    private bool isDead;
    private bool footstepRoutineRunning;
    private Coroutine ambientRoutine;
    private Coroutine footstepRoutine;

    private int lastAmbientIndex = -1;
    private int lastFootstepIndex = -1;
    private int lastHitIndex = -1;
    private int lastDeathIndex = -1;

    private void Reset()
    {
        rb = GetComponent<Rigidbody2D>();

        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length > 0) ambientSource = sources[0];
        if (sources.Length > 1) footstepSource = sources[1];
        if (sources.Length > 2) sfxSource = sources[2];
    }

    private void Awake()
    {
        SetupSources();
    }

    private void Start()
    {
        if (playAmbientRandom)
            ambientRoutine = StartCoroutine(AmbientRoutine());
    }

    private void Update()
    {
        if (isDead)
            return;

        if (!autoDetectMovement || rb == null)
            return;

        bool isMoving = rb.linearVelocity.magnitude > moveThreshold;
        HandleFootsteps(isMoving);
    }

    private void SetupSources()
    {
        if (ambientSource != null)
        {
            ambientSource.playOnAwake = false;
            ambientSource.loop = false;
        }

        if (footstepSource != null)
        {
            footstepSource.playOnAwake = false;
            footstepSource.loop = false;
        }

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
        }
    }

    private void HandleFootsteps(bool isMoving)
    {
        if (!useRandomFootsteps || footstepSource == null || footstepClips == null || footstepClips.Length == 0)
            return;

        if (isMoving)
        {
            if (!footstepRoutineRunning)
                footstepRoutine = StartCoroutine(FootstepRoutine());
        }
        else
        {
            if (footstepRoutine != null)
            {
                StopCoroutine(footstepRoutine);
                footstepRoutine = null;
            }

            footstepRoutineRunning = false;
            footstepSource.Stop();
        }
    }

    private IEnumerator AmbientRoutine()
    {
        while (!isDead)
        {
            float delay = Random.Range(ambientMinDelay, ambientMaxDelay);
            yield return new WaitForSeconds(delay);

            if (isDead)
                yield break;

            PlayRandomFromArray(
                ambientSource,
                ambientClips,
                ref lastAmbientIndex,
                ambientPitchRange,
                ambientVolumeRange
            );
        }
    }

    private IEnumerator FootstepRoutine()
    {
        footstepRoutineRunning = true;

        while (!isDead)
        {
            bool isMoving = rb != null && rb.linearVelocity.magnitude > moveThreshold;
            if (!isMoving)
                break;

            PlayRandomFromArray(
                footstepSource,
                footstepClips,
                ref lastFootstepIndex,
                footstepPitchRange,
                footstepVolumeRange
            );

            yield return new WaitForSeconds(footstepInterval);
        }

        footstepRoutineRunning = false;
        footstepRoutine = null;
    }

    private void PlayRandomFromArray(
        AudioSource source,
        AudioClip[] clips,
        ref int lastIndex,
        Vector2 pitchRange,
        Vector2 volumeRange)
    {
        if (source == null || clips == null || clips.Length == 0)
            return;

        AudioClip clip = GetRandomClipNoRepeat(clips, ref lastIndex);
        if (clip == null)
            return;

        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.volume = Random.Range(volumeRange.x, volumeRange.y);
        source.PlayOneShot(clip);
    }

    private AudioClip GetRandomClipNoRepeat(AudioClip[] clips, ref int lastIndex)
    {
        if (clips == null || clips.Length == 0)
            return null;

        if (clips.Length == 1)
        {
            lastIndex = 0;
            return clips[0];
        }

        int newIndex;
        do
        {
            newIndex = Random.Range(0, clips.Length);
        }
        while (newIndex == lastIndex);

        lastIndex = newIndex;
        return clips[newIndex];
    }

    public void PlayHit()
    {
        if (isDead)
            return;

        PlayRandomFromArray(
            sfxSource,
            hitClips,
            ref lastHitIndex,
            sfxPitchRange,
            sfxVolumeRange
        );
    }

    public void PlayDeath()
    {
        if (isDead)
            return;

        isDead = true;

        if (ambientRoutine != null)
        {
            StopCoroutine(ambientRoutine);
            ambientRoutine = null;
        }

        if (footstepRoutine != null)
        {
            StopCoroutine(footstepRoutine);
            footstepRoutine = null;
        }

        footstepRoutineRunning = false;

        if (ambientSource != null)
            ambientSource.Stop();

        if (footstepSource != null)
            footstepSource.Stop();

        PlayRandomFromArray(
            sfxSource,
            deathClips,
            ref lastDeathIndex,
            sfxPitchRange,
            sfxVolumeRange
        );
    }

    public void DieWithSound()
    {
        if (isDead)
            return;

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        PlayDeath();
        DisableEnemyLogic();
        yield return new WaitForSeconds(destroyDelayAfterDeath);
        Destroy(gameObject);
    }

    private void DisableEnemyLogic()
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (var col in colliders)
            col.enabled = false;

        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (var sr in renderers)
            sr.enabled = false;

        MonoBehaviour[] behaviours = GetComponents<MonoBehaviour>();
        foreach (var behaviour in behaviours)
        {
            if (behaviour == this)
                continue;

            if (behaviour is SpawnedEnemy)
                continue;

            behaviour.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
    }

    public void SetMoving(bool moving)
    {
        if (isDead)
            return;

        HandleFootsteps(moving);
    }
}