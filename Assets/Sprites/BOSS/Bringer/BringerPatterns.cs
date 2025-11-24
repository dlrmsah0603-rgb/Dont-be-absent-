using System.Collections;
using System.Collections.Generic; // 리스트 사용을 위해 추가
using UnityEngine;

public class BringerPatterns : MonoBehaviour
{
    public static BringerPatterns Instance { get; private set; }

    [Header("References")]
    public GameObject spellPrefab;

    // ★ 1. (수정!) 단일 프리팹 -> 리스트로 변경
    // public GameObject summonPrefab; // (삭제)
    public List<GameObject> summonPrefabs; // (여러 마리 등록 가능!)

    [Header("Pattern Settings")]
    public float meleeRange = 2.5f;
    public LayerMask targetLayers;

    [Header("Animation Triggers")]
    public string tauntTrigger = "doTaunt";
    public string meleeTrigger = "doMelee";
    public string castTrigger = "doCast";

    private int previousPattern = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public IEnumerator Patterns(Animator anim, Transform bossTransform, Transform playerTransform)
    {
        anim.SetTrigger(tauntTrigger);
        yield return new WaitForSeconds(0.5f);

        while (true)
        {
            int patternType = ChoosePattern(bossTransform);
            Debug.Log($"Bringer 패턴 실행: {patternType}번");

            switch (patternType)
            {
                case 1:
                    anim.SetTrigger(meleeTrigger);
                    yield return new WaitForSeconds(1.0f);
                    break;

                case 2:
                    yield return StartCoroutine(Pattern_SpellForward(anim, bossTransform));
                    break;

                case 3:
                    yield return StartCoroutine(Pattern_SpellOrbit(anim, playerTransform, bossTransform));
                    yield return new WaitForSeconds(7.0f);
                    break;

                case 4:
                    yield return StartCoroutine(Pattern_Summon(anim, bossTransform));
                    break;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    int ChoosePattern(Transform bossTransform)
    {
        while (true)
        {
            int dice;

            do
            {
                dice = Random.Range(1, 4);
            }
           while (previousPattern == dice);

            if (dice == 1)
            {
                Collider2D hit = Physics2D.OverlapCircle(bossTransform.position, meleeRange, targetLayers);
                if (hit != null)
                {
                    return 1;
                }
                Debug.Log("근접 패턴 나왔으나 대상이 없어 리롤!");
            }
            else
            {
                previousPattern = dice;
                return dice;
            }
        }
    }

    void SpawnSpell(Vector3 pos, Quaternion rot, StrongEnemyAI boss)
    {
        GameObject spellObj = Instantiate(spellPrefab, pos, rot);

        // ★ 스펠에게 주인이 누구인지 알려줌!
        LaserSpell spellScript = spellObj.GetComponent<LaserSpell>();
        if (spellScript != null)
        {
            spellScript.ownerBoss = boss;
        }
    }

    // --- 세부 패턴 코루틴들 ---

    IEnumerator Pattern_SpellForward(Animator anim, Transform bossTransform)
    {
        StrongEnemyAI bossScript = bossTransform.GetComponent<StrongEnemyAI>();

        anim.SetTrigger(castTrigger);
        yield return new WaitForSeconds(0.5f);

        Vector3 startPos = bossTransform.position + Vector3.up * 3f;
        float spacing = 2.5f;

        for (int i = 1; i <= 4; i++)
        {
            Vector3 spawnPos = startPos - (bossTransform.right * i * spacing * 2);
            SpawnSpell(spawnPos, Quaternion.identity, bossScript);
            yield return new WaitForSeconds(0.5f);
        }
        yield return new WaitForSeconds(1.0f);
    }

    // 패턴 2-2: 플레이어 기준 회전 스펠 (플레이어를 바라보게 수정!)
    IEnumerator Pattern_SpellOrbit(Animator anim, Transform playerTransform, Transform bossTransform)
    {
        StrongEnemyAI bossScript = bossTransform.GetComponent<StrongEnemyAI>();

        anim.SetTrigger(castTrigger);
        yield return new WaitForSeconds(0.5f);

        if (playerTransform == null) yield break;

        Vector3 centerPos = playerTransform.position;
        float radius = 3.0f;
        int count = 8;
        float angleStep = 360f / count;
        float currentAngle = 90f;

        for (int i = 0; i < count; i++)
        {
            if (playerTransform != null)
            {
                // 1. (기존) 위치 계산
                centerPos = playerTransform.position; // 플레이어 움직임 반영
                float rad = currentAngle * Mathf.Deg2Rad;
                float x = Mathf.Cos(rad) * radius;
                float y = Mathf.Sin(rad) * radius;
                Vector3 spawnPos = centerPos + new Vector3(x, y, 0);

                // ★ 2. (수정!) 회전 각도 계산 (LookAt 2D) ★
                // "플레이어 위치 - 스펠 위치" = 스펠이 플레이어를 향하는 방향 벡터
                Vector3 dir = centerPos - spawnPos;

                // 벡터를 각도(도, Degree)로 변환
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                // ★ 3. 회전 적용 (+90은 스프라이트 기본 방향에 따라 조절 필요!)
                // (만약 레이저가 반대로 나가면 +90 대신 -90, 0, 180 등으로 바꿔보세요)
                Quaternion rotation = Quaternion.Euler(0, 0, angle + 90);

                SpawnSpell(spawnPos, rotation, bossScript);

                currentAngle += angleStep;
            }
            yield return new WaitForSeconds(1.0f);
        }
        yield return new WaitForSeconds(1.0f);
    }

    // ★★★ 여기가 수정되었습니다! (랜덤 소환) ★★★
    IEnumerator Pattern_Summon(Animator anim, Transform bossTransform)
    {
        anim.SetTrigger(castTrigger);
        yield return new WaitForSeconds(0.8f);

        // (리스트가 비어있으면 소환 못 함)
        if (summonPrefabs == null || summonPrefabs.Count == 0)
        {
            Debug.LogWarning("소환할 프리팹 리스트가 비어있습니다!");
            yield break;
        }

        for (int i = 0; i < 5; i++)
        {
            // 1. 랜덤 위치 계산
            Vector3 randomOffset = new Vector3(Random.Range(-3f, 3f), 0, 0);

            // 2. 리스트에서 랜덤으로 하나 뽑기
            int randomIndex = Random.Range(0, summonPrefabs.Count);
            GameObject randomMob = summonPrefabs[randomIndex];

            // 3. 소환!
            if (randomMob != null)
            {
                Instantiate(randomMob, bossTransform.position + randomOffset, Quaternion.identity);
            }

            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1.0f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }
}