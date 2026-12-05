using UnityEngine;

[System.Serializable]
public class UserData
{
    public string userID;
    public string password;
    public string nickname;
}

[System.Serializable]
public class TimerData
{
    public int today;

    public float study;
    public float read;
    public float work;
    public float breakTime;
}