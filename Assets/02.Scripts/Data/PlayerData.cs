using System;

[Serializable]
public class UserData
{
    public string userID;
    public string password;
    public string nickname;
    public double latitude;
    public double longitude;
}

[Serializable]
public class TimerData
{
    public string userID;
    public string type;
    public int duration;
    public string start;
    public string end;
}

[Serializable]
public class WeatherData
{
    public string weather;
    public float temperature;
}

[Serializable]
public class LocationData
{
    public double latitude;
    public double longitude;
}

[System.Serializable]
public class LocationSessionData
{
    public string token;
}