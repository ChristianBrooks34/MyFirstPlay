using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Player Charged Melee Attack")]
public class PlayerChargedMeleeAttackData : ChargedMeleeAttackData, IHasAttackIcon
{
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;

    public float MinHoldTime = 0.2f;

    public float MaxHoldTime = 1.5f;

    public ChargeScaleEffect ChargeScaleEffect;
}


