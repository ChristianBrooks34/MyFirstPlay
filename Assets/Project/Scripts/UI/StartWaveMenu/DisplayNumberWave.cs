using System;
using UnityEngine.UI;

public class DisplayNumberWave : IDisposable
{
    private readonly Text _numberWave;
    private readonly string _textFormat;
    private readonly StartWaveMenu _startWaveMenu;

    public DisplayNumberWave(Text numberWave, string textFormat, StartWaveMenu startWaveMenu)
    {
        _numberWave = numberWave;
        _textFormat = textFormat;
        _startWaveMenu = startWaveMenu;

        _startWaveMenu.OnOpen += Display;
    }

    public void Dispose()
    {
        _startWaveMenu.OnOpen -= Display;
    }

    public void Display(Wave wave)
    {
        _numberWave.text = string.Format(_textFormat, wave.NumberWave);
    }
}
