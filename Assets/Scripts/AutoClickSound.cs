using UnityEngine;
using UnityEngine.UI; // 버튼을 다루기 위해 필요

[RequireComponent(typeof(Button))] // 버튼 컴포넌트가 꼭 있어야 함
public class AutoClickSound : MonoBehaviour
{
    void Start()
    {
        // 내 몸에 붙은 버튼을 찾아서
        Button btn = GetComponent<Button>();

        // 클릭 이벤트에 "소리 재생 기능"을 코드로 추가함 (리스너 추가)
        if (btn != null)
        {
            btn.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlayClickSound();
            });
        }
    }
}