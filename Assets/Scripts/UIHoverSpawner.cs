using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverSpawner : MonoBehaviour
{
    public Canvas canvas;             // 임시 UI를 붙일 캔버스
    public GameObject tempUIPrefab;   // 생성할 UI Prefab

    private GameObject currentTempUI;
    private GameObject lastHoveredNode;

    // HARD CODE
    private TMP_Text text;

    private SkillStatData cachedSkillStats;

    void Start()
    {
    }

    public GameObject GetUIObjectUnderMouse()
    {
        if (EventSystem.current == null)
            return null;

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
        if (EventSystem.current == null)
            return;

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
                    text = currentTempUI.transform.Find("Text").GetComponent<TMP_Text>();
                }

                if (lastHoveredNode != obj)
                {
                    lastHoveredNode = obj;
                    cachedSkillStats = obj.transform.Find("Button").GetComponent<AutoSelector>().skillStat;
                    if (cachedSkillStats != null && text != null)
                    {
                        if (cachedSkillStats.type == SkillNodeType.DefenseUp)
                        {
                            text.text = $"{cachedSkillStats.name}\nDEF ▲ +{cachedSkillStats.def}%\nMoney {cachedSkillStats.money}$";
                        }
                        else if (cachedSkillStats.type == SkillNodeType.PowerUp)
                        {
                            text.text = $"{cachedSkillStats.name}\nATK ▲ +{cachedSkillStats.atk}%\nMoney {cachedSkillStats.money}$";
                        }
                        else if (cachedSkillStats.type == SkillNodeType.CoolDown)
                        {
                            text.text = $"{cachedSkillStats.name}\nCTM ▼ -{cachedSkillStats.cd}s\nMoney {cachedSkillStats.money}$";
                        }
                        else if (cachedSkillStats.type == SkillNodeType.Skill)
                        {
                            text.text = $"{cachedSkillStats.name}\n{cachedSkillStats.description}\nMoney {cachedSkillStats.money}$\nCost {cachedSkillStats.cost}";
                        }
                    }
                }

                // 마우스 따라 움직이게
                currentTempUI.transform.position = mousePos + new Vector2(0.0F, 110.0F);
            }
            else
            {
                if (currentTempUI != null)
                {
                    Destroy(currentTempUI);
                    currentTempUI = null;
                    text = null;
                }
                lastHoveredNode = null;
            }
        }
        else
        {
            if (currentTempUI != null)
            {
                Destroy(currentTempUI);
                currentTempUI = null;
                text = null;
            }
            lastHoveredNode = null;
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }
}
