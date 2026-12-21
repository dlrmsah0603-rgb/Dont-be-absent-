using System.Collections;
using UnityEngine;

public class PlayerParry : MonoBehaviour
{
    public bool IsInParryWindow { get; private set; } = false;
    public PlayerMovement playerMovement;
    public GameObject shieldObject;
    private bool canParry = true;
    private Rigidbody2D rb;

    private float parryCooltime = 0.5F;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (shieldObject != null)
        {
            shieldObject.SetActive(false);
        }
    }

    void Update()
    {
        // ★ 1. (새로 추가!) 죽었으면 아무것도(패링) 못하게 즉시 리턴!
        if (PlayerStats.Instance != null && PlayerStats.Instance.IsDead)
        {
            return;
        }

        if (canParry && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(ParrySequence());
        }
    }

    IEnumerator ParrySequence()
    {
        canParry = false;
        playerMovement.enabled = false;
        if (rb != null)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        //(참고: playerMovement.enabled = false; 보다 
        // playerMovement.canMove = false;로 제어하는 것이 더 안전합니다)

        //yield return new WaitForSeconds(0.05f);

        IsInParryWindow = true;
        if (shieldObject != null) shieldObject.SetActive(true);
        Debug.Log("패링 활성화!");

        yield return new WaitForSeconds(0.25f);

        IsInParryWindow = false;
        if (shieldObject != null) shieldObject.SetActive(false);
        Debug.Log("패링 비활성화!");

        float cd = GameManager.Instance != null ? GameManager.Instance.playerSkillStat.cd : 0f;
        yield return new WaitForSeconds(Mathf.Max(parryCooltime - cd, 0.02F));

        canParry = true;
        playerMovement.enabled = true;
    }

    // ★★★ 이 함수를 맨 아래에 추가하세요! ★★★
    // PlayerAttack 스크립트가 이 함수를 호출해서 패링을 끄고 켤 겁니다.
    public void SetCanParry(bool state)
    {
        canParry = state;
    }
}