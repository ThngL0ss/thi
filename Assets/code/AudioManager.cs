using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Các Kênh Phát Âm Thanh")]
    public AudioSource bgmSource; // Kênh phát Nhạc nền (chạy liên tục)
    public AudioSource sfxSource; // Kênh phát Hiệu ứng (nhặt xu, chém, nút bấm...)

    [Header("Danh Sách Nhạc Nền (BGM)")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip summaryMusic;

    void Awake()
    {
        // Biến AudioManager thành "Bất tử" xuyên Scene
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // --- HÀM MỚI: Tự động chạy và phát nhạc cho Scene hiện tại ngay khi vừa mở game ---
    void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    void OnEnable()
    {
        // Lắng nghe sự kiện mỗi khi một Scene mới được load xong
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Hàm này tự động chạy mỗi khi chuyển Scene
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    // --- HÀM MỚI: Tách logic kiểm tra và phát nhạc ra để dùng chung cho cả Start và OnSceneLoaded ---
    private void PlayMusicForScene(string sceneName)
    {
        // Lưu ý quan trọng: Tên trong dấu ngoặc kép phải trùng khớp 100% với tên file Scene của bạn
        if (sceneName == "MainMenu")
        {
            PlayBGM(menuMusic);
        }
        else if (sceneName == "Level1")
        {
            PlayBGM(gameMusic);
        }
        else if (sceneName == "Win")
        {
            PlayBGM(summaryMusic);
        }
    }

    // Hàm phát nhạc nền
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;

        // Nếu bài nhạc này đang phát rồi thì không phát lại từ đầu (để tránh giật nhạc)
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    // Hàm phát hiệu ứng âm thanh (Dùng cho sau này)
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip); // PlayOneShot cho phép phát đè nhiều âm thanh cùng lúc
        }
    }
}