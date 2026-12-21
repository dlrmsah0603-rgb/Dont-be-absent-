using UnityEngine;

public class Shockwave : MonoBehaviour
{
    [Header("설정")]
    public float speed = 8f;
    public float lifeTime = 3f;

    [Header("타겟 레이어 (필수 설정!)")]
    // ★ 어떤 레이어와 충돌했을 때 보스에게 보고할지 결정 (Player 꼭 체크!)
    public LayerMask targetLayers;

    [Header("이펙트")]
    public GameObject hitVFX; // 타격 성공 시 이펙트

    // ★ 추가: 이 충격파를 쏜 보스 (주인님)
    // (public이지만 인스펙터에선 숨김, 코드로 연결할 것임)
    [HideInInspector]
    public StrongEnemyAI ownerBoss;

    private Vector2 direction;
    private bool hasHit = false; // 중복 타격 방지용

    // 초기화 함수 (이제 보스 정보도 받습니다)
    public void Initialize(Vector2 dir, StrongEnemyAI boss)
    {
        direction = dir;
        this.ownerBoss = boss; // 주인 설정

        // 방향에 따라 스프라이트 반전
        //if (direction.x < 0) transform.localScale = new Vector3(-1, 1, 1);

        Destroy(gameObject, lifeTime); // 일정 시간 후 삭제
    }

    void Update()
    {
        // 이동
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    // 충돌 감지
    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. 이미 누군가를 때렸거나, 주인이 없으면 무시
        if (hasHit || ownerBoss == null) return;

        // 2. 충돌한 물체가 타겟 레이어(예: Player)에 속하는지 비트 연산으로 확인
        if ((targetLayers.value & (1 << other.gameObject.layer)) > 0)
        {
            hasHit = true; // 타격 처리 시작

            // ★ 핵심: 충돌한 대상을 배열에 담아서 보스에게 처리를 위임!
            // (보스가 알아서 패링 체크하고 데미지 줌)
            ownerBoss.ApplyDamageToTargets(new Collider2D[] { other });

            // 3. 타격 이펙트 생성
            if (hitVFX != null)
            {
                Instantiate(hitVFX, transform.position, Quaternion.identity);
            }

            // 4. 충격파 삭제 (한 명만 때리고 사라짐)
            // 만약 관통하게 하고 싶으면 이 줄을 지우세요.
            Destroy(gameObject);
        }
    }
}