using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class HealthDrop : Drop
{
    private Player _player;
    private VisualEffectManager _visualEffectManager;
    private WaveVerticalEffect _waveEffect;
    private PulsateScaleEffect _pulseEffect;
    private CancellationTokenSource _cts;

    [Inject]
    public void Construct(Player player, VisualEffectManager visualEffectManager, WaveVerticalEffect waveEffect,
        PulsateScaleEffect pulseEffect)
    {
        _player = player;
        _visualEffectManager = visualEffectManager;
        _waveEffect = waveEffect;
        _pulseEffect = pulseEffect;

        StartAnimation();
    }

    public override bool CanBePicked()
    {
        return !IsCollected;
    }

    public override void OnPicked()
    {
        if (!CanBePicked()) return;

        base.OnPicked();

        _player.Health.Add(Count);
        Delete();
    }

    private void StartAnimation()
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());

        _visualEffectManager.PlayEffectAsync(_waveEffect, gameObject, _cts.Token).Forget();
        _visualEffectManager.PlayEffectAsync(_pulseEffect, gameObject, _cts.Token).Forget();
    }

    private void OnDestroy()
    {
        CleanUp();
    }

    private void Delete()
    {
        if (IsCollected) return;
        IsCollected = true;

        CleanUp();
        Destroy(gameObject);
    }

    private void CleanUp()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}
