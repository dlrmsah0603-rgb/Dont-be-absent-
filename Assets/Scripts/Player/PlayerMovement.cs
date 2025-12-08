using Unity.VisualScripting;
using UnityEngine;

// ★ 1. (새로 추가) AudioSource가 "필수"라고 유니티에 알림!
[RequireComponent(typeof(AudioSource))]
public class PlayerMovement : MonoBehaviour
{
    // ★ 2. (수정) "하나"의 AudioClip이 아니라 "여러 개"의 배열(Array)로 변경
    // public AudioClip walkingSound; // (이건 삭제)
    [Header("Sound Effects")]
    public AudioClip[] walkingSounds; // ★ 4개의 걷는 소리를 여기 연결!
    public float stepInterval = 0.5f; // 0.5초마다 한 걸음 소리

    public float moveSpeed = 5f;
    [HideInInspector] public bool isBlockedOnRight = false;
    [HideInInspector] public bool isBlockedOnLeft = false;

    public bool canMove = true;

    private Rigidbody2D rb;
    private float moveInput;
    private bool keepGoRight = false;
    private SpriteRenderer spriteRenderer;

    // ★ 3. (새로 추가) 소리 재생용 내부 변수
    private AudioSource audioSource;
    private float stepTimer;
    private PlayerAttack playerAttack; // 'isGrounded'를 확인하기 위해

    private Animator anim;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        if (anim != null) anim.SetBool("isWalking", false);

        // ★ 4. (새로 추가) 필요한 컴포넌트들을 미리 찾아둠
        audioSource = GetComponent<AudioSource>();
        playerAttack = GetComponent<PlayerAttack>(); // 같은 오브젝트의 PlayerAttack 스크립트
    }

    // ★ 5. (수정) Update 함수에 "HandleWalkingSound()" 호출 추가
    void Update()
    {
        if (keepGoRight)
        {
            moveInput = 1f;
            isBlockedOnRight = false;
            isBlockedOnLeft = false;
        }
        else if (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared == true)
        {
            keepGoRight = true;
            anim.SetBool("isWalking", true);
        }
        else if (canMove && PlayerStats.Instance != null && !PlayerStats.Instance.IsDead)
        {
            moveInput = Input.GetAxisRaw("Horizontal");
        }
        else
        {
            moveInput = 0;
            anim.SetBool("isWalking", false);
        }
    }

    // ★ 6. (새로 추가) 걷는 소리를 처리하는 함수
    void HandleWalkingSound()
    {
        // PlayerAttack 스크립트를 못 찾았거나, 죽었으면 소리 안 냄
        if (playerAttack == null || (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared))
        {
            return;
        }

        // "움직이고 있으면"
        if (moveInput != 0)
        {
            anim.SetBool("isWalking", true);

            // 스텝 타이머를 (리얼타임이 아닌) "게임 시간"으로 감소시킴
            stepTimer -= Time.deltaTime;

            // 타이머가 0이 되면
            if (stepTimer <= 0f)
            {
                // 랜덤 소리 재생!
                PlayRandomStepSound();

                // 타이머 리셋
                stepTimer = stepInterval;
            }
        }
        else
        {
            // 멈춰있거나 공중에 있으면, 타이머를 0으로 리셋
            // (다음에 걷기 시작할 때 바로 소리 나게)
            stepTimer = 0f;
        }
    }

    // ★ 7. (새로 추가) 4개 중 1개의 랜덤 소리를 재생하는 함수
    void PlayRandomStepSound()
    {
        // 1. 소리가 4개 등록 안 되어있으면 중단
        if (walkingSounds.Length == 0 || audioSource == null) return;

        // 2. 0 ~ 3 (4개) 사이의 랜덤 숫자 뽑기
        int randomIndex = Random.Range(0, walkingSounds.Length);

        // 3. 그 소리를 재생 (PlayOneShot은 소리가 겹쳐도 되게 함)
        audioSource.PlayOneShot(walkingSounds[randomIndex], 0.5f);
    }


    // (FixedUpdate는 기존과 동일)
    #region FixedUpdate (수정 없음)
    void FixedUpdate()
    {
        float finalMoveInput = moveInput;

        if (!keepGoRight)
        {
            if (moveInput > 0 && isBlockedOnRight)
            {
                finalMoveInput = 0; moveInput = 0;
            }
            else if (moveInput < 0 && isBlockedOnLeft)
            {
                finalMoveInput = 0; moveInput = 0;
            }
            else if (moveInput == 0)
            {
                anim.SetBool("isWalking", false);
            }
        }

        // ★ (추가!) 매 프레임 걷는 소리 타이머를 체크
        HandleWalkingSound();
        rb.linearVelocity = new Vector2(finalMoveInput * moveSpeed, rb.linearVelocity.y);

        if (finalMoveInput > 0)
        {
            spriteRenderer.flipX = true; // (원본이 왼쪽 기준)
        }
        else if (finalMoveInput < 0)
        {
            spriteRenderer.flipX = false; // (원본이 왼쪽 기준)
        }
    }
    #endregion
}