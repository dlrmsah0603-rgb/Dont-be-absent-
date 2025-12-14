using System.Collections;
using System.Runtime;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SkillData
{
    public SkillType type;
    public Sprite sprite;
    public int cost;
}

public class PlayerStatData
{
    public static int SkillCount = 3;

    public float atk = 0.0F;
    public float def = 0.0F;
    public float cd = 0.0F;

    //public bool[] availableSkills = new bool[(int)(SkillType.Count)];
    public SkillData[] currentSkills = new SkillData[SkillCount];
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½Ãµï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½È£ (ï¿½âº»ï¿½ï¿½ 1)
    public int currentStageIndex = 1;
    public int unlockedStage = 1;

    // ï¿½Ã·ï¿½ï¿½Ì¾ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½
    public PlayerStatData playerSkillStat = new PlayerStatData();

    [SerializeField]
    private GameObject playerObject;
    private Animator playerAnimator;
    public PlayerStats playerStats;
    [HideInInspector]
    public int gem;
    public TMP_Text gemText;

    public GameObject[] lockers;

    [SerializeField]
    private GameObject[] skObjects;
    private Image[] skImages;

    private GaugeManager gaugeManager;

    public int parryComboCount = 0;

    private GameObject firePoint;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // ÀÎ½ºÅÏ½º ÁöÁ¤ ¹× À¯Áö
        Instance = this;

        currentStageIndex = MoveScene.currentStage;
        unlockedStage = ProgramStarter.Instance.GetUnlockedStageData();

        for (int i = 0; i < 6; i++)
            lockers[i].SetActive(false);

        if (unlockedStage < 3)
        {
            lockers[3].SetActive(true);
            lockers[4].SetActive(true);
        }
        if (unlockedStage < 4)
        {
            lockers[5].SetActive(true);
        }

        GameObject go = GameObject.Find("GaugeManager");
        if (go != null)
            gaugeManager = go.GetComponent<GaugeManager>();

        firePoint = playerObject.transform.Find("FirePoint").gameObject;
        playerAnimator = playerObject.GetComponent<Animator>();

        playerStats = playerObject.GetComponent<PlayerStats>();
        skImages = new Image[skObjects.Length];

        for (int i = 0; i < skObjects.Length; i++)
        {
            skImages[i] = skObjects[i].GetComponent<Image>();
            playerSkillStat.currentSkills[i] = new SkillData();
            playerSkillStat.currentSkills[i].type = SkillType.None;
        }

