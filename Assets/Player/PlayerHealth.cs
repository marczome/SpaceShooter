using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxLives = 3;
    // Segundos que el jugador no puede recibir daño tras ser golpeado.
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Space]
    [Header("Shield")]
    // Burbuja visible mientras el escudo está activo
    [SerializeField] private GameObject shieldVisual;

    [Space]
    [Header("References")]
    [SerializeField] private SpriteRenderer visuals;
    [SerializeField] private GameObject explosionPrefab;

    private int currentLives;
    private bool isInvulnerable;
    private bool hasShield;
    // UE: como el Timer Handle (Clear and Invalidate Timer by Handle)
    private Coroutine shieldRoutine;
    private PlayerController playerController;
    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        shieldVisual.SetActive(false);
    }

    private void Start()
    {
        currentLives = maxLives;
        GameManager.Instance.UpdateLives(currentLives);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // || significa "o": recibe daño si choca con un enemigo O con un disparo enemigo.
        if (other.CompareTag("Enemy") || other.CompareTag("EnemyShot"))
        {
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        if (isInvulnerable)
        {
            return;
        }

        // El escudo absorbe el golpe
        if (hasShield)
        {
            BreakShield();
            StartCoroutine(InvulnerabilityRoutine());
            return;
        }

        currentLives--;
        GameManager.Instance.UpdateLives(currentLives);
        AudioManager.Instance.PlayPlayerHit();
        CameraShake.Instance.Shake(0.2f, 0.15f);
        playerController.DowngradeWeapon();

        if (currentLives <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(InvulnerabilityRoutine());
    }

    public void Heal(int amount)
    {
        currentLives = Mathf.Min(currentLives + amount, maxLives);
        GameManager.Instance.UpdateLives(currentLives);
    }

    public void ActivateShield(float duration)
    {
        // Si ya había un escudo, reinicio su tiempo
        if (shieldRoutine != null)
        {
            StopCoroutine(shieldRoutine);
        }
        shieldRoutine = StartCoroutine(ShieldRoutine(duration));
    }

    private IEnumerator ShieldRoutine(float duration)
    {
        hasShield = true;
        shieldVisual.SetActive(true);
        yield return new WaitForSeconds(duration);
        BreakShield();
    }

    private void BreakShield()
    {
        hasShield = false;
        shieldVisual.SetActive(false);
    }

    // Corrutina: hace parpadear la nave durante invulnerabilityTime segundos.
    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        while (elapsed < invulnerabilityTime)
        {
            // Alterna entre visible e invisible (! invierte el valor true/false).
            visuals.enabled = !visuals.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // Nos aseguramos de que al terminar quede visible.
        visuals.enabled = true;
        isInvulnerable = false;
    }

    private void Die()
    {
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        AudioManager.Instance.PlayExplosion();
        GameManager.Instance.GameOver();
        gameObject.SetActive(false);
    }
}