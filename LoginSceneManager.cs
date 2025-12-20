using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

public class LoginSceneManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public Button loginButton;
    public Button registerButton;
    public TextMeshProUGUI statusText;

    [Header("Input Settings")]
    public bool autoSelectUsername = true;
    public float inputDelay = 0.1f;

    private bool isInitialized = false;

    void Start()
    {
        Debug.Log("=== LOGIN SCENE START ===");

        // Start initialization sequence
        StartCoroutine(InitializeSequence());
    }

    IEnumerator InitializeSequence()
    {
        Debug.Log("Step 1: Checking EventSystem...");
        FixEventSystem();
        yield return null;

        Debug.Log("Step 2: Setting up input fields...");
        SetupInputFields();
        yield return null;

        Debug.Log("Step 3: Setting up button listeners...");
        SetupButtons();
        yield return null;

        Debug.Log("Step 4: Auto-focus username field...");
        if (autoSelectUsername && usernameInput != null)
        {
            yield return new WaitForSeconds(inputDelay);
            FocusInputField(usernameInput);
        }

        isInitialized = true;
        Debug.Log("=== INITIALIZATION COMPLETE ===");
    }

    void FixEventSystem()
    {
        // Find or create EventSystem
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            Debug.Log("Creating new EventSystem...");
            GameObject esObj = new GameObject("EventSystem");
            eventSystem = esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
        }

        // Make sure StandaloneInputModule is configured
        StandaloneInputModule inputModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (inputModule == null)
        {
            inputModule = eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        }

        // Configure input module
        inputModule.horizontalAxis = "Horizontal";
        inputModule.verticalAxis = "Vertical";
        inputModule.submitButton = "Submit";
        inputModule.cancelButton = "Cancel";
        inputModule.inputActionsPerSecond = 10;
        inputModule.repeatDelay = 0.5f;

        // Set EventSystem properties
        eventSystem.sendNavigationEvents = true;
        eventSystem.pixelDragThreshold = 5;

        Debug.Log("✓ EventSystem configured");
    }

    void SetupInputFields()
    {
        if (usernameInput != null)
        {
            // Configure username input field
            usernameInput.interactable = true;
            usernameInput.readOnly = false;

            // Add focus handlers
            usernameInput.onSelect.AddListener((text) => {
                Debug.Log("Username field selected");
            });

            usernameInput.onDeselect.AddListener((text) => {
                Debug.Log("Username field deselected");
            });

            // Submit on Enter key
            usernameInput.onSubmit.AddListener((text) => {
                Debug.Log("Enter pressed in username field");
                if (passwordInput != null)
                {
                    FocusInputField(passwordInput);
                }
            });

            Debug.Log("✓ Username input field configured");
        }

        if (passwordInput != null)
        {
            // Configure password input field
            passwordInput.interactable = true;
            passwordInput.readOnly = false;

            // Submit on Enter key
            passwordInput.onSubmit.AddListener((text) => {
                Debug.Log("Enter pressed in password field");
                OnLoginClicked();
            });

            Debug.Log("✓ Password input field configured");
        }
    }

    void SetupButtons()
    {
        if (loginButton != null)
        {
            loginButton.onClick.RemoveAllListeners();
            loginButton.onClick.AddListener(OnLoginClicked);

            // Add navigation for keyboard/controller
            Navigation nav = loginButton.navigation;
            nav.mode = Navigation.Mode.Explicit;
            if (registerButton != null) nav.selectOnDown = registerButton;
            loginButton.navigation = nav;

            Debug.Log("✓ Login button configured");
        }

        if (registerButton != null)
        {
            registerButton.onClick.RemoveAllListeners();
            registerButton.onClick.AddListener(OnRegisterClicked);

            // Add navigation
            Navigation nav = registerButton.navigation;
            nav.mode = Navigation.Mode.Explicit;
            if (loginButton != null) nav.selectOnUp = loginButton;
            registerButton.navigation = nav;

            Debug.Log("✓ Register button configured");
        }
    }

    void FocusInputField(TMP_InputField inputField)
    {
        if (inputField == null) return;

        StartCoroutine(FocusInputFieldCoroutine(inputField));
    }

    IEnumerator FocusInputFieldCoroutine(TMP_InputField inputField)
    {
        // Wait a frame
        yield return null;

        // Select and activate
        inputField.Select();
        inputField.ActivateInputField();

        Debug.Log($"Focused: {inputField.gameObject.name}");
    }

    void Update()
    {
        // Handle Tab key navigation
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            HandleTabNavigation();
        }

        // Handle Escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Clear focus
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    void HandleTabNavigation()
    {
        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;

        if (currentSelected == usernameInput?.gameObject)
        {
            // Tab from username to password
            if (passwordInput != null)
            {
                FocusInputField(passwordInput);
            }
        }
        else if (currentSelected == passwordInput?.gameObject)
        {
            // Tab from password to login button
            if (loginButton != null)
            {
                loginButton.Select();
            }
        }
        else if (currentSelected == loginButton?.gameObject)
        {
            // Tab from login to register
            if (registerButton != null)
            {
                registerButton.Select();
            }
        }
        else if (currentSelected == registerButton?.gameObject)
        {
            // Tab from register to username
            if (usernameInput != null)
            {
                FocusInputField(usernameInput);
            }
        }
        else
        {
            // Nothing selected, select username
            if (usernameInput != null)
            {
                FocusInputField(usernameInput);
            }
        }
    }

    #region Button Handlers
    public void OnLoginClicked()
    {
        if (!isInitialized) return;

        Debug.Log("Login button clicked");

        string username = usernameInput?.text?.Trim() ?? "";
        string password = passwordInput?.text ?? "";

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowStatus("Please fill all fields", Color.red);

            // Focus the empty field
            if (string.IsNullOrEmpty(username) && usernameInput != null)
                FocusInputField(usernameInput);
            else if (string.IsNullOrEmpty(password) && passwordInput != null)
                FocusInputField(passwordInput);

            return;
        }

        ShowStatus("Login successful!", Color.green);

        // Save data
        PlayerPrefs.SetString("Username", username);
        PlayerPrefs.SetInt("Gold", 1000);
        PlayerPrefs.Save();

        // Load next scene
        Invoke(nameof(LoadMainMenu), 1f);
    }

    public void OnRegisterClicked()
    {
        if (!isInitialized) return;

        Debug.Log("Register button clicked");

        string username = usernameInput?.text?.Trim() ?? "";
        string password = passwordInput?.text ?? "";

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowStatus("Please fill all fields", Color.red);
            return;
        }

        ShowStatus("Account created!", Color.green);

        PlayerPrefs.SetString("Username", username);
        PlayerPrefs.SetInt("Gold", 1000);
        PlayerPrefs.Save();

        Invoke(nameof(LoadMainMenu), 1f);
    }
    #endregion

    void ShowStatus(string message, Color color)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color;

            // Auto-clear after 3 seconds
            CancelInvoke(nameof(ClearStatus));
            Invoke(nameof(ClearStatus), 3f);
        }
    }

    void ClearStatus()
    {
        if (statusText != null)
        {
            statusText.text = "";
        }
    }

    void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    // Public methods for UI events
    public void OnUsernameClicked()
    {
        FocusInputField(usernameInput);
    }

    public void OnPasswordClicked()
    {
        FocusInputField(passwordInput);
    }
}
