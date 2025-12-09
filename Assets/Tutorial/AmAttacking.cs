using UnityEngine;

public class AmAttacking : MonoBehaviour
{
    // public static bool now = false; // 이거 필요 없습니다.

    // 애니메이션 이벤트에서 이 함수를 호출할 때
    public void GonnaAttack()
    {
        // now = true; 

        // ★ 핵심: 매니저에게 "지금이야! 시간 멈춰!"라고 직접 명령
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TriggerParryPhase();
        }
    }
}