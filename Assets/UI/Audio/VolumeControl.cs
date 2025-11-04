using UnityEngine;
using UnityEngine.Audio; // Audio Mixer를 제어하기 위해 필수!
using UnityEngine.UI;     // Slider를 제어하기 위해 필수!

public class VolumeControl : MonoBehaviour
{
    public AudioMixer masterMixer;
    public Slider volumeSlider;

    // PlayerPrefs에 저장할 때 사용할 고유 키(이름)
    private string volumeKey = "MasterVolume";

    void Start()
    {
        // 1. PlayerPrefs에서 저장된 볼륨 값을 불러옵니다.
        //    저장된 값이 없으면(처음 실행 시) 기본값으로 1.0f를 사용합니다.
        float savedValue = PlayerPrefs.GetFloat(volumeKey, 1.0f);

        // 2. 불러온 값으로 슬라이더의 위치를 설정합니다.
        volumeSlider.value = savedValue;

        // 3. 불러온 값으로 오디오 믹서의 볼륨도 설정합니다.
        //    (이걸 안 하면 슬라이더는 0.5인데 소리는 1.0인 상태가 됩니다.)
        SetVolume(savedValue);
    }

    // 4. 슬라이더 값이 변경될 때 호출되는 함수
    public void SetVolume(float sliderValue)
    {
        // 5. 믹서의 "MasterVolume" 파라미터에 변환된 값을 설정
        float volume = Mathf.Log10(sliderValue) * 20;
        masterMixer.SetFloat("MasterVolume", volume);

        // 6. 변경된 슬라이더 값을 PlayerPrefs에 "저장"합니다.
        PlayerPrefs.SetFloat(volumeKey, sliderValue);
    }
}