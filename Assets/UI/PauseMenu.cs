using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [Header("Skip cinematic")]
    [SerializeField] private GameObject skipButton;
    [SerializeField] private PlayableDirector[] cinematics;
    [SerializeField] private float skipToSecondsBeforeEnd = 1f;
    private bool isPaused;
    private bool wasOnCinematic;
    [SerializeField] private GameObject loadingScreen;
    private void Start()
    {
        pausePanel.SetActive(false);
    }
    private void Update()
    {
        // No pause while a level is loading
        if (loadingScreen != null && loadingScreen.activeInHierarchy) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }
    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        // Skip button only appears during a cinematic
        if (skipButton != null)
            skipButton.SetActive(GetSkippableCinematic() != null);
        // Freeze time and sound
        Time.timeScale = 0f;
        AudioListener.pause = true;
        // Show the mouse so the player can click the buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // Stop camera look and player input (remember the previous state)
        PlayerController controller = GetPlayerController();
        if (controller != null)
        {
            wasOnCinematic = controller._isOnCinematic;
            controller._isOnCinematic = true;
        }
    }
    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayerController controller = GetPlayerController();
        if (controller != null)
            controller._isOnCinematic = wasOnCinematic;
    }
    public void SkipCinematic()
    {
        PlayableDirector director = GetSkippableCinematic();
        // Jump near the end: the signals in between are fired automatically
        if (director != null)
            director.time = director.duration - skipToSecondsBeforeEnd;
        Resume();
    }
    public void GoToMenu()
    {
        // Time must run again so the loading fade can play
        Time.timeScale = 1f;
        AudioListener.pause = false;
        pausePanel.SetActive(false);
        if (SceneLoader.instance != null)
            SceneLoader.instance.LoadScene(0);
        else
            SceneManager.LoadScene(0);
    }
    private PlayableDirector GetSkippableCinematic()
    {
        foreach (PlayableDirector director in cinematics)
        {
            if (director == null || director.state != PlayState.Playing) continue;
            // Already at the end (or finished and holding): nothing to skip
            if (director.time < director.duration - skipToSecondsBeforeEnd) return director;
        }
        return null;
    }
    private PlayerController GetPlayerController()
    {
        if (GameManager.instance == null || GameManager.instance.player == null) return null;
        return GameManager.instance.player.GetPlayerController;
    }
}
