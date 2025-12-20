using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    [Header("Fade Settings")]
    public Image fadePanel;
    public float fadeDuration = 0.5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (!gameObject.activeInHierarchy)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }

        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            fadePanel.raycastTarget = true;
            fadePanel.CrossFadeAlpha(1f, fadeDuration, false);
            yield return new WaitForSeconds(fadeDuration);
        }

        SceneManager.LoadScene(sceneName);

        yield return null;

        if (fadePanel != null)
        {
            fadePanel.CrossFadeAlpha(0f, fadeDuration, false);
            yield return new WaitForSeconds(fadeDuration);
            fadePanel.raycastTarget = false;
        }
    }
}
