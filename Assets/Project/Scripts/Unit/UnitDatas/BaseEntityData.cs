using System;

[Serializable]
public class BaseEntityData : BaseData
{
    public int MaxHealth;
    public float DeadCooldown;
    public UnitSize SizeType = UnitSize.Medium;
}
