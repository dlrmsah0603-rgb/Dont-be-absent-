using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SubsystemsImplementation;

public class AmmoCycle : MonoBehaviour
{
    [SerializeField]
    private float speed = 15.0F;

    public Vector3 originDir = Vector2.zero;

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

            // 파티클 생성
            // 느려지는 효과
            // 사운드
            // 적 HP감소
        }
    }
}
