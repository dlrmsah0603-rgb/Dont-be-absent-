using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro를 쓴다면 추가

public class BossWarningManager : MonoBehaviour
{
    // 싱글톤으로 만들어서 어디서든 접근 쉽게 함
    public static BossWarningManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject warningImageObject; // WARNING 스프라이트 오브젝트
    public TextMeshProUGUI bossNameText;   // 보스 이름 텍스트 (일반 Text면 Text로 변경)
    private string bossName;

    [Header("Settings")]
    public float flashInterval = 0.5f; // 깜빡이는 간격
    public int flashCount = 3;         // 깜빡이는 횟수

    void Awake()
    {
        if (Instance == null) Instance = this;
        // 시작할 때 UI가 켜져있다면 끔
        if (warningImageObject != null) warningImageObject.SetActive(false);
        if (bossNameText != null) bossNameText.gameObject.SetActive(false);
    }

    // 외부(UnitStats)에서 호출할 함수
    public void StartBossSequence()
    {
        switch (GameManager.Instance.currentStageIndex)
        {
            case 1:
                bossName = "King Skeleton";
                break;
            case 2:
                bossName = "Bringer";
                break;
            case 3:
                bossName = "Betrayer";
                break;
            case 4:
                bossName = "Night Borne";
                break;
            case 5:
                bossName = "Professor";
                break;
        }
        StartCoroutine(WarningSequenceRoutine(bossName));
    }

    IEnumerator WarningSequenceRoutine(string name)
    {
        // 1. 시간 멈춤
        Time.timeScale = 0f;
        Debug.Log("시간 정지! WARNING 시작");

        // 2. 보스 이름 세팅 및 UI 활성화
        if (bossNameText != null)
        {
            bossNameText.text = name;
            bossNameText.gameObject.SetActive(true); Debug.Log(bossNameText.text);
        }

        if (warningImageObject != null)
        {
            warningImageObject.SetActive(true);
        }

        // 3. WARNING 깜빡임 (3회)
        // realtime을 써야 멈춘 시간 속에서도 코루틴이 돌아감
        WaitForSecondsRealtime waitInterval = new WaitForSecondsRealtime(flashInterval);

        for (int i = 0; i < flashCount; i++)
        {
            warningImageObject.SetActive(true);
            yield return waitInterval;
            warningImageObject.SetActive(false);
            yield return waitInterval;
        }

        // 4. UI 정리
        if (bossNameText != null) bossNameText.gameObject.SetActive(false);

        // 5. 시간 재개
        Time.timeScale = 1f;
        Debug.Log("시간 재개! 보스 스폰 요청");

        // 6. 보스 스폰 (EnemySpawner에게 요청)
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.SpawnBoss();
        }
        else
        {
            Debug.LogError("EnemySpawner가 없습니다!");
        }
    }
}