using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AutoWalk))]
public class UnitStats : MonoBehaviour
{
    public static UnitStats Instance { get; private set; }

    // (능력치, UI 변수는 동일)
    public int maxHealth = 100;
    public int attackDamage = 20;
    public float attackInterval = 1f;
    public int defence = 0;
    public Slider healthSlider;

    public bool IsTower = false;
    public CanvasGroup gameClearPanelCanvasGroup;
    public bool IsGameCleared { get; private set; } = false;

    // --- 내부 변수 ---
    private int currentHealth;
    private AutoWalk autoWalkScript;
    private Rigidbody2D rb;
    private bool isEngaged = false;

    // ★ 1. 타겟 변수들을 하나로 통합 (이게 더 깔끔해요!)
    private GameObject currentTargetObject;
    private Coroutine attackCoroutine;
    // private UnitStats currentTarget; // (삭제)
    // private PlayerStats playerTarget; // (삭제)
    // private Coroutine playerAttackCoroutine; // (삭제)

    void Awake()
    {
        if (IsTower) // 내가 타워일 경우에만
        {
            if (Instance == null) // 아직 등록된 타워(Instance)가 없으면
            {
                Instance = this; // 나를 Instance로 등록
            }
            else
            {
                return; // 파괴했으니, 아래의 GetComponent 로직은 실행할 필요 없음
            }
        }
        else if (UnitStats.Instance.IsGameCleared == true)
        {
            Destroy(gameObject);
        }


        autoWalkScript = GetComponent<AutoWalk>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (gameClearPanelCanvasGroup != null)
        {
            gameClearPanelCanvasGroup.alpha = 0;
            gameClearPanelCanvasGroup.interactable = false;
            gameClearPanelCanvasGroup.blocksRaycasts = false;
        }

        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    // ★★★ 여기가 수정되었습니다! (OnCollisionEnter2D) ★★★
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. (플레이어 길막은 항상 확인)
        CheckPlayerCollision(collision, true);

        // 2. 부딪힌 상대가 '적 유닛(UnitStats)'인지 (1순위 타겟)
        UnitStats opponentUnit = collision.gameObject.GetComponent<UnitStats>();
        if (opponentUnit != null)
        {
            // 만약 지금 플레이어를 때리고 있었다면, 중지
            if (isEngaged && currentTargetObject != null && currentTargetObject.GetComponent<PlayerStats>() != null)
            {
                Debug.Log(gameObject.name + ": 플레이어 공격 중단! 1순위 [유닛]으로 타겟 변경!");
                if (attackCoroutine != null) StopCoroutine(attackCoroutine);
                currentTargetObject = null;
                isEngaged = false; // 교전 상태 리셋
            }

            // (새로운) 1순위 유닛을 공격
            if (!isEngaged && currentTargetObject == null)
            {
                autoWalkScript.StopMoving();
                currentTargetObject = collision.gameObject; // ★ 타겟을 GameObject로 저장
                attackCoroutine = StartCoroutine(AttackRoutine());
                isEngaged = true;
                if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
            }
            return; // ★ 1순위 타겟을 만났으니 종료
        }

        // 3. 부딪힌 상대가 '스트롱 에네미(StrongEnemyAI)'인지 (2-A순위 타겟)
        StrongEnemyAI opponentStrong = collision.gameObject.GetComponent<StrongEnemyAI>();
        if (opponentStrong != null)
        {
            // (플레이어 공격 중단 로직은 위와 동일)
            if (isEngaged && currentTargetObject != null && currentTargetObject.GetComponent<PlayerStats>() != null)
            {
                Debug.Log(gameObject.name + ": 플레이어 공격 중단! 2순위 [스트롱]으로 타겟 변경!");
                if (attackCoroutine != null) StopCoroutine(attackCoroutine);
                currentTargetObject = null;
                isEngaged = false;
            }

            if (!isEngaged && currentTargetObject == null)
            {
                autoWalkScript.StopMoving();
                currentTargetObject = collision.gameObject; // ★ 타겟을 GameObject로 저장
                attackCoroutine = StartCoroutine(AttackRoutine());
                isEngaged = true;
                if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
            }
            return; // ★ 2순위 타겟을 만났으니 종료
        }


        // 4. 부딪힌 상대가 '플레이어(PlayerMovement)'인지 (2-B순위 또는 3순위 타겟)
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null)
        {
            // 5. (중요) 하지만 이미 (1순위인) 적과 싸우고 있다면,
            if (isEngaged && currentTargetObject != null)
            {
                Debug.Log(gameObject.name + ": 적과 교전 중. 플레이어는 무시!");
                return; // ★ 플레이어를 무시하고 적을 계속 공격
            }

            // 6. 아무와도 안 싸우고 있을 때만 플레이어를 공격
            if (!isEngaged && currentTargetObject == null)
            {
                autoWalkScript.StopMoving();
                currentTargetObject = collision.gameObject; // ★ 타겟을 GameObject로 저장
                attackCoroutine = StartCoroutine(AttackRoutine());
                isEngaged = true;
                if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
            }
        }
    }

    // ★ 3. OnCollisionExit2D 수정 (타겟이 플레이어일 때만 멈춤)
    private void OnCollisionExit2D(Collision2D collision)
    {
        CheckPlayerCollision(collision, false); // 플레이어 길막 해제

        // 2. 만약 충돌이 끝난 상대가 '플레이어'이고,
        //    그 플레이어가 '나의 공격 대상'이었다면
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player != null && currentTargetObject != null && collision.gameObject == currentTargetObject)
        {
            // 3. 플레이어 공격 코루틴을 중지
            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
            }
            currentTargetObject = null; // 타겟 해제
            isEngaged = false;   // 교전 상태 해제
            if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
            autoWalkScript.StartMoving();
        }
        // (UnitStats, StrongEnemy는 튕겨나가도 멈추지 않음 -> Die()에서 멈춤)
    }

    // ★ 4. AttackRoutine 수정 (통합된 공격 로직)
    IEnumerator AttackRoutine()
    {
        // 타겟이 살아있는 동안
        while (currentTargetObject != null)
        {
            // (타겟에서 다시 스크립트를 찾아도 됨)
            PlayerStats player = currentTargetObject.GetComponent<PlayerStats>();
            UnitStats unit = currentTargetObject.GetComponent<UnitStats>();
            StrongEnemyAI strong = currentTargetObject.GetComponent<StrongEnemyAI>();

            if (player != null)
            {
                player.TakeDamage(attackDamage);
            }
            else if (unit != null)
            {
                unit.TakeDamage(attackDamage);
            }
            else if (strong != null)
            {
                strong.TakeDamage(attackDamage);
            }
            else
            {
                // 공격할 대상이 스크립트를 잃었거나 파괴됨
                break; // while 루프 탈출
            }

            yield return new WaitForSeconds(attackInterval);
        }

        // ★ 5. 타겟이 죽음 (Die -> Destroy -> null이 됨)
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        autoWalkScript.StartMoving();
    }

    // (AttackPlayerRoutine은 AttackRoutine으로 통합되었으므로 삭제!)

    // (이하 함수들은 기존과 동일)
    #region 기존 함수들 (수정 없음)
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

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateHealthBar();
        if (currentHealth <= 0) Die();
    }
    void Die()
    {
        //타워일시 게임 클리어
        if (IsTower == true)
        {
            Debug.Log("게임 클리어!");
            IsGameCleared = true;
            GetComponent<Collider2D>().enabled = false;
            if (gameClearPanelCanvasGroup != null)
                StartCoroutine(FadeInGameClearPanel());
        }
        else
            Destroy(gameObject);
    }
    IEnumerator FadeInGameClearPanel()
    {
        // 패널을 켜고, 클릭 가능하게 만듦
        gameClearPanelCanvasGroup.interactable = true;
        gameClearPanelCanvasGroup.blocksRaycasts = true;
        gameClearPanelCanvasGroup.alpha = 1;
        return null;
    }
    void UpdateHealthBar()
    {
        if (healthSlider != null)
            healthSlider.value = (float)currentHealth / maxHealth;
    }
    #endregion
}