using System.Collections;
using UnityEngine;

public class NightBornePatterns : MonoBehaviour
{
    public static NightBornePatterns Instance;

    [Header("Settings")]
    public float meleeRange = 2.5f;
    public GameObject lightningPrefab;

    [Header("Animations")]
    public string animAttack = "doAttack";      // 공격 모션 (낙하 공격으로 사용)
    public string animDisappear = "disappear";  // 사라지기

    // ★ 수정: "어피어 애니메이션"은 없으므로 제거했습니다.
    // public string animAppear = "appear"; 

    private SpriteRenderer spriteRenderer;
    private Collider2D bossCollider;

    void Awake()
    {
        Instance = this;
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossCollider = GetComponent<Collider2D>();
    }

    // 메인 패턴 함수
    public IEnumerator Patterns(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform targetTR)
    {
        if (targetTR == null) yield break;

        // 패턴 랜덤 선택
        int rand = Random.Range(0, 3); // 패턴 개수에 맞게 조절

        switch (rand)
        {
            case 0: // 패턴 1: 3연격
                yield return StartCoroutine(Pattern_TripleSlash(anim, bossTR, targetTR));
                break;
            case 1: // 패턴 2: 뇌신질주 (사라졌다가 위에서 찍기!)
                yield return StartCoroutine(Pattern_ThunderRush(anim, bossTR, bossRB, targetTR));
                break;
            case 2: // 패턴 3: 천둥 벼락
                yield return StartCoroutine(Pattern_ThunderBolt(anim, bossTR, targetTR));
                break;
        }

        yield return new WaitForSeconds(1.0f);
    }

    // (Pattern_TripleSlash, Pattern_ThunderBolt 등 다른 패턴은 기존 코드 유지...)
    // 지면 관계상 생략합니다. 기존 코드 그대로 쓰세요!

    // =====================================================================
    // ★★★ [수정됨] 패턴 2: 뇌신질주 (Thunder Rush) -> 메테오 스매시 ★★★
    // =====================================================================
    IEnumerator Pattern_ThunderRush(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform targetTR)
    {
        // 1. 사라지기
        anim.SetTrigger(animDisappear);
        yield return new WaitForSeconds(0.5f); // 사라지는 모션 대기

        // 보스 모습 숨기기
        ToggleBossVisibility(false);
        Vector3 startPos = bossTR.position;

        // 2. 번개가 되어 지그재그 공격 (화면상에서 정신없게 함)
        for (int i = 0; i < 3; i++)
        {
            if (targetTR == null) break;

            Vector3 targetPos = targetTR.position + (Vector3)Random.insideUnitCircle * 3.0f;
            Vector3 direction = (targetPos - startPos).normalized;

            SpawnLightning(bossTR.GetComponent<StrongEnemyAI>(), startPos, direction, false);

            // 실제 보스 위치 이동 (따라다님)
            bossTR.position = targetPos;
            startPos = targetPos;

            yield return new WaitForSeconds(0.15f); // 슉! 슉!
        }

        // 3. ★★★ [핵심 수정] 등장 및 낙하 공격 ★★★
        if (targetTR != null)
        {
            // 플레이어의 "오른쪽(x+2) 위(y+5)" 위치 계산
            Vector3 dropPos = targetTR.position + new Vector3(8.0f, 20.0f, 0f);
            bossTR.position = dropPos;

            // 타겟(플레이어) 쪽을 바라보게 회전
            FaceTarget(bossTR, targetTR);
        }

        // 모습 드러내기 (애니메이션 없이 팟! 하고 나옴)
        ToggleBossVisibility(true);

        // ★ 물리 엔진을 켜서 중력 적용 (떨어지게 만듦)
        if (bossRB != null)
        {
            bossRB.bodyType = RigidbodyType2D.Dynamic;
            // 아래로 강하게 꽂음 (필요하면 수치 조절)
            bossRB.linearVelocity = new Vector2(0, -25f);
        }

        // ★ 어피어 애니메이션 대신 "공격 모션"을 취하며 떨어짐 (찍기!)
        anim.SetTrigger(animAttack);

        // 땅에 닿을 때까지(혹은 잠시) 대기
        yield return new WaitForSeconds(0.5f);

        // 착지 후 살짝 딜레이 (후딜)
        yield return new WaitForSeconds(0.5f);

        // (StrongEnemyAI의 FixedUpdate가 다시 Kinematic으로 잡아줄 것임)
    }

    // ... (나머지 보조 함수들은 기존과 동일) ...
    // FaceTarget, ToggleBossVisibility, SpawnLightning 등 그대로 사용

    // (보조 함수들 다시 적어드림 - 복사용)
    IEnumerator Pattern_TripleSlash(Animator anim, Transform bossTR, Transform targetTR)
    {
        FaceTarget(bossTR, targetTR);
        for (int i = 0; i < 3; i++)
        {
            if (targetTR != null && Vector2.Distance(bossTR.position, targetTR.position) > meleeRange)
                bossTR.position = Vector2.MoveTowards(bossTR.position, targetTR.position, 1.0f);

            anim.SetTrigger(animAttack);
            yield return new WaitForSeconds(0.6f);
            FaceTarget(bossTR, targetTR);
        }
    }

    IEnumerator Pattern_ThunderBolt(Animator anim, Transform bossTR, Transform targetTR)
    {
        FaceTarget(bossTR, targetTR);
        anim.SetTrigger(animAttack);
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < 3; i++)
        {
            if (targetTR != null)
            {
                Vector3 strikePos = targetTR.position + new Vector3(Random.Range(-1f, 1f), 0, 0);
                SpawnLightning(bossTR.GetComponent<StrongEnemyAI>(), strikePos, Vector2.zero, true);
            }
            yield return new WaitForSeconds(0.2f);
        }
        yield return new WaitForSeconds(0.5f);
    }

    void FaceTarget(Transform bossTR, Transform targetTR)
    {
        if (targetTR == null) return;
        if (targetTR.position.x > bossTR.position.x)
            bossTR.localScale = new Vector3(Mathf.Abs(bossTR.localScale.x), bossTR.localScale.y, bossTR.localScale.z);
        else
            bossTR.localScale = new Vector3(-Mathf.Abs(bossTR.localScale.x), bossTR.localScale.y, bossTR.localScale.z);
    }

    void ToggleBossVisibility(bool isVisible)
    {
        if (spriteRenderer != null) spriteRenderer.enabled = isVisible;
        if (bossCollider != null) bossCollider.enabled = isVisible;
    }

    void SpawnLightning(StrongEnemyAI boss, Vector3 pos, Vector3 dir, bool isStationary)
    {
        if (lightningPrefab == null) return;
        GameObject bolt = Instantiate(lightningPrefab, pos, Quaternion.identity);
        LightningProjectile script = bolt.GetComponent<LightningProjectile>();
        if (script != null) script.Initialize(boss, dir, isStationary);
    }
}