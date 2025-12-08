using System.Collections;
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
    public GameObject enemyPrefab;      // 일반 적 프리팹
    public GameObject tutorialBossPrefab; // 패링 연습용 보스 (HP 낮게 설정)
    public Transform enemySpawnPoint;   // 적 스폰 위치

    private bool isStepLocked = false;  // 단계 진행 중 중복 실행 방지

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 튜토리얼 시작!
        StartStep(TutorialStep.Move);
    }

    void Update()
    {
        // 시간이 멈춰있을 때도 입력은 받아야 하므로 Update에서 체크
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
                    UnlockTime(); // 시간 재생
                    instructionText.text = "잘하셨습니다! 적이 다가옵니다!";
                    StartCoroutine(WaitAndNextStep(2.0f, TutorialStep.SummonWait)); // 2초 뒤 다음 단계
                }
                break;

            case TutorialStep.Summon:
                // 버튼 클릭은 UI 이벤트로 처리하므로 여기서는 패스
                break;

            case TutorialStep.TabOpen:
                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    UnlockTime();
                    // 실제로 스킬창을 여는 함수 호출 (기존 UI 매니저 연결)
                    // UIManager.Instance.ToggleSkillWindow(); 
                    //if (skillWindow != null) skillWindow.SetActive(true);

                    NextStep(TutorialStep.SkillSelect);
                }
                break;

            case TutorialStep.SkillSelect:
                // 버튼 클릭 이벤트로 처리
                break;

            case TutorialStep.ParryTime:
                // 보스가 공격하려는 순간 시간이 멈춤 -> 스페이스바 누르면 진행
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    UnlockTime();
                    // 플레이어 스크립트의 패링 함수 강제 호출 또는 입력 허용
                    //if (PlayerParry.Instance != null) PlayerParry.Instance.TryParry();

                    instructionText.text = "완벽한 패링!";
                    // 보스는 패링 맞고 죽으면 Loot 단계로 넘어감 (보스 사망 로직에서 호출 필요)
                }
                break;
        }
    }

    // --- 단계 시작 관리자 ---
    public void StartStep(TutorialStep step)
    {
        currentStep = step;
        tutorialPanel.SetActive(true);

        switch (step)
        {
            case TutorialStep.Move:
                FreezeTime();
                instructionText.text = "이동하려면 [A] 또는 [D] 키를 누르세요.";
                break;

            case TutorialStep.SummonWait:
                // 적 소환
                SpawnEnemy(enemyPrefab);
                instructionText.text = "적이 나타났습니다! 잠시 대기...";
                // 적이 어느 정도 다가오면 Summon 단계로 넘어가야 함 (여기선 시간차로 구현)
                StartCoroutine(WaitAndNextStep(1.5f, TutorialStep.Summon));
                break;

            case TutorialStep.Summon:
                FreezeTime();
                instructionText.text = "아군을 소환하여 막으세요! [버튼 클릭]";
                //if (summonButtonHighlight) summonButtonHighlight.SetActive(true);
                break;

            case TutorialStep.TabOpen:
                FreezeTime();
                instructionText.text = "강해질 시간입니다. [Tab] 키를 눌러 스킬창을 여세요.";
                break;

            case TutorialStep.SkillSelect:
                FreezeTime();
                instructionText.text = "스킬 아이콘을 클릭하여 배우세요.";
                // (skillButtonHighlight) skillButtonHighlight.SetActive(true);
                break;

            case TutorialStep.BossSpawn:
                // (skillWindow != null) skillWindow.SetActive(false); // 스킬창 닫기
                SpawnEnemy(tutorialBossPrefab); // 강화 몹(보스) 소환
                instructionText.text = "강한 적이 옵니다! 공격 타이밍을 기다리세요...";
                // 보스가 공격 모션을 취할 때까지 대기해야 함.
                // *중요* 보스 AI에서 공격 직전에 TutorialManager.Instance.TriggerParryPhase()를 호출해줘야 함.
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
                // 씬 이동 또는 종료
                break;
        }
    }

    // --- 외부(버튼/이벤트)에서 호출하는 함수들 ---

    // 1. 소환 버튼에 연결하세요 (OnClick)
    public void OnSummonButtonClicked()
    {
        if (currentStep == TutorialStep.Summon)
        {
            //if (summonButtonHighlight) summonButtonHighlight.SetActive(false);
            UnlockTime();
            // 실제 유닛 소환 로직은 버튼에 이미 연결되어 있다고 가정

            // 다음 단계로
            StartCoroutine(WaitAndNextStep(3.0f, TutorialStep.TabOpen));
        }
    }

    // 2. 스킬 버튼에 연결하세요 (OnClick)
    public void OnSkillLearned()
    {
        if (currentStep == TutorialStep.SkillSelect)
        {
            //if (skillButtonHighlight) skillButtonHighlight.SetActive(false);
            UnlockTime();

            NextStep(TutorialStep.BossSpawn);
        }
    }

    // 3. 보스 AI(StrongEnemyAI) 공격 직전에 호출
    public void TriggerParryPhase()
    {
        if (currentStep == TutorialStep.BossSpawn)
        {
            StartStep(TutorialStep.ParryTime);
        }
    }

    // 4. 젬 획득 시(GemPickup.cs) 호출
    public void OnGemPickedUp()
    {
        if (currentStep == TutorialStep.Loot || currentStep == TutorialStep.ParryTime)
        {
            StartStep(TutorialStep.Finished);
        }
    }

    // --- 유틸리티 함수 ---
    void FreezeTime()
    {
        Time.timeScale = 0f;
    }

    void UnlockTime()
    {
        Time.timeScale = 1f;
    }

    void NextStep(TutorialStep next)
    {
        StartStep(next);
    }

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