using UnityEngine;

public class LaserSpell : MonoBehaviour
{
    [Header("스펠 설정")]
    // public int damage = 30; // (삭제: 데미지는 보스 스탯을 따라감)
    public Vector2 hitBoxSize = new Vector2(1.0f, 5.0f);
    public LayerMask targetLayers;
    public float lifeTime = 2.0f;

    [Header("이펙트")]
    public GameObject hitEffect;

    // ★ (새로 추가) 이 스펠을 쏜 보스 (주인님)
    public StrongEnemyAI ownerBoss;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // 애니메이션 이벤트에서 호출
    public void DealSpellDamage()
    {
        // ★ 1. (수정!) 히트박스도 내 회전값(transform.eulerAngles.z)만큼 돌려서 검사!
        // (기존: 0f -> 수정: transform.eulerAngles.z)
        Collider2D[] hitTargets = Physics2D.OverlapBoxAll(transform.position, hitBoxSize, transform.eulerAngles.z, targetLayers);

        // ★ 2. (중요) 스펠의 주인을 못 찾으면(null이면) 스스로 처리하거나 무시
        // (보스한테 위임하는 방식이라면 ownerBoss가 있어야 함)
        if (ownerBoss != null && hitTargets.Length > 0)
        {
            ownerBoss.ApplyDamageToTargets(hitTargets);

            foreach (var target in hitTargets)
            {
                if (hitEffect != null)
                    Instantiate(hitEffect, target.transform.position, Quaternion.identity);
            }
        }
        // (만약 보스 없이 혼자 작동하는 스펠이라면, 여기서 직접 데미지 주는 로직 추가 가능)
    }

    // ★ 3. (수정!) 기즈모도 회전시켜서 보여주기 (디버그용)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        // 기즈모 행렬을 내 위치/회전/크기에 맞춤
        Matrix4x4 rotationMatrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
        Gizmos.matrix = rotationMatrix;

        // (이제 0,0,0 기준으로 그려도 알아서 회전되어 보임)
        Gizmos.DrawWireCube(Vector3.zero, hitBoxSize);
    }
}