using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    private float _masterVolume, _soundFXVolume, _musicVolume;
    

    public void Start()
    {
        if (!PlayerPrefs.HasKey("masterVolume"))
        {
            PlayerPrefs.SetFloat("masterVolume", 1);
        }
        

        if (!PlayerPrefs.HasKey("soundFXVolume"))
        {
            PlayerPrefs.SetFloat("soundFXVolume", 1);
        }

        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
        }

        Load();
    }
    
    public void SetMasterVolume(float level)
    {
        audioMixer.SetFloat("masterVolume", Mathf.Log10(level) * 20f);
        audioMixer.GetFloat("masterVolume", out _masterVolume);
        PlayerPrefs.SetFloat("masterVolume", _masterVolume);
        //Save();
    }

    public void SetSoundFXVolume(float level)
    {
        audioMixer.SetFloat("soundFXVolume", Mathf.Log10(level) * 20f);
        audioMixer.GetFloat("soundFXVolume", out _soundFXVolume);
        PlayerPrefs.SetFloat("soundFXVolume", _soundFXVolume);
        //Save();
    }

    public void SetMusicVolume(float level)
    {
        audioMixer.SetFloat("musicVolume", Mathf.Log10(level) * 20f);
        audioMixer.GetFloat("musicVolume", out _musicVolume);
        PlayerPrefs.SetFloat("musicVolume", _musicVolume);
        //Save();
    }

    private void Save()
    {
        audioMixer.GetFloat("masterVolume", out _masterVolume);
        audioMixer.GetFloat("soundFXVolume", out _soundFXVolume);
        audioMixer.GetFloat("musicVolume", out _musicVolume);
        
        PlayerPrefs.SetFloat("masterVolume", _masterVolume);
        PlayerPrefs.SetFloat("soundFXVolume", _soundFXVolume);
        PlayerPrefs.SetFloat("musicVolume", _musicVolume);
    }

    private void Load()
    {
        audioMixer.SetFloat("masterVolume", PlayerPrefs.GetFloat("masterVolume"));
        audioMixer.SetFloat("soundFXVolume", PlayerPrefs.GetFloat("soundFXVolume"));
        audioMixer.SetFloat("musicVolume", PlayerPrefs.GetFloat("musicVolume"));
    }

}
