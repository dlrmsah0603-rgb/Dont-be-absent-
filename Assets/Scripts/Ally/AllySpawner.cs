using UnityEngine;
using UnityEngine.UI; // Button, Image를 사용하기 위해 필수!

public class AllySpawner : MonoBehaviour
{
    // Inspector 창에서 연결할 변수들
    public GameObject allyPrefab;
    public Transform spawnPoint;
    public GameObject LockerIcon;
    public int unitCost = 50;
    public Button spawnButton; // 실제 버튼 오브젝트 (필수 연결)

    public AudioSource audioSource;
    public AudioClip spawnSFX;
    public AudioClip spawnFailedSFX;

    private Image buttonImage; // 버튼의 이미지 컴포넌트 (자동으로 찾음)
    private Color normalColor; // 버튼의 'Normal' 상태 색상
    private Color pressedColor;
    private Color disabledColor; // 버튼의 'Disabled' 상태 색상
    private PlayerStats playerStats;

    void Start()
    {
        playerStats = PlayerStats.Instance;
        if (playerStats == null)
        {
            Debug.LogError("PlayerStats 인스턴스를 찾을 수 없습니다!");
        }

        if (spawnButton == null)
        {
            Debug.LogError("AllySpawner 스크립트에 spawnButton이 연결되지 않았습니다!");
            return;
        }

        // 1. 버튼의 'Image' 컴포넌트와 '색상' 정보 가져오기
        buttonImage = spawnButton.GetComponent<Image>();
        normalColor = spawnButton.colors.normalColor;
        pressedColor = spawnButton.colors.pressedColor;
        disabledColor = spawnButton.colors.disabledColor;

        // 2. ★★★ 중요: 버튼의 자동 색상 변경 기능을 끈다 ★★★
        // 이렇게 하면 'interactable'이 true여도 우리가 수동으로 색을 바꿀 수 있습니다.
        //spawnButton.transition = Selectable.Transition.None;
    }

    void Update()
    {
        if (playerStats == null || buttonImage == null) return; // 안전 장치

        // 3. 골드 상태에 따라 'Image'의 'color'를 수동으로 변경
        if (playerStats.GetCurrentGold() >= unitCost)
        {
            // 골드가 충분하면 '보통 색'
            buttonImage.color = normalColor;
        }
        else
        {
            // 골드가 부족하면 '비활성 색'으로 수동 변경
            buttonImage.color = disabledColor;
        }

        if (LockerIcon.activeSelf == true)
        {
            spawnButton.interactable = false;
        }
        else
        {
            spawnButton.interactable = true;
        }
        // 4. ★★★ 중요: 버튼은 '항상' 클릭 가능한 상태(interactable = true)로 둡니다.
        // (이 스크립트는 더 이상 interactable을 건드리지 않습니다)
    }

    // 5. SpawnAlly 함수는 수정할 필요가 없습니다.
    // 버튼이 항상 클릭 가능하므로, 골드가 부족할 때 클릭하면
    // 이 함수가 호출되고, SpendGold(false)가 반환되어
    // PlayerStats에서 경고 텍스트를 띄울 겁니다.
    public void SpawnAlly()
    {
        if (allyPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Ally Prefab 또는 Spawn Point가 설정되지 않았습니다!");
            return;
        }

        if (playerStats != null && playerStats.SpendGold(unitCost))
        {
            // (성공)
            Instantiate(allyPrefab, spawnPoint.position, Quaternion.identity);
            audioSource.PlayOneShot(spawnSFX);
            Debug.Log("아군이 생성되었습니다!");
        }
        else
        {
            // (실패) -> PlayerStats가 알아서 경고창 띄움
            audioSource.PlayOneShot(spawnFailedSFX);
            Debug.Log("골드가 부족하여 유닛을 생성할 수 없습니다.");
        }
    }
}