using System;
using UnityEngine;

public class MenuTabHandler
{
    public MenuTabPlaceHolder placeHolderObject;
    public void Show(TabPrefab tab)
    {
        placeHolderObject.ReplaceWindow(tab.tabName, GameObject.Instantiate(tab.TabObject)); 
    }
    public void Show(TabPrefab tab, Func<GameObject, GameObject> CustomInstantiate)
    {
        placeHolderObject.ReplaceWindow(tab.tabName, CustomInstantiate(tab.TabObject));
    }
    public MenuTabHandler(MenuTabPlaceHolder placeHolderObj)
    {
        this.placeHolderObject = placeHolderObj;
    }

}

