using UnityEngine;

public class StageManager : MonoBehaviour
{
    public GameObject[] locker = new GameObject[5];
    
    void Awake()
    {
        for (int i = 0; i < PlayerPrefs.GetInt("UnlockedStage"); i++)
            if (i < locker.Length && locker[i] != null)
                locker[i].SetActive(false);
    }
}
