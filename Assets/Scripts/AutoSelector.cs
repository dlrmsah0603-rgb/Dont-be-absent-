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
        if (myImage == null)
            myImage = GetComponent<Image>();

        if (skillStat == null && sprites != null && sprites.Length > 0)
        {
            int idx = Random.Range(0, sprites.Length);
            MaterialInstanceUtility.BindMaterialInstanceTexture(ref myImage, ref myMaterial, "_BaseMap", sprites[idx].texture);
        }
    }

    private void OnDestroy()
    {
        if (myMaterial != null)
            Destroy(myMaterial);
    }

    public void UploadSprite(SkillStatData stat)
    {
        if (myImage == null)
            myImage = GetComponent<Image>();

        skillStat = stat;

        MaterialInstanceUtility.BindMaterialInstanceTexture(ref myImage, ref myMaterial, "_BaseMap", skillStat.sprite.texture);
    }
}
