using UnityEngine;
using UnityEngine.Playables;
public class CinematicBars : MonoBehaviour
{
    [SerializeField] private RectTransform topBar;
    [SerializeField] private RectTransform bottomBar;
    [SerializeField] private PlayableDirector[] cinematics;
    [SerializeField] private float slideDuration = 0.8f;
    [SerializeField] private float hideBeforeEnd = 1f;
    private float progress;
    private void Start()
    {
        ApplyProgress(0f);
    }
    private void Update()
    {
        float target = IsCinematicPlaying() ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, target, Time.deltaTime / slideDuration);
        // SmoothStep makes the bars slow down when arriving and leaving
        ApplyProgress(Mathf.SmoothStep(0f, 1f, progress));
    }
    private bool IsCinematicPlaying()
    {
        foreach (PlayableDirector director in cinematics)
        {
            if (director == null || director.state != PlayState.Playing) continue;
            // Bars leave a bit before the cinematic ends
            if (director.time < director.duration - hideBeforeEnd) return true;
        }
        return false;
    }
    private void ApplyProgress(float value)
    {
        // value 0 = bars outside the screen, value 1 = bars in place
        topBar.anchoredPosition = new Vector2(0f, topBar.rect.height * (1f - value));
        bottomBar.anchoredPosition = new Vector2(0f, -bottomBar.rect.height * (1f - value));
    }
}
