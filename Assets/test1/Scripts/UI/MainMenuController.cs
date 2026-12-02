using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject configPanel;
    public GameObject aboutPanel;

    [Header("Fade Settings")]
    public Image fadeOverlay;
    public float fadeDuration = 1.5f;
    public string gameSceneName = "Level1"; // เปลี่ยนเป็นชื่อ Scene ด่านแรกของคุณ

    [Header("Audio Settings")]
    public AudioMixer mainMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Graphics & Display")]
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown qualityDropdown;
    public Toggle fullscreenToggle;

    private Resolution[] resolutions;

    void Start()
    {
        // ปิดหน้าต่างย่อยเริ่มต้น
        configPanel.SetActive(false);
        aboutPanel.SetActive(false);

        // เตรียมข้อมูลความละเอียดหน้าจอ (Resolution)
        SetupResolutions();

        // เตรียมข้อมูลระดับกราฟิก (Quality)
        SetupQuality();

        // ตั้งค่า Fullscreen เริ่มต้นให้ตรงกับหน้าจอปัจจุบัน
        fullscreenToggle.isOn = Screen.fullScreen;

        // โหลดค่าเสียงที่เคยเซฟไว้ (ถ้ามี)
        LoadAudioSettings();
    }

    // ================= 1. ปุ่ม START & FADE =================
    public void OnStartClicked()
    {
        StartCoroutine(FadeAndLoadScene());
    }

    private IEnumerator FadeAndLoadScene()
    {
        // เปิด Raycast เพื่อป้องกันผู้เล่นกดปุ่มอื่นซ้ำระหว่าง Fade
        fadeOverlay.raycastTarget = true; 
        float elapsedTime = 0f;
        Color color = fadeOverlay.color;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadeOverlay.color = color;
            yield return null;
        }

        // โหลดเข้าสู่ฉากเกม
        SceneManager.LoadScene(gameSceneName);
    }

    // ================= 2. ปุ่ม CONFIG =================
    public void OpenConfig()
    {
        mainMenuPanel.SetActive(false);
        configPanel.SetActive(true);
    }

    public void CloseConfig()
    {
        PlayerPrefs.Save(); // บันทึกการตั้งค่าทั้งหมด
        configPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // ตั้งค่าเสียงเพลง (ใช้สูตร Logarithmic เพื่อให้เสียงลดหลั่นเป็นธรรมชาติ)
    public void SetMusicVolume(float sliderValue)
    {
        mainMixer.SetFloat("MusicVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("MusicVol", sliderValue);
    }

    // ตั้งค่าเสียงเอฟเฟค
    public void SetSFXVolume(float sliderValue)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(sliderValue) * 20);
        PlayerPrefs.SetFloat("SFXVol", sliderValue);
    }

    private void LoadAudioSettings()
    {
        float savedMusic = PlayerPrefs.GetFloat("MusicVol", 0.75f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVol", 0.75f);
        
        musicSlider.value = savedMusic;
        sfxSlider.value = savedSFX;
        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
    }

    // ตั้งค่าระดับกราฟิก (Low, Medium, High, Ultra ตาม Project Settings)
    private void SetupQuality()
    {
        qualityDropdown.ClearOptions();
        List<string> options = new List<string>(QualitySettings.names);
        qualityDropdown.AddOptions(options);
        qualityDropdown.value = QualitySettings.GetQualityLevel();
        qualityDropdown.RefreshShownValue();
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    // ตั้งค่าโหมดเต็มจอ / หน้าต่าง
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    // ตั้งค่าความละเอียดหน้าจอ
    private void SetupResolutions()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height + " @" + resolutions[i].refreshRate + "Hz";
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    // ================= 3. ปุ่ม ABOUT =================
    public void OpenAbout()
    {
        mainMenuPanel.SetActive(false);
        aboutPanel.SetActive(true);
    }

    public void CloseAbout()
    {
        aboutPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // ================= 4. ปุ่ม QUIT =================
    public void OnQuitClicked()
    {
        Debug.Log("ออกจากเกมเรียบร้อย!"); // แสดงผลในหน้า Editor เพื่อทดสอบ
        Application.Quit(); // ทำงานจริงเมื่อ Build เป็นไฟล์ .exe / .app
    }
}