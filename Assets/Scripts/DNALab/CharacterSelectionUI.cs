using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
        levels = new int[database.characters.Count];
        for (int i = 0; i < levels.Length; i++)
            levels[i] = 1;

        gems = 1;// GameManager.Instance.playerStats.gem;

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

        int health = Mathf.RoundToInt(data.maxHealth * (1f + 0.10f * (level - 1)));
        int power = data.power + (2 * (level - 1));
        float attackSpeed = data.attackSpeed - (0.1f * (level - 1));
        float moveSpeed = data.moveSpeed + (0.1f * (level - 1));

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

    void UpgradeCurrentCharacter()
    {
        // -------------------------------
        // GEM CHECK
        // -------------------------------
        if (gems < upgradeCost)
        {
            Debug.Log("Not enough gems to upgrade!");
            return; // stop upgrade
        }

        // Spend gems
        gems -= upgradeCost;
        UpdateGemUI();

        // Apply upgrade
        levels[currentIndex]++;
        ShowCharacter(currentIndex);
    }

    void UpdateGemUI()
    {
        if (gemText != null)
            gemText.text = "Gems: " + gems;
        if (gemCostText != null)
            gemCostText.text = "비용: " + upgradeCost;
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
