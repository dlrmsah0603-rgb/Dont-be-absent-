using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }
    public Vector3 ShakeOffset { get; private set; } = Vector3.zero;

    private Vector3 originalPos;
    private Camera cam; // 카메라 컴포넌트
    private float originalOrthoSize; // 원래 카메라 줌 값 저장
    private Coroutine shakeCoroutine;
    private bool hasCameraFollow;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        cam = GetComponent<Camera>(); // 카메라 컴포넌트 가져오기
        hasCameraFollow = GetComponent<CameraFollow>() != null;
        if (cam != null)
        {
            originalOrthoSize = cam.orthographicSize; // 원래 줌 값 저장
        }
    }

    // (예: duration = 0.2f, magnitude = 0.1f, zoomAmount = 0.5f)
    // zoomAmount는 원래 orthographicSize에서 얼마만큼 줄어들지 (줌인)
    public void Shake(float duration, float magnitude, float zoomAmount = 0.5f) // zoomAmount 기본값 0
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
            ShakeOffset = Vector3.zero;
            if (!hasCameraFollow)
                transform.localPosition = originalPos;
            if (cam != null)
                cam.orthographicSize = originalOrthoSize;
        }
        shakeCoroutine = StartCoroutine(DoShake(duration, magnitude, zoomAmount));
    }

    IEnumerator DoShake(float duration, float magnitude, float zoomAmount)
    {
        float elapsed = 0.0f;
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
            ShakeOffset = new Vector3(x, y, 0f);
            if (!hasCameraFollow)
            {
                transform.localPosition = originalPos + ShakeOffset;
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        // 끝났을 때 원래 위치/줌으로 복구
        ShakeOffset = Vector3.zero;
        if (!hasCameraFollow)
        {
            transform.localPosition = originalPos;
        }
        if (cam != null)
        {
            cam.orthographicSize = originalOrthoSize; // ★ 팍! 줌 아웃 (원상복구)
        }
        shakeCoroutine = null;
    }
}