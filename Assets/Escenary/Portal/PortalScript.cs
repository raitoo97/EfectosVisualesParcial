using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
public class PortalScript : MonoBehaviour
{
    [SerializeField] private PlayableDirector endCinematic;
    private bool alreadyTriggered;
    private void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered || other.gameObject.layer != 6) return;
        alreadyTriggered = true;
        if (endCinematic != null)
            endCinematic.Play();
        else
            SceneManager.LoadScene(0);
    }
}
