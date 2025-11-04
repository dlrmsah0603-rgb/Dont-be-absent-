using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float knockbackForce = 5f; // 넉백 힘의 크기

    private Color originalColor;
    private Rigidbody2D rb; // 물리 효과를 위한 Rigidbody2D

    void Start()
    {
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        // 이 오브젝트의 Rigidbody2D 컴포넌트를 가져옵니다.
        rb = GetComponent<Rigidbody2D>();
    }

    // TakeDamage 함수가 공격자의 Transform 정보를 받도록 수정합니다.
    public void TakeDamage(int damage, Transform attacker)
    {
        //Debug.Log("플레이어가 " + damage + " 데미지를 입었습니다.");
        UIManager.instance.ShowStatusMessage("Hit", Color.red);

        StartCoroutine(FlashEffect());
        StartCoroutine(FlashEffect());

        // 넉백 로직
        if (rb != null && attacker != null)
        {
            // 1. 넉백 방향 계산 (나의 위치 - 공격자 위치 = 공격자로부터 멀어지는 방향)
            Vector2 knockbackDirection = (transform.position - attacker.position).normalized;

            // 2. 기존 속도를 0으로 초기화하여 넉백 효과가 잘 적용되게 합니다.
            rb.linearVelocity = Vector2.zero;

            // 3. 계산된 방향으로 순간적인 힘(Impulse)을 가합니다.
            rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }
    }

    IEnumerator FlashEffect()
    {
        spriteRenderer.color = Color.gray;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }
}
