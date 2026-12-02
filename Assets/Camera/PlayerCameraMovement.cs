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
    [Header("Death")]
    [SerializeField] private float deathFallDuration = 0.7f;
    [SerializeField] private float deathDropHeight = 2f;
    [SerializeField] private float deathRollAngle = 80f;
    private float _deathStartTime = -1f;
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
        // Death fall: the camera drops to the floor and rolls to the side
        float roll = 0f;
        if (_deathStartTime >= 0f)
        {
            float t = Mathf.Clamp01((Time.time - _deathStartTime) / deathFallDuration);
            float fall = t * t; // starts slow and speeds up, like a real fall
            roll = deathRollAngle * fall;
            state.PositionCorrection += Vector3.down * deathDropHeight * fall;
        }
        // Always apply the stored look direction (plus the roll when dying)
        state.RawOrientation = Quaternion.Euler(-_startingRotation.y, _startingRotation.x, roll);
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
    // Called when the player dies: the camera starts falling to the floor
    public void PlayDeathFall()
    {
        if (_deathStartTime < 0f)
            _deathStartTime = Time.time;
    }
}
