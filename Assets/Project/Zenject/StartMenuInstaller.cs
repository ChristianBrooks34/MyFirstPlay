using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class StartMenuInstaller : MonoInstaller
{
    [SerializeField] private Button _startGameButton;
    [SerializeField] private Button _exitGameButton;
    [SerializeField] private Button _buttonExitSetingsMenu;
    [SerializeField] private Button _buttonOpenSetingsMenu;

    [Header("Settings")]
    [SerializeField] private GameObject _settingsMenu;

    public override void InstallBindings()
    {
        Container
            .BindInterfacesTo<StartGameButton>()
            .AsSingle()
            .WithArguments(_startGameButton)
            .NonLazy();

        Container
            .BindInterfacesTo<ExitGameButton>()
            .AsSingle()
            .WithArguments(_exitGameButton)
            .NonLazy();

        Container
            .BindInterfacesTo<ButtonExitSetingsMenu>()
            .AsSingle()
            .WithArguments(_buttonExitSetingsMenu)
            .NonLazy();

        Container
            .BindInterfacesTo<ButtonOpenSetingsMenu>()
            .AsSingle()
            .WithArguments(_buttonOpenSetingsMenu)
            .NonLazy();

        Container
            .Bind<SetingsMenu>()
            .AsSingle()
            .WithArguments(_settingsMenu);
    }
}
