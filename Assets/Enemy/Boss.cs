using System.Collections;
using UnityEngine;

// Blueprint hijo de BP_Enemy (Create Child Blueprint Class)
public class Boss : Enemy
{
    [Space]
    [Header("Boss Movement")]
    // Altura donde se para al entrar
    [SerializeField] private float stopY = 3.2f;
    // Distancia a cada lado del centro
    [SerializeField] private float horizontalRange = 6f;

    [Space]
    [Header("Boss Shooting")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float timeBetweenAttacks = 1.5f;
    [SerializeField] private int fanShots = 5;
    [SerializeField] private float fanAngle = 60f;
    [SerializeField] private int circleShots = 12;

    [Space]
    [Header("Phase Two")]
    // componente Paper Sprite
    [SerializeField] private Color phaseTwoColor = new Color(1f, 0.4f, 0.4f);

    private bool hasArrived;
    private bool isPhaseTwo;
    private float arrivalTime;
    private Transform player;

    protected override void Start()
    {
        base.Start();

        // Get Player Pawn
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        GameManager.Instance.ShowBossBar(maxHealth);
        StartCoroutine(AttackRoutine());
    }

    protected override void Move()
    {
        // Set Actor Location
        if (!hasArrived)
        {
            rb2D.MovePosition(rb2D.position + Vector2.down * speed * Time.fixedDeltaTime);

            if (rb2D.position.y <= stopY)
            {
                hasArrived = true;
                arrivalTime = Time.time;
            }
            return;
        }

        // un Timeline en bucle con una curva que va y vuelve
        float x = Mathf.PingPong((Time.time - arrivalTime) * speed + horizontalRange, horizontalRange * 2f) - horizontalRange;
        rb2D.MovePosition(new Vector2(x, stopY));
    }

    private IEnumerator AttackRoutine()
    {
        // No ataca hasta llegar a su sitio
        while (!hasArrived)
        {
            yield return null;
        }

        // Ciclo de ataques: abanico, círculo y, en fase 2, ráfaga al jugador
        while (true)
        {
            ShootFan();
            yield return new WaitForSeconds(GetAttackDelay());

            ShootCircle();
            yield return new WaitForSeconds(GetAttackDelay());

            if (isPhaseTwo)
            {
                for (int i = 0; i < 3; i++)
                {
                    ShootAtPlayer();
                    yield return new WaitForSeconds(0.2f);
                }
                yield return new WaitForSeconds(GetAttackDelay());
            }
        }
    }

    // nodo Select (elige un valor según un booleano)
    private float GetAttackDelay()
    {
        if (isPhaseTwo)
        {
            return timeBetweenAttacks / 2f;
        }
        return timeBetweenAttacks;
    }

    // Abanico hacia abajo, igual que el ShooterEnemy
    private void ShootFan()
    {
        float step = fanAngle / (fanShots - 1);
        AudioManager.Instance.PlayBossShot();

        for (int i = 0; i < fanShots; i++)
        {
            float angle = 180f - fanAngle / 2f + step * i;
            // UE: Make Rotator
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, angle));
        }
    }

    // Reparte los 360 grados entre todos los disparos
    private void ShootCircle()
    {
        float step = 360f / circleShots;
        AudioManager.Instance.PlayBossShot();

        for (int i = 0; i < circleShots; i++)
        {
            Instantiate(shotPrefab, transform.position, Quaternion.Euler(0f, 0f, step * i));
        }
    }

    private void ShootAtPlayer()
    {
        // Si el jugador ha muerto no dispara
        // Is Valid
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            return;
        }

        // Find Look at Rotation
        Vector2 direction = player.position - shotPosition.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        AudioManager.Instance.PlayBossShot();
        Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, angle));
    }

    // Hace lo de Enemy y además actualiza la barra y la fase
    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        GameManager.Instance.UpdateBossBar(currentHealth);

        // Do Once
        if (!isPhaseTwo && currentHealth <= maxHealth / 2)
        {
            isPhaseTwo = true;
            baseColor = phaseTwoColor;
            spriteRenderer.color = baseColor;
        }
    }

    protected override void Die()
    {
        GameManager.Instance.HideBossBar();
        CameraShake.Instance.Shake(0.6f, 0.4f);
        base.Die();
    }

    // sobrescribir la función y dejarla vacía
    protected override void OnPlayerCollision()
    {
    }
}