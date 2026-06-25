using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    [Header("UI Elements")]
    public GameObject pauseMenuUI; // Kéo Panel giao diện Pause vào đây
    public Slider bgmSlider;       // Kéo thanh trượt BGM vào đây
    public Slider sfxSlider;       // Kéo thanh trượt SFX vào đây

    void Start()
    {
        // ÉP CƠ CHẾ SẠCH: Mỗi khi Scene này được load lại từ đầu, mọi thứ phải về mặc định an toàn
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        GameIsPaused = false;
        Time.timeScale = 1f;

        // Nạp lại cài đặt âm thanh cũ từ bộ nhớ máy
        if (PlayerPrefs.HasKey("BGMVolume") && bgmSlider != null)
        {
            bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume");
        }
        else if (bgmSlider != null)
        {
            bgmSlider.value = 1f;
        }

        if (PlayerPrefs.HasKey("SFXVolume") && sfxSlider != null)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume");
        }
        else if (sfxSlider != null)
        {
            sfxSlider.value = 1f;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void SetBGMVolume(float volume)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.bgmSource.volume = volume;
            PlayerPrefs.SetFloat("BGMVolume", volume);
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.sfxSource.volume = volume;
            PlayerPrefs.SetFloat("SFXVolume", volume);
        }
    }

}