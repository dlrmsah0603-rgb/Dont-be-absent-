using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    [HideInInspector] public bool isBlockedOnRight = false;
    [HideInInspector] public bool isBlockedOnLeft = false;

    public bool canMove = true;

    private Rigidbody2D rb;
    private float moveInput;

    private bool keepGoRight = false;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // ★★★ 여기가 수정되었습니다! (Update) ★★★
    void Update()
    {
        if (keepGoRight)
        {
            moveInput = 1f;
            isBlockedOnRight = false;
            isBlockedOnLeft = false;
        }
        //게임 클리어시
        else if (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared == true)
        {
            keepGoRight = true;
        }
        // 1. (기존) canMove가 true일 때만 입력을 받습니다. (공격/패링 중 조작 방지)
        // 2. (추가) PlayerStats가 존재하고(Instance != null)
        // 3. (추가) 플레이어가 죽지 않았을(!PlayerStats.Instance.IsDead) 때만 입력을 받습니다.
        else if (canMove && PlayerStats.Instance != null && !PlayerStats.Instance.IsDead)
        {
            moveInput = Input.GetAxisRaw("Horizontal");
        }
        else
        {
            // 움직일 수 없을 때 (공격/패링/사망) 입력을 0으로 고정
            moveInput = 0;
        }
    }

    // (이하 FixedUpdate, 방향 전환 로직은 기존과 동일)
    #region 기존 코드 (수정 없음)
    void FixedUpdate()
    {
        float finalMoveInput = moveInput;

        if (moveInput > 0 && isBlockedOnRight)
        {
            finalMoveInput = 0;
        }
        if (moveInput < 0 && isBlockedOnLeft)
        {
            finalMoveInput = 0;
        }

        rb.linearVelocity = new Vector2(finalMoveInput * moveSpeed, rb.linearVelocity.y);

        if (finalMoveInput > 0)
        {
            // (참고: 원본 스프라이트가 '왼쪽'을 본다는 가정 하에)
            spriteRenderer.flipX = true;
        }
        else if (finalMoveInput < 0)
        {
            // (참고: 원본 스프라이트가 '왼쪽'을 보고 있을 때 안 뒤집음)
            spriteRenderer.flipX = false;
        }
    }
    #endregion
}