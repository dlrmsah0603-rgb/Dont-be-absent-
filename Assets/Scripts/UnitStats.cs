using System.Collections;
using UnityEngine;
using UnityEngine.UI; // UI 관련 기능을 사용하려면 이 줄을 꼭 추가해야 합니다!

[RequireComponent(typeof(AutoWalk))]
public class UnitStats : MonoBehaviour
{
    // --- 유닛 능력치 ---
    public int maxHealth = 100;
    public int attackDamage = 20;
    public float attackInterval = 1f;
    public float attackRange = 0.0f;
    public int defence = 0;

    // --- UI 연결 ---
    public Slider healthSlider; // 체력 바 슬라이더를 연결할 변수

    // --- 내부 변수 ---
    private int currentHealth;
    private AutoWalk autoWalkScript;
    private UnitStats currentTarget;
    private PlayerStats playerTarget; // ★ 플레이어 타겟 변수 추가 ★
    private Coroutine attackCoroutine;
    private Coroutine playerAttackCoroutine; // ★ 플레이어 공격 코루틴 변수 추가 ★

    void Awake()
    {
        autoWalkScript = GetComponent<AutoWalk>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        // 체력 바의 값을 100%로 초기화 (1)
        UpdateHealthBar();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // (기존 UnitStats 공격 로직은 그대로 둠)
        UnitStats opponent = collision.gameObject.GetComponent<UnitStats>();
        if (opponent != null && currentTarget == null)
        {
            autoWalkScript.StopMoving();
            currentTarget = opponent;
            attackCoroutine = StartCoroutine(AttackRoutine());
        }

        // 충돌한 상대가 플레이어인지 확인
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null && playerTarget == null) // ★ playerTarget이 비어있을 때만 실행
        {
            // (기존 이동 방해 로직은 그대로 둠)
            if (transform.position.x > player.transform.position.x)
                player.isBlockedOnRight = true;
            else
                player.isBlockedOnLeft = true;

            autoWalkScript.StopMoving();

            // ★ 플레이어 공격 로직 추가 ★
            playerTarget = player.gameObject.GetComponent<PlayerStats>();
            if (playerTarget != null)
            {
                // 플레이어 공격 코루틴 시작
                playerAttackCoroutine = StartCoroutine(AttackPlayerRoutine());
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // 충돌에서 벗어난 상대가 플레이어라면, 막았던 것을 풀어줌
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.isBlockedOnRight = false;
            player.isBlockedOnLeft = false;

            // ★ 플레이어 공격 중지 로직 추가 ★
            if (playerTarget != null)
            {
                if (playerAttackCoroutine != null)
                {
                    StopCoroutine(playerAttackCoroutine); // 코루틴 중지
                }
                playerTarget = null; // 타겟 해제
            }

            // 만약 내가 (다른 적을) 공격 중인 상대가 없다면 다시 움직임
            if (currentTarget == null)
            {
                autoWalkScript.StartMoving();
            }
        }
    }

    // 공격을 처리하는 코루틴
    IEnumerator AttackRoutine()
    {
        // 타겟이 살아있는 동안 계속 반복합니다.
        while (currentTarget != null)
        {
            Debug.Log(gameObject.name + " attacks " + currentTarget.name);
            currentTarget.TakeDamage(attackDamage);

            // attackInterval 만큼 기다립니다. (예: 1초)
            yield return new WaitForSeconds(attackInterval);
        }

        // 타겟이 죽어서 while문이 끝나면, 다시 움직이기 시작합니다.
        autoWalkScript.StartMoving();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHealthBar(); // 체력이 변할 때마다 체력 바 업데이트

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 사망 처리 함수
    void Die()
    {
        Destroy(gameObject);
    }

    // 체력 바 UI를 업데이트하는 함수
    void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            // 현재 체력의 비율을 계산하여 슬라이더 값에 적용
            // (float)을 붙여서 정수 나눗셈이 되는 것을 방지
            healthSlider.value = (float)currentHealth / maxHealth;
        }
    }

    // ★ 플레이어 공격을 처리하는 코루틴 (새로 추가) ★
    IEnumerator AttackPlayerRoutine()
    {
        // 타겟(플레이어)이 존재하는 동안 계속 반복
        while (playerTarget != null)
        {
            Debug.Log(gameObject.name + " attacks " + playerTarget.name);
            // 플레이어의 TakeDamage 함수 호출
            playerTarget.TakeDamage(attackDamage);

            // attackInterval 만큼 기다립니다.
            yield return new WaitForSeconds(attackInterval);
        }

        // 타겟이 널이 되면(충돌에서 벗어나면), 다시 움직이기 시작
        // (단, 다른 적을 공격하고 있지 않을 때)
        if (currentTarget == null)
        {
            autoWalkScript.StartMoving();
        }
    }
}