using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Charged Melee Attack")]
public class ChargedMeleeAttackData : MeleeAttackData
{
    public float MaxChargeDamage;
    
    public float MaxChargeTime = 1.5f;
}


