using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AutoSelector : MonoBehaviour
{
    [SerializeField]
    private Sprite[] sprites;

    private Image myImage;
    private Material myMaterial;

    public SkillStatData skillStat;

    void Start()
    {
        myImage = GetComponent<Image>();

        int idx = Random.Range(0, sprites.Length);
        myMaterial = new Material(myImage.material);
        myMaterial.SetTexture("_BaseMap", sprites[idx].texture);

        myMaterial = myImage.material;
    }

    public void UploadSprite(SkillStatData stat)
    {
        if (myImage == null)
            myImage = GetComponent<Image>();

        skillStat = stat;

        MaterialInstanceUtility.BindMaterialInstanceTexture(ref myImage, ref myMaterial, "_BaseMap", skillStat.sprite.texture);
    }
}
