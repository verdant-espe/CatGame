using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    // References Audio Mixer
    [SerializeField] private AudioMixer audioMixer;

    // References music slider
    [SerializeField] private Slider musicSlider;

    public void SetMusicVolume()
    {
        // Gets value of music slider
        float volume = musicSlider.value;

        // Sets volume of audio mixer to slider value
        audioMixer.SetFloat("Music", volume);
    }
}
