using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MoveScene : MonoBehaviour
{
    public TextMeshProUGUI warningText;
    private Coroutine warningCoroutine;

    public int stageNum = 0;
    public static int currentStage = 0;

    public enum scene { 
        MainMenuScene,
        OptionScene,
        StageSelectScene,
        DNALabScene,
        SkillTreeScene,
        GameStageScene,
        CreditScene,
        StoryScene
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
        {
            if (ProgramStarter.Instance.GetUnlockedStageData() == 0)
                destinationScene = "StoryScene";
            else
                destinationScene = "StageSelectScene";
        }

        else if (destination == scene.DNALabScene)
            destinationScene = "DNALabScene";

        else if (destination == scene.SkillTreeScene)
            destinationScene = "Skill_Tree";

        else if (destination == scene.GameStageScene)
        {
            if (PlayerPrefs.HasKey("UnlockedStage") && stageNum <= ProgramStarter.Instance.GetUnlockedStageData())
            {
                destinationScene = "GameStageScene";
                currentStage = stageNum;
            }
            else if (!PlayerPrefs.HasKey("UnlockedStage"))
            {
                TriggerWarning("저장 정보가 없습니다.");
                return;
            }
            else
            {
                TriggerWarning("이전 스테이지를 먼저 클리어해주십시오.");
                return;
            }
        }

        else if (destination == scene.CreditScene)
            destinationScene = "CreditScene";

        else if (destination == scene.StoryScene)
        {
            if (GameManager.Instance != null && UnitStats.Instance != null && UnitStats.Instance.IsGameCleared)
                GameManager.Instance.SaveGems();

            PlayerPrefs.Save();
            destinationScene = "StoryScene";
        }

        SceneManager.LoadScene(destinationScene);
    }

    public void TriggerWarning(string message)
    {
        if (warningText == null) return;
        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
        }
        warningCoroutine = StartCoroutine(ShowWarningText(message));
    }

    IEnumerator ShowWarningText(string message)
    {
        warningText.gameObject.SetActive(true);
        warningText.text = message;
        warningText.color = new Color(warningText.color.r, warningText.color.g, warningText.color.b, 1);

        yield return new WaitForSeconds(1.0f);

        float fadeDuration = 1f;
        float timer = 0f;
        Color startColor = warningText.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            warningText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        warningText.text = "";
        warningText.gameObject.SetActive(false);
    }
}