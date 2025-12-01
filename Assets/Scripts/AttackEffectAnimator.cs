using UnityEngine;

public class AttackEffectAnimator : MonoBehaviour
{
    [SerializeField]
    private Sprite[] sprites;     // 애니메이션에 사용할 스프라이트들
    public float fps = 30.0F;      // 초당 프레임 (애니메이션 속도)
    public bool loop = true;     // 반복 재생 여부

    private SpriteRenderer sr;
    private int index = 0;
    private float timer = 0f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogWarning("SpriteAnimator: sprites가 비어있음!");
        }
    }

    void Update()
    {
        if (sprites.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= 1f / fps)
        {
            timer -= 1f / fps;
            PlayNextFrame();
        }
    }

    void PlayNextFrame()
    {
        sr.sprite = sprites[index];
        index++;

        if (index >= sprites.Length)
        {
            if (loop)
                index = 0;
            else
                enabled = false;
        }
    }
}
