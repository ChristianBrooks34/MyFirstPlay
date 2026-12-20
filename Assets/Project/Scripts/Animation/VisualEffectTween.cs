using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public abstract class VisualEffectTween : ScriptableObject
{
    public abstract UniTask PlayAsync(CancellationToken token, GameObject target = null, AnimationCurvesConfig config = null);
}
