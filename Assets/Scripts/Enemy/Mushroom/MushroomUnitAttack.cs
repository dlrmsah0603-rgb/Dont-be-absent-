using System.Collections;
using UnityEngine;

// ★ 1. UnitStats 상속!
public class MushroomUnitAttack : UnitStats
{
    [Header("버섯 광역 공격 설정")]
    public float explosionRadius = 2.0f; // 공격 범위 (이 범위 안의 모든 적 피격)
    public GameObject sporeEffectPrefab; // (선택) 포자 터지는 이펙트 프리팹

    // ★ 2. AttackRoutine 덮어쓰기 (Override)
    override protected IEnumerator AttackRoutine()
    {
        while (currentTargetObject != null)
        {
            float distance = Mathf.Abs(transform.position.x - currentTargetObject.transform.position.x);

            if (distance > attackRange)
            {
                Debug.Log(currentTargetObject.name + "가 사거리 밖으로 벗어남!");
                break;
            }

            if (distance <= attackRange)
            {
                Debug.Log("버섯이 제자리에서 포자를 터뜨립니다!");

                // ★ 1. (수정!) 이펙트를 "내 위치(transform.position)"에 생성!
                if (sporeEffectPrefab != null)
                {
                    Instantiate(sporeEffectPrefab, transform.position, Quaternion.identity);
                }

                // ★ 2. (수정!) 공격 판정도 "내 위치(transform.position)"를 중심으로 검사!
                Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, explosionRadius, enemyLayerMask);

                foreach (Collider2D enemy in hitEnemies)
                {
                    PlayerStats player = enemy.GetComponent<PlayerStats>();
                    UnitStats unit = enemy.GetComponent<UnitStats>();
                    StrongEnemyAI strong = enemy.GetComponent<StrongEnemyAI>();

                    if (player != null) { player.TakeDamage(attackDamage, transform); }
                    else if (unit != null) { unit.TakeDamage(attackDamage); }
                    else if (strong != null) { strong.TakeDamage(attackDamage); }
                }
            }

            yield return new WaitForSeconds(attackInterval);
        }

        currentTargetObject = null;
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        autoWalkScript.StartMoving();
    }

    // (기즈모도 내 위치 기준으로 그려지도록 확인)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // ★ 내 위치 기준 원 그리기
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}