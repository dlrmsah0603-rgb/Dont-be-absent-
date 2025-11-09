using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    [HideInInspector] public bool isBlockedOnRight = false;
    [HideInInspector] public bool isBlockedOnLeft = false;

    public bool canMove = true;

    private Rigidbody2D rb;
    private float moveInput;

    // ★ 1. 스프라이트 렌더러를 담을 변수 추가
    private SpriteRenderer spriteRenderer;

    // ★ 2. Start() 대신 Awake()를 사용 (더 빠름)
    void Awake()
    // void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // ★ 3. SpriteRenderer 컴포넌트를 찾아서 변수에 저장
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (canMove)
        {
            moveInput = Input.GetAxisRaw("Horizontal");
        }
        else
        {
            moveInput = 0;
        }
    }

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

        // ★ 4. 방향 전환(flip) 로직 추가!
        //    (0보다 크면 -> 오른쪽 보기)
        if (finalMoveInput > 0)
        {
            // (참고: 원본 스프라이트가 '오른쪽'을 본다는 가정)
            spriteRenderer.flipX = true;
        }
        //    (0보다 작으면 -> 왼쪽 보기)
        else if (finalMoveInput < 0)
        {
            // (참고: 원본 스프라이트가 '오른쪽'을 보고 있을 때 뒤집음)
            spriteRenderer.flipX = false;
        }
    }
}