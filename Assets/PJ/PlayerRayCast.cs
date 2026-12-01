using UnityEngine;
public class PlayerRayCast
{
    private Transform _CamerTransform;
    private float _rayDistance;
    private LayerMask _wallLayer;
    private Transform _groundChecker;
    private LayerMask _groundLayer;
    private float radiusChecker = 0.5f;
    private float _enemyViewDistance;
    private float _interactDistance;
    private LayerMask _enemyLayer;
    private IGlow _currentGlowObject;
    public PlayerRayCast(Transform playerTransform, Transform groundChecker, LayerMask wallLayer, LayerMask groundLayer,LayerMask enemyLayer, float rayDistance,float enemyViewDistance,float interactDistance)
    {
        _CamerTransform = playerTransform;
        _groundChecker = groundChecker;
        _wallLayer = wallLayer;
        _groundLayer = groundLayer;
        _rayDistance = rayDistance;
        _enemyLayer = enemyLayer;
        _enemyViewDistance = enemyViewDistance;
        _interactDistance = interactDistance;
    }
    public bool CheckWall()
    {
        Ray ray = new Ray(_CamerTransform.position, _CamerTransform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, _rayDistance, _wallLayer))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool CheckGrounded()
    {
        return Physics.CheckSphere(_groundChecker.position, radiusChecker, _groundLayer);
    }
    public bool CheckViewEnemy()
    {
        Ray ray = new Ray(_CamerTransform.position, _CamerTransform.forward);
        if (Physics.Raycast(ray,out RaycastHit hit , _enemyViewDistance, _enemyLayer))
        {
            var enemy = hit.transform.gameObject.GetComponent<IEnemy>();
            if (enemy == null) return false;
            return true;
        }
        return false;
    }
    public void CheckInteract()
    {
        Ray ray = new Ray(_CamerTransform.position, _CamerTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance))
        {
            if(hit.transform.gameObject.TryGetComponent<InteractiveObject>(out var ObjectInteract))
            {
                ObjectInteract.Interact();
            }
        }
    }
    public void CheckGlow()
    {
        Ray ray = new Ray(_CamerTransform.position, _CamerTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance) &&
            hit.transform.gameObject.TryGetComponent<InteractiveObject>(out var objectInteract))
        {
            objectInteract.Glow(true);
            _currentGlowObject = objectInteract;
            // Show "[E] Interactuar" only if the object can still be used
            if (CanvasManager.instance != null)
                CanvasManager.instance.ShowInteractText(objectInteract.CanInteract);
            return;
        }
        ClearGlow();
    }

    public void ClearGlow()
    {
        if (CanvasManager.instance != null)
            CanvasManager.instance.ShowInteractText(false);
        if (_currentGlowObject == null) return;
        _currentGlowObject.Glow(false);
        _currentGlowObject = null;
    }
}
