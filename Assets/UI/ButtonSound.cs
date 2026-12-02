using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private string clipName = "UIConfirmButton";
    [SerializeField] private float volume = 0.5f;

    private void Awake()
    {
        // Play the sound every time this button is clicked
        GetComponent<Button>().onClick.AddListener(PlaySound);
    }

    private void PlaySound()
    {
        if (SoundManager.Instance == null) return;
        AudioClip clip = SoundManager.Instance.GetAudioClip(clipName);
        if (clip != null)
            SoundManager.Instance.PlayClipMenu(clip, volume, false);
    }
}
