using System.Collections;
using UnityEngine;

public class GorgonPatterns : MonoBehaviour
{
    public static GorgonPatterns Instance { get; private set; }

    [Header("Prefabs")]
    public GameObject poisonProjectilePrefab; // 독 침 프리팹
    public Transform poisonSpawnPoint;        // 독 발사 위치 (입 근처)

    [Header("Animation Triggers")]
    public string triggerSpinAttack = "doAttack1";  // 돌면서 공격
    public string triggerTailAttack = "doAttack2";  // 꼬리 공격
    public string triggerSnakeBite = "doAttack3";   // 머리 뱀 공격
    public string triggerSpecialReady = "doSpecialReady";
    public string triggerSpecial = "doSpecial";     // 독 뿜기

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
            case 0: // 패턴 A: 근접 난무 (회전 -> 꼬리)
                yield return StartCoroutine(MeleeDance(anim));
                break;
            case 1: // 패턴 B: 맹독 분사 (뱀 위협 -> 발사)
                yield return StartCoroutine(PoisonSpit(anim, bossTR, playerTR));
                break;
        }

        // 패턴 사이 후딜레이
        yield return new WaitForSeconds(1.0f);
    }

    // === 패턴 A: 근접 난무 ===
    IEnumerator MeleeDance(Animator anim)
    {
        // 회전 공격 (광역 넉백 예상)
        anim.SetTrigger(triggerSpinAttack);
        yield return new WaitForSeconds(0.8f);
        anim.SetTrigger(triggerSpinAttack);
        yield return new WaitForSeconds(0.8f);
        anim.SetTrigger(triggerSpinAttack);
        yield return new WaitForSeconds(1.5f);

        // 꼬리 치기 (긴 사거리 예상)
        anim.SetTrigger(triggerTailAttack);
        yield return new WaitForSeconds(1.0f);
    }

    // === 패턴 B: 맹독 분사 ===
    IEnumerator PoisonSpit(Animator anim, Transform bossTR, Transform playerTR)
    {
        // 1. 머리 뱀 공격으로 선딜레이 위협
        anim.SetTrigger(triggerSnakeBite);
        yield return new WaitForSeconds(0.5f);

        // 2. 독 뿜기 애니메이션 시작
        anim.SetTrigger(triggerSpecialReady);
        yield return new WaitForSeconds(1.2f);
        anim.SetTrigger(triggerSpecial);

        // 애니메이션에서 독이 나가는 타이밍까지 대기
        yield return new WaitForSeconds(0.5f);

        // 3. 독 투사체 발사
        if (poisonProjectilePrefab != null)
        {
            Vector3 point = bossTR.position;
            point.y += 2.0f;
            GameObject poison = Instantiate(poisonProjectilePrefab, point, poisonProjectilePrefab.transform.rotation);

            // ★★★ 주석 해제 및 수정할 부분! ★★★
            // (방금 만든 스크립트 이름이 PoisonProjectile 이라고 가정)
            PoisonProjectile poisonScript = poison.GetComponent<PoisonProjectile>();
            if (poisonScript != null)
            {
                // 보스 본체의 AI 스크립트를 찾아서 넘겨줌
                StrongEnemyAI bossAI = bossTR.GetComponent<StrongEnemyAI>();
                Vector2 dir = (playerTR != null) ? ((Vector2)(playerTR.position - point)).normalized : Vector2.left;

                // 주인과 방향을 알려줌!
                poisonScript.Initialize(bossAI, dir);
            }
        }

        // 발사 후딜레이
        yield return new WaitForSeconds(1.0f);
    }
}