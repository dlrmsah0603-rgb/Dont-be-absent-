using UnityEngine;

public class ProgramStarter : MonoBehaviour
{
    void Awake()
    {
        // 1920x1080 해상도로 설정, 전체 화면 모드 (또는 창 모드)
        // true = 전체 화면, false = 창 모드
        Screen.SetResolution(1920, 1080, true);
    }
}
