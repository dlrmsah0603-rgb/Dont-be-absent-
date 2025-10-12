using UnityEngine;

public class AllySpawner : MonoBehaviour
{
    // Inspector 창에서 연결할 변수들
    public GameObject allyPrefab; // 생성할 아군 프리팹 (ally_mob)
    public Transform spawnPoint;  // 아군이 나타날 위치 (tower_ally의 Transform)

    // 버튼의 OnClick 이벤트에 연결할 함수입니다.
    public void SpawnAlly()
    {
        // 프리팹과 생성 위치가 모두 설정되었는지 확인합니다.
        if (allyPrefab != null && spawnPoint != null)
        {
            // Instantiate 함수를 사용해 프리팹을 복제하여 생성합니다.
            Instantiate(allyPrefab, spawnPoint.position, Quaternion.identity);
            Debug.Log("아군이 생성되었습니다!");
        }
        else
        {
            Debug.LogError("Ally Prefab 또는 Spawn Point가 설정되지 않았습니다!");
        }
    }
}