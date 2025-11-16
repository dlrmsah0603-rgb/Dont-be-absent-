using UnityEngine;

public class GameBGM : MonoBehaviour
{
    // ★ 1. (수정) 'source'는 "게임 클리어 BGM"입니다.
    public AudioSource gameClearBGMSource;
    public AudioSource gameOverBGMSource;

    // ★ 2. (새로 추가!) "메인 BGM"을 끌 수 있도록 연결해야 합니다.
    public AudioSource mainBGMSource;

    // ★ 3. (새로 추가!) 음악을 "한 번만" 바꾸기 위한 스위치
    private bool isMusicSwapped = false;

    // Update is called once per frame
    void Update()
    {
        // ★ 4. (수정) 이미 음악을 바꿨다면, Update 함수를 즉시 종료!
        if (isMusicSwapped)
        {
            return;
        }

        // ★ 5. (수정) UnitStats.Instance가 null이 아닌지 "꼭" 확인해야 에러가 안 나요!
        if (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared == true)
        {
            // ★ 6. (새로 추가!) 스위치를 켜서, 이 코드가 "단 한 번만" 실행되게 함!
            isMusicSwapped = true;

            // ★ 7. (새로 추가!) 메인 BGM 끄기
            if (mainBGMSource != null)
            {
                mainBGMSource.Stop();
            }

            // ★ 8. (새로 추가!) 게임 클리어 BGM 켜기
            if (gameClearBGMSource != null)
            {
                gameClearBGMSource.Play();
            }
        }

        if (PlayerStats.Instance != null && PlayerStats.Instance.IsDead == true)
        {
            // ★ 6. (새로 추가!) 스위치를 켜서, 이 코드가 "단 한 번만" 실행되게 함!
            isMusicSwapped = true;

            // ★ 7. (새로 추가!) 메인 BGM 끄기
            if (mainBGMSource != null)
            {
                mainBGMSource.Stop();
            }

            // ★ 8. (새로 추가!) 게임 클리어 BGM 켜기
            if (gameOverBGMSource != null)
            {
                gameOverBGMSource.Play();
            }
        }
    }
}