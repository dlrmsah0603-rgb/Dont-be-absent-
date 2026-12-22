using System.Collections;
//using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AutoWalk))]
public class UnitStats : MonoBehaviour
{
    // ★ 1. "Instance" 변수
    public static UnitStats Instance { get; private set; }
    [Header("데이터 연결")]
    public CharacterData myData;

    [Header("Stats")]
    public int maxHealth = 100;
    public int attackDamage = 20;
    public float attackInterval = 1f;
    public int defence = 0;
    public int enemyKillBounus = 5;

    // ★ 2. "사거리" 변수
    // (이 범위 안에 있어야 "공격"을 합니다)
    public float attackRange = 1.5f;

    // ★ 4. (새로 추가!) 공격할 대상 레이어
    public LayerMask enemyLayerMask; // (인스펙터에서 Player, Enemy, StrongEnemy 등 선택)

    [Header("UI")]
    public Slider healthSlider;

    [Header("Tower Settings")]
    public bool IsTower = false;
    public bool Invincible = false;
    [HideInInspector]
    public bool IsBossSpawned = false;
    [HideInInspector]
    public bool IsGameCleared = false;
    [Header("Tower Crumble Settings")]
    public float crumbleDuration = 250.0f; // 무너지는 데 걸리는 시간
    public float crumbleSinkDistance = 300.0f; // 아래로 꺼지는 깊이
    public float crumbleShakeIntensity = 0.2f; // 흔들림 강도

    [Header("Loot Settings")]
    public GameObject gemPrefab;

    // --- 내부 변수 ---
    public int currentHealth;
    protected AutoWalk autoWalkScript;
    protected Rigidbody2D rb;
    protected bool isEngaged = false;

    protected GameObject currentTargetObject;
    protected Coroutine attackCoroutine;
    public CanvasGroup gameClearPanelCanvasGroup;

    protected Animator anim;

    // ★ 5. "Instance"를 제대로 설정하는 "Awake" 함수!
    void Awake()
    {
        if (IsTower && gameObject.layer == 8)
        {
            if (Instance == null) { Instance = this; StartCoroutine(checkEnemyTower()); }
            else { Destroy(gameObject); return; }
        }
        autoWalkScript = GetComponent<AutoWalk>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        if (gameClearPanelCanvasGroup != null)
        {
            gameClearPanelCanvasGroup.alpha = 0;
            gameClearPanelCanvasGroup.interactable = false;
            gameClearPanelCanvasGroup.blocksRaycasts = false;
        }

        int level = 1;
        if (myData != null)
        {
            Units units = ProgramStarter.Instance != null ? ProgramStarter.Instance.GetUnitsData() : null;
            if (units != null && units.units != null)
            {
                for (int j = 0; j < units.units.Count; j++)
                {
                    if (myData.id == units.units[j].id)
                    {
                        level = units.units[j].level;
                        break;
                    }
                }
            }

            maxHealth = Mathf.RoundToInt(myData.maxHealth * (1f + 0.20f * (level - 1)));
            attackDamage = myData.power + (5 * (level - 1));
            attackInterval = myData.attackSpeed - (0.075f * (level - 1));
        }

        currentHealth = maxHealth;
        UpdateHealthBar();

        if (autoWalkScript != null && anim != null && !IsTower)
        {
            anim.SetBool("isWalking", true);
        }
    }

    // ★★★ 여기가 수정되었습니다! (Update) ★★★
    void Update()
    {
        if (IsGameCleared == true)
        {
            if (UnitStats.Instance.gameClearPanelCanvasGroup != null)
                StartCoroutine(FadeInGameClearPanel());
        }

        if (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared == true && this.gameObject.layer == 8)
        {
            Die(); // ★ 사망 처리 시작
            return; // 게임 끝났으니 타겟 찾기 로직 무시
        }

        // 1. 이미 싸우고 있거나, 타워거나, 움직일 수 없으면
        if (isEngaged || IsTower || autoWalkScript == null)
        {
            if (anim != null) anim.SetBool("isWalking", false);
            return; // Update 종료 (새 타겟 안 찾음)
        }

        // 2. (새 로직) "어그로 범위" 안에 있는 모든 적을 스캔
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayerMask);

        // 3. 스캔한 적이 0명이면 무시
        if (hitEnemies.Length == 0)
        {
            if (isEngaged == false) // (이미 교전 중이 아니었다면)
            {
                autoWalkScript.StartMoving();
                if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
                if (anim != null) anim.SetBool("isWalking", true); // ★ 걷기 애니 켜기
            }
            return; // 아무도 없으면 계속 걸어감
        }

        // 4. (타겟 우선순위 적용!)
        GameObject bestTarget = FindBestTarget(hitEnemies);

