using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attacks/Circle Range Attack")]
public class CircleRangeAttackData : RangeAttackData
{
    [Min(1)] public int ProjectilesCount = 8;
    public float SpawnOffsetRadius = 0.5f;
}
