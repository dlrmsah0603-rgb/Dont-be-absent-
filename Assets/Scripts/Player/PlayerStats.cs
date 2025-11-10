using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    // ★ 1. 싱글톤 인스턴스 (다른 스크립트가 PlayerStats를 쉽게 찾도록)
    public static PlayerStats Instance { get; private set; }

    [Header("Health Stats")] // (헤더로 정리)
    public int maxHealth = 1000;
    private int currentHealth;

    [Header("Gold Stats")] // (헤더로 정리)
    public int initialGold = 0;
    public int maxGold = 200;
    private int currentGold;
    public float addGoldTime = 1.0f;

    // ★ 2. 체력 회복 관련 변수들 (새로 추가)
    [Header("Health Regen")]
    public float regenDelay = 5.0f; // 5초간 피격당하지 않으면 회복 시작
    public int healthRegenAmount = 10; // 1초당 회복되는 체력량
    public float regenCheckInterval = 1.0f; // 1초마다 회복을 체크
    private float lastDamageTime; // 마지막으로 데미지를 입은 시간

    // --- UI 연결 ---
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public Slider goldSlider;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI warningText; // "골드가 부족합니다" 텍스트

    private Coroutine warningCoroutine;

    // --- 깜빡임 효과 변수 ---
    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;
    public float blinkDuration = 0.5f;
    public float blinkSpeed = 0.1f;

    void Awake()
    {
        // ★ 3. 싱글톤 인스턴스 설정
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("이 오브젝트에 SpriteRenderer가 없습니다!");
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        currentGold = initialGold;
        UpdateGoldUI();

        if (warningText != null)
        {
            warningText.text = "";
            warningText.gameObject.SetActive(false);
        }

        // ★ 4. 회복 타이머 초기화 및 코루틴 시작 (새로 추가)
        lastDamageTime = Time.time;
        StartCoroutine(HealthRegenRoutine());

        StartCoroutine(GoldGenerationRoutine());
    }

    // ★ 5. 체력 회복을 처리하는 코루틴 (새로 추가)
    IEnumerator HealthRegenRoutine()
    {
        // 이 스크립트가 살아있는 동안 무한 반복
        while (true)
        {
            // 1초(regenCheckInterval)마다 체크
            yield return new WaitForSeconds(regenCheckInterval);

            // 마지막으로 데미지 입은 시간으로부터 5초(regenDelay)가 지났고,
            // 현재 체력이 최대 체력보다 낮다면
            if (Time.time - lastDamageTime > regenDelay && currentHealth < maxHealth)
            {
                // 체력 회복 함수 호출
                Heal(healthRegenAmount);
            }
        }
    }

    // ★ 6. TakeDamage 함수 수정 (가장 중요)
    public void TakeDamage(int damage)
    {
        // 1. 데미지가 0 이하면, 함수를 즉시 종료 (깜빡이지 않음)
        if (damage <= 0)
        {
            return;
        }

        // ★ 데미지를 받았으니, 마지막 데미지 시간을 갱신! ★
        lastDamageTime = Time.time;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthUI();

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

    // ★ 7. 체력 회복 함수 (새로 추가)
    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateHealthUI();
    }


    // --- (이하 코드는 기존과 동일합니다) ---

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

    void Die()
    {
        Debug.Log("플레이어 사망!");
    }
}