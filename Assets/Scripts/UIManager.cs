using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    [Header("HUD")]
    public GameObject hud;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI deathCountText;
    public TextMeshProUGUI levelProgressText;

    [Header("Screens")]
    public GameObject pauseScreen;

    [Header("Audio")]
    public AudioMixer audioMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Inicializar sliders con valores actuales del AudioMixer
        float musicVol,
            sfxVol;
        audioMixer.GetFloat("MusicVolume", out musicVol);
        audioMixer.GetFloat("SFXVolume", out sfxVol);

        musicSlider.value = Mathf.Pow(10, musicVol / 20f);
        sfxSlider.value = Mathf.Pow(10, sfxVol / 20f);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        musicSlider.minValue = 0.0001f;
        musicSlider.maxValue = 1f;

        sfxSlider.minValue = 0.0001f;
        sfxSlider.maxValue = 1f;
    }

    void Update()
    {
        UpdateTimer(GameManager.Instance.levelTimer);
    }

    public void UpdateTimer(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void UpdateDeathCount(int count)
    {
        deathCountText.text = $"{count}";
    }

    public void SetLayerProgress(int layer, int level, int totalLevels)
    {
        levelProgressText.text = $"Capa {layer} - Nivel {level}/{totalLevels}";
    }

    public void PauseUI(bool state)
    {
        pauseScreen.SetActive(state);

        if (state)
        {
            Time.timeScale = 0f;
            GameManager.Instance.isPaused = true;
            AudioManager.Instance.SetPausedFilter(true);
        }
        else
        {
            Time.timeScale = 1f;
            GameManager.Instance.isPaused = false;
            AudioManager.Instance.SetPausedFilter(false);
        }
    }

    public void HideUI(){
        hud.SetActive(false);
    }

    public void ShowUI(){
        hud.SetActive(true);
    }

    // SOUNDS
    public void SetMusicVolume(float value)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
    }

    public void SetSFXVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20f);
    }
}
