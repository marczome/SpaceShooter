using UnityEngine;
using System.Collections;

// ": Enemy" = hereda de Enemy. Ya sabe moverse, recibir daño, morir y dar puntos;
// aquí solo añadimos lo nuevo: disparar.
public class ShooterEnemy : Enemy
{
    [Space]
    [Header("Shooting")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    // Segundos entre ráfagas.
    [SerializeField] private float fireRate = 1.5f;
    // Disparos por ráfaga (1 = disparo simple).
    [SerializeField] private int shotsPerBurst = 3;
    // Apertura total del abanico, en grados.
    [SerializeField] private float spreadAngle = 30f;

    // override: sustituimos el Start de Enemy por este...
    protected override void Start()
    {
        // ...pero con base.Start() ejecutamos también el original (el cálculo del borde inferior).
        base.Start();
        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        // Esperamos antes del primer disparo para que no dispare desde fuera de la pantalla.
        yield return new WaitForSeconds(fireRate);

        while (true)
        {
            ShootBurst();
            yield return new WaitForSeconds(fireRate);
        }
        // Al destruirse el enemigo, Unity detiene sus corrutinas automáticamente.
    }

    private void ShootBurst()
    {
        // Operador ternario: condición ? valor_si_true : valor_si_false.
        // Con un solo disparo no hay abanico (y así evitamos dividir entre 0).
        float step = shotsPerBurst > 1 ? spreadAngle / (shotsPerBurst - 1) : 0f;
        float startAngle = shotsPerBurst > 1 ? -spreadAngle / 2f : 0f;

        // Bucle for: un disparo por vuelta, cada uno con su ángulo (como en el vídeo 02.05).
        for (int i = 0; i < shotsPerBurst; i++)
        {
            float angle = startAngle + step * i;
            // Quaternion.Euler crea una rotación a partir de grados. 180º = mirando hacia abajo.
            Quaternion rotation = Quaternion.Euler(0f, 0f, 180f + angle);
            Instantiate(shotPrefab, shotPosition.position, rotation);
        }
    }
}