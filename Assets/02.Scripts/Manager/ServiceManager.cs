using UnityEngine;

public class ServiceManager : SingletonBase<ServiceManager>
{
    [SerializeField] private UserAPI UserAPI;
    [SerializeField] private TimerAPI TimerAPI;

    private UserData _userData;
    private TimerData _timerData;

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
}