using System.Collections;
using UnityEngine;
using TMPro; // TextMeshPro를 쓴다면 추가

public class GameTimerManager : MonoBehaviour
{
    public static GameTimerManager Instance { get; private set; }

    // ★ 핵심: 다른 모든 스크립트에서 이 변수를 통해 시간에 접근합니다.
    // static으로 선언해서 어디서든 'GameTimerManager.CurrentTime'으로 바로 접근 가능합니다.
    // private set으로 설정해서 다른 스크립트가 실수로 시간을 수정하는 것을 막습니다.
    public static float CurrentTime { get; private set; }

    [Header("UI Reference")]
    // 1단계에서 만든 TextMeshPro 오브젝트를 여기에 연결할 겁니다.
    public TextMeshProUGUI timerText;

    void Start()
    {
        if (Instance != null) return;
        else Instance = this;

        ResetTimer();

        StartCoroutine(MoreSpawn());
    }

    void Update()
    {
        // 1. 경과 시간 계산 (씬이 시작된 후 지난 시간)
        // Time.timeSinceLevelLoad는 게임이 일시정지되면 같이 멈추는 등 게임 타이머에 적합합니다.
        CurrentTime += Time.deltaTime;

        // 2. UI 업데이트
        if (timerText != null)
        {
            // 소수점을 버리고 정수(초 단위)로만 표시합니다.
            // $"..." 은 문자열 보간(String Interpolation)이라는 편리한 기능입니다.
            timerText.text = $"Time: {Mathf.FloorToInt(CurrentTime)}s";

            // 만약 00:00 분:초 형식으로 표시하고 싶다면 아래 주석을 해제해서 쓰세요.
            
            int minutes = Mathf.FloorToInt(CurrentTime / 60F);
            int seconds = Mathf.FloorToInt(CurrentTime % 60F);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    IEnumerator MoreSpawn()
    {
        while (true)
        {
            if (CurrentTime >= 90.0f)
            {
                if (EnemySpawner.Instance != null)
                {
                    EnemySpawner.Instance.AdjustSpawnIntervals(-2.0f, -10.0f);
                }
                yield break;
            }
            yield return null;
        }
    }

    // (선택사항) 게임 재시작시 타이머 초기화가 필요하다면 사용
    public void ResetTimer()
    {
        CurrentTime = 0f;
    }
}