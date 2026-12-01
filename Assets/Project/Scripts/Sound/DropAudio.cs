
using System;
using UnityEngine;
using UnityEngine.Audio;

public class DropAudio
{
    private readonly SoundManager _soundManager;
    private readonly AudioChannelRegistry _audioChannelRegistry;

    private AudioSource _audioSource;

    public DropAudio(SoundManager soundManager, AudioChannelRegistry audioChannelRegistry)
    {
        _soundManager = soundManager;
        _audioChannelRegistry = audioChannelRegistry;

        CreateAudioSource();
    }

    public void PlayPickableAudio(DropProfile profile)
    {
        if (_audioSource == null) CreateAudioSource();
        _soundManager.Play(profile.BaseData.PickubSound.Clip, _audioSource, profile.BaseData.PickubSound.Value);
    }

    private void CreateAudioSource()
    {
        _audioSource = new GameObject("DropAudioSourse").AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.outputAudioMixerGroup = _audioChannelRegistry.GetMixerGroup(AudioChannel.SFX);
    }
}

