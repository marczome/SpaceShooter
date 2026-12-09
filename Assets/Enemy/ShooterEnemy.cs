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
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private int shotsPerBurst = 3;
    [SerializeField] private float spreadAngle = 30f;

    protected override void Start()
    {
        base.Start();
        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        yield return new WaitForSeconds(fireRate);

        while (true)
        {
            ShootBurst();
            yield return new WaitForSeconds(fireRate);
        }
    }

    private void ShootBurst()
    {
        AudioManager.Instance.PlayEnemyShot();
        float step = shotsPerBurst > 1 ? spreadAngle / (shotsPerBurst - 1) : 0f;
        float startAngle = shotsPerBurst > 1 ? -spreadAngle / 2f : 0f;

        for (int i = 0; i < shotsPerBurst; i++)
        {
            float angle = startAngle + step * i;
            Quaternion rotation = Quaternion.Euler(0f, 0f, 180f + angle);
            Instantiate(shotPrefab, shotPosition.position, rotation);
        }
    }
}