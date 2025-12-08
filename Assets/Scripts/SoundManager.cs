using UnityEngine;
using UnityEngine.SceneManagement; // ★ 씬 이름 확인을 위해 필수!

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Components")]
    public AudioSource sfxSource;   // 효과음
    public AudioSource bgmSource;   // 배경음악

    [Header("Clips")]
    public AudioClip clickSound;

    // ★ 1. BGM이 나오면 안 되는 씬들의 이름 목록
    // 여기에 씬 이름을 정확하게 적어주세요.
    private string[] noBgmScenes = {
        "TutorialScene",
        "GameStageScene",
        "StoryScene"
    };

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return; // 중복된 매니저는 아래 코드를 실행하면 안 됨
        }
    }

    // ★ 2. 씬이 바뀔 때마다 자동으로 호출되는 이벤트 등록
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // ★ 3. 씬이 로드될 때마다 실행되는 함수
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CheckAndPlayBGM(scene.name);
    }

    // ★ 4. 현재 씬 이름을 확인해서 BGM을 켤지 끌지 결정
    void CheckAndPlayBGM(string sceneName)
    {
        bool shouldStop = false;

        // 금지 목록에 있는 씬인지 확인
        foreach (string name in noBgmScenes)
        {
            if (sceneName == name)
            {
                shouldStop = true;
                break;
            }
        }

        if (shouldStop)
        {
            // BGM 꺼야 하는 씬이면 정지
            bgmSource.Stop();
        }
        else
        {
            // BGM 켜야 하는 씬이면
            // ★ 이미 재생 중이라면 건드리지 않음 (메인메뉴 -> 옵션 갔다가 올 때 음악 끊김 방지)
            if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }
    }

    public void PlayClickSound()
    {
        if (clickSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }
    }
}