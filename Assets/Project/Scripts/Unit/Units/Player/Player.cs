using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Player : Unit, IKnockbackable, IPicked, IDisposable, IDamageable
{
    [NonSerialized] public GameObject PlayerContext;
    [NonSerialized] public HealthBar HealthBar;
    [SerializeField] private GameObject _hitBox;

    public Transform PointDamageBloodSplash;
    public Weapon Weapon;
    
    protected PlayerEventManager playerEventManager;
    protected LevelEventManager levelEventManager;

    public PlayerProfile PlayerProfile { get; private set; }
    public PlayerData PlayerData { get; private set; }
    public List<BaseAttack> BaseAttacks { get; protected set; }
    public bool CanBeAttacked { get; set; }
    public bool IsPushing { get; set; }

    public override float CalculateTotalDamage()
    {
        float baseUnitDamage = PlayerData.Damage.CurrentValue;

        if (CurrentAttack?.AttackData is DamagingAttackData damagingAttack)
        {
            return baseUnitDamage + damagingAttack.Damage;
        }

        return baseUnitDamage;
    }

    public virtual void Initialize(PlayerProfile playerProfile)
    {
        base.Initialize(playerProfile);

        PlayerProfile = playerProfile;
        PlayerData = playerProfile.Data;

        playerEventManager.TriggerPlayerInitialize(this);

        Health = new Health(PlayerData.Health.CurrentValue);

        HealthBar.Initialize(this, Health);

        CanBeAttacked = true;
    }

    public virtual void ApplyDamage(float damage)
    {
        var resultDamage = Mathf.Round(damage);

        if (Health.CurrentValue - resultDamage <= 0)
        {
            Health.Substract(resultDamage);

            Dead();
            return;
        }

        Health.Substract(resultDamage);

        playerEventManager.TriggerDamage(resultDamage);
    }

    public virtual void Dead()
    {
        if (IsDead) return;

        IsDead = true;

        GetComponent<Collider2D>().isTrigger = true;
        Destroy(GetComponent<BoxCollider2D>());
        Destroy(GetComponent<Rigidbody2D>());
        Destroy(_hitBox);

        if (Weapon != null) Weapon.gameObject.SetActive(false);

        levelEventManager.TriggerDeadPlayer(this);
        playerEventManager.TriggerDead(this);

        DeadRoutine(
            () => gameObject.SetActive(false),
            UnitData.DeadCooldown,
            this.GetCancellationTokenOnDestroy())
            .Forget();
    }

    public void TryPick(IPickable pickable)
    {
        pickable.OnPicked();
    }

    public void Dispose()
    {
        playerEventManager.OnPickableEnter -= TryPick;
    }

    public virtual bool TryApplyDamage(float damage)
    {
        if (!CanBeAttacked) return false;

        ApplyDamage(damage);

        return true;
    }

    public void Knockback(Vector2 direction)
    {
        KnockbackControoller.KnockbackCoroutine(direction, this, PlayerData.KnockbackData).Forget();
    }
}