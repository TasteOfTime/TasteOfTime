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
}

[System.Serializable]
public class Weather : GameDataBase
{
    public string[] Food;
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