using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    public GameObject[] zombiePrefabs;
    public GameObject tntZombiePrefab;
    public Transform[] spawnPoints;
    public int currentWave = 0;
    public int baseZombiesPerWave = 6;
    public float zombiesPerWaveMultiplier = 1.3f;
    public float tntZombieChance = 0.15f;
    public float spawnInterval = 0.8f;

    int aliveZombies;
    int zombiesToSpawnThisWave;
    int zombiesSpawnedThisWave;

    public event System.Action<int> OnWaveStarted;
    public event System.Action OnWaveCompleted;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        StartCoroutine(DelayedStart());
    }

    IEnumerator DelayedStart()
    {
        yield return new WaitForSeconds(3f);
        StartNextWave();
    }

    public void StartNextWave()
    {
        currentWave++;
        zombiesToSpawnThisWave = Mathf.RoundToInt(baseZombiesPerWave * Mathf.Pow(zombiesPerWaveMultiplier, currentWave - 1));
        zombiesSpawnedThisWave = 0;
        OnWaveStarted?.Invoke(currentWave);
        StartCoroutine(SpawnCoroutine());
    }

    IEnumerator SpawnCoroutine()
    {
        while (zombiesSpawnedThisWave < zombiesToSpawnThisWave)
        {
            var spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject prefab = Random.value < tntZombieChance ? tntZombiePrefab : zombiePrefabs[Random.Range(0, zombiePrefabs.Length)];
            var zombieObj = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            aliveZombies++;
            zombiesSpawnedThisWave++;

            var ai = zombieObj.GetComponent<ZombieAI>();
            if (ai != null)
            {
                System.Action onDied = null;
                onDied = () =>
                {
                    aliveZombies--;
                    ai.OnZombieDied -= onDied;
                };
                ai.OnZombieDied += onDied;
            }

            yield return new WaitForSeconds(spawnInterval);
        }
        StartCoroutine(CheckWaveEnd());
    }

    IEnumerator CheckWaveEnd()
    {
        while (aliveZombies > 0 || zombiesSpawnedThisWave < zombiesToSpawnThisWave)
            yield return null;
        OnWaveCompleted?.Invoke();
        yield return new WaitForSeconds(2f);
        StartNextWave();
    }
}
