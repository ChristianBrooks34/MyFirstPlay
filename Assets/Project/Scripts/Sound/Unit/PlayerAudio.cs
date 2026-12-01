public class PlayerAudio : UnitAudio
{
    public PlayerAudio(UnitAudioConfig unitAudioConfig, AnimationEventReceiver animationEventReceiver, UnitEventManager unitEffectManager,
        SoundManager soundManager, AudioChannelRegistry audioChannelRegistry)
        : base(unitAudioConfig, animationEventReceiver, unitEffectManager, soundManager, audioChannelRegistry)
    {

    }
}
