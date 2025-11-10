using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AutoWalk))]
public class UnitStats : MonoBehaviour
{
    // (능력치, UI 변수는 동일)
    public int maxHealth = 100;
    public int attackDamage = 20;
    public float attackInterval = 1f;
    public int defence = 0;
    public Slider healthSlider;

    // (내부 변수도 동일)
    private int currentHealth;
    private AutoWalk autoWalkScript;
    private UnitStats currentTarget;
    private PlayerStats playerTarget;
    private Coroutine attackCoroutine;
    private Coroutine playerAttackCoroutine;
    private bool isEngaged = false;
    private Rigidbody2D rb;

    void Awake()
    {
        autoWalkScript = GetComponent<AutoWalk>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    // ★★★ 여기가 수정되었습니다! (OnCollisionEnter2D) ★★★
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. (플레이어 길막은 항상 확인)
        CheckPlayerCollision(collision, true);

        // 2. 부딪힌 상대가 '아군 유닛(UnitStats)'인지 (1순위 타겟)
        UnitStats opponent = collision.gameObject.GetComponent<UnitStats>();
        if (opponent != null)
        {
            // 2-1. 만약 지금 플레이어를 때리고 있었다면,
            if (playerTarget != null)
            {
                Debug.Log(gameObject.name + ": 플레이어 공격 중단! 아군 유닛으로 타겟 변경!");
                if (playerAttackCoroutine != null) StopCoroutine(playerAttackCoroutine);
                playerTarget = null; // 플레이어 타겟 해제
                isEngaged = false; // 교전 상태를 리셋해서
            }

            // 2-2. (새로운) 아군 유닛을 공격
            if (!isEngaged && currentTarget == null) // (이미 다른 아군과 싸우고 있지 않다면)
            {
                autoWalkScript.StopMoving();
                currentTarget = opponent;
                attackCoroutine = StartCoroutine(AttackRoutine());
                isEngaged = true;
                if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
            }
            return; // ★ 3. 1순위 타겟을 만났으니, 플레이어 확인 로직은 건너뜀
        }

        // 4. 부딪힌 상대가 '플레이어(PlayerMovement)'인지 (2순위 타겟)
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null)
        {
            // 5. ★ (중요) 하지만 이미 아군 유닛과 싸우고 있다면 (1순위 교전 중),
            if (isEngaged && currentTarget != null)
            {
                Debug.Log(gameObject.name + ": 아군 유닛과 교전 중. 플레이어는 무시!");
                return; // ★ 플레이어를 무시하고 아군 유닛을 계속 공격
            }

            // 6. 아무와도 안 싸우고 있을 때만 플레이어를 공격
            if (!isEngaged && playerTarget == null)
            {
                autoWalkScript.StopMoving();
                playerTarget = player.gameObject.GetComponent<PlayerStats>();
                if (playerTarget != null)
                {
                    playerAttackCoroutine = StartCoroutine(AttackPlayerRoutine());
                    isEngaged = true;
                    if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
                }
            }
        }
    }

    // (이하 나머지 코드는 동일합니다)
    #region 기존 코드 (수정 불필요)
    // ★ OnCollisionExit2D는 "플레이어 공격 멈춤" 버그를
    // ★ 수정한 최종본을 유지해야 합니다!
    private void OnCollisionExit2D(Collision2D collision)
    {
        CheckPlayerCollision(collision, false);

        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null && playerTarget != null && collision.gameObject == playerTarget.gameObject)
        {
            if (playerAttackCoroutine != null)
            {
                StopCoroutine(playerAttackCoroutine);
            }
            playerTarget = null;
            isEngaged = false;
            if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;

            if (currentTarget == null)
            {
                autoWalkScript.StartMoving();
            }
        }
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

    IEnumerator AttackRoutine() // 아군 유닛 공격
    {
        while (currentTarget != null)
        {
            currentTarget.TakeDamage(attackDamage);
            yield return new WaitForSeconds(attackInterval);
        }
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;

        // (추가) 아군 공격이 끝났을 때, 
        // 플레이어(playerTarget)와 싸우고 있지 않다면 이동 시작
        if (playerTarget == null)
        {
            autoWalkScript.StartMoving();
        }
    }

    IEnumerator AttackPlayerRoutine() // 플레이어 공격
    {
        while (playerTarget != null)
        {
            playerTarget.TakeDamage(attackDamage);
            yield return new WaitForSeconds(attackInterval);
        }
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;

        // (기존) 플레이어 공격이 끝났을 때, 
        // 다른 유닛(currentTarget)과 싸우고 있지 않다면 이동 시작
        if (currentTarget == null)
        {
            autoWalkScript.StartMoving();
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHealthBar();
        if (currentHealth <= 0) Die();
    }
    void Die()
    {
        Destroy(gameObject);
    }
    void UpdateHealthBar()
    {
        if (healthSlider != null)
            healthSlider.value = (float)currentHealth / maxHealth;
    }
    #endregion
}