using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class UIHoverSpawner : MonoBehaviour
{
    public Canvas canvas;             // 임시 UI를 붙일 캔버스
    public GameObject tempUIPrefab;   // 생성할 UI Prefab

    private GameObject currentTempUI;

    // HARD CODE
    List<string> texts = new List<string>();
    int cnt = 0;
    private TMP_Text text;

    private SkillStatData cachedSkillStats;

    void Start()
    {
        texts.Add("ATK ▲ +14%\r\nArmor ▲ +0%\r\nRiposte Breaker");
        texts.Add("ATK ▲ +0%\r\nArmor ▲ +10%\r\nGuarded Parry");
        texts.Add("ATK ▲ +9%\r\nArmor ▲ +0%\r\nTwin Edge Parry");
        texts.Add("ATK ▲ +0%\r\nArmor ▲ +7%\r\nSilent Deflect");
    }

    public GameObject GetUIObjectUnderMouse()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        if (results.Count > 1)
            return results[1].gameObject;  // 가장 위에 있는 UI

        return null;
    }

    void Update()
    {
        // 마우스 위치 가져오기
        Vector2 mousePos = Input.mousePosition;
        
        if (IsPointerOverUI())
        {
            GameObject obj = GetUIObjectUnderMouse();
            
            if (obj != null && obj.name == "Rect(Clone)")
            {
                if (currentTempUI == null)
                {
                    // 임시 UI 생성
                    currentTempUI = Instantiate(tempUIPrefab, canvas.transform);
                    if(text == null)
                        text = currentTempUI.transform.Find("Text").GetComponent<TMP_Text>();

                    cachedSkillStats = obj.transform.Find("Button").GetComponent<AutoSelector>().skillStat;
                    text.text = $"DEF ▲ +{cachedSkillStats.def}%\nCoolTime ▼ -{cachedSkillStats.cd}s\n{cachedSkillStats.name}";
                    currentTempUI.transform.position = mousePos + new Vector2(0.0F, 110.0F);
                }
                else
                {
                    // 마우스 따라 움직이게
                    currentTempUI.transform.position = mousePos + new Vector2(0.0F, 110.0F);
                }
            }
            else
            {
                Destroy(currentTempUI);
            }
        }
        else
        {
            if (currentTempUI != null)
            {
                Destroy(currentTempUI);
                text = null;
                cnt = (cnt + 1) % texts.Count;
            }
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }
}
