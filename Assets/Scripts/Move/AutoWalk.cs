using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AutoWalk : MonoBehaviour
{
    [Header("데이터 연결")]
    public CharacterData myData;

    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private bool isMoving = true; // 현재 움직이는 상태인지 확인하는 변수

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        FlipSprite(); // 처음 생성될 때 방향 설정

        int level = 1;
        if (myData != null)
        {
            Units units = ProgramStarter.Instance != null ? ProgramStarter.Instance.GetUnitsData() : null;
            if (units != null && units.units != null)
            {
                for (int j = 0; j < units.units.Count; j++)
                {
                    if (myData.id == units.units[j].id)
                    {
                        level = units.units[j].level;
                        break;
                    }
                }
            }
            moveSpeed = myData.moveSpeed + (0.25f * (level - 1));
        }
    }

    // 물리 업데이트는 FixedUpdate에서 처리하는 것이 안정적입니다.
    void FixedUpdate()
    {
        // isMoving 상태가 true일 때만 움직입니다.
        if (isMoving)
        {
            rb.linearVelocity = new Vector2(moveSpeed, 0f);
        }
        else
        {
            // isMoving 상태가 false이면 속도를 0으로 만들어 멈춥니다.
            rb.linearVelocity = Vector2.zero;
        }
    }

    // --- 다른 스크립트에서 호출할 함수들 ---

    // 움직임을 멈추게 하는 '스위치'
    public void StopMoving()
    {
        isMoving = false;
    }

    // 다시 움직이게 하는 '스위치'
    public void StartMoving()
    {
        isMoving = true;
    }

    void FlipSprite()
    {
        if (moveSpeed < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
}