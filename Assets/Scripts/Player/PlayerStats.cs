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
    private int currentGold;
    public float addGoldTime = 1.0f;

    [Header("Health Regen")]
    public float regenDelay = 5.0f;
    public int healthRegenAmount = 10;
    public float regenCheckInterval = 1.0f;
    private float lastDamageTime;

    // --- UI 연결 ---
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public Slider goldSlider;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI warningText;

    // ★ 1. 게임 오버 패널 연결 (새로 추가)
    [Header("Game Over")]
    public CanvasGroup gameOverPanelCanvasGroup; // 'GameOverPanel'을 여기 연결!
    public float fadeDuration = 1.5f; // 페이드인 속도 (1.5초)

    private Coroutine warningCoroutine;
    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;
    public float blinkDuration = 0.5f;
    public float blinkSpeed = 0.1f;

    // ★ 2. 플레이어 사망 상태 변수 (새로 추가)
    public bool IsDead { get; private set; } = false;
    // (PlayerMovement, PlayerAttack 등에서 이 변수를 확인하고 조작을 막아야 함)

    // ★ 3. 코루틴 변수들 (나중에 중지시키기 위해)
    private Coroutine healthRegenCoroutine;
    private Coroutine goldGenCoroutine;


    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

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
        if (IsDead) return;
        if (damage <= 0)
        {
            return;
        }

        lastDamageTime = Time.time;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthUI();

        if (damage >= 100)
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
            Die();
        }
    }

    // ★ 8. Die() 함수 수정 (핵심!)
    void Die()
    {
        if (PlayerStats.Instance.IsDead) return; // (두 번 죽지 않도록)

        PlayerStats.Instance.IsDead = true; // ★ 사망 상태로 변경

        Debug.Log("플레이어 사망!");

        // ★ 9. 체력 회복 코루틴을 중지
        if (healthRegenCoroutine != null) StopCoroutine(healthRegenCoroutine);

        // ★ 10. 게임 오버 패널 페이드인 코루틴 시작
        if (gameOverPanelCanvasGroup != null)
        {
            StartCoroutine(FadeInGameOverPanel());
        }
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