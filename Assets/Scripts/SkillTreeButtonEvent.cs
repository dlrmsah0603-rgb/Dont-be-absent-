using UnityEngine;

public class SkillTreeButtonEvent : MonoBehaviour
{
    [SerializeField]
    private GameObject[] _nodeObjects;

    private bool _toggleState = false;

    public void ClickEvent()
    {
        for (int i = 0; i < _nodeObjects.Length; i++)
        {
            _nodeObjects[i].SetActive(true);
        }
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Debug.Log("123");
            _toggleState = !_toggleState;

            if (_toggleState)
            {
                for (int i = 0; i < _nodeObjects.Length; i++)
                {
                    _nodeObjects[i].SetActive(true);
                    Time.timeScale = 0f;
                }
            }
            else
            {
                for (int i = 0; i < _nodeObjects.Length; i++)
                {
                    _nodeObjects[i].SetActive(false);
                    Time.timeScale = 1f;
                }
            }
        }
    }
}
