using System;
using System.Collections.Generic;

[Serializable]
public class EnemyData : BaseEntityData
{
    public float Damage;
    public int RewardExp;
    public List<DropItem> DropItems;
}
