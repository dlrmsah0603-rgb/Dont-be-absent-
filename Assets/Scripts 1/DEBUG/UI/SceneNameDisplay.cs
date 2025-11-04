using UnityEngine;
using UnityEngine.SceneManagement; // 씬 관리를 위해 필수!

public class SceneNameDisplay : MonoBehaviour
{
    // 이 스크립트의 인스턴스를 저장하기 위한 static 변수
    public static SceneNameDisplay instance;

    void Awake()
    {
        // 씬이 로드될 때 이 오브젝트가 중복 생성되는 것을 방지
        if (instance == null)
        {
            // 인스턴스가 없으면, 이 오브젝트를 인스턴스로 지정
            instance = this;
            // 씬이 바뀌어도 이 오브젝트가 파괴되지 않도록 설정
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // 이미 인스턴스가 존재한다면, 이 오브젝트는 파괴 (중복 방지)
            Destroy(gameObject);
        }
    }

    // OnGUI는 UI를 그리기 위해 매 프레임 호출됩니다.
    void OnGUI()
    {
        // 1. 현재 활성화된 씬의 이름을 가져옵니다.
        string sceneName = SceneManager.GetActiveScene().name;

        // 2. 텍스트 스타일을 정의합니다.
        GUIStyle style = new GUIStyle();
        style.alignment = TextAnchor.LowerRight;     // 정렬: 우측 하단
        style.fontSize = 24;                         // 폰트 크기
        style.normal.textColor = Color.yellow;       // 텍스트 색상 (잘 보이게 노란색)

        // 3. 텍스트를 그릴 화면 상의 사각형 영역을 정의합니다.
        // 화면 전체를 잡고 스타일을 이용해 우측 하단에 배치합니다.
        // (x, y, width, height) - 우측/하단에 10픽셀 여백
        Rect rect = new Rect(0, 0, Screen.width - 10, Screen.height - 10);

        // 4. 라벨(텍스트)을 그립니다.
        GUI.Label(rect, sceneName, style);
    }
}