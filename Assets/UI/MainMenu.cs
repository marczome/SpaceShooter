using TMPro;
using UnityEngine;

// Menú principal
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private GameObject quitButton;
    [SerializeField] private string gameSceneName = "Game";

    private void Start()
    {
        optionsPanel.SetActive(false);
        highScoreText.text = "RÉCORD: " + PlayerPrefs.GetInt(GameManager.HighScoreKey, 0);

        // En la web no se puede cerrar el juego: ocultamos SALIR
#if UNITY_WEBGL
        quitButton.SetActive(false);
#endif
    }

    public void PlayGame()
    {
        SceneFader.Instance.FadeToScene(gameSceneName);
    }

    // UE: Quit Game
    public void QuitGame()
    {
        Application.Quit();
    }
}