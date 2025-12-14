using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [Header("설정")]
    public float speed = 15f;       // 화살 속도
    public int damage = 20;         // 데미지
    public float lifeTime = 3.0f;   // 수명
    public bool rotateTowardsDirection = true; // 진행 방향으로 회전할지 여부

    [Header("타겟 레이어")]
    public LayerMask targetLayers; // Player 및 AllyUnit 레이어 체크 필수!

    private StrongEnemyAI ownerBoss; // 주인님 기억

    // 초기화 함수 (발사할 때 KingSkeletonPatterns에서 호출)
    public void Initialize(StrongEnemyAI boss, Vector2 direction)
    {
        this.ownerBoss = boss;

        // 물리 엔진을 이용해 날아가게 함
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * speed;
        }

        // 화살이 날아가는 방향을 바라보게 회전
        if (rotateTowardsDirection)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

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
                // (만약 화살은 패링이 안되게 하고 싶다면 이 부분을 수정해야 함)
                ownerBoss.ApplyDamageToTargets(new Collider2D[] { other });
            }

            // 충돌 이펙트가 있다면 여기서 생성 (Instantiate)
            //Destroy(gameObject); // 화살 삭제
        }
        // (선택사항) 땅이나 벽에 닿으면 삭제
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Destroy(gameObject);
        }
    }
}