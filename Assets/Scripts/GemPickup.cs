using UnityEngine;

public class GemPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 플레이어와 충돌했는지 확인 (태그나 컴포넌트로 확인)
        if (collision.CompareTag("Player") || collision.GetComponent<PlayerMovement>() != null)
        {
            // GameManager가 존재하면 gem 변수 1 증가
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddGem();

                // (선택사항) 획득 사운드나 이펙트가 있다면 여기서 재생
                Debug.Log("젬 획득! 현재 젬: " + GameManager.Instance.gem);
            }

            // 젬 오브젝트 삭제
            Destroy(gameObject);
        }
    }
}