using System.Collections;
using TMPro;
using UnityEngine;

// como una Structure creada en el Content Browser
[System.Serializable]
public class Wave
{
    public GameObject[] enemyPrefabs;
    public int enemyCount = 10;
    public float spawnInterval = 1f;
}

// variable de tipo Array
[System.Serializable]
public class Level
{
    public Wave[] waves;
}

// este manager haría el papel del GameMode
public class WaveManager : MonoBehaviour
{
    [Header("Levels")]
    [SerializeField] private Level[] levels;

    [Space]
    [Header("Boss")]
    // variable Class Reference (la clase del Blueprint a spawnear)
    [SerializeField] private GameObject bossPrefab;

    [Space]
    [Header("Spawn Area")]
    [SerializeField] private Vector2 areaSize = new Vector2(17f, 1f);

    [Space]
    [Header("UI")]
    // un Text dentro de un Widget Blueprint
    [SerializeField] private TextMeshProUGUI waveText;

    [Space]
    [Header("Timing")]
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float announceTime = 2f;
    [SerializeField] private float timeBetweenWaves = 2f;
    [SerializeField] private float popTime = 0.3f;

    private void Start()
    {
        //Set Visibility
        waveText.gameObject.SetActive(false);
        StartCoroutine(RunGame());
    }

    // equivale a encadenar nodos Delay o usar Set Timer by Event
    private IEnumerator RunGame()
    {
        yield return new WaitForSeconds(startDelay);

        //nodos For Loop anidados
        for (int i = 0; i < levels.Length; i++)
        {
            Wave[] waves = levels[i].waves;

            for (int j = 0; j < waves.Length; j++)
            {
                // Espera a que termine cada corrutina antes de seguir
                yield return StartCoroutine(Announce("NIVEL " + (i + 1) + " - OLEADA " + (j + 1)));
                yield return StartCoroutine(SpawnWave(waves[j]));
                yield return StartCoroutine(WaitUntilNoEnemies());
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        // Jefe final
        yield return StartCoroutine(Announce("¡JEFE FINAL!"));
        AudioManager.Instance.PlayBossMusic();
        Instantiate(bossPrefab, transform.position, Quaternion.identity);
        yield return StartCoroutine(WaitUntilNoEnemies());

         GameManager.Instance.Victory();
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        for (int k = 0; k < wave.enemyCount; k++)
        {
            SpawnEnemy(wave.enemyPrefabs);
            yield return new WaitForSeconds(wave.spawnInterval);
        }
    }

    // yield return null = esperar un frame, como comprobarlo en Event Tick
    private IEnumerator WaitUntilNoEnemies()
    {
        while (Enemy.ActiveCount > 0)
        {
            yield return null;
        }
    }

    private void SpawnEnemy(GameObject[] prefabs)
    {
        // Random Float in Range / Random Integer in Range
        float randomX = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
        float randomY = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        // Spawn Actor from Class
        Instantiate(prefab, spawnPosition, Quaternion.identity);
    }

    private IEnumerator Announce(string message)
    {
        waveText.text = message;
        waveText.gameObject.SetActive(true);

        // UE: Widget Animation (escala + opacidad)
        float elapsed = 0f;
        while (elapsed < popTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popTime;
            waveText.transform.localScale = Vector3.one * Mathf.Lerp(2f, 1f, t);
            waveText.alpha = t;
            yield return null;
        }
        waveText.transform.localScale = Vector3.one;
        waveText.alpha = 1f;

        yield return new WaitForSeconds(announceTime);
        waveText.gameObject.SetActive(false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}