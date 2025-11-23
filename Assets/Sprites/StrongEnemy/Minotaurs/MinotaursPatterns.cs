using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MinotaursPatterns : MonoBehaviour
{
    [Header("Animation Timings")]
    public float tauntAnimLength = 1f;
    public float attack1AnimLength = 1f;
    public float attack4AnimLength = 1.5f;

    public static MinotaursPatterns Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // 중복 방지
        }
    }

    public IEnumerator Patterns(Animator anim)
    {
        anim.SetTrigger("doTaunt"); yield return new WaitForSeconds(tauntAnimLength);

        int pattern = Random.Range(1, 3);
        switch (pattern)
        {
            case 1:
                anim.SetTrigger("doAttack4"); yield return new WaitForSeconds(attack4AnimLength);
                anim.SetTrigger("doTaunt"); yield return new WaitForSeconds(tauntAnimLength);
                anim.SetTrigger("doAttack4"); yield return new WaitForSeconds(attack4AnimLength);
                anim.SetTrigger("doAttack4"); yield return new WaitForSeconds(attack4AnimLength);
                break;
            case 2:
                anim.SetTrigger("doTaunt"); yield return new WaitForSeconds(tauntAnimLength);
                anim.SetTrigger("doAttack1"); yield return new WaitForSeconds(attack1AnimLength);
                anim.SetTrigger("doAttack1"); yield return new WaitForSeconds(attack1AnimLength);
                anim.SetTrigger("doAttack1"); yield return new WaitForSeconds(attack1AnimLength);
                break;
        }
    }
}
