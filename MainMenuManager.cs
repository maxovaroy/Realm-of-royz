using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MainMenuManager : MonoBehaviour
{
    [Header("Left Panel - UI References")]
    public TextMeshProUGUI logoText;
    public TextMeshProUGUI welcomeText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI versionText;
    public TextMeshProUGUI onlineCountText;

    [Header("Menu Buttons")]
    public Button enterGameButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Right Panel - Leaderboard")]
    public GameObject leaderboardPanel;
    public TextMeshProUGUI leaderboardTitle;
    public Transform leaderboardContent;
    public GameObject leaderboardEntryPrefab;
    public Button refreshLeaderboardButton;
    public GameObject leaderboardLoading;

    [Header("Settings Panel")]
    public GameObject settingsPanel;
    public Slider volumeSlider;
    public Toggle musicToggle;
    public Toggle sfxToggle;
    public Button settingsCloseButton;

    [Header("Visual Effects")]
    public Image fadePanel;
    public float fadeDuration = 0.5f;

    // Leaderboard data
    private List<LeaderboardEntry> leaderboardEntries = new List<LeaderboardEntry>();

    void Start()
    {
        // Initialize UI
        InitializeUI();

        // Setup button listeners
        SetupButtonListeners();

        // Load leaderboard
        LoadLeaderboard();

        // Fade in
        FadeIn();
    }

    void InitializeUI()
    {
        // Load player data
        string username = PlayerPrefs.GetString("Username", "Guest");
        int gold = PlayerPrefs.GetInt("Gold", 1000);

        // Update UI
        welcomeText.text = $"Welcome, {username}!";
        goldText.text = $"Gold: {gold:N0}";

        // Version text
        versionText.text = $"v{Application.version}";

        // Update online count (mock)
        UpdateOnlineCount();

        // Style logo
        logoText.text = "ECONOMY\nEMPIRE";
        logoText.fontSize = 72;
        logoText.color = ColorPalette.Primary;
        logoText.alignment = TextAlignmentOptions.Center;
    }

    void SetupButtonListeners()
    {
        // Main buttons
        enterGameButton.onClick.AddListener(OnEnterGameClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        // Leaderboard
        refreshLeaderboardButton.onClick.AddListener(OnRefreshLeaderboardClicked);

        // Settings panel
        settingsCloseButton.onClick.AddListener(() => settingsPanel.SetActive(false));
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        musicToggle.onValueChanged.AddListener(OnMusicToggle);
        sfxToggle.onValueChanged.AddListener(OnSfxToggle);

        // Load saved settings
        LoadSettings();
    }

    #region Button Handlers
    void OnEnterGameClicked()
    {
        // Play button sound
        PlayButtonSound();

        // Fade out and load game
        FadeOut();
        Invoke(nameof(LoadGameScene), fadeDuration);
    }

    void OnSettingsClicked()
    {
        PlayButtonSound();
        settingsPanel.SetActive(true);
    }

    void OnQuitClicked()
    {
        PlayButtonSound();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    void OnRefreshLeaderboardClicked()
    {
        PlayButtonSound();
        LoadLeaderboard();
    }
    #endregion

    #region Leaderboard System
    async void LoadLeaderboard()
    {
        // Show loading
        leaderboardLoading.SetActive(true);
        ClearLeaderboardUI();

        // Simulate delay (replace with actual API call)
        await Task.Delay(800);

        // Get mock data (replace with server call)
        leaderboardEntries = await GetMockLeaderboardData();

        // Update UI
        UpdateLeaderboardUI();

        // Hide loading
        leaderboardLoading.SetActive(false);
    }

    async Task<List<LeaderboardEntry>> GetMockLeaderboardData()
    {
        var entries = new List<LeaderboardEntry>();

        // Generate mock data
        string[] mockNames = { "Alex", "Morgan", "Taylor", "Jordan", "Casey", "Riley", "Quinn", "Dakota" };

        for (int i = 0; i < 10; i++)
        {
            string name = mockNames[Random.Range(0, mockNames.Length)] + Random.Range(1, 999);
            int gold = Random.Range(10000, 1000000);
            int rank = i + 1;

            entries.Add(new LeaderboardEntry
            {
                rank = rank,
                playerName = name,
                gold = gold,
                isCurrentPlayer = name.Contains("Guest") // Mock check
            });
        }

        return entries;
    }

    void UpdateLeaderboardUI()
    {
        foreach (var entry in leaderboardEntries)
        {
            GameObject entryObj = Instantiate(leaderboardEntryPrefab, leaderboardContent);
            LeaderboardEntryUI entryUI = entryObj.GetComponent<LeaderboardEntryUI>();

            if (entryUI != null)
            {
                entryUI.Setup(entry);
            }
        }
    }

    void ClearLeaderboardUI()
    {
        foreach (Transform child in leaderboardContent)
        {
            Destroy(child.gameObject);
        }
    }
    #endregion

    #region Settings System
    void LoadSettings()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
        musicToggle.isOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        sfxToggle.isOn = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
    }

    void OnVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("Volume", value);
        AudioListener.volume = value;
    }

    void OnMusicToggle(bool enabled)
    {
        PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);
        // Implement music toggle logic
    }

    void OnSfxToggle(bool enabled)
    {
        PlayerPrefs.SetInt("SFXEnabled", enabled ? 1 : 0);
        // Implement SFX toggle logic
    }
    #endregion

    #region Utility Methods
    void UpdateOnlineCount()
    {
        int onlineCount = Random.Range(50, 500);
        onlineCountText.text = $"{onlineCount} players online";

        // TODO: Get actual count from server
        // StartCoroutine(FetchOnlineCount());
    }

    void PlayButtonSound()
    {
        // TODO: Play button click sound
        // AudioManager.Instance.PlaySFX("button_click");
    }

    void FadeIn()
    {
        fadePanel.color = Color.black;
        fadePanel.CrossFadeAlpha(0f, fadeDuration, false);
    }

    void FadeOut()
    {
        fadePanel.CrossFadeAlpha(1f, fadeDuration, false);
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }
    #endregion
}

// Data Classes
[System.Serializable]
public class LeaderboardEntry
{
    public int rank;
    public string playerName;
    public int gold;
    public bool isCurrentPlayer;
}
