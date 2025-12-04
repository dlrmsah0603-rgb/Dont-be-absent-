using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }
    private Vector3 originalPos;
    private Camera cam; // 카메라 컴포넌트

    private float originalOrthoSize; // 원래 카메라 줌 값 저장

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        cam = GetComponent<Camera>(); // 카메라 컴포넌트 가져오기
        if (cam != null)
        {
            originalOrthoSize = cam.orthographicSize; // 원래 줌 값 저장
        }
    }

    // (예: duration = 0.2f, magnitude = 0.1f, zoomAmount = 0.5f)
    // zoomAmount는 원래 orthographicSize에서 얼마만큼 줄어들지 (줌인)
    public void Shake(float duration, float magnitude, float zoomAmount = 0.5f) // zoomAmount 기본값 0
    {
        StartCoroutine(DoShake(duration, magnitude, zoomAmount));
    }
    IEnumerator DoShake(float duration, float magnitude, float zoomAmount)
    {
        float elapsed = 0.0f; Debug.Log("카메라 쉐이크 코루틴안까지는 들어옴");
        originalPos = transform.localPosition;

        // ★ 1. (수정) 줌 값을 "미리" 설정 (예: 줌인 기준)
        float targetOrthoSize = originalOrthoSize - zoomAmount;
        if (targetOrthoSize < 1f) targetOrthoSize = 1f;

        if (cam != null && zoomAmount != 0)
        {
            cam.orthographicSize = targetOrthoSize; // ★ 팍! 줌인
        }

        while (elapsed < duration)
        {
            // 흔들기
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 끝났을 때 원래 위치/줌으로 복구
        transform.localPosition = originalPos;
        if (cam != null)
        {
            cam.orthographicSize = originalOrthoSize; // ★ 팍! 줌 아웃 (원상복구)
        }
    }
}