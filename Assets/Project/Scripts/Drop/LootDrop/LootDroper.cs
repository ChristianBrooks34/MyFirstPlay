using UnityEngine;
using Zenject;

public class LootDroper
{
    private readonly UnitEventManager _unitEventManager;
    private readonly DropContainer _dropContainer;
    private readonly IInstantiator _instantiator;

    public LootDroper(IInstantiator instantiator, UnitEventManager unitEventManager, DropContainer dropContainer)
    {
        _instantiator = instantiator;
        _dropContainer = dropContainer;
        _unitEventManager = unitEventManager;

        _unitEventManager.OnDeadUnit += Drop;
    }

    public void Drop(Unit unit)
    {
        var dropItem = GetRandomDrop(unit);

        if (dropItem == null) return;
        if (dropItem.DropProfile.DropPrefab == null) return;

        var go = _instantiator.InstantiatePrefab(
            dropItem.DropProfile.DropPrefab,
            unit.PointDropSpawn.position,
            Quaternion.identity,
            null);

        var drop = go.GetComponent<Drop>();

        drop.DropProfile = dropItem.DropProfile;
        drop.Count = Random.Range(dropItem.MinDropCount, dropItem.MaxDropCount + 1);

        _dropContainer.Add(go);
    }

    private DropItem GetRandomDrop(Unit unit)
    {
        if (unit?.UnitData is not EnemyData enemyData || enemyData.DropItems == null || enemyData.DropItems.Count == 0)
        {
            return null;
        }

        var totalWeight = 0f;

        enemyData.DropItems.ForEach(x => totalWeight += x.DropRage);

        if (totalWeight <= 0) return null;

        float randomValue = Random.Range(0, totalWeight);

        var camulativeWeight = 0f;

        foreach (var e in enemyData.DropItems)
        {
            camulativeWeight += e.DropRage;

            if (randomValue < camulativeWeight)
            {
                return e;
            }
        }

        return null;
    }
}
