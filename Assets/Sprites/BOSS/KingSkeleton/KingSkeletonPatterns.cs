using System.Collections;
using UnityEngine;

public class KingSkeletonPatterns : MonoBehaviour
{
    public static KingSkeletonPatterns Instance { get; private set; }

    [Header("Prefabs & Points")]
    [Tooltip("발사할 화살 프리팹")]
    public GameObject arrowPrefab;
    
    private Transform bowFirePoint;

    [Header("Melee Settings")]
    [Tooltip("근접 공격 발동 가능한 최대 사거리")]
    public float meleeRange = 2.0f;

    [Header("Animation Triggers (Melee)")]
    public string animAttack1 = "doAttack1"; // 횡베기
    public string animAttack2 = "doAttack2"; // 찌르기
    public string animAttack3 = "doAttack3"; // 올려치기

    [Header("Animation Triggers (Ranged)")]
    public string animShot1 = "doShot1";     // 서서 쏴
    public string animShot2 = "doShot2";     // 무릎 쏴

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // ==================================================================================
    // 메인 패턴 함수 (StrongEnemyAI가 호출)
    // ==================================================================================
    public IEnumerator Patterns(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform targetTR)
    {
        bowFirePoint = bossTR;

        // 타겟이 없으면 패턴 중단
        if (targetTR == null) yield break;

        int patternSelect;
        //do
        //{
            patternSelect = Random.Range(1, 3);
        //} while (patternSelect == 0 && !IsTargetInMeleeRange(bossTR, targetTR));

        switch (patternSelect)
        {
            case 0: // 패턴 A: 왕의 검술 (근접 3단 콤보 시도)
                yield return StartCoroutine(Pattern_RoyalBladework(anim, bossTR, targetTR));
                break;
            case 1: // 패턴 B: 궁수의 저격 (원거리 연사)
                yield return StartCoroutine(Pattern_ArchersSnipe(anim, bossTR, targetTR));
                break;
            case 2: // 패턴 C: 왕의 진격 (원거리 견제 후 상황별 공격)
                yield return StartCoroutine(Pattern_KingsAdvance(anim, bossTR, targetTR));
                break;
        }

        // 패턴 사이 공통 후딜레이
        yield return new WaitForSeconds(1.5f);
    }

    // ==================================================================================
    // 세부 패턴 구현
    // ==================================================================================

    // --- 패턴 A: 왕의 검술 (조건부 근접 3단 콤보) ---
    IEnumerator Pattern_RoyalBladework(Animator anim, Transform bossTR, Transform targetTR)
    {
        // 사거리 내에 있으면 화려한 3단 검술 콤보
        // 1. 횡베기
        anim.SetTrigger(animAttack1);
        yield return new WaitForSeconds(1.2f); // 애니메이션 길이에 맞춰 조절

        // 2. 찌르기
        anim.SetTrigger(animAttack2);
        yield return new WaitForSeconds(1.0f);

        // 3. 올려치기 마무리
        anim.SetTrigger(animAttack3);
        yield return new WaitForSeconds(1.2f);
    }

    // --- 패턴 B: 궁수의 저격 (원거리 집중) ---
    IEnumerator Pattern_ArchersSnipe(Animator anim, Transform bossTR, Transform targetTR)
    {
        // 1. 서서 쏴 (Shot1)
        yield return StartCoroutine(PerformRangedAttack(anim, bossTR, targetTR, animShot1, 1.2f));

        yield return new WaitForSeconds(0.5f); // 사격 간 딜레이

        // 2. 무릎 쏴 (Shot2) - 좀 더 신중한 사격 느낌
        yield return StartCoroutine(PerformRangedAttack(anim, bossTR, targetTR, animShot2, 1.2f));

        yield return new WaitForSeconds(0.5f);
    }

    // --- 패턴 C: 왕의 진격 (혼합형) ---
    IEnumerator Pattern_KingsAdvance(Animator anim, Transform bossTR, Transform targetTR)
    {
        // 1. 먼저 안정적인 무릎 쏴(Shot2)로 견제
        yield return StartCoroutine(PerformRangedAttack(anim, bossTR, targetTR, animShot2, 1.2f));

        yield return new WaitForSeconds(1.0f); // 다음 행동 전 대기

        // 2. 상황 판단: 적이 그새 가까워졌는가?
        if (IsTargetInMeleeRange(bossTR, targetTR))
        {
            // 가까워졌으면 강력한 올려치기(Attack3)로 응징
            anim.SetTrigger(animAttack3);
            yield return new WaitForSeconds(1.2f);
        }
        else
        {
            // 여전히 멀다면 서서 쏴(Shot1)로 추가 견제
            yield return StartCoroutine(PerformRangedAttack(anim, bossTR, targetTR, animShot1, 1.2f));
        }
    }

    // ==================================================================================
    // 보조 함수들 (Helper Functions)
    // ==================================================================================

    // 근접 사거리 체크 함수
    private bool IsTargetInMeleeRange(Transform bossTR, Transform targetTR)
    {
        if (targetTR == null) return false;
        // 현재 타겟과의 거리 계산
        float distance = Vector2.Distance(bossTR.position, targetTR.position);
        // 설정한 근접 사거리(2.0f)보다 가까우면 true
        return distance <= meleeRange;
    }

    Vector3 point;
    // 원거리 공격 수행 코루틴 (애니메이션 재생 -> 대기 -> 화살 발사)
    IEnumerator PerformRangedAttack(Animator anim, Transform bossTR, Transform targetTR, string triggerName, float fireDelay)
    {
        anim.SetTrigger(triggerName);

        // 애니메이션에서 활 시위를 놓고 화살이 나가는 순간까지 대기
        yield return new WaitForSeconds(fireDelay);

        // 타겟이 여전히 존재하면 화살 발사
        if (targetTR != null)
        {
            // 타겟 방향 계산
            point = bowFirePoint.position + new Vector3(-1.0f, 2.0f, 0f);Debug.Log(bowFirePoint.position.x.ToString() + " " + bowFirePoint.position.y);
            Vector2 direction = (targetTR.position - point).normalized;
            FireArrow(bossTR.GetComponent<StrongEnemyAI>(), direction);
        }

        // 발사 후 자세 복귀 대기 (필요시 조절)
        yield return new WaitForSeconds(0.5f);
    }

    // 화살 실제 생성 및 초기화 함수
    private void FireArrow(StrongEnemyAI bossAI, Vector2 direction)
    {
        if (arrowPrefab == null || bowFirePoint == null) return;

        GameObject arrowObj = Instantiate(arrowPrefab, point, Quaternion.identity);
        ArrowProjectile arrowScript = arrowObj.GetComponent<ArrowProjectile>();

        if (arrowScript != null && bossAI != null)
        {
            arrowScript.Initialize(bossAI, direction);
        }
    }
}