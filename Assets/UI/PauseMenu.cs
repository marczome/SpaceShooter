using UnityEngine;
using UnityEngine.InputSystem;

// Menú de pausa (Esc / P)
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputActionReference pause;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;

    private bool isPaused;

    private void Start()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        pause.action.Enable();
        pause.action.performed += OnPause;
    }

    private void OnDisable()
    {
        pause.action.performed -= OnPause;
        pause.action.Disable();
    }

    // La misma tecla pausa y reanuda
    private void OnPause(InputAction.CallbackContext ctx)
    {
        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    // UE: Set Game Paused + mostrar el widget de pausa
    public void Pause()
    {
        // Con la partida terminada no se puede pausar
        if (GameManager.Instance.IsGameOver)
        {
            return;
        }

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioManager.Instance.PauseMusic();
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioManager.Instance.ResumeMusic();
    }

    public void GoToMenu()
    {
        GameManager.Instance.GoToMenu();
    }
}