using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginUI : ViewBase
{
    [SerializeField] private PanelSwitcher PanelSwitcher;
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private Button Button_Login;
    [SerializeField] private Button Button_Regist;
    [SerializeField] private Toggle Toggle_AutoLogin;
    [SerializeField] private TMP_InputField Input_UserID;
    [SerializeField] private TMP_InputField Input_Password;

    private UserAPI _userAPI = new UserAPI();

    private void Awake()
    {
        Button_Login.onClick.AddListener(() => OnClickLogin().Forget());
        Button_Regist.onClick.AddListener(() => OnClickRegist().Forget());

        Toggle_AutoLogin.onValueChanged.AddListener(OnAutoLogin);
    }

    private async UniTask OnClickLogin()
    {
        MainUI main = UIManager.Inst.OpenMainUI();
        main.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);

        UIManager.Inst.CloseLoginUI();
    }

    private async UniTask OnClickRegist()
    {
        UserData userData = new UserData
        {
            userID = Input_UserID.text,
            password = Input_Password.text,
            nickname = Input_UserID.text
        };

        long statusCode = await _userAPI.Register(userData);

        if (statusCode == 409)
        {
            UIManager.Inst.OpenInfoUI("이미 사용 중인\n아이디입니다.");
        }
        else if (statusCode >= 200 && statusCode < 300)
        {
            UIManager.Inst.OpenInfoUI("회원가입이\n완료되었습니다.\n\n로그인을\n해주세요.");
        }
        else
        {
            UIManager.Inst.OpenInfoUI("서버 오류가\n발생했습니다.");
        }
    }

    private void OnAutoLogin(bool isOn)
    {

    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
