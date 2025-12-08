using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    public enum TutorialStep
    {
        Move,
        SummonWait,
        Summon,
        TabOpen,
        SkillSelect,
        BossSpawn,
        ParryTime,
        Loot,
        Finished
    }

    [Header("Current Status")]
    public TutorialStep currentStep;

    [Header("UI References")]
    public GameObject tutorialPanel;
    public TMP_Text instructionText;
    //public GameObject summonButtonHighlight; 

    [Header("Game Objects")]
    public GameObject enemyPrefab;
    public GameObject tutorialBossPrefab;
    public Transform enemySpawnPoint;

    // ★ 1. 주석 해제! (중복 실행 방지용 잠금장치)
    private bool isStepLocked = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartStep(TutorialStep.Move);
    }

    void Update()
    {
        // ★ 2. 잠겨있으면 입력 체크 안 함 (다음 단계로 넘어가는 중이라는 뜻)
        if (isStepLocked) return;

        CheckInput();
    }

    void CheckInput()
    {
        switch (currentStep)
        {
            case TutorialStep.Move:
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
                {
                    // ★ 3. 조건을 만족하자마자 잠금! (이제 2초 동안 키 눌러도 무시됨)
                    isStepLocked = true;

                    UnlockTime();
                    instructionText.text = "잘하셨습니다! 적이 다가옵니다!";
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
                    instructionText.text = "이곳에서 스킬을 얻어 강해질 수 있습니다.";
                    StartCoroutine(WaitAndNextStep(1.0f, TutorialStep.SkillSelect));
                }
                break;

            case TutorialStep.SkillSelect:
                // 탭 키를 다시 눌러서 닫는 로직이라면 여기도 잠금 필요
                // 만약 버튼 클릭으로 넘어가면 여기는 비워도 됨
                /* if (Input.GetKeyDown(KeyCode.Tab)) 
                {
                     isStepLocked = true;
                     // ... 
                }
                */
                break;

            case TutorialStep.ParryTime:
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    isStepLocked = true; // ★ 잠금
                    UnlockTime();
                    // if (PlayerParry.Instance != null) PlayerParry.Instance.TryParry();

                    instructionText.text = "완벽한 패링!";
                    // 보스 사망 로직에서 다음 단계 호출
                }
                break;
        }
        tutorialPanel.SetActive(false);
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
                instructionText.text = "이동하려면 [A] 또는 [D] 키를 누르세요.";
                break;

            case TutorialStep.SummonWait:
                // ★ 5. 여기서 이제 딱 한 번만 실행됨
                SpawnEnemy(enemyPrefab);
                instructionText.text = "적이 나타났습니다! 잠시 대기...";

                // 여기서는 사용자 입력이 아니라 시간 지나면 자동으로 넘어가므로
                // 잠금을 걸어두는 게 안전함 (Update에서 다른 입력 안 받게)
                isStepLocked = true;
                StartCoroutine(WaitAndNextStep(1.5f, TutorialStep.Summon));
                break;

            case TutorialStep.Summon:
                FreezeTime();
                instructionText.text = "아군을 소환하여 막으세요! [버튼 클릭]";
                break;

            case TutorialStep.TabOpen:
                FreezeTime();
                instructionText.text = "강해질 시간입니다. [Tab] 키를 눌러 스킬창을 여세요.";
                break;

            case TutorialStep.SkillSelect:
                FreezeTime();
                instructionText.text = "다시 [Tab] 키를 눌러 스킬창을 닫으세요."; // 텍스트 수정하신듯?
                break;

            case TutorialStep.BossSpawn:
                SpawnEnemy(tutorialBossPrefab);
                instructionText.text = "강한 적이 옵니다! 공격 타이밍을 기다리세요...";
                // 보스가 나올 때도 사용자 입력으로 넘어가는 게 아니므로 잠금 유지 추천
                // 하지만 TriggerParryPhase가 외부에서 호출되므로 괜찮음
                break;

            case TutorialStep.ParryTime:
                FreezeTime();
                instructionText.text = "지금입니다! [Space] 키를 눌러 쳐내세요!";
                break;

            case TutorialStep.Loot:
                instructionText.text = "떨어진 젬을 획득하세요!";
                break;

            case TutorialStep.Finished:
                instructionText.text = "튜토리얼 완료!";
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
            instructionText.text = "적 일반 유닛은 아군 일반 유닛을 통해 방어할 수 있습니다.";
            StartCoroutine(WaitAndNextStep(5.0f, TutorialStep.TabOpen));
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
        yield return new WaitForSeconds(delay);
        StartStep(next);
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (prefab != null && enemySpawnPoint != null)
        {
            Instantiate(prefab, enemySpawnPoint.position, Quaternion.identity);
        }
    }
}