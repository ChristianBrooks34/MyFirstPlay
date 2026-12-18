using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Scrollbar))]
public class VolumeScrollbarController : MonoBehaviour
{
    [SerializeField] private AudioChannel _channel;

    private AudioChannelRegistry _audioChannelRegistry;
    private AudioMixerGroup _mixerGroup;

    [Inject]
    public void Construct(AudioChannelRegistry audioChannelRegistry)
    {
        _audioChannelRegistry = audioChannelRegistry;

        _mixerGroup = _audioChannelRegistry.GetMixerGroup(_channel);

        var scrollbar = GetComponent<Scrollbar>();
        
        if (_mixerGroup.audioMixer.GetFloat(_mixerGroup.ToString(), out float dB))
        {
            float linearValue = dB <= -80f ? 0f : Mathf.Pow(10f, dB / 20f);
            scrollbar.SetValueWithoutNotify(Mathf.Clamp01(linearValue));
        }
    }

    public void SetFloat(float value)
    {
        if (_mixerGroup == null)
        {
            Debug.LogError("_mixerGroup == null");
            return;
        }

        float clampedValue = Mathf.Clamp(value, 0.0001f, 1f);
        float dB = Mathf.Log10(clampedValue) * 20f;
        
        _mixerGroup.audioMixer.SetFloat(_mixerGroup.ToString(), dB);
    }
}

