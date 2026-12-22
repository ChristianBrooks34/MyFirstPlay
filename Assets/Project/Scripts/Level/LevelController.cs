using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class LevelController : MonoBehaviour
{
    public Transform ParentPlayerHealthBar;
    public Transform ParentPlayer;
    public Transform ParentEnemyHealthBar;
    public Transform ParentEnemy;
    public int CountAliveEnemy;
    public bool IsLevelOpen { get; private set; }


    private SpawnUnitEventManager _spawnUnitEventManager;
    private GlobalEventManager _globalEventManager;
    private SpawnUnitFactory _spawnUnitFactory;
    private CancellationTokenSource _levelCts;
    private LevelData _levelData;
    private WaveManager _waveManager;
    private Player _player;
    private Game _game;


    [Inject]
    public void Construct(SpawnUnitFactory spawnUnitFactory, Game game, WaveManager waveManager,
        SpawnUnitEventManager spawnUnitEventManager, GlobalEventManager globalEventManager)
    {
        _globalEventManager = globalEventManager;
        _spawnUnitEventManager = spawnUnitEventManager;
        _spawnUnitFactory = spawnUnitFactory;
        _waveManager = waveManager;
        _game = game;

        if (_spawnUnitFactory == null)
        {
            Debug.LogError("SpawnUnitFactory not initialized!");
            return;
        }
        _levelData = _game.GameData.CurrentLevel;

        WaveNumberInitialize(_levelData.Waves);

        _globalEventManager.OnClouseStartLevelMenu += StartLevel;
        _globalEventManager.OnExitLevel += HandleExitLevel;
    }

    private void StartLevel()
    {
        CancelLevelTask();
        _levelCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
        StartLevelAsync(_levelCts.Token).Forget();
    }

    private async UniTask StartLevelAsync(CancellationToken token)
    {
        if (_levelData == null) return;
        Debug.LogError("StartLevelAsync");
        IsLevelOpen = true;

        await UniTask.Delay(300, cancellationToken: token);

        if (!IsLevelOpen || token.IsCancellationRequested) return;

        Debug.LogError("SpawnPlayer(_game.GameData.SelectedPlayer.Value);");

        SpawnPlayer(_game.GameData.SelectedPlayer.Value);

        foreach (var wave in _levelData.Waves)
        {
            await UniTask.Delay(wave.WaveSpawnDelayInMilliseconds, cancellationToken: token);

            wave.IsWaveActive = true;

            if (!IsLevelOpen) break;

            await _waveManager.StartWave(wave, token);

            while (CountAliveEnemy > 0)
            {
                await UniTask.Delay(100, cancellationToken: token);
            }

            wave.IsWaveActive = false;
        }

        _globalEventManager.TriggerWinLevel(_levelData);
    }

    public Enemy SpawnEnemy(EntityProfile entityProfile)
    {
        if (_spawnUnitFactory == null)
        {
            Debug.LogError("SpawnUnitFactory is null in SpawnEnemy!");
            return null;
        }

        if (_player == null)
        {
            Debug.LogWarning("Player is not initialized yet. Cannot spawn enemy.");
            return null;
        }

        var randomPoint = RandomPointGenerator.GetRandomPointOutsideScreenBorder(1);

        var enemy = _spawnUnitFactory.EnemySpawn(
             entityProfile,
             randomPoint,
             ParentEnemy,
             ParentEnemyHealthBar,
             _player
             );

        return enemy;
    }

    public Player SpawnPlayer(PlayerProfile playerProfile)
    {
        _player = _spawnUnitFactory.PlayerSpawn(
            playerProfile,
            Vector2.zero,
            ParentPlayer,
            ParentPlayerHealthBar
            );

        _spawnUnitEventManager.TriggerPlayerSpawn(_player);

        return _player;
    }

    private void WaveNumberInitialize(List<Wave> waves)
    {
        for (int i = 0; i < waves.Count; i++)
        {
            waves[i].NumberWave = i + 1;
        }
    }

    private void HandleExitLevel()
    {
        IsLevelOpen = false;
        CancelLevelTask();

        if (_player != null)
        {
            Destroy(_player.PlayerContext != null ? _player.PlayerContext : _player.gameObject);
            _player = null;
        }
    }

    private void CancelLevelTask()
    {
        if (_levelCts != null)
        {
            _levelCts.Cancel();
            _levelCts.Dispose();
            _levelCts = null;
        }
    }

    public void OnDestroy()
    {
        _globalEventManager.OnClouseStartLevelMenu -= StartLevel;
        _globalEventManager.OnExitLevel -= HandleExitLevel;
    }
}
