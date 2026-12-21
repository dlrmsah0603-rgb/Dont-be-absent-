using UnityEngine;
using System.Collections.Generic;

[System.Serializable] // ★★★ 이거 필수! 없으면 저장 안 됨!
public class UnitStat
{
    public int id;
    public int level;
    public UnitStat(int i, int l)
    {
        id = i;
        level = l;
    }
}
[System.Serializable] // ★★★ 필수!
public class Units
{
    public List<UnitStat> units = new List<UnitStat>();
}
[System.Serializable] // ★★★ 이거 필수! 없으면 저장 안 됨!
public class PlayerStat
{
    public float attack;
    public float defence;
    public float cooltime;

    public PlayerStat(float attackk, float defencee, float cooltimee)
    {
        attack = attackk;
        defence = defencee;
        cooltime = cooltimee;
    }
}

public class ProgramStarter : MonoBehaviour
{
    public static ProgramStarter Instance;

    void Awake()
    {
        // 1920x1080 해상도로 설정, 전체 화면 모드 (또는 창 모드)
        // true = 전체 화면, false = 창 모드
        Screen.SetResolution(1920, 1080, true);

        if (Instance == null)
        {
            Instance = this;
            if (!PlayerPrefs.HasKey("UnlockedStage"))
                ResetSaveData();
            DontDestroyOnLoad(this);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    
    public void ResetSaveData()
    {
        PlayerPrefs.DeleteAll();
        MoveScene.currentStage = 0;

        PlayerPrefs.SetInt("UnlockedStage", 0);//
        Debug.Log("UnlockedStage:" + PlayerPrefs.GetInt("UnlockedStage"));

        PlayerPrefs.SetString("PlayerStat", JsonUtility.ToJson(new PlayerStat(0f, 0f, 0f), true)); //
        Debug.Log("PlayerStat: " + PlayerPrefs.GetString("PlayerStat"));

        PlayerPrefs.SetInt("Gem", 0); //
        //PlayerPrefs.SetInt("Gem", 100);
        Debug.Log("Gem: " + PlayerPrefs.GetInt("Gem"));

        List<UnitStat> unitList = new List<UnitStat>();
        unitList.Add(new UnitStat(1, 1));
        unitList.Add(new UnitStat(2, 1));
        unitList.Add(new UnitStat(3, 1));
        unitList.Add(new UnitStat(4, 1));
        unitList.Add(new UnitStat(5, 1));
        unitList.Add(new UnitStat(6, 1));

        Units units = new Units();
        units.units = unitList;

        PlayerPrefs.SetString("UnitStat", JsonUtility.ToJson(units, true)); //
        Debug.Log("UnitStat: " + PlayerPrefs.GetString("UnitStat"));

        PlayerPrefs.SetInt("TotalDeathCount", 0);
        PlayerPrefs.SetInt("TotalParryCount", 0); ;
        PlayerPrefs.SetInt("TotalParryFailCount", 0);

        PlayerPrefs.Save();
    }

    public int GetUnlockedStageData()
    {
        return PlayerPrefs.GetInt("UnlockedStage", 1);
    }
    public PlayerStat GetPlayerStatData()
    {
        return JsonUtility.FromJson<PlayerStat>(PlayerPrefs.GetString("PlayerStat"));
    }
    public int GetGemData()
    {
        return PlayerPrefs.GetInt("Gem", 0);
    }
    public Units GetUnitsData()
    {
        return JsonUtility.FromJson<Units>(PlayerPrefs.GetString("UnitStat"));
    }
    public int GetTotalDeathCountData()
    {
        return PlayerPrefs.GetInt("TotalDeathCount");
    }
    public int GetTotalParryCountData()
    {
        return PlayerPrefs.GetInt("TotalParryCount");
    }
    public int GetTotalParryFailCountData()
    {
        return PlayerPrefs.GetInt("TotalParryFailCount");
    }

    public void SaveUnlockedStageData(int unlockedStage)
    {
        PlayerPrefs.SetInt("UnlockedStage", unlockedStage);
        PlayerPrefs.Save();
    }
    public void SavePlayerData(float attackk, float defencee, float cooltimee)
    {
        PlayerPrefs.SetString("PlayerStat", JsonUtility.ToJson(new PlayerStat(attackk, defencee, cooltimee), true));
        PlayerPrefs.Save();
    }
    public void SaveGemData(int gem)
    {
        PlayerPrefs.SetInt("Gem", gem);
        PlayerPrefs.Save();
    }
    public void SaveUnitsData(Units units)
    {
        PlayerPrefs.SetString("UnitStat", JsonUtility.ToJson(units, true));
        PlayerPrefs.Save();
    }

    public void AddCount(string dataName)
    {
        PlayerPrefs.SetInt(dataName, PlayerPrefs.GetInt(dataName) + 1);
        PlayerPrefs.Save();
    }
}