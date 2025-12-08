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

    private Material nodeOuterMat;
    private Material nodeInnerMat;
    private Material lineOuterMat;
    private Material lineInnerMat;

    // CB
    public Vector3 dir;
    public Vector3 center;

    private float maxTime = 1.0F;
    private float currTime = 1.0F;
    private float proceed = 0.0F;

    // Stat System
    public SkillStatData skillStat;

    private IDRecognizer idRcgnzr;
    private BSP bspPointer;

    void Start()
    {
        // Stat System
        skillStat = GetComponent<AutoSelector>().skillStat;

        idRcgnzr = transform.parent.GetComponent<IDRecognizer>();
        bspPointer = GameObject.Find("BSPSystem").GetComponent<BSP>();

        // Mat
        nodeOuterMat = new Material(nodeShaderOuterImage.material);
        nodeShaderOuterImage.material = nodeOuterMat;

        nodeInnerMat = new Material(nodeShaderInnerImage.material);
        nodeShaderInnerImage.material = nodeInnerMat;

        lineOuterMat = new Material(lineShaderOuterImage.material);
        lineShaderOuterImage.material = lineOuterMat;

        lineInnerMat = new Material(lineShaderInnerImage.material);
        lineShaderInnerImage.material = lineInnerMat;
    }

    private void Update()
    {
        if (currTime >= maxTime)
        {
            if (idRcgnzr.visit == 0)
            {
                MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderOuterImage, ref nodeOuterMat, "_visitMode", 0);
                MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderInnerImage, ref nodeInnerMat, "_visitMode", 0);
                MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderOuterImage, ref lineOuterMat, "_visitMode", 0);
                MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderInnerImage, ref lineInnerMat, "_visitMode", 0);
            }
            else if (idRcgnzr.visit == 1)
            {
                MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderOuterImage, ref nodeOuterMat, "_visitMode", 2);
                MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderInnerImage, ref nodeInnerMat, "_visitMode", 2);
                MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderOuterImage, ref lineOuterMat, "_visitMode", 2);
                MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderInnerImage, ref lineInnerMat, "_visitMode", 2);
            }
        }
        else if(proceed < 1.0F)
        {
            currTime += Time.unscaledDeltaTime;
            proceed = currTime / maxTime;

            // 이게 왜 안되는진 모르겠네요..
            //MaterialInstanceUtility.BindMaterialInstanceFloat(ref nodeShaderOuterImage, ref nodeOuterMat, "_proceed", proceed);
            //MaterialInstanceUtility.BindMaterialInstanceFloat(ref lineShaderOuterImage, ref lineOuterMat, "_proceed", proceed);
            //MaterialInstanceUtility.BindMaterialInstanceFloat(ref lineShaderInnerImage, ref lineInnerMat, "_proceed", proceed);

            nodeShaderOuterImage.material.SetFloat("_proceed", proceed);
            lineShaderOuterImage.material.SetFloat("_proceed", proceed);
            lineShaderInnerImage.material.SetFloat("_proceed", proceed);
        }
    }

    public void BeginAnimate()
    {
        if (nodeShaderOuterImage == null || nodeShaderInnerImage == null || lineShaderOuterImage == null || lineShaderInnerImage == null)
            return;

        if (skillStat.money > GameManager.Instance.playerStats.currentGold)
            return;

        if (idRcgnzr.visit != 1)
            return;

        ObjectGroup group = bspPointer.tree.SearchAndCheckVisit(transform.parent.gameObject, bspPointer.tree.root);

        GameManager.Instance.playerStats.SpendGold(skillStat.money);

        currTime = 0.0F;

        MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderOuterImage, ref nodeOuterMat, "_visitMode", 1);
        MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderInnerImage, ref nodeInnerMat, "_visitMode", 2);
        MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderOuterImage, ref lineOuterMat, "_visitMode", 1);
        MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderInnerImage, ref lineInnerMat, "_visitMode", 1);

        // Stat System
        if (skillStat.type == SkillNodeType.PowerUp)
        {
            GameManager.Instance.playerSkillStat.atk += skillStat.atk;
        }
        else if (skillStat.type == SkillNodeType.DefenseUp)
        {
            GameManager.Instance.playerSkillStat.def += skillStat.def;
        }
        else if (skillStat.type == SkillNodeType.CoolDown)
        {
            GameManager.Instance.playerSkillStat.cd += skillStat.cd;
        }
        else if (skillStat.type == SkillNodeType.Skill)
        {
            //GameManager.Instance.playerSkillStat.availableSkills[(int)(skillStat.skillType)] = true;
            GameManager.Instance.Enqueue(skillStat.skillType, skillStat.sprite, skillStat.cost);
        }
    }

    public void ConvertOn(int visitMode)
    {
        MaterialInstanceUtility.BindMaterialInstanceFloat(ref nodeShaderOuterImage, ref nodeOuterMat, "_proceed", 1.0F);
        MaterialInstanceUtility.BindMaterialInstanceFloat(ref lineShaderOuterImage, ref lineOuterMat, "_proceed", 1.0F);
        MaterialInstanceUtility.BindMaterialInstanceFloat(ref lineShaderInnerImage, ref lineInnerMat, "_proceed", 1.0F);

        MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderOuterImage, ref nodeOuterMat, "_visitMode", visitMode);
        MaterialInstanceUtility.BindMaterialInstanceInt(ref nodeShaderInnerImage, ref nodeInnerMat, "_visitMode", visitMode);
        MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderOuterImage, ref lineOuterMat, "_visitMode", visitMode);
        MaterialInstanceUtility.BindMaterialInstanceInt(ref lineShaderInnerImage, ref lineInnerMat, "_visitMode", visitMode);
    }
}
