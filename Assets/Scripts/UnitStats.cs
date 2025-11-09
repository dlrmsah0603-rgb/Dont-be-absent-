using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AutoWalk))]
public class UnitStats : MonoBehaviour
{
    // ... (능력치, UI 변수는 동일) ...
    public int maxHealth = 100;
    public int attackDamage = 20;
    public float attackInterval = 1f;
    public float attackRange = 0.0f;
    public int defence = 0;
    public Slider healthSlider;

    // --- 내부 변수 ---
    private int currentHealth;
    private AutoWalk autoWalkScript;
    private UnitStats currentTarget;
    private PlayerStats playerTarget;
    private Coroutine attackCoroutine;
    private Coroutine playerAttackCoroutine;
    private bool isEngaged = false;

    // ★ 1. Rigidbody2D 변수 추가
    private Rigidbody2D rb;

    void Awake()
    {
        autoWalkScript = GetComponent<AutoWalk>();
        // ★ 2. Rigidbody2D 컴포넌트 가져오기
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isEngaged) return;

        // 적(UnitStats)과 충돌
        UnitStats opponent = collision.gameObject.GetComponent<UnitStats>();
        if (opponent != null && currentTarget == null)
        {
            autoWalkScript.StopMoving();
            currentTarget = opponent;
            attackCoroutine = StartCoroutine(AttackRoutine());
            isEngaged = true;

            // ★ 3. 물리 영향 안 받도록 Kinematic으로 변경
            if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
            return;
        }

        // 플레이어(PlayerMovement)와 충돌
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null && playerTarget == null)
        {
            // (이동 방해 로직)
            if (transform.position.x > player.transform.position.x)
                player.isBlockedOnRight = true;
            else
                player.isBlockedOnLeft = true;

            autoWalkScript.StopMoving();

            playerTarget = player.gameObject.GetComponent<PlayerStats>();
            if (playerTarget != null)
            {
                playerAttackCoroutine = StartCoroutine(AttackPlayerRoutine());
                isEngaged = true;

                // ★ 3. 물리 영향 안 받도록 Kinematic으로 변경
                if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
            }
        }
    }

    // ★ 4. 교전이 끝났을 때 다시 Dynamic으로 변경 (움직일 수 있게)
    private void OnCollisionExit2D(Collision2D collision)
    {
        // 플레이어와 충돌 종료
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.isBlockedOnRight = false;
            player.isBlockedOnLeft = false;

            if (playerTarget != null && collision.gameObject == playerTarget.gameObject)
            {
                if (playerAttackCoroutine != null) StopCoroutine(playerAttackCoroutine);
                playerTarget = null;
                isEngaged = false;
                // ★ 5. 다시 Dynamic으로 변경
                if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
                autoWalkScript.StartMoving();
            }
        }

        // 아군 유닛과 충돌 종료
        UnitStats opponent = collision.gameObject.GetComponent<UnitStats>();
        if (opponent != null)
        {
            if (currentTarget != null && collision.gameObject == currentTarget.gameObject)
            {
                if (attackCoroutine != null) StopCoroutine(attackCoroutine);
                currentTarget = null;
                isEngaged = false;
                // ★ 5. 다시 Dynamic으로 변경
                if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
                autoWalkScript.StartMoving();
            }
        }
    }

    // ★ 4. 교전이 끝났을 때 다시 Dynamic으로 변경 (움직일 수 있게)
    IEnumerator AttackRoutine() // 아군 유닛 공격
    {
        while (currentTarget != null)
        {
            // ... (공격 로직) ...
            currentTarget.TakeDamage(attackDamage);
            yield return new WaitForSeconds(attackInterval);
        }

        // 타겟이 죽음 (Die)
        isEngaged = false;
        // ★ 5. 다시 Dynamic으로 변경
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        autoWalkScript.StartMoving();
    }

    IEnumerator AttackPlayerRoutine() // 플레이어 공격
    {
        while (playerTarget != null)
        {
            // ... (공격 로직) ...
            playerTarget.TakeDamage(attackDamage);
            yield return new WaitForSeconds(attackInterval);
        }

        // 타겟이 사라짐 (범위 벗어남 등)
        isEngaged = false;
        // ★ 5. 다시 Dynamic으로 변경
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        autoWalkScript.StartMoving();
    }

    // (TakeDamage, Die, UpdateHealthBar 함수는 기존과 동일)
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
}