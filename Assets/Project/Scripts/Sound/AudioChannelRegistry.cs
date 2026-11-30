using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

public enum AudioChannel
{
    SFX,
    Music,
    UI,
    Master
}

[CreateAssetMenu(menuName = "Sound/AudioChannelRegistry")]
public class AudioChannelRegistry : ScriptableObject
{
    [SerializeField] private List<ChannelGroupPair> _groupsByChannel;

    private Dictionary<AudioChannel, AudioMixerGroup> _groupsMaps = new Dictionary<AudioChannel, AudioMixerGroup>();

    private bool _isInitialized = false;

    private void Initialize()
    {
        Debug.LogError($"Init AudioChannelRegistry; _isInitialized = {_isInitialized}");
        if (_isInitialized) return;

        foreach (var group in _groupsByChannel)
        {
            _groupsMaps[group.AudioChannel] = group.AudioMixerGroup;
        }

        _isInitialized = true;
    }

    public AudioMixerGroup GetMixerGroup(AudioChannel audioChannel)
    {
        Initialize();

        if (_groupsMaps.TryGetValue(audioChannel, out AudioMixerGroup group))
        {
            return group;
        }
        else
        {
            Debug.LogError($"AudioMixerGroup для канала {audioChannel} не найдена");
            return null;
        }
    }

    [Serializable]
    private class ChannelGroupPair
    {
        public AudioChannel AudioChannel;
        public AudioMixerGroup AudioMixerGroup;
    }
}


