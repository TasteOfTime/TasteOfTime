using System;
using System.Collections.Generic;

[Serializable]
public class UserData
{
    public string userID;
    public string password;
    public string nickname;
    public string token;
    public double latitude;
    public double longitude;
    public string profile;
}

[Serializable]
public class CookingFoodData
{
    public string userID;
    public string foodID;
}

[Serializable]
public class AutoLoginData
{
    public string token;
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
public class TimerStatisticData
{
    public long study;
    public long read;
    public long work;
    public long breakTime;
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

[Serializable]
public class LocationSessionData
{
    public string token;
}

[Serializable]
public class Collection
{
    public string userID;
    public string foodID;
}

[Serializable]
public class UnlockCountry
{
    public long unlockUID;
    public string userID;
    public string countryID;
    public string unlockTime;
}

[Serializable]
public class UnlockCountryList
{
    public List<UnlockCountry> items;
}

[Serializable]
public class FriendData
{
    public string userID;
    public string nickname;
    public string profile;
}

[System.Serializable]
public class FriendDataList
{
    public FriendData[] items;
}