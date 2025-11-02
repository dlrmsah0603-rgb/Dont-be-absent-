using UnityEngine;
using UnityEngine.SceneManagement; // 씬 관리를 위해 필수!

public class MenuNavigator : MonoBehaviour
{
    // 버튼이 클릭될 때 호출될 함수입니다.
    // public으로 선언해야 Inspector에서 선택할 수 있습니다.
    public void GoToStageSelect()
    {
        // "StageSelectScene"이라는 이름의 씬으로 이동합니다.
        // 씬 이름이 다르다면 이 부분을 실제 씬 이름으로 바꿔주세요.
        SceneManager.LoadScene("StageSelectScene");
    }

    // 아래쪽 버튼에 연결할 수도 있지만, 지금은 사용하지 않습니다.
    public void DoNothing()
    {
        Debug.Log("아직 기능이 없습니다.");
    }
}