using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class AutoSelector : MonoBehaviour
{
    [SerializeField]
    private Sprite[] sprites;

    void Start()
    {
        int idx = Random.Range(0, sprites.Length);
        GetComponent<Image>().sprite = sprites[idx];
    }

    void Update()
    {
        
    }
}
