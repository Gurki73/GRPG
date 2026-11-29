using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private float baseMusicVolume = 1f;
    private float baseSfxVolume = 1f;
    private float baseAmbientVolume = 1f;

    private bool isPaused = false;

    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource ambientSource;

    [Header("Volumes")]
    [SerializeField][Range(0f, 1f)] private float musicVolume = 1f;
    [SerializeField][Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField][Range(0f, 1f)] private float ambientVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        EnsureAudioSources();
        baseMusicVolume = musicVolume;
        baseSfxVolume = sfxVolume;
        baseAmbientVolume = ambientVolume;

        ApplyVolumes();
    }

    private void OnValidate()
    {
        ApplyVolumes();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null)
        {
            return;
        }

        EnsureAudioSources();

        float originalPitch = sfxSource.pitch;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume) * sfxVolume);
        sfxSource.pitch = originalPitch;
    }

    public void PlayAmbientSFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
        {
            return;
        }

        EnsureAudioSources();
        ambientSource.PlayOneShot(clip, Mathf.Clamp01(volume) * ambientVolume);
    }

    public void PlayMusic(AudioClip clip, float volume = 1f, bool loop = true)
    {
        if (clip == null)
        {
            return;
        }

        EnsureAudioSources();

        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = Mathf.Clamp01(volume) * musicVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    private void EnsureAudioSources()
    {
        if (musicSource == null)
        {
            musicSource = CreateChildSource("Music Source", true, false);
        }

        if (sfxSource == null)
        {
            sfxSource = CreateChildSource("SFX Source", false, false);
        }

        if (ambientSource == null)
        {
            ambientSource = CreateChildSource("Ambient Source", false, false);
        }
    }

    private AudioSource CreateChildSource(string sourceName, bool loop, bool playOnAwake)
    {
        Transform existingChild = transform.Find(sourceName);
        GameObject sourceObject = existingChild != null ? existingChild.gameObject : new GameObject(sourceName);

        if (sourceObject.transform.parent != transform)
        {
            sourceObject.transform.SetParent(transform);
            sourceObject.transform.localPosition = Vector3.zero;
        }

        AudioSource source = sourceObject.GetComponent<AudioSource>();
        if (source == null)
        {
            source = sourceObject.AddComponent<AudioSource>();
        }

        source.loop = loop;
        source.playOnAwake = playOnAwake;
        return source;
    }

    private void ApplyVolumes()
    {
        if (musicSource != null)
        {
            musicSource.volume = baseMusicVolume * musicVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = baseSfxVolume * sfxVolume;
        }

        if (ambientSource != null)
        {
            ambientSource.volume = baseAmbientVolume * ambientVolume;
        }
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if (musicSource == null || ambientSource == null) return;

        if (paused)
        {
            // soften audio instead of killing it (RPG feel)
            musicSource.volume = (baseMusicVolume * musicVolume) * 0.25f;
            ambientSource.volume = (baseAmbientVolume * ambientVolume) * 0.2f;
        }
        else
        {
            // restore normal volumes
            ApplyVolumes();
        }
    }
}
