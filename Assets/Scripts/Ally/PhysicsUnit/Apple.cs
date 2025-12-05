using UnityEngine;

public class Apple : MonoBehaviour
{
    [Header("폭발 설정")]
    public float explosionRadius = 2.0f; // 이 범위 안에 광역 데미지
    public int explosionDamage = 50;     // 데미지
    public LayerMask targetLayerMask;    // 공격할 대상 (Enemy 레이어)
    public GameObject explosionEffect;   // (선택) 터질 때 나올 이펙트

    private bool hasExploded = false;

    // 물리 충돌이 일어났을 때 (바닥 또는 적)
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. 이미 터졌으면 무시
        if (hasExploded) return;

        // 2. 바닥("Ground" 레이어)에 부딪혔을 때만 폭발!
        // (참고: "Ground" 레이어는 8번, 
        //  collision.gameObject.layer == 8 로도 체크 가능)
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Explode();
            hasExploded = true;
        }

        // (선택) 적 유닛에 "직격"했을 때도 터지게 할 수 있음
        // if (targetLayerMask == (targetLayerMask | (1 << collision.gameObject.layer)))
        // {
        //     Explode();
        //     hasExploded = true;
        // }
    }

    void Explode()
    {
        //Debug.Log("사과 폭발!");

        // (선택) 폭발 이펙트 생성
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        // 1. 내 주변(explosionRadius)의 "모든 적"을 스캔
        Collider2D[] hitTargets = Physics2D.OverlapCircleAll(transform.position, explosionRadius, targetLayerMask);

        // 2. 스캔한 모든 적에게 데미지 주기
        foreach (Collider2D target in hitTargets)
        {
            // (UnitStats와 StrongEnemyAI 둘 다 체크)
            UnitStats unit = target.GetComponent<UnitStats>();
            if (unit != null)
            {
                unit.TakeDamage(explosionDamage);
            }

            StrongEnemyAI strong = target.GetComponent<StrongEnemyAI>();
            if (strong != null)
            {
                strong.TakeDamage(explosionDamage);
            }
        }

        // 3. 데미지를 줬으니, 사과는 파괴
        Destroy(gameObject);
    }
}