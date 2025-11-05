using System.Collections;
using UnityEngine;
using TMPro; // TextMeshPro를 사용하려면 이 줄을 꼭 추가해야 합니다!

public class UIManager : MonoBehaviour
{
    // Singleton 패턴: 다른 스크립트에서 UIManager.instance로 쉽게 접근할 수 있게 합니다.
    public static UIManager instance;

    public TextMeshProUGUI statusText;   // 연결할 텍스트 UI
    public float fadeDuration = 0.5f;    // 텍스트가 사라지는 데 걸리는 시간

    private Coroutine messageCoroutine;

    void Awake()
    {
        // Singleton 설정
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 외부에서 호출할 함수: 메시지와 색상을 받아와 화면에 표시합니다.
    public void ShowStatusMessage(string message, Color color)
    {
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }
        messageCoroutine = StartCoroutine(ShowMessageCoroutine(message, color));
    }

    IEnumerator ShowMessageCoroutine(string message, Color color)
    {
        // 1. 텍스트 설정 및 활성화
        statusText.text = message;
        statusText.color = color;
        statusText.gameObject.SetActive(true);

        // 2. 1초간 대기
        yield return new WaitForSeconds(1f);

        // 3. 서서히 사라지는 효과 (Fade Out)
        float elapsedTime = 0;
        while (elapsedTime < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            statusText.color = new Color(color.r, color.g, color.b, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 4. 비활성화
        statusText.gameObject.SetActive(false);
    }
}