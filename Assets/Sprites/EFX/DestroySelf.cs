using UnityEngine;

public class DestroySelf : MonoBehaviour
{
    // 애니메이션 이벤트에서 이 함수를 부를 거예요
    public void DestroyMe()
    {
        Destroy(gameObject);
    }
}