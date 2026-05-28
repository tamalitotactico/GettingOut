using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Estado General")]
    public bool isPaused = false;
    public float levelTimer = 0f;
    public int deathCount = 0;

    [Header("Progreso")]
    public int currentLayer = 1;
    public int currentLevel = 1;
    public int totalLevelsInLayer = 5;
    public string nextLayerName = "";
    public LevelPosition[] levels;

    [Header("Animaciones")]
    public Animator levelSwitchAnimator;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        if (!isPaused)
            levelTimer += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
            UIManager.Instance.PauseUI(!isPaused);

        // DEBUG: Reiniciar nivel
        if (Input.GetKeyDown(KeyCode.R))
            ReloadLevel();
    }

    public void RegisterDeath()
    {
        deathCount++;
        UIManager.Instance.UpdateDeathCount(deathCount);
        // ReloadLevel();
    }

    // Completar nivel y avanzar al siguiente
    public void CompleteLevel()
    {

        // OLD VERSION
        /*
        PlayerController.Instance.GoToPosition(
            levels[currentLevel - 1].NextLevelPosition,
            1f,
            true
        );
        currentLevel++;

        if (currentLevel > totalLevelsInLayer)
        {
            CompleteLayer();
        }

        levelSwitchAnimator.SetTrigger("Switch");

        */
    }

    public void SwitchLevel()
    {
        levels[currentLevel - 2].gameObject.SetActive(false);
        levels[currentLevel - 1].gameObject.SetActive(true);
    }

    public void CompleteLayer()
    {
        currentLayer++;
        currentLevel = 1;
        string sceneName = $"{nextLayerName}";
        SceneManager.LoadScene(sceneName);
    }

    public void ReloadLevel()
    {
        // OLD VERSION
        // PlayerController.Instance.GoToPosition(levels[currentLevel - 1].StartPosition, 1f, true);
    }
}
