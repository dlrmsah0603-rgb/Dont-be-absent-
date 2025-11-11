using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class AutoSelector : MonoBehaviour
{
    [SerializeField]
    private Sprite[] sprites;

    private Image myImage;
    private Material myMaterial;

    void Start()
    {
        myImage = GetComponent<Image>();

        int idx = Random.Range(0, sprites.Length);
        myImage.sprite = sprites[idx];

        //int idx = Random.Range(0, sprites.Length);
        //myMaterial = new Material(myImage.material);

        //myMaterial.SetTexture("_BaseMap", sprites[idx].texture);

        //myImage.material = myMaterial;
    }
}
