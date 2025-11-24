using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class GradientAnimator : MonoBehaviour
{
    public Image nodeShaderOuterImage;
    public Image nodeShaderInnerImage;
    public Image lineShaderOuterImage;
    public Image lineShaderInnerImage;

    // CB
    public int visitMode = 0;
    public Vector3 dir;
    public Vector3 center;

    private float maxTime = 1.0F;
    private float currTime = 1.0F;
    private float proceed = 0.0F;

    void Start()
    {
        Material myMaterial = new Material(nodeShaderOuterImage.material);
        nodeShaderOuterImage.material = myMaterial;
    }

    private void Update()
    {
        if (currTime >= maxTime)
        {

        }
        else if(proceed < 1.0F)
        {
            currTime += Time.deltaTime;
            proceed = currTime / maxTime;

            nodeShaderOuterImage.material.SetFloat("_proceed", proceed);
            lineShaderOuterImage.material.SetFloat("_proceed", proceed);
            lineShaderInnerImage.material.SetFloat("_proceed", proceed);
        }
    }

    public void BeginAnimate()
    {
        if (nodeShaderOuterImage == null || nodeShaderInnerImage == null || lineShaderOuterImage == null || lineShaderInnerImage == null)
            return;

        currTime = 0.0F;
        nodeShaderOuterImage.material.SetInteger("_visitMode", 1);
        nodeShaderInnerImage.material.SetInteger("_visitMode", 2);
        lineShaderOuterImage.material.SetInteger("_visitMode", 1);
        lineShaderInnerImage.material.SetInteger("_visitMode", 1);
    }

    public void ConvertOn(int visitMode)
    {
        nodeShaderOuterImage.material.SetFloat("_proceed", 1.0F);
        lineShaderOuterImage.material.SetFloat("_proceed", 1.0F);
        lineShaderInnerImage.material.SetFloat("_proceed", 1.0F);

        nodeShaderOuterImage.material.SetInteger("_visitMode", visitMode);
        nodeShaderInnerImage.material.SetInteger("_visitMode", visitMode);
        lineShaderOuterImage.material.SetInteger("_visitMode", visitMode);
        lineShaderInnerImage.material.SetInteger("_visitMode", visitMode);
    }
}
