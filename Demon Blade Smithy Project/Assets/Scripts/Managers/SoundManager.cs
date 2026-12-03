using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public enum BGMType
    {
        None,
        Title,
        Story,
        Combat,
        Boss,
        Ending
    }

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM Clips")]
    public AudioClip titleBGM;
    public AudioClip storyBGM;
    public AudioClip combatBGM;
    public AudioClip bossBGM;
    public AudioClip endingBGM;

    [Header("SFX Clips")]
    public AudioClip swordSlashSFX;
    public AudioClip forgeHammerSFX;
    public AudioClip uiClickSFX;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float bgmVolume = 0.45f;
    [Range(0f, 1f)] public float sfxVolume = 0.80f;

    private const string PrefKeyBGM = "Yodo_BGMVolume";
    private const string PrefKeySFX = "Yodo_SFXVolume";

    public BGMType CurrentBGM { get; private set; } = BGMType.None;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        bgmVolume = PlayerPrefs.GetFloat(PrefKeyBGM, bgmVolume);
        sfxVolume = PlayerPrefs.GetFloat(PrefKeySFX, sfxVolume);

        EnsureAudioSources();
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
        PlayerPrefs.SetFloat(PrefKeyBGM, bgmVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
        PlayerPrefs.SetFloat(PrefKeySFX, sfxVolume);
        PlayerPrefs.Save();
    }

    private void Start()
    {
        if (CurrentBGM == BGMType.None)
        {
            PlayBGM(BGMType.Title);
        }
    }

    public void EnsureAudioSources()
    {
        if (bgmSource == null)
        {
            Transform bgmChild = transform.Find("BGMSource");
            if (bgmChild == null)
            {
                GameObject bgmObj = new GameObject("BGMSource");
                bgmObj.transform.SetParent(transform, false);
                bgmSource = bgmObj.AddComponent<AudioSource>();
            }
            else
            {
                bgmSource = bgmChild.GetComponent<AudioSource>();
                if (bgmSource == null) bgmSource = bgmChild.gameObject.AddComponent<AudioSource>();
            }
        }

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = bgmVolume;

        if (sfxSource == null)
        {
            Transform sfxChild = transform.Find("SFXSource");
            if (sfxChild == null)
            {
                GameObject sfxObj = new GameObject("SFXSource");
                sfxObj.transform.SetParent(transform, false);
                sfxSource = sfxObj.AddComponent<AudioSource>();
            }
            else
            {
                sfxSource = sfxChild.GetComponent<AudioSource>();
                if (sfxSource == null) sfxSource = sfxChild.gameObject.AddComponent<AudioSource>();
            }
        }

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }

    public void PlayBGM(BGMType type)
    {
        EnsureAudioSources();

        AudioClip targetClip = null;
        switch (type)
        {
            case BGMType.Title:
                targetClip = titleBGM;
                break;
            case BGMType.Story:
                targetClip = storyBGM;
                break;
            case BGMType.Combat:
                targetClip = combatBGM;
                break;
            case BGMType.Boss:
                targetClip = bossBGM;
                break;
            case BGMType.Ending:
                targetClip = endingBGM;
                break;
        }

        CurrentBGM = type;

        if (targetClip == null)
        {
            bgmSource.Stop();
            return;
        }

        if (bgmSource.clip == targetClip && bgmSource.isPlaying)
        {
            return;
        }

        bgmSource.clip = targetClip;
        bgmSource.volume = bgmVolume;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlaySwordSlash()
    {
        PlaySFX(swordSlashSFX, 0.9f, Random.Range(0.94f, 1.08f));
    }

    public void PlayForgeHammer()
    {
        PlaySFX(forgeHammerSFX, 1.0f, Random.Range(0.95f, 1.05f));
    }

    public void PlayUIClick()
    {
        PlaySFX(uiClickSFX, 0.75f, 1.0f);
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        EnsureAudioSources();
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }
}
