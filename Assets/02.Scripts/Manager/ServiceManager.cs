using UnityEngine;

public class ServiceManager : SingletonBase<ServiceManager>
{
    [SerializeField] private UserAPI UserAPI;
    [SerializeField] private TimerAPI TimerAPI;
    [SerializeField] private WeatherAPI WeatherAPI;

    private UserData _userData;
    private TimerData _timerData;
    private WeatherData _weatherData;

    private void Start()
    {
        _userData = new UserData
        {
            userID = "",
            password = "",
            nickname = ""
        };

        _timerData = new TimerData
        {
            userID = "",
            type = "",
            duration = 0,
            start = "",
            end = ""
        };

        _weatherData = new WeatherData
        {
            city = "Seoul",
            weather = "",
            temperature = 0.0f
        };
    }

    public UserData GetUserData()
    {
        return _userData;
    }

    public UserAPI GetUserAPI()
    {
        return UserAPI;
    }

    public TimerData GetTimerData()
    {
        return _timerData;
    }

    public TimerAPI GetTimerAPI()
    {
        return TimerAPI;
    }

    public WeatherData GetWeatherData()
    {
        return _weatherData;
    }

    public void SetWeatherData(WeatherData weatherData)
    {
        _weatherData = weatherData;
    }

    public WeatherAPI GetWeatherAPI()
    {
        return WeatherAPI;
    }
}