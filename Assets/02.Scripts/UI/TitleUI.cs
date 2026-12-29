using Cysharp.Threading.Tasks;
using System.Net;
using UnityEngine;
using UnityEngine.UI;

public class TitleUI : ViewBase
{
    [SerializeField] private PanelSwitcher PanelSwitcher;
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private Button Button_Login;
    [SerializeField] private Button Button_Setting;
    [SerializeField] private Button Button_Quit;

    private UserAPI _userAPI;

    private void Awake()
    {
        Button_Login.onClick.AddListener(() => OnClickLogin().Forget());
        Button_Setting.onClick.AddListener(() => OnClickSetting().Forget());
        Button_Quit.onClick.AddListener(OnClickQuit);

        _userAPI = ServiceManager.Inst.GetUserAPI();
    }

    private async UniTask OnClickLogin()
    {
        string token = PlayerPrefs.GetString("JWT_TOKEN", "");

        if (PlayerPrefs.GetInt("AutoLogin", 0) == 1 && string.IsNullOrEmpty(token) == false)
        {
            UserData userData = ServiceManager.Inst.GetUserData();

            bool success = await _userAPI.AutoLogin(userData);

            if (success == true)
            {
                MainUI main = UIManager.Inst.OpenMainUI();
                main.gameObject.SetActive(false);

                await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);

                UIManager.Inst.CloseTitleUI();
                return;
            }
            else
            {
                PlayerPrefs.DeleteKey("JWT_TOKEN");
                PlayerPrefs.Save();
            }
        }

        LoginUI login = UIManager.Inst.OpenLoginUI();
        login.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(login.GetPanelSlide(), Vector2.right, Vector2.right);

        UIManager.Inst.CloseTitleUI();
    }

    private async UniTask OnClickSetting()
    {
        SettingUI setting = UIManager.Inst.OpenSettingUI(true);
        setting.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(setting.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseTitleUI();
    }

    private void OnClickQuit()
    {
        Application.Quit();
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}

