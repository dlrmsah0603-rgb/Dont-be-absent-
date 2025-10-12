using System.Collections;
using UnityEngine;

public class PlayerParry : MonoBehaviour
{
    public bool IsInParryWindow { get; private set; } = false;
    public PlayerMovement playerMovement;

    // 방패 오브젝트를 연결할 변수입니다.
    public GameObject shieldObject;

    private bool canParry = true;

    void Start()
    {
        // 게임 시작 시 방패가 꺼져 있도록 확실히 합니다.
        if (shieldObject != null)
        {
            shieldObject.SetActive(false);
        }
    }

    void Update()
    {
        if (canParry && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(ParrySequence());
        }
    }

    IEnumerator ParrySequence()
    {
        canParry = false;
        playerMovement.enabled = false;

        //yield return new WaitForSeconds(0.05f);

        IsInParryWindow = true;
        if (shieldObject != null) shieldObject.SetActive(true); // 방패 활성화!
        Debug.Log("패링 활성화!");

        yield return new WaitForSeconds(0.25f);

        IsInParryWindow = false;
        if (shieldObject != null) shieldObject.SetActive(false); // 방패 비활성화!
        Debug.Log("패링 비활성화!");

        yield return new WaitForSeconds(0.3f);

        canParry = true;
        playerMovement.enabled = true;
    }
}