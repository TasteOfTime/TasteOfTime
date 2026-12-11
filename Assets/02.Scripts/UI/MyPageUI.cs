using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyPageUI : UIBase
{
    [SerializeField] private Button Button_Home;
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private PanelSwitcher PanelSwitcher;

    [Header("User")]
    [SerializeField] private Button Button_Profile;
    [SerializeField] private Button Button_Location;
    [SerializeField] private Button Button_Edit;
    [SerializeField] private Button Button_Logout;
    [SerializeField] private TextMeshProUGUI Text_Nickname;

    [Header("Attendance")]
    [SerializeField] private TextMeshProUGUI Text_Attendance;
    [SerializeField] private TMP_Dropdown Dropdown_Date;

    [Header("Type")]
    [SerializeField] private TextMeshProUGUI Text_Study;
    [SerializeField] private Image Image_Study;
    [SerializeField] private TextMeshProUGUI Text_Read;
    [SerializeField] private Image Image_Read;
    [SerializeField] private TextMeshProUGUI Text_Work;
    [SerializeField] private Image Image_Work;
    [SerializeField] private TextMeshProUGUI Text_Break;
    [SerializeField] private Image Image_Break;

    private UserAPI _userAPI;
    private UserData _userData;

    private void Awake()
    {
        Button_Home.onClick.AddListener(() => OnClickHome().Forget());
        Button_Profile.onClick.AddListener(OnClickProfile);
        Button_Location.onClick.AddListener(OnClickLocation);
        Button_Edit.onClick.AddListener(OnClickEdit);
        Button_Logout.onClick.AddListener(OnClickLogout);

        _userAPI = ServiceManager.Inst.GetUserAPI();
        _userData = ServiceManager.Inst.GetUserData();
    }

    private void OnEnable()
    {
        Text_Nickname.text = _userData.nickname;
    }

    private async UniTask OnClickHome()
    {
        MainUI main = UIManager.Inst.OpenMainUI();
        main.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseMyPageUI();
    }

    private void OnClickProfile()
    {

    }

    private void OnClickLocation()
    {

    }

    private void OnClickEdit()
    {
        UIManager.Inst.OpenNicknameUI();
        UIManager.Inst.CloseMyPageUI();
    }

    private void OnClickLogout()
    {
        TitleUI title = UIManager.Inst.OpenTitleUI();
        title.gameObject.SetActive(false);

        PanelSwitcher.SwitchTo(title.GetPanelSlide(), Vector2.right, Vector2.right).Forget();
        UIManager.Inst.CloseMyPageUI();
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
