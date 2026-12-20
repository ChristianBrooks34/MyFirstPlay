using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Player Circle Range Attack")]
public class PlayerCircleRangeAttackData : CircleRangeAttackData, IHasAttackIcon
{
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;
}
