using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI volumeSettings;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TextMeshProUGUI music;
    [SerializeField] private Slider soundsSlider;
    [SerializeField] private TextMeshProUGUI sounds;
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject highScorePanel;
    [SerializeField] InputMannager inputMannager;

    const float AudioVolumeUIOffset = 80f;

    GameData gameData;
    private void Awake()
    {
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();
    }
    private void Start()
    {
        float volumeValue;
        if (audioMixer.GetFloat("Volume", out volumeValue))
            volumeSlider.value = volumeValue;
        if (audioMixer.GetFloat("Music", out volumeValue))
            musicSlider.value = volumeValue;
        if (audioMixer.GetFloat("Sounds", out volumeValue))
            soundsSlider.value = volumeValue;
        if ( gameData.CurentScene == 2)
        {
            mainMenuPanel.SetActive(false);
            highScorePanel.SetActive(true);
            inputMannager.CheckHighScore(gameData.Score);
        }
    }
    public void NewGame()
    {
        SceneManager.LoadScene(3);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    public void OnVolumeSettingChange(float newValue)
    {
        volumeSettings.text = "Volume: " + (AudioVolumeUIOffset + newValue).ToString("0");
        audioMixer.SetFloat("Volume", newValue);
    }
    public void OnMusicChange(float newValue)
    {
        music.text = "Music: " + (AudioVolumeUIOffset + newValue).ToString("0");
        audioMixer.SetFloat("Music", newValue);
    }
    public void OnSoundsChange(float newValue)
    {
        sounds.text = "Sounds: " + (AudioVolumeUIOffset + newValue).ToString("0");
        audioMixer.SetFloat("Sounds", newValue);
    }
}
