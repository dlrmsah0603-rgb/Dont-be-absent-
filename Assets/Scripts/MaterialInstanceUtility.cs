using UnityEngine;
using UnityEngine.UI;

static public class MaterialInstanceUtility
{
    static public void BindMaterialInstanceFloat(ref Image image, ref Material material, string constantBuffer, float value)
    {
        material = new Material(image.material);
        material.SetFloat(constantBuffer, value);
        image.material = material;
    }

    static public void BindMaterialInstanceInt(ref Image image, ref Material material, string constantBuffer, int value)
    {
        material = new Material(image.material);
        material.SetInteger(constantBuffer, value);
        image.material = material;
    }

    static public void BindMaterialInstanceTexture(ref Image image, ref Material material, string constantBuffer, Texture value)
    {
        material = new Material(image.material);
        material.SetTexture(constantBuffer, value);
        image.material = material;
    }
}
