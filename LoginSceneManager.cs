using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

public class LoginSceneManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Behavior")]
    [SerializeField] private bool autoFocusUsername = true;
    [SerializeField] private float focusDelay = 0.1f;

    private bool isInitialized;

    private void Start()
    {
        SetupUI();
        StartCoroutine(FocusRoutine());
        isInitialized = true;
    }

    private void SetupUI()
    {
        // Input fields
        usernameInput.onSubmit.AddListener(_ =>
        {
            passwordInput.Select();
            passwordInput.ActivateInputField();
        });

        passwordInput.onSubmit.AddListener(_ =>
        {
            OnLoginClicked();
        });

        // Buttons
        loginButton.onClick.RemoveAllListeners();
        loginButton.onClick.AddListener(OnLoginClicked);

        registerButton.onClick.RemoveAllListeners();
        registerButton.onClick.AddListener(OnRegisterClicked);
    }

    private IEnumerator FocusRoutine()
    {
        if (!autoFocusUsername) yield break;

        yield return new WaitForSeconds(focusDelay);
        usernameInput.Select();
        usernameInput.ActivateInputField();
    }

    public void OnLoginClicked()
    {
        if (!isInitialized) return;

        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowStatus("Please fill all fields", Color.red);
            return;
        }

        // TEMP: Replace with server auth later
        PlayerPrefs.SetString("Username", username);
        PlayerPrefs.SetInt("Gold", 1000);
        PlayerPrefs.Save();

        ShowStatus("Login successful", Color.green);
        Invoke(nameof(LoadMainMenu), 1f);
    }

    public void OnRegisterClicked()
    {
        if (!isInitialized) return;

        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowStatus("Please fill all fields", Color.red);
            return;
        }

        PlayerPrefs.SetString("Username", username);
        PlayerPrefs.SetInt("Gold", 1000);
        PlayerPrefs.Save();

        ShowStatus("Account created", Color.green);
        Invoke(nameof(LoadMainMenu), 1f);
    }

    private void ShowStatus(string message, Color color)
    {
        statusText.text = message;
        statusText.color = color;
        CancelInvoke(nameof(ClearStatus));
        Invoke(nameof(ClearStatus), 3f);
    }

    private void ClearStatus()
    {
        statusText.text = string.Empty;
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
