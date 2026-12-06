using UnityEngine;

// Hereda de Enemy y solo cambia la forma de moverse.
public class ZigZagEnemy : Enemy
{
    [Space]
    [Header("ZigZag")]
    // Distancia máxima a cada lado del punto de aparición.
    [SerializeField] private float amplitude = 2f;
    // Rapidez del vaivén.
    [SerializeField] private float frequency = 2f;

    private float startX;
    private float spawnTime;

    protected override void Start()
    {
        base.Start();
        startX = rb2D.position.x;
        // Guardamos cuándo apareció, para que cada enemigo haga su propio zigzag.
        spawnTime = Time.time;
    }

    // Sustituye al Move de Enemy (que bajaba en línea recta).
    protected override void Move()
    {
        // Mathf.Sin oscila suavemente entre -1 y 1 con el tiempo: lado izquierdo ↔ lado derecho.
        float offsetX = Mathf.Sin((Time.time - spawnTime) * frequency) * amplitude;
        float newX = startX + offsetX;
        float newY = rb2D.position.y - speed * Time.fixedDeltaTime;

        rb2D.MovePosition(new Vector2(newX, newY));
    }
}