using UnityEngine;
using System.Collections;

// Clase base de todos los enemigos. Los tipos especiales heredarán de ella.
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField] protected float speed = 3f;
    [SerializeField] protected int maxHealth = 1;
    [SerializeField] protected int scoreValue = 100;
    // Contador de enemigos vivos, compartido por todos
    public static int ActiveCount { get; private set; }

    [Space]
    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;
    // Color del destello al recibir daño
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashTime = 0.08f;

    [Space]
    [Header("Drops")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    // UE: Slider Range en los detalles de la variable
    [SerializeField, Range(0f, 1f)] private float dropChance = 0.1f;


    // "protected" = privada, pero accesible desde las clases hijas
    protected Rigidbody2D rb2D;
    protected int currentHealth;
    private float bottomLimit;
    protected SpriteRenderer spriteRenderer;
    protected Color baseColor;

    protected virtual void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        // UE: Get Component by Class
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        baseColor = spriteRenderer.color;

    }

    protected virtual void Start()
    {
        // Calculo el borde inferior de la cámara
        Camera mainCamera = Camera.main;
        bottomLimit = mainCamera.transform.position.y - mainCamera.orthographicSize - 1f;
    }

    private void OnEnable()
    {
        ActiveCount++;
    }

    private void OnDisable()
    {
        ActiveCount--;
    }

    protected virtual void FixedUpdate()
    {
        Move();

        // Si ha salido por abajo, se destruye para no acumular objetos.
        if (rb2D.position.y < bottomLimit)
        {
            Destroy(gameObject);
        }
    }

    // Movimiento por defecto 
    protected virtual void Move()
    {
        Vector2 targetPosition = rb2D.position + Vector2.down * speed * Time.fixedDeltaTime;
        rb2D.MovePosition(targetPosition);
    }

    // Método público: otros objetos (disparos, bomba...) pueden hacerle daño.
    // virtual para que el jefe pueda ampliarlo
    public virtual void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            GameManager.Instance.AddScore(scoreValue);
            TryDropPowerUp();
            Die();
        }
        // Si sigue vivo, destello
        else
        {
            StartCoroutine(Flash());
        }
    }

    // Qué pasa al morir.
    protected virtual void Die()
    {
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        AudioManager.Instance.PlayExplosion();
        Destroy(gameObject);
    }

    private IEnumerator Flash()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashTime);
        spriteRenderer.color = baseColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Le alcanza un disparo del jugador: recibe 1 de daño.
        if (other.CompareTag("PlayerShot"))
        {
            TakeDamage(1);
        }
        // Choca contra el jugador
        else if (other.CompareTag("Player"))
        {
            OnPlayerCollision();
        }
    }

    // Al chocar con el jugador muere. El jefe lo cambia
    protected virtual void OnPlayerCollision()
    {
        Die();
    }
    private void TryDropPowerUp()
    {
        if (powerUpPrefabs.Length == 0)
        {
            return;
        }

        // UE: Random Bool with Weight
        if (Random.value <= dropChance)
        {
            GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
            Instantiate(prefab, transform.position, Quaternion.identity);
        }
    }
}
