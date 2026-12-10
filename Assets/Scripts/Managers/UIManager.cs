using System;
using UnityEngine;

public enum ScreenType
{
    GameWin,
    GameOver,
    Upgrade,
    Guide
}
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private GameObject[] UIScreens;
    private void Start()
    {
        ShowScreen(ScreenType.Guide);
    }
    public void ShowScreen(ScreenType type)
    {
        HideAll();
        UIScreens[(int)type].SetActive(true);
    }
    public void HideScreen(ScreenType type)
    {
         UIScreens[(int)type].SetActive(false);
    }

    public void HideAll()
    {
        foreach (ScreenType en in Enum.GetValues(typeof(ScreenType)))
        {
            HideScreen(en);
        }
    }
}
