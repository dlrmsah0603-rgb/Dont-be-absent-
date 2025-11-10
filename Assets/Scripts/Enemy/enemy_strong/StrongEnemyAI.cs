using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class StrongEnemyAI : MonoBehaviour
{
    [Header("Unit Stats")]
    public int maxHealth = 1000;
    public int attackDamage = 80;
    public int defence = 0;
    public float moveSpeed = 2f;

    [Header("UI")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;

    [Header("Components")]
    public float attackRange = 2.0f;
    public LayerMask alliedLayerMask;

    // --- 내부 변수 ---
    private int currentHealth;
    private Rigidbody2D rb;
    private Animator anim;
    private bool isEngaged = false;
    private bool isMoving = true;

    private UnitStats currentTarget_Unit;
    private PlayerStats currentTarget_Player;
    private Coroutine attackPatternCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        isMoving = true;
        if (anim != null) anim.SetBool("isWalking", true);
    }

    void FixedUpdate()
    {
        if (isMoving && !isEngaged)
        {
            rb.linearVelocity = new Vector2(moveSpeed, 0f);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // (OnCollisionEnter2D, OnCollisionExit2D는 기존과 동일합니다)
    #region 충돌 로직 (수정 없음)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlayerCollision(collision, true);

        UnitStats opponent = collision.gameObject.GetComponent<UnitStats>();
        if (opponent != null)
        {
            if (currentTarget_Player != null)
            {
                Debug.Log("플레이어 공격 중단! 아군 유닛으로 타겟 변경!");
                if (attackPatternCoroutine != null) StopCoroutine(attackPatternCoroutine);
                currentTarget_Player = null;
                isEngaged = false;
            }

            if (!isEngaged && currentTarget_Unit == null)
            {
                isMoving = false;
                currentTarget_Unit = opponent;
                attackPatternCoroutine = StartCoroutine(StrongAttackPattern_Unit());
                isEngaged = true;
                if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
                if (anim != null) anim.SetBool("isWalking", false);
            }
            return;
        }

        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null)
        {
            if (isEngaged && currentTarget_Unit != null)
            {
                Debug.Log("아군 유닛과 교전 중. 플레이어는 무시!");
                return;
            }

            if (!isEngaged && currentTarget_Player == null)
            {
                isMoving = false;
                currentTarget_Player = player.gameObject.GetComponent<PlayerStats>();
                if (currentTarget_Player != null)
                {
                    attackPatternCoroutine = StartCoroutine(StrongAttackPattern_Player());
                    isEngaged = true;
                    if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
                    if (anim != null) anim.SetBool("isWalking", false);
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        CheckPlayerCollision(collision, false);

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
    #endregion

    // ★★★ 여기가 수정되었습니다! (DealDamage) ★★★
    // (애니메이션 이벤트가 호출할 함수)
    public void DealDamage()
    {
        // 1. 일단 내 주변(attackRange)의 모든 아군(alliedLayerMask)을 스캔
        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position, attackRange, alliedLayerMask);

        // 2. 스캔한 대상 중에 "패링 성공"이 있는지 "먼저" 확인
        bool attackWasParried = false;
        foreach (Collider2D hit in hitAllies)
        {
            PlayerParry playerParry = hit.GetComponent<PlayerParry>();
            if (playerParry != null && playerParry.IsInParryWindow)
            {
                attackWasParried = true;
                break; // 패링을 하나라도 찾았으면 루프 중단
            }
        }

        // 3. 패링에 성공했다면...
        if (attackWasParried)
        {
            Debug.Log("플레이어가 광역 공격을 패링했습니다! (모든 데미지 무효)");

            // ★ 4. (새로 추가!) PlayerStats의 WarningText 띄우기!
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.TriggerWarning("패리 성공!");
            }

            return; // ★ 함수를 즉시 종료 (아무에게도 데미지 안 줌)
        }

        // 5. (기존 로직) 패링에 실패했다면, 스캔한 "모든" 대상에게 데미지를 줍니다.
        foreach (Collider2D hit in hitAllies)
        {
            PlayerStats player = hit.GetComponent<PlayerStats>();
            if (player != null)
            {
                Debug.Log(gameObject.name + "가 플레이어에게 " + attackDamage + " 데미지 공격!");
                player.TakeDamage(attackDamage);
                continue;
            }
            UnitStats unit = hit.GetComponent<UnitStats>();
            if (unit != null)
            {
                Debug.Log(gameObject.name + "가 유닛에게 " + attackDamage + " 데미지 공격!");
                unit.TakeDamage(attackDamage);
            }
        }
    }


    // (이하 나머지 코드는 동일합니다)
    #region 기존 코드 (수정 불필요)
    IEnumerator StrongAttackPattern_Unit()
    {
        while (currentTarget_Unit != null && Vector2.Distance(transform.position, currentTarget_Unit.transform.position) <= attackRange)
        {
            yield return new WaitForSeconds(2.0f);
            yield return StartCoroutine(PlayAttackAndWait("doTaunt", currentTarget_Unit));
            int pattern = Random.Range(1, 3);
            switch (pattern)
            {
                case 1:
                    yield return StartCoroutine(PlayAttackAndWait("doAttack4", currentTarget_Unit));
                    yield return StartCoroutine(PlayAttackAndWait("doAttack4", currentTarget_Unit));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(PlayAttackAndWait("doAttack4", currentTarget_Unit));
                    break;
                case 2:
                    yield return new WaitForSeconds(2.0f);
                    yield return StartCoroutine(PlayAttackAndWait("doAttack1", currentTarget_Unit));
                    break;
            }
            yield return new WaitForSeconds(2.0f);
        }
        currentTarget_Unit = null;
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        if (currentTarget_Player == null)
        {
            isMoving = true;
            if (anim != null) anim.SetBool("isWalking", true);
        }
    }

    IEnumerator StrongAttackPattern_Player()
    {
        while (currentTarget_Player != null && Vector2.Distance(transform.position, currentTarget_Player.transform.position) <= attackRange)
        {
            yield return new WaitForSeconds(2.0f);
            yield return StartCoroutine(PlayAttackAndWait("doTaunt", currentTarget_Player));
            int pattern = Random.Range(1, 3);
            switch (pattern)
            {
                case 1:
                    yield return StartCoroutine(PlayAttackAndWait("doAttack4", currentTarget_Player));
                    yield return StartCoroutine(PlayAttackAndWait("doAttack4", currentTarget_Player));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(PlayAttackAndWait("doAttack4", currentTarget_Player));
                    break;
                case 2:
                    yield return new WaitForSeconds(2.0f);
                    yield return StartCoroutine(PlayAttackAndWait("doAttack1", currentTarget_Player));
                    break;
            }
            yield return new WaitForSeconds(3.0f);
        }
        currentTarget_Player = null;
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        if (currentTarget_Unit == null)
        {
            isMoving = true;
            if (anim != null) anim.SetBool("isWalking", true);
        }
    }

    IEnumerator PlayAttackAndWait(string triggerName, Component target)
    {
        anim.SetTrigger(triggerName);
        yield return new WaitForEndOfFrame();
        while (!anim.GetCurrentAnimatorStateInfo(0).IsName("StrongEnemyAnimation"))
        {
            if (target == null)
            {
                yield break;
            }
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= (damage - defence);
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthBar();
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        StopAllCoroutines();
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
    #endregion
}