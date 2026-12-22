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

    // 占쏙옙 占쏙옙占쏙옙 占쏙옙占시듸옙 占쏙옙占쏙옙占쏙옙占쏙옙 占쏙옙호 (占썩본占쏙옙 1)
    public int currentStageIndex = 1;
    public int unlockedStage = 1;

    // 占시뤄옙占싱억옙 占쏙옙占쏙옙 占쏙옙占쏙옙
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

    private float irBonusDef = 0.0F;
    private Coroutine irPhaseCoroutine;
    private GameObject irBubbleObj;

    private GameObject firePoint;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 인스턴스 지정 및 유지
        Instance = this;

        currentStageIndex = MoveScene.currentStage;
        unlockedStage = ProgramStarter.Instance != null
            ? ProgramStarter.Instance.GetUnlockedStageData()
            : PlayerPrefs.GetInt("UnlockedStage", 1);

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
            Debug.Log("Q 스킬 사용");
            ExecuteSkill(playerSkillStat.currentSkills[0].type);
        }
        else if (Input.GetKeyDown(KeyCode.W) && playerSkillStat.currentSkills[1].type != SkillType.None && gaugeManager.gaugeBarCount >= playerSkillStat.currentSkills[1].cost)
        {
            gaugeManager.SubCount(playerSkillStat.currentSkills[1].cost);
            Debug.Log("W 스킬 사용");
            ExecuteSkill(playerSkillStat.currentSkills[1].type);
        }
        else if (Input.GetKeyDown(KeyCode.E) && playerSkillStat.currentSkills[2].type != SkillType.None && gaugeManager.gaugeBarCount >= playerSkillStat.currentSkills[2].cost)
        {
            gaugeManager.SubCount(playerSkillStat.currentSkills[2].cost);
            Debug.Log("E 스킬 사용");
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
                    int damage = CalcDamage(35.0F);
                    StrongEnemyAI strongEnemy = hit.GetComponent<StrongEnemyAI>();
                    if (strongEnemy != null)
                    {
                        hitFlag = true;
                        strongEnemy.ApplyStunAndDamage(0.5F, damage);
                        continue;
                    }

                    UnitStats normalEnemy = hit.GetComponent<UnitStats>();
                    if (normalEnemy != null)
                    {
                        hitFlag = true;
                        normalEnemy.TakeDamage(damage);
                    }
                }
            }

            if (hitFlag)
            {
                GameObject go = (GameObject)Instantiate(Resources.Load("AttackFx"), playerObject.transform.position, Quaternion.identity);
                Destroy(go, 0.4F);

                StartCoroutine(HitSuccessEffect(0.5F, 0F));// (0.5占쏙옙 占쏙옙占쏙옙 占쏙옙占쏙옙)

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
            float comboMultiplier = 1.0F + parryComboCount * 0.25F;
            int damage = CalcDamage(30.0F * comboMultiplier);

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    StrongEnemyAI strongEnemy = hit.GetComponent<StrongEnemyAI>();
                    if (strongEnemy != null)
                    {
                        strongEnemy.TakeDamage(damage);
                        continue;
                    }

                    UnitStats normalEnemy = hit.GetComponent<UnitStats>();
                    if (normalEnemy != null)
                    {
                        normalEnemy.TakeDamage(damage);
                    }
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
            if (irPhaseCoroutine != null)
            {
                StopCoroutine(irPhaseCoroutine);
                irPhaseCoroutine = null;
            }
            if (irBubbleObj != null)
            {
                Destroy(irBubbleObj);
                irBubbleObj = null;
            }
            irPhaseCoroutine = StartCoroutine(IRPhase(3.5F));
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

            SpriteRenderer playerSr = playerObject.GetComponent<SpriteRenderer>();
            bool facingRight = playerSr == null || playerSr.flipX;
            Vector3 shootDir = facingRight ? Vector3.right : Vector3.left;

            GameObject ammo = Instantiate((GameObject)Resources.Load("ammo"), firePoint.transform.position, Quaternion.identity);
            ammo.GetComponent<AmmoCycle>().originDir = shootDir;
            SpriteRenderer ammoSr = ammo.GetComponent<SpriteRenderer>();
            if (ammoSr != null)
                ammoSr.flipX = !facingRight;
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

                        // ???≪닔 ?댄럺??
                    }
                }
            }

            bool h = false;
            float finalDamage = 10.0F + totalSacrificedHP * damageMultiplier;
            int computedDamage = CalcDamage(finalDamage);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    bool damaged = false;
                    StrongEnemyAI enemy = hit.GetComponent<StrongEnemyAI>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(computedDamage);
                        damaged = true;
                    }
                    else
                    {
                        UnitStats normalEnemy = hit.GetComponent<UnitStats>();
                        if (normalEnemy != null)
                        {
                            normalEnemy.TakeDamage(computedDamage);
                            damaged = true;
                        }
                    }

                    if (damaged)
                    {
                        GameObject go1 = (GameObject)Instantiate(Resources.Load("blood_spt"), playerObject.transform.position, Quaternion.identity);
                        GameObject go2 = (GameObject)Instantiate(Resources.Load("blood_spt"), playerObject.transform.position, Quaternion.identity);
                        go2.transform.Rotate(Vector3.forward, 180.0F);
                        Destroy(go1, 0.5F);
                        Destroy(go2, 0.5F);

                        h = true;
                    }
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
        return Mathf.RoundToInt(damage * (1.0F + playerSkillStat.atk * 0.01F));
    }

    public float GetEffectiveDef()
    {
        return playerSkillStat.def + irBonusDef;
    }

    IEnumerator IRPhase(float seconds)
    {
        irBubbleObj = (GameObject)Instantiate(Resources.Load("bubbleo"), playerObject.transform.position, Quaternion.identity, playerObject.transform);
        irBonusDef = Mathf.Max(playerSkillStat.def * 0.5F, 30.0F);

        yield return new WaitForSeconds(seconds);

        irBonusDef = 0.0F;
        if (irBubbleObj != null)
        {
            Destroy(irBubbleObj);
            irBubbleObj = null;
        }
        irPhaseCoroutine = null;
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
            for (int i = PlayerStatData.SkillCount - 1; i > 0; --i)
            {
                playerSkillStat.currentSkills[i] = playerSkillStat.currentSkills[i - 1];
            }

            playerSkillStat.currentSkills[0] = new SkillData
            {
                type = skillType,
                sprite = sprite,
                cost = cost
            };
        }

        UpdateImage();
    }

    public void SaveGems()
    {
        if (ProgramStarter.Instance != null)
            ProgramStarter.Instance.SaveGemData(gem);
    }

    public void AddGem()
    {
        gem += 1;
        gemText.text = "Gems: " + gem;

        if (UnitStats.Instance != null && UnitStats.Instance.IsGameCleared)
            SaveGems();
    }

    IEnumerator HitSuccessEffect(float duration, float slowMoFactor)
    {
        Time.timeScale = slowMoFactor;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = (PauseManager.IsPaused || SkillTreeButtonEvent.IsSkillTreeOpen) ? 0f : 1.0f;
    }
}