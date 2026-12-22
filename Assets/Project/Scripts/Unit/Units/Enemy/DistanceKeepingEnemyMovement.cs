using UnityEngine;
using Zenject;

public class DistanceKeepingEnemyMovement : BaseMove
{
    [SerializeField] private float _safeDistance;

    private Enemy _enemy;
    private EnemyEventManager _enemyEventManager;
    private EnemyStateMachine _enemyStateMachine;
    private EnemyMoveContainer _enemyMoveContainer;

    [Inject]
    public void Construct(Enemy enemy, EnemyEventManager enemyEventManager, EnemyStateMachine enemyStateMachine,
        EnemyMoveContainer enemyMoveContainer)
    {
        _enemy = enemy;
        _enemyEventManager = enemyEventManager;
        _enemyStateMachine = enemyStateMachine;
        _enemyMoveContainer = enemyMoveContainer;

        if (!_enemy.IsEnemyMoveRegisteredInContainer)
        {
            _enemyMoveContainer.Add(this);
            _enemy.IsEnemyMoveRegisteredInContainer = true;
        }
    }

    public override void Move()
    {
        if (!CanMove()) return;

        Offset = GetMoveOffset();

        _enemy.transform.position += new Vector3(Offset.x, Offset.y, 0);

        _enemyEventManager.TriggerMove();
    }

    private Vector3 GetMoveOffset()
    {
        if (_enemy.EnemyData is not MovableEnemyData movableData)
            return Vector3.zero;

        var direction = GetMoveDirectional(_enemy.Target.transform.position);

        ChargeDirection(direction);

        return new Vector3(direction.normalized.x, direction.normalized.y, 0)
            * movableData.SpeedMovement * Time.deltaTime;
    }

    private Vector3 GetMoveDirectional(Vector3 target)
    {
        return target - _enemy.transform.position;
    }

    public bool CanMove()
    {
        return
            _enemy.EnemyData is MovableEnemyData &&
            _enemyStateMachine.CurrentState != EnemyState.Dead &&
            !_enemy.IsDisposable &&
            !_enemy.IsDead &&
            _enemy.Target != null &&
            !_enemy.Target.IsDead &&
            CheckDistanceToTarget();
    }

    public void OnDestroy()
    {
        _enemyMoveContainer.Remove(this);
    }

    private bool CheckDistanceToTarget()
    {
        return _safeDistance < Vector3.Distance(_enemy.transform.position, _enemy.Target.transform.position);
    }
}
