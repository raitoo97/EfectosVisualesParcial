using System.Collections;
using UnityEngine;
public class ImpactFrameL0 : MonoBehaviour
{
    [SerializeField] private Material impactFrameMaterial;
    private Coroutine currentImpact;
    private void Awake()
    {
        SetImpact(false);
    }
    // Called from a Timeline signal (duration in seconds)
    public void PlayImpact(float duration)
    {
        if (currentImpact != null) StopCoroutine(currentImpact);
        currentImpact = StartCoroutine(ImpactRoutine(duration));
    }
    private IEnumerator ImpactRoutine(float duration)
    {
        SetImpact(true);
        yield return new WaitForSeconds(duration);
        SetImpact(false);
        currentImpact = null;
    }
    private void SetImpact(bool on)
    {
        if (impactFrameMaterial != null)
            impactFrameMaterial.SetFloat("_OnImpactFrame", on ? 1f : 0f);
    }
    // The material is a project asset: never leave it on (scene reload, stop Play, etc.)
    private void OnDisable()
    {
        SetImpact(false);
    }
}