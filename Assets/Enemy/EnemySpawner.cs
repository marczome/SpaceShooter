using System.Collections;
using UnityEngine;

// Genera enemigos aleatorios dentro de un recuadro, cada cierto tiempo, usando una corrutina.
public class EnemySpawner : MonoBehaviour
{

    [Header("Enemies")]
    // Lista de prefabs de enemigos: se elige uno al azar en cada aparición.
    [SerializeField] private GameObject[] enemyPrefabs;

    [Space]
    [Header("Spawn Area")]
    // Tamaño del recuadro de aparición (ancho, alto).
    [SerializeField] private Vector2 areaSize = new Vector2(18f, 1f);

    [Space]
    [Header("Timing")]
    // Segundos de espera antes del primer enemigo.
    [SerializeField] private float startDelay = 1f;
    // Segundos entre un enemigo y el siguiente.
    [SerializeField] private float spawnInterval = 1.5f;


    private void Start()
    {
        // Arrancamos la corrutina: se ejecuta a lo largo de varios frames.
        StartCoroutine(SpawnRoutine());
    }

    // Una corrutina puede "pausarse" con yield return y continuar más tarde.
    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        // Bucle infinito: mientras exista el spawner, seguirá generando enemigos.
        while (true)
        {
            SpawnEnemy();
            // Esperamos spawnInterval segundos sin bloquear el juego.
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnEnemy()
    {
        // Punto aleatorio dentro del recuadro: centro ± la mitad del tamaño.
        float randomX = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
        float randomY = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        // Elegimos un tipo de enemigo al azar de la lista.
        // Random.Range con enteros NO incluye el máximo, así que nunca se sale del array.
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    // OnDrawGizmos dibuja en la vista Scene (no en el juego): así vemos el recuadro.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}