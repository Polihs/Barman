using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class LoadSFXvolume : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Slider sliderSFX;
    [SerializeField] private AudioMixer SFMixer;
    private void Awake()
    {
        float volumesfx;
        volumesfx = PlayerPrefs.GetFloat("VolumeSFX");
        SFMixer.SetFloat("volumeSF", volumesfx);
        sliderSFX.value = volumesfx;
    }
}
