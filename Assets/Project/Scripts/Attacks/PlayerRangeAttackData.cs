using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Player Range Attack")]
public class PlayerRangeAttackData : RangeAttackData, IHasAttackIcon
{
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;
}


