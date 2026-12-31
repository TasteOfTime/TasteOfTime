using Cysharp.Threading.Tasks;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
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
    [SerializeField] private TextMeshProUGUI Text_Total;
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
    private TimerAPI _timerAPI;

    private TimerStatisticData _statisticData;
    private string _selectPeriod;

    private void Awake()
    {
        Button_Home.onClick.AddListener(() => OnClickHome().Forget());
        Button_Profile.onClick.AddListener(OnClickProfile);
        Button_Location.onClick.AddListener(() => OnClickLocation().Forget());
        Button_Edit.onClick.AddListener(OnClickEdit);
        Button_Logout.onClick.AddListener(OnClickLogout);

        _userAPI = ServiceManager.Inst.GetUserAPI();
        _userData = ServiceManager.Inst.GetUserData();
        _timerAPI = ServiceManager.Inst.GetTimerAPI();
    }

    private void OnEnable()
    {
        Text_Nickname.text = _userData.nickname;
        SetProfileImage().Forget();

        InitStatic().Forget();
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

    private async UniTask InitStatic()
    {
        SetDropdown();
        await UpdateStatistic();
    }

    private void SetDropdown()
    {
        Dropdown_Date.ClearOptions();

        var options = new List<TMP_Dropdown.OptionData>();

        options.Add(new TMP_Dropdown.OptionData("전체"));

        DateTime current = DateTime.Now;

        for (int i = 0; i < 12; i++)
        {
            DateTime date = current.AddMonths(-i);

            options.Add(new TMP_Dropdown.OptionData($"{date.Year}년 {date.Month}월"));
        }

        Dropdown_Date.AddOptions(options);

        Dropdown_Date.onValueChanged.RemoveListener(OnChangeDate);
        Dropdown_Date.onValueChanged.AddListener(OnChangeDate);

        Dropdown_Date.value = 0;
        Dropdown_Date.RefreshShownValue();

        _selectPeriod = "all";
    }

    private void OnChangeDate(int index)
    {
        if (index == 0)
        {
            _selectPeriod = "all";
        }
        else
        {
            DateTime date = DateTime.Now.AddMonths(-(index - 1));

            _selectPeriod = date.ToString("yyyy-MM");
        }

        UpdateStatistic().Forget();
    }

    private async UniTask UpdateStatistic()
    {
        _statisticData = await _timerAPI.GetStatistics(_userData, _selectPeriod);

        if (_statisticData == null)
        {
            return;
        }

        Text_Study.text = FormatDuration(_statisticData.study);
        Text_Read.text = FormatDuration(_statisticData.read);
        Text_Work.text = FormatDuration(_statisticData.work);
        Text_Break.text = FormatDuration(_statisticData.breakTime);


        long attendance = await _timerAPI.GetAttendanceCount(_userData, _selectPeriod);

        if (attendance >= 0)
        {
            Text_Attendance.text = $"여행 {attendance}일차";
        }

        UpdateStatisticImage();
    }

    private void UpdateStatisticImage()
    {
        long total = _statisticData.study + _statisticData.read + _statisticData.work + _statisticData.breakTime;
        Text_Total.text = FormatDuration(total);

        if (total <= 0)
        {
            Image_Study.fillAmount = 0;
            Image_Read.fillAmount = 0;
            Image_Work.fillAmount = 0;
            Image_Break.fillAmount = 0;
            return;
        }

        Image_Study.fillAmount = (float)_statisticData.study / total;
        Image_Read.fillAmount = (float)_statisticData.read / total;
        Image_Work.fillAmount = (float)_statisticData.work / total;
        Image_Break.fillAmount = (float)_statisticData.breakTime / total;
    }

    private string FormatDuration(long seconds)
    {
        long hours = seconds / 3600;
        long minutes = (seconds % 3600) / 60;

        return $"{hours}시간 {minutes}분";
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
