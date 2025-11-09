using UnityEngine;

public class EffectAutoDisable : MonoBehaviour
{
    // 이 함수는 애니메이션의 마지막 프레임에서 호출될 겁니다.
    public void DisableSelf()
    {
        gameObject.SetActive(false);
    }
}