using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer y Fuentes")]
    public AudioMixer mainMixer;
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Música")]
    public AudioClip bossTheme;

    [Header("Nombres de Parámetros Expuestos")]
    public string musicVolumeParam = "MusicVolume";
    public string sfxVolumeParam = "SFXVolume";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (bossTheme != null)
        {
            PlayMusic(bossTheme);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    // PlayOneShot permite que varios SFX suenen al mismo tiempo sin cortarse entre sí
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (sfxSource == null || clip == null) return;

        sfxSource.PlayOneShot(clip, volume);
    }

    public AudioSource PlayStoppableSFX(AudioClip clip, float volume = 1f)
    {
        if (sfxSource == null || clip == null) return null;

        GameObject tempObj = new GameObject("TempSFX_" + clip.name);
        AudioSource tempSource = tempObj.AddComponent<AudioSource>();
        tempSource.outputAudioMixerGroup = sfxSource.outputAudioMixerGroup;
        tempSource.spatialBlend = 0f;
        tempSource.clip = clip;
        tempSource.volume = volume;
        tempSource.Play();

        Destroy(tempObj, clip.length + 0.1f);
        return tempSource;
    }

    // Por si después conectas sliders de volumen (recibe valores de 0.0001 a 1)
    public void SetMusicVolume(float sliderValue)
    {
        if (mainMixer != null)
            mainMixer.SetFloat(musicVolumeParam, Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f);
    }

    public void SetSFXVolume(float sliderValue)
    {
        if (mainMixer != null)
            mainMixer.SetFloat(sfxVolumeParam, Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f);
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
}