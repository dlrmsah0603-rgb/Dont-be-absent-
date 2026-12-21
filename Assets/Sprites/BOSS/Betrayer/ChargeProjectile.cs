using UnityEngine;

public class ChargeProjectile : MonoBehaviour
{
    [Header("설정")]
    public float speed = 12f;      // 날아가는 속도
    public int damage = 30;        // 데미지
    public float lifeTime = 0.5f;  // 투사체 수명

    [Header("타겟 레이어")]
    public LayerMask targetLayers; // Player 레이어 체크 필수!

    private StrongEnemyAI ownerBoss; // 주인님 기억

    // 초기화 함수 (발사할 때 호출)
    public void Initialize(StrongEnemyAI boss, Vector2 direction)
    {
        this.ownerBoss = boss;
        // 방향 설정 및 발사
        if (direction != Vector2.zero)
            transform.right = direction; // 투사체의 오른쪽을 진행 방향으로 맞춤
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifeTime); // 일정 시간 후 자동 삭제
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 설정된 타겟 레이어와 충돌했는지 확인
        if ((targetLayers.value & (1 << other.gameObject.layer)) > 0)
        {
            // 보스에게 데미지/패링 처리 위임
            if (ownerBoss != null)
            {
                ownerBoss.ApplyDamageToTargets(new Collider2D[] { other });
            }
            // 충돌 이펙트(폭발 등)가 있다면 여기서 Instantiate 하세요.
            //Destroy(gameObject); // 충돌 후 삭제
        }
        // (선택사항) 땅이나 벽에 닿으면 삭제
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            //Destroy(gameObject);
        }
    }
}