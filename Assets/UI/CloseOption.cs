using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 이 스크립트는 "닫기" 버튼에 직접 붙입니다.
public class ClosePanelButton : MonoBehaviour
{
    // '닫기' 버튼에서 이 함수를 호출하도록 설정합니다.
    public void CloseThisPanel()
    {
        // 이 스크립트가 붙어있는 '나 자신(gameObject)'을 파괴합니다.
        Destroy(gameObject);
    }

    public Button ButtonNotInGame;
    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "GameStageScene")
            ButtonNotInGame.gameObject.SetActive(false);
    }
}