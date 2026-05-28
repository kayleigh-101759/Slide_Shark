using System.Collections;
using UnityEngine;

public class PatternSpawner : MonoBehaviour
{
    [Header("Patterns to spawn")]
    public GameObject[] patterns;    // ← Dit is waar je Pattern_01 en Pattern_02 in sleept

    [Header("Spawn Settings")]
    public Transform spawnPoint;     // ← Waar de patterns verschijnen
    public float spawnDelay = 2f;
    public float moveSpeed = 5f;

    void Start()
    {
        if (patterns.Length == 0)
        {
            Debug.LogWarning("No patterns assigned in PatternSpawner!");
        }

        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint is not assigned!");
        }

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnPattern();
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnPattern()
    {
        if (patterns.Length == 0 || spawnPoint == null)
            return;

        int index = Random.Range(0, patterns.Length);
        GameObject prefab = patterns[index];

        GameObject instance = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        // Check of prefab een PatternMover script heeft
        PatternMover mover = instance.GetComponent<PatternMover>();
        if (mover != null)
            mover.speed = moveSpeed;
        else
            Debug.LogWarning(prefab.name + " heeft geen PatternMover script!");
    }
}