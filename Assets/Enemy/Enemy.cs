using UnityEngine;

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



    // "protected" = privada, pero accesible desde las clases hijas
    protected Rigidbody2D rb2D;
    protected int currentHealth;
    private float bottomLimit;   


    protected virtual void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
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
            // Avisamos al GameManager para que sume los puntos de este enemigo.
            GameManager.Instance.AddScore(scoreValue);
            Die();
        }
    }

    // Qué pasa al morir.
    protected virtual void Die()
    {
        Destroy(gameObject);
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
}
