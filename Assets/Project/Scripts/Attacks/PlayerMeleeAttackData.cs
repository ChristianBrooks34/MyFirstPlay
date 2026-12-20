using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Player Melee Attack")]
public class PlayerMeleeAttackData : MeleeAttackData, IHasAttackIcon
{
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;
}


