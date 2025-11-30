// PoisonProjectile.cs (예시)
using UnityEngine;

public class PoisonProjectile : MonoBehaviour
{
    public float speed = 10f;
    public LayerMask targetLayers; // Player 체크 필수!
    private bool hit = false;

    // ★ 주인님을 기억할 변수
    private StrongEnemyAI ownerBoss;

    // ★ 주인을 설정하는 함수 (GorgonPatterns에서 호출)
    public void Initialize(StrongEnemyAI boss)
    {
        this.ownerBoss = boss;
        Destroy(gameObject, 3.0f); // 3초 후 삭제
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