        // 5. 타겟을 찾았으면 교전 시작!
        if (bestTarget != null)
        {
            //Debug.Log(gameObject.name + "가 " + bestTarget.name + "를 발견! 교전 시작!");

            currentTargetObject = bestTarget;
            isEngaged = true;
            autoWalkScript.StopMoving();
            attackCoroutine = StartCoroutine(AttackRoutine());

            // ★ (수정!) Kinematic으로 변경 (물리 충돌은 유지하되, 밀려나지 않게)
            if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    IEnumerator checkEnemyTower()
    {
        while (true)
        {
            // 1. UnitStats.Instance가 안전한지 확인
            if (UnitStats.Instance == null)
            {
                yield return null;
                continue; // 아래 코드 실행하지 않고 루프 처음으로 돌아감
            }

            // 2. 체력 조건 확인
            if (UnitStats.Instance.currentHealth <= UnitStats.Instance.maxHealth * (2.0f / 3.0f))
            {
                // ★★★ 안전장치 추가! EnemySpawner와 data가 모두 있는지 확인 ★★★
                if (EnemySpawner.Instance != null && EnemySpawner.Instance.data != null)
                {
                    Debug.Log("적 타워 체력 2/3 이하! 스폰 간격 단축!");
                    EnemySpawner.Instance.AdjustSpawnIntervals(-1.0f, -5.0f);
                }
                else
                {
                    // 만약 EnemySpawner나 data가 없으면 경고 로그를 띄워줍니다.
                    //Debug.LogWarning("EnemySpawner.Instance 또는 EnemySpawner.Instance.data가 비어있습니다! 스폰 간격을 조절할 수 없습니다.");
                }

                // 조건을 한 번 만족했으므로 코루틴을 완전히 종료합니다.
                yield break;
            }

            // 매 프레임 대기
            yield return null;
        }
    }

    // ★ (새로 추가!) 타겟 우선순위 함수
    GameObject FindBestTarget(Collider2D[] targets)
    {
        GameObject unitTarget = null;
        GameObject strongTarget = null;
        GameObject playerTarget = null;

        foreach (Collider2D target in targets)
        {
            // 1순위: UnitStats (아군이 적 유닛을, 적군이 아군 유닛을)
            if (target.GetComponent<UnitStats>() != null)
            {
                unitTarget = target.gameObject;
                break; // 1순위 찾았으니 바로 종료
            }
            // 2순위: StrongEnemyAI
            if (strongTarget == null && target.GetComponent<StrongEnemyAI>() != null)
            {
                strongTarget = target.gameObject;
            }
            // 3순위: PlayerStats
            if (playerTarget == null && target.GetComponent<PlayerStats>() != null)
            {
                playerTarget = target.gameObject;
            }
        }

        if (unitTarget != null) return unitTarget;
        if (strongTarget != null) return strongTarget;
        if (playerTarget != null) return playerTarget;
        return null; // (아무도 못 찾음)
    }


    // ★★★ OnCollision 함수들 (이제 방어용으로만 씀) ★★★

    // (Update에서 타겟을 못 찾고 부딪혔을 때를 대비한 '백업' 로직)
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
        StrongEnemyAI opponentStrong = collision.gameObject.GetComponent<StrongEnemyAI>();
        if (opponentStrong != null)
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
        // (타겟 우선순위 로직을 여기에 더 넣을 수 있지만, 일단은 부딪힌 놈을 공격)
        Debug.Log(gameObject.name + "가 " + target.name + "와 '충돌'하여 교전 시작!");

        currentTargetObject = target;
        isEngaged = true;
        autoWalkScript.StopMoving();
        if (anim != null) anim.SetBool("isWalking", false);
        attackCoroutine = StartCoroutine(AttackRoutine());
        if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // (플레이어 길막 해제 로직은 여전히 필요)
        CheckPlayerCollision(collision, false);

        // (플레이어가 도망갔을 때의 로직도 여전히 필요)
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null && currentTargetObject != null && collision.gameObject == currentTargetObject)
        {
            if (attackCoroutine != null) StopCoroutine(attackCoroutine);
            currentTargetObject = null;
            isEngaged = false;
            if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
            autoWalkScript.StartMoving();
        }
    }


    // ★ "AttackRoutine" (사거리 체크 로직!)
    virtual protected IEnumerator AttackRoutine()
    {
        while (currentTargetObject != null)
        {
            float distance = Mathf.Abs(transform.position.x - currentTargetObject.transform.position.x);
            // ★ 1. (중요!) 타겟이 "어그로 범위" 밖으로 나갔는지 검사
            if (distance > attackRange)
            {
                //Debug.Log(currentTargetObject.name + "가 어그로 범위 밖으로 벗어남! 교전 중지!");
                break; // while 루프 탈출
            }

            // ★ 2. 타겟이 "공격 사거리" 안에 있는지 검사
            if (distance <= attackRange)
            {
                if (anim != null) anim.SetBool("isWalking", false);
                if (anim != null)
                {
                    anim.SetTrigger("doAttack");
                }

                // (사거리 안이면 공격!)
                PlayerStats player = currentTargetObject.GetComponent<PlayerStats>();
                UnitStats unit = currentTargetObject.GetComponent<UnitStats>();
                StrongEnemyAI strong = currentTargetObject.GetComponent<StrongEnemyAI>();

                if (player != null) { player.TakeDamage(attackDamage); ; }
                else if (unit != null) { unit.TakeDamage(attackDamage); }
                else if (strong != null) { strong.TakeDamage(attackDamage); }
                else { break; } // 공격할 스크립트가 없음
            }
            else
            {
                // (사거리 밖, 어그로 범위 안 -> 대기)
                // (이때 autoWalkScript.StartMoving()을 호출하면 타겟을 쫓아갈 수도 있음!)
            }

            yield return new WaitForSeconds(attackInterval);
        }

        // 3. 타겟이 죽거나 "어그로 범위 밖으로" 벗어나면
        currentTargetObject = null;
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic; // ★ Kinematic 원상복구
        autoWalkScript.StartMoving();

        if (anim != null) anim.SetBool("isWalking", true);
    }

    public virtual void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateHealthBar(); // UI 업데이트
    }

    // (TakeDamage, Die, FadeInGameClearPanel, UpdateHealthBar, CheckPlayerCollision은 기존과 동일)
    #region 기존 함수들 (수정 없음)
    public void TakeDamage(int damage)
    {
        if (PlayerStats.Instance.IsDead == true) return;

        currentHealth -= damage;
        UpdateHealthBar();
        if (currentHealth <= 0)
        {
            if (Invincible == true)
                currentHealth = maxHealth;
            else
                Die();
        }
    }

    void Die()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        if (IsTower == true)
        {
            if (IsGameCleared || IsBossSpawned) return;
            if (gameObject.layer == 8) //적 타워
            {
                Debug.Log("적 타워 파괴됨! EnemySpawner에게 보스 소환 명령!");

                // EnemySpawner의 싱글톤 인스턴스를 찾아서 SpawnBoss() 호출
                if (IsBossSpawned == false)
                {
                    if (EnemySpawner.Instance != null)
                    {
                        Debug.Log("적 타워 파괴 연출 시작!");

                        // A. 체력바 UI 즉시 숨기기
                        if (healthSlider != null) healthSlider.gameObject.SetActive(false);

                        StartCoroutine(CrumbleRoutine());

                        if (BossWarningManager.Instance != null)
                        {
                            // 보스 이름은 나중에 데이터에서 가져오거나 직접 입력하세요.
                            BossWarningManager.Instance.StartBossSequence();
                        }
                        else
                        {
                            // 매니저가 없으면 그냥 바로 보스 스폰 (안전장치)
                            Debug.LogError("BossWarningManager가 없습니다! 연출 스킵하고 바로 스폰합니다.");
                            if (EnemySpawner.Instance != null) EnemySpawner.Instance.SpawnBoss();
                        }
                        IsBossSpawned = true;
                    }
                    else
                    {
                        Debug.LogError("EnemySpawner를 찾을 수 없습니다! 보스 소환 실패!");
                    }
                }
            }
            else if (gameObject.layer == 6) //아군 타워
            {
                PlayerStats.Instance.Die();
            }
        }
        else
        {
            if (this.gameObject.layer == 8)
            {
                PlayerStats.Instance.AddGold(enemyKillBounus);

                if (gemPrefab != null && Random.value <= 0.05f)
                {
                    Instantiate(gemPrefab, transform.position, Quaternion.identity);
                    Debug.Log("젬이 드랍되었습니다!");
                }
            }

            if (transform.parent != null && transform.parent.name.StartsWith("FlyingEye"))
            {
                Destroy(transform.parent.gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    
    }

    IEnumerator CrumbleRoutine()
    {
        //anim.SetTrigger("die");

        Vector3 startPos = transform.position;
        // 목표 위치: 현재 위치에서 아래로 sinkDistance만큼 내려간 곳
        Vector3 endPos = startPos + Vector3.down * crumbleSinkDistance;
        float elapsed = 0f;

        while (elapsed < crumbleDuration)
        {
            float t = elapsed / crumbleDuration;

            // 1. 서서히 아래로 내려가기 (Lerp)
            Vector3 currentBasePos = Vector3.Lerp(startPos, endPos, t);

            // 2. 마구 흔들기 (Random 지터링 추가)
            // insideUnitCircle은 반지름 1짜리 원 안의 랜덤한 점을 반환합니다.
            Vector3 shakeOffset = (Vector3)(Random.insideUnitCircle * crumbleShakeIntensity);

            // 최종 위치 적용
            transform.position = currentBasePos + shakeOffset;

            elapsed += Time.deltaTime;
            yield return null; // 다음 프레임까지 대기
        }

        // 연출 끝난 후 위치 확실하게 고정
        transform.position = endPos;
    }

    public IEnumerator FadeInGameClearPanel()
    {
        if (gameClearPanelCanvasGroup.interactable == true) yield break;

        gameClearPanelCanvasGroup.interactable = true;
        gameClearPanelCanvasGroup.blocksRaycasts = true;
        float fadeDuration = 1.5f;
        float timer = 0;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            gameClearPanelCanvasGroup.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
            yield return null;
        }
        gameClearPanelCanvasGroup.alpha = 1;
    }

    void UpdateHealthBar()
    {
        if (healthSlider != null)
            healthSlider.value = (float)currentHealth / maxHealth;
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
    #endregion
}