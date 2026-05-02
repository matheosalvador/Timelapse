using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
 
public class MainMenu : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider musicSlider;
    public Slider sfxSlider;
 
    private void Start()
    {
        LoadVolume();
    }

    public void Play()
    {
        SoundManager.Instance.PlaySound2D("play");
        SceneManager.LoadScene(GameManager.Instance.currentSceneName);
        MusicManager.Instance.PlayMusic(GameManager.Instance.currentSceneName);
    }

    public void Select()
    {
        SoundManager.Instance.PlaySound2D("select");
    }

    public void StartButton()
    {
        SoundManager.Instance.PlaySound2D("start");
    }

    public void Back()
    {
        SoundManager.Instance.PlaySound2D("back");
    }
    
    public void Quit()
    {
        SoundManager.Instance.PlaySound2D("quit");
        Application.Quit();
    }
    

    public void UpdateMusicVolume(float sliderValue)
    {
        float dB = Mathf.Lerp(-80f, 0f, sliderValue);
        audioMixer.SetFloat("MusicVolume", dB);
        Debug.Log("Slider music = " + sliderValue);

    }

    public void UpdateSoundVolume(float sliderValue)
    {
        float dB = Mathf.Lerp(-80f, 0f, sliderValue);
        audioMixer.SetFloat("SFXVolume", dB);
        Debug.Log("Slider SFX = " + sliderValue);

    }

    public void SaveVolume()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
    }

    public void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        Debug.Log("Volume Music = " + musicSlider.value);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        Debug.Log("Volume SFX = " + sfxSlider.value);

        UpdateMusicVolume(musicSlider.value);
        UpdateSoundVolume(sfxSlider.value);
    }
}