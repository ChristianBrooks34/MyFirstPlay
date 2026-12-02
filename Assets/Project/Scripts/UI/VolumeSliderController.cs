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
    }

    public void SetFloat(float value)
    {
        if (_mixerGroup == null)
        {
            Debug.LogError("_mixerGroup == null");
            return;
        }

        float dB;
        if (value <= 0.0001f)
        {
            dB = -80f;
        }
        else
        {
            dB = Mathf.Lerp(-80f, 20f, value);
        }
        
        _mixerGroup.audioMixer.SetFloat(_mixerGroup.ToString(), dB);
    }
}

