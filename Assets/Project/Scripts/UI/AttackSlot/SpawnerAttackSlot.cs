using System;
using UnityEngine;
using Zenject;

public class SpawnerAttackSlot : IDisposable
{
    private readonly GameObject _attackSlotPrefab;
    private readonly Transform _parentForAttackSlots;
    private readonly SpawnUnitEventManager _spawnUnitEventManager;
    private DiContainer _container;

    public SpawnerAttackSlot(SpawnUnitEventManager spawnUnitEventManager, GameObject attackSlotProfab,
        DiContainer container, Transform parentForAttackSlots)
    {
        _container = container;
        _attackSlotPrefab = attackSlotProfab;
        _parentForAttackSlots = parentForAttackSlots;
        _spawnUnitEventManager = spawnUnitEventManager;

        if (_spawnUnitEventManager != null)
        {
            _spawnUnitEventManager.OnPlayerSpawn += Spawn;
        }
    }

    public void Dispose()
    {
        _spawnUnitEventManager.OnPlayerSpawn -= Spawn;
    }

    private void Spawn(Player player)
    {
        foreach (var baseAttack in player.BaseAttacks)
        {
            var go = _container.InstantiatePrefab(_attackSlotPrefab, _parentForAttackSlots);
            var attackSlot = go.GetComponent<AttackSlot>();

            if (baseAttack.AttackData is IHasAttackIcon iconData)
            {
                attackSlot.ImageAttack.sprite = iconData.Icon;
            }

            attackSlot.BaseAttack = baseAttack;
        }
    }
}

