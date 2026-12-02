using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UI;


public class ButtonExitSetingsMenu : SoundButton
{
    private readonly SetingsMenu _setingsMenu;

    public ButtonExitSetingsMenu(Button exitGameButton, SoundsEventManager soundsEventManager, SetingsMenu setingsMenu)
        : base(exitGameButton, soundsEventManager)
    {
        _setingsMenu = setingsMenu;
    }

    protected override void OnButtonClicked()
    {
        base.OnButtonClicked();
        _setingsMenu.Close();
    }
}

public class ButtonOpenSetingsMenu : SoundButton
{
    private readonly SetingsMenu _setingsMenu;

    public ButtonOpenSetingsMenu(Button exitGameButton, SoundsEventManager soundsEventManager, SetingsMenu setingsMenu)
        : base(exitGameButton, soundsEventManager)
    {
        _setingsMenu = setingsMenu;
    }

    protected override void OnButtonClicked()
    {
        base.OnButtonClicked();
        _setingsMenu.Open();
    }
}

