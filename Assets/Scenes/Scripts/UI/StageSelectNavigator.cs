using UnityEngine;
using UnityEngine.SceneManagement; // 씬 관리를 위해 필수!

public class StageSelectNavigator : MonoBehaviour
{
    // 스킬 트리 씬으로 이동
    public void GoToSkillTree()
    {
        // "SkillTreeScene" 씬으로 이동 (씬 이름 확인!)
        SceneManager.LoadScene("SkillTreeScene");
    }

    // DNA 연구소 씬으로 이동
    public void GoToDNALab()
    {
        // "DNALabScene" 씬으로 이동 (씬 이름 확인!)
        SceneManager.LoadScene("DNALabScene");
    }

    // 게임 스테이지 씬으로 이동
    public void GoToGameStage()
    {
        // "GameStageScene" 씬으로 이동 (씬 이름 확인!)
        SceneManager.LoadScene("GameStageScene");
    }
}