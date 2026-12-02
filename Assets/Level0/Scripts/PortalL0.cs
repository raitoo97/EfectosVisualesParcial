using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PortalL0 : MonoBehaviour
{
    [SerializeField] private string nextScene = "Level1";
    [SerializeField] private int nextSceneIndex = 2;
    [SerializeField] private CanvasGroup loadingScreen;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private EscapeTimerL0 escapeTimer;
    private bool isLoading;
    private void OnTriggerEnter(Collider other)
    {
        if (isLoading || other.gameObject.layer != 6) return;
        isLoading = true;
        // Stop the escape timer so it can't reload the level while loading
        if (escapeTimer != null)
            escapeTimer.StopTimer();
        // Shared loader: fade + loading bar. The old routine is only a backup
        if (SceneLoader.instance != null)
            SceneLoader.instance.LoadScene(nextSceneIndex);
        else
            StartCoroutine(LoadNextScene());
    }
    private IEnumerator LoadNextScene()
    {
        // Stop the escape timer and freeze the player
        if (escapeTimer != null)
            escapeTimer.StopTimer();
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
        // Load the next level in the background
        Application.backgroundLoadingPriority = ThreadPriority.High;
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);
        while (!operation.isDone)
            yield return null;
    }
}
