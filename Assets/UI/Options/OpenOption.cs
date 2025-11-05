using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OpenOption : MonoBehaviour
{
    // 1. 유니티 에디터(인스펙터)에서 Option 프리팹을 연결할 변수
    public GameObject optionPrefab;

    // 2. 프리팹이 생성될 부모가 될 캔버스(Canvas)
    //    UI 프리팹은 캔버스 하위에 생성되어야 화면에 보입니다.
    public Transform canvasTransform;

    // 3. OptionButton이 클릭될 때 호출할 함수 (public이어야 함)
    public void ShowOptionPanel()
    {
        if (optionPrefab != null && canvasTransform != null)
        {
            // 4. 캔버스의 자식으로 Option 프리팹을 생성(복제)합니다.
            Instantiate(optionPrefab, canvasTransform);
        }
        else
        {
            Debug.LogError("Option 프리팹 또는 Canvas가 연결되지 않았습니다!");
        }
    }
}