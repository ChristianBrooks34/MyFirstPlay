using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class StartWaveMenu : MonoBehaviour
{
    private LevelEventManager _levelEventManager;
    private int _timeCooldownInSeconds;
    private bool _isTimeOut;

    public event Action<Wave> OnOpen;

    [Inject]
    public void Construct(LevelEventManager levelEventManager,  [Inject(Id = "startMenuCooldown")] int timeCooldownInSeconds)
    {
        _levelEventManager = levelEventManager;
        _timeCooldownInSeconds = timeCooldownInSeconds;
        
        _levelEventManager.OnStartWave += Open;
    }

    private void Open(Wave wave)
    {
        _isTimeOut = false;

        gameObject.SetActive(true);

        OnOpen?.Invoke(wave);

        ClousCooldown().Forget();

        ClouseAsync().Forget();
    }

    private async UniTaskVoid ClouseAsync()
    {
        await UniTask.WaitUntil(() => _isTimeOut, cancellationToken: this.GetCancellationTokenOnDestroy());

        gameObject.SetActive(false);
    }

    private async UniTask ClousCooldown()
    {
        await UniTask.Delay(_timeCooldownInSeconds * 1000, cancellationToken: this.GetCancellationTokenOnDestroy());

        _isTimeOut = true;
    }
}
