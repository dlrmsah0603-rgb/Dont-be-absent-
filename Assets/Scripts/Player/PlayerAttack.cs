using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [Header("연결 필요")]
    public GameObject slashEffectObject;
    public string groundObjectName = "ground";

    // ★ 1. 공격 판정 위치 (새로 추가)
    public Transform attackPoint;

    [Header("공격 설정")]
    public float jumpForce = 10f;
    public float normalAttackDuration = 0.5f;

    // ★ 2. 데미지 및 범위 (새로 추가)
    public int normalAttackDamage = 25;
    public int jumpAttackDamage = 40; // 점프 공격 데미지
    public float attackRange = 0.8f;  // 공격 범위 (반지름)
    public LayerMask enemyLayer;      // 적(Enemy) 레이어

    private Rigidbody2D rb;
    private SpriteRenderer slashEffectRenderer;
    private bool isGrounded = false;
    private bool canControl = true;

    private PlayerMovement playerMovement;
    private PlayerParry playerParry;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        playerParry = GetComponent<PlayerParry>();

        if (slashEffectObject != null)
        {
            slashEffectRenderer = slashEffectObject.GetComponent<SpriteRenderer>();
            slashEffectObject.SetActive(false);
        }

        // ★ 3. AttackPoint가 연결되었는지 확인 (새로 추가)
        if (attackPoint == null)
        {
            Debug.LogError("AttackPoint가 PlayerAttack 스크립트에 연결되지 않았습니다!");
        }
        // ★ 4. 적 레이어가 설정되었는지 확인 (새로 추가)
        if (enemyLayer.value == 0) // LayerMask가 'Nothing'이면
        {
            Debug.LogWarning("Enemy Layer가 설정되지 않았습니다. Inspector에서 설정해주세요.");
            // (참고: 기본값으로 'Default' 레이어를 감지하게 할 수도 있습니다)
        }
    }

    void Update()
    {
        if (!canControl) return;

        if (isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                StartCoroutine(NormalAttackRoutine());
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                StartCoroutine(JumpAttackRoutine()); // ★ 점프 공격도 코루틴으로 변경
            }
        }
    }

    IEnumerator NormalAttackRoutine()
    {
        Debug.Log("일반 공격! 조작 불가!");

        // 조작 잠금
        canControl = false;
        playerMovement.canMove = false;
        playerParry.SetCanParry(false);

        // 이펙트 실행
        if (slashEffectRenderer != null) slashEffectRenderer.flipY = false;
        if (slashEffectObject != null) slashEffectObject.SetActive(true);

        // ★ 5. 실제 공격 판정 (새로 추가)
        PerformAttack(normalAttackDamage);

        // 공격 애니메이션 시간만큼 대기
        yield return new WaitForSeconds(normalAttackDuration);

        Debug.Log("일반 공격 끝! 조작 가능!");

        // 조작 잠금 해제
        canControl = true;
        playerMovement.canMove = true;
        playerParry.SetCanParry(true);
    }

    // ★ 6. JumpAttack을 코루틴(IEnumerator)으로 변경
    IEnumerator JumpAttackRoutine()
    {
        Debug.Log("점프 공격! 조작 불가 상태!");

        isGrounded = false;
        canControl = false;
        playerMovement.canMove = false;
        playerParry.SetCanParry(false);

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (slashEffectRenderer != null) slashEffectRenderer.flipY = true;
        if (slashEffectObject != null) slashEffectObject.SetActive(true);

        // ★ 7. 점프 공격 판정 (새로 추가)
        // (점프 직후에 바로 판정이 들어갑니다. 타이밍을 조절하려면 yield return을 추가하세요)
        PerformAttack(jumpAttackDamage);

        // (점프 공격은 착지할 때까지 조작이 불가능해야 하므로,
        //  여기서는 조작 잠금을 해제하지 않습니다.)
        yield return null; // 코루틴 유지를 위해 최소 1프레임 대기
    }

    // ★ 8. 실제 공격 판정을 처리하는 함수 (새로 추가)
    void PerformAttack(int damage)
    {
        // 1. attackPoint의 위치를 기준으로 attackRange 반경 안의 모든 콜라이더를 감지
        //    (단, enemyLayer에 속한 콜라이더만)
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        // 2. 감지된 모든 적들에게 데미지를 줍니다.
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log(enemy.name + " 피격!");

            // 3. 적의 UnitStats 스크립트를 가져와서 TakeDamage 함수 호출
            UnitStats enemyStats = enemy.GetComponent<UnitStats>();
            if (enemyStats != null)
            {
                enemyStats.TakeDamage(damage);
            }
        }
    }

    // ★ 9. 공격 범위를 시각적으로 확인하는 Gizmo (선택 사항)
    // (이걸 추가하면 씬 뷰에서 공격 범위가 빨간 원으로 보입니다)
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }


    // --- (바닥 감지 로직은 기존과 동일) ---
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == groundObjectName)
        {
            isGrounded = true;

            if (!canControl) // 점프 공격 후 착지했다면
            {
                Debug.Log("착지! 조작 가능!");
                canControl = true;
                playerMovement.canMove = true;
                playerParry.SetCanParry(true);
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == groundObjectName)
        {
            isGrounded = false;
        }
    }
}