using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform[] enemySpawns;
    [SerializeField] private float spawnDelay;
    [SerializeField] private GameObject enemyPrefab;

    private void Start()
    {
        StartCoroutine(SpawnCycle());
    }

    private IEnumerator SpawnCycle()
    {
        yield return new WaitForSeconds(spawnDelay);
        Instantiate(enemyPrefab, enemySpawns[Random.Range(0, enemySpawns.Length)].position,  Quaternion.identity);
        StartCoroutine(SpawnCycle());
    }
}
