using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public Transform[] laneSpawnPoints;  
    public float obstacleSpeed = 8f;
    public float travelTime = 2f;        

    public void SpawnObstacle(int lane)
    {
        if (lane < 0 || lane >= laneSpawnPoints.Length) return;
        if (laneSpawnPoints[lane] == null) return;

        GameObject obj = Instantiate(
            obstaclePrefab,
            laneSpawnPoints[lane].position,
            Quaternion.Euler(90, 0, 0)
        );

        Obstacle obs = obj.GetComponent<Obstacle>();
        if (obs != null)
            obs.speed = obstacleSpeed;   
    }
}