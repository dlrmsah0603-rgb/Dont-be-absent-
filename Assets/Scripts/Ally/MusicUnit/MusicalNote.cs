using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MusicalNote : MonoBehaviour
{
    // ★ 1. 이 변수들은 MusicUnitAttack 스크립트가 채워줄 거예요!
    public int healAmount;
    public LayerMask allyLayerMask; // 힐을 받을 아군 레이어 (Player + Ally)
    public float moveSpeed = 5f;
    public float lifetime = 3f; // 3초 뒤에 사라짐

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // 중력 0
    }

    void Start()
    {
        // 2. 오른쪽(transform.right)으로 발사! (방향은 프리팹 회전으로 조절)
        rb.linearVelocity = transform.right * moveSpeed;

        // 3. 3초 뒤에 자동 파괴
        Destroy(gameObject, lifetime);
    }

    // 4. (중요!) 'Is Trigger'가 켜진 콜라이더와 부딪혔을 때
    void OnTriggerEnter2D(Collider2D other)
    {
        if (PlayerStats.Instance.IsDead == true) return;

        // 5. 부딪힌 녀석이 'allyLayerMask' (Player 또는 Ally)에 속하는지 확인
        if (allyLayerMask == (allyLayerMask | (1 << other.gameObject.layer)))
        {
            // 6. 힐 주기!
            PlayerStats player = other.GetComponent<PlayerStats>();
            if (player != null)
            {
                Debug.Log("음표가 플레이어를 힐했습니다!");
                player.Heal(healAmount); // PlayerStats의 Heal() 호출
            }

            UnitStats unit = other.GetComponent<UnitStats>();
            if (unit != null)
            {
                Debug.Log("음표가 아군 유닛을 힐했습니다!");
                unit.Heal(healAmount); // UnitStats의 Heal() 호출
            }

            // (선택) 힐 이펙트 생성
            // Instantiate(healEffectPrefab, other.transform.position, Quaternion.identity);

            // (★참고: "모든" 아군을 힐해야 하니, 여기선 Destroy(gameObject)를 안 해요!)
        }
    }
}