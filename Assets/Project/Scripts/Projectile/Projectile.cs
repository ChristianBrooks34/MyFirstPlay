using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Zenject;

public class Projectile : MonoBehaviour
{
    public Explosion Explosion;

    public ProjectileTrigerChecker ProjectileTrigerChecker { get; private set; }
    public Unit SourceUnit { get; private set; }
    public bool IsDestroyed { get; private set; }
    public bool IsExplosion { get; private set; }
    public Unit Target { get; private set; }
    public ProjectileContainer ProjectileContainer { get; private set; }
    public BaseProjectileMovement ProjectileMovement { get; private set; }
    public Vector2 Direction { get; private set; }
    public ProjectileData BaseData => _baseData;

    private ProjectileData _baseData;
    private ProjectilePool _projectilePool;
    private readonly List<IProjectileRuntimeBehavior> _behaviors = new List<IProjectileRuntimeBehavior>();
    private bool _hasExplosiveModule;
    private float _currentLifeTime;
    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider2D;

    public event Action OnInitialized;
    public event Action OnExplosion;

    [Inject]
    public void Construct(ProjectileContainer projectileContainer, ProjectilePool projectilePool)
    {
        ProjectileContainer = projectileContainer;
        _projectilePool = projectilePool;

        if (Explosion != null)
        {
            Explosion.OnCanceled += OnExplosionCanceled;
        }
    }

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        ProjectileMovement = GetComponent<BaseProjectileMovement>();
        ProjectileTrigerChecker = GetComponent<ProjectileTrigerChecker>();
    }

    public void Initialized(ProjectileData data, Vector2 direction, Unit sourceUnit = null, Unit target = null)
    {
        Target = target;
        SourceUnit = sourceUnit;
        _baseData = data;
        Direction = direction;

        ClearBehaviors();
        _hasExplosiveModule = false;

        if (_baseData?.ProjectileModules != null)
        {
            for (int i = 0; i < _baseData.ProjectileModules.Count; i++)
            {
                var module = _baseData.ProjectileModules[i];
                if (module == null) continue;

                if (module is ExplosiveModule)
                {
                    _hasExplosiveModule = true;
                }

                var behavior = module.CreateBehavior(this);
                behavior.Initialize();
                _behaviors.Add(behavior);
            }
        }

        TriggerInitialize();
    }

    public void RecycleActivate()
    {
        IsExplosion = false;
        _currentLifeTime = 0f;

        if (_spriteRenderer != null) _spriteRenderer.enabled = true;
        if (_boxCollider2D != null) _boxCollider2D.enabled = true;
        if (Explosion != null) Explosion.CanselExplosion();

        gameObject.SetActive(true);
        ProjectileContainer.Add(this);
    }

    public void RecycleDeactivate()
    {
        ProjectileContainer.Remove(this);
        ClearBehaviors();

        SourceUnit = null;
        Target = null;
        _baseData = null;
        Direction = Vector2.zero;
        IsExplosion = false;
        _currentLifeTime = 0f;

        if (Explosion != null) Explosion.CanselExplosion();
        gameObject.SetActive(false);
    }

    public void TickProjectile(float deltaTime)
    {
        if (IsExplosion || IsDestroyed || _baseData == null) return;

        _currentLifeTime += deltaTime;
        if (_currentLifeTime >= _baseData.TimeLiveInSeconds)
        {
            for (int i = 0; i < _behaviors.Count; i++)
            {
                _behaviors[i].OnTimeExpired();
            }

            if (!_hasExplosiveModule && !IsExplosion)
            {
                Delete();
            }
            return;
        }

        for (int i = 0; i < _behaviors.Count; i++)
        {
            _behaviors[i].Update(deltaTime);
        }

        if (ProjectileMovement != null)
        {
            ProjectileMovement.MoveBall();
        }
    }

    protected void TriggerInitialize()
    {
        OnInitialized?.Invoke();
    }

    private void OnDestroy()
    {
        IsDestroyed = true;
        if (Explosion != null)
        {
            Explosion.OnCanceled -= OnExplosionCanceled;
        }

        ClearBehaviors();
    }

    private void ClearBehaviors()
    {
        for (int i = 0; i < _behaviors.Count; i++)
        {
            _behaviors[i].Dispose();
        }
        _behaviors.Clear();
    }

    public void UpdateDirection(Vector3 newDirection)
    {
        Direction = newDirection;

        if (ProjectileMovement != null)
        {
            ProjectileMovement.SetDirection(newDirection);
        }
    }

    public void NotifyHit(GameObject hitTarget)
    {
        if (IsDestroyed || IsExplosion) return;

        for (int i = 0; i < _behaviors.Count; i++)
        {
            _behaviors[i].OnHit(hitTarget);
        }

        if (!_hasExplosiveModule)
        {
            ActiveExplosive(hitTarget, null);
        }
    }

    public void ActiveExplosive(GameObject directHitGameObject, ExplosiveModule explosiveModule = null)
    {
        Debug.LogError("ActiveExplosive");
        if (IsDestroyed || IsExplosion || gameObject == null || !gameObject.activeSelf)
            return;
        Debug.LogError("ActiveExplosive 1");

        IsExplosion = true;

        DisableComponents();

        if (Explosion != null)
        {
            Debug.LogError("ActiveExplosive 2");

            Explosion.gameObject.SetActive(true);
            Unit hitUnit = directHitGameObject != null ? directHitGameObject.GetComponentInParent<Unit>() : null;

            if (hitUnit != null && SourceUnit != null && SourceUnit != hitUnit)
            {
                Debug.LogError("ActiveExplosive 3");

                Explosion.Explosive(this, hitUnit.gameObject, explosiveModule);
            }
            else
            {
                Debug.LogError("ActiveExplosive 4");
                Explosion.Explosive(this, null, explosiveModule);
            }
        }
        else
        {
            Delete();
        }

        OnExplosion?.Invoke();
    }

    protected void DisableComponents()
    {
        if (TryGetComponent<SpriteRenderer>(out var spriteRenderer))
            spriteRenderer.enabled = false;

        if (TryGetComponent<BoxCollider2D>(out var boxCollider2D))
            boxCollider2D.enabled = false;
    }
    
    private void Delete()
    {
        if (IsDestroyed) return;

        if (_projectilePool != null)
        {
            _projectilePool.ReturnProjectile(this);
        }
        else
        {
            ProjectileContainer.Remove(this);
            Destroy(gameObject);
        }
    }

    protected void OnExplosionCanceled()
    {
        Delete();
    }
}

