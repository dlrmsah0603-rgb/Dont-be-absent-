using UnityEngine;
using UnityEngine.UI; // Slider를 사용하기 위해 필수!

public class TowerHealth : MonoBehaviour
{
    public int maxHealth = 2000;
    private int currentHealth;

    // (선택 사항) 타워의 체력 바 UI
    public Slider healthSlider;

    void Start()
    {
        currentHealth = maxHealth;

        // (선택 사항) 체력 바 UI 초기화
        if (healthSlider != null)
        {
            healthSlider.maxValue = 1f;
            healthSlider.value = 1f;
        }
    }

    // 플레이어와 유닛들이 이 함수를 호출할 겁니다.
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // (선택 사항) 체력 바 UI 업데이트
        if (healthSlider != null)
        {
            healthSlider.value = (float)currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + "가 파괴되었습니다!");
        // 여기에 타워 파괴 시 폭발 이펙트 등을 추가할 수 있습니다.
        Destroy(gameObject);
    }
}