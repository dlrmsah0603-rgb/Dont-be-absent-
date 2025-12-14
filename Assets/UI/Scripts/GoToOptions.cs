using UnityEngine;
using UnityEngine.SceneManagement; // 씬 관리를 위해 필수!

public class GoToOptions : MonoBehaviour
{
    // Update는 매 프레임마다 호출됩니다.
    void Update()
    {
        // Input.anyKeyDown : 키보드나 조이스틱의 아무 버튼이 눌렸는지 확인
        // Input.GetMouseButtonDown(0) : 마우스 왼쪽 버튼을 "누르는 순간"인지 확인

        if (Input.GetMouseButtonDown(0))
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayClickSound();
            // "OptionScene" (또는 만드신 옵션 씬의 정확한 이름)으로 씬을 불러옵니다.
            SceneManager.LoadScene("OptionScene");

            // 참고: '메뉴 화면'의 이름이 'MenuScene'이라면 "MenuScene"으로 바꿔주세요.
        }
    }
}