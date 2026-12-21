using UnityEngine;

public class LightningProjectile : MonoBehaviour
{
    public int damage = 30;
    public float speed = 20f;
    public float lifeTime = 1.0f;
    public bool isStationary = false; // true면 제자리에서 터지는 번개 (하늘에서 쾅)

    private Vector3 moveDir;
    private StrongEnemyAI ownerBoss;

    public void Initialize(StrongEnemyAI boss, Vector3 dir, bool stationary)
    {
        ownerBoss = boss;
        moveDir = dir;
        isStationary = stationary;

        // 방향에 맞춰 회전 (지그재그 공격 때 멋짐)
        if (!isStationary && dir != Vector3.zero)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (!isStationary)
        {
            transform.position += moveDir * speed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 플레이어나 아군 유닛만 타격
        int layer = collision.gameObject.layer;
        bool isPlayer = layer == LayerMask.NameToLayer("Player") || collision.GetComponent<PlayerStats>() != null;
        bool isAllyUnit = layer == LayerMask.NameToLayer("Ally") && collision.GetComponent<UnitStats>() != null;

        if (isPlayer || isAllyUnit)
        {
            // 보스 스크립트를 통해 데미지 전달 (패링 처리 등을 위해)
            if (ownerBoss != null)
            {
                ownerBoss.ApplyDamageToTargets(new Collider2D[] { collision });
            }
            Destroy(gameObject);
            // 번개는 관통하는 맛이 있으므로 Destroy 안 함 (원하시면 Destroy 넣으세요)
        }
    }
}