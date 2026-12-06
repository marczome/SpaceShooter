using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// Controla el estado de la partida: puntuación, HUD y fin de partida.
public class GameManager : MonoBehaviour
{
    // Patrón Singleton: una única instancia accesible desde cualquier script
    // escribiendo GameManager.Instance. "private set" impide que otros la cambien.
    public static GameManager Instance { get; private set; }

    [Header("HUD")]
    // Textos de TextMeshPro de la interfaz.
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI livesText;

    [Space]
    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    // const: valor fijo que nunca cambia. Es la "clave" con la que se guarda el récord.
    private const string HighScoreKey = "HighScore";

    private int score;
    private bool isGameOver;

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
        // SetActive(false) oculta el objeto (y todos sus hijos).
        gameOverPanel.SetActive(false);
        UpdateScoreText();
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
        livesText.text = "VIDAS: " + lives;
    }

    public void GameOver()
    {
        isGameOver = true;

        // PlayerPrefs guarda datos en el ordenador aunque se cierre el juego.
        // GetInt devuelve el valor guardado, o 0 si todavía no existe.
        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        finalScoreText.text = "PUNTOS: " + score;
        highScoreText.text = "RÉCORD: " + highScore;
        gameOverPanel.SetActive(true);

        // timeScale = 0 congela el juego: movimientos, físicas y WaitForSeconds se paran.
        Time.timeScale = 0f;
    }

    // Lo llama el botón "REINTENTAR" desde su evento OnClick.
    public void RestartGame()
    {
        // No recargamos en el mismo frame del clic: dejamos que la UI termine de procesarlo.
        StartCoroutine(RestartNextFrame());
    }

    private IEnumerator RestartNextFrame()
    {
        // yield return null = esperar hasta el siguiente frame.
        // (WaitForSeconds no serviría: con timeScale = 0 el tiempo de juego está parado).
        yield return null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateScoreText()
    {
        // "D6" rellena con ceros a la izquierda hasta 6 cifras: 150 → 000150.
        scoreText.text = "PUNTOS: " + score.ToString("D6");
    }
}