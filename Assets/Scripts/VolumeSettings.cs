using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    // References Audio Mixer
    [SerializeField] private AudioMixer audioMixer;

    // References music slider
    [SerializeField] private Slider musicSlider;

    // References SFX slider
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        // If musicVolume key has been stored, call LoadVolume method
        if (PlayerPrefs.HasKey("musicVolume"))
        {
            LoadVolume();
        }
        // Else, call SetMusicVolume and SetSFXVolume
        else
        {
            SetMusicVolume();
            SetSFXVolume();
        }
            
    }

    public void SetMusicVolume()
    {
        // Gets value of music slider
        float volume = musicSlider.value;

        // Sets volume of audio mixer to slider value multiplied by 20
        audioMixer.SetFloat("Music", Mathf.Log10(volume) * 20);

        // Stores value of slider to musicVolume
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    public void SetSFXVolume()
    {
        // Gets value of sfx slider
        float volume = sfxSlider.value;

        // Sets volume of audio mixer to slider value multiplied by 20
        audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);

        // Stores value of slider to sfxVolume
        PlayerPrefs.SetFloat("sfxVolume", volume);
    }

    private void LoadVolume()
    {
        // Sets value of music slider to the stored value
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");

        // Sets value of sfx slider to the stored value
        sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");

        // Calls SetMusicVolume
        SetMusicVolume();

        // Calls SetSFXVolume
        SetSFXVolume();
    }
}
