using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UnitProfileManager
{
    public void InitializeAllUnitProfile()
    {
        var playerProfiles = LoadAllUnitProfile();

        if (playerProfiles == null || !playerProfiles.Any())
        {
            Debug.LogError("Не удалось загрузить PlayerProfile. Проверьте папку Resources/Units.");
            return;
        }

        foreach (var playerProfile in playerProfiles)
        {
            if (playerProfile == null || playerProfile.Data == null)
            {
                Debug.LogError("Обнаружен null PlayerProfile или Data в списке. Пропускаем...");
                continue;
            }

            var data = playerProfile.Data;

            data.Progression.Exp = 0;
            data.Progression.LevelUpExp = data.Progression.StartLevelUpExp;
            data.Progression.CurrentLevel = 0;

            data.Health.StartValue = data.BaseMaxHealth;
            data.MaxHealth = (int)data.Health.StartValue;
            data.Health.CurrentValue = data.Health.StartValue;
            data.Health.Price = data.Health.StartPrice;
            data.Health.NumberDevelop = 0;

            data.SpeedMovement.StartValue = data.SpeedMovement.BaseStartValue;
            data.SpeedMovement.CurrentValue = data.SpeedMovement.StartValue;
            data.SpeedMovement.Price = data.SpeedMovement.StartPrice;
            data.SpeedMovement.NumberDevelop = 0;

            data.Damage.StartValue = data.Damage.BaseStartValue;
            data.Damage.CurrentValue = data.Damage.StartValue;
            data.Damage.Price = data.Damage.StartPrice;
            data.Damage.NumberDevelop = 0;
        }
    }

    private List<PlayerProfile> LoadAllUnitProfile()
    {
        return Resources.LoadAll<PlayerProfile>("Units").ToList();
    }
}
