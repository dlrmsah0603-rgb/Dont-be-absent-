using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // ★ 현재 선택된 스테이지 번호 (기본값 1)
    public int currentStageIndex = 1;
    public int unlockedStage = 1;

    // 플레이어 스탯 상태
    public SkillStatData playerSkillStat = new SkillStatData();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬이 바껴도 파괴되지 않음!
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        playerSkillStat.atk = 0.0F;
        playerSkillStat.def = 0.0F;
        playerSkillStat.cd = 0.0F;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}