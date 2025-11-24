using System.Collections.Generic;
using UnityEngine;

public enum SkillType
{
    PowerUp,
    DefenseUp,
    CoolDown,
    Skill,
}

[System.Serializable]
public class SkillStatData
{
    public string name;
    public Sprite sprite;

    public SkillType type;
    public float weight;

    public float atk;
    public float def;
    public float cd;
}

[CreateAssetMenu(fileName = "SkillStat", menuName = "Scriptable Objects/SkillStat")]
public class SkillStat : ScriptableObject
{
    public List<SkillStatData> skills = new List<SkillStatData>();
}
