using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Configuración de Tiempo")]
    public float initialInterval = 2.0f; 
    public float minInterval = 0.5f;     
    public float difficultyDelta = 0.02f; 
    
    [Header("Referencias")]
    public GameObject obstaclePrefab;
    public Transform[] spawnPoints; 

    private float currentInterval;

    void Start()
    {
        currentInterval = initialInterval;
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnObstacle();
            yield return new WaitForSeconds(currentInterval);

            
            if (currentInterval > minInterval)
            {
                currentInterval -= difficultyDelta;
            }
        }
    }

    void SpawnObstacle()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Instantiate(obstaclePrefab, spawnPoints[randomIndex].position, Quaternion.identity);
    }
}