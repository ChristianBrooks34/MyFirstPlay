using System;
using System.Runtime.Serialization;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class StartLevelMenu : MonoBehaviour
{
    private GlobalEventManager _globalEventManager;

    private int _timeCooldownInSeconds;
    private bool _isTimeOut;
    public event Action OnOpen; 
    public event Action OnClouse; 

    [Inject]
    public void Construct(GlobalEventManager globalEventManager, [Inject(Id = "startMenuCooldown")] int timeCooldownInSeconds)
    {
        _globalEventManager = globalEventManager;
        _timeCooldownInSeconds = timeCooldownInSeconds;

        Open();
    }

    private void Open()
    {
        _isTimeOut = false;

        gameObject.SetActive(true);

        OnOpen?.Invoke();

        ClousCooldown().Forget();

        ClouseAsync().Forget();
    }

    private async UniTaskVoid ClouseAsync()
    {
        await UniTask.WaitUntil(() => _isTimeOut, cancellationToken: this.GetCancellationTokenOnDestroy());

        gameObject.SetActive(false);

        OnClouse?.Invoke();

        _globalEventManager.TriggerClouseStartLevelMenu();
    }

    private async UniTask ClousCooldown()
    {
        await UniTask.Delay(_timeCooldownInSeconds * 1000, cancellationToken: this.GetCancellationTokenOnDestroy());

        _isTimeOut = true;
    }
}
