using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    // ★ 1. "스테이지별 설정"을 담을 클래스 정의
    [System.Serializable]
    public class StageData
    {
        public string stageName;        // 에디터 구분용 이름 (예: "Stage 1")
        public float spawnInterval;     // 이 스테이지의 스폰 속도
        public List<EnemyEntry> enemies; // 이 스테이지에 나올 적 목록
        public GameObject BossPrefab; // 이 스테이지의 보스
        public float strongEnemySpawnTime; // 보스 등장 시간
    }

    // (기존 EnemyEntry 클래스는 그대로 사용)
    [System.Serializable]
    public class EnemyEntry
    {
        public string enemyName;
        public GameObject enemyPrefab;
        [Range(0f, 100f)] public float spawnWeight;
    }

    // ★ 2. 스테이지 데이터들의 리스트 (인스펙터에서 1스테이지, 2스테이지... 설정 가능)
    public List<StageData> stageConfigs;

    // (현재 적용된 설정값들을 담을 변수들)
    private float currentSpawnInterval;
    private List<EnemyEntry> currentEnemies;
    private GameObject currentStrongEnemy;

    public Transform spawnPoint;

    void Start()
    {
        // ★ 3. GameManager에서 현재 스테이지 번호를 가져옴
        // (인덱스는 0부터 시작하므로 '1스테이지'면 '0번' 데이터를 가져오게 -1 함)
        int stageIndex = 0;
        if (GameManager.Instance != null)
        {
            stageIndex = GameManager.Instance.currentStageIndex - 1;
        }

        // ★ 4. 해당 스테이지의 데이터가 있는지 확인하고 적용!
        if (stageIndex >= 0 && stageIndex < stageConfigs.Count)
        {
            StageData data = stageConfigs[stageIndex];

            // 데이터 적용
            currentSpawnInterval = data.spawnInterval;
            currentEnemies = data.enemies;
            currentStrongEnemy = data.strongEnemyPrefab;

            // 스폰 시작
            InvokeRepeating("SpawnRandomEnemy", 1f, currentSpawnInterval);

            // 보스 스폰 예약 (시간도 데이터에서 가져옴)
            Invoke("SpawnStrongEnemy", data.strongEnemySpawnTime);
        }
        else
        {
            Debug.LogError("해당 스테이지(" + (stageIndex + 1) + ")의 설정 데이터가 없습니다!");
        }
    }

    void SpawnRandomEnemy()
    {
        // (기존 로직에서 'enemies' 대신 'currentEnemies' 사용)
        if (currentEnemies == null || currentEnemies.Count == 0 || spawnPoint == null) return;

        float totalWeight = 0f;
        foreach (var enemy in currentEnemies) totalWeight += enemy.spawnWeight;

        float randomValue = Random.Range(0, totalWeight);

        foreach (var enemy in currentEnemies)
        {
            if (randomValue <= enemy.spawnWeight)
            {
                Instantiate(enemy.enemyPrefab, spawnPoint.position, Quaternion.identity);
                return;
            }
            randomValue -= enemy.spawnWeight;
        }
    }

    void SpawnStrongEnemy()
    {
        // (데이터에서 가져온 보스 프리팹 사용)
        if (currentStrongEnemy != null && spawnPoint != null)
        {
            Instantiate(currentStrongEnemy, spawnPoint.position, Quaternion.identity);
        }
    }
}