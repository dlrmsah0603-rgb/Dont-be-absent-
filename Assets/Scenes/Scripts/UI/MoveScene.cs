using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveScene : MonoBehaviour
{
    public enum scene { 
        MainMenuScene,
        OptionScene,
        StageSelectScene,
        DNALabScene,
        SkillTreeScene,
        GameStageScene,
        CreditsScene
    };

    public scene destination;
    string destinationScene = "StageSelectScene";

    public void GoScene()
    {
        if (destination == scene.MainMenuScene)
            destinationScene = "MainMenuScene";

        else if (destination == scene.OptionScene)
            destinationScene = "OptionScene";

        else if (destination == scene.StageSelectScene)
            destinationScene = "StageSelectScene";

        else if (destination == scene.DNALabScene)
            destinationScene = "DNALabScene";

        else if (destination == scene.SkillTreeScene)
            destinationScene = "SkillTreeScene";

        else if (destination == scene.GameStageScene)
            destinationScene = "GameStageScene";
        else if (destination == scene.CreditsScene)
            destinationScene = "CreditsScene";

        SceneManager.LoadScene(destinationScene);
    }
}
