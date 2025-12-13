using System.Collections.Generic;
using UnityEngine;

public enum SkillNodeType
{
    PowerUp,
    DefenseUp,
    CoolDown,
    Skill,
}

public enum SkillType : int
{
    None = 0,

    Shockwave_Slash,
    Sanctuary_Pulse,
    Parry_Chain_Breaker,

    Iron_Rebound,
    Reflection_Shot,

    Crimson_Cataclysm,
    
    Count,
}

[System.Serializable]
public class SkillStatData
{
    public string name;
    public Sprite sprite;

    public SkillNodeType type;
    public float weight;

    public float atk;
    public float def;
    public float cd;

    public string description;
    public SkillType skillType;
    public int money;
    public int cost;
}

[CreateAssetMenu(fileName = "SkillStat", menuName = "Scriptable Objects/SkillStat")]
public class SkillStat : ScriptableObject
{
    public List<SkillStatData> skills = new List<SkillStatData>();
}
