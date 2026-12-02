using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInputs))]
public class Player : MonoBehaviour,ITakeDamage ,IHealthLife
{
    private PlayerBodyMovement _playerBodyMovement;
    private PlayerRayCast _playerRayCast;
    private PlayerController _playerController;
    [Header("Jump")]
    [SerializeField]private Transform _groundChecker;
    [SerializeField]private LayerMask _groundLayer;
    [Header("Move")]
    [SerializeField]private LayerMask _wallLayer;
    private float _rayDistance = 1.5f;
    private float _walkSpeed = 5f;
    private float _runSpeed = 10;
    [Header("ViewEnemy")]
    private float _enemyViewDistance = Mathf.Infinity;
    [SerializeField]private LayerMask _enemyLayer;
    [Header("Interact")]
    private float _interactDistance = 5f;
    [Header("Life")]
    [SerializeField]private float _maxHealth;
    private Life _life;
    [Header("Death")]
    [SerializeField] private float _deathDelay = 1.5f;
    private bool _isDead;
    [Header("Inventory")]
    private PlayerRecolectObjects _playerRecolectObjects;
    private int _initBombs = 3;
    private void OnEnable()
    {
        _playerBodyMovement = new PlayerBodyMovement(GetComponent<Rigidbody>(), _walkSpeed);
        _playerRayCast = new PlayerRayCast(Camera.main.transform, _groundChecker, _wallLayer, _groundLayer, _enemyLayer, _rayDistance, _enemyViewDistance, _interactDistance);
        _playerController = new PlayerController(_playerBodyMovement, _playerRayCast, _walkSpeed, _runSpeed);
        _playerRecolectObjects = new PlayerRecolectObjects(_initBombs);
        _life = new Life(_maxHealth);
    }
    private void Update()
    {
        _playerController.OnUpdate();
        if (Input.GetKeyDown(KeyCode.P))
        {
            _life.SetHealthToMax();
        }
    }
    private void FixedUpdate()
    {
        _playerController.OnFixedUpdate();
    }
    private void OnDisable()
    {
        _playerController?.Disable();
        if(_playerController != null) _playerController = null;
        if (_playerRayCast != null) _playerRayCast = null;
        if (_playerBodyMovement != null) _playerBodyMovement = null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * _rayDistance);
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * _enemyViewDistance);
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * _interactDistance);
    }
    public void TakeDamage(float damage)
    {
        if(GetPlayerController._isOnCinematic) return;
        _life.TakeDamage(damage, Die);
    }
    public void HealthLife(float amount)
    {
        _life.Heal(amount);
    }
    private void Die()
    {
        // Life can call this many times: only die once
        if (_isDead) return;
        _isDead = true;
        StartCoroutine(DeathRoutine());
    }
    private IEnumerator DeathRoutine()
    {
        // Freeze the player: no movement, no mouse look, no more damage
        _playerController._isOnCinematic = true;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
        // Hide the weapon (same object the cinematics hide)
        Gun gun = FindObjectOfType<Gun>();
        if (gun != null) gun.gameObject.SetActive(false);
        // Hide the crosshair too
        if (CanvasManager.instance != null) CanvasManager.instance.HideAim();
        // The camera falls to the floor, to the side
        PlayerCameraMovement cameraMovement = FindObjectOfType<PlayerCameraMovement>();
        if (cameraMovement != null) cameraMovement.PlayDeathFall();
        // Stay on the floor a moment, then the usual loading screen
        yield return new WaitForSeconds(_deathDelay);
        ReloadLevel();
    }
    private void ReloadLevel()
    {
        if (SceneLoader.instance != null)
            SceneLoader.instance.ReloadCurrentScene();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public bool IsGrounded { get => _playerController.IsGrounded; }
    public Vector2 MoveVector { get => _playerController.GetMoveVector; }
    public PlayerController GetPlayerController { get => _playerController; }
    public Life GetLife { get => _life; }
    public PlayerRecolectObjects GetPlayerRecolectObjects { get => _playerRecolectObjects; }
}
