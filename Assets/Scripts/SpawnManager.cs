using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject obstaclePrefab;

    private ObstacleObjectPool obstaclePool;

    void Start()
    {
        obstaclePool = FindFirstObjectByType<ObstacleObjectPool>();
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        // 1.18 stop moving left when the game is over
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        if (isGameOver)
        {
            return;
        }

        /*Instantiate(
            obstaclePrefab,
            spawnPoint.position,
            obstaclePrefab.transform.rotation
        );*/

        int randomType = Random.Range(0, 3);
        GameObject obstacle = obstaclePool.Acquire(randomType);
        obstacle.transform.position = spawnPoint.position;

        StartCoroutine(SpawnRoutine(obstacle, randomType));
    } 

    private IEnumerator SpawnRoutine(GameObject go, int type)
    {
        yield return new WaitForSeconds(5f);
        obstaclePool.Release(go, type);
    }
}
