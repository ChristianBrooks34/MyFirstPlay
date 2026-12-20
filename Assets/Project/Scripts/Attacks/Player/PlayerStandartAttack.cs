using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class PlayerStandardAttack : BaseAttack<PlayerMeleeAttackData>
{
    private Player _player;
    private DamageRules _damageRules;
    private WeaponUpDownAnimationController _swordAnimationController;

    [Inject]
    public void Construct(Player player, DamageRules damageRules, WeaponUpDownAnimationController swordAnimationController)
    {
        _player = player;
        _damageRules = damageRules;
        _swordAnimationController = swordAnimationController;

        _player.CurrentAttack = this;

        _swordAnimationController.Attack += Attack;
        _swordAnimationController.OnStartedSwordUpAnimation += SetAsCurrentAttack;
        _swordAnimationController.OnCancelSwordUpAnimation += CancellAttack;
    }

    private void SetAsCurrentAttack()
    {
        _player.CurrentAttack = this;
        TriggerAttackStarted();
    }

    private void CancellAttack()
    {
        TriggerAttackPerformed();
    }

    public override void Attack()
    {
        if (!CanAttack()) return;
        if (_player.CurrentAttack != this) return;

        TriggerAttack();

        var colliders = AttackHitChecker.GetFrontTargetsInAttackRange(
            _player.transform, _damageRules, _player.Type, AttackData.AttackRadius);

        foreach (var collider in colliders)
        {
            OnHit(collider);
        }

        AttackLoop(AttackData.Cooldown, this.GetCancellationTokenOnDestroy()).Forget();
    }

    public override void OnHit(GameObject gameObject)
    {
        if (gameObject.TryGetComponent<Enemy>(out var enemy))
        {
            enemy.ApplyDamage(_player.CalculateTotalDamage());

            KnockbackControoller.Knockback(
                enemy,
                enemy.transform.position - _player.transform.position
            );
        }
    }

    private void OnDestroy()
    {
        if (_swordAnimationController != null)
        {
            _swordAnimationController.Attack -= Attack;
            _swordAnimationController.OnStartedSwordUpAnimation -= SetAsCurrentAttack;
            _swordAnimationController.OnCancelSwordUpAnimation -= CancellAttack;
        }
    }
}
