using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening; // DOTween namespace

[System.Serializable]
public class LeaderboardEntry
{
    public int rank;
    public string playerName;
    public int gold;
    public bool isCurrentPlayer;
}

public class MainMenuManager : MonoBehaviour
{
    [Header("Left Panel")]
    [SerializeField] private TextMeshProUGUI logoText;
    [SerializeField] private TextMeshProUGUI welcomeText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI versionText;
    [SerializeField] private TextMeshProUGUI onlineCountText;

    [Header("Menu Buttons")]
    [SerializeField] private Button enterGameButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Button settingsCloseButton;

    [Header("Press Animation Settings")]
    [SerializeField] private float pressScale = 0.9f;
    [SerializeField] private float pressDuration = 0.1f;

    void Awake()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false); // Ensure settings start hidden
    }

    void Start()
    {
        InitializeUI();
        BindButtons();
        LoadSettings();
    }

    // =========================
    // Initialization
    // =========================
    void InitializeUI()
    {
        string username = PlayerPrefs.GetString("Username", "Guest");
        int gold = PlayerPrefs.GetInt("Gold", 0);

        welcomeText?.SetText($"Welcome, {username}");
        goldText?.SetText($"Gold: {gold:N0}");
        versionText?.SetText($"v{Application.version}");
        logoText?.SetText("REALM\nOF ROYZ");

        UpdateOnlineCountMock();
    }

    void BindButtons()
    {
        // Enter Game
        if (enterGameButton != null)
        {
            enterGameButton.onClick.AddListener(OnEnterGameClicked);
            AddPressTween(enterGameButton);
        }

        // Settings
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
            AddPressTween(settingsButton);
        }

        // Quit
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
            AddPressTween(quitButton);
        }

        // Settings close
        if (settingsCloseButton != null)
        {
            settingsCloseButton.onClick.AddListener(OnSettingsCloseClicked);
            AddPressTween(settingsCloseButton);
        }

        // Settings sliders
        volumeSlider?.onValueChanged.AddListener(OnVolumeChanged);
        musicToggle?.onValueChanged.AddListener(OnMusicToggle);
    }

    // =========================
    // Button Handlers
    // =========================
    void OnEnterGameClicked()
    {
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("GameScene");
        else
            Debug.LogError("SceneLoader.Instance is NULL");
    }

    void OnSettingsClicked()
    {
        settingsPanel?.SetActive(true);
    }

    void OnSettingsCloseClicked()
    {
        settingsPanel?.SetActive(false);
    }

    void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // =========================
    // Settings
    // =========================
    void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        bool musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        if (volumeSlider != null) volumeSlider.value = volume;
        if (musicToggle != null) musicToggle.isOn = musicEnabled;

        AudioListener.volume = volume;
    }

    void OnVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("Volume", value);
        AudioListener.volume = value;
    }

    void OnMusicToggle(bool enabled)
    {
        PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);
    }

    // =========================
    // Helper Methods
    // =========================
    void UpdateOnlineCountMock()
    {
        onlineCountText?.SetText($"{Random.Range(50, 500)} players online");
    }

    // =========================
    // DOTween Press Animation
    // =========================
    void AddPressTween(Button btn)
    {
        RectTransform rt = btn.GetComponent<RectTransform>();
        if (rt == null) return;

        btn.onClick.AddListener(() =>
        {
            rt.DOKill();
            rt.DOScale(pressScale, pressDuration).OnComplete(() =>
            {
                rt.DOScale(1f, pressDuration);
            });
        });
    }
}
