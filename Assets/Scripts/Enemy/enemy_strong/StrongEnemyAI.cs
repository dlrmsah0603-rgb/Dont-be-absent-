using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Burst.Intrinsics;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class StrongEnemyAI : MonoBehaviour
{
    // (변수들은 기존과 동일, 수정 없음)
    #region 변수 선언
    public GameObject ParryEFXObject;
    public AudioClip parrySound;
    public enum EnemyType
    {
        Minotaurs
    }
    [Header("Enemy Type Selection")]
    public EnemyType enemyType; // 여기서 몹 종류를 고르세요!
    [Header("Unit Stats")]
    public int maxHealth = 1000;
    private bool IsDead = false;
    public int attackDamage = 80;
    public int defence = 0;
    public float moveSpeed = 2f;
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
        if (anim != null) anim.SetBool("isWalking", true);
        if (ParryEFXObject != null) ParryEFXObject.SetActive(false);
    }

    void FixedUpdate()
    {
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
            StartCoroutine(Die()); // ★ 사망 처리 시작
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
        // Debug.Log(gameObject.name + "가 " + target.name + "와 '충돌/감지'하여 교전 시작!");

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

    // (DealDamage, TakeDamage, Die, UpdateHealthBar, CheckPlayerCollision, TurnOffParryEffect
    //  ... 이 함수들은 1:00 AM 버전과 동일!)
    #region 기존 함수들 (수정 없음)
    public void DealDamage()
    {
        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position, attackRange, alliedLayerMask);
        bool attackWasParried = false;
        foreach (Collider2D hit in hitAllies)
        {
            PlayerParry playerParry = hit.GetComponent<PlayerParry>();
            if (playerParry != null && playerParry.IsInParryWindow)
            {
                attackWasParried = true;
                break;
            }
        }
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

            Instantiate(comboDigits, spawnPos, Quaternion.identity, canvas.transform)
                .GetComponent<ComboObject>()
                .ShowNumber(GameManager.Instance.parryComboCount);
            // 축적된 패링 카운트 숫자 보여주기

            // 기존 코드
            StartCoroutine(ParrySuccessEffect(0.5f, 0f));// (0.5초 동안 멈춤)

            // ★ 2. (추가!) 카메라 쉐이크 호출
            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.01f, 0.05f);
            }

            return;
        }
        else
        {
            GameManager.Instance.parryComboCount = 0;
        }

        foreach (Collider2D hit in hitAllies)
        {
            PlayerStats player = hit.GetComponent<PlayerStats>();
            if (player != null)
            {
                float defensePercent = Mathf.Min(GameManager.Instance.playerSkillStat.def * 0.01F, 0.9F);
                player.TakeDamage(Mathf.RoundToInt(attackDamage * (1.0F - defensePercent)));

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
        PlayerStats.Instance.AddGold(20);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        anim.StopPlayback();
        anim.SetTrigger("die");
        yield return new WaitForSeconds(1.0f);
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
    #endregion

    // ★★★ 여기가 수정되었습니다! (AttackPattern) ★★★
    // (사거리 체크 로직을 'aggroRange' -> 'attackRange'로 통일!)

    IEnumerator StrongAttackPattern_Unit()
    {
        // 1. (수정) 타겟이 "공격 사거리" 안에 있는 동안
        while (currentTarget_Unit != null && Vector2.Distance(transform.position, currentTarget_Unit.transform.position) <= attackRange)
        {
            // 2. (수정) 타겟이 "공격 사거리" 안에 있으므로, 바로 공격
            yield return new WaitForSeconds(1.0f);

            // ★ 2. (수정) MinotaursPatterns.Instance의 "Patterns" 코루틴을 "StartCoroutine"으로 호출!
            //    "yield return"을 붙여서 이 코루틴이 "끝날 때까지" 기다립니다.
            if (MinotaursPatterns.Instance != null)
            {
                yield return StartCoroutine(MinotaursPatterns.Instance.Patterns(anim));
            }
            else
            {
                Debug.LogError("MinotaursPatterns 인스턴스를 찾을 수 없습니다!");
            }

            yield return new WaitForSeconds(1.0f);
        }
        // (교전 종료 로직)
        currentTarget_Unit = null;
        isEngaged = false;
        isMoving = true;
        if (anim != null) anim.SetBool("isWalking", true);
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
                    if (MinotaursPatterns.Instance != null)
                    {
                        yield return StartCoroutine(MinotaursPatterns.Instance.Patterns(anim));
                    }
                    break;
                default:
                    break;
            }

                    yield return new WaitForSeconds(1.0f);
        }
        // (교전 종료 로직)
        currentTarget_Player = null;
        isEngaged = false;
        isMoving = true;
        if (anim != null) anim.SetBool("isWalking", true);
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