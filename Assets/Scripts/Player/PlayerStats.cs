using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    public AudioClip hurtSound;

    [Header("Health Stats")]
    public int maxHealth = 1000;
    private int currentHealth;

    [Header("Knockback")]
    public float knockbackForce = 5f; // 밀려나는 힘
    private Rigidbody2D rb; // 플레이어의 Rigidbody2D

    [Header("Gold Stats")]
    public int initialGold = 0;
    public int maxGold = 200;
    public int currentGold;
    public float addGoldTime = 1.0f;

    [Header("Health Regen")]
    public float regenDelay = 5.0f;
    public int healthRegenAmount = 10;
    public float regenCheckInterval = 1.0f;
    public bool invincible = false;
    private float lastDamageTime;

    // --- UI 연결 ---
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public Slider goldSlider;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI warningText;
    public TextMeshProUGUI goldPopupText;

    // ★ 1. 게임 오버 패널 연결 (새로 추가)
    [Header("Game Over")]
    public CanvasGroup gameOverPanelCanvasGroup; // 'GameOverPanel'을 여기 연결!
    public float fadeDuration = 1.5f; // 페이드인 속도 (1.5초)

    private Coroutine warningCoroutine;
    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;
    public float blinkDuration = 0.5f;
    public float blinkSpeed = 0.1f;

    public Animator anim;

    // ★ 2. 플레이어 사망 상태 변수 (새로 추가)
    public bool IsDead { get; private set; } = false;
    // (PlayerMovement, PlayerAttack 등에서 이 변수를 확인하고 조작을 막아야 함)

    // ★ 3. 코루틴 변수들 (나중에 중지시키기 위해)
    private Coroutine healthRegenCoroutine;
    private Coroutine goldGenCoroutine;

    private Coroutine goldPopupCoroutine;
    private RectTransform goldPopupRect; // ★ (Transform -> RectTransform)
    private Vector2 goldPopupStartAnchoredPos; // ★ (Vector3 -> Vector2)

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        anim = GetComponent<Animator>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("이 오브젝트에 SpriteRenderer가 없습니다!");
        }

        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        PlayerStats.Instance.IsDead = false; // ★ 살아있는 상태로 시작
        currentHealth = maxHealth;
        UpdateHealthUI();

        currentGold = initialGold;
        UpdateGoldUI();

        if (warningText != null)
        {
            warningText.text = "";
            warningText.gameObject.SetActive(false);
        }

        // ★ 4. 게임 오버 패널 초기화 (완전 투명하게)
        if (gameOverPanelCanvasGroup != null)
        {
            gameOverPanelCanvasGroup.alpha = 0;
            gameOverPanelCanvasGroup.interactable = false;
            gameOverPanelCanvasGroup.blocksRaycasts = false;
        }

        if (goldPopupText != null)
        {
            // 1. RectTransform 컴포넌트를 가져옴
            goldPopupRect = goldPopupText.GetComponent<RectTransform>();
            if (goldPopupRect != null)
            {
                // 2. transform.position (월드좌표) 대신 anchoredPosition (UI좌표)를 저장
                goldPopupStartAnchoredPos = goldPopupRect.anchoredPosition;
            }
            goldPopupText.gameObject.SetActive(false); // 3. 끄기
        }

        lastDamageTime = Time.time;
        // ★ 5. 코루틴 변수에 저장
        healthRegenCoroutine = StartCoroutine(HealthRegenRoutine());
        goldGenCoroutine = StartCoroutine(GoldGenerationRoutine());
    }

    IEnumerator HealthRegenRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(regenCheckInterval);
            if (Time.time - lastDamageTime > regenDelay && currentHealth < maxHealth)
            {
                Heal(healthRegenAmount);
            }
        }
    }

    public void TakeDamage(int damage, Transform attackerTransform = null)
    {
        if (IsDead || (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared)) return;
        if (damage <= 0)
        {
            return;
        }

        lastDamageTime = Time.time;

        float totalDef = GameManager.Instance != null ? GameManager.Instance.GetEffectiveDef() : 0f;
        float defensePercent = Mathf.Clamp(totalDef * 0.01f, 0f, 0.9f);
        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(damage * (1.0f - defensePercent)));

        currentHealth -= finalDamage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthUI();

        if (finalDamage >= 100 && hurtSound != null)
        {
            AudioSource.PlayClipAtPoint(hurtSound, transform.position);
        }

        // (깜빡임 로직)
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }
        blinkCoroutine = StartCoroutine(BlinkEffect());

        if (currentHealth <= 0)
        {
            if (invincible == true)
            {
                currentHealth = maxHealth;
                TriggerWarning("사망하였습니다.");
            }
            else
                Die();
        }
    }

    // ★ 8. Die() 함수 수정 (핵심!)
    public void Die()
    {
        if (PlayerStats.Instance.IsDead) return; // (두 번 죽지 않도록)

        PlayerStats.Instance.IsDead = true; // ★ 사망 상태로 변경
        anim.SetTrigger("die");

        Debug.Log("플레이어 사망!");

        // ★ 9. 체력 회복 코루틴을 중지
        if (healthRegenCoroutine != null) StopCoroutine(healthRegenCoroutine);

        // ★ 10. 게임 오버 패널 페이드인 코루틴 시작
        if (gameOverPanelCanvasGroup != null)
        {
            StartCoroutine(FadeInGameOverPanel());
        }

        ProgramStarter.Instance.AddCount("TotalDeathCount");
    }

    // ★ 11. 페이드인 코루틴 (새로 추가)
    IEnumerator FadeInGameOverPanel()
    {
        // 패널을 켜고, 클릭 가능하게 만듦
        gameOverPanelCanvasGroup.interactable = true;
        gameOverPanelCanvasGroup.blocksRaycasts = true;

        float timer = 0;

        // fadeDuration(1.5초) 동안 반복
        while (timer < fadeDuration)
        {
            // 시간 경과
            timer += Time.deltaTime;

            // 알파(투명도) 값을 0에서 1로 서서히 변경
            gameOverPanelCanvasGroup.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);

            yield return null; // 다음 프레임까지 대기
        }

        // 페이드인이 끝난 후 알파 값을 1로 확정
        gameOverPanelCanvasGroup.alpha = 1;
    }

    // (이하 나머지 코드는 동일합니다)
    #region 기존 코드 (수정 불필요)
    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateHealthUI();
    }

    public int GetCurrentGold()
    {
        return currentGold;
    }

    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            UpdateGoldUI();
            return true;
        }
        else
        {
            TriggerWarning("골드가 부족합니다");
            return false;
        }
    }

    public void TriggerWarning(string message)
    {
        if (warningText == null) return;
        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
        }
        warningCoroutine = StartCoroutine(ShowWarningText(message));
    }

    IEnumerator ShowWarningText(string message)
    {
        warningText.gameObject.SetActive(true);
        warningText.text = message;
        warningText.color = new Color(warningText.color.r, warningText.color.g, warningText.color.b, 1);

        yield return new WaitForSeconds(1.0f);

        float fadeDuration = 0.5f;
        float timer = 0;
        Color startColor = warningText.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            warningText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        warningText.text = "";
        warningText.gameObject.SetActive(false);
    }

    IEnumerator GoldGenerationRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(addGoldTime);
            if (currentGold < maxGold)
            {
                AddGold(1);
            }
        }
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        if (currentGold > maxGold)
        {
            currentGold = maxGold;
        }
        UpdateGoldUI();

        ShowGoldPopup(amount);
    }

    void ShowGoldPopup(int amount)
    {
        if (goldPopupText == null || goldPopupRect == null) return; // ★ RectTransform도 체크

        if (goldPopupCoroutine != null)
        {
            StopCoroutine(goldPopupCoroutine);
        }

        goldPopupCoroutine = StartCoroutine(GoldPopupRoutine(amount));
    }

    // ★ 6. (수정!) 팝업 텍스트를 위로 올리며 페이드아웃 시키는 코루틴
    IEnumerator GoldPopupRoutine(int amount)
    {
        // 1. 텍스트 설정 및 켜기
        goldPopupText.text = "+" + amount.ToString();
        goldPopupText.gameObject.SetActive(true);

        // 2. 위치(anchoredPosition) 및 알파값 리셋
        goldPopupRect.anchoredPosition = goldPopupStartAnchoredPos;
        Color startColor = goldPopupText.color;
        goldPopupText.color = new Color(startColor.r, startColor.g, startColor.b, 1f);

        // 3. 페이드아웃 + 이동
        float fadeOutTime = 1.0f; // 1초 동안
        float moveSpeed = 25f;  // 위로 50픽셀/초 속도로
        float timer = 0;

        while (timer < fadeOutTime)
        {
            // ★ (수정!) transform.position (월드좌표) 대신
            // ★ 'anchoredPosition' (UI좌표)를 "Vector2.up"으로 이동!
            goldPopupRect.anchoredPosition += Vector2.up * moveSpeed * Time.deltaTime;

            // 알파값(투명도) 변경 (1 -> 0)
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeOutTime);
            goldPopupText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            timer += Time.deltaTime;
            yield return null; // 1프레임 대기
        }

        // 4. 끝나면 끄기
        goldPopupText.gameObject.SetActive(false);
        goldPopupCoroutine = null; // 코루틴 종료 표시
    }

    IEnumerator BlinkEffect()
    {
        float timer = 0;
        while (timer < blinkDuration)
        {
            if (spriteRenderer != null) spriteRenderer.enabled = false;
            yield return new WaitForSeconds(blinkSpeed);
            timer += blinkSpeed;

            if (spriteRenderer != null) spriteRenderer.enabled = true;
            yield return new WaitForSeconds(blinkSpeed);
            timer += blinkSpeed;
        }
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        blinkCoroutine = null;
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
            healthSlider.value = (float)currentHealth / maxHealth;
        if (healthText != null)
            healthText.text = currentHealth.ToString() + " / " + maxHealth.ToString();
    }
    void UpdateGoldUI()
    {
        if (goldSlider != null)
            goldSlider.value = (float)currentGold / maxGold;
        if (goldText != null)
            goldText.text = currentGold.ToString() + " / " + maxGold.ToString();
    }
    #endregion
}