using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using Zenject;

public class PlayerChargeAttack : BaseAttack<PlayerChargedMeleeAttackData>, IAnimation
{
    private Player _player;
    private DamageRules _damageRules;
    private Vector3 _startLocalScale;
    private CancellationTokenSource _cts;
    private SpriteRenderer _weaponSpriteRenderer;
    private PlayerEventManager _playerEventManager;
    private AnimationCurvesConfig _animationCurvesConfig;
    private PlayerAttackController _playerAttackController;
    private WeaponUpDownAnimationController _swordAnimationController;

    private float _currentHoldTime;
    private float _chargedDamage;

    public event Action OnStartedCharge;
    public event Action OnCanceledCharge;
    public event Action<float> OnChangeCharge;

    [Inject]
    public void Construct(Player player, PlayerAttackController playerAttackController, WeaponUpDownAnimationController swordAnimationController,
            PlayerEventManager playerEventManager, DamageRules damageRules, AnimationCurvesConfig animationCurvesConfig)
    {
        _player = player;
        _damageRules = damageRules;
        _playerEventManager = playerEventManager;
        _animationCurvesConfig = animationCurvesConfig;
        _playerAttackController = playerAttackController;
        _swordAnimationController = swordAnimationController;

        _weaponSpriteRenderer = _player.Weapon.GetComponentInChildren<SpriteRenderer>();

        _startLocalScale = _weaponSpriteRenderer.transform.localScale;

        _swordAnimationController.Attack += Attack;

        _swordAnimationController.OnAttackButtonHeld += StartAnimation;
        _playerEventManager.OnCanseledAttack += CancelAnimateDiagonalWaveScale;
        _swordAnimationController.OnCancelSwordDownAnimation += CancelAnimation;
    }

    public override void Attack()
    {
        if (!(_player.CurrentAttack is PlayerChargeAttack)) return;
        if (!CanAttack()) return;

        StopChargeEffect();

        _player.CurrentAttack = this;
        TriggerAttack();

        AttackLoop(AttackData.Cooldown, _player.GetCancellationTokenOnDestroy()).Forget();

        var colliders = AttackHitChecker.GetFrontTargetsInAttackRange(
            _player.transform, _damageRules, _player.Type, AttackData.AttackRadius);

        foreach (var collider in colliders)
        {
            if (collider.GetComponent<Enemy>() != null)
            {
                ApplyHit(collider, _chargedDamage);
            }
        }
    }

    private void ApplyHit(GameObject target, float attackDamage)
    {
        var enemy = target.GetComponent<Enemy>();
        if (enemy == null) return;

        float totalDamage = _player.UnitProfile.BaseData.Damage.StartValue + attackDamage;
        enemy.ApplyDamage(totalDamage);

        KnockbackControoller.Knockback(
            enemy,
            enemy.transform.position - _player.transform.position
        );
    }

    public void StartAnimation()
    {
        if (!CanAttack())
        {
            _swordAnimationController.StartAnimationSwordDown();
            return;
        }
        if (_playerAttackController.ButtonHoldTime < AttackData.MinHoldTime) return;
        if (_player.CurrentAttack == this) return;

        _player.CurrentAttack = this;

        OnStartedCharge?.Invoke();

        StopChargeEffect();
        _cts = new CancellationTokenSource();

        ChargeRoutineAsync(_cts.Token).Forget();

        if (AttackData.ChargeScaleEffect != null)
        {
            AttackData.ChargeScaleEffect.PlayWithDurationAsync(
                _cts.Token,
                _weaponSpriteRenderer.gameObject,
                _animationCurvesConfig,
                AttackData.MaxHoldTime
            ).Forget();
        }
    }
    
    private void CancelAnimation()
    {
        if (_player.CurrentAttack != this) return;
        ResetWeaponScale();
    }

    public void CancelAnimateDiagonalWaveScale()
    {
        if (_cts == null) return;

        _chargedDamage = CalculateDamage();

        OnCanceledCharge?.Invoke();
        _swordAnimationController.CancelSwordUpAnimation();

        StopChargeEffect();
    }

    private float CalculateDamage()
    {
        float normalizeHoldTime = Mathf.Clamp01(_currentHoldTime / AttackData.MaxHoldTime);
        return Mathf.Lerp(AttackData.Damage, AttackData.MaxChargeDamage, normalizeHoldTime);
    }

    private void StopChargeEffect()
    {
        if (_cts == null) return;

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }

    private void ResetWeaponScale()
    {
        if (_weaponSpriteRenderer != null)
        {
            _weaponSpriteRenderer.transform.localScale = _startLocalScale;
        }
    }

    private async UniTaskVoid ChargeRoutineAsync(CancellationToken token)
    {
        _currentHoldTime = 0f;

        try
        {
            while (_currentHoldTime < AttackData.MaxHoldTime)
            {
                token.ThrowIfCancellationRequested();

                _currentHoldTime = Mathf.Min(_currentHoldTime + Time.deltaTime, AttackData.MaxHoldTime);
                OnChangeCharge?.Invoke(_currentHoldTime);

                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void OnDestroy()
    {
        StopChargeEffect();

        if (_swordAnimationController != null)
        {
            _swordAnimationController.Attack -= Attack;
            _swordAnimationController.OnAttackButtonHeld -= StartAnimation;
            _swordAnimationController.OnCancelSwordDownAnimation -= CancelAnimation;
        }

        if (_playerEventManager != null)
        {
            _playerEventManager.OnCanseledAttack -= CancelAnimateDiagonalWaveScale;
        }
    }
}