using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject monster;

    [Header("Spawn on Trigger")]
    [SerializeField] private bool spawnOnce = false;
    [SerializeField] private int spawnAmount = 1;
    [SerializeField] private Vector2 randomXRange = new Vector2(-15f, 15f);
    [SerializeField] private float spawnY = 100f;
    [SerializeField] private float spawnZ = 0f;

    [Header("Periodic Spawn Settings")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxSpawns = 10;
    [SerializeField] private float spawnRadius = 15f;

    private int spawnCount = 0;
    private bool hasSpawned = false;
    private Coroutine spawnCoroutine = null;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (spawnOnce)
        {
            if (hasSpawned)
                return;

            int toSpawn = Mathf.Min(spawnAmount, maxSpawns - spawnCount);
            for (int i = 0; i < toSpawn; i++)
            {
                Vector3 spawnPos = GetRandomPosition();
                Instantiate(monster, spawnPos, transform.rotation);
                spawnCount++;
            }

            hasSpawned = true;
            return;
        }

        if (spawnCoroutine == null && spawnCount < maxSpawns)
        {
            spawnCoroutine = StartCoroutine(SpawnPeriodically());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnPeriodically()
    {
        while (spawnCount < maxSpawns)
        {
            int toSpawn = Mathf.Min(spawnAmount, maxSpawns - spawnCount);
            for (int i = 0; i < toSpawn; i++)
            {
                Vector3 spawnPos = GetRandomPosition();
                Instantiate(monster, spawnPos, transform.rotation);
                spawnCount++;
            }

            if (spawnCount >= maxSpawns)
                break;

            yield return new WaitForSeconds(spawnInterval);
        }

        spawnCoroutine = null;
    }

    private Vector3 GetRandomPosition()
    {
        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        float x = transform.position.x + randomOffset.x;
        float z = transform.position.z + randomOffset.y;
        return new Vector3(x, spawnY, z);
    }

    public int SpawnCount => spawnCount;
}
