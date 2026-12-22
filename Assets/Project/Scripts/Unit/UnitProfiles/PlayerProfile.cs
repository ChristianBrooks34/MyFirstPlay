using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Unit/Player")]
public class PlayerProfile : EntityProfile<PlayerData>
{
    public GameObject UnitPrefabForUI;
    public GameObject SwordChargeBarPrefab;

    public List<DevelopItemFloat> GetAllDevelops(PlayerData data)
    {
        return new List<DevelopItemFloat>
        {
            data.Health,
            data.Damage,
            data.SpeedMovement
        };
    }
}


