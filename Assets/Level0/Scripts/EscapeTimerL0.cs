using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;
public class EscapeTimerL0 : MonoBehaviour
{
    [SerializeField] private float duration = 60f;
    [SerializeField] private TextMeshProUGUI timerText;
    private float timeLeft;
    private bool isRunning;
    private int lastSecond = -1;
    [Header("Explosion cinematic")]
    [SerializeField] private PlayableDirector explosionCinematic;
    [SerializeField] private Transform interiorCamera;
    public void StartTimer()
    {
        timeLeft = duration;
        isRunning = true;
        timerText.gameObject.SetActive(true);
        UpdateText();
    }
    private void Update()
    {
        if (!isRunning) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            isRunning = false;
            timerText.gameObject.SetActive(false);
            if (explosionCinematic != null)
            {
                // First shot starts exactly where the player is looking
                if (interiorCamera != null && Camera.main != null)
                    interiorCamera.SetPositionAndRotation(Camera.main.transform.position, Camera.main.transform.rotation);
                explosionCinematic.Play();
            }
            else if (SceneLoader.instance != null)
                SceneLoader.instance.ReloadCurrentScene();
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        UpdateText();
        PlayTick();
    }
    private void UpdateText()
    {
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        int hundredths = Mathf.FloorToInt(timeLeft * 100f % 100f);
        timerText.text = $"{minutes:00}:{seconds:00}:{hundredths:00}";
    }
    private void PlayTick()
    {
        int currentSecond = Mathf.CeilToInt(timeLeft);
        if (currentSecond == lastSecond) return;
        lastSecond = currentSecond;
        SoundManager.Instance?.PlayClip(SoundManager.Instance.GetAudioClip("Tick"), 0.1f, false);
    }
    public void StopTimer()
    {
        isRunning = false;
        timerText.gameObject.SetActive(false);
    }
}