        UpdateImage();
    }

    private void Start()
    {
        PlayerStat stat = null;
        if (ProgramStarter.Instance != null)
        {
            stat = ProgramStarter.Instance.GetPlayerStatData();
            gem = ProgramStarter.Instance.GetGemData();
            gemText.text = "Gems: " + gem;
        }
        if (stat != null)
        {
            playerSkillStat.atk = stat.attack;
            playerSkillStat.def = stat.defence;
            playerSkillStat.cd = stat.cooltime;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //Application.Quit();
        }

        if (gaugeManager == null)
            return;

        if (Input.GetKeyDown(KeyCode.Q) && playerSkillStat.currentSkills[0].type != SkillType.None && gaugeManager.gaugeBarCount >= playerSkillStat.currentSkills[0].cost)
        {
            gaugeManager.SubCount(playerSkillStat.currentSkills[0].cost);
            Debug.Log("Q ½ºÅ³ »ç¿ë");
            ExecuteSkill(playerSkillStat.currentSkills[0].type);
        }
        else if (Input.GetKeyDown(KeyCode.W) && playerSkillStat.currentSkills[1].type != SkillType.None && gaugeManager.gaugeBarCount >= playerSkillStat.currentSkills[1].cost)
        {
            gaugeManager.SubCount(playerSkillStat.currentSkills[1].cost);
            Debug.Log("W ½ºÅ³ »ç¿ë");
            ExecuteSkill(playerSkillStat.currentSkills[1].type);
        }
        else if (Input.GetKeyDown(KeyCode.E) && playerSkillStat.currentSkills[2].type != SkillType.None && gaugeManager.gaugeBarCount >= playerSkillStat.currentSkills[2].cost)
        {
            gaugeManager.SubCount(playerSkillStat.currentSkills[2].cost);
            Debug.Log("E ½ºÅ³ »ç¿ë");
            ExecuteSkill(playerSkillStat.currentSkills[2].type);
        }
    }

    private void ExecuteSkill(SkillType type)
    {
        if (type == SkillType.Shockwave_Slash)
        {
            playerAnimator.SetTrigger("isAttacking");

            float radius = 2.0F;
            Vector2 center = playerObject.transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);

            bool hitFlag = false;
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    hitFlag = true;

                    hit.GetComponent<StrongEnemyAI>().ApplyStunAndDamage(0.5F, CalcDamage(35.0F));
                }
            }

            if (hitFlag)
            {
                GameObject go = (GameObject)Instantiate(Resources.Load("AttackFx"), playerObject.transform.position, Quaternion.identity);
                Destroy(go, 0.4F);

                StartCoroutine(HitSuccessEffect(0.5F, 0F));// (0.5ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½)

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(0.01f, 0.05f);
                }
            }
        }
        else if (type == SkillType.Sanctuary_Pulse)
        {
            GameObject go = (GameObject)Instantiate(Resources.Load("HealFx"), playerObject.transform.position, Quaternion.identity);
            Destroy(go, 0.4F);

            float radius = 6.0F;
            Vector2 center = playerObject.transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Ally"))
                {
                    UnitStats stat = hit.GetComponent<UnitStats>();
                    if (stat != null)
                    {
                        hit.GetComponent<UnitStats>().Heal(50);
                    }
                }
            }
        }
        else if (type == SkillType.Parry_Chain_Breaker)
        {
            playerAnimator.SetTrigger("isAttacking");

            float radius = 2.0F;
            Vector2 center = playerObject.transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    hit.GetComponent<StrongEnemyAI>().TakeDamage(CalcDamage(30.0F));
                }
            }

            GameObject go = (GameObject)Instantiate(Resources.Load("lit"), playerObject.transform.position, Quaternion.identity);
            Destroy(go, 0.4F);

            StartCoroutine(HitSuccessEffect(0.25F, 0.1F));

            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.3f, 0.1f);
            }

            parryComboCount = 0;
        }
        else if (type == SkillType.Iron_Rebound)
        {
            StartCoroutine(IRPhase(3.5F));
        }
        /*
        else if (type == SkillType.Reverse_Impact)
        {
            playerAnimator.SetTrigger("isAttacking");

            float radius = 2.0F;
            Vector2 center = playerObject.transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    Rigidbody2D rigid = hit.GetComponent<Rigidbody2D>();
                    rigid.bodyType = RigidbodyType2D.Dynamic;

                    if (rigid)
                    {
                        Vector2 dir = ((Vector2)hit.transform.position - center).normalized;

                        rigid.bodyType = RigidbodyType2D.Dynamic;
                        rigid.linearVelocity = Vector2.zero;

                        dir.x = 1.0F;
                        dir.y = 0.0F;

                        //transform.position = transform.position + dir * 10.0F;
                    }
                }
            }
        }
        */
        else if (type == SkillType.Reflection_Shot)
        {
            playerAnimator.SetTrigger("isAttacking");

            GameObject go = (GameObject)Instantiate(Resources.Load("smokePrefab"), firePoint.transform.position, Quaternion.identity);
            Destroy(go, 0.4F);

            GameObject ammo = Instantiate((GameObject)Resources.Load("ammo"), firePoint.transform.position, Quaternion.identity);
            ammo.GetComponent<AmmoCycle>().originDir = new Vector3(1.0F, 0.0F, 0.0F);
        }
        else if (type == SkillType.Crimson_Cataclysm)
        {
            playerAnimator.SetTrigger("BloodCata");

            float totalSacrificedHP = 0.0F;
            const float sacrificeRatio = 1.0F;
            const float damageMultiplier = 0.33F;

            float radius = 2.0F;
            Vector2 center = playerObject.transform.position;
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Ally"))
                {
                    UnitStats stat = hit.GetComponent<UnitStats>();
                    if (stat != null)
                    {
                        float sacrifice = stat.currentHealth * sacrificeRatio;
                        sacrifice = Mathf.Min(sacrifice, stat.currentHealth - 1);

                        if (sacrifice <= 0) continue;

                        stat.TakeDamage(Mathf.RoundToInt(sacrifice));
                        totalSacrificedHP += sacrifice;

                        // ???¡ìˆ˜ ?´íŽ™??
                    }
                }
            }

            bool h = false;
            Collider2D[] enemies = Physics2D.OverlapCircleAll(center, radius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    float finalDamage = 10.0F + totalSacrificedHP * damageMultiplier;

                    foreach (var col in enemies)
                    {
                        StrongEnemyAI enemy = col.GetComponent<StrongEnemyAI>();
                        if (enemy != null)
                        {
                            enemy.TakeDamage(Mathf.RoundToInt(CalcDamage(finalDamage)));
                        }
                    }

                    GameObject go1 = (GameObject)Instantiate(Resources.Load("blood_spt"), playerObject.transform.position, Quaternion.identity);
                    GameObject go2 = (GameObject)Instantiate(Resources.Load("blood_spt"), playerObject.transform.position, Quaternion.identity);
                    go2.transform.Rotate(Vector3.forward, 180.0F);
                    Destroy(go1, 0.5F);
                    Destroy(go2, 0.5F);

                    h = true;
                }
            }

            if (h)
            {
                StartCoroutine(HitSuccessEffect(0.25F, 0.1F));

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(0.3f, 0.1f);
                }
            }
        }
    }

    int CalcDamage(float damage)
    {
        return Mathf.RoundToInt(damage * (1.0F + playerSkillStat.atk * 0.01F * (float)parryComboCount));
    }

    IEnumerator IRPhase(float seconds)
    {
        GameObject go = (GameObject)Instantiate(Resources.Load("bubbleo"), playerObject.transform.position, Quaternion.identity, playerObject.transform);

        float prevArmorment = playerSkillStat.def;
        playerSkillStat.def *= 1.5F;

        yield return new WaitForSeconds(seconds);

        playerSkillStat.def = prevArmorment;
        Destroy(go);

        yield return null;
    }

    private void UpdateImage()
    {
        for (int i = 0; i < PlayerStatData.SkillCount; ++i)
        {
            if (playerSkillStat.currentSkills[i].type == SkillType.None)
            {
                skObjects[i].SetActive(false);
            }
            else
            {
                skObjects[i].SetActive(true);
                skImages[i].sprite = playerSkillStat.currentSkills[i].sprite;
            }
        }
    }

    public void Enqueue(SkillType skillType, Sprite sprite, int cost)
    {
        for (int i = 0; i < PlayerStatData.SkillCount; ++i)
        {
            if (playerSkillStat.currentSkills[i].type == skillType)
            {
                return;
            }
        }

        int idx = PlayerStatData.SkillCount;
        for (int i = PlayerStatData.SkillCount - 1; i >= 0; --i)
        {
            if (playerSkillStat.currentSkills[i].type == SkillType.None)
            {
                idx = i;
            }
        }

        if (idx < PlayerStatData.SkillCount)
        {
            playerSkillStat.currentSkills[idx].type = skillType;
            playerSkillStat.currentSkills[idx].sprite = sprite;
            playerSkillStat.currentSkills[idx].cost = cost;
        }
        else
        {
            for (int i = 0; i < PlayerStatData.SkillCount - 1; ++i)
            {
                playerSkillStat.currentSkills[i + 1] = playerSkillStat.currentSkills[i];
            }

            playerSkillStat.currentSkills[0].type = skillType;
            playerSkillStat.currentSkills[0].sprite = sprite;
            playerSkillStat.currentSkills[0].cost = cost;
        }

        UpdateImage();
    }

    public void AddGem()
    {
        gem += 1;
        gemText.text = "Gems: " + gem;

        if (UnitStats.Instance.IsGameCleared)
            ProgramStarter.Instance.SaveGemData(gem);
    }

    IEnumerator HitSuccessEffect(float duration, float slowMoFactor)
    {
        Time.timeScale = slowMoFactor;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1.0f;
    }
}