using UnityEngine;

[CreateAssetMenu(menuName = "Game/Character", fileName = "NewCharacter")]
public class CharacterData : ScriptableObject
{
    [Header("ID & Name")]
    public string id;              
    public string displayName;      

    [Header("Visuals")]
    public Sprite portrait;         

    [Header("Base Stats")]
    public int maxHealth = 100;     
    public int power = 10;          
    public float attackSpeed = 1f;  
    public float moveSpeed = 3f;    

    [Header("Description")]
    [TextArea] public string description;
}
