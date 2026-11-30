using Cinemachine;
using UnityEngine;
public class PlayerCameraMovement : CinemachineExtension
{
    private PlayerInputs _characterInputs;
    private Vector3 _startingRotation;
    private bool _hasStartingRotation;
    [SerializeField] private float ClampleAngle;
    [SerializeField] private float Sensitivity;
    private Player _player;
    protected override void Awake()
    {
        base.Awake();
        ClampleAngle = 60f;
        Sensitivity = 0.35f;
        _characterInputs = PlayerInputs.instance;
    }
    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (!vcam.Follow || stage != CinemachineCore.Stage.Aim) return;
        if (GameManager.instance != null)
            _player = GameManager.instance.player;
        // First time: look where the player body is facing
        if (!_hasStartingRotation)
            SnapToDirection(vcam.Follow.forward);
        // Mouse only moves the camera outside cinematics
        bool isOnCinematic = _player?.GetPlayerController?._isOnCinematic == true;
        if (!isOnCinematic && _characterInputs != null)
        {
            Vector2 mouseMovement = _characterInputs.GetMouseMovement();
            _startingRotation.x += mouseMovement.x * Sensitivity;
            _startingRotation.y += mouseMovement.y * Sensitivity;
            _startingRotation.y = Mathf.Clamp(_startingRotation.y, -ClampleAngle, ClampleAngle);
        }
        // Always apply the stored look direction
        state.RawOrientation = Quaternion.Euler(-_startingRotation.y, _startingRotation.x, 0f);
    }
    public void SlerpToDirection(Vector3 targetDirection, float speed)
    {
        Quaternion currentRotation = Quaternion.Euler(-_startingRotation.y, _startingRotation.x, 0f);
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        Quaternion smoothRotation = Quaternion.Slerp(currentRotation, targetRotation, speed * Time.deltaTime);
        Vector3 euler = smoothRotation.eulerAngles;
        _startingRotation.x = euler.y;
        _startingRotation.y = -NormalizeAngle(euler.x);
        _startingRotation.y = Mathf.Clamp(_startingRotation.y, -ClampleAngle, ClampleAngle);
    }
    private float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;
        return angle;
    }
    public void SnapToDirection(Vector3 targetDirection)
    {
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
        Vector3 euler = targetRotation.eulerAngles;
        _startingRotation.x = euler.y;
        _startingRotation.y = -NormalizeAngle(euler.x);
        _startingRotation.y = Mathf.Clamp(_startingRotation.y, -ClampleAngle, ClampleAngle);
        _hasStartingRotation = true;
    }
    public Vector3 GetCurrentForward()
    {
        return Quaternion.Euler(-_startingRotation.y, _startingRotation.x, 0f) * Vector3.forward;
    }
}
