using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    private bool isPaused;
    private bool wasOnCinematic;
    private void Start()
    {
        pausePanel.SetActive(false);
    }
    private void Update()
    {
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
    private PlayerController GetPlayerController()
    {
        if (GameManager.instance == null || GameManager.instance.player == null) return null;
        return GameManager.instance.player.GetPlayerController;
    }
}
