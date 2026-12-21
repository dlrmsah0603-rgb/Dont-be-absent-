using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    public enum TutorialStep
    {
        Move,           // 1. 이동 (A, D)
        SummonWait,     // 2. 적 등장 대기
        Summon,         // 3. 아군 소환 (버튼 클릭)
        TabOpen,        // 4. 스킬창 열기 (Tab)
        SkillSelect,    // 5. 스킬 찍기 (버튼 클릭)
        BossSpawn,      // 6. 보스 등장 및 이동 대기
        ParryTime,      // 7. 공격 순간 시간 정지 (스페이스바 유도)
        Loot,           // 8. 젬 드랍 및 획득
        Finished        // 9. 끝
    }

    [Header("Current Status")]
    public TutorialStep currentStep;

    [Header("UI References")]
    public GameObject tutorialPanel;    // 전체 패널
    public TMP_Text instructionText;    // 지시 사항 텍스트 ("A, D로 이동하세요" 등)
    //public GameObject summonButtonHighlight; // 소환 버튼 강조용 화살표 등

    [Header("Game Objects")]
    public GameObject enemyPrefab;
    public GameObject tutorialBossPrefab;
    public Transform enemySpawnPoint;
    public GameObject locker;

    // ★ 1. 주석 해제! (중복 실행 방지용 잠금장치)
    private bool isStepLocked = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        locker.SetActive(true);
        StartStep(TutorialStep.Move);
    }

    void Update()
    {
        // ★ 2. 잠겨있으면 입력 체크 안 함 (다음 단계로 넘어가는 중이라는 뜻)
        if (isStepLocked) return;

        CheckInput();
    }

    // --- 단계별 입력 체크 및 해금 로직 ---
    void CheckInput()
    {
        switch (currentStep)
        {
            case TutorialStep.Move:
                // 시간은 멈춰있고, A나 D를 눌러야 풀림
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
                {
                    // ★ 3. 조건을 만족하자마자 잠금! (이제 2초 동안 키 눌러도 무시됨)
                    isStepLocked = true;

                    UnlockTime();
                    instructionText.text = "좋아, 내가 도와줄테니 전투를 시작해보자고.";
                    StartCoroutine(WaitAndNextStep(2.0f, TutorialStep.SummonWait));
                }
                break;

            case TutorialStep.Summon:
                // 버튼 클릭은 UI 이벤트로 처리
                break;

            case TutorialStep.TabOpen:
                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    isStepLocked = true; // ★ 잠금
                    UnlockTime();
                    // UIManager.Instance.ToggleSkillWindow(); 
                    // if (skillWindow != null) skillWindow.SetActive(true);
                    instructionText.text = "이곳에서 마법의 힘으로 스킬을 얻어 강해질 수 있네.";
                    StartCoroutine(WaitAndNextStep(5.0f, TutorialStep.SkillSelect));
                }
                break;

            case TutorialStep.SkillSelect:
                if (!SkillTreeButtonEvent.IsSkillTreeOpen)
                {
                    isStepLocked = true;
                    UnlockTime();
                    instructionText.text = "다음은 우리 세계의 기술인 \'패링\'에 대해 배워보지.";
                    StartCoroutine(WaitAndNextStep(5.0f, TutorialStep.BossSpawn));
                }
                else if (Input.GetKeyDown(KeyCode.Tab))
                {
                    isStepLocked = true; // ★ 잠금
                    UnlockTime();
                    // UIManager.Instance.ToggleSkillWindow(); 
                    // if (skillWindow != null) skillWindow.SetActive(true);
                    instructionText.text = "다음은 우리 세계의 기술인 \'패링\'에 대해 배워보지.";
                    StartCoroutine(WaitAndNextStep(5.0f, TutorialStep.BossSpawn));
                }
                break;

            case TutorialStep.BossSpawn:
                break;

            case TutorialStep.ParryTime:
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    isStepLocked = true; // ★ 잠금
                    UnlockTime();
                    // if (PlayerParry.Instance != null) PlayerParry.Instance.TryParry();

                    instructionText.text = "완벽한 패링이였네!\n패링을 통해 얻은 패링 게이지(우측하단)를\n소모해 스킬을 사용할 수 있네.";
                    StartCoroutine(WaitAndNextStep(7.0f, TutorialStep.Finished));
                }
                break;
        }
    }

    public void StartStep(TutorialStep step)
    {
        // ★ 4. 새로운 단계가 시작되었으니 잠금 해제!
        isStepLocked = false;

        currentStep = step;
        //tutorialPanel.SetActive(true);

        switch (step)
        {
            case TutorialStep.Move:
                FreezeTime();
                instructionText.text = "우선 멍하니 서있지 말고 [A] 또는 [D] 키를 눌러 몸을 움직여보게.";
                break;

            case TutorialStep.SummonWait:
                // ★ 5. 여기서 이제 딱 한 번만 실행됨
                SpawnEnemy(enemyPrefab);
                instructionText.text = "적이 나타났네!";

                // 여기서는 사용자 입력이 아니라 시간 지나면 자동으로 넘어가므로
                // 잠금을 걸어두는 게 안전함 (Update에서 다른 입력 안 받게)
                isStepLocked = true;
                StartCoroutine(WaitAndNextStep(1.5f, TutorialStep.Summon));
                break;

            case TutorialStep.Summon:
                FreezeTime();
                locker.SetActive(false);
                instructionText.text = "하단의 \'Soldier\' 버튼을 눌러 아군을 소환해보게.";
                break;

            case TutorialStep.TabOpen:
                FreezeTime();
                instructionText.text = "[Tab] 키를 눌러 스킬창을 열어보게.";
                break;

            case TutorialStep.SkillSelect:
                //FreezeTime();
                instructionText.text = "지금은 재화가 부족해 얻을 수 있는 스킬이 없군.\n다시 [Tab] 키를 눌러 스킬창을 닫게.";
                break;

            case TutorialStep.BossSpawn:
                SpawnEnemy(tutorialBossPrefab);
                instructionText.text = "강한 적이 오고 있네! 함부로 덤벼선 안돼!\n타이밍을 기다리게.";
                // 보스가 나올 때도 사용자 입력으로 넘어가는 게 아니므로 잠금 유지 추천
                // 하지만 TriggerParryPhase가 외부에서 호출되므로 괜찮음
                break;

            case TutorialStep.ParryTime:
                FreezeTime();
                instructionText.text = "지금이네! [Space] 키를 눌러 쳐내게!";
                break;

            case TutorialStep.Loot:
                instructionText.text = "떨어진 젬을 획득하세요!";
                break;

            case TutorialStep.Finished:
                instructionText.text = "연습은 이 정도면 충분한것 같군.\n학교로 가보자고.";
                StartCoroutine(EndTutorial());
                break;
        }
    }

    // --- 외부 호출 함수들 ---

    public void OnSummonButtonClicked()
    {
        // ★ 6. 버튼도 더블 클릭 방지
        if (currentStep == TutorialStep.Summon && !isStepLocked)
        {
            isStepLocked = true; // ★ 잠금

            UnlockTime();
            instructionText.text = "적 일반 유닛은 아군 일반 유닛을 통해 방어할 수 있다네.";
            StartCoroutine(WaitAndNextStep(11.0f, TutorialStep.TabOpen));
        }
    }

    public void OnSkillLearned()
    {
        if (currentStep == TutorialStep.SkillSelect && !isStepLocked)
        {
            isStepLocked = true; // ★ 잠금
            UnlockTime();
            NextStep(TutorialStep.BossSpawn);
        }
    }

    // ... (나머지 함수들은 그대로) ...

    public void TriggerParryPhase()
    {
        if (currentStep == TutorialStep.BossSpawn)
        {
            StartStep(TutorialStep.ParryTime);
        }
    }

    public void OnGemPickedUp()
    {
        if (currentStep == TutorialStep.Loot || currentStep == TutorialStep.ParryTime)
        {
            StartStep(TutorialStep.Finished);
        }
    }

    void FreezeTime() { Time.timeScale = 0f; }
    void UnlockTime() { Time.timeScale = 1f; }
    void NextStep(TutorialStep next) { StartStep(next); }

    IEnumerator WaitAndNextStep(float delay, TutorialStep next)
    {
        yield return new WaitForSecondsRealtime(delay);
        StartStep(next);
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (prefab != null && enemySpawnPoint != null)
        {
            Instantiate(prefab, enemySpawnPoint.position, Quaternion.identity);
        }
    }

    IEnumerator EndTutorial()
    {
        yield return new WaitForSecondsRealtime(5);
        ProgramStarter.Instance.SaveUnlockedStageData(1);
        SceneManager.LoadScene("StageSelectScene");
    }
}