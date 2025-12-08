using TMPro;
using UnityEngine;

public class GaugeManager : MonoBehaviour
{
    [SerializeField]
    private GameObject textObject;
    private TMP_Text text;

    [SerializeField]
    private GameObject[] gaugeBars;

    private static int MAX_GAUGEBAR_COUNT = 10;
    public int gaugeBarCount = 0;

    private void Start()
    {
        text = textObject.GetComponent<TMP_Text>();
        UpdateText();
    }

    private void Update()
    {
        
    }

    public void AddCount(int count)
    {
        gaugeBarCount = Mathf.Min(gaugeBarCount + count, 10);
        UpdateText();
    }

    public void SubCount(int count)
    {
        gaugeBarCount = Mathf.Max(gaugeBarCount - count, 0);
        UpdateText();
    }

    private void UpdateText()
    {
        for (int i = 0; i < gaugeBarCount; i++)
        {
            if (gaugeBars[i] != null)
                gaugeBars[i].SetActive(true);
        }

        for (int i = gaugeBarCount; i < MAX_GAUGEBAR_COUNT; i++)
        {
            if (gaugeBars[i] != null)
                gaugeBars[i].SetActive(false);
        }

        text.text = $"{gaugeBarCount} / 10";
    }
}
