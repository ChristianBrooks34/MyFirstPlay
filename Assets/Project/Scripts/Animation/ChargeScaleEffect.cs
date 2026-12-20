using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(menuName = "Effects/Charge Scale", fileName = "NewChargeScaleEffect")]
public class ChargeScaleEffect : VisualEffectTween
{
    [SerializeField] private float _endScale = 1.5f;
    [SerializeField] private float _defaultDuration = 1.5f;

    public override UniTask PlayAsync(CancellationToken token, GameObject target = null, AnimationCurvesConfig config = null)
    {
        return PlayWithDurationAsync(token, target, config, _defaultDuration);
    }

    public async UniTask PlayWithDurationAsync(CancellationToken token, GameObject target, AnimationCurvesConfig config, float duration)
    {
        if (target == null || duration <= 0f) return;

        Transform targetTransform = target.transform;
        Vector3 startScale = targetTransform.localScale;
        float elapsed = 0f;

        try
        {
            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();

                float normalizedTime = Mathf.Clamp01(elapsed / duration);
                float curveValue = config != null ? config.ChangeScale.Evaluate(normalizedTime) : normalizedTime;
                float currentScale = Mathf.Lerp(startScale.x, _endScale, curveValue);

                targetTransform.localScale = new Vector3(currentScale, currentScale, startScale.z);

                elapsed += Time.deltaTime;
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }
        catch (OperationCanceledException)
        {

        }
    }
}

