using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class LevelUIInstaller : MonoInstaller
{
    [SerializeField] private Button _exitInMenuButton;
    [SerializeField] private PlayerLevelBar _levelProgressBar;
    [SerializeField] private Image _imageDisplayValueLevelProgressBar;
    [SerializeField] private Text _displayText;
    [SerializeField] private string _formatDisplayPlayerLevelBar;

    [Header("ResultLevelMenu")]
    [SerializeField] private Text _resultLevelText;
    [SerializeField] private string _winLevelText;
    [SerializeField] private string _lussLevelText;
    [SerializeField] private GameObject _playerLevelMenu;
    [SerializeField] private Button _restartLevelButton;
    [SerializeField] private Button _exitLevelMenuButton;
    [SerializeField] private Button _nextLevelButton;

    [Header("StartLevelMenu")]
    [SerializeField] private Text _numberLevel;
    [SerializeField] private string _textFormatNumberLevel;
    [SerializeField] private StartLevelMenu _startLevelMenu;
    [SerializeField] private int _timeClouseCooldownInSeconds;

    [Header("StartWaveMenu")]
    [SerializeField] private Text _numberWave;
    [SerializeField] private string _textFormatNumberWave;
    [SerializeField] private StartWaveMenu _startWaveMenu;

    public override void InstallBindings()
    {
        Container
            .BindInterfacesTo<ExitLevelButton>()
            .AsSingle()
            .WithArguments(_exitInMenuButton)
            .NonLazy();

        BindResultLevelMenu();

        BindLevelProgressBar();

        BindStartLevelMenu();

        BindStartWaveMenu();
    }

    private void BindLevelProgressBar()
    {
        Container
            .BindInterfacesTo<PlayerLevelBar>()
            .FromInstance(_levelProgressBar)
            .AsSingle()
            .NonLazy();

        Container
            .Bind<Text>()
            .FromInstance(_displayText)
            .AsSingle();

        Container
            .Bind<DisplayPlayerLevelBar>()
            .AsCached()
            .WithArguments(_levelProgressBar, _imageDisplayValueLevelProgressBar, _formatDisplayPlayerLevelBar);
    }

    private void BindResultLevelMenu()
    {
        Container
            .BindInterfacesTo<RestartLevelButton>()
            .AsSingle()
            .WithArguments(_restartLevelButton)
            .NonLazy();

        Container
            .BindInterfacesTo<ExitLevelMenuButton>()
            .AsSingle()
            .WithArguments(_exitLevelMenuButton)
            .NonLazy();

        Container
            .BindInterfacesTo<NextLevelButton>()
            .AsSingle()
            .WithArguments(_nextLevelButton)
            .NonLazy();

        Container
            .BindInterfacesAndSelfTo<ResultLevelMenu>()
            .AsSingle()
            .WithArguments(_playerLevelMenu)
            .NonLazy();

        Container
            .Bind<DisplayResultLevelText>()
            .AsSingle()
            .WithArguments(_resultLevelText)
            .NonLazy();

        Container
            .Bind<string>()
            .WithId("winLevelText")
            .FromInstance(_winLevelText)
            .AsCached();

        Container
            .Bind<string>()
            .WithId("lussLevelText")
            .FromInstance(_lussLevelText)
            .AsCached();
    }

    private void BindStartLevelMenu()
    {
        Container
            .Bind<int>()
            .WithId("startMenuCooldown")
            .FromInstance(_timeClouseCooldownInSeconds)
            .AsCached();

        Container
            .BindInterfacesAndSelfTo<StartLevelMenu>()
            .FromInstance(_startLevelMenu)
            .AsSingle();

        Container
            .BindInterfacesAndSelfTo<DisplayNumberLevel>()
            .AsSingle()
            .WithArguments(_numberLevel, _textFormatNumberLevel)
            .NonLazy();
    }

    private void BindStartWaveMenu()
    {
        Container
            .BindInterfacesAndSelfTo<StartWaveMenu>()
            .FromInstance(_startWaveMenu)
            .AsSingle();

        Container
            .BindInterfacesAndSelfTo<DisplayNumberWave>()
            .AsSingle()
            .WithArguments(_numberWave, _textFormatNumberWave)
            .NonLazy();

    }
}

