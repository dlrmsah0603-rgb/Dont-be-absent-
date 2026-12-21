using UnityEngine;
using UnityEngine.UI;

static public class MaterialInstanceUtility
{
    static public void BindMaterialInstanceFloat(ref Image image, ref Material material, string constantBuffer, float value)
    {
        if (image == null) return;
        if (material == null)
        {
            material = new Material(image.material);
            image.material = material;
        }
        material.SetFloat(constantBuffer, value);
    }

    static public void BindMaterialInstanceInt(ref Image image, ref Material material, string constantBuffer, int value)
    {
        if (image == null) return;
        if (material == null)
        {
            material = new Material(image.material);
            image.material = material;
        }
        material.SetInteger(constantBuffer, value);
    }

    static public void BindMaterialInstanceTexture(ref Image image, ref Material material, string constantBuffer, Texture value)
    {
        if (image == null) return;
        if (material == null)
        {
            material = new Material(image.material);
            image.material = material;
        }
        material.SetTexture(constantBuffer, value);
    }
}
