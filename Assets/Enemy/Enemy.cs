using UnityEngine;

// Clase base de todos los enemigos. Los tipos especiales heredarán de ella.
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{

    [Header("Stats")]
    // Velocidad de descenso en unidades por segundo.
    [SerializeField] protected float speed = 3f;
    // Impactos que aguanta antes de morir.
    [SerializeField] protected int maxHealth = 1;
    // Puntos que da al jugador al ser destruido (los usaremos con el marcador).
    [SerializeField] protected int scoreValue = 100;


    // "protected" = privada, pero accesible desde las clases hijas
    protected Rigidbody2D rb2D;
    protected int currentHealth;
    private float bottomLimit;   // Altura por debajo de la cual el enemigo ya no se ve.


    protected virtual void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    protected virtual void Start()
    {
        // Calculamos el borde inferior de la cámara
        Camera mainCamera = Camera.main;
        bottomLimit = mainCamera.transform.position.y - mainCamera.orthographicSize - 1f;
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

    // Movimiento por defecto (basico para este enemigo)
    protected virtual void Move()
    {
        Vector2 targetPosition = rb2D.position + Vector2.down * speed * Time.fixedDeltaTime;
        rb2D.MovePosition(targetPosition);
    }

    // Método público: otros objetos (disparos, bomba...) pueden hacerle daño.
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            // Avisamos al GameManager para que sume los puntos de este enemigo.
            GameManager.Instance.AddScore(scoreValue);
            Die();
        }
    }

    // Qué pasa al morir. Más adelante añadiremos explosión, sonido y puntos.
    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    // Cada objeto gestiona lo suyo: el enemigo decide qué le pasa al ser tocado.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Le alcanza un disparo del jugador: recibe 1 de daño.
        if (other.CompareTag("PlayerShot"))
        {
            TakeDamage(1);
        }
        // Choca contra el jugador: el enemigo se destruye
        else if (other.CompareTag("Player"))
        {
            Die();
        }
    }
}
