using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Character Database", fileName = "CharacterDatabase")]
public class CharacterDatabase : ScriptableObject
{
    public List<CharacterData> characters = new List<CharacterData>();
}
