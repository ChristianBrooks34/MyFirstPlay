using System;
using UnityEngine;

public interface IProjectileRuntimeBehavior : IDisposable
{
    void Initialize();
    void Update(float deltaTime);
    void OnHit(GameObject hitTarget);
    void OnTimeExpired();
}
