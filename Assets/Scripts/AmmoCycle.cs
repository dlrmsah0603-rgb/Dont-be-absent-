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
            collider.gameObject.GetComponent<StrongEnemyAI>().TakeDamage(Mathf.RoundToInt(100.0F * (1.0F + atk * 0.01F * pc)));

            GameObject bloodObj = Instantiate(blood, collider.gameObject.transform.position, Quaternion.identity);
            Destroy(bloodObj, 0.4F);

            StartCoroutine(HitSuccessEffect(0.5F, 0.0F));

            // 사운드
        }
    }

    IEnumerator HitSuccessEffect(float duration, float slowMoFactor)
    {
        Time.timeScale = slowMoFactor;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1.0f;

        //if (ParryEFXObject != null)
        {

        }
    }
}
