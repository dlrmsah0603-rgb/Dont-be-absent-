using System.Collections;
using UnityEngine;

// ★ 1. (핵심!) "UnitStats"를 상속받습니다!
public class MusicUnitAttack : UnitStats
{
    [Header("음표 힐러 설정")]
    public GameObject musicalNotePrefab; // (인스펙터에서 2단계의 음표 프리팹 연결)
    public Transform shootPoint; // (인스펙터에서 음표가 나갈 위치 연결)
    public LayerMask healLayerMask; // (인스펙터에서 Player + Ally 레이어 설정)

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
                Debug.Log(currentTargetObject.name + "가 사거리 밖으로 벗어남! 교전 중지!");
                break; // while 루프 탈출
            }

            // 2. 사거리 안이면 "음표 발사" (힐!)
            if (distance <= attackRange)
            {
                if (anim != null)
                {
                    anim.SetBool("isWalking", false);
                    anim.SetTrigger("doAttack");
                }
                Debug.Log(gameObject.name + "가 아군을 힐하기 위해 음표를 발사합니다!");

                // 3. 음표 프리팹 생성
                if (musicalNotePrefab != null && shootPoint != null)
                {
                    GameObject noteGO = Instantiate(musicalNotePrefab, shootPoint.position, shootPoint.rotation);
                    MusicalNote noteScript = noteGO.GetComponent<MusicalNote>();

                    if (noteScript != null)
                    {
                        // 4. (중요!) 음표 스크립트에 "힐량"과 "힐 대상"을 알려줌
                        // (UnitStats의 attackDamage 변수를 "힐량"으로 재활용!)
                        noteScript.healAmount = this.attackDamage;
                        noteScript.allyLayerMask = this.healLayerMask;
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