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
    private UserData _userData;

    private void Awake()
    {
        Button_Login.onClick.AddListener(() => OnClickLogin().Forget());
        Button_Regist.onClick.AddListener(() => OnClickRegist().Forget());

        Toggle_AutoLogin.onValueChanged.AddListener(OnAutoLogin);

        _userData = new UserData
        {
            userID = "",
            password = "",
            nickname = ""
        };
    }

    private async UniTask OnClickLogin()
    {
        _userData.userID = Input_UserID.text;
        _userData.password = Input_Password.text;

        long statusCode = await _userAPI.Login(_userData);

        if (statusCode == 409)
        {
            UIManager.Inst.OpenInfoUI("로그인 정보가\n일치하지 않습니다.");
        }
        else if (statusCode >= 200 && statusCode < 300)
        {
            MainUI main = UIManager.Inst.OpenMainUI();
            main.gameObject.SetActive(false);

            await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);

            UIManager.Inst.CloseLoginUI();
        }
        else
        {
            UIManager.Inst.OpenInfoUI("서버 오류가\n발생했습니다.");
        }
    }

    private async UniTask OnClickRegist()
    {
        _userData.userID = Input_UserID.text;
        _userData.nickname = Input_UserID.text;
        _userData.password = Input_Password.text;

        long statusCode = await _userAPI.Register(_userData);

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
