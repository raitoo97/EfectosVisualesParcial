using Cinemachine;
using System.Collections;
using UnityEngine;
public class CameraAnimation : MonoBehaviour
{
    [SerializeField]private CinemachineVirtualCamera _camera;
    [SerializeField] private Camera _glowCamera;
    [Header("FOV")]
    private float _defaultFOV = 60f;
    private float _runningFOV = 85f;
    private float _transitionDuration = 0.2f;
    private Coroutine _coroutineFov;
    private void Update()
    {
        var moveVector = GameManager.instance.player.MoveVector;
        if (PlayerInputs.instance.RunAction() && moveVector != Vector2.zero && !GameManager.instance.player.GetPlayerController.IsUnderAcid && !GameManager.instance.player.GetPlayerController._isOnCinematic)
        {
            if (_coroutineFov != null)
                StopCoroutine(_coroutineFov);
            _coroutineFov = StartCoroutine(ChangeFOV(_runningFOV));
        }
        else
        {
            if (_coroutineFov != null)
                StopCoroutine(_coroutineFov);
            _coroutineFov = StartCoroutine(ChangeFOV(_defaultFOV));
        }
    }
    private IEnumerator ChangeFOV(float targetFov)
    {
        float startFov = _camera.m_Lens.FieldOfView;
        float elapsedTime = 0f;
        while(elapsedTime <= _transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float currentFov = Mathf.Lerp(startFov, targetFov, elapsedTime / _transitionDuration);
            _camera.m_Lens.FieldOfView = currentFov;
            _glowCamera.fieldOfView = currentFov;
            yield return new WaitForEndOfFrame();
        }
        _camera.m_Lens.FieldOfView = targetFov;
        _glowCamera.fieldOfView = targetFov;
    }
}
