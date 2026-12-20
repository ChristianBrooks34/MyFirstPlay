using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackAudio : IDisposable
{
    private readonly AudioChannelRegistry _audioChannelRegistry;

    private protected List<BaseAttack> _baseAttacks;
    private protected SoundManager _soundManager;

    private AudioSource _audioSource;

    public AttackAudio(List<BaseAttack> baseAttacks, SoundManager soundManager, AudioChannelRegistry audioChannelRegistry)
    {
        _baseAttacks = baseAttacks;
        _soundManager = soundManager;
        _audioChannelRegistry = audioChannelRegistry;

        _audioSource = new GameObject("AttackSound").AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.outputAudioMixerGroup = _audioChannelRegistry.GetMixerGroup(AudioChannel.SFX);

        foreach (var baseAttack in _baseAttacks)
        {
            baseAttack.OnAttackStarted += PlayAttackStartSound;
            baseAttack.OnAttack += PlayAttackSound;
        }
    }

    private void PlayAttackStartSound(BaseAttack baseAttack)
    { 
        if (baseAttack.AttackData.AttackSoundProfile == null) return;

        var baseSoundType = baseAttack.AttackData.AttackSoundProfile.GetRandomChargeClip();

        if (baseSoundType == null) return;

        _soundManager.Play(baseSoundType.Clip, _audioSource, baseSoundType.Value);
    }

    private void PlayAttackSound(BaseAttack baseAttack)
    {
        if (baseAttack.AttackData.AttackSoundProfile == null) return;

        var baseSoundType = baseAttack.AttackData.AttackSoundProfile.GetRandomReleaseClip();

        if (baseSoundType == null) return;

        _soundManager.Play(baseSoundType.Clip, _audioSource, baseSoundType.Value);
    }

    public void Dispose()
    {
        foreach (var baseAttack in _baseAttacks)
        {
            baseAttack.OnAttackStarted -= PlayAttackStartSound;
            baseAttack.OnAttack -= PlayAttackSound;
        }
    }
}
