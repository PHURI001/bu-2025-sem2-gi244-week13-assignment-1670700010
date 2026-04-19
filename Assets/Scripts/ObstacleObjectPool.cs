using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();
    }

    private IEnumerator Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewProjectile(obstacleBarrelPrefab, obstacleBarrelPool);
            CreateNewProjectile(obstacleBarrierPrefab, obstacleBarrierPool);
            CreateNewProjectile(obstacleStoneWallPrefab, obstacleStoneWallPool);

            if (i % 20 == 0)
            {
                yield return null;
            }
        }
    }

    private void CreateNewProjectile(GameObject prefab, List<GameObject> pool)
    {
        var go = Instantiate(prefab);
        go.SetActive(false);
        pool.Add(go);
    }

    public GameObject Acquire(int obstacleType)
    {
        var prefab = GetPrefab(obstacleType);
        var projectilePool = GetPool(obstacleType);

        if (projectilePool.Count == 0)
        {
            CreateNewProjectile(prefab, projectilePool);
        }

        var go = projectilePool[0];
        projectilePool.RemoveAt(0);
        go.SetActive(true);
        return go;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        List<GameObject> projectilePool = GetPool(obstacleType);
        projectilePool.Add(obstacle);
        obstacle.SetActive(false);
    }

    private GameObject GetPrefab(int obstacleType)
    {
        GameObject prefab = obstacleType switch
        {
            0 => obstacleBarrelPrefab,
            1 => obstacleBarrierPrefab,
            2 => obstacleStoneWallPrefab,
            _ => obstacleBarrelPrefab
        };
        return prefab;
    }

    private List<GameObject> GetPool(int obstacleType)
     {
         List<GameObject> projectilePool = obstacleType switch
         {
             0 => obstacleBarrelPool,
             1 => obstacleBarrierPool,
             2 => obstacleStoneWallPool,
             _ => obstacleBarrelPool
         };
         return projectilePool;
    }
}
