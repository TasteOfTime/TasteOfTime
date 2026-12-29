[System.Serializable]
public class GameDataBase
{
    public string ID;
}

[System.Serializable]
public class FoodData : GameDataBase
{
    public string Name;
    public string Country;
    public string Description;
    public string[] Frame;
    public string[] CookingText;
    public string[] Weather;
}

[System.Serializable]
public class CountryData : GameDataBase
{
    public string Name;
    public string EnName;
}

[System.Serializable]
public class CookingData : GameDataBase
{
    public string Text;
}