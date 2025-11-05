using UnityEngine;

public class EnemyArm : MonoBehaviour
{
    public int damage = 20;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerParry parryScript = other.GetComponent<PlayerParry>();
            PlayerHealth healthScript = other.GetComponent<PlayerHealth>();

            if (parryScript != null && healthScript != null)
            {
                if (parryScript.IsInParryWindow)
                {
                    Debug.Log("패링 성공!");
                    UIManager.instance.ShowStatusMessage("Parried", Color.cyan);
                }
                else
                {
                    Debug.Log("공격 명중!");
                    // 데미지와 함께 공격자의 Transform 정보(transform.parent)를 넘겨줍니다.
                    healthScript.TakeDamage(damage, transform.parent);
                }
            }
        }
    }
}