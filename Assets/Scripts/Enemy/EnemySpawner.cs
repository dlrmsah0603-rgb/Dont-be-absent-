using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance; // (싱글톤 추가: 타워에서 접근하기 위해)

    [System.Serializable]
    public class EnemyEntry
    {
        public string enemyName;
        public GameObject enemyPrefab;
        [Range(0f, 100f)] public float spawnWeight; // 가중치 (확률)
    }

    [System.Serializable]
    public class StageData
    {
        public string stageName;
        public Sprite BGImage;
        public float spawnInterval;
        public List<EnemyEntry> enemies; // 일반 적 목록 (가중치 적용)

        // ★ 1. 강화 적을 "리스트"로 변경 (2종류 이상 넣을 수 있게)
        public List<GameObject> strongEnemyPrefabs;
        public float strongEnemySpawnInterval; // 강화 적 등장 주기 (초)

        // ★ 2. 보스 프리팹 추가
        public GameObject bossPrefab;
    }

    public List<StageData> stageConfigs;
    public Transform spawnPoint;
    public Transform bossSpawnPoint;

    // (현재 스테이지 정보)
    private List<EnemyEntry> currentEnemies;
    private List<GameObject> currentStrongEnemies;
    private GameObject currentBoss;
    [HideInInspector]
    public StageData data;
    public Image BG;

    public bool changeStage = false;
    public int stageNum = 0;
    private bool isBossSpawned = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        int stageIndex = 1;
        if (GameManager.Instance != null)
        {
            stageIndex = MoveScene.currentStage - 1;
        }

        if (changeStage)
            stageIndex = stageNum - 1;

        if (stageConfigs != null && stageIndex >= 0 && stageIndex < stageConfigs.Count)
        {
            data = stageConfigs[stageIndex];

            BG.sprite = data.BGImage;

            currentEnemies = data.enemies;
            currentStrongEnemies = data.strongEnemyPrefabs; // 강화 적 리스트 저장
            currentBoss = data.bossPrefab; // 보스 저장

            // 일반 적 스폰 시작
            InvokeRepeating("SpawnRandomEnemy", 1f, data.spawnInterval);

            // ★ 3. 강화 적 스폰 시작 (Repeating으로 주기적 소환)
            // (첫 소환은 strongEnemySpawnTime 후, 그 뒤로도 같은 간격으로 계속 나옴)
            InvokeRepeating("SpawnRandomStrongEnemy", 30.0f, data.strongEnemySpawnInterval);
        }
    }

    // 일반 적 (가중치 랜덤)
    void SpawnRandomEnemy()
    {
        if (currentEnemies == null || currentEnemies.Count == 0) return;

        float totalWeight = 0f;
        foreach (var enemy in currentEnemies) totalWeight += enemy.spawnWeight;
        
        float randomValue = Random.Range(0, totalWeight);

        foreach (var enemy in currentEnemies)
        {
            if (randomValue <= enemy.spawnWeight)
            {
                if (enemy.enemyPrefab != null)
                    Instantiate(enemy.enemyPrefab, spawnPoint.position, Quaternion.identity);
                return;
            }
            randomValue -= enemy.spawnWeight;
        }
    }

    // ★ 4. 강화 적 (완전 랜덤)
    void SpawnRandomStrongEnemy()
    {
        if (currentStrongEnemies == null || currentStrongEnemies.Count == 0) return;

        // 리스트에서 랜덤하게 하나 뽑기
        int randomIndex = Random.Range(0, currentStrongEnemies.Count);
        GameObject selectedPrefab = currentStrongEnemies[randomIndex];

        if (selectedPrefab != null && spawnPoint != null)
        {
            Instantiate(selectedPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    public void AdjustSpawnIntervals(float normalDelta, float strongDelta)
    {
        if (data == null || isBossSpawned) return;

        data.spawnInterval = Mathf.Max(1.0f, data.spawnInterval + normalDelta);
        data.strongEnemySpawnInterval = Mathf.Max(5.0f, data.strongEnemySpawnInterval + strongDelta);

        CancelInvoke("SpawnRandomEnemy");
        InvokeRepeating("SpawnRandomEnemy", data.spawnInterval, data.spawnInterval);

        CancelInvoke("SpawnRandomStrongEnemy");
        InvokeRepeating("SpawnRandomStrongEnemy", data.strongEnemySpawnInterval, data.strongEnemySpawnInterval);
    }

    // ★ 5. 보스 소환 함수 (외부에서 호출)
    public void SpawnBoss()
    {
        Debug.Log("보스 등장!");
        isBossSpawned = true;

        // (선택) 보스 나올 땐 잡몹 스폰 멈추기?
        CancelInvoke("SpawnRandomEnemy"); 
        CancelInvoke("SpawnRandomStrongEnemy");

        if (currentBoss != null && bossSpawnPoint != null)
        {
            Instantiate(currentBoss, bossSpawnPoint.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("보스 프리팹이 설정되지 않았습니다!");
            // 보스가 없으면 그냥 게임 클리어 처리?
            //if (UnitStats.Instance != null) UnitStats.Instance.ForceGameClear();
        }
    }
}