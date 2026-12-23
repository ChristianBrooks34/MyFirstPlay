using UnityEngine;

public class ProjectileMovement : BaseProjectileMovement
{
    [SerializeField] private Projectile _projectile;

    private void OnEnable()
    {
        if (_projectile != null)
        {
            _projectile.OnInitialized += Initialize;
        }
    }

    private void OnDisable()
    {
        if (_projectile != null)
        {
            _projectile.OnInitialized -= Initialize;
        }
    }

    public override void MoveBall()
    {
        if (!CanMove()) return;

        Vector3 offset = _projectile.transform.position + Direction * (_projectile.BaseData.Speed * Time.deltaTime);

        Rotation.RotateTowardsTarget(_projectile.gameObject, offset, 100f);

        _projectile.transform.position = offset;
    }

    private void Initialize()
    {
        SetDirection(_projectile.Direction.normalized);

        float angleInRadians = Mathf.Atan2(Direction.y, Direction.x);
        float angleInDegrees = angleInRadians * Mathf.Rad2Deg;

        _projectile.transform.localRotation = Quaternion.Euler(0, 0, angleInDegrees);
    }

    private bool CanMove()
    {
        if (_projectile == null) return false;

        return Direction != Vector3.zero && !_projectile.IsExplosion;
    }
}
