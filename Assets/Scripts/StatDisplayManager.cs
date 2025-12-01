using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatDisplayManager : MonoBehaviour
{
    [SerializeField]
    private GameObject mainTextObject;
    [SerializeField]
    private GameObject atkTextObject;
    [SerializeField]
    private GameObject defTextObject;
    [SerializeField]
    private GameObject cdTextObject;

    private TMP_Text atkText;
    private TMP_Text defText;
    private TMP_Text cdText;

    void Start()
    {
        atkText = atkTextObject.GetComponent<TMP_Text>();
        defText = defTextObject.GetComponent<TMP_Text>();
        cdText = cdTextObject.GetComponent<TMP_Text>();
        mainTextObject.SetActive(false);
    }

    void Update()
    {
        atkText.text = $"{GameManager.Instance.playerSkillStat.atk}%";
        defText.text = $"{GameManager.Instance.playerSkillStat.def}%";
        cdText.text = $"{GameManager.Instance.playerSkillStat.cd}s";

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            mainTextObject.SetActive(true);
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.RightShift))
        {
            mainTextObject.SetActive(false);
        }
    }
}
