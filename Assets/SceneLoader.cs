using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance;
    [SerializeField] private CanvasGroup loadingScreen;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private Slider progressBar;
    [SerializeField] private float barSpeed = 1.5f;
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
        if (progressBar != null) progressBar.value = 0f;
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
        // Load in the background, but don't switch scenes until the bar is full
        Application.backgroundLoadingPriority = ThreadPriority.High;
        AsyncOperation operation = SceneManager.LoadSceneAsync(buildIndex);
        operation.allowSceneActivation = false;
        float shownProgress = 0f;
        while (shownProgress < 1f)
        {
            // Unity loads up to 0.9; the last part is the scene switch itself
            float realProgress = Mathf.Clamp01(operation.progress / 0.9f);
            shownProgress = Mathf.MoveTowards(shownProgress, realProgress, barSpeed * Time.unscaledDeltaTime);
            if (progressBar != null) progressBar.value = shownProgress;
            yield return null;
        }
        operation.allowSceneActivation = true;
        while (!operation.isDone)
            yield return null;
    }
}
