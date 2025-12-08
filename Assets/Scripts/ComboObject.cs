using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ComboObject : MonoBehaviour
{
    [Header("0~9 이미지 배열 (Editor에서 넣기)")]
    public Sprite[] digitSprites;

    [Header("설정값")]
    public float lifeTime = 1.0f;        // 표시되는 시간
    public float fadeTime = 0.5f;        // 사라지는 시간
    public float floatAmount = 10f;      // 위아래 움직임
    public float floatSpeed = 3f;        // 흔들림 속도
    public float digitSpacing = 25f;     // 숫자 간격(px)

    private Image[] digitImages;
    private CanvasGroup canvasGroup;

    public void ShowNumber(int number)
    {
        CreateDigits(number);
        StartCoroutine(EffectCoroutine());
    }

    private void CreateDigits(int number)
    {
        string str = number.ToString();
        digitImages = new Image[str.Length];

        // CanvasGroup 추가
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;

        float startX = -(str.Length - 1) * digitSpacing * 0.5F;

        for (int i = 0; i < str.Length; i++)
        {
            int digit = str[i] - '0';

            GameObject go = new GameObject("Digit_" + digit);
            go.transform.SetParent(transform);
            go.transform.localScale = Vector3.one;

            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(startX + digitSpacing * i, 0.0F);
            rt.sizeDelta = new Vector2(10, 10);

            Image img = go.AddComponent<Image>();
            img.sprite = digitSprites[digit];

            digitImages[i] = img;
        }
    }

    IEnumerator EffectCoroutine()
    {
        float timer = 0.0F;

        // 1) 표시 + 이동
        while (timer < lifeTime)
        {
            timer += Time.deltaTime;

            float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmount;
            transform.localPosition += new Vector3(0.0F, yOffset * Time.deltaTime, 0.0F);

            yield return null;
        }

        float fadeTimer = 0.0F;

        while (fadeTimer < fadeTime)
        {
            fadeTimer += Time.deltaTime;
            float t = 1f - (fadeTimer / fadeTime);
            canvasGroup.alpha = t;

            yield return null;
        }

        Destroy(gameObject);
    }
}
