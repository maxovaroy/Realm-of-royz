using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

public class GameNetworkManager : MonoBehaviour
{
    public static GameNetworkManager Instance;

    [Header("Server Configuration")]
    public string serverURL = "http://localhost:3000";

    [Header("Events")]
    public Action OnLoginSuccess;
    public Action<string> OnLoginFailed;
    public Action OnPlayerDataUpdated;

    // Player data
    private string playerToken = "";
    private string playerId = "";
    private string playerUsername = "";
    private int playerGold = 0;
    private int playerLevel = 1;

    // Properties with getters
    public string PlayerToken => playerToken;
    public string PlayerId => playerId;
    public string PlayerUsername => playerUsername;
    public int PlayerGold => playerGold;
    public int PlayerLevel => playerLevel;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadPlayerData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #region Public API Methods
    public async Task<ApiResponse<LoginResponse>> Login(string username, string password)
    {
        return await PostRequest<LoginResponse>("/api/login", new
        {
            username = username,
            password = password
        });
    }

    public async Task<ApiResponse<RegisterResponse>> Register(string username, string password, string email = "")
    {
        return await PostRequest<RegisterResponse>("/api/register", new
        {
            username = username,
            password = password,
            email = email
        });
    }

    public async Task<bool> CheckServerHealth()
    {
        try
        {
            var response = await GetRequest<HealthResponse>("/api/health");
            return response.success && response.data != null;
        }
        catch
        {
            return false;
        }
    }
    #endregion

    #region Player Data Management
    public void SavePlayerData(string token, string id, string username, int gold, int level)
    {
        playerToken = token;
        playerId = id;
        playerUsername = username;
        playerGold = gold;
        playerLevel = level;

        PlayerPrefs.SetString("AuthToken", token);
        PlayerPrefs.SetString("PlayerId", id);
        PlayerPrefs.SetString("Username", username);
        PlayerPrefs.SetInt("Gold", gold);
        PlayerPrefs.SetInt("Level", level);
        PlayerPrefs.Save();

        OnPlayerDataUpdated?.Invoke();
        OnLoginSuccess?.Invoke();
    }

    public void UpdateGold(int amount)
    {
        playerGold += amount;
        PlayerPrefs.SetInt("Gold", playerGold);
        PlayerPrefs.Save();
        OnPlayerDataUpdated?.Invoke();
    }

    public void Logout()
    {
        playerToken = "";
        playerId = "";
        playerUsername = "";
        playerGold = 0;
        playerLevel = 1;

        PlayerPrefs.DeleteKey("AuthToken");
        PlayerPrefs.DeleteKey("PlayerId");
        PlayerPrefs.DeleteKey("Username");
        PlayerPrefs.DeleteKey("Gold");
        PlayerPrefs.DeleteKey("Level");
        PlayerPrefs.Save();

        OnPlayerDataUpdated?.Invoke();
    }

    public bool IsAuthenticated()
    {
        return !string.IsNullOrEmpty(playerToken) && !string.IsNullOrEmpty(playerId);
    }

    private void LoadPlayerData()
    {
        playerToken = PlayerPrefs.GetString("AuthToken", "");
        playerId = PlayerPrefs.GetString("PlayerId", "");
        playerUsername = PlayerPrefs.GetString("Username", "");
        playerGold = PlayerPrefs.GetInt("Gold", 0);
        playerLevel = PlayerPrefs.GetInt("Level", 1);
    }
    #endregion

    #region Network Helpers
    private async Task<ApiResponse<T>> PostRequest<T>(string endpoint, object data)
    {
        string jsonData = JsonUtility.ToJson(new Wrapper { data = data });
        string url = serverURL + endpoint;

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            return ProcessResponse<T>(request);
        }
    }

    private async Task<ApiResponse<T>> GetRequest<T>(string endpoint)
    {
        string url = serverURL + endpoint;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            return ProcessResponse<T>(request);
        }
    }

    private ApiResponse<T> ProcessResponse<T>(UnityWebRequest request)
    {
        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                string json = request.downloadHandler.text;
                T data = JsonUtility.FromJson<T>(json);
                return new ApiResponse<T> { success = true, data = data };
            }
            catch (Exception e)
            {
                return new ApiResponse<T>
                {
                    success = false,
                    error = $"Failed to parse response: {e.Message}"
                };
            }
        }
        else
        {
            string errorMessage = request.error;
            if (request.responseCode == 0)
                errorMessage = "Cannot connect to server";
            else if (request.responseCode == 401)
                errorMessage = "Invalid credentials";
            else if (request.responseCode == 429)
                errorMessage = "Too many attempts. Try again later.";

            return new ApiResponse<T>
            {
                success = false,
                error = errorMessage,
                responseCode = request.responseCode
            };
        }
    }
    #endregion

    #region Data Classes
    [System.Serializable]
    private class Wrapper { public object data; }

    public class ApiResponse<T>
    {
        public bool success;
        public T data;
        public string error;
        public long responseCode;
    }

    [System.Serializable]
    public class LoginResponse
    {
        public bool success;
        public string message;
        public string token;
        public string playerId;
        public string username;
        public int gold;
        public int level;
        public bool isAdmin;
    }

    [System.Serializable]
    public class RegisterResponse : LoginResponse { }

    [System.Serializable]
    public class HealthResponse
    {
        public bool success;
        public string message;
        public string version;
        public string timestamp;
        public int players;
        public float uptime;
    }
    #endregion
}
