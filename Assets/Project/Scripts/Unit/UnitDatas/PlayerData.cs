using System;

[Serializable]
public class PlayerData : BaseEntityData
{
    public int BaseMaxHealth;
    public ProgressionData Progression;

    public DevelopItemFloat Health = new DevelopItemFloat();
    public DevelopItemFloat Damage = new DevelopItemFloat();
    public DevelopItemFloat SpeedMovement = new DevelopItemFloat();

    public KnockbackData KnockbackData;
    public float SpeedRegeneration;
    public WeaponProfile WeaponProfile;
}
