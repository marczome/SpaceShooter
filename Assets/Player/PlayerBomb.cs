using UnityEngine;
using UnityEngine.InputSystem;

// Bomba: borra las balas enemigas y daña a todos los enemigos
public class PlayerBomb : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference bomb;

    [Space]
    [Header("Bomb")]
    [SerializeField] private int startBombs = 2;
    [SerializeField] private int maxBombs = 3;
    [SerializeField] private int bombDamage = 5;

    private int currentBombs;

    private void Start()
    {
        currentBombs = startBombs;
        GameManager.Instance.UpdateBombs(currentBombs);
    }

    // performed: solo una vez por pulsación
    // UE: evento de la Input Action (Enhanced Input) en Triggered
    private void OnEnable()
    {
        bomb.action.Enable();
        bomb.action.performed += OnBomb;
    }

    private void OnDisable()
    {
        bomb.action.performed -= OnBomb;
        bomb.action.Disable();
    }

    private void OnBomb(InputAction.CallbackContext ctx)
    {
        UseBomb();
    }

    public void AddBomb()
    {
        currentBombs = Mathf.Min(currentBombs + 1, maxBombs);
        GameManager.Instance.UpdateBombs(currentBombs);
    }

    private void UseBomb()
    {
        // Sin bombas o con el juego parado, no hace nada
        if (currentBombs <= 0 || Time.timeScale == 0f)
        {
            return;
        }

        currentBombs--;
        GameManager.Instance.UpdateBombs(currentBombs);

        // Borra todas las balas enemigas
        // UE: Get All Actors with Tag + For Each Loop
        GameObject[] enemyShots = GameObject.FindGameObjectsWithTag("EnemyShot");
        foreach (GameObject enemyShot in enemyShots)
        {
            Destroy(enemyShot);
        }

        // Daña a todos los enemigos
        // UE: Get All Actors of Class
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            enemy.TakeDamage(bombDamage);
        }

        ScreenFlash.Instance.Flash();
        CameraShake.Instance.Shake(0.4f, 0.3f);
        AudioManager.Instance.PlayBomb();
    }
}