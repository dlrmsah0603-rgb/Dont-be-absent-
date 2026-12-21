using System.Collections;
using UnityEngine;

public class BetrayerPatterns : MonoBehaviour
{
    public static BetrayerPatterns Instance { get; private set; }

    [Header("Projectiles & FX")]
    [Tooltip("앞에서 펑하고 터지는 근거리 폭발 이펙트/투사체")]
    public GameObject charge1BurstPrefab;
    [Tooltip("쭉 날아가는 마법 미사일 투사체")]
    public GameObject charge2MissilePrefab;

    [Header("Fire Points")]
    public Transform forwardFirePoint; // 지팡이 앞부분
    public Transform upwardFirePoint;  // 지팡이를 위로 들었을 때 끝부분

    [Header("Animation Triggers")]
    public string animAttack1 = "doAttack1";      // 앞쪽 마법
    public string animAttack2 = "doAttack2";      // 대각선 위 마법 (메테오 시동)
    public string animMagicSphere = "doMagicSphere"; // 기 모으기
    public string animJump = "doJump";            // 점프

    [Header("Pattern Settings")]
    public float jumpPower = 12f;          // 패턴 B 점프력
    public int meteorCount = 5;            // 패턴 C 메테오 개수
    public float meteorSpawnHeight = 8f;   // 메테오가 생성될 높이 (플레이어 머리 위)
    public float meteorDelay = 0.9f;       // 메테오 간 떨어지는 간격

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // ==================================================================================
    // 메인 패턴 함수 (StrongEnemyAI가 호출)
    // ==================================================================================
    public IEnumerator Patterns(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform playerTR)
    {
        int patternSelect = Random.Range(0, 3); //patternSelect = 0;

        switch (patternSelect)
        {
            case 0: // 패턴 A: 근접 마력 방출 (Attack1 + Charge1 펑!)
                yield return StartCoroutine(Pattern_ArcaneBurst(anim, bossTR, playerTR));
                break;
            case 1: // 패턴 B: 회피 기동 후 사격 (Jump + 착지 후 Charge2 발사)
                yield return StartCoroutine(Pattern_EvasiveShot(anim, bossRB, playerTR));
                break;
            case 2: // 패턴 C: 유성우 (기 모으고 -> 하늘로 쏨 -> 플레이어 머리 위로 떨어짐)
                yield return StartCoroutine(Pattern_MeteorShower(anim, bossTR, playerTR));
                break;
        }

        yield return new WaitForSeconds(1.2f); // 공통 후딜레이
    }

    // ==================================================================================
    // 세부 패턴 구현
    // ==================================================================================

    // --- 패턴 A: 근접 마력 방출 (Attack1 -> Charge1) ---
    // 설명: 플레이어 방향을 보고 Attack1 모션을 취한 뒤, 바로 앞에서 Charge1을 터뜨립니다.
    IEnumerator Pattern_ArcaneBurst(Animator anim, Transform bossTR, Transform playerTR)
    {
        StrongEnemyAI bossAI = bossTR.GetComponent<StrongEnemyAI>();
        FacePlayer(bossTR, playerTR);

        // 1. 앞쪽 공격 모션
        anim.SetTrigger(animAttack1);
        // 애니메이션에서 지팡이를 내미는 타이밍에 맞춰 대기 (조절 필요)
        yield return new WaitForSeconds(1.0f);

        // 2. Charge1 (펑! 하고 터지는 것) 생성
        // 날아가지 않게 하려면 ChargeProjectile 스크립트에서 속도를 0으로 주거나,
        // 아예 움직임이 없는 별도의 폭발 프리팹을 사용해야 합니다.
        // 여기서는 기존 투사체 스크립트를 활용하되 방향을 주지 않아 제자리에 생성합니다.
        float dirX = (playerTR != null && playerTR.position.x > bossTR.position.x) ? 1f : -1f;
        Vector3 point = bossTR.position + new Vector3(dirX * 4.0f, 3.0f, 0.0f);
        FireProjectile(bossAI, charge1BurstPrefab, point, Vector2.zero);

        yield return new WaitForSeconds(0.6f); // 후딜레이
    }

