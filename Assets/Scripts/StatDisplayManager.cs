using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatDisplayManager : MonoBehaviour
{
    [SerializeField]
    private GameObject go_text;

    private TMP_Text text;

    void Start()
    {
        text = go_text.GetComponent<TMP_Text>();
    }

    void Update()
    {
        text.text = $"DEF {GameManager.Instance.playerSkillStat.def}%\nCOOLDOWN -{GameManager.Instance.playerSkillStat.cd}s";
    }
}
