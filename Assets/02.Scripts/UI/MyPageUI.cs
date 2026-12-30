using Cysharp.Threading.Tasks;
using TMPro;
using UnityEditor.AddressableAssets.GUI;
using UnityEngine;
using UnityEngine.Networking;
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
        Button_Location.onClick.AddListener(() => OnClickLocation().Forget());
        Button_Edit.onClick.AddListener(OnClickEdit);
        Button_Logout.onClick.AddListener(OnClickLogout);

        _userAPI = ServiceManager.Inst.GetUserAPI();
        _userData = ServiceManager.Inst.GetUserData();
    }

    private void OnEnable()
    {
        Text_Nickname.text = _userData.nickname;
        SetProfileImage().Forget();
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
        UIManager.Inst.OpenProfileUI();
        UIManager.Inst.CloseMyPageUI();
    }

    private async UniTask OnClickLocation()
    {
        string token = await _userAPI.CreateLocationSession();

        if (string.IsNullOrEmpty(token))
        {
            UIManager.Inst.OpenInfoUI("위치 요청에 실패했습니다.");
            return;
        }

        string url = $"http://localhost:8080/location.html?token={UnityWebRequest.EscapeURL(token)}";
        Application.OpenURL(url);

        LocationData location = await _userAPI.WaitForLocation(token);

        if (location == null)
        {
            UIManager.Inst.OpenInfoUI("위치 정보를 가져오지 못했습니다.");
            return;
        }

        _userData.latitude = location.latitude;
        _userData.longitude = location.longitude;

        long statusCode = await _userAPI.UpdateLocation(_userData);

        if (statusCode >= 200 && statusCode < 300)
        {
            UIManager.Inst.OpenInfoUI("위치 수정이 완료되었습니다.");
        }
        else
        {
            UIManager.Inst.OpenInfoUI("위치 수정에 실패했습니다.");
        }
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

        PlayerPrefs.DeleteKey("JWT_TOKEN");
        PlayerPrefs.SetInt("AutoLogin", 0);
        PlayerPrefs.Save();

        UIManager.Inst.CloseMyPageUI();
    }

    private async UniTask SetProfileImage()
    {
        string profile =  await _userAPI.GetProfile(_userData);

        if (profile == null)
        {
            Button_Profile.image.sprite = await ResourceManager.Inst.LoadSprite("Sprite/Button[Profile]");
            return;
        }

        string country = GameDataManager.Inst.GetData<FoodData>(profile).Country;
        Button_Profile.image.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{country}[{profile}]");
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
