using UnityEngine;

// Hereda de Enemy y solo cambia la forma de moverse.
public class ZigZagEnemy : Enemy
{
    [Space]
    [Header("ZigZag")]
    [SerializeField] private float amplitude = 2f;
    [SerializeField] private float frequency = 2f;
    // Margen con el borde de la pantalla
    [SerializeField] private float screenPadding = 0.5f;

    private float startX;
    private float spawnTime;

    protected override void Start()
    {
        base.Start();
        Camera mainCamera = Camera.main;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        float maxX = halfWidth - amplitude - screenPadding;
        // UE: Clamp (float)
        startX = Mathf.Clamp(rb2D.position.x, -maxX, maxX);

        spawnTime = Time.time;
    }

    // Sustituye al Move de Enemy (que bajaba en línea recta).
    protected override void Move()
    {
        float offsetX = Mathf.Sin((Time.time - spawnTime) * frequency) * amplitude;
        float newX = startX + offsetX;
        float newY = rb2D.position.y - speed * Time.fixedDeltaTime;

        rb2D.MovePosition(new Vector2(newX, newY));
    }
}