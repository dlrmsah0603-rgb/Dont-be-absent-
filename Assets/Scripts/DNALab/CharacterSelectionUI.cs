using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CharacterSelectionUI : MonoBehaviour
{
    [Header("Database")]
    public CharacterDatabase database;

    [Header("UI References")]
    public Image portraitImage;
    public TMP_Text nameText;

    public TMP_Text healthText;
    public TMP_Text powerText;
    public TMP_Text attackSpeedText;
    public TMP_Text moveSpeedText;
    public TMP_Text levelText;

    public TMP_Text gemText;       // <-- GEM UI TEXT
    public TMP_Text gemCostText;

    public TMP_Text warningText;

    public Button leftButton;
    public Button rightButton;
    public Button upgradeButton;

    private int currentIndex = 0;

    // Levels stored per character
    private int[] levels;

    // -------------------------------
    // GEM SYSTEM
    // -------------------------------
    private int gems = 1;          // <-- STARTING NUMBER OF GEMS
    private int upgradeCost = 1;   // <-- EACH UPGRADE COSTS 1 GEM (change if needed)

    void Awake()
    {
        // Initialize levels
        Units units = ProgramStarter.Instance.GetUnitsData();
        levels = new int[database.characters.Count];
        for (int i = 0; i < levels.Length; i++)
            for (int j = 0; j < levels.Length; j++)
                if (i + 1 == units.units[j].id)
                    levels[i] = units.units[j].level;

        warningText.text = "";

        gems = ProgramStarter.Instance.GetGemData();

        // Button listeners
        leftButton.onClick.AddListener(PreviousCharacter);
        rightButton.onClick.AddListener(NextCharacter);
        upgradeButton.onClick.AddListener(UpgradeCurrentCharacter);

        UpdateGemUI();
        ShowCharacter(0);
    }

    void ShowCharacter(int index)
    {
        if (index < 0) index = database.characters.Count - 1;
        if (index >= database.characters.Count) index = 0;

        currentIndex = index;
        CharacterData data = database.characters[currentIndex];
        int level = levels[currentIndex];

        // ---- APPLY UPGRADE SCALING FORMULAS ----
        upgradeCost = level;
        switch (currentIndex)
        {
            case 0:
            case 1:
            case 2:
                break;
            case 3:
            case 4:
            case 5:
                upgradeCost += 2;
                break;
            default:
                break;
        }

        int health = Mathf.RoundToInt(data.maxHealth * (1f + 0.20f * (level - 1)));
        int power = data.power + (5 * (level - 1));
        float attackSpeed = data.attackSpeed - (0.075f * (level - 1));
        float moveSpeed = data.moveSpeed + (0.25f * (level - 1));

        // ---- UPDATE UI ----
        portraitImage.sprite = data.portrait;
        nameText.text = data.displayName;

        gemCostText.text = "비용: " + upgradeCost;
        healthText.text = health.ToString();
        powerText.text = power.ToString();
        attackSpeedText.text = attackSpeed.ToString("0.00");
        moveSpeedText.text = moveSpeed.ToString("0.00");

        levelText.text = "level  " + level;
    }

    private Coroutine warningCoroutine;
    void UpgradeCurrentCharacter()
    {
        // -------------------------------
        // GEM CHECK
        // -------------------------------
        int level = levels[currentIndex];
        if (level >= 5)
        {
            if (warningText == null) return;
            if (warningCoroutine != null)
            {
                StopCoroutine(warningCoroutine);
            }
            warningCoroutine = StartCoroutine(ShowWarningText("최대 레벨입니다."));
            Debug.Log("Character is already at max level!");
            return; // stop upgrade
        }
        if (gems < upgradeCost)
        {
            if (warningText == null) return;
            if (warningCoroutine != null)
            {
                StopCoroutine(warningCoroutine);
            }
            warningCoroutine = StartCoroutine(ShowWarningText("젬이 부족합니다."));
            Debug.Log("Not enough gems to upgrade!");
            return; // stop upgrade
        }

        // Spend gems
        gems -= upgradeCost;
        ProgramStarter.Instance.SaveGemData(gems);
        UpdateGemUI();

        // Apply upgrade
        Units units = ProgramStarter.Instance.GetUnitsData();
        for (int i = 0; i < levels.Length; i++)
            if (currentIndex + 1 == units.units[i].id)
                units.units[i].level = ++levels[currentIndex];
        ProgramStarter.Instance.SaveUnitsData(units);
        ShowCharacter(currentIndex);
    }

    void UpdateGemUI()
    {
        if (gemText != null)
            gemText.text = "Gems: " + gems;
        if (gemCostText != null)
            gemCostText.text = "비용: " + upgradeCost;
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

    public void NextCharacter()
    {
        ShowCharacter(currentIndex + 1);
    }

    public void PreviousCharacter()
    {
        ShowCharacter(currentIndex - 1);
    }
}
