public enum UIRoot
{
    None,
    Main,
    Popup,
    Full
}

public enum UIType
{
    None,
    TitleUI,
    SettingUI,
    LoginUI,
    MainUI,
    TimerUI,
    InfoUI,
    MyPageUI,
    NicknameUI,
    DictionaryUI,
    ProfileUI,
    FriendUI
}

public static class UIExtension
{
    public static string GetUIPath(this UIManager uiManager, UIRoot root, UIType type)
    {
        return $"Prefabs/UI/{root}/{type}";
    }

    public static TitleUI OpenTitleUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.TitleUI);

        if (uiBase is TitleUI title)
        {
            return title;
        }

        return null;
    }

    public static void CloseTitleUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.TitleUI);
    }

    public static SettingUI OpenSettingUI(this UIManager uiManager, bool isTitle = false)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.SettingUI);
        
        if (uiBase is SettingUI settingUI)
        {
            settingUI.SetIsTitle(isTitle);
            return settingUI;
        }

        return null;
    }

    public static void CloseSettingUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.SettingUI);
    }

    public static LoginUI OpenLoginUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.LoginUI);

        if (uiBase is LoginUI loginUI)
        {
            return loginUI;
        }

        return null;
    }

    public static void CloseLoginUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.LoginUI);
    }

    public static MainUI OpenMainUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.MainUI);

        if (uiBase is MainUI mainUI)
        {
            return mainUI;
        }

        return null;
    }

    public static void CloseMainUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.MainUI);
    }

    public static TimerUI OpenTimerUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.TimerUI);

        if (uiBase is TimerUI timerUI)
        {
            return timerUI;
        }

        return null;
    }

    public static void CloseTimerUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.TimerUI);
    }

    public static InfoUI OpenInfoUI(this UIManager uiManager, string text)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Popup, UIType.InfoUI);

        if (uiBase is InfoUI infoUI)
        {
            infoUI.SetInfoText(text);
            return infoUI;
        }

        return null;
    }

    public static void CloseInfoUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Popup, UIType.InfoUI);
    }

    public static MyPageUI OpenMyPageUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.MyPageUI);

        if (uiBase is MyPageUI myPageUI)
        {
            return myPageUI;
        }

        return null;
    }

    public static void CloseMyPageUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.MyPageUI);
    }

    public static void OpenNicknameUI(this UIManager uiManager)
    {
        uiManager.OpenUI(UIRoot.Popup, UIType.NicknameUI);
    }

    public static void CloseNicknameUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Popup, UIType.NicknameUI);
    }

    public static void OpenProfileUI(this UIManager uiManager)
    {
        uiManager.OpenUI(UIRoot.Popup, UIType.ProfileUI);
    }

    public static void CloseProfileUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Popup, UIType.ProfileUI);
    }

    public static DictionaryUI OpenDictionaryUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Full, UIType.DictionaryUI);

        if (uiBase is DictionaryUI dictionaryUI)
        {
            return dictionaryUI;
        }

        return null;
    }

    public static void CloseDictionaryUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Full, UIType.DictionaryUI);
    }

    public static FriendUI OpenFriendUI(this UIManager uiManager)
    {
        UIBase uiBase = uiManager.OpenUI(UIRoot.Main, UIType.FriendUI);

        if (uiBase is FriendUI friendUI)
        {
            return friendUI;
        }

        return null;
    }

    public static void CloseFriendUI(this UIManager uiManager)
    {
        uiManager.CloseUI(UIRoot.Main, UIType.FriendUI);
    }
}
