using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Range Attack")]
public class RangeAttackData  : DamagingAttackData
{
    public float DistanceAttack;
    public ProjectileProfile ProjectileProfile;
}


