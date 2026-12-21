using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StoryManager : MonoBehaviour
{
    [Header("UI Reference")]
    public Image displayImage; // 이미지를 띄울 UI Image

    // ★★★ [수정] Header를 여기서 지웠습니다! ★★★
    // 인스펙터에서 스테이지별로 이미지 리스트를 관리하기 위한 클래스
    [System.Serializable]
    public class StageStoryData
    {
        public string stageName; // 구분을 위한 이름 (예: Stage 1)
        public List<Sprite> storyImages; // 해당 스테이지의 스토리 이미지들
    }

    // ★★★ [수정] Header를 여기로 옮겼습니다! (변수 바로 위) ★★★
    [Header("Story Data")]
    public List<StageStoryData> allStageStories; // 전체 스테이지 스토리 목록

    [Header("Next Scene Settings")]
    public string nextSceneName = "StageSelectScene"; // 스토리 끝나고 넘어갈 씬 이름

    private Queue<Sprite> currentSequence = new Queue<Sprite>(); // 현재 진행 중인 이미지 큐
    private int playingStoryIndex = 0;

    void Start()
    {
        // 1. 현재 스테이지 정보 가져오기 (ProgramStarter)
        int unlockedStage = 0;

        if (ProgramStarter.Instance != null)
        {
            unlockedStage = ProgramStarter.Instance.GetUnlockedStageData();
        }
        else
        {
            Debug.LogWarning("ProgramStarter가 없습니다. 테스트를 위해 0번(첫번째) 스토리를 재생합니다.");
        }

        if (unlockedStage == 0)
            playingStoryIndex = 0;
        else if (MoveScene.currentStage > 0)
            playingStoryIndex = MoveScene.currentStage;
        else
            playingStoryIndex = unlockedStage;

        // 2. 해당 스테이지의 스토리 로드
        LoadStory(playingStoryIndex);
    }

    void Update()
    {
        // 3. 스페이스바 또는 마우스 왼쪽 클릭 시 다음 이미지
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayClickSound();
            ShowNextImage();
        }
    }

    void LoadStory(int stageIndex)
    {
        // 인덱스 범위 체크 (데이터가 없으면 실행 안 함)
        if (stageIndex < 0 || stageIndex >= allStageStories.Count)
        {
            Debug.LogError($"스테이지 {stageIndex}에 해당하는 스토리 데이터가 없습니다! 인스펙터를 확인하세요.");
            EndStory(); // 데이터 없으면 바로 게임 시작
            return;
        }

        // 해당 스테이지의 이미지 리스트를 큐(Queue)에 담기
        List<Sprite> selectedImages = allStageStories[stageIndex].storyImages;

        currentSequence.Clear();
        foreach (Sprite img in selectedImages)
        {
            currentSequence.Enqueue(img);
        }

        // 첫 번째 이미지 보여주기
        ShowNextImage();
    }

    void ShowNextImage()
    {
        // 보여줄 이미지가 남았다면
        if (currentSequence.Count > 0)
        {
            Sprite nextSprite = currentSequence.Dequeue();
            displayImage.sprite = nextSprite;
        }
        else
        {
            // 이미지를 다 봤다면 스토리 종료
            EndStory();
        }
    }

    void EndStory()
    {
        if (ProgramStarter.Instance == null)
        {
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        int unlockedStage = ProgramStarter.Instance.GetUnlockedStageData();

        if (playingStoryIndex == 0)
        {
            SceneManager.LoadScene("TutorialScene");
            return;
        }
        if (playingStoryIndex == 5)
        {
            SceneManager.LoadScene("CreditScene");
            return;
        }

        Debug.Log("스토리 종료! 게임 씬으로 이동합니다." + playingStoryIndex);
        if (playingStoryIndex == unlockedStage && unlockedStage < 5)
        {
            ProgramStarter.Instance.SaveUnlockedStageData(unlockedStage + 1);
        }
        SceneManager.LoadScene(nextSceneName);
    }
}