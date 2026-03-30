using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GameMusic : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] menuClips;
    [SerializeField] private AudioClip[] gameplayClips;
    [SerializeField] private AudioClip[] gameOverClips;

    private AudioClip currentClip;
    private int lastMenuIndex = -1;
    private int lastGameplayIndex = -1;
    private int lastGameOverIndex = -1;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = true;

        GameSessionState.OnMenuEntered -= PlayMenuMusic;
        GameSessionState.OnSessionStarted -= PlayGameplayMusic;
        GameSessionState.OnGameOverEntered -= PlayGameOverMusic;

        GameSessionState.OnMenuEntered += PlayMenuMusic;
        GameSessionState.OnSessionStarted += PlayGameplayMusic;
        GameSessionState.OnGameOverEntered += PlayGameOverMusic;
    }

    private void Start()
    {
        if (GameSessionState.IsGameOver)
            PlayGameOverMusic();
        else if (GameSessionState.IsSessionActive)
            PlayGameplayMusic();
        else
            PlayMenuMusic();
    }

    private void OnDestroy()
    {
        GameSessionState.OnMenuEntered -= PlayMenuMusic;
        GameSessionState.OnSessionStarted -= PlayGameplayMusic;
        GameSessionState.OnGameOverEntered -= PlayGameOverMusic;
    }

    private void PlayMenuMusic()
    {
        AudioClip clip = GetRandomClip(menuClips, ref lastMenuIndex);
        PlayClip(clip, true);
    }

    private void PlayGameplayMusic()
    {
        AudioClip clip = GetRandomClip(gameplayClips, ref lastGameplayIndex);
        PlayClip(clip, true);
    }

    private void PlayGameOverMusic()
    {
        AudioClip clip = GetRandomClip(gameOverClips, ref lastGameOverIndex);
        PlayClip(clip, false);
    }

    private void PlayClip(AudioClip clip, bool loop)
    {
        if (audioSource == null || clip == null)
            return;

        if (currentClip == clip && audioSource.isPlaying && audioSource.loop == loop)
            return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = loop;
        audioSource.Play();

        currentClip = clip;
    }

    private AudioClip GetRandomClip(AudioClip[] clips, ref int lastIndex)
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
}