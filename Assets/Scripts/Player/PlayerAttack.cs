using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public static PlayerAttack Instance { get; private set; }

    public AudioClip attackSound;
    public AudioClip jumpAttackSound;

    [Header("연결 필요")]
    public GameObject slashEffectObject;
    public string groundObjectName = "ground";
    public Transform attackPoint;

    [Header("공격 설정")]
    public float jumpForce = 10f;
    public float normalAttackDuration = 0.5f;

    [Header("데미지 및 범위")]
    public int normalAttackDamage = 25;
    public int jumpAttackDamage = 40;
    public float attackRange = 0.8f;
    public LayerMask enemyLayer;

    private Rigidbody2D rb;
    private SpriteRenderer slashEffectRenderer;
    private bool isGrounded = false;
    private bool canControl = true;

    private PlayerMovement playerMovement;
    private PlayerParry playerParry;
    private SpriteRenderer playerSpriteRenderer;
    private Vector3 attackPointOriginalLocalPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        playerParry = GetComponent<PlayerParry>();
        playerSpriteRenderer = GetComponent<SpriteRenderer>();

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // 중복 방지
        }

        if (slashEffectObject != null)
        {
            slashEffectRenderer = slashEffectObject.GetComponent<SpriteRenderer>();
            slashEffectObject.SetActive(false);
        }

        if (attackPoint == null)
        {
            Debug.LogError("AttackPoint가 PlayerAttack 스크립트에 연결되지 않았습니다!");
        }
        else
        {
            attackPointOriginalLocalPos = attackPoint.localPosition;
        }

        if (enemyLayer.value == 0)
        {
            Debug.LogWarning("Enemy Layer가 설정되지 않았습니다. Inspector에서 설정해주세요.");
        }
    }

    void Update()
    {
        // ★ 1. (새로 추가!) 죽었으면 아무것도 못하게 즉시 리턴!
        if (PlayerStats.Instance != null && PlayerStats.Instance.IsDead == true)
        {
            canControl = false;
            return;
        }

        if (!canControl) return;

        if (false && isGrounded && PlayerStats.Instance.IsDead == false) //기능 제거
        {
            if (Input.GetKey(KeyCode.S))
            {
                AudioSource.PlayClipAtPoint(attackSound, transform.position, 3.0f);
                StartCoroutine(NormalAttackRoutine());
            }
            else if (Input.GetKey(KeyCode.W))
            {
                AudioSource.PlayClipAtPoint(jumpAttackSound, transform.position, 2.0f);
                StartCoroutine(JumpAttackRoutine());
            }
        }
    }

    // ★★★ 여기가 수정되었습니다! (PerformAttack) ★★★
    public bool PerformAttack(int damage, StrongEnemyAI checkTarget = null)
    {
        SetAttackDirection();
        bool hitSpecificTarget = false;

        // 1. Enemy Layer에 속한 모든 콜라이더를 감지
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        float atk = GameManager.Instance != null ? GameManager.Instance.playerSkillStat.atk : 0f;
        int finalDamage = Mathf.RoundToInt(damage * (1.0F + atk * 0.01F));

        // 2. 감지된 모든 적들에게 데미지
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log(enemy.name + " 피격!");

            // 3. 적의 UnitStats 스크립트를 가져와서 TakeDamage 함수 호출
            UnitStats enemyStats = enemy.GetComponent<UnitStats>();
            if (enemyStats != null)
            {
                enemyStats.TakeDamage(finalDamage);
            }

            // ★ 4. (새로 추가) 적의 StrongEnemyAI 스크립트도 가져와서 TakeDamage 함수 호출
            StrongEnemyAI strongEnemyStats = enemy.GetComponent<StrongEnemyAI>();
            if (strongEnemyStats != null)
            {
                strongEnemyStats.TakeDamage(finalDamage);
                if (checkTarget != null && strongEnemyStats == checkTarget)
                    hitSpecificTarget = true;
            }
        }

        return hitSpecificTarget;
    }

    // (이하 나머지 코드는 동일합니다)
    #region 기존 코드 (수정 없음)
    void SetAttackDirection()
    {
        bool isPlayerFlipped = playerSpriteRenderer.flipX;

        if (slashEffectRenderer != null)
        {
            slashEffectRenderer.flipX = !isPlayerFlipped; // (이펙트 반전 로직)
        }

        if (attackPoint != null)
        {
            if (isPlayerFlipped) // 오른쪽을 보고 있을 때 (flipX = true)
            {
                attackPoint.localPosition = new Vector3(Mathf.Abs(attackPointOriginalLocalPos.x),
                                                        attackPointOriginalLocalPos.y,
                                                        attackPointOriginalLocalPos.z);
            }
            else // 왼쪽을 보고 있을 때 (flipX = false)
            {
                attackPoint.localPosition = new Vector3(-Mathf.Abs(attackPointOriginalLocalPos.x),
                                                        attackPointOriginalLocalPos.y,
                                                        attackPointOriginalLocalPos.z);
            }
        }
    }

    IEnumerator NormalAttackRoutine()
    {
        Debug.Log("일반 공격! 조작 불가!");

        canControl = false;
        playerMovement.canMove = false;
        playerParry.SetCanParry(false);

        SetAttackDirection();

        if (slashEffectRenderer != null) slashEffectRenderer.flipY = false;
        if (slashEffectObject != null) slashEffectObject.SetActive(true);

        PerformAttack(normalAttackDamage);
        yield return new WaitForSeconds(normalAttackDuration);

        Debug.Log("일반 공격 끝! 조작 가능!");

        canControl = true;
        playerMovement.canMove = true;
        playerParry.SetCanParry(true);
    }

    IEnumerator JumpAttackRoutine()
    {
        Debug.Log("점프 공격! 조작 불가 상태!");

        isGrounded = false;
        canControl = false;
        playerMovement.canMove = false;
        playerParry.SetCanParry(false);

        SetAttackDirection();

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (slashEffectRenderer != null) slashEffectRenderer.flipY = true;
        if (slashEffectObject != null) slashEffectObject.SetActive(true);

        PerformAttack(jumpAttackDamage);
        yield return null;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == groundObjectName)
        {
            isGrounded = true;
            if (!canControl && (PlayerStats.Instance == null || !PlayerStats.Instance.IsDead))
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
    #endregion
}