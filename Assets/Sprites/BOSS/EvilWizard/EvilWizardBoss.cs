using System.Collections;
using UnityEngine;

public class EvilWizardPatterns : MonoBehaviour
{
    // 싱글톤으로 만들어서 쉽게 접근하게 함 (선택사항, 기존 방식 따름)
    public static EvilWizardPatterns Instance { get; private set; }

    [Header("Prefabs")]
    public GameObject shockwavePrefab;
    //public GameObject groundSmashVFX; // 쿵! 이펙트

    [Header("Animation Triggers")]
    public string animAttack1 = "doAttack1"; // 올려치기
    public string animAttack2 = "doAttack2"; // 내려치기
    public string animJump = "doJump";
    public string animFall = "doFall";
    public string animLand = "doLand";

    [Header("Jump Attack Settings")]
    public float jumpHeight = 8f; // 화면 위로 올라갈 높이
    public float jumpSpeed = 1f; // 올라가는 시간
    public float fallSpeed = 0.3f; // 내려오는 시간 (빠르게)

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // ★ StrongEnemyAI가 호출할 메인 패턴 함수
    // 보스의 정보(Transform, RB, Animator)와 플레이어 위치가 필요함
    public IEnumerator Patterns(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform playerTR)
    {
        // 패턴 랜덤 선택 (0: 점프 패턴, 1: 근접 콤보 1, 2: 근접 콤보 2)
        int patternSelect = Random.Range(0, 3);

        switch (patternSelect)
        {
            case 0: // 점프 쿵! 충격파 패턴
                yield return StartCoroutine(JumpSmashPattern(anim, bossTR, bossRB, playerTR));
                break;
            case 1: // 근접 콤보 (올려치기 -> 내려치기)
                anim.SetTrigger(animAttack1);
                yield return new WaitForSeconds(1.0f); // 애니메이션 시간 대기
                anim.SetTrigger(animAttack2);
                yield return new WaitForSeconds(1.2f);
                anim.SetTrigger(animAttack2);
                yield return new WaitForSeconds(1.2f);
                break;
            case 2: // 근접 콤보 (내려치기 -> 올려치기)
                anim.SetTrigger(animAttack2);
                yield return new WaitForSeconds(1.2f);
                anim.SetTrigger(animAttack1);
                yield return new WaitForSeconds(1.0f);
                anim.SetTrigger(animAttack2);
                yield return new WaitForSeconds(1.2f);
                anim.SetTrigger(animAttack1);
                yield return new WaitForSeconds(1.0f);
                break;
        }
    }

    // === 세부 점프 패턴 로직 ===
    IEnumerator JumpSmashPattern(Animator anim, Transform bossTR, Rigidbody2D bossRB, Transform playerTR)
    {
        // 1. 점프 시작 (물리 끄기)
        bossRB.bodyType = RigidbodyType2D.Kinematic;
        bossRB.linearVelocity = Vector2.zero;
        anim.SetTrigger(animJump);

        Vector3 startPos = bossTR.position;
        Vector3 targetTopPos = startPos + Vector3.up * jumpHeight; // 화면 밖 목표점

        float elapsed = 0f;
        while (elapsed < jumpSpeed)
        {
            bossTR.position = Vector3.Lerp(startPos, targetTopPos, elapsed / jumpSpeed);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 2. 공중 대기 및 플레이어 추적
        //yield return new WaitForSeconds(0.5f);
        //if (playerTR != null)
        //{
        //    bossTR.position = new Vector3(playerTR.position.x, bossTR.position.y, bossTR.position.z);
        //}

        // 3. 강하 시작
        anim.SetTrigger(animFall);
        Vector3 targetGroundPos = new Vector3(bossTR.position.x, startPos.y, bossTR.position.z); // 원래 바닥 높이로

        elapsed = 0f;
        while (elapsed < fallSpeed)
        {
            bossTR.position = Vector3.Lerp(targetTopPos, targetGroundPos, elapsed / fallSpeed);
            elapsed += Time.deltaTime;
            yield return null;
        }
        bossTR.position = targetGroundPos; // 위치 보정

        // 4. 착지 쿵!
        anim.SetTrigger(animLand);
        //if (groundSmashVFX != null) Instantiate(groundSmashVFX, bossTR.position, Quaternion.identity);
        if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.2f, 0.3f); // 화면 흔들림

        // 5. 충격파 3방 발사
        yield return new WaitForSeconds(0.3f); // 착지 모션 후딜

        // 플레이어 방향 확인
        float dirX = (playerTR != null && playerTR.position.x > bossTR.position.x) ? 1f : -1f;
        Quaternion shootRot = (dirX > 0) ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);

        StrongEnemyAI bossAI = bossTR.GetComponent<StrongEnemyAI>();

        for (int i = 0; i < 3; i++)
        {
            Vector3 spawnPos = bossTR.position + Vector3.down * 0.5f;
            GameObject waveObj = Instantiate(shockwavePrefab, spawnPos, shootRot);

            // ★ 수정: Initialize 호출할 때 bossAI를 같이 넘겨줍니다!
            Shockwave waveScript = waveObj.GetComponent<Shockwave>();
            if (waveScript != null && bossAI != null)
            {
                // shootRot가 0이면 오른쪽(Vector2.right), 180이면 왼쪽(Vector2.left)
                Vector2 dir = (shootRot.eulerAngles.y == 0) ? Vector2.right : Vector2.left;
                waveScript.Initialize(dir, bossAI);
            }

            yield return new WaitForSeconds(0.75f);
        }

        // 6. 패턴 종료 (물리 켜기)
        yield return new WaitForSeconds(0.5f);
        bossRB.bodyType = RigidbodyType2D.Dynamic;
    }
}