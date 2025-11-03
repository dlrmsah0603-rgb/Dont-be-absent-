using UnityEngine;
using TMPro;
using System.Collections;

public class TitlePopoutEffect : MonoBehaviour
{
    public TextMeshProUGUI gameTitleText_KR;
    public TextMeshProUGUI gameTitleText_EN;
    public TextMeshProUGUI ClickAnywhereText;

    public float delayPerChar = 0.1f;
    public float initialDelay = 1.0f;

    private string fullText_KR;
    private string fullText_EN;
    private string fullText_ClickAnywhere;

    void Start()
    {
        if (gameTitleText_KR == null || gameTitleText_EN == null || ClickAnywhereText == null)
        {
            Debug.LogError("게임 제목 TextMeshProUGUI를 모두 연결해주세요!");
            return;
        }

        fullText_KR = gameTitleText_KR.text;
        fullText_EN = gameTitleText_EN.text;
        fullText_ClickAnywhere = ClickAnywhereText.text;

        gameTitleText_KR.text = "";
        gameTitleText_EN.text = "";
        ClickAnywhereText.text = "";

        StartCoroutine(ShowTitlesSequentially());
    }

    IEnumerator ShowTitlesSequentially()
    {
        yield return new WaitForSeconds(initialDelay);

        // 한국어 제목 한 글자씩 띄우기 (띄어쓰기 건너뛰기 로직 추가)
        for (int i = 0; i < fullText_KR.Length; i++)
        {
            gameTitleText_KR.text += fullText_KR[i];

            // 현재 글자가 띄어쓰기(' ')가 아니면 지연 시간을 가집니다.
            if (fullText_KR[i] != ' ')
            {
                yield return new WaitForSeconds(delayPerChar);
            }
            // 띄어쓰기라면 바로 다음 글자로 넘어갑니다 (지연 없음).
        }

        // 한국어 텍스트가 모두 나온 후, 영어 텍스트를 한 번에 표시
        yield return new WaitForSeconds(delayPerChar);
        gameTitleText_EN.text = fullText_EN;

        yield return new WaitForSeconds(0.5f);

        ClickAnywhereText.text = fullText_ClickAnywhere;
    }
}