using UnityEngine;
using Zenject;

[CreateAssetMenu(
    fileName = "ProjectInstaller",
    menuName = "Installers/ProjectInstaller"
)]

public class ProjectInstaller : ScriptableObjectInstaller
{
    [SerializeField] private SoundLibrary _soundLibrary;
    [SerializeField] private SceneMusicConfig _sceneMusicConfig;
    [SerializeField] private AudioChannelRegistry _audioChannelRegistry;

    public override void InstallBindings()
    {
        Container
            .Bind<Wallet>()
            .AsSingle();

        Container
            .Bind<Game>()
            .AsCached();

        Container
            .BindInterfacesTo<Game>()
            .AsCached();

        Container
            .Bind<JsonSaveSystem<PlayerProfile>>()
            .AsSingle();

        Container
            .Bind<GameSaveSystem>()
            .AsCached();

        Container
            .BindInterfacesTo<GameSaveSystem>()
            .AsCached();

        Container
            .Bind<EnemyCounter>()
            .AsCached();

        Container
            .BindInterfacesTo<EnemyCounter>()
            .AsCached();

        Container
            .Bind<GameLauncer>()
            .AsSingle();

        Container
            .Bind<ApplicationFinisher>()
            .AsSingle();

        Container
            .Bind<UnitProfileManager>()
            .AsSingle()
            .NonLazy();

        Container
            .Bind<LevelProfileManager>()
            .AsSingle()
            .NonLazy();

        Container
            .BindInterfacesTo<UnitLevelManager>()
            .AsCached();

        Container
            .Bind<UnitLevelManager>()
            .AsCached();

        Container
            .Bind<SpawnUnitForUIFactory>()
            .AsSingle();

        Container
            .Bind<SoundsEventManager>()
            .AsSingle();

        Container
            .Bind<SoundLibrary>()
            .FromInstance(_soundLibrary)
            .AsSingle();

        Container
            .BindInterfacesAndSelfTo<SoundManager>()
            .AsSingle()
            .NonLazy();

        Container
            .BindInterfacesAndSelfTo<AudioChannelRegistry>()
            .FromInstance(_audioChannelRegistry)
            .AsSingle();

        Container
            .Bind<DropAudio>()
            .AsSingle();

        Container
            .BindInterfacesAndSelfTo<AudioVolumeFader>()
            .AsSingle();

        Container
            .BindInstance(_sceneMusicConfig)
            .AsSingle();

        Container
            .Bind<AudioSource>()
            .FromNewComponentOnNewGameObject()
            .WithGameObjectName("MusicAudioSource")
            .AsSingle();

        Container
            .BindInterfacesAndSelfTo<SceneSoundPlayer>()
            .AsSingle()
            .NonLazy();

        BindGlobalEventManager();
    }

    public void BindGlobalEventManager()
    {
        Container
            .Bind<GlobalEventManager>()
            .AsSingle();
    }
}