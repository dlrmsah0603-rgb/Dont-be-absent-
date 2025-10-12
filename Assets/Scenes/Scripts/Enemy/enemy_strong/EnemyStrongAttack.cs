using System.Collections;
using UnityEngine;

public class EnemyStrongAttack : MonoBehaviour
{
    [Header("연결 오브젝트")]
    public Transform armTransform;

    [Header("공격 각도")]
    public float defaultAngle = 45f;    // 기본 대기 자세 각도
    public float windUpAngle = 90f;     // 공격 직전 더 높이 드는 각도
    public float slamAngle = 180f;      // 내리쳤을 때의 최종 각도 (왼쪽)

    [Header("공격 속도")]
    public float windUpSpeed = 0.2f;    // 더 높이 드는 속도 (초)
    public float slamSpeed = 0.1f;      // 내리치는 속도 (초)
    public float returnSpeed = 0.3f;    // 기본 자세로 돌아오는 속도 (초)

    private Collider2D armCollider;

    void Start()
    {
        if (armTransform != null)
        {
            armCollider = armTransform.GetComponent<BoxCollider2D>();
            if (armCollider != null) armCollider.enabled = false;

            armTransform.localRotation = Quaternion.Euler(0, 0, defaultAngle);
        }
        StartCoroutine(AttackPattern());
    }

    IEnumerator AttackPattern()
    {
        while (true)
        {
            // 이 코루틴이 '더 들었다가 내리치는' 한 번의 공격 애니메이션을 실행합니다.
            yield return StartCoroutine(AttackOnce());
            yield return new WaitForSeconds(0.3f);
            yield return StartCoroutine(AttackOnce());
            yield return new WaitForSeconds(0.3f);
            yield return StartCoroutine(AttackOnce());
            yield return new WaitForSeconds(0.7f);
            yield return StartCoroutine(AttackOnce());
            yield return new WaitForSeconds(2f);
        }
    }

    // '더 들었다가 내리치는' 올바른 순서의 애니메이션
    IEnumerator AttackOnce()
    {
        Quaternion defaultRotation = Quaternion.Euler(0, 0, defaultAngle);
        Quaternion windUpRotation = Quaternion.Euler(0, 0, windUpAngle);
        Quaternion slamRotation = Quaternion.Euler(0, 0, slamAngle);

        // 1. Wind-up: 기본 각도에서 공격 준비 각도로 팔을 더 높이 듭니다.
        float elapsedTime = 0;
        while (elapsedTime < windUpSpeed)
        {
            armTransform.localRotation = Quaternion.Slerp(defaultRotation, windUpRotation, elapsedTime / windUpSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 2. Slam: 높이 든 상태에서 내리칩니다. (이때만 공격 판정)
        if (armCollider != null) armCollider.enabled = true;
        elapsedTime = 0;
        while (elapsedTime < slamSpeed)
        {
            armTransform.localRotation = Quaternion.Slerp(windUpRotation, slamRotation, elapsedTime / slamSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        if (armCollider != null) armCollider.enabled = false;

        // 3. Return: 내리친 상태에서 다시 기본 자세로 돌아옵니다.
        elapsedTime = 0;
        while (elapsedTime < returnSpeed)
        {
            armTransform.localRotation = Quaternion.Slerp(slamRotation, defaultRotation, elapsedTime / returnSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        armTransform.localRotation = defaultRotation;
    }
}