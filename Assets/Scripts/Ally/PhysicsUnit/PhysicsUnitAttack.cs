using System.Collections;
using UnityEngine;

// ★ 1. (핵심!) MonoBehaviour가 아니라 "UnitStats"를 상속받습니다!
public class PhysicsUnitAttack : UnitStats
{
    [Header("사과 폭탄 설정")]
    public GameObject applePrefab; // (인스펙터에서 1단계의 사과 프리팹 연결)
    public float spawnHeightOffset = 5.0f; // 타겟 머리 위 5유닛 높이에서 소환

    // ★ 2. (핵심!) 부모(UnitStats)의 AttackRoutine을 "override"(덮어쓰기)합니다!
    override protected IEnumerator AttackRoutine()
    {
        // (UnitStats의 AttackRoutine은 무시되고, 이 코드가 대신 실행됩니다)

        while (currentTargetObject != null)
        {
            // 1. 사거리(attackRange) 안에 있는지 검사
            float distance = Mathf.Abs(transform.position.x - currentTargetObject.transform.position.x);
            if (distance > attackRange)
            {
                //Debug.Log(currentTargetObject.name + "가 사거리 밖으로 벗어남! 교전 중지!");
                break; // while 루프 탈출
            }

            // 2. 사거리 안이면 "사과 소환" 공격!
            if (distance <= attackRange)
            {
                if (anim != null)
                {
                    anim.SetBool("isWalking", false);
                    anim.SetTrigger("doAttack");
                }
                //Debug.Log(gameObject.name + "가 " + currentTargetObject.name + "에게 사과를 떨어뜨립니다!");

                // 3. 타겟의 머리 위 위치 계산
                Vector3 spawnPos = currentTargetObject.transform.position;
                spawnPos.y += spawnHeightOffset;

                // 4. 사과 프리팹 생성
                if (applePrefab != null)
                {
                    GameObject appleGO = Instantiate(applePrefab, spawnPos, Quaternion.identity);
                    Apple appleScript = appleGO.GetComponent<Apple>();
                    if (appleScript != null)
                    {
                        appleScript.explosionDamage = this.attackDamage;
                    }
                }
            }

            // 5. 공격 간격(attackInterval)만큼 대기
            yield return new WaitForSeconds(attackInterval);
        }

        // 6. (교전 종료 로직 - 부모와 동일)
        currentTargetObject = null;
        isEngaged = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        autoWalkScript.StartMoving();
        if (anim != null) anim.SetBool("isWalking", true);
    }
}