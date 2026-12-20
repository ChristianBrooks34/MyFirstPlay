using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Player Summon Attack")]
public class PlayerSummonAttackData : SummonAttackData, IHasAttackIcon
{
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;
}


