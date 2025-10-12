using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // 인스펙터 창에서 이동 속도를 조절할 수 있도록 public으로 선언합니다.
    public float moveSpeed = 5f;
    // 외부(UnitStats)에서 이 변수 값을 바꿔줄 겁니다.
    [HideInInspector] public bool isBlockedOnRight = false;
    [HideInInspector] public bool isBlockedOnLeft = false;

    // 물리 효과를 제어하기 위한 Rigidbody2D 변수 선언
    private Rigidbody2D rb;

    // 키보드 입력을 저장할 변수
    private float moveInput;

    // 스크립트가 처음 실행될 때 한 번 호출됩니다.
    void Start()
    {
        // Protagonist 오브젝트에 붙어있는 Rigidbody2D 컴포넌트를 가져와 rb 변수에 할당합니다.
        rb = GetComponent<Rigidbody2D>();
    }

    // 매 프레임마다 호출됩니다.
    void Update()
    {
        // 좌우 키보드 입력을 받습니다. ("Horizontal"은 A, D키와 좌우 방향키에 기본 설정되어 있습니다.)
        // GetAxisRaw는 -1(왼쪽), 0(정지), 1(오른쪽) 값을 즉시 반환하여 반응성이 좋습니다.
        moveInput = Input.GetAxisRaw("Horizontal");
    }

    // 고정된 시간 간격으로 호출되며, 물리 계산에 사용됩니다.
    void FixedUpdate()
    {
        float finalMoveInput = moveInput;

        // 오른쪽으로 가려는데 오른쪽이 막혔다면, 입력을 0으로 만듭니다.
        if (moveInput > 0 && isBlockedOnRight)
        {
            finalMoveInput = 0;
        }
        // 왼쪽으로 가려는데 왼쪽이 막혔다면, 입력을 0으로 만듭니다.
        if (moveInput < 0 && isBlockedOnLeft)
        {
            finalMoveInput = 0;
        }

        // Rigidbody2D의 속도(velocity)를 설정하여 캐릭터를 움직입니다.
        // x축 속도는 (입력값 * 속도)로 설정하고, y축 속도는 현재 값을 유지하여 점프나 중력에 영향을 주지 않도록 합니다.
        rb.linearVelocity = new Vector2(finalMoveInput * moveSpeed, rb.linearVelocity.y);

    }
}