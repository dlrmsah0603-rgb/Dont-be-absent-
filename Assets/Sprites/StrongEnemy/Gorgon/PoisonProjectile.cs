// PoisonProjectile.cs (예시)
using UnityEngine;

public class PoisonProjectile : MonoBehaviour
{
    public float speed = 10f;
    public LayerMask targetLayers; // Player 체크 필수!
    private bool hit = false;

    // ★ 주인님을 기억할 변수
    private StrongEnemyAI ownerBoss;
    private Vector2 moveDirection = Vector2.left;
    private Rigidbody2D rb;

    // ★ 주인을 설정하는 함수 (GorgonPatterns에서 호출)
    public void Initialize(StrongEnemyAI boss)
    {
        Initialize(boss, Vector2.left);
    }

    public void Initialize(StrongEnemyAI boss, Vector2 direction)
    {
        this.ownerBoss = boss;
        this.moveDirection = direction == Vector2.zero ? Vector2.left : direction.normalized;
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = this.moveDirection * speed;
        }
        Destroy(gameObject, 3.0f); // 3초 후 삭제
    }

    void Update()
    {
        if (rb == null)
        {
            transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (ownerBoss == null || hit == true) return;
        // 타겟 레이어와 충돌 시
        if ((targetLayers.value & (1 << other.gameObject.layer)) > 0)
        {
            // ★ 주인님에게 처리 위임 (패링/데미지 계산)
            ownerBoss.ApplyDamageToTargets(new Collider2D[] { other });
            hit = true;
            //Destroy(gameObject); // 맞았으니 삭제
        }
    }
}