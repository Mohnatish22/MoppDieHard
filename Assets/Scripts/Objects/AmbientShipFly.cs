using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientShipFly : MonoBehaviour
{
    [Header("Movement")]
    private float speed;
    private float destroyX;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flyClip;

    [Header("Audio Settings")]
    [SerializeField] private float volume = 0.2f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    public void Init(float newSpeed, float newDestroyX)
    {
        speed = newSpeed;
        destroyX = newDestroyX;
    }

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        PlayFlySound();
    }

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.unscaledDeltaTime);

        if (transform.position.x > destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void PlayFlySound()
    {
        if (audioSource == null || flyClip == null)
            return;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.clip = flyClip;
        audioSource.Play();
    }
}