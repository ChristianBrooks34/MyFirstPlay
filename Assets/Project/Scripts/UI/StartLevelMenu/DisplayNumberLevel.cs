using System;
using UnityEngine.UI;
using UnityEngine;

public class DisplayNumberLevel
{
    private readonly Text _numberLevel;
    private readonly string _textFormat;
    private readonly StartLevelMenu _startLevelMenu;
    private readonly Game _game;

    public DisplayNumberLevel(Text numberLevel, string textFormat, StartLevelMenu startLevelMenu, Game game)
    {
        _numberLevel = numberLevel;
        _textFormat = textFormat;
        _startLevelMenu = startLevelMenu;
        _game = game;

        Display();
    }

    public void Display()
    {
        _numberLevel.text = string.Format(_textFormat, _game.GameData.CurrentLevel.NumberLevel);
    }
} 
