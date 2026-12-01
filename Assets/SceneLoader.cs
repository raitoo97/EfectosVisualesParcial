using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance;
    [SerializeField] private CanvasGroup loadingScreen;
    [SerializeField] private float fadeDuration = 0.5f;
    private bool isLoading;
    private void Awake()
    {
        instance = this;
    }
    public void ReloadCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void LoadScene(int buildIndex)
    {
        // Only one load at a time (death can be called many times)
        if (isLoading) return;
        isLoading = true;
        StartCoroutine(LoadSceneRoutine(buildIndex));
    }
    private IEnumerator LoadSceneRoutine(int buildIndex)
    {
        // Freeze the player: no movement and no more damage
        if (GameManager.instance != null && GameManager.instance.player != null)
            GameManager.instance.player.GetPlayerController._isOnCinematic = true;
        // Fade to black
        if (loadingScreen != null)
        {
            loadingScreen.alpha = 0f;
            loadingScreen.gameObject.SetActive(true);
            float time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                loadingScreen.alpha = time / fadeDuration;
                yield return null;
            }
            loadingScreen.alpha = 1f;
        }
        // Wait one frame so the black screen is drawn
        yield return null;
        // Load in the background
        Application.backgroundLoadingPriority = ThreadPriority.High;
        AsyncOperation operation = SceneManager.LoadSceneAsync(buildIndex);
        while (!operation.isDone)
            yield return null;
    }
}
