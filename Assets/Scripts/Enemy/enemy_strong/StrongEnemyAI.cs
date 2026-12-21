using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Burst.Intrinsics;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class StrongEnemyAI : MonoBehaviour
{
    public static string bossName { get; private set; }

    // (변수들은 기존과 동일, 수정 없음)
    #region 변수 선언
    public GameObject ParryEFXObject;
    public AudioClip parrySound;
    public enum EnemyType
    {
        Minotaurs,
        Werewolf,
        Gorgon,
        KingSkeleton,
        Bringer,
        EvilWizard,
        Betrayer,
        NightBorne
    }
    [Header("Enemy Type Selection")]
    public EnemyType enemyType; // 여기서 몹 종류를 고르세요!
    [Header("Unit Stats")]
    public int maxHealth = 1000;
    private bool IsDead = false;
    public int attackDamage = 80;
    public int defence = 0;
    public float moveSpeed = 2f;
    public int strongEnemyKillBonus = 50;
    [Header("Loot Settings")]
    public GameObject gemPrefab;
    [Header("UI")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    [Header("Components")]

    // ★ 1. "사거리" 변수 (이 범위로 "찾고" "공격"합니다)
    public float attackRange = 2.0f;

    public LayerMask alliedLayerMask;

    private int currentHealth;
    private Rigidbody2D rb;
    private Animator anim;
    private bool isEngaged = false;
    private bool isMoving = true;
    private bool isStunned = false;
    private UnitStats currentTarget_Unit;
    private PlayerStats currentTarget_Player;
    private Coroutine attackPatternCoroutine;

    public bool boss = false;
    [HideInInspector]
    public bool isPhysicsControlledByPattern = false;

    private GaugeManager gaugeManger;

    private GameObject comboDigits;
    private GameObject canvas;
    #endregion

    // (Awake, Start, FixedUpdate는 기존과 동일)
    #region 기본 함수들 (수정 없음)
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        gaugeManger = GameObject.Find("GaugeManager").GetComponent<GaugeManager>();

        comboDigits = (GameObject)Resources.Load("ComboDigits");
        canvas = GameObject.Find("EmptyCanvas");
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        isMoving = true;
        if (boss == true) bossName = enemyType.ToString();
        if (anim != null) anim.SetBool("isWalking", true);
        if (ParryEFXObject != null) ParryEFXObject.SetActive(false);
    }

    void FixedUpdate()
    {
        if (isPhysicsControlledByPattern) return;

        if (isMoving && !isEngaged)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = new Vector2(moveSpeed, 0f);
        }
        else
        {
            // 멈출 땐 Kinematic (물리 충돌 무시)
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
    }
    #endregion

    // ★★★ 여기가 수정되었습니다! (Update) ★★★
    void Update()
    {
        if (UnitStats.Instance.IsGameCleared == true)
        {
            Destroy(gameObject); //StartCoroutine(Die()); // ★ 사망 처리 시작
            return; // 게임 끝났으니 타겟 찾기 로직 무시
        }

        // 1. 이미 싸우고 있거나, 움직일 수 없으면
        if (isEngaged || !isMoving || isStunned)
        {
            return; // Update 종료 (새 타겟 안 찾음)
        }

        // 2. (새 로직) "공격 사거리(attackRange)" 안에 있는 모든 적을 스캔
        // (UnitStats와 똑같이 attackRange를 사용합니다)
        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position, attackRange, alliedLayerMask);

        // 3. 스캔한 적이 0명이면 무시
        if (hitAllies.Length == 0)
        {
            return; // 아무도 없으면 계속 걸어감
        }

        // 4. (타겟 우선순위 적용!)
        GameObject bestTarget = FindBestTarget(hitAllies);

        // 5. 타겟을 찾았으면 교전 시작!
        if (bestTarget != null)
        {
            // (UnitStats와 똑같이 EngageTarget 함수를 호출)
            EngageTarget(bestTarget);
        }
    }

    // ★ (새로 추가!) 타겟 우선순위 함수 (UnitStats에서 복사)
    GameObject FindBestTarget(Collider2D[] targets)
    {
        GameObject unitTarget = null;
        GameObject playerTarget = null;

        foreach (Collider2D target in targets)
        {
            // 1순위: UnitStats (아군 유닛)
            if (target.GetComponent<UnitStats>() != null)
            {
                unitTarget = target.gameObject;
                break; // 1순위 찾았으니 바로 종료
            }
            // 2순위: PlayerStats
            if (playerTarget == null && target.GetComponent<PlayerStats>() != null)
            {
                playerTarget = target.gameObject;
            }
        }

        if (unitTarget != null) return unitTarget;
        if (playerTarget != null) return playerTarget;
        return null; // (아무도 못 찾음)
    }

    // ★★★ OnCollision 함수들 (이제 방어용/백업용으로만 씀) ★★★

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. (플레이어 길막은 항상 확인)
        CheckPlayerCollision(collision, true);

        // 2. (Update에서 이미 교전이 시작됐으면 무시)
        if (isEngaged) return;

        // (Update에서 미처 감지 못하고 부딪혔을 때의 로직)
        UnitStats opponentUnit = collision.gameObject.GetComponent<UnitStats>();
        if (opponentUnit != null)
        {
            EngageTarget(collision.gameObject);
            return;
        }
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null)
        {
            EngageTarget(collision.gameObject);
        }
    }

    // (새로 추가!) 교전 시작 함수 (중복 제거)
    void EngageTarget(GameObject target)
    {
        //Debug.Log(gameObject.name + "가 " + target.name + "와 '충돌/감지'하여 교전 시작!");

        isEngaged = true;
        isMoving = false;
        if (anim != null) anim.SetBool("isWalking", false);

        currentTarget_Unit = target.GetComponent<UnitStats>();
        currentTarget_Player = target.GetComponent<PlayerStats>();

        if (currentTarget_Unit != null)
        {
            attackPatternCoroutine = StartCoroutine(StrongAttackPattern_Unit());
        }
        else if (currentTarget_Player != null)
        {
            attackPatternCoroutine = StartCoroutine(StrongAttackPattern_Player());
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // (플레이어 길막 해제 로직은 여전히 필요)
        CheckPlayerCollision(collision, false);

        // (플레이어가 도망갔을 때의 로직도 여전히 필요)
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null && currentTarget_Player != null && collision.gameObject == currentTarget_Player.gameObject)
        {
            if (attackPatternCoroutine != null) StopCoroutine(attackPatternCoroutine);
            currentTarget_Player = null;
            isEngaged = false;
            if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;

            if (currentTarget_Unit == null)
            {
                isMoving = true;
                if (anim != null) anim.SetBool("isWalking", true);
            }
        }
    }
    public void DealDamage()
    {
        // 내 주변 적들을 찾아서 -> ApplyDamageToTargets에 넘김
        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position, attackRange, alliedLayerMask);
        ApplyDamageToTargets(hitAllies);
    }
    public void ApplyDamageToTargets(Collider2D[] targets)
    {
        // A. 패링 체크
        bool attackWasParried = false;
        foreach (Collider2D hit in targets)
        {
            PlayerParry playerParry = hit.GetComponent<PlayerParry>();
            if (playerParry != null && playerParry.IsInParryWindow)
            {
                attackWasParried = true;
                break;
            }
        }

        // B. 패링 성공 시 (이펙트 + 데미지 무효)
        if (attackWasParried)
        {
            // 패링성공시 게이지바 축적 & 패링 카운트 축적
            if(GameManager.Instance.parryComboCount == 0)
            {
                gaugeManger.AddCount(Random.Range(1, 6));
            }
            else
            {
                float gain = 1f + Mathf.Sqrt(GameManager.Instance.parryComboCount);
                gaugeManger.AddCount(Random.Range(1, 6) + (int)(gain));
            }
            
            GameManager.Instance.parryComboCount += 1;

            float x = Random.Range(-1.0F, 1.0F); float y = Random.Range(-1.0F, 1.0F);
            Vector3 spawnPos = transform.position + new Vector3(x, 4.0F + y, 0.0F);

            if (gameObject.GetComponent<ComboObject>() != null) {
                Instantiate(comboDigits, spawnPos, Quaternion.identity, canvas.transform)
                    .GetComponent<ComboObject>()
                    .ShowNumber(GameManager.Instance.parryComboCount);
                // 축적된 패링 카운트 숫자 보여주기
            }

            // 기존 코드
            StartCoroutine(ParrySuccessEffect(0.5f, 0f));// (0.5초 동안 멈춤)

            // ★ 2. (추가!) 카메라 쉐이크 호출
            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.05f, 0.05f);
            }

            ProgramStarter.Instance.AddCount("TotalParryCount");

            return;
        }
        else
        {
            GameManager.Instance.parryComboCount = 0;
        }

        foreach (Collider2D hit in targets)
        {
            PlayerStats player = hit.GetComponent<PlayerStats>();
            if (player != null)
            {
                player.TakeDamage(attackDamage);

                ProgramStarter.Instance.AddCount("TotalParryFailCount");

                continue;
            }
            UnitStats unit = hit.GetComponent<UnitStats>();
            if (unit != null)
            {
                unit.TakeDamage(attackDamage);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= (damage - defence);
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthBar();
        if (currentHealth <= 0 && IsDead == false)
        {
            IsDead = true;

            StopAllCoroutines();

            StartCoroutine(Die());
        }
    }
    IEnumerator Die()
    {
        if (boss == true)
        {
            Debug.Log("게임 클리어!");
            UnitStats.Instance.IsGameCleared = true;
            if (GameManager.Instance != null)
                GameManager.Instance.SaveGems();
        }

        PlayerStats.Instance.AddGold(strongEnemyKillBonus);

        if (gemPrefab != null && Random.value <= ((boss) ? 1.0f : 0.5f))
        {
            Instantiate(gemPrefab, transform.position, Quaternion.identity);
            Debug.Log("보스급 적에게서 젬 드랍!");
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        anim.StopPlayback();
        anim.SetTrigger("die");
        yield return new WaitForSeconds(1.5f);

        Destroy(gameObject);
    }
    void UpdateHealthBar()
    {
        if (healthSlider != null)
            healthSlider.value = (float)currentHealth / maxHealth;
        if (healthText != null)
            healthText.text = currentHealth.ToString() + " / " + maxHealth.ToString();
    }
    void CheckPlayerCollision(Collision2D collision, bool isEntering)
    {
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player == null) return;
        if (isEntering)
        {
            if (transform.position.x > player.transform.position.x)
                player.isBlockedOnRight = true;
            else
                player.isBlockedOnLeft = true;
        }
        else
        {
            player.isBlockedOnRight = false;
            player.isBlockedOnLeft = false;
        }
    }
    IEnumerator ParrySuccessEffect(float duration, float slowMoFactor)
    {
        ParryEFXObject.SetActive(false);

        // 1. (선택) 여기에 "팅!" 하는 패링 성공 사운드 재생
        AudioSource.PlayClipAtPoint(parrySound, transform.position, 3.0f);

        // 3. 시간 느리게 (0.1f = 10% 속도, 0.0f = 완전 멈춤)
        Time.timeScale = slowMoFactor;

        // 4. (중요!) Time.timeScale이 0이어도 기다릴 수 있는 Realtime으로 대기
        yield return new WaitForSecondsRealtime(duration); // 멈춤

        // 5. 시간 원래대로
        Time.timeScale = 1.0f;

        // 2. 패리 이펙트 켜기 (기존 로직)
        if (ParryEFXObject != null)
        {
            yield return new WaitForSeconds(0.1f);
            ParryEFXObject.SetActive(true);
            yield return new WaitForSeconds(0.1f);
            TakeDamage(100);
            PlayerAttack.Instance.PerformAttack(100);
        }
    }
    public void TurnOffParryEffect()
    {
        if (ParryEFXObject != null && ParryEFXObject.activeSelf)
        {
            Debug.Log("애니메이션 이벤트: 패리 이펙트 끄기");
            ParryEFXObject.SetActive(false);
        }
    }

    // ★★★ 여기가 수정되었습니다! (AttackPattern) ★★★
    // (사거리 체크 로직을 'aggroRange' -> 'attackRange'로 통일!)

    IEnumerator StrongAttackPattern_Unit()
    {
        // 1. (수정) 타겟이 "공격 사거리" 안에 있는 동안
        while (currentTarget_Unit != null && Vector2.Distance(transform.position, currentTarget_Unit.transform.position) <= attackRange)
        {
            // 2. (수정) 타겟이 "공격 사거리" 안에 있으므로, 바로 공격
            yield return new WaitForSeconds(1.0f);

            Transform targetTR = null;

            switch (enemyType)
            {
                case EnemyType.Minotaurs:
                    // (기존 코드)
                    if (MinotaursPatterns.Instance != null)
                        yield return StartCoroutine(MinotaursPatterns.Instance.Patterns(anim));
                    break;
                case EnemyType.Werewolf: // ★ 추가!
                    if (currentTarget_Player != null)
                    {
                        targetTR = currentTarget_Player.transform;
                    }
                    else if (currentTarget_Unit != null)
                    {
                        targetTR = currentTarget_Unit.transform;
                    }

                    // 2. 만약 둘 다 없으면(죽었으면), 패턴 중단하고 루프 탈출
                    if (targetTR == null)
                    {
                        currentTarget_Unit = null; // 참조 끊기
                        break; // while 루프 탈출 (또는 yield break)
                    }

                    if (WerewolfPatterns.Instance != null)
                    {
                        yield return StartCoroutine(WerewolfPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.Gorgon: // ★ 추가!
                    if (currentTarget_Player != null)
                    {
                        targetTR = currentTarget_Player.transform;
                    }
                    else if (currentTarget_Unit != null)
                    {
                        targetTR = currentTarget_Unit.transform;
                    }

                    // 2. 만약 둘 다 없으면(죽었으면), 패턴 중단하고 루프 탈출
                    if (targetTR == null)
                    {
                        currentTarget_Unit = null; // 참조 끊기
                        break; // while 루프 탈출 (또는 yield break)
                    }

                    if (GorgonPatterns.Instance != null)
                    {
                        yield return StartCoroutine(GorgonPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.KingSkeleton: // ★ 추가!
                    if (KingSkeletonPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform playerTR = PlayerStats.Instance != null ? PlayerStats.Instance.transform : null;
                        yield return StartCoroutine(KingSkeletonPatterns.Instance.Patterns(anim, this.transform, rb, playerTR));
                    }
                    break;
                case EnemyType.Bringer: // ★ 추가!
                    if (BringerPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform playerTR = PlayerStats.Instance != null ? PlayerStats.Instance.transform : null;
                        yield return StartCoroutine(BringerPatterns.Instance.Patterns(anim, this.transform, playerTR));
                    }
                    break;
                case EnemyType.EvilWizard: // ★ 추가!
                    if (EvilWizardPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform playerTR = PlayerStats.Instance != null ? PlayerStats.Instance.transform : null;
                        yield return StartCoroutine(EvilWizardPatterns.Instance.Patterns(anim, this.transform, rb, playerTR));
                    }
                    break;
                case EnemyType.Betrayer: // ★ 추가!
                    if (BetrayerPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform playerTR = PlayerStats.Instance != null ? PlayerStats.Instance.transform : null;
                        yield return StartCoroutine(BetrayerPatterns.Instance.Patterns(anim, this.transform, rb, playerTR));
                    }
                    break;
                case EnemyType.NightBorne: // ★ 추가!
                    if (NightBornePatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform playerTR = PlayerStats.Instance != null ? PlayerStats.Instance.transform : null;
                        yield return StartCoroutine(NightBornePatterns.Instance.Patterns(anim, this.transform, rb, playerTR));
                    }
                    break;
                default:
                    break;
            }

            yield return new WaitForSeconds(1.0f);
        }
        // 1. 타겟 정보 초기화
        currentTarget_Unit = null;

        // 2. 상태값 초기화
        isEngaged = false;
        isMoving = true;

        // 3. 애니메이션 다시 걷기로 변경
        if (anim != null)
        {
            anim.ResetTrigger("doAttack"); // 혹시 남아있을 공격 트리거 끄기
            anim.SetBool("isWalking", true);
        }

        // 4. ★ 물리 엔진 강제 복구 (이게 핵심!)
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            // 즉시 속도 적용 (FixedUpdate 기다리지 않고 바로 출발)
            rb.linearVelocity = new Vector2(moveSpeed, 0f);
        }

        // 5. 코루틴 변수 비우기
        attackPatternCoroutine = null;
    }

    IEnumerator StrongAttackPattern_Player()
    {
        // 1. (수정) 타겟이 "공격 사거리" 안에 있는 동안
        while (currentTarget_Player != null && Vector2.Distance(transform.position, currentTarget_Player.transform.position) <= attackRange)
        {
            // 2. (수정) 타겟이 "공격 사거리" 안에 있으므로, 바로 공격
            yield return new WaitForSeconds(1.0f);
            
            switch (enemyType)
            {
                case EnemyType.Minotaurs:
                    // (기존 코드)
                    if (MinotaursPatterns.Instance != null)
                        yield return StartCoroutine(MinotaursPatterns.Instance.Patterns(anim));
                    break;
                case EnemyType.Werewolf: // ★ 추가!
                    if (WerewolfPatterns.Instance != null)
                    {
                        // 보스의 Transform, Rigidbody, 그리고 타겟의 Transform을 넘겨줍니다.
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        yield return StartCoroutine(WerewolfPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.Gorgon: // ★ 추가!
                    if (GorgonPatterns.Instance != null)
                    {
                        // 보스의 Transform, Rigidbody, 그리고 타겟의 Transform을 넘겨줍니다.
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        yield return StartCoroutine(GorgonPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.KingSkeleton: // ★ 추가!
                    if (KingSkeletonPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        // Bringer 패턴 시작! (this.transform과 playerTR을 전달)
                        yield return StartCoroutine(KingSkeletonPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.Bringer: // ★ 추가!
                    if (BringerPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        yield return StartCoroutine(BringerPatterns.Instance.Patterns(anim, this.transform, targetTR));
                    }
                    break;
                case EnemyType.EvilWizard: // ★ 추가!
                    if (EvilWizardPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        yield return StartCoroutine(EvilWizardPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.Betrayer: // ★ 추가!
                    if (BetrayerPatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        yield return StartCoroutine(BetrayerPatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                case EnemyType.NightBorne: // ★ 추가!
                    if (NightBornePatterns.Instance != null)
                    {
                        // PlayerTransform이 필요하므로 임시로 찾아서 전달 (없으면 null)
                        Transform targetTR = currentTarget_Player != null ? currentTarget_Player.transform : currentTarget_Unit.transform;
                        yield return StartCoroutine(NightBornePatterns.Instance.Patterns(anim, this.transform, rb, targetTR));
                    }
                    break;
                default:
                    break;
            }

            yield return new WaitForSeconds(1.0f);
        }
        // (교전 종료 로직)
        // 1. 타겟 정보 초기화
        currentTarget_Player = null;

        // 2. 상태값 초기화
        isEngaged = false;
        isMoving = true;

        // 3. 애니메이션 다시 걷기로 변경
        if (anim != null)
        {
            //anim.ResetTrigger(); // 혹시 남아있을 공격 트리거 끄기
            anim.SetBool("isWalking", true);
        }

        // 4. ★ 물리 엔진 강제 복구 (이게 핵심!)
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            // 즉시 속도 적용 (FixedUpdate 기다리지 않고 바로 출발)
            rb.linearVelocity = new Vector2(moveSpeed, 0f);
        }

        // 5. 코루틴 변수 비우기
        attackPatternCoroutine = null;
    }


    public void ApplyStunAndDamage(float time, int damage)
    {
        TakeDamage(damage);
        StartCoroutine(StunRoutine(time));
    }

    IEnumerator StunRoutine(float time)
    {
        isStunned = true;

        yield return new WaitForSeconds(time);

        isStunned = false;

        yield return null;
    }
}