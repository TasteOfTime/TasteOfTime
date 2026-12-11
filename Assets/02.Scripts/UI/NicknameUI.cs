using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NicknameUI : UIBase
{
    [SerializeField] private TMP_InputField Input_Nickname;
    [SerializeField] private TextMeshProUGUI Text_Current;
    [SerializeField] private Button Button_Close;
    [SerializeField] private Button Button_Confirm;

    private UserAPI _userAPI;
    private UserData _userData;

    private void Awake()
    {
        Button_Close.onClick.AddListener(OnClickClose);
        Button_Confirm.onClick.AddListener(() => OnClickConfirm().Forget());

        _userAPI = ServiceManager.Inst.GetUserAPI();
        _userData = ServiceManager.Inst.GetUserData();
    }

    private void OnEnable()
    {
        Text_Current.text = _userData.nickname;
        Input_Nickname.text = "";
    }

    private void OnClickClose()
    {
        UIManager.Inst.OpenMyPageUI();
        UIManager.Inst.CloseNicknameUI();
    }

    private async UniTask OnClickConfirm()
    {
        string newNickname = Input_Nickname.text;

        long status = await _userAPI.UpdateUser(_userData, newNickname);

        if (status >= 200 && status < 300)
        {
            _userData.nickname = newNickname;
            UIManager.Inst.OpenMyPageUI();
            UIManager.Inst.CloseNicknameUI();
        }
        else
        {
            UIManager.Inst.OpenInfoUI("닉네임 수정에\n실패했습니다.");
        }
    }
}
