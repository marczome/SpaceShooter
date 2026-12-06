using System.Collections;
using UnityEngine;

// Gestiona las vidas del jugador, la invulnerabilidad tras recibir daño y su muerte.
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxLives = 3;
    // Segundos que el jugador no puede recibir daño tras ser golpeado.
    [SerializeField] private float invulnerabilityTime = 1.5f;
    // Cada cuánto parpadea la nave mientras es invulnerable.
    [SerializeField] private float blinkInterval = 0.1f;

    [Space]
    [Header("References")]
    // Sprite de la nave (el hijo Visuals), para hacerlo parpadear.
    [SerializeField] private SpriteRenderer visuals;

    private int currentLives;
    private bool isInvulnerable;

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
        // Mientras es invulnerable, los golpes no cuentan.
        if (isInvulnerable)
        {
            return;
        }

        currentLives--;
        GameManager.Instance.UpdateLives(currentLives);

        if (currentLives <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(InvulnerabilityRoutine());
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
        GameManager.Instance.GameOver();
        // Desactivamos la nave: deja de verse, de moverse y de disparar.
        gameObject.SetActive(false);
    }
}