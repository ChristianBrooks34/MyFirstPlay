using System;
using UnityEngine;

public class UnitLevelManager : IDisposable
{
    private readonly GlobalEventManager _globalEventManager;
    private readonly Game _game;

    public UnitLevelManager(GlobalEventManager globalEventManager, Game game)
    {
        _globalEventManager = globalEventManager;
        _game = game;

        _globalEventManager.OnDeadEnemy += OnEnemyDead;
    }

    private void OnEnemyDead(Enemy enemy)
    {
        PlayerLevelUp();
    }

    public void PlayerLevelUp()
    {
        var selectedPlayer = _game.GameData.SelectedPlayer.Value;
        var playerData = selectedPlayer.Data;
        var progression = playerData.Progression;

        if (progression.CurrentLevel >= progression.MaxLevel) return;
        if (progression.Exp < progression.LevelUpExp) return;

        progression.Exp -= progression.LevelUpExp;

        progression.LevelUpExp =
            (int)Mathf.Round(progression.LevelUpExp * progression.LevelUpExpMultiplier);

        progression.CurrentLevel++;

        playerData.MaxHealth += (int)playerData.Health.IncrementValue;

        _globalEventManager.TriggerChangePlayerExp();

        foreach (var developProfile in selectedPlayer.GetAllDevelops(playerData))
        {
            developProfile.Develop();
        }

        _globalEventManager.TriggerChangePlayerLevel();

        if (progression.Exp >= progression.LevelUpExp)
        {
            PlayerLevelUp();
        }
    }

    public void Dispose()
    {
        _globalEventManager.OnDeadEnemy -= OnEnemyDead;;
    }
}
