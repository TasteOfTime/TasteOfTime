using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum TimerState
{
    None,
    Study,
    Read,
    Work,
    Break
}

public class TimerUI : ViewBase
{
    [Header("패널")]
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private PanelSwitcher PanelSwitcher;
    [SerializeField] private Button Button_Home;

    [Header("사운드")]
    [SerializeField] private Button Button_Prev;
    [SerializeField] private Button Button_Next;
    [SerializeField] private Button Button_Play;
    [SerializeField] private Button Button_Pause;

    [Header("오늘")]
    [SerializeField] private Image Image_Wheater;
    [SerializeField] private TextMeshProUGUI Text_Wheater;
    [SerializeField] private TextMeshProUGUI Text_TodayTimer;

    [Header("현재")]
    [SerializeField] private Button Button_Left;
    [SerializeField] private Button Button_Right;
    [SerializeField] private Image Image_State;
    [SerializeField] private TextMeshProUGUI Text_State;
    [SerializeField] private TextMeshProUGUI Text_TimerTitle;
    [SerializeField] private TextMeshProUGUI Text_CurrentTimer;
    [SerializeField] private Button Button_Start;
    [SerializeField] private Button Button_End;

    [Header("수집")]
    [SerializeField] private Image Image_Food;
    [SerializeField] private TextMeshProUGUI Text_Progress;

    private TimerState[] _states = { TimerState.Study, TimerState.Read, TimerState.Work, TimerState.Break };
    private int _currentState = 0;
    private bool _isRunning = false;

    private float _elapsedTime = 0f;
    private int _second = 0;

    private TimerAPI _timerAPI;
    private WeatherAPI _weatherAPI;
    private TimerData _timerData;
    private UserData _userData;
    private WeatherData _weatherData;

    private void Awake()
    {
        Button_Left.onClick.AddListener(OnClickLeft);
        Button_Right.onClick.AddListener(OnClickRight);
        Button_Start.onClick.AddListener(OnClickStart);
        Button_End.onClick.AddListener(OnClickPause);
        Button_Home.onClick.AddListener(() => OnClickHome().Forget());

        _timerAPI = ServiceManager.Inst.GetTimerAPI();
        _weatherAPI = ServiceManager.Inst.GetWeatherAPI();
        _timerData = ServiceManager.Inst.GetTimerData();
        _userData = ServiceManager.Inst.GetUserData();
        _weatherData = ServiceManager.Inst.GetWeatherData();
    }

    private void OnEnable()
    {
        Text_CurrentTimer.text = "00:00:00";
        UpdateTodayTimer().Forget();

        _currentState = 0;
        TimerState state = _states[_currentState];

        SetStateText(state);
        SetStateIcon(state).Forget();
        SetWeather().Forget();
    }

    private void Update()
    {
        if (_isRunning == false)
        {
            return;
        }

        _elapsedTime += Time.unscaledDeltaTime;

        if (_elapsedTime >= 1f)
        {
            int passedSeconds = Mathf.FloorToInt(_elapsedTime);

            _second += passedSeconds;
            _elapsedTime -= passedSeconds;

            UpdateTimerText();
        }
    }

    private async UniTask OnClickHome()
    {
        MainUI main = UIManager.Inst.OpenMainUI();
        main.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseTimerUI();
    }

    private void OnClickRight()
    {
        if (_currentState >= _states.Length - 1)
        {
            _currentState = 0;
        }
        else
        {
            _currentState++;
        }

        TimerState state = _states[_currentState];

        SetStateText(state);
        SetStateIcon(state).Forget();
    }

    private void OnClickLeft()
    {
        if (_currentState <= 0)
        {
            _currentState = _states.Length - 1;
        }
        else
        {
            _currentState--;
        }

        TimerState state = _states[_currentState];

        SetStateText(state);
        SetStateIcon(state).Forget();
    }

    private void SetStateText(TimerState state)
    {
        switch (state)
        {
            case TimerState.Study:
                Text_State.text = "공부";
                break;

            case TimerState.Read:
                Text_State.text = "독서";
                break;

            case TimerState.Work:
                Text_State.text = "작업";
                break;

            case TimerState.Break:
                Text_State.text = "휴식";
                break;
        }

        if (state == TimerState.Break)
        {
            Text_TimerTitle.text = "휴식 시간";
        }
        else
        {
            Text_TimerTitle.text = "집중 시간";
        }
    }

    private async UniTask SetStateIcon(TimerState state)
    {
        string stateName = Enum.Parse<TimerState>(state.ToString()).ToString();

        Image_State.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/State[{stateName}]");
    }

    private void OnClickStart()
    {
        _isRunning = true;
        _second = 0;
        _elapsedTime = 0f;

        Button_Start.gameObject.SetActive(false);
        Button_End.gameObject.SetActive(true);

        Button_Left.gameObject.SetActive(false);
        Button_Right.gameObject.SetActive(false);

        _timerData.userID = _userData.userID;
        _timerData.type = _states[_currentState].ToString();
        _timerData.start = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
    }

    private void OnClickPause()
    {
        _isRunning = false;

        _timerData.duration = _second;
        _timerData.end = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

        _timerAPI.SaveTimer(_timerData).Forget();

        UpdateTodayTimer().Forget();
        Text_CurrentTimer.text = "00:00:00";

        Button_Start.gameObject.SetActive(true);
        Button_End.gameObject.SetActive(false);

        Button_Left.gameObject.SetActive(true);
        Button_Right.gameObject.SetActive(true);
    }

    private void UpdateTimerText()
    {
        int hour = _second / 3600;
        int minutes = (_second % 3600) / 60;
        int seconds = _second % 60;

        Text_CurrentTimer.text = $"{hour:00}:{minutes:00}:{seconds:00}";
    }

    private async UniTask UpdateTodayTimer()
    {
        long today = await _timerAPI.GetTodayTimer(_userData);

        if (today >= 0)
        {
            int hour = (int)(today / 3600);
            int minutes = (int)((today % 3600) / 60);
            int seconds = (int)(today % 60);

            Text_TodayTimer.text = $"{hour:00}:{minutes:00}:{seconds:00}";
        }
    }

    private async UniTask SetWeather()
    {
        _weatherData = await _weatherAPI.GetWeather(_userData);

        Text_Wheater.text = $"{_weatherData.temperature}°";
        Image_Wheater.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Weather[{_weatherData.weather}]");
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
