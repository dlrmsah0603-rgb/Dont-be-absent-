using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CreditScroller : MonoBehaviour
{
    [Header("Settings")]
    public float scrollSpeed = 100f;     // 올라가는 속도
    public float fastSpeedMultiplier = 5f; // 스페이스바 누를 때 배속
    public string nextSceneName = "MainMenuScene"; // 끝나면 갈 씬 이름
    public float endYPosition = 2500f;   // 스크롤이 끝나는 Y 좌표 (직접 확인 필요)

    [Header("UI Reference")]
    public RectTransform creditContent;  // 움직일 텍스트들의 부모 오브젝트
    public TextMeshProUGUI creditText; // ★ 텍스트 컴포넌트 연결 필요!

    void Start()
    {
        // 1. 저장된 데이터 불러오기 (ProgramStarter나 GameManager에서)
        int deathCount = ProgramStarter.Instance.GetTotalDeathCountData();
        int parrySuccess = ProgramStarter.Instance.GetTotalParryCountData();
        int parryFail = ProgramStarter.Instance.GetTotalParryFailCountData();

        // 2. 텍스트 포맷팅 (구멍 채우기)
        // 인스펙터에 적어둔 원본 텍스트를 가져와서 숫자를 끼워넣습니다.
        if (creditText != null)
        {
            creditText.text = string.Format(creditText.text, deathCount, parrySuccess, parryFail);
        }
    }

    void Update()
    {
        // 1. 현재 속도 계산 (스페이스바/클릭 누르면 빨라짐)
        float currentSpeed = scrollSpeed;
        if (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0))
        {
            currentSpeed *= fastSpeedMultiplier;
        }

        // 2. 위로 이동 (Vector2.up = (0, 1))
        // Time.deltaTime을 곱해야 프레임 상관없이 일정하게 움직임
        if (creditContent != null)
        {
            creditContent.anchoredPosition += Vector2.up * currentSpeed * Time.deltaTime;

            // 3. 종료 지점에 도달했는지 체크
            if (creditContent.anchoredPosition.y >= endYPosition)
            {
                EndCredits();
            }
        }

        // 4. 강제 스킵 (ESC)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            EndCredits();
        }
    }

    void EndCredits()
    {
        Debug.Log("크레딧 종료! 메인으로 이동");
        SceneManager.LoadScene(nextSceneName);
    }
}