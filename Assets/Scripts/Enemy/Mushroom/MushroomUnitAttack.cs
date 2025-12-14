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
            // ★ 1. (중요!) 타겟이 "어그로 범위" 밖으로 나갔는지 검사
            if (distance > attackRange)
            {
                //Debug.Log(currentTargetObject.name + "가 어그로 범위 밖으로 벗어남! 교전 중지!");
                break; // while 루프 탈출
            }

            // ★ 2. 타겟이 "공격 사거리" 안에 있는지 검사
            if (distance <= attackRange)
            {
                if (anim != null)
                {
                    anim.SetTrigger("doAttack");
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
            else
            {
                // (사거리 밖, 어그로 범위 안 -> 대기)
                // (이때 autoWalkScript.StartMoving()을 호출하면 타겟을 쫓아갈 수도 있음!)
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

        // (기즈모도 내 위치 기준으로 그려지도록 확인)
        void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // ★ 내 위치 기준 원 그리기
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}