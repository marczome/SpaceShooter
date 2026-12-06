using UnityEngine;

// El disparo necesita un Rigidbody2D para moverse por velocidad y detectar triggers.
[RequireComponent(typeof(Rigidbody2D))]
public class Shot : MonoBehaviour
{

    [Header("Shot")]
    // Velocidad del disparo
    [SerializeField] private float speed = 15f;
    // Segundos que vive el disparo antes de destruirse solo
    [SerializeField] private float lifetime = 2f;
    // Etiqueta de lo que este disparo puede golpear: "Enemy" para el jugador, "Player" para los enemigos.
    [SerializeField] private string targetTag = "Enemy";



    private Rigidbody2D rb2D;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    // Start: se ejecuta una vez, justo antes del primer frame del objeto.
    private void Start()
    {
        // Le damos velocidad hacia "su arriba" (transform.up). Si rotamos el disparo,
        // saldrá en otra dirección: útil para disparos en abanico más adelante.
        rb2D.linearVelocity = transform.up * speed;

        // Programamos su destrucción pasados 'lifetime' segundos.
        Destroy(gameObject, lifetime);
    }

    // Se llama cuando el trigger del disparo toca otro collider y tenga el tag "enemy"S

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            Destroy(gameObject);
        }
    }
}

