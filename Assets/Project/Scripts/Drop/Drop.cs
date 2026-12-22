using System;
using UnityEngine;
using Zenject;

public abstract class Drop : MonoBehaviour, IPickable 
{
    public DropProfile DropProfile { get; set; }
    public bool IsCollected { get; set; }
    public int Count { get; set; }

    private DropAudio _dropAudio;

    [Inject]
    public void ConstructBase(DropAudio dropAudio)
    {
        _dropAudio = dropAudio;
    }

    public abstract bool CanBePicked();

    public virtual void OnPicked()
    {
        _dropAudio.PlayPickableAudio(DropProfile);
    }
}
