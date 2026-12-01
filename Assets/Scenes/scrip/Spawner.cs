using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform spawnPoint;
    public GoalCounter goalCounter;

    private GameObject currentBall;

    public void SpawnNewBall()
    {
        if (currentBall != null)
            Destroy(currentBall);

        currentBall = Instantiate(ballPrefab, spawnPoint.position, spawnPoint.rotation);

        // Воспроизводим звук спавна
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySpawnSound();

        if (goalCounter != null)
            goalCounter.OnBallSpawned();

        Debug.Log("Новый мяч создан");
    }
}