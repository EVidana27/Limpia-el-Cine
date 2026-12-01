using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [Header ("References")]
    [SerializeField] private AudioMixer audioMixer;
    

    [Header ("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    void Start()
    {
        ConfigureSlider(masterSlider);
        ConfigureSlider(musicSlider);
        ConfigureSlider(sfxSlider);
        

            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        LoadVolumeSettings();
    
    }

   private void ConfigureSlider(Slider slider)
    {
        if (slider == null) return;
        slider.minValue = 0.0001f;
        slider.maxValue = 1f;
    }

    private void SetMasterVolume(float value)
    {
        float decibels = value > 0.0001f ? Mathf.Log10(value)*20f:-80f;
        audioMixer.SetFloat("MasterVol",decibels);
        SaveVolumeSettings();
    }

    private void SetMusicVolume(float value)
    {
         float decibels = value > 0.0001f ? Mathf.Log10(value)*20f:-80f;
        audioMixer.SetFloat("MusicVol",decibels);
         SaveVolumeSettings();
    }

    private void SetSFXVolume(float value)
    {
         float decibels = value > 0.0001f ? Mathf.Log10(value)*20f:-80f;
        audioMixer.SetFloat("SFXVol",decibels);
         SaveVolumeSettings();
    }

    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume",masterSlider.value);
        PlayerPrefs.SetFloat("MusicVolume",musicSlider.value);
        PlayerPrefs.SetFloat("SFXVolume",sfxSlider.value);

        PlayerPrefs.Save();
    }

    private void LoadVolumeSettings()
    {
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume",1f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume",1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume",1f);

        masterSlider.value = masterVolume;
        musicSlider.value = musicVolume;
        sfxSlider.value = sfxVolume;
    }
}
