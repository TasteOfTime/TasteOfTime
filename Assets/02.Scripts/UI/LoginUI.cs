using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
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

    private UserAPI _userAPI;

    private UserData _userData;

    private void Awake()
    {
        Button_Login.onClick.AddListener(() => OnClickLogin().Forget());
        Button_Regist.onClick.AddListener(() => OnClickRegist().Forget());

        Toggle_AutoLogin.onValueChanged.AddListener(OnAutoLogin);

        InitAPI();
    }

    private void OnEnable()
    {
        Toggle_AutoLogin.isOn = false;

        Input_UserID.text = "";
        Input_Password.text = "";
    }

    private void InitAPI()
    {
        _userAPI = ServiceManager.Inst.GetUserAPI();
        _userData = ServiceManager.Inst.GetUserData();
    }

    private async UniTask OnClickLogin()
    {
        if (Toggle_AutoLogin.isOn == true)
        {
            PlayerPrefs.SetInt("AutoLogin", 1);
        }
        else
        {
            PlayerPrefs.SetInt("AutoLogin", 0);
        }

        PlayerPrefs.Save();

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

        string token = await _userAPI.CreateLocationSession();

        if (string.IsNullOrEmpty(token))
        {
            return;
        }

        string url = $"http://localhost:8080/location.html?token={UnityWebRequest.EscapeURL(token)}";
        Application.OpenURL(url);

        LocationData location = await _userAPI.WaitForLocation(token);

        if (location == null)
        {
            return;
        }

        _userData.latitude = location.latitude;
        _userData.longitude = location.longitude;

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
