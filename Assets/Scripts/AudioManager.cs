using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer y Canales")]
    public AudioMixer mixer;
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Mixer Parameters")]
    [Range(0.0001f, 1f)]
    public float musicVolume = 1f;

    [Range(0.0001f, 1f)]
    public float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ApplyVolumes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource.clip == clip)
            return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20;
        mixer.SetFloat("MusicVolume", dB);
    }

    public void SetSFXVolume(float volume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20;
        mixer.SetFloat("SFXVolume", dB);
    }

    private void ApplyVolumes()
    {
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
    }

    // Efecto "bajo el agua" para pausa
    public void SetLowPass(bool enable, float duration = 0f)
    {
        float targetValue = enable ? 500f : 22000f; // Lowpass cutoff freq
        StopAllCoroutines();
        StartCoroutine(InterpolateLowPass(targetValue, duration));
    }

    private System.Collections.IEnumerator InterpolateLowPass(float target, float duration)
    {
        mixer.GetFloat("LowPassCutoff", out float current);
        float time = 0f;
        while (time < duration)
        {
            float value = Mathf.Lerp(current, target, time / duration);
            mixer.SetFloat("LowPassCutoff", value);
            time += Time.unscaledDeltaTime;
            yield return null;
        }
        mixer.SetFloat("LowPassCutoff", target);
    }

    public void SetPausedFilter(bool enable)
    {
        if (enable)
        {
            SetLowPass(true);
        }
        else
        {
            SetLowPass(false);
        }
    }
}
