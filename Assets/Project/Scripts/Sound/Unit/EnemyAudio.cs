public class EnemyAudio : UnitAudio
{
    public EnemyAudio(UnitAudioConfig unitAudioConfig, AnimationEventReceiver animationEventReceiver, UnitEventManager unitEffectManager,
        SoundManager soundManager, AudioChannelRegistry audioChannelRegistry)
        : base(unitAudioConfig, animationEventReceiver, unitEffectManager, soundManager, audioChannelRegistry)
    {

    }
}