    // --- 패턴 B: 회피 기동 후 사격 (Jump -> Land -> Charge2) ---
    // 설명: 제자리 점프로 공격을 피한 뒤, 착지하자마자 플레이어에게 Charge2를 날립니다.
    IEnumerator Pattern_EvasiveShot(Animator anim, Rigidbody2D bossRB, Transform playerTR)
    {
        StrongEnemyAI bossAI = bossRB.GetComponent<StrongEnemyAI>();

        // 1. 점프
        if (bossAI != null) bossAI.isPhysicsControlledByPattern = true;
        anim.SetTrigger(animJump);
        bossRB.bodyType = RigidbodyType2D.Dynamic; // 물리 켜기
        bossRB.linearVelocity = Vector2.up * jumpPower; // 위로 도약

        // 공중에 있는 시간 대기
        yield return new WaitForSeconds(1.0f);

        // 착지 처리
        bossRB.linearVelocity = Vector2.zero;
        bossRB.bodyType = RigidbodyType2D.Kinematic; // 물리 끄기 (AI 제어 복귀)
        if (bossAI != null) bossAI.isPhysicsControlledByPattern = false;


        // 2. 착지 직후 사격
        FacePlayer(bossRB.transform, playerTR);
        float dirX = (playerTR != null && playerTR.position.x > bossRB.transform.position.x) ? 1f : -1f;
        Vector2 shootDir = new Vector2(dirX, 0f);
        // 발사 모션 없이 즉시 발사하거나, 아주 짧은 Attack1을 섞을 수도 있음
        // 여기서는 빠른 반격을 위해 바로 발사합니다.
        anim.SetTrigger(animAttack1);
        // 애니메이션에서 지팡이를 내미는 타이밍에 맞춰 대기 (조절 필요)
        yield return new WaitForSeconds(0.5f);
        Vector3 point = bossRB.transform.position + new Vector3(dirX * 2.0f, 2.0f, 0.0f);
        FireProjectile(bossAI, charge2MissilePrefab, point, shootDir);
        anim.SetTrigger(animAttack1);
        yield return new WaitForSeconds(1.0f);
        FireProjectile(bossAI, charge2MissilePrefab, point, shootDir);
        anim.SetTrigger(animAttack1);
        yield return new WaitForSeconds(1.0f);
        FireProjectile(bossAI, charge2MissilePrefab, point, shootDir);

        yield return new WaitForSeconds(0.5f);
    }

    // --- 패턴 C: 유성우 (MagicSphere -> Attack2 -> 하늘에서 Charge2 낙하) ---
    // 설명: 기를 모은 후 하늘로 마법을 쏘아 올리는 시늉을 합니다. 잠시 후 플레이어 머리 위에서 Charge2가 비처럼 쏟아집니다.
    IEnumerator Pattern_MeteorShower(Animator anim, Transform bossTR, Transform playerTR)
    {
        StrongEnemyAI bossAI = bossTR.GetComponent<StrongEnemyAI>();
        FacePlayer(bossTR, playerTR);

        // 1. 기 모으기 (채널링)
        anim.SetTrigger(animMagicSphere);
        yield return new WaitForSeconds(0.5f);

        // 2. 하늘로 쏘아 올리는 모션 (Attack2 활용!)
        // 실제로는 아무것도 안 쏘지만, 쏘는 척 연출합니다.
        anim.SetTrigger(animAttack2);
        yield return new WaitForSeconds(0.5f); // 하늘을 보는 시간

        // 3. 플레이어 머리 위에서 메테오 낙하 시작
        if (playerTR != null)
        {
            for (int i = 0; i < meteorCount; i++)
            {
                // 플레이어의 현재 X 위치 + 랜덤 범위 약간
                float randomX = Random.Range(-1.5f, 1.5f);
                Vector3 spawnPos = new Vector3(playerTR.position.x + randomX, playerTR.position.y + meteorSpawnHeight, 0);

                // 하늘에서 아래로(Vector2.down) Charge2 발사
                FireProjectile(bossAI, charge2MissilePrefab, spawnPos, Vector2.down);

                // 다음 메테오까지 약간 대기
                yield return new WaitForSeconds(meteorDelay);
            }
        }

        yield return new WaitForSeconds(1.0f); // 긴 후딜레이
    }


    // ==================================================================================
    // 보조 함수들
    // ==================================================================================

    // 투사체 발사 통합 헬퍼 함수
    // 어떤 프리팹을, 어디서, 어느 방향으로 쏠지 결정합니다.
    private void FireProjectile(StrongEnemyAI bossAI, GameObject prefab, Vector3 spawnPos, Vector2 direction)
    {
        if (prefab == null) return;

        GameObject projectile = Instantiate(prefab, spawnPos, Quaternion.identity);
        // 지난번에 만든 ChargeProjectile 스크립트를 사용한다고 가정합니다.
        ChargeProjectile chargeScript = projectile.GetComponent<ChargeProjectile>();
        if (chargeScript != null)
        {
            // 방향 벡터가 0이면(Charge1 펑!) 속도를 0으로 초기화, 아니면 해당 방향으로 발사
            if (direction == Vector2.zero)
            {
                // ChargeProjectile에 속도를 0으로 설정하는 기능이 필요하거나,
                // 프리팹 자체의 속도 설정이 0이어야 합니다.
                // 여기서는 방향만 넘겨주고 ChargeProjectile에서 처리하게 합니다.
                chargeScript.Initialize(bossAI, Vector2.zero);
            }
            else
            {
                chargeScript.Initialize(bossAI, direction.normalized);
            }
        }
    }

    // 플레이어 방향 보기
    private void FacePlayer(Transform bossTR, Transform playerTR)
    {
        if (playerTR == null) return;
    }
}