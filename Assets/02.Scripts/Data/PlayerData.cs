using System;

[Serializable]
public class UserData
{
    public string userID;
    public string password;
    public string nickname;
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