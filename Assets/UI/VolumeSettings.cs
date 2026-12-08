using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// UE: Set Sound Mix Class Override
public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SFXVolume";

    private void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat(MusicKey, 0.75f);
        sfxSlider.value = PlayerPrefs.GetFloat(SfxKey, 0.75f);

        // UE: Bind Event al On Value Changed del Slider
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);

        SetMusicVolume(musicSlider.value);
        SetSfxVolume(sfxSlider.value);
    }

    private void SetMusicVolume(float value)
    {
        SetVolume(MusicKey, value);
    }

    private void SetSfxVolume(float value)
    {
        SetVolume(SfxKey, value);
    }

    private void SetVolume(string key, float value)
    {
        mixer.SetFloat(key, Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat(key, value);
    }
    // Guarda al cambiar de escena: en la web cerrar la pestaña no siempre guarda
    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}