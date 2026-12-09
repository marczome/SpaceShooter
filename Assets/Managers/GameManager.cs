using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

// Controla el estado de la partida: puntuación, HUD y fin de partida.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    // public: el menú también la usa para leer el récord
    public const string HighScoreKey = "HighScore";

    [Header("HUD")]
    // Textos de TextMeshPro de la interfaz.
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject[] lifeIcons;
    [SerializeField] private GameObject[] bombIcons;

    [Space]
    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private float endDelay = 1.5f;

    [Space]
    [Header("Boss")]
    // Slider usado como barra de vida
    [SerializeField] private Slider bossHealthBar;

    [Space]
    [Header("Victory")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryScoreText;
    [SerializeField] private TextMeshProUGUI victoryHighScoreText;

    private int score;
    private bool isGameOver;
    // UE: como una función Pure que devuelve un booleano
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        // Si ya hubiera otro GameManager, este sobra y se destruye.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Al reiniciar la escena, el tiempo debe volver a correr con normalidad.
        Time.timeScale = 1f;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);
        UpdateScoreText();
        bossHealthBar.gameObject.SetActive(false);
        victoryPanel.SetActive(false);
    }

    // Lo llaman los enemigos al ser destruidos por el jugador.
    public void AddScore(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        score += amount;
        UpdateScoreText();
    }

    // Lo llama el jugador cada vez que cambian sus vidas.
    public void UpdateLives(int lives)
    {
        ShowIcons(lifeIcons, lives);
    }

    public void UpdateBombs(int bombs)
    {
        ShowIcons(bombIcons, bombs);
    }

    private void ShowIcons(GameObject[] icons, int amount)
    {
        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].SetActive(i < amount);
        }
    }



    public void ShowBossBar(int maxHealth)
    {
        bossHealthBar.maxValue = maxHealth;
        bossHealthBar.value = maxHealth;
        bossHealthBar.gameObject.SetActive(true);
    }

    public void UpdateBossBar(int currentHealth)
    {
        bossHealthBar.value = currentHealth;
    }

    public void HideBossBar()
    {
        bossHealthBar.gameObject.SetActive(false);
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }
        isGameOver = true;
        StartCoroutine(GameOverRoutine());
    }

    // Espera para que se vea la explosión antes del panel
    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(endDelay);

        AudioManager.Instance.PlayGameOver();
        int highScore = SaveHighScore();
        finalScoreText.text = "PUNTOS: " + score;
        highScoreText.text = "RÉCORD: " + highScore;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Victory()
    {
        if (isGameOver)
        {
            return;
        }
        isGameOver = true;
        StartCoroutine(VictoryRoutine());
    }

    private IEnumerator VictoryRoutine()
    {
        yield return new WaitForSeconds(endDelay);

        AudioManager.Instance.PlayVictory();
        int highScore = SaveHighScore();
        victoryScoreText.text = "PUNTOS: " + score;
        victoryHighScoreText.text = "RÉCORD: " + highScore;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Save Game to Slot / Load Game from Slot
    private int SaveHighScore()
    {
        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
        return highScore;
    }

    public void RestartGame()
    {
        SceneFader.Instance.FadeToScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        SceneFader.Instance.FadeToScene("MainMenu");
    }

    private void UpdateScoreText()
    {
        // "D6" rellena con ceros a la izquierda hasta 6 cifras: 150 → 000150.
        scoreText.text = "PUNTOS: " + score.ToString("D6");
    }
}