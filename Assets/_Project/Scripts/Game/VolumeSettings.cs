using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    // the mixer holds two exposed values: MusicVolume and SfxVolume
    [SerializeField] private AudioMixer mixer;

    // the two bars on the end screen (empty = this object only applies the saved values)
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        // read what the player chose last time (1 = full volume the first time)
        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SfxVolume", 1f);

        Apply("MusicVolume", music);
        Apply("SfxVolume", sfx);

        // put the bars where they were left, without calling the functions below
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(music);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfx);
    }

    // the Music bar calls this when it moves
    public void SetMusic(float value)
    {
        Apply("MusicVolume", value);
        PlayerPrefs.SetFloat("MusicVolume", value);   // remembered for next time
    }

    // the SFX bar calls this when it moves
    public void SetSfx(float value)
    {
        Apply("SfxVolume", value);
        PlayerPrefs.SetFloat("SfxVolume", value);
    }

    // 0..1 from the bar -> decibels for the mixer
    private void Apply(string parameter, float value)
    {
        // log10(0) is minus infinity: never go below 0.0001 (= -80 dB, silent)
        mixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
    }
}
