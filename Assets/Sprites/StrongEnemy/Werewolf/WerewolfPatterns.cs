using System.Collections;
using UnityEngine;

public class WerewolfPatterns : MonoBehaviour
{
    public static WerewolfPatterns Instance { get; private set; }

    [Header("Animation Triggers")]
    public string triggerAttack1 = "doAttack1"; // 오른손
    public string triggerAttack2 = "doAttack2"; // 왼손
    public string triggerAttack3 = "doAttack3"; // 올려치기
    public string triggerJump = "doJump";       // 점프
    public string triggerRunAttack = "doRunAttack"; // 달려가며 공격

    [Header("Jump Attack Settings")]
    public float jumpPower = 15f; // 점프 도약 힘
    public float jumpForwardForce = 10f; // 앞으로 나가는 힘

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 메인 패턴 함수 (StrongEnemyAI가 호출)
    public IEnumerator Patterns(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform playerTR)
    {
        // 50% 확률로 패턴 선택
        int patternSelect = Random.Range(0, 2);
        switch (patternSelect)
        {
            case 0: // 패턴 A: 광폭 3단 콤보
                yield return StartCoroutine(BerserkCombo(anim));
                break;
            case 1: // 패턴 B: 도약 강습
                yield return StartCoroutine(JumpAssault(anim, bossTR, bossRB, playerTR));
                break;
        }

        // 패턴 사이 후딜레이
        yield return new WaitForSeconds(1.0f);
    }

    // === 패턴 A: 광폭 3단 콤보 ===
    IEnumerator BerserkCombo(Animator anim)
    {
        // 오른손 할퀴기
        anim.SetTrigger(triggerAttack1);
        // (애니메이션 길이에 맞춰 대기 시간 조절 필요)
        yield return new WaitForSeconds(0.8f);

        // 왼손 할퀴기
        anim.SetTrigger(triggerAttack2);
        yield return new WaitForSeconds(1.2f);

        // 강력한 올려치기 마무리
        anim.SetTrigger(triggerAttack3);
        yield return new WaitForSeconds(1.0f);
    }

    // === 패턴 B: 도약 강습 ===
    IEnumerator JumpAssault(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform playerTR)
    {
        // 1. 점프 시작
        anim.SetTrigger(triggerJump);

        // 플레이어 방향 확인
        float dirX = (playerTR != null && playerTR.position.x > bossTR.position.x) ? 1f : -1f;

        // 순간적으로 물리 힘을 가해 도약 (위쪽 + 플레이어 방향)
        // (StrongEnemyAI가 이동을 잠시 멈추는 구간에 실행되어야 자연스러움)
        StrongEnemyAI bossAI = bossTR.GetComponent<StrongEnemyAI>();
        if (bossAI != null) bossAI.isPhysicsControlledByPattern = true;
        bossRB.bodyType = RigidbodyType2D.Dynamic;
        bossRB.linearVelocity = Vector2.zero; // 기존 속도 초기화
        bossRB.AddForce(new Vector2(dirX * jumpForwardForce, jumpPower), ForceMode2D.Impulse);

        // 2. 공중에 떠 있는 동안 대기 (착지할 때까지)
        // (간단하게 시간으로 대기하거나, 정교하게 하려면 isGrounded 체크 필요)
        yield return new WaitForSeconds(0.8f);
        bossRB.linearVelocity = Vector2.zero;
        if (bossAI != null) bossAI.isPhysicsControlledByPattern = false;

        // 3. 착지와 동시에 달려드는 공격 모션
        // (보통 Jump 애니메이션 끝에 착지 모션이 포함되어 있지만, 
        // 착지 후 바로 공격을 이어나가는 느낌을 주기 위해 RunAttack을 연결)
        anim.SetTrigger(triggerRunAttack);

        // 공격 모션이 끝날 때까지 대기
        yield return new WaitForSeconds(1.0f);
    }
}