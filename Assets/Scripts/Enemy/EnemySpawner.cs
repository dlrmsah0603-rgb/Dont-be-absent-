using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;    // 생성할 적 프리팹 (enemy_mob)
    public GameObject strongEnemyPrefab;
    public Transform spawnPoint;      // 적이 나타날 위치 (enemy_spawnpoint)

    public float initialDelay = 1f;   // 첫 생성까지 걸리는 시간
    public float spawnInterval = 1f;  // 생성 간격

    public float initialDelayStrongEnemy = 10f;   // 첫 생성까지 걸리는 시간
    public float spawnIntervalStrongEnemy = 60f;  // 생성 간격

    // 게임이 시작될 때 한 번만 호출됩니다.
    void Start()
    {
        // InvokeRepeating: 특정 함수를 반복적으로 호출해주는 편리한 기능입니다.
        // 인수: (호출할 함수 이름, 첫 호출까지의 딜레이, 반복 호출 간격)
        InvokeRepeating("SpawnEnemy", initialDelay, spawnInterval);
        InvokeRepeating("SpawnStrongEnemy", initialDelayStrongEnemy, spawnIntervalStrongEnemy);
    }

    void SpawnEnemy()
    {
        // 프리팹과 생성 위치가 설정되었는지 확인합니다.
        if (enemyPrefab != null && spawnPoint != null)
        {
            // enemyPrefab을 spawnPoint의 위치에, 회전 없이 생성합니다.
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    void SpawnStrongEnemy()
    {
        // 프리팹과 생성 위치가 설정되었는지 확인합니다.
        if (enemyPrefab != null && spawnPoint != null)
        {
            // enemyPrefab을 spawnPoint의 위치에, 회전 없이 생성합니다.
            Instantiate(strongEnemyPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}