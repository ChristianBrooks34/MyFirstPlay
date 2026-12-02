using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;


public class SetingsMenu
{
    private readonly GameObject _setinsMenuGO;

    public SetingsMenu(GameObject setinsMenuGO)
    {
        _setinsMenuGO = setinsMenuGO;
    }

    public void Open()
    {
        _setinsMenuGO.SetActive(true);
    }

    public void Close()
    {
        _setinsMenuGO.SetActive(false);
    }
}

