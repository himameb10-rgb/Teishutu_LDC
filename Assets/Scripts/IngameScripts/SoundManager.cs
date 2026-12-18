using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider volumeSlider;

    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip PreparationBGM;
    [SerializeField] private AudioClip PlayingBGM;

    private void Start()
    {
        if (audioMixer.GetFloat("MasterVolume", out float currentVolume))
        {
            volumeSlider.value = Mathf.Pow(10f, currentVolume / 20f);
        }

        // スライダーの値が変更された時に音量を更新するイベントを登録
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);

        ChangeBGM(PreparationBGM);
    }

    public void SetMasterVolume(float sliderValue)
    {
        // スライダーの値(0.0001 ~ 1)をデシベル(-80dB ~ 0dB)に変換
        // 0の時に Log10(0) エラーを防ぐため Mathf.Clamp で最小値を制限
        float volumeInDb = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;

        // AudioMixerの MasterVolume パラメータを変更
        audioMixer.SetFloat("MasterVolume", volumeInDb);
    }

    public void ChangeBGM(AudioClip clip)
    {
        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }
}
