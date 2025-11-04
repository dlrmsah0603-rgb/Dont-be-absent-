using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement; // '씬' 관리를 위해 필요 (나중에 Stage Select 등에 사용)

public class PauseManager : MonoBehaviour
{
    // 1. 인스펙터 창에서 비활성화된 PauseMenuPanel을 연결할 변수
    public GameObject pauseMenuPanel;

    // 2. 현재 일시정지 상태인지 확인하는 변수
    private bool isPaused = false;

    // 3. 게임 시작 시, 패널이 확실히 닫혀있고 시간이 흐르도록 설정
    void Start()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false); // 비활성화
        }
        Time.timeScale = 1f; // 시간 정상 속도
        isPaused = false;
    }

    // 4. 매 프레임 ESC 키 입력을 감지
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                // 이미 멈춘 상태라면, 게임 재개
                ResumeGame();
            }
            else
            {
                // 게임이 실행 중이라면, 일시정지
                PauseGame();
            }
        }
    }

    // 5. 일시정지 로직 (public으로 선언해야 버튼에서 사용 가능)
    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true); // 일시정지 메뉴 UI 활성화
        Time.timeScale = 0f;           // 게임 내의 시간을 0배속 (멈춤)
        isPaused = true;
    }

    // 6. 게임 재개 로직 (public으로 선언해야 버튼에서 사용 가능)
    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false); // 일시정지 메뉴 UI 비활성화
        Time.timeScale = 1f;             // 게임 내의 시간을 1배속 (정상)
        isPaused = false;
    }

    // --- 나중에 만들 버튼 3개 기능 (미리 만들어두기) ---
    public void GoToOptions()
    {
        Debug.Log("옵션 창 열기 (나중에 구현)");
        // Time.timeScale = 0f; // 옵션 창은 멈춘 상태에서 여는 게 좋음
    }

    public void GoToStageSelect()
    {
        Time.timeScale = 1f; // 씬을 떠날 땐 시간을 되돌려야 함
        SceneManager.LoadScene("StageSelectScene"); // 씬 이름 확인!
    }

    public void QuitGame()
    {
        Debug.Log("게임 종료");
        Application.Quit(); // (에디터에서는 작동 안 함, 빌드 후 작동)
        EditorApplication.isPlaying = false;
    }
}