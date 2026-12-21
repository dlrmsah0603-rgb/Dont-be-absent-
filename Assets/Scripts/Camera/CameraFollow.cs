using System.Collections;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // 따라갈 대상을 담을 변수입니다. Inspector 창에서 설정합니다.
    public Transform target;

    // 카메라가 얼마나 부드럽게 따라갈지 정하는 값입니다. 숫자가 클수록 빨리 따라갑니다.
    public float smoothSpeed = 10.0f;

    public float cameraMax = 23.0f;

    private Vector3 basePosition;

    void Start()
    {
        basePosition = transform.position;
    }

    // 모든 Update 함수가 실행된 후 마지막에 호출되는 함수입니다.
    // 캐릭터의 움직임이 모두 끝난 후에 카메라를 이동시켜 떨림을 방지합니다.
    void LateUpdate()
    {
        // target이 설정되지 않았다면 함수를 종료합니다.
        if (target == null)
        {
            return;
        }

        if (UnitStats.Instance != null && UnitStats.Instance.IsBossSpawned) cameraMax = 43.0f;

        // 카메라가 따라가야 할 목표 위치를 계산합니다.
        // X축은 캐릭터의 위치를 따라가고, Y축과 Z축은 현재 카메라의 위치를 그대로 유지합니다.
        Vector3 targetPosition = new Vector3(target.position.x, 0.0f, -10.0f);
        if (0f > target.position.x) targetPosition = new Vector3(0f, 0f, -10.0f);
        if (target.position.x > cameraMax) targetPosition = new Vector3(cameraMax , 0.0f, -10.0f);

        // Vector3.Lerp를 사용해 현재 카메라 위치에서 목표 위치로 부드럽게 이동시킵니다.
        // Time.deltaTime을 곱해 컴퓨터 성능과 상관없이 일정한 속도로 움직이게 합니다.
        basePosition = Vector3.Lerp(basePosition, targetPosition, smoothSpeed * Time.deltaTime);
        Vector3 shake = CameraShake.Instance != null ? CameraShake.Instance.ShakeOffset : Vector3.zero;
        transform.position = basePosition + shake;
    }
}