using UnityEngine;

public class ServiceManager : SingletonBase<ServiceManager>
{
    [SerializeField] private UserAPI UserAPI;
    [SerializeField] private TimerAPI TimerAPI;
    [SerializeField] private WeatherAPI WeatherAPI;
    [SerializeField] private CollectionAPI CollectionAPI;
    [SerializeField] private CountryAPI CountryAPI;
    [SerializeField] private CookingAPI CookingAPI;
    [SerializeField] private FriendAPI FriendAPI;

    private UserData _userData;
    private TimerData _timerData;
    private WeatherData _weatherData;

    private void Start()
    {
        _userData = new UserData();
        _timerData = new TimerData();
        _weatherData = new WeatherData();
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

    public WeatherAPI GetWeatherAPI()
    {
        return WeatherAPI;
    }

    public CollectionAPI GetCollectionAPI()
    {
        return CollectionAPI;
    }

    public CountryAPI GetCountryAPI()
    {
        return CountryAPI;
    }

    public CookingAPI GetCookingAPI()
    {
        return CookingAPI;
    }

    public FriendAPI GetFriendAPI()
    {
        return FriendAPI;
    }
}