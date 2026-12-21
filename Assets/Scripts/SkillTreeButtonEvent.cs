using UnityEngine;

public class SkillTreeButtonEvent : MonoBehaviour
{
    public static bool IsSkillTreeOpen { get; private set; } = false;

    [SerializeField]
    private GameObject[] _nodeObjects;

    private bool _toggleState = false;

    private void Awake()
    {
        IsSkillTreeOpen = false;
        _toggleState = false;
    }

    private void OnDestroy()
    {
        if (IsSkillTreeOpen && _toggleState)
            IsSkillTreeOpen = false;
    }

    public void SetSkillTreeOpen(bool open)
    {
        _toggleState = open;
        IsSkillTreeOpen = open;

        for (int i = 0; i < _nodeObjects.Length; i++)
        {
            if (_nodeObjects[i] != null)
                _nodeObjects[i].SetActive(open);
        }

        if (open)
        {
            Time.timeScale = 0f;
        }
        else if (!PauseManager.IsPaused)
        {
            Time.timeScale = 1f;
        }
    }

    public void ClickEvent()
    {
        if (PauseManager.IsPaused)
            return;

        SetSkillTreeOpen(!_toggleState);
    }

    public void Update()
    {
        if (_toggleState) Time.timeScale = 0f;

        if (!PauseManager.IsPaused && Input.GetKeyDown(KeyCode.Tab))
        {
            SetSkillTreeOpen(!_toggleState);
        }
    }
}
