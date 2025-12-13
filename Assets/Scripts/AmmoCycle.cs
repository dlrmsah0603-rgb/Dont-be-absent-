using System.Collections;
using UnityEngine;

public class AmmoCycle : MonoBehaviour
{
    [SerializeField]
    private float speed = 15.0F;

    public Vector3 originDir = Vector2.zero;

    private GameObject blood;

    private void Start()
    {
        blood = (GameObject)Resources.Load("bloodo");
    }

    void Update()
    {
        transform.position += originDir * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);

            // 적 피격 이벤트
            float atk = GameManager.Instance.playerSkillStat.atk;
            float pc = (float)GameManager.Instance.parryComboCount;

            var enemy = collider.GetComponent<StrongEnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(Mathf.RoundToInt(60.0F * (1.0F + atk * 0.01F * pc)));
            }

            GameObject bloodObj = Instantiate(blood, collider.gameObject.transform.position, Quaternion.identity);
            Destroy(bloodObj, 0.4F);

            CameraShake.Instance.Shake(0.5f, 0.2f);

            // 사운드
        }
    }
}
