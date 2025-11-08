using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    public int maxHealth = 1000;
    private int currentHealth;

    public int initialGold = 0;
    public int maxGold = 200;
    private int currentGold;
    public float addGoldTime = 0.75f;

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

        // ★ 1. 경고창 초기화 (오브젝트 자체를 비활성화)
        if (warningText != null)
        {
            warningText.text = "";
            warningText.gameObject.SetActive(false); // 텍스트 오브젝트를 끔
        }

        StartCoroutine(GoldGenerationRoutine());
    }

    // ★ 2. 경고창 페이드 아웃 코루틴 (수정됨)
    IEnumerator ShowWarningText(string message)
    {
        // 1. 텍스트 오브젝트를 활성화
        warningText.gameObject.SetActive(true);

        // 2. 텍스트와 알파 값 설정
        warningText.text = message;
        warningText.color = new Color(warningText.color.r, warningText.color.g, warningText.color.b, 1); // 불투명하게

        // 3. 1초 대기
        yield return new WaitForSeconds(0.5f);

        // 4. 페이드 아웃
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

        // 5. 텍스트 비우기
        warningText.text = "";
        // 6. 오브젝트 다시 비활성화
        warningText.gameObject.SetActive(false);
    }

    // (이하 나머지 코드는 동일합니다)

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

    public void TakeDamage(int damage)
    {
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