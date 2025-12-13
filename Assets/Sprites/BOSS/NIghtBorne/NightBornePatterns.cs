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
        rand = 1;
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

    IEnumerator Pattern_TripleSlash(Animator anim, Transform bossTR, Transform targetTR)
    {
        //FaceTarget(bossTR, targetTR);
        for (int i = 0; i < 3; i++)
        {
            if (targetTR != null && Vector2.Distance(bossTR.position, targetTR.position) > meleeRange)
                bossTR.position = Vector2.MoveTowards(bossTR.position, targetTR.position, 1.0f);

            anim.SetTrigger(animAttack);
            yield return new WaitForSeconds(0.6f);
            //FaceTarget(bossTR, targetTR);
        }
    }

    // =====================================================================
    // ★★★ [수정됨] 패턴 2: 뇌신질주 (Thunder Rush) -> 메테오 스매시 ★★★
    // =====================================================================
    IEnumerator Pattern_ThunderRush(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform targetTR)
    {
        StrongEnemyAI aiScript = bossTR.GetComponent<StrongEnemyAI>();

        // 1. 사라지기
        anim.SetTrigger(animDisappear);
        yield return new WaitForSeconds(1.0f);
        ToggleBossVisibility(false);

        if (targetTR != null)
        {
            // 플레이어의 오른쪽 위 (원하시는 위치로 잡으시면 됩니다. 예: x+2, y+6)
            // x가 10이면 너무 멀 수 있어서 2 정도로 잡았는데, 원하시면 10으로 고치세요!
            Vector3 dropOffset = new Vector3(10.0f, 7.0f, 0f);
            bossTR.position = targetTR.position + dropOffset;
        }

        yield return new WaitForSeconds(0.25f);

        // 2. 번개 공격 (보스는 가만히 있고 번개만 소환)
        for (int i = 0; i < 3; i++)
        {
            if (targetTR == null) break;

            // 보스 위치가 아니라, 플레이어 주변 랜덤 위치 계산
            Vector3 randomPos = targetTR.position + (Vector3)Random.insideUnitCircle * 10.0f;

            // 번개 발사 방향 (위에서 아래로, 혹은 랜덤)
            Vector3 direction = (targetTR.position - randomPos).normalized;
            if (direction == Vector3.zero) direction = Vector3.down;

            // 번개 프리팹만 따로 생성
            SpawnLightning(aiScript, randomPos, direction, false);

            // ★ 보스 위치 이동 코드 삭제함 (이제 보스는 안 움직임)

            yield return new WaitForSeconds(0.9f);
        }

        if (aiScript != null) aiScript.enabled = false;

        // ★ [핵심 1] 물리 업데이트 한 턴 기다리기!
        // AI가 꺼진 상태가 물리 엔진에 반영될 때까지 아주 잠깐 대기합니다.
        // 이걸 안 하면 AI가 꺼지기 직전에 Kinematic으로 되돌려놓고 죽을 수 있습니다.
        yield return new WaitForFixedUpdate();

        // [단계 2] 걷는 모션 끄기
        if (anim != null) anim.SetBool("isWalking", false);

        // 3. ★★★ [핵심 수정] 등장 및 낙하 공격 ★★★
        if (targetTR != null)
        {
            // 플레이어의 "오른쪽(x+2) 위(y+5)" 위치 계산
            Vector3 dropPos = targetTR.position + new Vector3(10.0f, 7.0f, 0f);
            bossTR.position = dropPos;

            // 타겟(플레이어) 쪽을 바라보게 회전
            //FaceTarget(bossTR, targetTR);
        }

        if (bossRB != null)
        {
            // ★ [핵심 2] 혹시 모르니 강제로 Y축 잠금 해제
            bossRB.constraints = RigidbodyConstraints2D.FreezeRotation;

            // 다이나믹 변경
            bossRB.bodyType = RigidbodyType2D.Dynamic;

            // ★ [핵심 3] "일어나!!" 하고 깨우기
            // 가끔 리지드바디가 Sleep 상태라 반응 안 할 때가 있음
            bossRB.WakeUp();

            bossRB.linearVelocity = Vector2.zero;
            bossRB.gravityScale = 80.0f; // 묵직하게
        }

        // ★ 어피어 애니메이션 대신 "공격 모션"을 취하며 떨어짐 (찍기!)
        //anim.SetTrigger(animAttack);

        // 땅에 닿을 때까지(혹은 잠시) 대기
        yield return new WaitForSeconds(0.5f);

        // 착지 후 처리
        if (bossRB != null)
        {
            bossRB.linearVelocity = Vector2.zero; // 미끄러짐 방지
            bossRB.gravityScale = 1.0f; // ★ 중력 원상복구 (매우 중요!)
        }
        if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.2f, 0.3f);

        // 착지 후 살짝 딜레이 (후딜)
        yield return new WaitForSeconds(0.5f);

        if (aiScript != null) aiScript.enabled = true;
    }

    IEnumerator Pattern_ThunderBolt(Animator anim, Transform bossTR, Transform targetTR)
    {
        //FaceTarget(bossTR, targetTR);
        anim.SetTrigger(animAttack);
        yield return new WaitForSeconds(0.8f);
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