using UnityEngine;
using UnityEngine.UI;

public class SemiAS : MonoBehaviour
{
    [SerializeField]
    private string lineName = "Line";
    [SerializeField]
    private string childName = "Bar";

    [SerializeField]
    private Sprite lineImage;
    [SerializeField]
    private Sprite childImage;

    private Image myImage;
    private Material myMaterial;

    void Start()
    {
        myImage = GetComponent<Image>();
        myMaterial = new Material(myImage.material);

        if (gameObject.name == lineName || gameObject.name == lineName + "(Clone)")
        {
            myMaterial.SetTexture("_BaseMap", lineImage.texture);
            myImage.material = myMaterial;
        }
        else if (gameObject.name == childName || gameObject.name == childName + "(Clone)")
        {
            myMaterial.SetTexture("_BaseMap", childImage.texture);
            myImage.material = myMaterial;
        }
    }
}
